#!/usr/bin/env python3
#
# This MobilityDB code is provided under The PostgreSQL License.
# Copyright (c) 2020-2026, Université libre de Bruxelles and MobilityDB
# contributors
#
# Permission to use, copy, modify, and distribute this software and its
# documentation for any purpose, without fee, and without a written
# agreement is hereby granted, provided that the above copyright notice and
# this paragraph and the following two paragraphs appear in all copies.
#
# IN NO EVENT SHALL UNIVERSITE LIBRE DE BRUXELLES BE LIABLE TO ANY PARTY FOR
# DIRECT, INDIRECT, SPECIAL, INCIDENTAL, OR CONSEQUENTIAL DAMAGES, INCLUDING
# LOST PROFITS, ARISING OUT OF THE USE OF THIS SOFTWARE AND ITS DOCUMENTATION,
# EVEN IF UNIVERSITE LIBRE DE BRUXELLES HAS BEEN ADVISED OF THE POSSIBILITY
# OF SUCH DAMAGE.
#
# UNIVERSITE LIBRE DE BRUXELLES SPECIFICALLY DISCLAIMS ANY WARRANTIES,
# INCLUDING, BUT NOT LIMITED TO, THE IMPLIED WARRANTIES OF MERCHANTABILITY
# AND FITNESS FOR A PARTICULAR PURPOSE. THE SOFTWARE PROVIDED HEREUNDER IS ON
# AN "AS IS" BASIS, AND UNIVERSITE LIBRE DE BRUXELLES HAS NO OBLIGATIONS TO
# PROVIDE MAINTENANCE, SUPPORT, UPDATES, ENHANCEMENTS, OR MODIFICATIONS.
#

# BINDING-HEADER-PARSE-OK: this generator reads only the meos-idl.json catalog,
# never a C header; the catalog is the binding's single source of truth.
"""Generate the MEOS.NET object layer from MEOS-API's meos-idl.json.

The catalog's ``objectModel`` is the ecosystem-wide source of truth for the class
hierarchy implicit in MEOS: ``lattice`` carries the temporal tree, ``companions``
the Box and Collection hierarchies, and ``classes.<Class>.methods`` assigns every
public MEOS function to the class it is a method of, with its canonical camelCase
``ooName``.  This generator projects that model onto C#: one class per model class,
inheritance from the model's parent edges, and one method per assigned function
delegating to the ``Meos`` wrapper that ``codegen.py`` emits for the
same function.

The wrapper signatures come from ``codegen.SIGNATURES`` rather than from the raw C
parameter list, so the two generators cannot disagree about a folded out-parameter.

Usage:
    python3 tools/objectgen.py path/to/meos-idl.json [--report]

Writes MEOS.NET/Types/*.g.cs, the error taxonomy under MEOS.NET/Errors and
MEOS.NET/Exceptions, the session under MEOS.NET/Lifecycle and the enums under
MEOS.NET/Enums, replacing those directories.
"""

from __future__ import annotations

import argparse
import json
import shutil
import sys
from collections import defaultdict
from pathlib import Path

import codegen
import gapledger

# Every way a member the model assigns can fail to reach the layer, with the
# contract each one is missing.  A kind is declared whether or not it fires, so
# that an empty class in the ledger reads as a measurement.
DEFERRAL_KINDS: dict[str, str] = {
    "function absent from the catalog":
        "The model assigns a method to a function the catalog's own function "
        "list does not carry, so there is nothing to call.",
    "no emitted wrapper":
        "The flat surface emits no wrapper for the function, so the layer has "
        "no signature to build a method on. The reason sits in the flat "
        "surface's own section.",
    "return needs a class":
        "The function answers a type no class stands for and no scalar, value "
        "struct or array rule reads, so there is nothing to hand back.",
    "argument needs a class":
        "The function takes a type no class stands for and no marshalling rule "
        "reads, so there is nothing for a caller to pass.",
    "overloads of one C# signature":
        "Several operators the model gives one class and one name take the same "
        "parameter types, so C# cannot tell their overloads apart and emitting "
        "one would answer the others' calls with the wrong function.",
    "signature taken by a method":
        "An operator takes the name and parameter types of a method the model "
        "gives the same class, so the two cannot both be members of it.",
    "takes an inherited member's calls":
        "An operator takes the name and parameter types of a member of an "
        "ancestor, a second function for one call, or would take the calls of "
        "an ancestor's member the layer does not emit and so cannot declare "
        "again beside it.",
    "aggregate served by several transitions":
        "Several transition functions serve one aggregate name over values of "
        "the class, and nothing in the values tells them apart.",
    "aggregate state not threadable":
        "The transition and the final function of the aggregate do not pass "
        "one state pointer from call to call.",
    "aggregate argument or result needs marshalling":
        "An argument of the transition or the result of the final function has "
        "no rule of this generator.",
    "takes the values of an array it is handed":
        "The catalog states the function frees or replaces an array argument "
        "(`params[].ownership`), whose values are objects of this layer the "
        "caller still holds, each released by its owner (#MEOSHandle). The "
        "flat surface keeps the function.",
    "rows the layer cannot read":
        "The catalog states the columns of the rows the function answers "
        "(`sqlSignatures[].columns`), and the layer reads no record of them "
        "over the class: a column from a source it has no rule for, columns "
        "differing between signatures, or a record name another class or "
        "record already takes.",
    "takes an argument, its answer read beside others":
        "The catalog states the function frees or replaces an argument "
        "(`params[].ownership`), and its answer is read beside values it "
        "writes, which the body giving the argument up (#MEOSObject.Relinquish) "
        "does not read. The flat surface keeps the function.",
    "answers a value MEOS keeps":
        "The catalog states MEOS keeps the answer (`ownership` borrowed), and "
        "a value of this layer is one its owner releases. The flat surface "
        "keeps the function.",
}

GENERATOR_VERSION = "0.1.0"
NAMESPACE = "MEOS.NET.Types"
# The roots the factory wraps in the class of a value's runtime type, read off
# the discriminator its header carries (#factory_file).
DISCRIMINATED = {"Temporal": "temptype", "Set": "settype", "Span": "spantype",
                 "SpanSet": "spansettype"}
# The root whose header carries no MEOS type but the flag of its geodetic class:
# the struct, its field and the C macro naming the flag, all three of the catalog.
GEODETIC_FLAG = {"Geo": ("GSERIALIZED", "gflags", "LWFLAG_GEODETIC")}
ENUM_NAMESPACE = "MEOS.NET.Enums"
ERROR_NAMESPACE = "MEOS.NET.Errors"
EXCEPTION_NAMESPACE = "MEOS.NET.Exceptions"
LIFECYCLE_NAMESPACE = "MEOS.NET.Lifecycle"

# The C struct a class's instances are pointers to.  Every other class resolves to
# one of these through the model's own hierarchy, so this map holds only the roots
# of each hierarchy plus the template subtypes.
ROOT_CTYPE = {
    "Temporal": "Temporal",
    "TInstant": "TInstant",
    "TSequence": "TSequence",
    "TSequenceSet": "TSequenceSet",
    "Set": "Set",
    "Span": "Span",
    "SpanSet": "SpanSet",
    "TBox": "TBox",
    "STBox": "STBox",
}

# The C structs that carry the Temporal header and are discriminated by its
# ``subtype`` field.
TEMPORAL_STRUCTS = ("Temporal", "TInstant", "TSequence", "TSequenceSet")

# The template axis: a concrete class is the product `<leaf><suffix>`.
SUBTYPE_SUFFIX = {"TInstant": "Inst", "TSequence": "Seq", "TSequenceSet": "SeqSet"}

# What a value out-parameter reads back as, keyed by the parameter's
# `canonical`: the C# type, the bytes to allocate for it, and how to read the
# value MEOS wrote there.
OUT_PARAM_READERS = {
    "double *": ("double", 8, "Marshal.PtrToStructure<double>({0})"),
    "bool *": ("bool", 1, "Marshal.ReadByte({0}) != 0"),
    "int *": ("int", 4, "Marshal.ReadInt32({0})"),
    "int32_t *": ("int", 4, "Marshal.ReadInt32({0})"),
    "int64_t *": ("long", 8, "Marshal.ReadInt64({0})"),
    "TimestampTz *": ("DateTime", 8, "MEOSConvert.ToDateTime(Marshal.ReadInt64({0}))"),
    "DateADT *": ("DateOnly", 4, "MEOSConvert.ToDateOnly(Marshal.ReadInt32({0}))"),
}

# How an element of a block of rows (#blocks_of) is written, keyed by its
# `canonical` as #OUT_PARAM_READERS reads one back: the C# type, the bytes it
# takes, and the statement writing value {v} at offset {o} of block {p}.
BLOCK_WRITERS = {
    "double": ("double", 8, "Marshal.WriteInt64({p}, {o}, BitConverter.DoubleToInt64Bits{v})"),
    "bool": ("bool", 1, "Marshal.WriteByte({p}, {o}, (byte) ({v} ? 1 : 0))"),
}

def is_scalar(cs_type: str) -> bool:
    """Whether the wrapper already states this as a C# value the layer hands on.

    The wrapper's own C# type is what decides it: codegen resolves every scalar
    the catalog names — through the typedefs it carries, so `S2CellId` reads
    `ulong` and `float8` reads `double` — and a struct it carries by value is a
    value too. A second list of C spellings here would answer for the ones the
    layer was told about and defer the rest."""
    return cs_type in _SCALAR_CS or cs_type in codegen.BY_VALUE_STRUCTS


_SCALAR_CS = codegen.SCALAR_CS | {"void", "bool", "string", "string?"}

RESERVED = {
    "abstract", "as", "base", "bool", "break", "byte", "case", "catch", "char",
    "checked", "class", "const", "continue", "decimal", "default", "delegate",
    "do", "double", "else", "enum", "event", "explicit", "extern", "false",
    "finally", "fixed", "float", "for", "foreach", "goto", "if", "implicit",
    "in", "int", "interface", "internal", "is", "lock", "long", "namespace",
    "new", "null", "object", "operator", "out", "override", "params", "private",
    "protected", "public", "readonly", "ref", "return", "sbyte", "sealed",
    "short", "sizeof", "stackalloc", "static", "string", "struct", "switch",
    "this", "throw", "true", "try", "typeof", "uint", "ulong", "unchecked",
    "unsafe", "ushort", "using", "virtual", "void", "volatile", "while",
}


def clean(c_type: str) -> str:
    """The C type without ``const`` or a ``struct`` tag, single-spaced: a slot's
    `canonical` names `struct Pose *` where the model names the struct `Pose`."""
    return codegen._bare(c_type)


def struct_name(c_type: str) -> str | None:
    """The struct a single pointer points to, as #clean spells it (`Span` for
    `const Span *`), or None for anything else: a value, a `**`, a `void *`."""
    c = clean(c_type)
    if not c.endswith(" *") or c.count("*") != 1:
        return None
    base = c[:-2].strip()
    return None if base == "void" else base


def scratch(name: str) -> str:
    """The name of a local the body derives from a parameter's.

    A parameter whose name is a C# keyword is escaped to `@out`, and `_@out` is
    no identifier at all — the escape belongs at the START of a name or nowhere,
    so a derived name drops it."""
    return "_" + name.lstrip("@")


def pascal(oo_name: str) -> str:
    return oo_name[:1].upper() + oo_name[1:]


def ident(name: str) -> str:
    return f"@{name}" if name in RESERVED else name


def with_readable_names(om: dict) -> dict:
    """The object model with each member the catalog gives a `readableName`
    (`everLessThan` on `eLessThan`, `temporalDwithin` on `tDwithin`) also stated
    under that name, so the class carries the method of each name, built as
    #method_for builds every member and overloaded with the members of its name.
    The catalog states the names (parser/readable.py of MEOS-API); the binding
    keeps no rule of its own, as #with_readable_names of GoMEOS's
    tools/objectgen.py reads them."""
    classes = {}
    for cls, spec in (om.get("classes") or {}).items():
        spec = dict(spec)
        for kind in ("methods", "operators"):
            members = spec.get(kind) or []
            spec[kind] = members + [dict(e, ooName=e["readableName"])
                                    for e in members if e.get("readableName")]
        classes[cls] = spec
    return dict(om, classes=classes)


class Model:
    """The class hierarchy the catalog defines, indexed for emission."""

    def __init__(self, idl: dict):
        self.idl = idl
        self.om = with_readable_names(idl["objectModel"])
        self.functions = {f["name"]: f for f in idl["functions"]}
        self.enum_values = {
            e["name"]: {v["name"]: v["value"] for v in e.get("values", [])}
            for e in idl["enums"] if e.get("name")
        }
        # The two functions MEOS names from an enumeration that write and read
        # its values as text (`interptype_name`, `interptype_from_string`), as
        # the catalog states them in `enums[].text`.
        self.enum_text: dict[str, dict] = {
            e["name"]: e["text"] for e in idl["enums"] if e.get("name") and e.get("text")
        }
        self.parent: dict[str, str | None] = {}
        self.ctype: dict[str, str] = {}
        # C typedef -> the class the catalog marks `byValue` for it (a grid
        # cell: `H3Index`, `Quadbin`, `S2CellId`), and that typedef -> the C
        # type it is at the ABI, as the catalog's slots naming it state it.
        self.value_of: dict[str, str] = {}
        self.value_canonical: dict[str, str] = {}
        self.meostype: dict[str, str] = {}      # class -> its MeosType constant
        self.subtype_of: dict[str, str] = {}    # concrete class -> template subtype
        self.wrap_root: dict[str, str] = {}     # C struct -> the class it wraps as
        # class -> the operator entries an `instantiations` pair names it the
        # receiver of (#_instantiate).
        self.instantiated: dict[str, list[dict]] = defaultdict(list)
        self._build()
        self._instantiate()

    def _instantiate(self) -> None:
        """One operator entry per pair of classes an entry's `instantiations`
        name, assigned to the pair's receiver class with the pair's other class.

        The entry itself stands on the class common to its receivers and types
        its other operand as the class common to theirs, which loses which goes
        with which: `contains_tnumber_numspan` is `TNumber.contains` with a
        Span, and each pair is the member that keeps it, `TFloat.contains` with
        a FloatSpan, calling the same C function. A pair is a member only where
        it narrows the other operand: one that keeps the entry's other class is
        a call the receiver class already inherits.

        A pair whose SQL signature names another operation carries that name as
        its `ooName` (`left_span_span` is spanBefore over tstzspan): the pair is
        also a member of that name, even where it keeps the entry's other class,
        beside the member of the entry's name, as #with_readable_names states a
        member under its readable name beside its own."""
        for owner, spec in self.om["classes"].items():
            for entry in spec.get("operators", []):
                for pair in entry.get("instantiations") or []:
                    receiver, other = pair["receiverClass"], pair["otherClass"]
                    member = {k: v for k, v in entry.items() if k != "instantiations"}
                    member["otherClass"] = other
                    if pair.get("ooName") and pair["ooName"] != entry.get("ooName"):
                        self.instantiated[receiver].append(dict(member, ooName=pair["ooName"]))
                    # A pair with the entry's own other class narrows only the
                    # receiver, and the receiver class inherits the entry.
                    if other == entry.get("otherClass"):
                        continue
                    self.instantiated[receiver].append(member)

    def _build(self) -> None:
        lattice = self.om["lattice"]
        for name, node in lattice.items():
            self.parent[name] = node["parent"]
            temptypes = node.get("temptypes") or []
            if node["kind"] == "leaf" and len(temptypes) == 1:
                self.meostype[name] = temptypes[0]

        # The template subtypes are classes of their own, under the root.
        for value in self.om["axes"]["subtype"]["values"]:
            cls = value.get("class")
            if cls:
                self.parent[cls] = "Temporal"

        # A concrete class is `<leaf><suffix>`: it inherits the leaf's family surface
        # and its instances are pointers to the template subtype's struct.
        for leaf in [n for n, v in lattice.items() if v["kind"] == "leaf"]:
            for subtype, suffix in SUBTYPE_SUFFIX.items():
                concrete = leaf + suffix
                if concrete in self.om["classes"]:
                    self.parent[concrete] = leaf
                    self.subtype_of[concrete] = subtype

        for family in self.companion_families():
            for name, node in self.om["companions"][family]["nodes"].items():
                if name.startswith("_"):
                    continue
                self.parent[name] = node["parent"]
                if node.get("temptype"):
                    self.meostype[name] = node["temptype"]

        # What a class's instances are a pointer to is the catalog's to say, so
        # every class takes the `cType` the model derives from MEOS's own
        # signatures. A binding holding that map itself is one a class the model
        # gains cannot reach until the map is edited.
        for name, spec in self.om["classes"].items():
            if spec.get("cType"):
                self.ctype[name] = spec["cType"]

        # A class the catalog marks `byValue` holds its value, never a pointer:
        # its `cType` is the typedef MEOS passes by value, which each slot naming
        # it states beside its `canonical` (`"typedef": "H3Index"` on a
        # `uint64_t`). It is a C# value type, and a value type has no base
        # class, so it stands outside the hierarchy its model parent heads; nor
        # is it the class a pointer is wrapped in. The by-value counterpart of
        # #wrap_root below, which maps a pointer.
        for name, spec in self.om["classes"].items():
            if spec.get("byValue") and spec.get("cType"):
                self.value_of[spec["cType"]] = name
                self.parent[name] = None
        for f in self.idl["functions"]:
            for slot in [f["returnType"]] + list(f.get("params", [])):
                typedef = slot.get("typedef")
                if typedef in self.value_of and "*" not in slot["canonical"]:
                    self.value_canonical.setdefault(typedef, clean(slot["canonical"]))

        # A pointer to a C struct is wrapped in the SHALLOWEST class carrying it,
        # so a `GSERIALIZED *` is a Geo and its Geometry and Geography leaves stay
        # distinct classes under it, exactly as a `Set *` is a Set.
        for name, ct in self.ctype.items():
            if ct in self.value_of:
                continue
            best = self.wrap_root.get(ct)
            if best is None or self._depth(name) < self._depth(best):
                self.wrap_root[ct] = name

        # What releases a value of a C type is the catalog's to say
        # (`release`, MEOS-API's parser/ownership.py): each function answering
        # one value of it the caller owns (`ownership` `caller`, no
        # `shape.arrayReturn`, whose values are views into one block) states
        # the name of the releaser taking the pointer alone (`meos_free`,
        # `rtree_free`, `skiplist_free`), or nothing where no rule frees the
        # value whole (a struct without a body, a `void *`). The temporal
        # structs share the Temporal header, as #class_for_ctype reads them.
        self.release_by_ctype: dict[str, set[str | None]] = {}
        for f in self.idl["functions"]:
            if f.get("ownership") != "caller" or (f.get("shape") or {}).get("arrayReturn"):
                continue
            base = struct_name(f["returnType"]["canonical"])
            if base is None:
                continue
            if base in TEMPORAL_STRUCTS:
                base = "Temporal"
            self.release_by_ctype.setdefault(base, set()).add(f.get("release"))

    def release_of(self, cls: str) -> str | None:
        """The release the catalog states for a value of the class: the one
        `release` every function answering one value of its C type states
        (#release_by_ctype), a releaser's name, or, of the several that families
        of values state (`tspatial_stats_free` and `geo_stats_free` of an
        NDStats), the `free` member of the class, as meos-rs reads it; None
        where it states none."""
        ct = self.ctype.get(cls)
        if ct is None:
            return None
        if ct in TEMPORAL_STRUCTS:
            ct = "Temporal"
        stated = self.release_by_ctype.get(ct) or set()
        if len(stated) > 1:
            stated = stated & {e["function"] for e in
                               self.idl["objectModel"]["classes"][cls].get("methods") or []
                               if e["ooName"] == "free"}
        return next(iter(stated)) if len(stated) == 1 else None

    def ancestors(self, cls: str) -> list[str]:
        """The classes above this one, nearest first."""
        out, parent = [], self.parent.get(cls)
        while parent and parent not in out:
            out.append(parent)
            parent = self.parent.get(parent)
        return out

    def companion_families(self) -> list[str]:
        """The companion hierarchies the model carries, in its own order."""
        return [k for k in self.om["companions"] if not k.startswith("_")]

    def _depth(self, cls: str) -> int:
        depth, seen = 0, {cls}
        parent = self.parent.get(cls)
        while parent and parent not in seen:
            seen.add(parent)
            depth += 1
            parent = self.parent.get(parent)
        return depth

    def classes(self) -> list[str]:
        """Every class the model defines, superclass before subclass."""
        ordered: list[str] = []

        def emit(n: str) -> None:
            if n in ordered:
                return
            p = self.parent.get(n)
            if p:
                emit(p)
            ordered.append(n)

        for n in sorted(self.parent):
            emit(n)
        return ordered

    def by_geodetic(self, root: str) -> tuple[str, str]:
        """The geodetic and the planar class below `root`, as their traits state them."""
        below = [(name, node) for family in self.companion_families()
                 for name, node in self.om["companions"][family]["nodes"].items()
                 if node.get("parent") == root]
        geodetic = [n for n, node in below if "geodetic" in (node.get("traits") or [])]
        planar = [n for n, node in below if "geodetic" not in (node.get("traits") or [])]
        if len(geodetic) != 1 or len(planar) != 1:
            raise ValueError(f"{root} has {len(geodetic)} geodetic and {len(planar)} planar classes")
        return geodetic[0], planar[0]

    def struct_offset(self, struct: str, field: str) -> int:
        for s in self.idl["structs"]:
            if s["name"] == struct:
                for f in s["fields"]:
                    if f["name"] == field:
                        return f["offset_bits"] // 8
        raise KeyError(f"{struct}.{field} is not in the catalog")

    def class_for_ctype(self, c_type: str) -> str | None:
        """The class a single pointer to this C struct is wrapped in.

        Every temporal struct — TInstant, TSequence, TSequenceSet — begins with the
        Temporal header and MEOS discriminates them by the ``subtype`` field, so a
        pointer to any of them is a Temporal at the surface and the factory hands
        back the concrete class the header names.  Modelling them as C# classes of
        their own would not: a concrete class is the product leaf x subtype, and C#
        single inheritance already spends that class's one base on its leaf family,
        which carries by far the larger surface."""
        base = clean(c_type)
        if not base.endswith(" *"):
            return None
        base = base[:-2].strip()
        if base in TEMPORAL_STRUCTS:
            return "Temporal"
        return self.wrap_root.get(base)

    def class_for_value(self, slot: dict | None) -> str | None:
        """The class a value MEOS passes BY VALUE is held in, beside
        #class_for_ctype, which answers it for a pointer: the class the catalog
        marks `byValue` for the typedef the slot names, `th3index_value`
        answering an H3Index. A pointer to such a value (an array of cells, an
        out-parameter) is the slot's typedef too, and its element is the class
        as well; the caller reads which of the two the slot is."""
        return self.value_of.get((slot or {}).get("typedef"))


class Method:
    """One emitted method: its C# signature and the wrapper call behind it."""

    def __init__(self, name: str, ret: str, params: list[tuple[str, str]],
                 body: str, static: bool, arrays: list[tuple[str, str]] | None = None,
                 out_params: list[tuple[str, int, str]] | None = None,
                 structs: list[tuple[str, str]] | None = None,
                 scalar_arrays: list[str] | None = None,
                 length_out: str | None = None, byte_buffer: bool = False,
                 parallel: list[list[str]] | None = None,
                 contiguous: list[tuple[str, int]] | None = None):
        self.name = name
        self.ret = ret
        self.params = params
        self.body = body
        self.static = static
        # (parameter name, element class) for each counted array the method takes.
        self.arrays = arrays or []
        # (parameter name, bytes, reader expression) for each value MEOS states
        # through an out-parameter.
        self.out_params = out_params or []
        # (parameter name, struct type) for each struct argument passed by value.
        self.structs = structs or []
        # The caller's own arrays of scalars, pinned across the call.
        self.scalar_arrays = scalar_arrays or []
        # The out-parameter MEOS states the answered buffer's length in, and
        # whether that buffer is the answer itself.
        self.length_out = length_out
        self.byte_buffer = byte_buffer
        # Arrays the catalog counts once, so the method reads them in step.
        self.parallel = parallel or []
        # (parameter name, bytes per element) for each array MEOS reads as
        # struct values one after another, gathered from the caller's handles.
        self.contiguous = contiguous or []
        # The expression of the record the values answered together make
        # (#answered_record).
        self.record: str | None = None
        # The arrays MEOS takes as NULL (`shape.nullable`), null in C# too.
        self.null_arrays: set[str] = set()
        # The arrays MEOS reads a NULL element of (`params[].nullableElements`),
        # whose elements may be null in C# too.
        self.null_elements: set[str] = set()
        # (parameter name, block) for each rectangular array the method lays out
        # for MEOS row by row (#blocks_of).
        self.blocks: list[tuple[str, dict]] = []
        # (parameter name, struct) for each array of structs of scalars and
        # strings the method lays out for MEOS (#written_struct).
        self.written: list[tuple[str, str]] = []
        # The arguments the call takes (#TAKEN), whose owners give them up
        # after it: `this` for the receiver, else the parameter's name.
        self.taken: list[str] = []
        # The bool parameter on which the call takes such an argument, for one
        # it takes only where that parameter is true (`params[].ownershipWhen`).
        self.taken_when: dict[str, str] = {}
        # The whole body, braces included, of a method no call template
        # spells, as an aggregate threads its transition over the values.
        self.lines: list[str] | None = None
        # The values whose MEOS pointers the call hands MEOS, held for the
        # call (#hold_line): `this`, a parameter, or an array of values
        # spread as `.. values`.
        self.held: list[str] = []
        # The statements reading the rows of a set-returning call off what it
        # answered (#rows_for), one record a row.
        self.rows: list[str] | None = None

    def needs_a_body(self) -> bool:
        """Whether the call needs anything allocated, pinned or read around it."""
        return bool(self.structs or self.arrays or self.scalar_arrays
                    or self.contiguous or self.written or self.blocks or self.out_params
                    or self.length_out or self.parallel or self.rows is not None
                    or "|>" in self.body)


# The C# language's implicit numeric conversions (C# spec, section "Implicit
# numeric conversions"): a value of the key's type reaches a parameter of any
# type in its set without a cast.
IMPLICIT_NUMERIC = {
    "sbyte": {"short", "int", "long", "float", "double", "decimal"},
    "byte": {"short", "ushort", "int", "uint", "long", "ulong", "float",
             "double", "decimal"},
    "short": {"int", "long", "float", "double", "decimal"},
    "ushort": {"int", "uint", "long", "ulong", "float", "double", "decimal"},
    "int": {"long", "float", "double", "decimal"},
    "uint": {"long", "ulong", "float", "double", "decimal"},
    "long": {"float", "double", "decimal"},
    "ulong": {"float", "double", "decimal"},
    "float": {"double"},
}


def signature_of(method: Method) -> tuple[str, ...]:
    """What C# tells two methods of one name apart by: their parameter types."""
    return tuple(t for t, _ in method.params)


class Generator:
    def __init__(self, model: Model):
        self.m = model
        self.deferred: dict[str, list[str]] = defaultdict(list)
        self.class_member_names: dict[str, set[str]] = {}
        # class -> {(name, parameter types): the method it emits}, so a class
        # can declare again an ancestor's member an operator of its would
        # otherwise take the calls of (#operator_methods).
        self.class_methods: dict[str, dict[tuple, Method]] = {}
        # Ancestors' members declared again beside the operator that would
        # otherwise take their calls.
        self.redeclared = 0
        # struct -> its fields, for each struct of values an array return holds
        # (#held_struct_array): emitted as a record struct of its own.
        self.held_structs: dict[str, list[tuple[str, str, str]]] = {}
        # struct -> (bytes, fields), for each struct of scalars and strings an
        # array argument holds (#written_struct).
        self.written_structs: dict[str, tuple[int, list[tuple[str, str, int, str]]]] = {}
        # class -> {C function: instance method}, its ancestors' included, as
        # #inherited_names carries the member names down the parent edges.
        self.class_functions: dict[str | None, dict] = {}
        # class -> the text writer its ToString calls, so a class emits ToString
        # only where its writer differs from the one it inherits.
        self.class_text_writer: dict[str | None, str | None] = {}
        # C function -> (class, static method) for every reader of the classes
        # emitted before this one, its ancestors among them, so a class reaches a
        # reader an ancestor carries (`Temporal.FromWKB`).
        self.static_functions: dict[str, tuple[str, Method]] = {}
        # class -> {C function: method} for each reader or writer the object
        # model calls by its role that serves no portable format, left out of
        # the class (#role_named) and kept only for a ToString that writes
        # through it.
        self.flat_functions: dict[str, dict[str, Method]] = {}
        # record -> its (C# type, field) per column, for each record a row of
        # a set-returning function is (#as_rows), and the SQL type or function
        # it is the row of.
        self.row_records: dict[str, list[tuple[str, str]]] = {}
        self.row_of: dict[str, str] = {}
        # What the catalog says of each record of values answered together
        # (#answered_record).
        self.record_docs: dict[str, str] = {}
        # class -> the members a class above hands down because its signatures
        # name several records, each class below answering its own.
        self.inherited_rows: dict[str, list[dict]] = {}
        self.emitted = 0
        # Instantiated pairs a class's own operator already answers.
        self.restated = 0
        self.ledger = gapledger.Ledger(
            "object layer", "The object layer — `tools/objectgen.py`")
        for kind, missing in DEFERRAL_KINDS.items():
            self.ledger.kind(kind, missing, ("class", "member", "what is missing"))

    def defer(self, cls: str, oo: str, kind: str, detail: str) -> None:
        """Record a member the layer cannot emit, in both accounts at once.

        ``--report`` reads the per-class list and ``GAP-LEDGER.md`` the ledger,
        and a member reaching one and not the other is the silence this pair
        exists to prevent, so one call feeds both."""
        self.deferred[cls].append(f"{oo}: {detail}")
        self.ledger.record(kind, cls, oo, detail)

    # -- marshalling ------------------------------------------------------

    def map_return(self, f: dict, wrapper_ret: str) -> tuple[str, str] | None:
        """``(csharp_type, expression template)`` for the return, or None to defer.

        The template spells the wrapper call as ``$``.
        """
        c = clean(f["returnType"]["canonical"])
        if wrapper_ret == "void":
            return ("void", "$")
        if c == "TimestampTz":
            return ("DateTime", "MEOSConvert.ToDateTime($)")
        if c == "Timestamp":
            return ("DateTime", "MEOSConvert.ToUnzonedDateTime($)")
        if c == "DateADT":
            return ("DateOnly", "MEOSConvert.ToDateOnly($)")
        # A value of a class held by value (#class_for_value) is the class
        # around the scalar the wrapper answers, and an array of them is the
        # class's array, as a pointer return is wrapped in its class below.
        value = self.m.class_for_value(f["returnType"])
        if value and "*" not in c and is_scalar(wrapper_ret):
            return (value, f"new {value}($)")
        if value and wrapper_ret.endswith("[]") and is_scalar(wrapper_ret[:-2]):
            return (f"{value}[]", f"Array.ConvertAll($, v => new {value}(v))")
        if wrapper_ret in ("string", "string?"):
            return (wrapper_ret, "$")
        text = self.enum_text(c) if c in codegen.ENUM_TYPES else None
        if text:
            return ("string", f"Meos.{codegen.public_name(text['name'])}($)!")
        if c in codegen.ENUM_TYPES:
            return (c, f"({c}) $")
        if is_scalar(wrapper_ret):
            return (wrapper_ret, "$")
        cls = self.m.class_for_ctype(c)
        if cls and wrapper_ret == "IntPtr":
            return (f"{cls}?", f"MEOSFactory.Wrap{cls}($)")
        if wrapper_ret.startswith("(") and wrapper_ret.rstrip("?").endswith(")"):
            return self.map_tuple_return(f, wrapper_ret)
        if wrapper_ret == "IntPtr[]":
            # An array of MEOS values reaches the wrapper as an array of pointers,
            # whether MEOS returns pointers (`T **`) or the values themselves
            # (`T *`, walked at the struct's own stride), so both wrap element by
            # element into the class each value's header names.
            # Values MEOS answers one after another in one block (`T *`) are
            # released with the block, once, so they share one owner of it
            # (#is_block); values answered through pointers (`T **`) are each
            # a value of their own.
            elem = self.m.class_for_ctype(c[:-1] if c.endswith(" **") else c)
            if elem:
                wrap = "Block" if self.is_block(f["returnType"]["canonical"]) else "Array"
                return (f"{elem}?[]", f"MEOSFactory.Wrap{elem}{wrap}($)")
        # An array of scalars is handed on as it stands, whichever scalar it is
        # — the wrapper has already read it at the element's own width.
        if wrapper_ret.endswith("[]") and is_scalar(wrapper_ret[:-2]):
            return (wrapper_ret, "$")
        if c == "void *" and wrapper_ret == "IntPtr":
            return ("IntPtr", "$")
        struct = self.value_struct(c)
        if struct and wrapper_ret == "IntPtr":
            return (f"{struct}?", f"MEOSConvert.ToStruct<{struct}>($)")
        if struct and wrapper_ret == "IntPtr[]":
            block = "true" if self.is_block(f["returnType"]["canonical"]) else "false"
            return (f"{struct}[]", f"MEOSConvert.ToStructArray<{struct}>($, {block})")
        held = self.held_struct_array(f, wrapper_ret)
        if held is not None:
            return held
        return None

    @staticmethod
    def is_block(canonical: str) -> bool:
        """Whether an array MEOS answers as this C type holds its values one
        after another in one block, as codegen.py walks it at the struct's own
        stride (#_csharp_array_element), rather than one pointer per value: a
        `Span *` of `spanset_spans` is one block, a `Span **` of
        `spanset_spanarr` is a pointer per span. The elements of a block are
        addresses inside it, so freeing one of them frees the block."""
        try:
            return codegen._csharp_array_element(canonical, "array")[1].startswith(
                "StructArray:")
        except codegen.UnmappedType:
            return False

    def held_struct_array(self, f: dict, wrapper_ret: str) -> tuple[str, str] | None:
        """The C# array and the reader of an array return whose element is a
        struct holding MEOS values, and the function that releases it.

        `raster_dump_as_polygons` answers `GeomVal { GSERIALIZED *geom; double
        val; }` values, and the catalog states the function that releases the
        array, geometries with it (`shape.arrayReturn.releasedBy`,
        `geomval_arr_free`). The wrapper answers one address per element, so
        each element is read at the offsets the catalog records, each MEOS value
        it holds copied through the copy its class states, and the array then
        released: what the caller holds outlives the release."""
        shape = (f.get("shape") or {}).get("arrayReturn") or {}
        release = shape.get("releasedBy")
        if wrapper_ret != "IntPtr[]" or not release:
            return None
        struct = codegen._bare(shape["element"]["canonical"])
        fields = self.held_struct(struct)
        signature = codegen.SIGNATURES.get(release["function"])
        if fields is None or signature is None:
            return None
        if [t for t, _ in signature[1]] != ["IntPtr", "int"]:
            return None
        self.held_structs[struct] = fields
        free = f"Meos.{codegen.public_name(release['function'])}"
        return (f"{struct}[]",
                f"{struct}.FromAnswer($, (array, count) => {free}(array, count))")

    def held_struct(self, struct: str) -> list[tuple[str, str, str]] | None:
        """`(C# name, C# type, reader)` for each field of a struct whose fields
        are scalars or pointers to a class the model can copy, or None.

        The reader reads the field off an element's address `item`: a scalar
        at its offset, a MEOS value as a copy of the one the element points
        at, null where it points at nothing."""
        if struct not in codegen.STRUCTS or struct in codegen.BY_VALUE_STRUCTS:
            return None
        out = []
        for field in codegen.STRUCTS[struct]["fields"]:
            offset = field["offset_bits"] // 8
            canonical = field["canonical"]
            name = "".join(part[:1].upper() + part[1:]
                           for part in field["name"].split("_") if part)
            cls = self.m.class_for_ctype(canonical)
            if cls is not None:
                copy = self.copy_function(cls)
                if copy is None:
                    return None
                out.append((name, f"{cls}?",
                            f"Marshal.ReadIntPtr(item, {offset}) is var _{field['name']} "
                            f"&& _{field['name']} != IntPtr.Zero ? "
                            f"MEOSFactory.Wrap{cls}(Meos.{codegen.public_name(copy)}"
                            f"(_{field['name']})) : null"))
                continue
            try:
                cs_type = codegen.scalar_cs(canonical, f"{struct}.{field['name']}")
            except codegen.UnmappedType:
                return None
            if cs_type is None:
                return None
            reader = (f"Marshal.ReadByte(item, {offset}) != 0" if cs_type == "bool"
                      else f"Marshal.PtrToStructure<{cs_type}>(IntPtr.Add(item, {offset}))")
            out.append((name, cs_type, reader))
        return out

    def copy_function(self, cls: str) -> str | None:
        """The function the model states copies a value of the class or of an
        ancestor (its member `copy`), with a wrapper taking that one value."""
        for owner in [cls] + self.m.ancestors(cls):
            for entry in self.m.om["classes"].get(owner, {}).get("methods", []):
                if entry["ooName"] != "copy" or entry.get("ooExclude"):
                    continue
                signature = codegen.SIGNATURES.get(entry["function"])
                if signature and [t for t, _ in signature[1]] == ["IntPtr"]:
                    return entry["function"]
        return None

    def answered_record(self, entry: dict, values: dict[str, tuple[str, str]]
                        ) -> tuple[str, str] | None:
        """`(type, expression)` of the record holding the values a member answers
        together, as the catalog states it (`methods[].record`,
        `objectModel.records`): each field is the value MEOS writes through the
        parameter it names, or the function's own result, `values` giving the C#
        type and the reader of each by parameter, the result under "". None for
        a member the catalog names no record of."""
        stated = entry.get("record")
        if not stated:
            return None
        rec, fields, reads = stated["name"], [], []
        for field in stated["fields"]:
            key = "" if field.get("result") else codegen.csharp_param_name(field["param"])
            if key not in values:
                raise ValueError(f"{entry['function']}: no value answers the field "
                                 f"{field['name']} of {rec}")
            cs_type, read = values[key]
            fields.append((cs_type, self.field_name(field["name"])))
            reads.append(read)
        if self.row_records.setdefault(rec, fields) != fields:
            raise ValueError(f"{entry['function']}: the record {rec} has other fields elsewhere")
        self.record_docs[rec] = self.m.om["records"][rec]["doc"]
        return rec, f"new {rec}({', '.join(reads)})"

    def row_record_file(self, rec: str, fields: list[tuple[str, str]]) -> str:
        """The record a row of a set-returning function is (#as_rows), its
        fields the columns the catalog states, in their order, or the record of
        values answered together (#answered_record)."""
        members = ", ".join(f"{cs_type} {name}" for cs_type, name in fields)
        return "\n".join([
            "#nullable enable",
            "",
            f"namespace {NAMESPACE}",
            "{",
            f"    /// <summary>{self.record_docs.get(rec) or f'A row of <c>{self.row_of[rec]}</c>.'}</summary>",
            f'    [System.CodeDom.Compiler.GeneratedCode("MEOS.NET.ObjectGen", "{GENERATOR_VERSION}")]',
            f"    public readonly record struct {rec}({members});",
            "}",
            "",
        ])

    def held_struct_file(self, struct: str, fields: list[tuple[str, str, str]]) -> str:
        """A struct holding MEOS values, as the record struct of its fields, and
        the reader of an array of it answered by MEOS (#held_struct_array)."""
        members = ", ".join(f"{cs_type} {name}" for name, cs_type, _r in fields)
        reads = ",\n".join(f"                    {reader}" for _n, _t, reader in fields)
        return "\n".join([
            "#nullable enable",
            "",
            "using System.Runtime.InteropServices;",
            "",
            "using MEOS.NET.Functions;",
            "",
            f"namespace {NAMESPACE}",
            "{",
            f"    /// <summary>The MEOS <c>{struct}</c>, each MEOS value it holds a copy",
            "    /// that outlives the array MEOS answered it in.</summary>",
            f'    [System.CodeDom.Compiler.GeneratedCode("MEOS.NET.ObjectGen", "{GENERATOR_VERSION}")]',
            f"    public readonly record struct {struct}({members})",
            "    {",
            "        /// <summary>The elements of an array MEOS answered, one address each,",
            "        /// read and the array then released with the function made for it.</summary>",
            f"        internal static {struct}[] FromAnswer(IntPtr[] items, Action<IntPtr, int> release)",
            "        {",
            f"            var result = new {struct}[items.Length];",
            "            for (int i = 0; i < items.Length; i++)",
            "            {",
            "                IntPtr item = items[i];",
            f"                result[i] = new {struct}(",
            reads + ");",
            "            }",
            "",
            "            release(items.Length > 0 ? items[0] : IntPtr.Zero, items.Length);",
            "            return result;",
            "        }",
            "    }",
            "}",
            "",
        ])

    def scalar_out_reader(self, pointee: str, where: str) -> tuple[str, int, str] | None:
        """The reader for a scalar MEOS writes through a pointer, from the C#
        type and width codegen.py gives the scalar (#scalar_cs, #scalar_bytes),
        so a typedef the catalog resolves reads as what it resolves to:
        `H3Index *` is a `uint64_t *` and reads as a `ulong`. The spellings
        OUT_PARAM_READERS converts — a timestamp, a date — keep their reader."""
        if not pointee.endswith(" *"):
            return None
        base = pointee[:-2].strip()
        try:
            cs_type = codegen.scalar_cs(base, where)
            size = codegen.scalar_bytes(base, where)
        except codegen.UnmappedType:
            return None
        if cs_type is None or not size or cs_type == "bool":
            return None
        return (cs_type, size, f"Marshal.PtrToStructure<{cs_type}>({{0}})")

    def value_out_reader(self, pointee: str, value: str | None,
                         where: str) -> tuple[str, int, str] | None:
        """The reader for a value of a class held by value (#class_for_value)
        MEOS writes through a pointer: the scalar #scalar_out_reader reads,
        held in that class, as #wrapped_out_reader wraps the address it reads
        in the class a pointer is wrapped in."""
        if value is None or pointee.count("*") != 1:
            return None
        scalar = self.scalar_out_reader(pointee, where)
        if scalar is None:
            return None
        return (value, scalar[1], f"new {value}({scalar[2]})")

    def wrapped_out_reader(self, pointee: str) -> tuple[str, int, str] | None:
        """The reader for a value MEOS writes through a pointer to a pointer.

        The buffer holds the ADDRESS of the value rather than the value, so the
        reader takes that address out of it and wraps it in the class the model
        gives the type — the same wrap a return of that type gets."""
        if not pointee.endswith("**"):
            return None
        cls = self.m.class_for_ctype(pointee[:-1].strip())
        if cls is None:
            return None
        return (cls, 8, f"MEOSFactory.Wrap{cls}(Marshal.ReadIntPtr({{0}}))")

    def map_tuple_return(self, f: dict, wrapper_ret: str) -> tuple[str, str] | None:
        """The C# type and the reader of a call answering SEVERAL arrays: its
        items (#tuple_items), read off what the call answered. An array
        flagging the absent elements of the first (`arrayShape.nulls`: the
        nodata pixels of dumpValues) is read into it, a flagged element null."""
        items = self.tuple_items(f, wrapper_ret)
        if items is None:
            return None
        types, readers, nullable = items
        flags = {(s.get("arrayShape") or {}).get("nulls")
                 for s in f.get("sqlSignatures") or []} - {None}
        outputs = [a["param"] for a in (f.get("shape") or {}).get("outputArrays") or []]
        if flags and outputs == [*flags] and is_scalar(types[0][:-2]) and not nullable:
            element = types[0][:-2]
            value, flag = (r.replace("$", "_answered") for r in readers)
            return (f"{element}?[]",
                    f"$|>{value}.Select((v, i) => i < {flag}.Length && {flag}[i] "
                    f"? ({element}?) null : v).ToArray()")
        # The body evaluates the call once and reads each item off it, so the
        # template carries the two halves apart: the call, then the reads.
        reads = f"({', '.join(r.replace('$', '_answered') for r in readers)})"
        if nullable:
            return (f"({', '.join(types)})?",
                    f"$|>_answered is null ? null : {reads}")
        return (f"({', '.join(types)})", f"$|>{reads}")

    # -- rows -------------------------------------------------------------

    @staticmethod
    def has_rows(f: dict) -> bool:
        """Whether a signature of f states the columns of the rows it answers."""
        return any(s.get("columns") for s in f.get("sqlSignatures") or [])

    @staticmethod
    def sql_name(f: dict, sig: dict) -> str:
        """The SQL name of the function a signature of f states."""
        return sig.get("sqlName") or f.get("sqlfn") or ""

    def class_of_sql_type(self, sql: str) -> str | None:
        """The class whose MEOS type is the SQL type, its name without its
        `T_`, lower-cased: `tint` is TInt."""
        for cls in self.m.classes():
            mt = self.m.meostype.get(cls)
            if mt and mt[2:].lower() == sql:
                return cls
        return None

    def at_or_above(self, above: str, cls: str) -> bool:
        """Whether `above` is the class or one of its ancestors."""
        return above == cls or above in self.m.ancestors(cls)

    def nearest_common(self, a: str, b: str) -> str | None:
        """The nearest class both classes are or descend from."""
        for c in [a] + self.m.ancestors(a):
            if self.at_or_above(c, b):
                return c
        return None

    def row_signatures(self, f: dict, name: str, receiver: int, cls: str) -> list[dict]:
        """The signatures stating the rows a member of the class answers: those
        over the class, a class above it or a class below it, or every one when
        none is over a type of a class (a raster); of these, when they are of
        several SQL functions (`valueCount` and `valuePercent` over
        `raster_value_count`), those of the SQL function the member is named
        as."""
        sigs = [s for s in f.get("sqlSignatures") or [] if s.get("columns")]
        args = [((s.get("args") or [None])[receiver] if receiver >= 0
                 and receiver < len(s.get("args") or []) else None)
                for s in f.get("sqlSignatures") or []]
        classed = any(a and self.class_of_sql_type(a) for a in args)
        out = []
        for s in sigs:
            if receiver < 0 or not classed:
                out.append(s)
                continue
            r = self.class_of_sql_type((s.get("args") or [""])[receiver]
                                       if receiver < len(s.get("args") or []) else "")
            if r and (self.at_or_above(cls, r) or self.at_or_above(r, cls)):
                out.append(s)
        if len({self.sql_name(f, s) for s in out}) > 1:
            out = [s for s in out if self.sql_name(f, s).lower() == name.lower()]
        return out

    def row_name(self, f: dict, sig: dict) -> str:
        """The name of the record a row of the signature is: its SQL type
        (`ret`), each word spelled as the class of that name spells it
        (`int_tstzspanset` is IntTsTzSpanSet), else the SQL name of the
        function when the type is `record` (`jsonbEach` is JsonbEach)."""
        ret = sig.get("ret") or "record"
        if ret == "record":
            n = self.sql_name(f, sig)
            return n[:1].upper() + n[1:]
        spelled = {c.lower(): c for c in self.m.classes()}
        return "".join(spelled.get(w, w[:1].upper() + w[1:]) for w in ret.split("_"))

    @staticmethod
    def field_name(column: str) -> str:
        """The name of the field of a column in the C# idiom: `frame_id` is
        FrameId, `value` is Value."""
        return "".join(part[:1].upper() + part[1:] for part in column.split("_") if part)

    def column_class(self, types: list[str]) -> str | None:
        """The nearest class above the classes of a column's SQL types over the
        signatures (`tint` and `tfloat` give TNumber), or None when one of them
        has no class."""
        common = None
        for t in types:
            cls = self.class_of_sql_type(t)
            if cls is None:
                return None
            common = cls if common is None else self.nearest_common(common, cls)
            if common is None:
                return None
        return common

    def narrowed(self, held: str, item: str, types: list[str]) -> tuple[str, str]:
        """The C# type of a value `item` of the class `held` and how a row
        answers it: as the class of the column when that class is below `held`,
        by a cast where the factory wrapped it in the class of its runtime type,
        else as the column's class sharing the value's owner."""
        narrow = self.column_class(types)
        if narrow is None or narrow == held or not self.at_or_above(held, narrow):
            return (f"{held}?", item)
        if held in DISCRIMINATED:
            return (f"{narrow}?", f"({narrow}?) {item}")
        # The pattern names the value once checked, so the compiler reads it
        # as not null: an element read twice is not known to be the same.
        v = "_v" + "".join(ch for ch in item if ch.isalnum())
        return (f"{narrow}?",
                f"{item} is {held} {v} ? new {narrow}({v}.Ptr, {v}.Handle) : null")

    def answers_class(self, cls: str, entry: dict, f: dict, ret_type: str) -> bool:
        """Whether a static member of ``cls`` whose function is typed as an
        ancestor answers a value of ``cls``, as MEOS.js's ObjectGenerator.ts
        types it: a constructor the model assigns to the class
        (``tfloat_from_base_temp`` of TFloat), or a function whose every SQL
        signature answers the SQL type of the class (``geom_from_ewkt`` answers
        a geometry), the type's name read as #text_writer reads it.  A template
        subtype (TSequence) holds no instance of its own: a sequence is the
        concrete ``<leaf>Seq`` the factory picks."""
        if (ret_type.rstrip("?") not in self.m.ancestors(cls)
                or any(v.get("class") == cls
                       for v in self.m.om["axes"]["subtype"]["values"])):
            return False
        meostype = self.m.meostype.get(cls)
        rets = [s.get("ret") for s in f.get("sqlSignatures") or []]
        return (entry.get("role") == "constructor"
                or bool(rets and meostype
                        and all(r == meostype[2:].lower() for r in rets)))

    def row_pieces(self, f: dict, wrapper_ret: str
                   ) -> tuple[list[str], list[str], bool] | None:
        """The C# type and reader of each array the call answers, as the
        member answering them apart reads them: the items of a tuple
        (#tuple_items), or the one answer."""
        if wrapper_ret.startswith("(") and wrapper_ret.rstrip("?").endswith(")"):
            return self.tuple_items(f, wrapper_ret)
        ret = self.map_return(f, wrapper_ret)
        if ret is None or "|>" in ret[1]:
            return None
        return [ret[0]], [ret[1]], False

    def row_column(self, f: dict, col: dict, types: list[str], pieces: list[str],
                   ret_set: bool) -> tuple[str, str, str | None] | None:
        """The C# type of a column of the rows of f, how row `_i` reads it, and
        the array whose length counts the rows, as the catalog states the
        column's source (`from`): the row's number (`ordinal`); an element of
        the array f answers, a field of it (`field`) or a value of a group of
        its elements (`element`); an element of an output array, or the whole
        of it for the one row of a function answering one."""
        src = col["from"]
        shape = f.get("shape") or {}
        array_ret = shape.get("arrayReturn")
        outputs = [a["param"] for a in shape.get("outputArrays") or []]
        rt = clean(f["returnType"]["canonical"])
        first = 1 if (array_ret or rt not in ("void", "bool")) and len(pieces) > len(outputs) else 0
        i = "_i" if ret_set else "0"
        if src == "ordinal":
            return ("int", f"{i} + 1", None)
        if src == "return":
            k = 0
        elif src in outputs:
            k = first + outputs.index(src)
        else:
            return None
        if k >= len(pieces):
            return None
        var = f"_p{k}"
        piece = pieces[k]
        if not piece.endswith("[]"):
            # A value answered beside the arrays is the one row's.
            if ret_set:
                return None
            cls = piece.rstrip("?")
            if self.m.class_for_ctype(rt) == cls:
                t, e = self.narrowed(cls, var, types)
                return (t, e, None)
            return (piece, var, None)
        elem = piece[:-2]
        if "field" in col:
            struct = (codegen._bare(array_ret["element"]["canonical"])
                      if array_ret else None)
            if struct is None:
                return None
            fname = col["field"]
            if struct in self.held_structs:
                cs = self.field_name(fname)
                hit = [t for n, t, _r in self.held_structs[struct] if n == cs]
                if not hit:
                    return None
                return (hit[0], f"{var}[{i}].{cs}", var)
            if struct in codegen.BY_VALUE_STRUCTS:
                for fd in codegen.STRUCTS[struct]["fields"]:
                    if fd["name"] == fname:
                        try:
                            cs_type = codegen.scalar_cs(fd["canonical"], f"{struct}.{fname}")
                        except codegen.UnmappedType:
                            return None
                        if cs_type is None:
                            return None
                        return (cs_type, f"{var}[{i}].{fname}", var)
            return None
        if "element" in col:
            g = (array_ret or {}).get("groupSize")
            k_el = col["element"]
            idx = (f"_i * {g} + {k_el}" if ret_set and g else
                   None if ret_set else str(k_el))
            if idx is None:
                return None
            read = f"{var}[{idx}]"
            if "offset" in col:
                read = f"{read} + {col['offset']}"
            return (elem, read, None)
        list_column = any(a["param"] == src and a.get("lengthFrom")
                          for a in shape.get("outputArrays") or [])
        if not ret_set and list_column:
            return (piece, var, None)
        held = elem.rstrip("?")
        if elem.endswith("?") and held in self.m.classes():
            t, e = self.narrowed(held, f"{var}[{i}]", types)
            return (t, e, var)
        value = self.column_class(types)
        if value and value in self.m.value_of.values() and elem == value:
            return (value, f"{var}[{i}]", var)
        return (elem, f"{var}[{i}]", var)

    def as_rows(self, cls: str, entry: dict, f: dict, method: Method, receiver: int,
                wrapper_ret: str, call: str) -> Method | None:
        """The member answering the rows of f, as the catalog's signatures over
        the class state them: a list of records, one a row, or the record of
        the one row a signature not `retSet` answers. The record is named as
        #row_name names it, and its fields are the columns, in their order. A
        member over a class whose signatures name several records goes to the
        classes below it, each answering the record its own signatures name."""
        oo = entry["ooName"]
        inherited = entry in self.inherited_rows.get(cls, [])
        if inherited and receiver < 0:
            # A member handed down is a member of the classes whose values it is
            # called on; a template subtype below Temporal is none of them.
            return None
        sigs = self.row_signatures(f, oo, receiver, cls)
        names = sorted({self.row_name(f, s) for s in sigs})
        if len(names) > 1:
            below = [c for c in self.m.classes() if self.m.parent.get(c) == cls]
            for c in below:
                self.inherited_rows.setdefault(c, []).append(entry)
            if not below:
                self.defer(cls, oo, "rows the layer cannot read",
                           f"{f['name']} answers the rows of {', '.join(names)}")
            return None
        if not names:
            # A member a class above hands down answers no row over a class no
            # signature is of.
            if entry not in self.inherited_rows.get(cls, []):
                self.defer(cls, oo, "rows the layer cannot read",
                           f"no signature of {f['name']} states its rows")
            return None
        rec = names[0]
        if rec in self.m.classes():
            self.defer(cls, oo, "rows the layer cannot read",
                       f"the record {rec} of {f['name']} is the name of a class")
            return None
        sig = sigs[0]
        ret_set = bool(sig.get("retSet"))
        got = self.row_pieces(f, wrapper_ret)
        if got is None:
            self.defer(cls, oo, "rows the layer cannot read",
                       f"{f['name']} answers arrays the layer cannot read")
            return None
        types_, readers, nullable = got
        fields: list[tuple[str, str]] = []
        reads: list[str] = []
        counted = None
        for k, col in enumerate(sig["columns"]):
            types = []
            for s in sigs:
                other = (s.get("columns") or [])[k] if k < len(s.get("columns") or []) else {}
                if other.get("name") != col["name"] or other.get("from") != col["from"]:
                    self.defer(cls, oo, "rows the layer cannot read",
                               f"the columns of {rec} differ between its signatures")
                    return None
                types.append(other.get("type"))
            got_col = self.row_column(f, col, types, types_, ret_set)
            if got_col is None:
                self.defer(cls, oo, "rows the layer cannot read",
                           f"column {col['name']} of {rec} from {f['name']}")
                return None
            cs_type, read, array = got_col
            fields.append((cs_type, self.field_name(col["name"])))
            reads.append(read)
            counted = counted or array
        # A struct MEOS answers whose fields are the columns is the record
        # itself, named as MEOS names it: the `GeomVal` of `geomval`.
        same = [st for st, fs in self.held_structs.items()
                if st.lower() == rec.lower() and [(t, n) for n, t, _r in fs] == fields]
        if same:
            rec = same[0]
        known = self.row_records.get(rec)
        if known is not None and known != fields:
            self.defer(cls, oo, "rows the layer cannot read",
                       f"the record {rec} has other fields elsewhere")
            return None
        if ret_set and counted is None:
            self.defer(cls, oo, "rows the layer cannot read",
                       f"no column of {rec} from {f['name']} is an array")
            return None
        if not same:
            self.row_records[rec] = fields
        self.row_of[rec] = (self.sql_name(f, sig) if (sig.get("ret") or "record") == "record"
                            else sig["ret"])

        item = "_answered.Value" if nullable else "_answered"
        lines = []
        if nullable:
            lines += ["            if (_answered is null)", "            {",
                      "                return null;", "            }", ""]
        for k, reader in enumerate(readers):
            if any(f"_p{k}" in r for r in reads):
                # A struct MEOS answers is named by its namespace, which a
                # record of the same name (`ValueCount`) shadows here.
                reader = reader.replace("ToStructArray<", "ToStructArray<MEOS.NET.Structures.")
                lines.append(f"            var _p{k} = {reader.replace('$.Value', item).replace('$', '_answered')};")
        make = f"new {rec}({', '.join(reads)})"
        if ret_set:
            g = (f.get("shape") or {}).get("arrayReturn", {}).get("groupSize")
            n = f"{counted}.Length / {g}" if g and any("element" in c for c in sig["columns"]) else f"{counted}.Length"
            lines += [f"            var _rows = new List<{rec}>({n});",
                      f"            for (int _i = 0; _i < {n}; _i++)",
                      "            {",
                      f"                _rows.Add({make});",
                      "            }",
                      "",
                      "            return _rows;"]
            ret_type = f"List<{rec}>"
        else:
            lines.append(f"            return {make};")
            ret_type = rec
        if nullable:
            ret_type += "?"
        method.ret = ret_type
        method.body = f"{call}|>"
        method.rows = lines
        method.out_params = []
        return method

    def tuple_items(self, f: dict, wrapper_ret: str
                    ) -> tuple[list[str], list[str], bool] | None:
        """The C# type and reader of each item of a call answering SEVERAL
        arrays, the reader spelling what the call answered as ``$``, and whether
        the call may answer none.

        MEOS answers the primary array through the return and each parallel one
        through a pointer it fills, and the wrapper already hands them over as
        one tuple. Each item is then read the way a return of its own type is:
        an array of MEOS values wraps element by element, an array of instants
        reads as instants, and an array of plain scalars is handed on."""
        shape = f.get("shape") or {}
        # A value MEOS answers beside the arrays it fills, with no array taking
        # the return (`tpoint_as_mvtgeom`: the geometry in the tile, then the
        # times of its points), is the first item, as codegen.py
        # #_emit_outputs_wrapper hands it over; the wrapper answers null where
        # MEOS answers NULL, and so does the method.
        nullable = wrapper_ret.endswith("?")
        tuple_ret = wrapper_ret.rstrip("?")
        array_ret = shape.get("arrayReturn")
        first = ((array_ret.get("element") or {}).get("canonical") if array_ret
                 else f["returnType"]["canonical"])
        params = {p["name"]: p["canonical"] for p in f.get("params", [])}
        slots = {p["name"]: p for p in f.get("params", [])}
        # `TYPE **bins` is an out-ARRAY of `TYPE`, so two stars come off: one
        # for the handle MEOS writes through, one for the array itself.
        c_types = [first] + [
            clean(params.get(a["param"], "")).rstrip("* ").strip()
            for a in shape.get("outputArrays") or []]
        # Whether each item is one block of values (#is_block), read off the
        # C type codegen.py walks it as: the return, then each out-array.
        blocks = [bool(array_ret) and self.is_block(f["returnType"]["canonical"])] + [
            self.is_block(slots.get(a["param"], {}).get("canonical", ""))
            for a in shape.get("outputArrays") or []]
        # The class each item's values are held in by value, if any.
        values = [self.m.class_for_value(f["returnType"])] + [
            self.m.class_for_value(slots.get(a["param"]))
            for a in shape.get("outputArrays") or []]
        pieces = [p.strip() for p in tuple_ret[1:-1].split(",")]
        if len(pieces) != len(c_types) or not all(c_types):
            return None
        item = "$.Value.Item{}" if nullable else "$.Item{}"
        types, readers = [], []
        for i, (piece, c_type) in enumerate(zip(pieces, c_types)):
            if i == 0 and not array_ret:
                mapped = self.map_value_item(piece, clean(c_type), item.format(1),
                                             values[i])
            else:
                mapped = self.map_array_item(piece, clean(c_type), item.format(i + 1),
                                             values[i], blocks[i])
            if mapped is None:
                return None
            types.append(mapped[0])
            readers.append(mapped[1])
        return types, readers, nullable

    def map_value_item(self, piece: str, c_type: str, item: str,
                       value: str | None = None) -> tuple[str, str] | None:
        """The value item of an answered tuple, read as #map_return reads a
        value of its own: a MEOS value wraps into its class, a value of a class
        held by value is that class, a scalar is handed on."""
        if piece == "IntPtr":
            cls = self.m.class_for_ctype(c_type)
            return (f"{cls}?", f"MEOSFactory.Wrap{cls}({item})") if cls else None
        if value and is_scalar(piece):
            return (value, f"new {value}({item})")
        if is_scalar(piece):
            return (piece, item)
        return None

    def map_array_item(self, piece: str, c_type: str, item: str,
                       value: str | None = None,
                       block: bool = False) -> tuple[str, str] | None:
        """One item of an answered tuple: its C# type and how it is read, the
        values of one block sharing its owner as #map_return wraps them."""
        if value and piece.endswith("[]") and is_scalar(piece[:-2]):
            return (f"{value}[]", f"Array.ConvertAll({item}, v => new {value}(v))")
        if piece == "IntPtr[]":
            cls = (self.m.class_for_ctype(c_type)
                   or self.m.class_for_ctype(f"{c_type} *"))
            wrap = "Block" if block else "Array"
            return (f"{cls}?[]", f"MEOSFactory.Wrap{cls}{wrap}({item})") if cls else None
        if c_type == "TimestampTz" and piece == "long[]":
            return ("DateTime[]", f"MEOSConvert.ToDateTimeArray({item})")
        if c_type == "Timestamp" and piece == "long[]":
            return ("DateTime[]", f"MEOSConvert.ToUnzonedDateTimeArray({item})")
        if c_type == "DateADT" and piece == "int[]":
            return ("DateOnly[]", f"MEOSConvert.ToDateOnlyArray({item})")
        if piece.endswith("[]") and is_scalar(piece[:-2]):
            return (piece, item)
        return None

    def value_struct(self, c_type: str) -> str | None:
        """The struct a single pointer to a scalar-only struct carries.

        MEOS hands such a value over through a pointer, but nothing about it is
        opaque: the catalog states its whole layout and no class stands for it,
        so the layer carries the value rather than the address."""
        base = clean(c_type)
        base = base[:-1].strip() if base.endswith("*") else base
        base = base[:-1].strip() if base.endswith("*") else base
        return base if base in codegen.BY_VALUE_STRUCTS else None

    def enum_text(self, c: str) -> dict | None:
        """The text pair of an enumeration slot whose two functions the flat
        surface emits, or None, as #flatText of MEOS.js's
        codegen/ObjectGenerator.ts reads it: a pair the flat surface lacks
        leaves the slot the C# enum. A slot with a pair takes and answers its
        values as the SQL functions do, as text, through MEOS's own functions,
        and the binding names no value on its own. It reads the catalog as
        #value_struct beside it does."""
        text = self.m.enum_text.get(c)
        if text and text["name"] in codegen.SIGNATURES and text["fromString"] in codegen.SIGNATURES:
            return text
        return None

    def map_param(self, c_type: str, cs_type: str, name: str,
                  value: str | None = None) -> tuple[str, str] | None:
        """``(csharp_type, argument expression)`` for one parameter, or None.

        `value` is the class the parameter's value is held in by value
        (#class_for_value): the caller passes that class and the call the
        scalar it holds, as a pointer's class passes its `Ptr`."""
        c = clean(c_type)
        if value and "*" not in c and is_scalar(cs_type):
            return (value, f"{name}.value")
        if c == "TimestampTz":
            return ("DateTime", f"MEOSConvert.ToTimestampTz({name})")
        if c == "Timestamp":
            return ("DateTime", f"MEOSConvert.ToTimestamp({name})")
        if c == "DateADT":
            return ("DateOnly", f"MEOSConvert.ToDateADT({name})")
        text = self.enum_text(c) if c in codegen.ENUM_TYPES else None
        if text:
            return ("string", f"Meos.{codegen.public_name(text['fromString'])}({name})")
        if c in codegen.ENUM_TYPES:
            # The wrapper takes the enum's value as an int, and the catalog
            # already names every enum the surface uses — so a method takes the
            # C# enum whichever one it is, rather than the one enum the layer
            # was told about.
            return (c, f"(int) {name}")
        if is_scalar(cs_type):
            return (cs_type, name)
        if cs_type == "string":
            return ("string", name)
        cls = self.m.class_for_ctype(c)
        if cls and cs_type == "IntPtr":
            # A null value is a null pointer: MEOS answers its error for an argument
            # it needs, and reads one whose NULL has a meaning (`shape.nullable`).
            return (cls, f"{name}?.Ptr ?? IntPtr.Zero")
        # An UNTYPED pointer stays untyped: MEOS states nothing about what it
        # points at, so the layer states nothing either and the caller hands
        # over the pointer of the value it means — the `Ptr` every wrapped
        # instance publishes. GoMEOS answers the same shape with
        # `unsafe.Pointer`.
        if c == "void *" and cs_type == "IntPtr":
            return ("IntPtr", name)
        struct = self.value_struct(c)
        if struct and cs_type == "IntPtr":
            return (struct, scratch(name))
        return None

    # -- ownership --------------------------------------------------------

    # -- what releases a value: the catalog's `release` -----------------

    def class_release(self, cls: str) -> str | None:
        """The function releasing a value of the class, where the catalog states
        (#Model.release_of): meos_free, rtree_free, sptree_free, skiplist_free, a
        cursor's close; the generated wrapper takes the value alone and answers
        nothing. None for one the catalog states no release of (#unreleased)."""
        release = self.m.release_of(cls)
        if release is None:
            return None
        signature = codegen.SIGNATURES.get(release)
        if signature and signature[0] == "void" and [t for t, _ in signature[1]] == ["IntPtr"]:
            return release
        return None

    def unreleased(self, cls: str) -> bool:
        """Whether the catalog states no release of a value of the class whole
        (#Model.release_of answers None for its C type): such a value is left
        unreleased, as MEOS-API's parser/ownership.py states for a struct without
        a body or a value no single function frees."""
        return cls in self.m.ctype and self.m.release_of(cls) is None

    def is_release(self, cls: str, entry: dict) -> bool:
        """Whether the member is the function the catalog states releases a
        value of the class (#class_release): called by the user, it releases the
        value through the owner (#MEOSObject.Dispose)."""
        return entry["function"] == self.class_release(cls)

    def borrowed_args(self, f: dict, static: bool, at: int) -> list[str]:
        """The arguments the answer reads until it is released, as the catalog
        states them (`params[].ownership` "borrowed", the `@borrowed` tag of a
        @param entry): `rtree_nn_cursor_open_span` stores its `rtree` in the cursor,
        so the cursor's owner holds the tree's until it closes
        (#MEOSObject.Keeping). `this` for the receiver, else the parameter."""
        out = []
        for i, p in enumerate(f.get("params") or []):
            if p.get("ownership") == "borrowed":
                out.append("this" if not static and i == at
                           else ident(codegen.csharp_param_name(p["name"])))
        return out

    # The parameter roles the catalog states (`params[].ownership`, MEOS-API's
    # parser/ownership.py): an argument the call frees (`freed`), or one the
    # result replaces (`replaced`), is the call's after it, so its owner gives
    # it up (#MEOSObject.Relinquish); one modified in place (`mutated`) stays
    # its owner's.
    TAKEN = ("freed", "replaced")

    def taken_params(self, f: dict) -> list[str]:
        """The C names of the parameters the call takes (#TAKEN)."""
        return [p["name"] for p in f.get("params") or [] if p.get("ownership") in self.TAKEN]

    def takes_an_array(self, f: dict) -> bool:
        """Whether the call takes the values of an array it is handed
        (`tinstant_make_free` frees its instants): the object layer leaves it in
        the flat layer, an array argument being values the caller still holds."""
        arrays = {a["param"] for a in (f.get("shape") or {}).get("inputArrays") or []}
        return any(n in arrays for n in self.taken_params(f))

    @staticmethod
    def hold_line(method: Method) -> str | None:
        """The statement holding, for the call, the owner of every value whose
        pointer the method hands MEOS (#MEOSHold): a value whose last use is
        reading its pointer may otherwise be collected, and its owner release
        it, while MEOS still reads it."""
        if not method.held:
            return None
        if len(method.held) <= 3 and not any(h.startswith("..") for h in method.held):
            held = ", ".join(method.held)
        else:
            held = f"[{', '.join(method.held)}]"
        return f"            using var _held = MEOSHold.Of({held});"

    # -- emission ---------------------------------------------------------

    def method_for(self, cls: str, entry: dict) -> Method | None:
        oo = entry["ooName"]
        fname = entry["function"]
        f = self.m.functions.get(fname)
        if f is None:
            self.defer(cls, oo, "function absent from the catalog",
                       f"no catalog function {fname}")
            return None
        if self.takes_an_array(f):
            self.defer(cls, oo, "takes the values of an array it is handed",
                       f"{fname} frees or replaces the values of an array argument")
            return None
        if self.is_release(cls, entry):
            # The release the owner calls (#class_release): called by the user,
            # it releases the value through the owner, which then does not
            # free it a second time.
            method = Method(pascal(oo), "void", [], "this.Dispose()", False)
            method.lines = [
                "        {",
                "            this.Dispose();",
                "        }",
            ]
            return method
        signature = codegen.SIGNATURES.get(fname)
        if signature is None:
            self.defer(cls, oo, "no emitted wrapper",
                       f"{fname} has no emitted wrapper")
            return None
        wrapper_ret, wrapper_params = signature
        c_by_name = {
            (codegen.csharp_param_name(p["name"]) if p["name"] else "arg"): p["canonical"]
            for p in f.get("params", [])
        }
        # The class each parameter's value is held in by value, if any.
        value_by_name = {
            (codegen.csharp_param_name(p["name"]) if p["name"] else "arg"):
                self.m.class_for_value(p)
            for p in f.get("params", [])
        }
        by_value = cls in self.m.value_of.values()

        # An array ARGUMENT is one parameter to the caller and two to MEOS, the
        # pointer and its length. Which parameters those are is the catalog's to
        # say — `shape.inputArrays` names each array, the parameter its length
        # comes from and its element type — so the layer reads it rather than
        # matching a length by its name, which the surface spells eight ways.
        input_arrays = (f.get("shape") or {}).get("inputArrays") or []
        counted = {codegen.csharp_param_name(a["param"]): a["element"]["canonical"]
                   for a in input_arrays}
        # The parameters MEOS accepts as NULL, as the catalog states them.
        nullable = {codegen.csharp_param_name(n)
                    for n in (f.get("shape") or {}).get("nullable") or []}
        blocks, block_parts = self.blocks_of(f, c_by_name, nullable)
        if blocks is None:
            self.defer(cls, oo, "argument needs a class", block_parts)
            return None
        # What a block lays out is the block's own, so no part of one is an
        # array counted beside it.
        input_arrays = [a for a in input_arrays
                        if codegen.csharp_param_name(a["param"]) not in blocks
                        and codegen.csharp_param_name(a["param"]) not in block_parts]
        recv_ctype = self.m.ctype.get(cls)

        # The receiver is the parameter the method is called on: the first, or
        # the second for an operator the model reflects onto its right operand
        # (`receiver: right`). An operator the model makes static (`receiver:
        # none`, an operation with no SQL commutator onto its right operand) has
        # none and takes its operands in SQL order: `sub_float_tfloat` is the
        # static `TFloat.Sub(double, TFloat)`, beside the instance `Sub` of its
        # forward overloads.
        operator = entry.get("role") == "operator"
        no_receiver = operator and entry.get("receiver") == "none"
        at = 1 if entry.get("receiver") == "right" else 0
        params = list(wrapper_params)
        static = True
        args: list[str] = []
        if no_receiver:
            pass
        # A class held by value receives its own value rather than a pointer
        # to it (#class_for_value).
        elif (len(params) > at
                and (clean(c_by_name.get(params[at][1], "")) == f"{recv_ctype} *"
                     or (by_value and value_by_name.get(params[at][1]) == cls
                         and "*" not in c_by_name.get(params[at][1], "")))):
            static = False
            params = params[:at] + params[at + 1:]
        elif operator:
            received = (clean(c_by_name.get(params[at][1], ""))
                        if len(params) > at else "nothing")
            self.defer(cls, oo, "argument needs a class",
                       f"{fname} takes its receiver as {received}, "
                       f"which is no {cls}")
            return None
        # The other operand of an operator, typed as the class its SQL
        # signatures instantiate it to (`otherClass`), where that class is below
        # the one its C type maps to: `acontains_geo_tcbuffer` takes a TCbuffer
        # rather than any Temporal, so the overloads of one name differ in what
        # they take as they do in SQL.
        other = (wrapper_params[1 - at][1]
                 if operator and len(wrapper_params) > 1 else None)

        # A `size_t *` out-parameter states the LENGTH of the buffer the call
        # answers. It leaves the C# signature — a byte array and a string each
        # carry their own length — and the buffer MEOS writes it into is
        # allocated for the call.
        out_params = (f.get("shape") or {}).get("outParams") or []
        length_out = next(
            (codegen.csharp_param_name(p["name"]) for p in f.get("params", [])
             if p["name"] in out_params and clean(p["canonical"]) == "size_t *"), None)
        if length_out:
            out_params = [o for o in out_params
                          if codegen.csharp_param_name(o) != length_out]
        # The flat wrapper of a string reads that length itself
        # (#_emit_sized_string), so the call has no buffer to allocate here.
        if codegen.string_size_out(f):
            length_out = None

        # An out-parameter is a value MEOS answers, so every one of them is read
        # back and none appears in the C# signature.  A `bool` return alongside
        # them is MEOS saying whether the values exist rather than an answer of
        # its own, so the method answers them or nothing; any other return is an
        # answer and stands beside them.
        # An out-parameter the flat wrapper already answers — the array it fills
        # and that array's count — is gone from the wrapper's own signature, and
        # what the wrapper answers is not the object layer's to read again.
        taken = {pname for _t, pname in params}
        out_params = [o for o in out_params
                      if codegen.csharp_param_name(o) in taken]
        # A by-pointer count says the call answers a NUMBER of things, so an
        # out-parameter beside one holds as many as it states — `jsonb_each`
        # fills its `Jsonb **values` with one pointer per member of the object.
        # Reading such a parameter as a single value allocates room for one and
        # takes what MEOS wrote first for the whole answer.
        if any(p["name"] == "count" and clean(p["canonical"]) == "int *"
               for p in f.get("params", [])):
            out_params = []

        # And a pointer to a MEOS value is the value itself, handed over for the
        # call to fill — `rtree_search_span(..., MeosArray *result)` takes the array
        # it appends to.  What MEOS WRITES THROUGH the pointer is a scalar, or a
        # value whose address it states (`T **`); those are its answers, and the
        # rest stay ordinary arguments.
        result_outs = []
        for name in out_params:
            pointee = clean(next(
                (p["canonical"] for p in f.get("params", [])
                 if p["name"] == name), ""))
            reader = (OUT_PARAM_READERS.get(pointee)
                      or self.wrapped_out_reader(pointee)
                      or self.value_out_reader(
                          pointee, value_by_name.get(codegen.csharp_param_name(name)),
                          f"{fname} parameter {name}")
                      or self.scalar_out_reader(pointee, f"{fname} parameter {name}"))
            if reader:
                result_outs.append((codegen.csharp_param_name(name), reader))
        answers_existence = clean(f["returnType"]["canonical"]) == "bool" and result_outs
        no_answer = (f.get("shape") or {}).get("noAnswerTest")
        if no_answer and no_answer.get("op") not in ("<", "=="):
            raise ValueError(f"{fname}: shape.noAnswerTest states the operator "
                             f"{no_answer.get('op')!r}, which the layer cannot read")

        if length_out and clean(f["returnType"]["canonical"]) == "uint8_t *":
            ret = ("byte[]?", "$")
        else:
            ret = self.map_return(f, wrapper_ret)
        if ret is None:
            self.defer(cls, oo, "return needs a class",
                       f"return {clean(f['returnType']['canonical'])} needs wrapping")
            return None
        ret_type, ret_expr = ret
        if (entry.get("record") and not result_outs and wrapper_ret.startswith("(")
                and "|>" in ret_expr):
            # The arrays the catalog names a record of are that record, each
            # keyed by the parameter MEOS fills it through (#answered_record).
            types, readers, absent = self.tuple_items(f, wrapper_ret)
            keys = [""] + [codegen.csharp_param_name(a["param"])
                           for a in f["shape"]["outputArrays"]]
            rec, made = self.answered_record(entry, {
                k: (t, r.replace("$", "_answered"))
                for k, t, r in zip(keys, types, readers)})
            ret_type = rec + ("?" if absent else "")
            ret_expr = f"$|>{'_answered is null ? null : ' if absent else ''}{made}"
        if f.get("ownership") == "borrowed" and "MEOSFactory.Wrap" in ret_expr:
            # The catalog states MEOS keeps the answer (`ownership` borrowed):
            # a value of this layer is one its owner releases, so it stays in
            # the flat layer.
            self.defer(cls, oo, "answers a value MEOS keeps",
                       f"{fname} answers a value MEOS keeps")
            return None
        if static and self.answers_class(cls, entry, f, ret_type):
            # The factory wraps the pointer in the class its header names, so
            # only the declared type narrows from the struct's root to it.
            ret_type = f"{cls}?"
            ret_expr = f"({ret_type}) {ret_expr}"

        # The length is the array's own, so it leaves the C# signature.  Arrays
        # the catalog gives ONE length are read in parallel and counted once, so
        # the method takes the length from the first of them and states that the
        # rest agree — nothing in MEOS can see a shorter one, and it reads past
        # the end of it.
        null_arrays = nullable & counted.keys()
        null_elements = {codegen.csharp_param_name(p["name"])
                         for p in f["params"] if p.get("nullableElements")}
        count_of: dict[str, list[str]] = {}
        for a in input_arrays:
            count_of.setdefault(
                codegen.csharp_param_name(a["lengthFrom"]["name"]), []).append(
                    codegen.csharp_param_name(a["param"]))

        if answers_existence:
            # The `bool` is not an answer: what MEOS wrote is.
            answered = ", ".join(r[0] for _n, r in result_outs)
            ret_type = (f"{answered}?" if len(result_outs) == 1
                        else f"({answered})?")
            ret_expr = "$"
        elif result_outs:
            # The return is an answer of its own and the out-parameters stand
            # beside it, in the order MEOS declares them.
            ret_type = ", ".join([ret_type] + [r[0] for _n, r in result_outs])
            ret_type = f"({ret_type})"
        elif no_answer and is_scalar(wrapper_ret):
            # The catalog states the scalar that answers nothing
            # (`shape.noAnswerTest`): the -1 of a three-valued predicate, the 0
            # of an invalid cell. That value is no answer, so the method answers
            # null there, as it answers null for a `bool` saying MEOS wrote none.
            test = (f"< {no_answer['value']}" if no_answer["op"] == "<"
                    else f"{no_answer['value']}")
            ret_type = f"{ret_type}?"
            ret_expr = (f"$ switch {{ {test} => ({ret_type}) null, "
                        f"var _answered => {ret_expr.replace('$', '_answered')} }}")

        sig: list[tuple[str, str]] = []
        arrays: list[tuple[str, str]] = []
        scalar_arrays: list[str] = []
        contiguous: list[tuple[str, int]] = []
        written: list[tuple[str, str]] = []
        structs: list[tuple[str, str]] = []
        held: list[str] = [] if static or by_value else ["this"]
        for cs_type, pname in params:
            if any(pname == n for n, _r in result_outs):
                args.append(scratch(pname))
                continue
            if pname == length_out:
                args.append(scratch(pname))
                continue
            if pname in blocks:
                block = blocks[pname]
                sig.append((block["type"], pname))
                args.append(scratch(pname))
                continue
            if pname in block_parts:
                args.append(block_parts[pname])
                continue
            if pname in count_of:
                cast = "" if cs_type == "int" else f"({cs_type}) "
                # An array MEOS always reads states the count before one it takes
                # as NULL, which states no elements when it is null.
                first = min(count_of[pname], key=null_arrays.__contains__)
                args.append(f"{cast}({first}?.Length ?? 0)" if first in null_arrays
                            else f"{cast}{first}.Length")
                continue
            if pname in counted:
                pointee = clean(counted[pname])
                # An array the catalog states MEOS accepts as NULL takes null,
                # which crosses as a null pointer.
                opt = "?" if pname in null_arrays else ""
                spread = (f".. {ident(pname)} ?? []" if opt
                          else f".. {ident(pname)}")
                element = self.m.class_for_ctype(pointee)
                if element is not None:
                    item = "?" if pname in null_elements else ""
                    sig.append((f"{element}{item}[]{opt}", pname))
                    arrays.append((pname, element))
                    args.append(f"{scratch(pname)}.AddrOfPinnedObject()")
                    held.append(spread)
                    continue
                # An element that is a struct VALUE rather than a pointer to one
                # — `spanset_make(Span *spans, int count)` — is an array MEOS
                # reads at the struct's own stride, the size codegen.py walks a
                # returned array of it by (#struct_layout). Each element is the
                # value the caller's handle points at, so its bytes are gathered
                # one after another.
                value = self.m.class_for_ctype(f"{pointee} *")
                stride = self.struct_stride(pointee)
                if value is not None and stride:
                    sig.append((f"{value}[]{opt}", pname))
                    contiguous.append((pname, stride))
                    args.append(scratch(pname))
                    held.append(spread)
                    continue
                # A struct no class stands for, of scalars and strings —
                # `PCDimensionSpec { const char *name; ...; int32_t position;
                # ...; double scale; ... }` — is passed as the C# values of its
                # fields, laid out at the offsets the catalog records
                # (#written_struct).
                if self.written_struct(pointee) is not None:
                    sig.append((f"{pointee}[]{opt}", pname))
                    written.append((pname, pointee))
                    args.append(scratch(pname))
                    continue
                # A scalar element is the array itself: the values need no
                # gathering, so what is pinned is the caller's own array. An
                # element held by value in a class (#class_for_value) is that
                # class, a struct of the one scalar, laid out as the scalar is,
                # so its array is pinned the same way.
                scalar = codegen.scalar_cs(
                    pointee, f"{fname} parameter {pname} (array element)")
                if scalar is not None:
                    sig.append((f"{value_by_name.get(pname) or scalar}[]{opt}", pname))
                    scalar_arrays.append(pname)
                    args.append(f"{scratch(pname)}.AddrOfPinnedObject()")
                    continue
                self.defer(cls, oo, "argument needs a class",
                           f"argument {pname} is an array of "
                           f"{pointee}, which has no class")
                return None
            mapped = self.map_param(c_by_name.get(pname, ""), cs_type, pname,
                                    value_by_name.get(pname))
            if mapped is None:
                self.defer(cls, oo, "argument needs a class",
                           f"argument {pname} of type "
                           f"{clean(c_by_name.get(pname, cs_type))} needs marshalling")
                return None
            typed = mapped[0]
            refined = entry.get("otherClass")
            if (pname == other and refined and refined != typed
                    and typed in self.m.ancestors(refined)):
                typed = refined
            arg = mapped[1]
            # A parameter the catalog states MEOS accepts as NULL
            # (`shape.nullable`, from its @nullable) is typed to take null, as
            # #nullableParam of MEOS.js's codegen/ObjectGenerator.ts types it: a
            # class passes a null pointer, a value struct no block.
            is_struct = arg == scratch(pname) and self.value_struct(c_by_name.get(pname, ""))
            is_handle = arg == f"{pname}?.Ptr ?? IntPtr.Zero"
            if pname in nullable and (is_handle or is_struct):
                typed += "?"
            sig.append((typed, pname))
            args.append(arg)
            if is_handle:
                held.append(ident(pname))
            if is_struct:
                structs.append((pname, typed))

        if not static:
            # Every other parameter gave the call one argument in its own place,
            # so the receiver's goes back where the wrapper takes it.
            args.insert(at, "this.value" if by_value else "this.Ptr")
        call = f"Meos.{codegen.public_name(fname)}({', '.join(args)})"
        outs = [(name, size, reader.format(scratch(name)))
                for name, (_t, size, reader) in result_outs]
        body = ret_expr.replace("$", call)
        record = None
        if result_outs:
            # The values the catalog names a record of are that record.
            answers = {} if answers_existence else {"": (ret[0], ret_expr.replace("$", "_answered"))}
            answers.update((n, (r[0], read)) for (n, r), (_n, _s, read) in zip(result_outs, outs))
            record = self.answered_record(entry, answers)
            if record:
                ret_type = record[0] + ("?" if answers_existence else "")
        kept = self.borrowed_args(f, static, at)
        if kept and not result_outs:
            # The answer reads these arguments until it is released
            # (#borrowed_args), so its owner holds theirs until then.
            body = f"MEOSObject.Keeping({body}, [{', '.join(kept)}])"
        if result_outs and not answers_existence:
            # The call is made once and its own answer read beside the values it
            # wrote, so the template carries the two halves apart.
            read = ", ".join([ret_expr.replace("$", "_answered")]
                             + [reader for _n, _s, reader in outs])
            body = f"{call}|>{record[1] if record else f'({read})'}"
        method = Method(pascal(oo), ret_type, sig, body, static,
                        arrays, outs, structs, scalar_arrays, length_out,
                        ret_type == "byte[]?",
                        [names for names in count_of.values() if len(names) > 1],
                        contiguous)
        method.record = record[1] if record else None
        method.written = written
        method.blocks = list(blocks.items())
        method.held = held
        method.null_arrays = null_arrays
        method.null_elements = null_elements
        names = [p["name"] for p in f.get("params") or []]
        for n in self.taken_params(f):
            i = names.index(n)
            method.taken.append("this" if not static and i == at
                                else ident(codegen.csharp_param_name(n)))
            when = f["params"][i].get("ownershipWhen")
            if when:
                method.taken_when[method.taken[-1]] = ident(codegen.csharp_param_name(when))
        if method.taken and (method.out_params or method.length_out or "|>" in method.body):
            self.defer(cls, oo, "takes an argument, its answer read beside others",
                       f"{fname} takes an argument and its body reads more than its answer")
            return None
        if self.has_rows(f):
            # The arrays MEOS answers in step are the columns of rows, so the
            # member answers the rows (#as_rows).
            if method.taken or result_outs or kept:
                self.defer(cls, oo, "rows the layer cannot read",
                           f"{fname} answers rows beside other values")
                return None
            return self.as_rows(cls, entry, f, method, -1 if static else at,
                                wrapper_ret, call)
        return method

    def written_struct(self, struct: str) -> tuple[int, list[tuple[str, str, int, str]]] | None:
        """`(bytes, fields)` of a struct of scalars and strings a function reads,
        each field `(C# name, C# type, offset, writer kind)`, or None.

        MEOS reads such a struct in place, so the binding writes each field at
        the offset the catalog records: a string as a UTF-8 copy the call
        holds and frees after it (a null as NULL), a bool as one byte, any
        other scalar at its own width. The struct is recorded so the layer
        declares it (#written_struct_file)."""
        if (struct not in codegen.STRUCTS or struct in codegen.BY_VALUE_STRUCTS
                or self.m.class_for_ctype(f"{struct} *") is not None):
            return None
        size = codegen.STRUCTS[struct].get("sizeBytes") or self.struct_stride(struct)
        if not size:
            return None
        fields = []
        for field in codegen.STRUCTS[struct]["fields"]:
            offset = field["offset_bits"] // 8
            name = "".join(part[:1].upper() + part[1:]
                           for part in field["name"].split("_") if part)
            canonical = codegen._bare(field["canonical"])
            if canonical == "char *":
                fields.append((name, "string", offset, "string"))
                continue
            try:
                cs_type = codegen.scalar_cs(canonical, f"{struct}.{field['name']}")
            except codegen.UnmappedType:
                return None
            if cs_type is None:
                return None
            fields.append((name, cs_type, offset, "bool" if cs_type == "bool" else "scalar"))
        self.written_structs[struct] = (size, fields)
        return size, fields

    def written_struct_file(self, struct: str, size: int,
                            fields: list[tuple[str, str, int, str]]) -> str:
        """A struct of scalars and strings MEOS reads, as the record struct of
        its fields, and the writer of an array of it (#written_struct)."""
        members = ", ".join(f"{cs_type} {name}" for name, cs_type, _o, _k in fields)
        writes = []
        for name, cs_type, offset, kind in fields:
            if kind == "string":
                writes += [
                    f"                IntPtr _{name} = value.{name} is null ? IntPtr.Zero",
                    f"                    : Marshal.StringToCoTaskMemUTF8(value.{name});",
                    f"                strings.Add(_{name});",
                    f"                Marshal.WriteIntPtr(item, {offset}, _{name});",
                ]
            elif kind == "bool":
                writes.append(f"                Marshal.WriteByte(item, {offset}, "
                              f"(byte) (value.{name} ? 1 : 0));")
            else:
                writes.append(f"                Marshal.StructureToPtr(value.{name}, "
                              f"IntPtr.Add(item, {offset}), false);")
        return "\n".join([
            "#nullable enable",
            "",
            "using System.Runtime.InteropServices;",
            "",
            f"namespace {NAMESPACE}",
            "{",
            f"    /// <summary>The MEOS <c>{struct}</c>, as the values of its fields.</summary>",
            f'    [System.CodeDom.Compiler.GeneratedCode("MEOS.NET.ObjectGen", "{GENERATOR_VERSION}")]',
            f"    public readonly record struct {struct}({members})",
            "    {",
            "        /// <summary>The values laid out one after another as MEOS reads",
            "        /// them, each string a copy added to <paramref name=\"strings\"/>,",
            "        /// which the caller frees with the block after the call.</summary>",
            f"        internal static IntPtr ToBlock({struct}[] values, List<IntPtr> strings)",
            "        {",
            f"            IntPtr block = Marshal.AllocHGlobal({size} * Math.Max(values.Length, 1));",
            "            for (int i = 0; i < values.Length; i++)",
            "            {",
            f"                IntPtr item = IntPtr.Add(block, i * {size});",
            f"                {struct} value = values[i];",
        ] + writes + [
            "            }",
            "",
            "            return block;",
            "        }",
            "    }",
            "}",
            "",
        ])

    def struct_stride(self, c_type: str) -> int | None:
        """The bytes one value of a catalog struct takes in an array of them,
        as codegen.py lays it out (#struct_layout), or None for no struct."""
        try:
            base = codegen.resolve(c_type, "array element")
        except codegen.UnmappedType:
            return None
        if base not in codegen.STRUCTS:
            return None
        return codegen.struct_layout(base)[0]

    def blocks_of(self, f: dict, c_by_name: dict[str, str], nullable: set[str]
                  ) -> tuple[dict[str, dict] | None, dict[str, str] | str]:
        """The blocks of rows a function takes, laid out for MEOS as
        #written_struct lays out an array of structs, and read as #blockOf of
        MEOS.js's codegen/ObjectGenerator.ts reads them after #sig_call_block of
        MobilityDuck's tools/codegen_duck_udfs.py: a layout a SQL signature states
        (`sqlSignatures[].inputShape`) with rows or columns is one C# rectangular
        array to the caller, and to MEOS its elements row by row, its rows, its
        columns, its count and either its NULL flags or the value a NULL element
        passes (`raster_set_values` takes the pixels of a block and the pixels
        it leaves). Answers the blocks by the parameter holding their elements
        and, by parameter, what the call passes for each other part; or None and
        the reason a block cannot be written."""
        blocks: dict[str, dict] = {}
        parts: dict[str, str] = {}
        for s in f.get("sqlSignatures") or []:
            for lay in (s.get("inputShape") or {}).values():
                if not (lay.get("rows") or lay.get("columns")):
                    continue
                name = codegen.csharp_param_name(lay["values"])
                pointee = clean(c_by_name.get(name, "")).removesuffix("*").strip()
                writer = BLOCK_WRITERS.get(pointee)
                if writer is None:
                    return None, f"argument {name} is a block of {pointee}, which no writer lays out"
                cs, size, write = writer
                nulls = (codegen.csharp_param_name(lay["nulls"])
                         if lay.get("nulls") else None)
                element = f"{cs}?" if nulls or lay.get("nullElement") else cs
                is_null = name in nullable
                blocks[name] = {
                    "type": f"{element}[,]" + ("?" if is_null else ""),
                    "element": element, "size": size, "write": write,
                    "nulls": nulls, "nullElement": lay.get("nullElement"),
                    "nullable": is_null,
                }
                n = ident(name)
                of = (lambda e, n=n: f"({n}?.{e} ?? 0)") if is_null else (lambda e, n=n: f"{n}.{e}")
                for part, expr in (("rows", of("GetLength(0)")),
                                   ("columns", of("GetLength(1)")),
                                   ("count", of("Length"))):
                    if lay.get(part):
                        parts[codegen.csharp_param_name(lay[part])] = expr
                if nulls:
                    parts[nulls] = scratch(nulls)
        return blocks, parts

    def operator_methods(self, cls: str, methods: list[Method]) -> list[Method]:
        """The operators the model assigns the class (`classes.<C>.operators`,
        the receiver-typed rule of MEOS-API's parser/object_model.py), each one
        overload of the method its `ooName` names, built as #method_for builds
        any method. C# chooses among overloads by what they take, so one name
        covers every operand type the model gives it: `TFloat.EverEq(double)`
        beside `TFloat.EverEq(TFloat)`.

        Two overloads C# cannot tell apart — the same parameter types, among the
        operators or against a method of the class — are deferred together:
        emitting one would answer the other's call with the wrong function. So is
        an operator taking the parameter types of an ancestor's member of its
        name, a second function for one call.

        C# considers an ancestor's members only where no member of the class
        applies, so an overload taking types an ancestor's arguments convert to
        would answer the ancestor's calls with another function:
        `TNumber.Contains(Span)` would take every `Contains(TsTzSpan)` call that
        `Temporal` answers. The class declares that ancestor's member again,
        calling the same function, and C# prefers it there as the closer match,
        so each call reaches the function the model assigns it."""
        built = []
        for entry in self.m.om["classes"].get(cls, {}).get("operators", []):
            if entry.get("ooExclude"):
                continue
            method = self.method_for(cls, entry)
            if method is not None:
                built.append((entry["function"], method))
        # A pair an ancestor's operator is instantiated to (#_instantiate) is a
        # member derived from that operator, never a second function for a call
        # the class already answers: where the class's own operators take the
        # same arguments, theirs is the member the model assigns it.
        own = {(m.name, signature_of(m)) for _f, m in built}
        for entry in self.m.instantiated.get(cls, []):
            if entry.get("ooExclude"):
                continue
            method = self.method_for(cls, entry)
            if method is None:
                continue
            if (method.name, signature_of(method)) in own:
                self.restated += 1
                continue
            built.append((entry["function"], method))
        taken = {(m.name, signature_of(m)) for m in methods}
        inherited = self.inherited_names(cls)
        same: dict[tuple, list] = defaultdict(list)
        for fname, method in built:
            same[(method.name, signature_of(method))].append((fname, method))
        # Every signature the class declares itself, so a member declared again
        # never repeats one.
        declared = set(same) | taken
        again_keys: set[tuple] = set()
        out = []
        for (name, types), group in same.items():
            shown = f"{name}({', '.join(types)})"
            if len(group) > 1:
                fnames = [f for f, _m in group]
                for fname, _m in group:
                    self.defer(cls, name, "overloads of one C# signature",
                               f"{fname}: {shown} is also "
                               + ", ".join(f for f in fnames if f != fname))
                continue
            if (name, types) in taken:
                self.defer(cls, name, "signature taken by a method",
                           f"{group[0][0]}: {shown} is a method of {cls}")
                continue
            captured = sorted(
                theirs for n, theirs in inherited
                if n == name and len(theirs) == len(types)
                and all(self.converts(a, b) for a, b in zip(theirs, types)))
            # The same parameter types as an ancestor's member is a second
            # function for one call, which no declaration resolves.
            if types in captured:
                self.defer(cls, name, "takes an inherited member's calls",
                           f"{group[0][0]}: {shown} is the signature of a "
                           f"member of an ancestor of {cls}")
                continue
            # Parameter types the ancestor's arguments convert to: the class
            # declares that member again, calling the same function, so C#
            # finds it among the class's own and prefers it as the closer
            # match. `TNumber.Contains(TsTzSpan)` calls contains_temporal_tstzspan
            # beside `TNumber.Contains(Span)`, which then takes the number spans.
            again = [self.inherited_method(cls, name, theirs) for theirs in captured]
            if any(m is None for m in again):
                self.defer(cls, name, "takes an inherited member's calls",
                           f"{group[0][0]}: {shown} would take the calls of "
                           f"{name}({', '.join(captured[0])}), a member of an "
                           f"ancestor of {cls} the layer does not emit")
                continue
            out.append(group[0][1])
            for method in again:
                key = (method.name, signature_of(method))
                if key in declared or key in again_keys:
                    continue
                again_keys.add(key)
                out.append(method)
                self.redeclared += 1
        return out

    def inherited_method(self, cls: str, name: str, types: tuple) -> Method | None:
        """The method the nearest ancestor emits under this name and these
        parameter types, as #inherited_names finds its name."""
        for ancestor in self.m.ancestors(cls):
            method = self.class_methods.get(ancestor, {}).get((name, types))
            if method is not None:
                return method
        return None

    def converts(self, given: str, taken: str) -> bool:
        """Whether C# passes an argument of type `given` to a parameter of type
        `taken` without a cast: the same type, a class to one of its ancestors,
        or a widening of one number to another (C# spec, implicit numeric
        conversions)."""
        return (given == taken or taken in self.m.ancestors(given)
                or taken in IMPLICIT_NUMERIC.get(given, ()))

    def inherited_names(self, cls: str) -> set[tuple]:
        names: set[tuple] = set()
        p = self.m.parent.get(cls)
        while p:
            names |= self.class_member_names.get(p, set())
            p = self.m.parent.get(p)
        return names

    def aggregate_class(self, agg: dict, value_ctype: str) -> str | None:
        """The class of an aggregate, as #aggregateClass of MEOS.js's
        codegen/ObjectGenerator.ts reads it: the leaf of the lattice whose prefix
        is the SQL type of its values (`tint` names TInt), as the object model
        reads a function's class off its prefix, else the class of the C type its
        transition takes them as."""
        sql = (agg.get("args") or [None])[0]
        for name, node in self.m.om["lattice"].items():
            if node.get("kind") == "leaf" and sql in (node.get("prefixes") or []):
                return name
        return self.m.class_for_ctype(clean(value_ctype))

    def aggregate_methods(self, cls: str) -> list[Method]:
        """The aggregates over the values of a class, one static method each.

        Built beside #method_for, whose #map_param and #map_return it calls for
        the transition's arguments and the final function's result, as
        #aggregateMethods of MEOS.js's codegen/ObjectGenerator.ts builds them:
        the catalog's `aggregates` #aggregate_class gives the class, so each
        transition of tMinAgg is a method of its own class (TInt.TMinAgg,
        TFloat.TMinAgg), named as an engine holding one function per name calls
        them, the aggregate's `altSqlName` or else its `sqlName`, as MobilityDuck
        registers one. The method threads the transition over the values from a
        NULL state, as MEOS's C callers do, and answers the final function's
        result; the final function frees the state. An aggregate the catalog
        states without a final function (extent) answers its state, as
        PostgreSQL answers an aggregate with no FINALFUNC and as the aggregates
        of PyMEOS's tools/oo_codegen/classgen.py do: the value the transition
        returns. An aggregate two transitions
        serve under one name over this class has no method of its own: its
        overloads take the same values and nothing tells them apart."""
        by_name: dict[str, list[tuple[str, str]]] = {}
        for agg in self.m.idl.get("aggregates") or []:
            transition = (agg.get("transition") or {}).get("meos")
            final = (agg.get("final") or {}).get("meos")
            f = transition and self.m.functions.get(transition)
            if not f or len(f.get("params", [])) < 2:
                continue
            if self.aggregate_class(agg, f["params"][1]["canonical"]) != cls:
                continue
            name = agg.get("altSqlName") or agg["sqlName"]
            seen = by_name.setdefault(name, [])
            if (transition, final) not in seen:
                seen.append((transition, final))
        methods = []
        for name, overloads in by_name.items():
            if len({t for t, _f in overloads}) > 1:
                self.defer(cls, name, "aggregate served by several transitions",
                           ", ".join(t for t, _f in overloads))
                continue
            transition, final = overloads[0]
            tsig = codegen.SIGNATURES.get(transition)
            # With no final function the state is the answer, typed by the
            # transition that returns it
            fsig = codegen.SIGNATURES.get(final) if final else (tsig[0], tsig[1][:1]) if tsig else None
            ff = self.m.functions.get(final or transition)
            if (not tsig or not fsig or not ff or tsig[0] != "IntPtr"
                    or len(tsig[1]) < 2 or tsig[1][0][0] != "IntPtr"
                    or len(fsig[1]) != 1):
                self.defer(cls, name, "aggregate state not threadable",
                           f"{transition} and {final} do not pass one state pointer")
                continue
            f = self.m.functions[transition]
            c_by_name = {
                (codegen.csharp_param_name(p["name"]) if p["name"] else "arg"): p
                for p in f.get("params", [])
            }
            mapped, structs = [], []
            for i, (cs_type, pname) in enumerate(tsig[1][1:]):
                p = c_by_name.get(pname, {})
                arg = "_v" if i == 0 else ident(pname)
                m = self.map_param(p.get("canonical", cs_type), cs_type, arg,
                                   self.m.class_for_value(p) if p else None)
                if m is not None and m[1] == scratch(arg):
                    # A struct argument passed by value is laid out once for
                    # every call, as #call_body lays one out for its call.
                    if i == 0:
                        m = None
                    else:
                        structs.append((arg, m[0]))
                if m is None:
                    mapped = None
                    break
                mapped.append((m, pname))
            ret = self.map_return(ff, fsig[0]) if mapped else None
            if not mapped or ret is None:
                self.defer(cls, name, "aggregate argument or result needs marshalling",
                           f"{transition} / {final}")
                continue
            (item_type, item_arg), _ = mapped[0]
            # A value of an ancestor's C type is taken as this class's own.
            if item_type in self.m.ancestors(cls):
                item_type = cls
            params = [(f"{item_type}[]", "values")] + [
                (t, pname) for (t, _a), pname in mapped[1:]]
            args = ", ".join(["_state", item_arg] + [a for (_t, a), _p in mapped[1:]])
            call = f"Meos.{codegen.public_name(transition)}({args})"
            answer = ret[1].replace("$", f"Meos.{codegen.public_name(final)}(_state)" if final else "_state")
            method = Method(pascal(name), ret[0], params, answer, True)
            method.held = [".. values"] + [
                ident(pname) for (_t, a), pname in mapped[1:] if a == f"{ident(pname)}?.Ptr ?? IntPtr.Zero"]
            loop = [
                "            IntPtr _state = IntPtr.Zero;",
                "            foreach (var _v in values)",
                "            {",
                # A null value is a NULL row, which an aggregate of MobilityDB skips
                "                if (_v is null)",
                "                {",
                "                    continue;",
                "                }",
                "",
                f"                _state = {call};",
                "            }",
                "",
                f"            return {answer};",
            ]
            if structs:
                setup = [f"            IntPtr {scratch(n)} = "
                         f"Marshal.AllocHGlobal(Marshal.SizeOf<{t}>());" for n, t in structs]
                fill = [f"                Marshal.StructureToPtr({n}, {scratch(n)}, false);"
                        for n, _t in structs]
                free = [f"                Marshal.FreeHGlobal({scratch(n)});" for n, _t in structs]
                loop = (setup + ["            try", "            {"] + fill
                        + [f"    {line}" if line else "" for line in loop]
                        + ["            }", "            finally", "            {"] + free
                        + ["            }"])
            method.lines = ["        {"] + loop + ["        }"]
            methods.append(method)
        return methods

    def emit_class(self, cls: str) -> str:
        parent = self.m.parent.get(cls) or "MEOSObject"
        entries = [e for e in self.m.om["classes"].get(cls, {}).get("methods", [])
                   if not e.get("ooExclude")]
        # The members a class above hands down, each answering the rows its own
        # signatures name (#as_rows).
        entries += self.inherited_rows.get(cls, [])
        paired = [(e["function"], self.method_for(cls, e)) for e in entries]
        paired = self.take_portable_names(cls, paired, entries)
        methods = [m for _f, m in paired if m]
        inherited_names = self.inherited_names(cls)
        # A concrete class is the product of its leaf and its template subtype
        # (Model.subtype_of), and C# spends its one base class on the leaf, so the
        # subtype's members reach a value of the class only when the class carries
        # them: a default member of the interface (#subtype_interface) is reachable
        # only through a reference of the interface's type. The class takes each
        # instance member of its subtype that no member of its own or of an
        # ancestor already spells with the same parameter types; the subtype's
        # constructors stay on the subtype's class.
        subtype = self.m.subtype_of.get(cls)
        if subtype:
            spelled = {(m.name, tuple(t for t, _ in m.params)) for m in methods} | inherited_names
            for e in self.m.om["classes"].get(subtype, {}).get("methods", []):
                if e.get("ooExclude") or e.get("role") == "constructor":
                    continue
                m = self.method_for(cls, e)
                if m is None or m.static:
                    continue
                key = (m.name, tuple(t for t, _ in m.params))
                if key in spelled:
                    continue
                spelled.add(key)
                paired.append((e["function"], m))
                methods.append(m)
        for m in self.aggregate_methods(cls):
            if any(o.name == m.name for o in methods) or any(
                    name == m.name for name, _t in inherited_names):
                self.defer(cls, m.name, "signature taken by a method",
                           "an aggregate takes the name of a method")
                continue
            methods.append(m)
        methods.sort(key=lambda m: (m.static, m.name))
        self.emitted += len(methods)
        # The C function behind each instance method this class or an ancestor
        # emits, so ToString reaches the writer the catalog names wherever it is.
        functions = dict(self.class_functions.get(self.m.parent.get(cls), {}))
        functions.update({f: m for f, m in paired if m and not m.static})
        self.class_functions[cls] = functions
        self.static_functions.update({f: (cls, m) for f, m in paired if m and m.static})
        portable = self.portable_methods(cls, methods, functions)
        methods += portable
        operators = self.operator_methods(cls, methods)
        methods += operators
        methods.sort(key=lambda m: (m.static, m.name))
        self.emitted += len(portable) + len(operators)

        # A method hides a base one only when the signature matches too, so the
        # `new` keyword is keyed on the whole signature: on the name alone C#
        # answers CS0109 for an overload that hides nothing.
        inherited = self.inherited_names(cls)
        self.class_member_names[cls] = {
            (m.name, tuple(t for t, _ in m.params)) for m in methods} | inherited
        self.class_methods[cls] = {(m.name, signature_of(m)): m for m in methods}

        lines = [
            "#nullable enable",
            "",
            "using System.Runtime.InteropServices;",
            "",
            "using MEOS.NET.Enums;",
            "using MEOS.NET.Functions;",
            "using MEOS.NET.Structures;",
            "",
            f"namespace {NAMESPACE}",
            "{",
            f"    /// <summary>{self.doc_for(cls)}</summary>",
            f'    [System.CodeDom.Compiler.GeneratedCode("MEOS.NET.ObjectGen", "{GENERATOR_VERSION}")]',
        ]
        if cls in self.m.value_of.values():
            lines += self.value_head(cls)
        else:
            implements = (f", I{self.m.subtype_of[cls]}"
                          if cls in self.m.subtype_of else "")
            lines += [
                f"    public class {cls} : {parent}{implements}",
                "    {",
            ]
            release = self.class_release(cls)
            if release is not None:
                # The catalog states a releaser of the class's values
                # (#release_of): a value with no owner yet gets one releasing it
                # with that function.
                free = f"Meos.{codegen.public_name(release)}"
                lines += [
                    f"        /// <summary>The value at <paramref name=\"ptr\"/>, owned by",
                    "        /// <paramref name=\"owner\"/>, or by a new owner releasing it with",
                    f"        /// <c>{release}</c> where none is given.</summary>",
                    f"        internal {cls}(IntPtr ptr, MEOSHandle? owner = null)",
                    f"            : base(ptr, owner ?? new MEOSHandle(ptr, static p => {free}(p))) {{ }}",
                    "",
                ]
            elif self.unreleased(cls):
                # The catalog states no rule releasing a value of the class whole
                # (a struct without a body, a value holding pointers MEOS releases
                # by no single function), so its values are left unreleased.
                lines += [
                    f"        /// <summary>The value at <paramref name=\"ptr\"/>, owned by",
                    "        /// <paramref name=\"owner\"/>, or by an owner that releases nothing",
                    "        /// where none is given: the catalog states no release of it.</summary>",
                    f"        internal {cls}(IntPtr ptr, MEOSHandle? owner = null)",
                    "            : base(ptr, owner ?? MEOSHandle.Unreleased(ptr)) { }",
                    "",
                ]
            else:
                lines += [
                    f"        internal {cls}(IntPtr ptr, MEOSHandle? owner = null) : base(ptr, owner) {{ }}",
                    "",
                ]
        lines += self.to_string(cls, functions)
        for m in methods:
            args = ", ".join(f"{t} {ident(n)}" for t, n in m.params)
            new = "new " if (m.name, tuple(t for t, _ in m.params)) in inherited else ""
            kind = "static " if m.static else ""
            lines.append(f"        public {new}{kind}{m.ret} {m.name}({args})")
            hold = self.hold_line(m)
            if m.lines is not None:
                body = list(m.lines)
            elif m.needs_a_body():
                body = self.call_body(m)
            elif hold:
                answer = f"{m.body};" if m.ret == "void" else f"return {m.body};"
                body = ["        {", f"            {answer}", "        }"]
            else:
                body = [f"            => {m.body};"]
            if m.taken and not m.needs_a_body():
                body = ["        {", *self.relinquishing(m), "        }"]
            if hold:
                body[1:1] = [hold, ""]
            lines.extend(body)
            lines.append("")
        lines += ["    }", "}", ""]
        return "\n".join(lines)

    def subtype_interface(self, subtype: str) -> str:
        """The interface of a template subtype, which each concrete class of the
        subtype implements (`TFloatInst : TFloat, ITInstant`): the subtype's
        instance members, so a parameter or a value typed as the subtype reaches
        them on a value of any concrete class, as the subtype's own class, which no
        value is an instance of, cannot."""
        members = sorted((m for m in self.class_methods.get(subtype, {}).values() if not m.static),
                         key=lambda m: (m.name, signature_of(m)))
        lines = [
            "#nullable enable",
            "",
            "using MEOS.NET.Enums;",
            "using MEOS.NET.Structures;",
            "",
            f"namespace {NAMESPACE}",
            "{",
            f"    /// <summary>The members of a {subtype}, which every concrete class of the"
            f" subtype carries.</summary>",
            f'    [System.CodeDom.Compiler.GeneratedCode("MEOS.NET.ObjectGen", "{GENERATOR_VERSION}")]',
            f"    public interface I{subtype}",
            "    {",
        ]
        for m in members:
            args = ", ".join(f"{t} {ident(n)}" for t, n in m.params)
            lines.append(f"        {m.ret} {m.name}({args});")
        lines += ["    }", "}", ""]
        return "\n".join(lines)

    def value_head(self, cls: str) -> list[str]:
        """The head of a class the catalog marks `byValue` (#class_for_value):
        a value type holding the scalar MEOS passes, as a pointer's class holds
        the `Ptr` it passes (#base_file), with an equality of the value and the
        two conversions from and to the scalar, as #held_struct_file declares a
        struct of values a record struct."""
        ctype = self.m.ctype[cls]
        scalar = codegen.scalar_cs(self.m.value_canonical[ctype], f"class {cls}")
        return [
            f"    public readonly record struct {cls}",
            "    {",
            f"        /// <summary>The <c>{ctype}</c> MEOS passes this value as.</summary>",
            f"        internal readonly {scalar} value;",
            "",
            f"        /// <summary>The {cls} MEOS passes as <paramref name=\"value\"/>.</summary>",
            f"        public {cls}({scalar} value) => this.value = value;",
            "",
            f"        /// <summary>The <c>{ctype}</c> MEOS passes this value as.</summary>",
            f"        public static explicit operator {scalar}({cls} self) => self.value;",
            "",
            f"        /// <summary>The {cls} MEOS passes as <paramref name=\"value\"/>.</summary>",
            f"        public static explicit operator {cls}({scalar} value) => new {cls}(value);",
            "",
        ]

    def call_body(self, method: Method) -> list[str]:
        """The body of a method whose call needs something around it.

        One call can need several of these at once — a struct argument beside a
        counted array, an array beside the length MEOS states through a pointer
        — so the body is composed rather than chosen: everything the call needs
        is allocated or pinned first, the call is made ONCE, what it answers is
        read, and everything allocated is freed however the method leaves.
        """
        setup, before, teardown = [], [], []
        for names in method.parallel:
            # MEOS reads these arrays in step off one count, so a shorter one is
            # read past the end of. Nothing on the MEOS side can see it.
            first = min(names, key=method.null_arrays.__contains__)
            rest = [n for n in names if n != first]
            test = " || ".join(
                f"({ident(other)} is not null && {ident(first)}.Length != {ident(other)}.Length)"
                if other in method.null_arrays else
                f"{ident(first)}.Length != {ident(other)}.Length" for other in rest)
            named = ident(names[0]) if len(names) == 1 else (
                ", ".join(ident(n) for n in names[:-1]) + " and " + ident(names[-1]))
            setup += [
                f"            if ({test})",
                "            {",
                "                throw new ArgumentException(",
                f'                    "{named} are read in step, so they hold '
                'the same number of elements.");',
                "            }",
                "",
            ]
        for name in [n for n, _size in method.contiguous] + [n for n, _e in method.arrays]:
            # MobilityDB refuses a NULL element of an array, so the method refuses
            # a null one before anything is allocated, but where the catalog states
            # that MEOS reads it: the value of a JSON object that is the JSON null.
            if name in method.null_elements:
                continue
            setup += [f"            MEOSConvert.RefuseNull({ident(name)});", ""]
        for name, struct in method.structs:
            if struct.endswith("?"):
                # A null value struct reaches MEOS as no block at all; freeing
                # IntPtr.Zero does nothing.
                setup.append(
                    f"            IntPtr {scratch(name)} = {ident(name)} is null ? IntPtr.Zero : "
                    f"Marshal.AllocHGlobal(Marshal.SizeOf<{struct[:-1]}>());")
                before.append(
                    f"                if ({ident(name)} is not null) "
                    f"Marshal.StructureToPtr({ident(name)}.Value, {scratch(name)}, false);")
            else:
                setup.append(
                    f"            IntPtr {scratch(name)} = "
                    f"Marshal.AllocHGlobal(Marshal.SizeOf<{struct}>());")
                before.append(
                    f"                Marshal.StructureToPtr({ident(name)}, "
                    f"{scratch(name)}, false);")
            teardown.append(f"                Marshal.FreeHGlobal({scratch(name)});")
        for name, _struct in method.written:
            # The block and the strings in it are the call's own: MEOS copies
            # what it keeps, so both go with the call.
            setup += [
                f"            var {scratch(name)}Strings = new List<IntPtr>();",
                f"            IntPtr {scratch(name)} = "
                + (f"{ident(name)} is null ? IntPtr.Zero : " if name in method.null_arrays else "") +
                f"{_struct}.ToBlock({ident(name)}, {scratch(name)}Strings);",
                "",
            ]
            teardown += [
                f"                foreach (IntPtr _string in {scratch(name)}Strings)",
                "                {",
                "                    Marshal.FreeCoTaskMem(_string);",
                "                }",
                f"                Marshal.FreeHGlobal({scratch(name)});",
            ]
        for name, block in method.blocks:
            # The elements are written row by row, as a C# rectangular array is
            # enumerated, into a block MEOS reads at the element's own stride;
            # a NULL element is flagged in the block of NULL flags, or passes the
            # value the catalog states for it. MEOS copies what it reads, so
            # both blocks go with the call.
            n, values = ident(name), scratch(name)
            size, nulls = block["size"], block.get("nulls")
            count = f"({n}?.Length ?? 0)" if block["nullable"] else f"{n}.Length"
            alloc = (f"{n} is null ? IntPtr.Zero : " if block["nullable"] else "")
            setup.append(f"            IntPtr {values} = {alloc}"
                         f"Marshal.AllocHGlobal(Math.Max({size} * {count}, 1));")
            if nulls:
                setup.append(f"            IntPtr {scratch(nulls)} = {alloc}"
                             f"Marshal.AllocHGlobal(Math.Max({count}, 1));")
            element = block["element"]
            value = (f"_x ?? {block['nullElement']}" if block.get("nullElement")
                     else "_x ?? default" if element.endswith("?") else "_x")
            loop = [
                f"            int {values}At = 0;",
                f"            foreach ({element} _x in {n})",
                "            {",
                "                " + block["write"].format(
                    p=values, o=f"{values}At * {size}", v=f"({value})") + ";",
            ]
            if nulls:
                loop.append(f"                Marshal.WriteByte({scratch(nulls)}, {values}At, "
                            "(byte) (_x is null ? 1 : 0));")
            loop += [f"                {values}At++;", "            }"]
            if block["nullable"]:
                setup += [f"            if ({n} is not null)", "            {"]
                setup += [f"    {line}" for line in loop] + ["            }"]
            else:
                setup += loop
            setup.append("")
            teardown.append(f"                Marshal.FreeHGlobal({values});")
            if nulls:
                teardown.append(f"                Marshal.FreeHGlobal({scratch(nulls)});")
        for name, size in method.contiguous:
            # The values are copied out of the caller's handles into one block
            # MEOS reads in step; MEOS copies what it keeps, so the block goes
            # with the call.
            opt = name in method.null_arrays
            length = f"({ident(name)}?.Length ?? 0)" if opt else f"{ident(name)}.Length"
            setup += [
                f"            IntPtr {scratch(name)} = "
                + (f"{ident(name)} is null ? IntPtr.Zero : " if opt else "") +
                f"Marshal.AllocHGlobal({size} * Math.Max({length}, 1));",
                f"            byte[] {scratch(name)}Value = new byte[{size}];",
                f"            for (int i = 0; i < {length}; i++)",
                "            {",
                f"                Marshal.Copy({ident(name)}{'!' if opt else ''}[i].Ptr, {scratch(name)}Value, 0, {size});",
                f"                Marshal.Copy({scratch(name)}Value, 0, "
                f"IntPtr.Add({scratch(name)}, i * {size}), {size});",
                "            }",
                "",
            ]
            teardown.append(f"                Marshal.FreeHGlobal({scratch(name)});")
        for name in method.scalar_arrays:
            # A handle pinning null answers a null address, so an array MEOS
            # takes as NULL needs no test of its own.
            setup.append(
                f"            GCHandle {scratch(name)} = "
                f"GCHandle.Alloc({ident(name)}, GCHandleType.Pinned);")
            teardown.append(f"                {scratch(name)}.Free();")
        for name, _element in method.arrays:
            opt = name in method.null_arrays
            length = f"({ident(name)}?.Length ?? 0)" if opt else f"{ident(name)}.Length"
            setup += [
                f"            IntPtr[]{'?' if opt else ''} {scratch(name)}Values = "
                + (f"{ident(name)} is null ? null : " if opt else "") +
                f"new IntPtr[{ident(name)}.Length];",
                f"            for (int i = 0; i < {length}; i++)",
                "            {",
                f"                {scratch(name)}Values{'!' if opt else ''}[i] = "
                f"{ident(name)}{'!' if opt else ''}[i]"
                + ("?.Ptr ?? IntPtr.Zero;" if name in method.null_elements else ".Ptr;"),
                "            }",
                "",
                f"            GCHandle {scratch(name)} = "
                f"GCHandle.Alloc({scratch(name)}Values, GCHandleType.Pinned);",
            ]
            teardown.append(f"                {scratch(name)}.Free();")
        if method.length_out:
            name = scratch(method.length_out)
            setup.append(f"            IntPtr {name} = Marshal.AllocHGlobal(sizeof(long));")
            teardown.append(f"                Marshal.FreeHGlobal({name});")
        for name, size, _reader in method.out_params:
            setup.append(
                f"            IntPtr {scratch(name)} = Marshal.AllocHGlobal({size});")
            teardown.append(f"                Marshal.FreeHGlobal({scratch(name)});")

        answer = self.answer(method)
        if not teardown:
            # Nothing was allocated, so there is nothing to free and no frame to
            # free it in: the answer alone is the body.
            return ["        {"] + answer + ["        }"]
        lines = ["        {"] + setup + ["            try", "            {"] + before
        lines += [f"    {line}" if line else "" for line in answer]
        lines += ["            }", "            finally", "            {"]
        lines += teardown + ["            }", "        }"]
        return lines

    def answer(self, method: Method) -> list[str]:
        """What the body does with the call, once everything is in place."""
        if method.out_params and "|>" not in method.body:
            # MEOS answers `false` where the values do not exist and leaves the
            # out-parameters untouched, so the method answers null there.
            read = ", ".join(reader for _n, _s, reader in method.out_params)
            answered = method.record or (read if len(method.out_params) == 1 else f"({read})")
            return [
                f"            if (!{method.body})",
                "            {",
                "                return null;",
                "            }",
                "",
                f"            return {answered};",
            ]
        if method.byte_buffer:
            # A byte array does not carry its own length, so what MEOS wrote
            # into the length buffer says how much of it to copy.
            length = scratch(method.length_out)
            # The buffer is MEOS's answer, allocated for the caller, so it is
            # released once copied (#MEOSHandle.FreeWithMeos).
            return [
                f"            IntPtr _bytes = {method.body};",
                "            if (_bytes == IntPtr.Zero)",
                "            {",
                "                return null;",
                "            }",
                "",
                "            try",
                "            {",
                f"                byte[] _wkb = new byte[Marshal.ReadInt64({length})];",
                "                Marshal.Copy(_bytes, _wkb, 0, _wkb.Length);",
                "                return _wkb;",
                "            }",
                "            finally",
                "            {",
                "                MEOSHandle.FreeWithMeos(_bytes);",
                "            }",
            ]
        if "|>" in method.body:
            # Several values answered together: the call is made once and each
            # item read off what it answered.
            answered, reads = method.body.split("|>", 1)
            if method.rows is not None:
                return [f"            var _answered = {answered};", "", *method.rows]
            return [f"            var _answered = {answered};", "",
                    f"            return {reads};"]
        if method.taken:
            return self.relinquishing(method)
        return [f"            return {method.body};"]

    @staticmethod
    def relinquishing(method: Method) -> list[str]:
        """The call of a method taking arguments (#TAKEN): its answer is read
        first, then their owners give them up (#MEOSObject.Relinquish), an
        argument taken only where a bool parameter is true (`taken_when`)
        where it is: elsewhere the caller still holds it."""
        always = [v for v in method.taken if v not in method.taken_when]
        give_up = [f"            MEOSObject.Relinquish({', '.join(always)});"] if always else []
        for when in dict.fromkeys(method.taken_when.values()):
            values = ", ".join(v for v in method.taken if method.taken_when.get(v) == when)
            give_up.append(f"            if ({when}) MEOSObject.Relinquish({values});")
        if method.ret == "void":
            return [f"            {method.body};", *give_up]
        return [f"            var _answer = {method.body};", *give_up,
                "            return _answer;"]

    # The portable spelling of each encoding the catalog's typeEncodings names,
    # the SQL dialect's (`asText`, `asEWKT`, `asBinary`, `asHexWKB`, `asEWKB`,
    # `asHexEWKB`, `asMFJSON` and their `From` readers), as MEOS-API's
    # parser/object_model.py spells a method's acronyms.
    FORMAT_SPELLING = {"text": "Text", "ewkt": "EWKT", "wkb": "Binary",
                       "hexwkb": "HexWKB", "ewkb": "EWKB", "hexewkb": "HexEWKB",
                       "mfjson": "MFJSON"}

    def portable_format(self, function: str) -> tuple[str, str] | None:
        """The verb and spelling of the first format, in #FORMAT_SPELLING's
        order, that the catalog's `typeEncodings` reads or writes with the
        function, for any type, as #portable_format of GoMEOS's
        tools/objectgen.py reads it: ("From", "Text") for tgeompoint_in, which
        reads the text and the EWKT of tgeompoint, ("As", "Text") for set_out,
        the text writer of every set type, and ("As", "EWKT") for stbox_out."""
        found = set()
        for enc in self.m.idl.get("typeEncodings", {}).values():
            for verb, by_type, by_class in (("As", "writers", "encoders"),
                                            ("From", "readers", "decoders")):
                for e, per_type in (enc.get(by_type) or {}).items():
                    if function in per_type.values():
                        found.add((verb, e))
                for e, fn in (enc.get(by_class) or {}).items():
                    if fn == function:
                        found.add((verb, e))
        for e, spelling in self.FORMAT_SPELLING.items():
            for verb in ("As", "From"):
                if (verb, e) in found:
                    return verb, spelling
        return None

    @staticmethod
    def role_named(entry: dict) -> bool:
        """Whether the object model calls a method by its role, the reader or
        writer of a type (ooName `in`, `out`, or `hexIn` and `hexOut`, the
        hex text of the point cloud types), a name the object layer never
        gives (rule 1 of the bindings in the I/O plan, MobilityDB #3353), the
        roles #take_portable_names of GoMEOS's tools/objectgen.py reads."""
        return entry["ooName"] in ("in", "out", "hexIn", "hexOut")

    def take_portable_names(self, cls: str, paired: list, entries: list) -> list:
        """Emit each reader or writer the object model calls by its role
        (#role_named) under the portable name of the format it serves
        (#portable_format), never `In` or `Out`, as #take_portable_names of
        GoMEOS's tools/objectgen.py does: tgeompoint_in is
        `TGeomPoint.FromText`, set_out `Set.AsText`, stbox_out `STBox.AsEWKT`.
        The method keeps its body, so the portable reader or writer that would
        forward to it (#portable_methods) is not emitted beside it.  One whose
        portable name the class already declares with the same parameters is
        left out as that method's duplicate.  One serving no portable format
        leaves the object layer, as #plumbing of GoMEOS's tools/objectgen.py
        leaves a type support function serving none: the dialect never names
        it (pose_out writes the PostgreSQL wire form, which `Pose.FromText`
        reads; the text of a geometry is read and written by geo_from_text and
        geo_as_text, not geom_in and geo_out) and its function stays in the
        flat `Meos` layer, kept in #flat_functions for a ToString that writes
        through it (text_out)."""
        out = []
        for (fn, method), entry in zip(paired, entries):
            if method is None or not self.role_named(entry):
                out.append((fn, method))
                continue
            format_ = self.portable_format(fn)
            if format_ is None or (format_[0] == "From") != method.static:
                self.flat_functions.setdefault(cls, {})[fn] = method
                out.append((fn, None))
                continue
            name = format_[0] + format_[1]
            if any(m is not method and m.name == name
                   and signature_of(m) == signature_of(method)
                   for _f, m in paired if m):
                out.append((fn, None))
                continue
            method.name = name
            out.append((fn, method))
        return out

    def portable_methods(self, cls: str, methods: list, functions: dict) -> list[Method]:
        """The portable reader and writer of every encoding the catalog's
        `typeEncodings` gives the class's type (rule 1 of the bindings in the I/O
        plan, MobilityDB #3353), read as #text_writer reads the text writer: the
        function of the type's SQL name in `readers`/`writers`, else the C type's
        `decoders`/`encoders`.  Where the class or an ancestor emits no method of
        that name, `As<Format>` forwards to the instance method behind the writer
        and `From<Format>` to the static method behind the reader, so
        `TGeomPoint.FromEWKB` is `Temporal.FromWKB` and `STBox.FromEWKT` is
        `STBox.FromText`, one function under two names as in SQL."""
        meostype = self.m.meostype.get(cls)
        encoding = self.m.idl.get("typeEncodings", {}).get(self.m.ctype.get(cls))
        if not meostype or not encoding:
            return []
        sqltype = meostype[2:].lower()
        taken = {m.name for m in methods} | {n for n, _ in self.inherited_names(cls)}
        out = []
        for enc in encoding.get("encodings", []):
            spelling = self.FORMAT_SPELLING.get(enc)
            if not spelling:
                continue
            for verb, by_type, by_class in (("As", "writers", "encoders"),
                                            ("From", "readers", "decoders")):
                name = verb + spelling
                fn = (encoding.get(by_type, {}).get(enc, {}).get(sqltype)
                      or encoding.get(by_class, {}).get(enc))
                if name in taken or not fn:
                    continue
                if verb == "As":
                    target = functions.get(fn)
                    owner = "this"
                else:
                    owner, target = self.static_functions.get(fn, (None, None))
                if target is None:
                    continue
                args = ", ".join(ident(n) for _t, n in target.params)
                out.append(Method(name, target.ret, list(target.params),
                                  f"{owner}.{target.name}({args})", verb == "From"))
                taken.add(name)
        return out

    def text_writer(self, cls: str) -> str | None:
        """The function the catalog's `typeEncodings` names as the text writer of
        the class, read as #_struct_text_io of tools/codegen.py reads a struct's:
        the writer of its SQL type where the class stands for one (`writers.text`:
        `tspatial_as_text` for `tgeompoint`, `floatspan_out` for `floatspan`),
        else the text encoder of its C type (`cbuffer_as_text`).

        A class's SQL type is its MEOS type's name, which `meos_catalog.c`
        writes as the constant without its `T_`, lower-cased (`T_TGEOMPOINT`,
        "tgeompoint", every one of its 88 entries)."""
        encodings = self.m.idl.get("typeEncodings", {})
        ctype = self.m.ctype.get(cls)
        if ctype not in encodings:
            # A C type the catalog keeps out of its codecs, `text`, which
            # parser/enrich.py of MEOS-API counts with the strings since a binding
            # passes a `text *` as one: the class writes itself through its own
            # `*_out` (`text_out`), the function the SQL text output calls.
            return next((f for f in (*self.class_functions.get(cls, {}),
                                     *self.flat_functions.get(cls, {}))
                         if f.endswith("_out")), None)
        encoding = encodings[ctype]
        meostype = self.m.meostype.get(cls)
        if meostype:
            writer = encoding.get("writers", {}).get("text", {}).get(
                meostype[2:].lower())
            if writer:
                return writer
        return encoding.get("encoders", {}).get("text")

    def to_string(self, cls: str, functions: dict) -> list[str]:
        """`ToString` over the text writer #text_writer names for the class, the
        function behind the SQL `asText` of its type (rule 2 of the bindings in
        the I/O plan, MobilityDB #3353): `AsText`, which for a spatial value
        writes its points as WKT, else the writer's function in `Meos` where it
        serves no portable format (text_out of `Text`).  The writer may be a
        method of an ancestor (`tspatial_as_text` is `TSpatial.AsText`), and a
        class whose writer is the one it inherits emits no `ToString` of its own.
        The decimal digits are the default the catalog records for that C type's
        text encoding."""
        inherited = self.class_text_writer.get(self.m.parent.get(cls))
        writer = self.text_writer(cls) or inherited
        self.class_text_writer[cls] = writer
        if writer is None or writer == inherited:
            return []
        out = functions.get(writer)
        # A writer serving no portable format is out of the object layer
        # (#take_portable_names), so ToString calls its function in `Meos`.
        flat = out is None and self.flat_functions.get(cls, {}).get(writer)
        if flat and not flat.params:
            return [
                "        /// <summary>The text MEOS writes this value as.</summary>",
                f"        public override string{'?' if flat.ret.endswith('?') else ''} ToString()",
                f"            => {flat.body};",
                "",
            ]
        if out is None or [t for t, _ in out.params] not in ([], ["int"]):
            return []
        ctype = self.m.ctype.get(cls)
        encoding = self.m.idl.get("typeEncodings", {}).get(ctype, {})
        # The digits are the text encoding's own default where the catalog
        # states a text encoder for the type (stbox_out), else MEOS's default
        # precision, OUT_DEFAULT_DECIMAL_DIGITS, which the typed outputs of a
        # type with no generic text encoder (floatspan_out, tfloat_out) take.
        aux = {a["name"]: a["default"]
               for a in encoding.get("encoderAux", {}).get("text", [])
               or encoding.get("out_aux", [])}
        if "maxdd" not in aux:
            digits = next((m.get("value") for m in self.m.idl.get("macros", [])
                           if m.get("name") == "OUT_DEFAULT_DECIMAL_DIGITS"), None)
            if digits is not None:
                aux["maxdd"] = digits
        argument = str(aux.get("maxdd", "")) if out.params else ""
        if out.params and not argument:
            return []
        nullable = "?" if out.ret.endswith("?") else ""
        return [
            "        /// <summary>The text MEOS writes this value as.</summary>",
            f"        public override string{nullable} ToString()",
            f"            => this.{out.name}({argument});",
            "",
        ]

    def doc_for(self, cls: str) -> str:
        node = self.m.om["lattice"].get(cls)
        if node and node.get("doc"):
            return node["doc"]
        for family in self.m.companion_families():
            node = self.m.om["companions"][family]["nodes"].get(cls)
            if node and node.get("doc"):
                return node["doc"]
        subtype = self.m.subtype_of.get(cls)
        if subtype:
            return f"A {self.m.parent[cls]} of subtype {subtype}."
        return f"The {cls} class of the MEOS object model."

    # -- files ------------------------------------------------------------

    def base_file(self) -> str:
        """MEOSObject, the class every class of a value MEOS answers through a
        pointer derives from: the pointer and the owner releasing it
        (#handle_file)."""
        return f'''#nullable enable

namespace {NAMESPACE}
{{
    /// <summary>
    /// A MEOS value: the pointer every generated method forwards to the C API,
    /// and the owner releasing the memory behind it (<see cref="MEOSHandle"/>).
    /// </summary>
    /// <remarks>
    /// MEOS allocates every value it answers with its allocator, which the .NET
    /// collector cannot see. The owner releases the value when <see cref="Dispose"/>
    /// is called or, failing that, once no object holds the owner any more. A value
    /// read as another class is the same object, by a C# cast, and values MEOS
    /// answers in one block share the owner of the block, so a value is released
    /// once however many objects stand for it.
    /// </remarks>
    [System.CodeDom.Compiler.GeneratedCode("MEOS.NET.ObjectGen", "{GENERATOR_VERSION}")]
    public abstract class MEOSObject : IDisposable
    {{
        /// <summary>The MEOS value this object holds, for the functions on
        /// <see cref="MEOS.NET.Functions.Meos"/> that take it. It is valid while
        /// this object is reachable and not disposed; a caller handing it to MEOS
        /// keeps the object alive across the call (<see cref="GC.KeepAlive"/>).</summary>
        public IntPtr Ptr {{ get; }}

        /// <summary>The owner of the value, which every object standing for it
        /// shares.</summary>
        internal MEOSHandle Handle {{ get; }}

        /// <summary>The value at <paramref name="ptr"/>, owned by
        /// <paramref name="owner"/>, or by a new owner releasing it with meos_free
        /// (<see cref="MEOSHandle.FreeWithMeos"/>) where none is given: a class
        /// stating its own release passes the owner it makes.</summary>
        internal MEOSObject(IntPtr ptr, MEOSHandle? owner)
        {{
            this.Ptr = ptr;
            this.Handle = owner ?? new MEOSHandle(ptr, MEOSHandle.FreeWithMeos);
        }}

        /// <summary>Releases the MEOS value now rather than once no object holds
        /// it; every object sharing its owner is unusable afterwards. A call
        /// MEOS is still making on the value keeps it until the call returns,
        /// and a second Dispose does nothing.</summary>
        public void Dispose() => this.Handle.Dispose();

        /// <summary><paramref name="value"/>, its owner holding the owners of
        /// <paramref name="kept"/> until it is released: a cursor reads the tree
        /// it was opened on until it is closed.</summary>
        internal static T? Keeping<T>(T? value, MEOSObject?[] kept) where T : MEOSObject
        {{
            if (value is not null)
            {{
                foreach (MEOSObject? other in kept)
                {{
                    if (other is not null)
                    {{
                        value.Handle.Keep(other.Handle);
                    }}
                }}
            }}

            return value;
        }}

        /// <summary>Gives up the values a MEOS call took: the call freed them
        /// (a parameter the catalog states <c>freed</c>) or its answer replaces
        /// them (<c>replaced</c>), so their owners no longer release them, and
        /// every object sharing such an owner is unusable afterwards.</summary>
        internal static void Relinquish(params MEOSObject?[] taken)
        {{
            foreach (MEOSObject? value in taken)
            {{
                value?.Handle.Relinquish();
            }}
        }}
    }}
}}
'''

    def handle_file(self) -> str:
        """MEOSHandle, the one owner of a MEOS value, and MEOSHold, which holds
        the owners of the values a call hands MEOS for that call."""
        return f'''#nullable enable

using System.Runtime.InteropServices;

namespace {NAMESPACE}
{{
    /// <summary>
    /// The owner of one MEOS value, shared by every object standing for it
    /// (<see cref="MEOSObject"/>), which releases the value once: when one of
    /// them is disposed, or when the collector finalizes the owner. It releases
    /// it with the function the catalog states as its <c>release</c>
    /// (<c>rtree_free</c>, <c>skiplist_free</c>, <c>rtree_nn_cursor_close</c>),
    /// <c>meos_free</c> for a value MEOS answers in one block
    /// (<see cref="FreeWithMeos"/>); an owner of a value the catalog states no
    /// release of releases nothing (<see cref="Unreleased"/>).
    /// </summary>
    /// <remarks>
    /// A <see cref="SafeHandle"/> counts the calls holding it
    /// (<see cref="MEOSHold"/>) and releases the value once the last of them
    /// returns, so a value disposed or collected during a call MEOS is making
    /// on it outlives that call.
    /// </remarks>
    [System.CodeDom.Compiler.GeneratedCode("MEOS.NET.ObjectGen", "{GENERATOR_VERSION}")]
    internal sealed class MEOSHandle : SafeHandle
    {{
        private static long released;

        private readonly Action<IntPtr> release;

        // Whether releasing the value counts in #Released: an owner that
        // releases nothing (#Unreleased) does not.
        private readonly bool counted;

        // The owners of the values this value reads until it is released
        // (#MEOSObject.Keeping).
        private List<MEOSHandle>? kept;

        /// <summary>The owner of the value at <paramref name="ptr"/>, releasing it
        /// with <paramref name="release"/>.</summary>
        internal MEOSHandle(IntPtr ptr, Action<IntPtr> release, bool counted = true)
            : base(IntPtr.Zero, ownsHandle: true)
        {{
            this.release = release;
            this.counted = counted;
            this.SetHandle(ptr);
        }}

        /// <summary>The number of values released, which the tests read.</summary>
        internal static long Released => Interlocked.Read(ref released);

        /// <inheritdoc/>
        public override bool IsInvalid => this.handle == IntPtr.Zero;

        /// <summary>Frees memory MEOS answers, with meos_free, which frees it
        /// through the allocator meos_initialize_allocator installs, as the
        /// wrapper of a string MEOS answers frees it.</summary>
        internal static void FreeWithMeos(IntPtr ptr) => MEOS.NET.Functions.Meos.MeosFree(ptr);

        /// <summary>An owner of the value at <paramref name="ptr"/> that
        /// releases nothing: the catalog states no release of the value, or
        /// MEOS keeps it (a result the catalog states <c>borrowed</c>).</summary>
        internal static MEOSHandle Unreleased(IntPtr ptr) => new MEOSHandle(ptr, static _ => {{ }}, counted: false);

        /// <summary>Gives the value up without releasing it: a MEOS call took
        /// it (#MEOSObject.Relinquish). The owners it holds are let go.</summary>
        internal void Relinquish()
        {{
            if (this.IsClosed)
            {{
                return;
            }}

            this.ReleaseKept();
            this.SetHandleAsInvalid();
        }}

        /// <summary>Holds <paramref name="other"/> until this value is
        /// released.</summary>
        internal void Keep(MEOSHandle other)
        {{
            bool added = false;
            other.DangerousAddRef(ref added);
            (this.kept ??= new List<MEOSHandle>()).Add(other);
        }}

        /// <inheritdoc/>
        protected override bool ReleaseHandle()
        {{
            this.release(this.handle);
            if (this.counted)
            {{
                Interlocked.Increment(ref released);
            }}

            this.ReleaseKept();
            return true;
        }}

        private void ReleaseKept()
        {{
            if (this.kept is not null)
            {{
                foreach (MEOSHandle other in this.kept)
                {{
                    other.DangerousRelease();
                }}

                this.kept = null;
            }}
        }}
    }}

    /// <summary>
    /// The owners of the values a call hands MEOS, held until the call returns
    /// (<see cref="SafeHandle.DangerousAddRef"/>): a value whose last use is
    /// reading its pointer may otherwise be collected, and its owner release
    /// it, while MEOS still reads it. Holding a disposed value raises
    /// <see cref="ObjectDisposedException"/> rather than handing MEOS freed
    /// memory.
    /// </summary>
    [System.CodeDom.Compiler.GeneratedCode("MEOS.NET.ObjectGen", "{GENERATOR_VERSION}")]
    internal readonly struct MEOSHold : IDisposable
    {{
        private readonly MEOSHandle? first;
        private readonly MEOSHandle? second;
        private readonly MEOSHandle? third;
        private readonly MEOSHandle?[]? rest;

        private MEOSHold(MEOSHandle? first, MEOSHandle? second, MEOSHandle? third,
                         MEOSHandle?[]? rest)
        {{
            this.first = first;
            this.second = second;
            this.third = third;
            this.rest = rest;
        }}

        /// <summary>Holds the owner of one value.</summary>
        internal static MEOSHold Of(MEOSObject? a)
            => new MEOSHold(Add(a), null, null, null);

        /// <summary>Holds the owners of two values.</summary>
        internal static MEOSHold Of(MEOSObject? a, MEOSObject? b)
        {{
            MEOSHandle? first = Add(a);
            try
            {{
                return new MEOSHold(first, Add(b), null, null);
            }}
            catch
            {{
                first?.DangerousRelease();
                throw;
            }}
        }}

        /// <summary>Holds the owners of three values.</summary>
        internal static MEOSHold Of(MEOSObject? a, MEOSObject? b, MEOSObject? c)
        {{
            MEOSHandle? first = Add(a);
            MEOSHandle? second = null;
            try
            {{
                second = Add(b);
                return new MEOSHold(first, second, Add(c), null);
            }}
            catch
            {{
                second?.DangerousRelease();
                first?.DangerousRelease();
                throw;
            }}
        }}

        /// <summary>Holds the owners of every value given.</summary>
        internal static MEOSHold Of(MEOSObject?[] values)
        {{
            var held = new MEOSHandle?[values.Length];
            int i = 0;
            try
            {{
                for (; i < values.Length; i++)
                {{
                    held[i] = Add(values[i]);
                }}
            }}
            catch
            {{
                for (int j = 0; j < i; j++)
                {{
                    held[j]?.DangerousRelease();
                }}
                throw;
            }}

            return new MEOSHold(null, null, null, held);
        }}

        /// <summary>Lets go of every owner held.</summary>
        public void Dispose()
        {{
            this.first?.DangerousRelease();
            this.second?.DangerousRelease();
            this.third?.DangerousRelease();
            if (this.rest is not null)
            {{
                foreach (MEOSHandle? handle in this.rest)
                {{
                    handle?.DangerousRelease();
                }}
            }}
        }}

        private static MEOSHandle? Add(MEOSObject? value)
        {{
            if (value is null)
            {{
                return null;
            }}

            bool added = false;
            value.Handle.DangerousAddRef(ref added);
            return value.Handle;
        }}
    }}
}}
'''

    def convert_file(self) -> str:
        """The two MEOS scalar time types in .NET terms.  MEOS states a timestamp
        and a date through its own text I/O, so the conversion goes through the
        same functions the C API reads and writes them with, not through an epoch
        arithmetic the binding would have to keep in step."""
        return f'''#nullable enable

using System.Globalization;
using System.Runtime.InteropServices;

using MEOS.NET.Functions;

namespace {NAMESPACE}
{{
    /// <summary>The MEOS scalar time types as .NET values, and back, through
    /// the MEOS conversions of the counts from the Unix epoch: a DateTime and a
    /// DateOnly count from 0001-01-01, MEOS from 2000-01-01, and both sides
    /// state the Unix epoch exactly. A DateTime counts ticks of 100 ns, so one
    /// below a microsecond, which no MEOS timestamp holds, is refused; a value
    /// the other side cannot state is refused by its constructor. An interval,
    /// a time and a time with time zone cast through their parts: a TimeSpan,
    /// a TimeOnly and the pair of a TimeOnly and its offset, which .NET holds
    /// in no single type.</summary>
    [System.CodeDom.Compiler.GeneratedCode("MEOS.NET.ObjectGen", "{GENERATOR_VERSION}")]
    public static class MEOSConvert
    {{
        private const long TicksPerMicrosecond = TimeSpan.TicksPerMillisecond / 1000;

        /// <summary>Refuses a null element of an array, a NULL element, with the
        /// error MobilityDB raises for one. An array MEOS takes as NULL may be
        /// null itself.</summary>
        internal static void RefuseNull<T>(T[]? values)
            where T : class
        {{
            if (values is not null && Array.Exists(values, v => v is null))
            {{
                throw new ArgumentException("null array element not allowed in this context");
            }}
        }}

        private static readonly int UnixEpochDayNumber =
            DateOnly.FromDateTime(DateTime.UnixEpoch).DayNumber;

        /// <summary>The microseconds from the Unix epoch of the clock a DateTime
        /// reads, refusing a tick below a microsecond.</summary>
        private static long UnixMicroseconds(DateTime moment)
        {{
            long ticks = moment.Ticks - DateTime.UnixEpoch.Ticks;
            if (ticks % TicksPerMicrosecond != 0)
            {{
                throw new ArgumentOutOfRangeException(nameof(moment), moment,
                    "A MEOS timestamp holds whole microseconds.");
            }}

            return ticks / TicksPerMicrosecond;
        }}

        /// <summary>The DateTime of a count of microseconds from the Unix epoch.</summary>
        private static DateTime FromUnixMicroseconds(long us, DateTimeKind kind)
            => DateTime.SpecifyKind(DateTime.UnixEpoch.AddTicks(
                checked(us * TicksPerMicrosecond)), kind);

        /// <summary>A MEOS TimestampTz as a DateTime of UTC kind.</summary>
        public static DateTime ToDateTime(long timestamptz)
            => FromUnixMicroseconds(Meos.TimestamptzToUnixUs(timestamptz),
                DateTimeKind.Utc);

        /// <summary>A DateTime as a MEOS TimestampTz: a moment of UTC or local
        /// kind at its instant, one of unspecified kind read in the zone of the
        /// MEOS session, as MEOS reads a timestamp without an offset.</summary>
        public static long ToTimestampTz(DateTime moment)
            => moment.Kind == DateTimeKind.Unspecified
                ? Meos.TimestampToTimestamptz(
                    Meos.UnixUsToTimestamp(UnixMicroseconds(moment)))
                : Meos.UnixUsToTimestamptz(UnixMicroseconds(moment.ToUniversalTime()));

        /// <summary>A MEOS Timestamp, which has no time zone, as a DateTime of
        /// unspecified kind.</summary>
        public static DateTime ToUnzonedDateTime(long timestamp)
            => FromUnixMicroseconds(Meos.TimestampToUnixUs(timestamp),
                DateTimeKind.Unspecified);

        /// <summary>A DateTime as a MEOS Timestamp: the clock it reads.</summary>
        public static long ToTimestamp(DateTime moment)
            => Meos.UnixUsToTimestamp(UnixMicroseconds(moment));

        /// <summary>A MEOS DateADT as a DateOnly.</summary>
        public static DateOnly ToDateOnly(int date)
            => DateOnly.FromDayNumber(checked(UnixEpochDayNumber + Meos.DateToUnixDays(date)));

        /// <summary>A DateOnly as a MEOS DateADT.</summary>
        public static int ToDateADT(DateOnly day)
            => Meos.UnixDaysToDate(day.DayNumber - UnixEpochDayNumber);

        private const long MicrosecondsPerDay = TimeSpan.TicksPerDay / TicksPerMicrosecond;

        /// <summary>The whole microseconds of a count of ticks, refusing a tick
        /// below a microsecond.</summary>
        private static long WholeMicroseconds(long ticks, object value, string name)
        {{
            if (ticks % TicksPerMicrosecond != 0)
            {{
                throw new ArgumentOutOfRangeException(name, value,
                    "A MEOS value holds whole microseconds.");
            }}

            return ticks / TicksPerMicrosecond;
        }}

        /// <summary>A TimeSpan as a MEOS Interval, through interval_from_parts:
        /// its whole days as days and the rest as microseconds.</summary>
        public static IntPtr ToInterval(TimeSpan duration)
            => Meos.IntervalFromParts(0, checked((int)(duration.Ticks / TimeSpan.TicksPerDay)),
                WholeMicroseconds(duration.Ticks % TimeSpan.TicksPerDay, duration,
                    nameof(duration)));

        /// <summary>A MEOS Interval as a TimeSpan, through interval_to_parts; an
        /// interval with months, which has no fixed length, or beyond the range
        /// of a TimeSpan, is refused.</summary>
        public static TimeSpan ToTimeSpan(IntPtr interval)
        {{
            IntPtr parts = Marshal.AllocHGlobal(16);
            try
            {{
                Meos.IntervalToParts(interval, parts, parts + 4, parts + 8);
                int months = Marshal.ReadInt32(parts);
                int days = Marshal.ReadInt32(parts + 4);
                long us = Marshal.ReadInt64(parts + 8);
                if (months != 0)
                {{
                    throw new ArgumentOutOfRangeException(nameof(interval), months,
                        "A TimeSpan cannot state an interval with months.");
                }}

                long total = days * MicrosecondsPerDay + us;
                if (total > TimeSpan.MaxValue.Ticks / TicksPerMicrosecond
                    || total < TimeSpan.MinValue.Ticks / TicksPerMicrosecond)
                {{
                    throw new ArgumentOutOfRangeException(nameof(interval), days,
                        "A TimeSpan cannot state this interval.");
                }}

                return TimeSpan.FromTicks(total * TicksPerMicrosecond);
            }}
            finally
            {{
                Marshal.FreeHGlobal(parts);
            }}
        }}

        /// <summary>A TimeOnly as a MEOS TimeADT, through time_from_parts.</summary>
        public static long ToTimeADT(TimeOnly time)
            => Meos.TimeFromParts(WholeMicroseconds(time.Ticks, time, nameof(time)));

        /// <summary>The TimeOnly of a count of microseconds from midnight; the
        /// clock 24:00:00, which a TimeOnly ends before, is refused.</summary>
        private static TimeOnly ClockTime(long us, string name)
        {{
            if (us >= MicrosecondsPerDay)
            {{
                throw new ArgumentOutOfRangeException(name, us,
                    "A TimeOnly cannot state the clock 24:00:00.");
            }}

            return new TimeOnly(us * TicksPerMicrosecond);
        }}

        /// <summary>A MEOS TimeADT as a TimeOnly, through time_to_parts.</summary>
        public static TimeOnly ToTimeOnly(long time)
        {{
            IntPtr parts = Marshal.AllocHGlobal(8);
            try
            {{
                Meos.TimeToParts(time, parts);
                return ClockTime(Marshal.ReadInt64(parts), nameof(time));
            }}
            finally
            {{
                Marshal.FreeHGlobal(parts);
            }}
        }}

        /// <summary>A time and its offset from UTC as a MEOS TimeTzADT, through
        /// timetz_from_parts, whose offset is in whole seconds east of UTC.</summary>
        public static IntPtr ToTimetzADT((TimeOnly Time, TimeSpan Offset) timetz)
        {{
            if (timetz.Offset.Ticks % TimeSpan.TicksPerSecond != 0)
            {{
                throw new ArgumentOutOfRangeException(nameof(timetz), timetz.Offset,
                    "A MEOS time zone offset holds whole seconds.");
            }}

            return Meos.TimetzFromParts(
                WholeMicroseconds(timetz.Time.Ticks, timetz.Time, nameof(timetz)),
                checked((int)(timetz.Offset.Ticks / TimeSpan.TicksPerSecond)));
        }}

        /// <summary>A MEOS TimeTzADT as a time and its offset from UTC, through
        /// timetz_to_parts.</summary>
        public static (TimeOnly Time, TimeSpan Offset) ToTimeWithOffset(IntPtr timetz)
        {{
            IntPtr parts = Marshal.AllocHGlobal(16);
            try
            {{
                Meos.TimetzToParts(timetz, parts, parts + 8);
                return (ClockTime(Marshal.ReadInt64(parts), nameof(timetz)),
                    TimeSpan.FromSeconds(Marshal.ReadInt32(parts + 8)));
            }}
            finally
            {{
                Marshal.FreeHGlobal(parts);
            }}
        }}

        /// <summary>Each MEOS TimestampTz of an array, as a DateTime.</summary>
        internal static DateTime[] ToDateTimeArray(long[] moments)
        {{
            DateTime[] values = new DateTime[moments.Length];
            for (int i = 0; i < moments.Length; i++)
            {{
                values[i] = ToDateTime(moments[i]);
            }}

            return values;
        }}

        /// <summary>Each MEOS Timestamp of an array, as a DateTime of unspecified
        /// kind.</summary>
        internal static DateTime[] ToUnzonedDateTimeArray(long[] moments)
        {{
            DateTime[] values = new DateTime[moments.Length];
            for (int i = 0; i < moments.Length; i++)
            {{
                values[i] = ToUnzonedDateTime(moments[i]);
            }}

            return values;
        }}

        /// <summary>Each MEOS DateADT of an array, as a DateOnly.</summary>
        internal static DateOnly[] ToDateOnlyArray(int[] days)
        {{
            DateOnly[] values = new DateOnly[days.Length];
            for (int i = 0; i < days.Length; i++)
            {{
                values[i] = ToDateOnly(days[i]);
            }}

            return values;
        }}

        /// <summary>The struct MEOS answers through a pointer, as a value. MEOS
        /// allocates it for the caller, so it is released once read
        /// (<see cref="MEOSHandle.FreeWithMeos"/>).</summary>
        internal static T? ToStruct<T>(IntPtr ptr) where T : struct
        {{
            if (ptr == IntPtr.Zero)
            {{
                return null;
            }}

            try
            {{
                return Marshal.PtrToStructure<T>(ptr);
            }}
            finally
            {{
                MEOSHandle.FreeWithMeos(ptr);
            }}
        }}

        /// <summary>Each struct of an array MEOS answers, as a value, the array
        /// then released: one block holding them all where
        /// <paramref name="block"/> says so, else each struct on its
        /// own.</summary>
        internal static T[] ToStructArray<T>(IntPtr[] ptrs, bool block) where T : struct
        {{
            T[] values = new T[ptrs.Length];
            for (int i = 0; i < ptrs.Length; i++)
            {{
                values[i] = Marshal.PtrToStructure<T>(ptrs[i]);
            }}

            if (block)
            {{
                if (ptrs.Length > 0)
                {{
                    MEOSHandle.FreeWithMeos(ptrs[0]);
                }}
            }}
            else
            {{
                foreach (IntPtr ptr in ptrs)
                {{
                    MEOSHandle.FreeWithMeos(ptr);
                }}
            }}

            return values;
        }}
    }}
}}
'''

    # The error taxonomy has a file of its own, with an exception class per code;
    # the plain enums are projected as they stand.
    ENUM_EXCLUDE = ("errorCode",)

    def enum_file(self, enum: dict) -> str:
        name = enum["name"]
        lines = [
            "#nullable enable",
            "",
            f"namespace {ENUM_NAMESPACE}",
            "{",
            f"    /// <summary>The MEOS <c>{enum['name']}</c> enum, from <c>{enum.get('file', '')}</c>.</summary>",
            f'    [System.CodeDom.Compiler.GeneratedCode("MEOS.NET.ObjectGen", "{GENERATOR_VERSION}")]',
            f"    public enum {name}",
            "    {",
        ]
        for value in enum.get("values", []):
            member = value["name"]
            lines += [
                f"        /// <summary><c>{value['name']}</c></summary>",
                f"        {member} = {value['value']},",
                "",
            ]
        lines += ["    }", "}", ""]
        return "\n".join(lines)

    def error_codes(self) -> list[dict]:
        """The error taxonomy the model carries, verbatim from MEOS's own enum, each code but
        success with the name the catalog gives its error (`exception`), the name every
        binding gives it. A code without its exception stops the generation."""
        codes = self.m.om["errors"]["codes"]
        unnamed = [c["name"] for c in codes if c["value"] != 0 and not c.get("exception")]
        if unnamed:
            raise SystemExit(f"objectgen: the catalog names no exception for {unnamed}")
        return codes

    def error_base(self) -> str:
        """The exception every error MEOS raises is an instance of, as the catalog's error
        contract names it (`base`)."""
        base = self.m.om["errors"].get("base")
        if not base:
            raise SystemExit("objectgen: the catalog names no error base")
        return base

    def error_codes_file(self) -> str:
        lines = [
            "#nullable enable",
            "",
            f"namespace {ERROR_NAMESPACE}",
            "{",
            "    /// <summary>Every code MEOS raises with, and what each one means.</summary>",
            f'    [System.CodeDom.Compiler.GeneratedCode("MEOS.NET.ObjectGen", "{GENERATOR_VERSION}")]',
            "    public enum errorCode",
            "    {",
        ]
        for code in self.error_codes():
            lines += [
                f"        /// <summary>{code['meaning']} (<c>{code['name']}</c>).</summary>",
                f"        {code['name']} = {code['value']},",
                "",
            ]
        lines += ["    }", "}", ""]
        return "\n".join(lines)

    def exception_file(self, code: dict) -> str:
        cls, base = code["exception"], self.error_base()
        return f'''#nullable enable

using {ERROR_NAMESPACE};

namespace {EXCEPTION_NAMESPACE}
{{
    /// <summary>{code['meaning']} (<c>{code['name']}</c>).</summary>
    [System.CodeDom.Compiler.GeneratedCode("MEOS.NET.ObjectGen", "{GENERATOR_VERSION}")]
    public class {cls} : {base}
    {{
        internal {cls}(int level, errorCode code, string message)
            : base(level, code, message)
        {{ }}
    }}
}}
'''

    def exception_base_file(self) -> str:
        base = self.error_base()
        return f'''#nullable enable

using {ERROR_NAMESPACE};

namespace {EXCEPTION_NAMESPACE}
{{
    /// <summary>An error MEOS raised, with the code and level it raised it at.</summary>
    [System.CodeDom.Compiler.GeneratedCode("MEOS.NET.ObjectGen", "{GENERATOR_VERSION}")]
    public abstract class {base} : Exception
    {{
        public int Level {{ get; init; }}

        public errorCode Code {{ get; init; }}

        internal {base}(int level, errorCode code, string message)
            : base(message)
        {{
            this.Level = level;
            this.Code = code;
        }}
    }}
}}
'''

    def error_handling_file(self) -> str:
        """The handler MEOS calls, and the check every wrapper makes after a call.

        MEOS reports an error through the handler and returns; the value it returns
        then means nothing, so the wrapper raises what the handler recorded."""
        unknown = next(c for c in self.error_codes() if c["value"] == 1)
        lines = [
            "#nullable enable",
            "",
            f"using {EXCEPTION_NAMESPACE};",
            "",
            f"namespace {ERROR_NAMESPACE}",
            "{",
            "    /// <summary>Turns the error MEOS reports into the exception for its code.</summary>",
            f'    [System.CodeDom.Compiler.GeneratedCode("MEOS.NET.ObjectGen", "{GENERATOR_VERSION}")]',
            "    internal static class MEOSErrorHandling",
            "    {",
            "        // MEOS calls the handler on the thread whose call raises, so each thread",
            "        // keeps its own error.",
            "        [ThreadStatic]",
            f"        private static {self.error_base()}? pending;",
            "",
            "        /// <summary>Raise what MEOS reported since the last check, if anything.</summary>",
            "        internal static void CheckError()",
            "        {",
            "            if (pending is null)",
            "            {",
            "                return;",
            "            }",
            "",
            "            var raised = pending;",
            "            pending = null;",
            "            throw raised;",
            "        }",
            "",
            "        /// <summary>The handler MEOS calls; it records, and CheckError raises.</summary>",
            "        internal static void InternalErrorHandler(int level, int code, string message)",
            "            => pending = code switch",
            "            {",
        ]
        for code in self.error_codes():
            member = code["name"]
            if code["value"] == 0:
                lines.append(f"                {code['value']} => null,  // {code['name']}")
            else:
                lines.append(
                    f"                {code['value']} => new {code['exception']}("
                    f"level, errorCode.{member}, message),")
        lines += [
            "                // A code this binding does not name is still an error MEOS",
            "                // raised, so it reaches the caller rather than being dropped.",
            f"                _ => new {unknown['exception']}(",
            f"                    level, errorCode.{unknown['name']}, message),",
            "            };",
            "    }",
            "}",
            "",
        ]
        return "\n".join(lines)

    def lifecycle_file(self) -> str:
        """The session a program opens before its first MEOS call and closes after
        its last. The handler is installed first, as #meos_initialize allows, so an
        error of the initialization itself, a time zone MEOS does not know, raises
        as the error of any other call does."""
        names = ("meos_initialize_error_handler", "meos_initialize",
                 "meos_initialize_timezone", "meos_finalize")
        missing = [n for n in names if n not in codegen.SIGNATURES]
        if missing:
            sys.exit(f"objectgen: the lifecycle calls no function of the catalog: {missing}")
        handler, start, zone, stop = map(codegen.public_name, names)
        return f'''#nullable enable

using System.Runtime.InteropServices;

using {ERROR_NAMESPACE};
using MEOS.NET.Functions;

namespace {LIFECYCLE_NAMESPACE}
{{
    /// <summary>Opens and closes the MEOS session of a program.</summary>
    [System.CodeDom.Compiler.GeneratedCode("MEOS.NET.ObjectGen", "{GENERATOR_VERSION}")]
    public static class MEOSLifecycle
    {{
        // MEOS holds the function pointer of this delegate, so one reference keeps
        // it from the collector for the lifetime of the process.
        private static readonly Meos.ErrorHandlingMethod ErrorHandler =
            MEOSErrorHandling.InternalErrorHandler;

        /// <summary>Initialize MEOS, with the time zone its text input and output
        /// read and write in; an empty one is the zone of the machine.</summary>
        public static void Initialize(string timeZone)
        {{
            Meos.{handler}(Marshal.GetFunctionPointerForDelegate(ErrorHandler));
            Meos.{start}();
            Meos.{zone}(timeZone);
        }}

        /// <summary>Free what MEOS holds for the session.</summary>
        public static void Terminate()
            => Meos.{stop}();
    }}
}}
'''

    def factory_file(self) -> str:
        """The runtime factory: a MEOS value carries its own type in its header, so
        a pointer is wrapped in the exact class the model gives that type.  Every
        temporal struct starts with the Temporal header, so one discriminator
        offset serves the whole temporal side."""
        lines = [
            "#nullable enable",
            "",
            "using System.Runtime.InteropServices;",
            "",
            f"namespace {NAMESPACE}",
            "{",
            "    /// <summary>",
            "    /// Wraps a MEOS pointer in the class the model gives its runtime type.",
            "    /// The discriminator is the struct field the catalog records, read at the",
            "    /// offset the catalog's own field layout puts it at.",
            "    /// </summary>",
            "    /// <remarks>",
            "    /// This is the way back from a function on",
            "    /// <see cref=\"MEOS.NET.Functions.Meos\"/>, which answers the MEOS pointer,",
            "    /// into the object layer.",
            "    /// </remarks>",
            f'    [System.CodeDom.Compiler.GeneratedCode("MEOS.NET.ObjectGen", "{GENERATOR_VERSION}")]',
            "    public static class MEOSFactory",
            "    {",
        ]
        subtype_offset = self.m.struct_offset("Temporal", "subtype")
        subtype_values = {v["class"]: v["value"]
                          for v in self.m.om["axes"]["subtype"]["values"] if v.get("class")}

        # (discriminator field, its byte offset) per root; a root with no
        # discriminator is wrapped in the root class itself.
        discriminator = {
            root: (f"{root}.{field}", self.m.struct_offset(root, field))
            for root, field in DISCRIMINATED.items()
        }
        # Only the classes a pointer is actually wrapped in: the template subtypes
        # are Temporal at the surface (see Model.class_for_ctype).
        roots = [r for c, r in sorted(self.m.wrap_root.items())
                 if c not in TEMPORAL_STRUCTS or r == "Temporal"]
        for root in roots:
            lines += self._wrap_method(root, discriminator.get(root),
                                       subtype_offset, subtype_values)
        lines += ["    }", "}", ""]
        return "\n".join(lines)

    def _wrap_method(self, root: str, discriminator, subtype_offset: int,
                     subtype_values: dict) -> list[str]:
        """``Wrap<Root>`` and ``Wrap<Root>Array`` for one root class."""
        lines = [
            f"        /// <summary>The value at <paramref name=\"ptr\"/> as the {root}",
            f"        /// class the model gives its runtime type, owning it: the pointer is",
            "        /// a value a MEOS function answered and nothing else releases. A value",
            "        /// this layer already holds is read as another class by a C# cast,",
            "        /// never wrapped again: two owners of one value release it twice.</summary>",
            f"        public static {root}? Wrap{root}(IntPtr ptr)",
            f"            => Wrap{root}(ptr, null);",
            "",
            f"        /// <summary>The value at <paramref name=\"ptr\"/> as the {root}",
            "        /// class the model gives its runtime type, owned by",
            "        /// <paramref name=\"owner\"/>, or by a new owner where none is",
            "        /// given.</summary>",
            f"        internal static {root}? Wrap{root}(IntPtr ptr, MEOSHandle? owner)",
            "        {",
            "            if (ptr == IntPtr.Zero)",
            "            {",
            "                return null;",
            "            }",
            "",
        ]
        if root in GEODETIC_FLAG:
            struct, field, macro = GEODETIC_FLAG[root]
            bit = next(m["value"] for m in self.m.idl["macros"] if m["name"] == macro)
            offset = self.m.struct_offset(struct, field)
            geodetic, planar = self.m.by_geodetic(root)
            lines += [
                f"            // {struct}.{field}, at byte {offset}; {macro} is {bit}",
                f"            return (Marshal.ReadByte(ptr, {offset}) & {bit}) != 0",
                f"                ? new {geodetic}(ptr, owner)",
                f"                : new {planar}(ptr, owner);",
            ]
        elif discriminator is None:
            lines.append(f"            return new {root}(ptr, owner);")
        else:
            field, offset = discriminator
            # The classes this root discriminates into: those whose instances are
            # pointers to this root's struct and that carry a MeosType constant.
            # For a template subtype the leaf's concrete class is the target.
            cases = []
            for cls, temptype in self.m.meostype.items():
                value = self.m.enum_values["MeosType"].get(temptype)
                if value is None:
                    continue
                if root == "Temporal":
                    if self.m.ctype.get(cls) != "Temporal":
                        continue
                    # A leaf with concrete product classes is refined by the
                    # subtype byte; one without is the class itself.
                    target = None if any(self.m.parent.get(c) == cls
                                         for c in self.m.subtype_of) else cls
                    cases.append((value, cls, temptype, target))
                elif self.m.ctype.get(cls) == root:
                    cases.append((value, cls, temptype, cls))
            lines += [
                f"            // {field}, at byte {offset}",
                f"            return Marshal.ReadByte(ptr, {offset}) switch",
                "            {",
            ]
            for value, cls, temptype, target in sorted(cases):
                call = (f"Wrap{cls}Subtype(ptr, owner)" if target is None
                        else f"new {target}(ptr, owner)")
                lines.append(f"                {value} => {call},  // {temptype}")
            lines += [
                f"                _ => new {root}(ptr, owner),",
                "            };",
            ]
        lines += [
            "        }",
            "",
            f"        /// <summary>Every element of a C array of {root} pointers, wrapped.</summary>",
            f"        public static {root}?[] Wrap{root}Array(IntPtr[] ptrs)",
            "        {",
            f"            {root}?[] wrapped = new {root}?[ptrs.Length];",
            "            for (int i = 0; i < ptrs.Length; i++)",
            "            {",
            f"                wrapped[i] = Wrap{root}(ptrs[i]);",
            "            }",
            "",
            "            return wrapped;",
            "        }",
            "",
            f"        /// <summary>Every element of a C array of {root} values MEOS answers",
            "        /// one after another in one block, wrapped: each element is an address",
            "        /// inside the block, which is released once, with meos_free, when",
            "        /// no element holds it any more, so the elements share",
            "        /// one owner of it.</summary>",
            f"        internal static {root}?[] Wrap{root}Block(IntPtr[] ptrs)",
            "        {",
            "            MEOSHandle? owner = ptrs.Length > 0 && ptrs[0] != IntPtr.Zero",
            "                ? new MEOSHandle(ptrs[0], MEOSHandle.FreeWithMeos) : null;",
            f"            {root}?[] wrapped = new {root}?[ptrs.Length];",
            "            for (int i = 0; i < ptrs.Length; i++)",
            "            {",
            f"                wrapped[i] = Wrap{root}(ptrs[i], owner);",
            "            }",
            "",
            "            return wrapped;",
            "        }",
            "",
        ]
        if root == "Temporal":
            for leaf in sorted({self.m.parent[c] for c in self.m.subtype_of}):
                lines += [
                    f"        /// <summary>The concrete {leaf} class for the template subtype",
                    f"        /// at byte {subtype_offset}.</summary>",
                    f"        private static {leaf} Wrap{leaf}Subtype(IntPtr ptr, MEOSHandle? owner)",
                    f"            => Marshal.ReadByte(ptr, {subtype_offset}) switch",
                    "            {",
                ]
                for subtype, suffix in SUBTYPE_SUFFIX.items():
                    concrete = leaf + suffix
                    if concrete in self.m.parent:
                        lines.append(
                            f"                {subtype_values[subtype]} => new {concrete}(ptr, owner),")
                lines += [
                    f"                _ => new {leaf}(ptr, owner),",
                    "            };",
                    "",
                ]
        return lines

    def run(self, out_dir: Path) -> None:
        if out_dir.exists():
            shutil.rmtree(out_dir)
        out_dir.mkdir(parents=True)
        codegen.write_source(out_dir / "MEOSObject.g.cs", self.base_file())
        codegen.write_source(out_dir / "MEOSHandle.g.cs", self.handle_file())
        codegen.write_source(out_dir / "MEOSConvert.g.cs", self.convert_file())
        for cls in self.m.classes():
            codegen.write_source(out_dir / f"{cls}.g.cs", self.emit_class(cls))
        for subtype in SUBTYPE_SUFFIX:
            codegen.write_source(out_dir / f"I{subtype}.g.cs", self.subtype_interface(subtype))
        for struct, fields in sorted(self.held_structs.items()):
            codegen.write_source(out_dir / f"{struct}.g.cs", self.held_struct_file(struct, fields))
        for struct, (size, fields) in sorted(self.written_structs.items()):
            codegen.write_source(out_dir / f"{struct}.g.cs", 
                self.written_struct_file(struct, size, fields))
        for rec, fields in sorted(self.row_records.items()):
            codegen.write_source(out_dir / f"{rec}.g.cs", self.row_record_file(rec, fields))
        codegen.write_source(out_dir / "MEOSFactory.g.cs", self.factory_file())

    def run_enums(self, enums_dir: Path) -> int:
        """One C# enum per catalog enum, so a caller names a MEOS constant rather
        than passing the int the C API takes."""
        if enums_dir.exists():
            shutil.rmtree(enums_dir)
        enums_dir.mkdir(parents=True)
        emitted = 0
        for enum in self.m.idl.get("enums", []):
            if not enum.get("name") or enum["name"] in self.ENUM_EXCLUDE:
                continue
            codegen.write_source(enums_dir / f"{enum['name']}.g.cs", 
                self.enum_file(enum))
            emitted += 1
        return emitted

    def run_lifecycle(self, lifecycle_dir: Path) -> None:
        if lifecycle_dir.exists():
            shutil.rmtree(lifecycle_dir)
        lifecycle_dir.mkdir(parents=True)
        codegen.write_source(lifecycle_dir / "MEOSLifecycle.g.cs", self.lifecycle_file())

    def run_errors(self, errors_dir: Path, exceptions_dir: Path) -> None:
        for directory in (errors_dir, exceptions_dir):
            if directory.exists():
                shutil.rmtree(directory)
            directory.mkdir(parents=True)
        codegen.write_source(errors_dir / "errorCode.g.cs", self.error_codes_file())
        codegen.write_source(errors_dir / "MEOSErrorHandling.g.cs", self.error_handling_file())
        codegen.write_source(exceptions_dir / f"{self.error_base()}.g.cs", self.exception_base_file())
        for code in self.error_codes():
            if code["value"] == 0:
                continue
            codegen.write_source(exceptions_dir / f"{code['exception']}.g.cs",
                self.exception_file(code))


def main() -> int:
    ap = argparse.ArgumentParser(description=__doc__)
    ap.add_argument("idl", metavar="meos-idl.json", nargs="?", default=str(codegen.CATALOG),
                    help="path to the MEOS-API catalog (default: tools/meos-idl.json, #CATALOG of codegen.py)")
    ap.add_argument("--report", action="store_true",
                    help="print what each class deferred and why")
    args = ap.parse_args()

    codegen.require_catalog(args.idl)
    idl = json.loads(Path(args.idl).read_bytes().decode())
    codegen.configure(idl)
    # Populate codegen.SIGNATURES: the object layer calls the wrappers codegen.py
    # emits, so it reads their signatures from the same run that decides them.
    codegen.gen_exposed_functions([f for f in idl["functions"] if codegen.projected(f)])

    model = Model(idl)
    gen = Generator(model)
    # A type the catalog marks bindingScope (host: the time types a binding
    # casts to its language's own; none: a type no binding carries) has no
    # class, as #check_scope_classes of MEOS-API refuses one in the model, so a
    # class over one stops the generation rather than reaching the object layer.
    encodings = idl.get("typeEncodings", {})
    scoped = sorted(f"{cls} ({model.ctype[cls]}, bindingScope "
                    f"{encodings[model.ctype[cls]]['bindingScope']})"
                    for cls in model.classes()
                    if encodings.get(model.ctype.get(cls), {}).get("bindingScope"))
    if scoped:
        sys.exit("objectgen: classes over types out of the object layer: "
                 + "; ".join(scoped))
    repo_root = Path(__file__).resolve().parent.parent
    gen.run(repo_root / "MEOS.NET" / "Types")
    gen.run_errors(repo_root / "MEOS.NET" / "Errors",
                   repo_root / "MEOS.NET" / "Exceptions")
    gen.run_lifecycle(repo_root / "MEOS.NET" / "Lifecycle")
    enums = gen.run_enums(repo_root / "MEOS.NET" / "Enums")

    classes = model.classes()
    ledger_path = gen.ledger.write(repo_root)
    total_deferred = sum(len(v) for v in gen.deferred.values())
    print(f"objectgen: {len(classes)} classes, {gen.emitted} methods emitted, "
          f"{total_deferred} deferred to {ledger_path.name}, {enums} enums",
          file=sys.stderr)
    if args.report:
        for cls in classes:
            reasons = gen.deferred.get(cls, [])
            if reasons:
                print(f"--- {cls} ({len(reasons)} deferred)", file=sys.stderr)
                for r in sorted(reasons):
                    print(f"    {r}", file=sys.stderr)
    return 0


if __name__ == "__main__":
    sys.exit(main())
