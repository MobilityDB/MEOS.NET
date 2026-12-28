# MEOS.NET binding regen via MEOS-API

`codegen.py` regenerates `MEOS.NET/Functions/` from MobilityDB/MEOS-API's
unified `meos-idl.json` catalog: the public `MEOS.NET.Functions.Meos` class,
one file per MEOS header exactly as the catalog groups the declarations, plus
`Meos.Native.g.cs` with the P/Invoke declarations behind them. A method is the
C name in PascalCase — `tfloat_in` reads `TfloatIn`, `meos_initialize` reads
`MeosInitialize` — the spelling GoMEOS exports, so one rule serves the
ecosystem rather than a per-binding invention.
A macro the catalog states a value for is a constant of the file of its
header under the catalog's name, as an enum member is: `WKB_XDR` reads
`Meos.WKB_XDR`. A
macro and a function are MEOS's surface by the same predicate, so a
vendored project's macros stay out as its functions do.

`objectgen.py` regenerates `MEOS.NET/Types/*.g.cs` — the object layer —
the error taxonomy under `MEOS.NET/Errors/` and `MEOS.NET/Exceptions/`, the
class opening and closing a MEOS session under `MEOS.NET/Lifecycle/`, and
one C# enum per catalog enum under `MEOS.NET/Enums/`, from the same catalog's
`objectModel` and `enums`, which is the ecosystem-wide
source of truth for the class hierarchy implicit in MEOS.

## Running

```
tools/refresh-from-master.sh
```

derives the catalog and libmeos from MobilityDB master, as `refresh.conf` states, stages the
catalog at `tools/meos-idl.json`, which git ignores, regenerates both layers, and builds and
tests the solution. With a catalog already there, the two generators run alone; either takes
another catalog as its argument:

```
python3 tools/codegen.py
python3 tools/objectgen.py --report
```

`MEOS.NET/Functions/` is rewritten with a binding for every MEOS function in
the catalog, and
`MEOS.NET/Types/` is rewritten with one class per object-model class. `--report` lists, per class, every method the object layer leaves
to the raw binding and why.

## DllPath

`DllPath` defaults to the bare name `"meos"` so the OS loader resolves it
via `LD_LIBRARY_PATH` (Linux), `DYLD_LIBRARY_PATH` (macOS), or `PATH`
(Windows). No hardcoded developer paths. Override it without editing the
generator:

```
python3 tools/codegen.py --dll-path libmeos.so.1
```

## The object layer

One C# class per `objectModel.classes` entry, inheriting along the model's
own parent edges: the temporal lattice under `Temporal`, the `Set`/`Span`/
`SpanSet` collections under `Collection`, and `TBox`/`STBox` under `Box`. A
concrete class is the product leaf x subtype — `TFloatSeq`, `TGeomPointInst`
— and inherits its leaf, which carries the larger surface.

Every method delegates to the `Meos` method of the function
the model assigns it, reading that method's signature from `codegen.py` so
the two generators cannot disagree about a folded out-parameter. A returned
MEOS pointer goes through `MEOSFactory`, which reads the discriminator the
catalog's own struct layout puts in the value's header — `Temporal.temptype`
and `Temporal.subtype`, `Set.settype`, `Span.spantype`,
`SpanSet.spansettype` — and hands back the exact class. Every temporal
struct starts with the Temporal header, so a `TInstant *` or `TSequence *`
return is a `Temporal` at the surface whose runtime class is the concrete
one.

A class the model marks `byValue` — a grid cell, `H3Index`, `Quadbin`,
`S2Cell` — is a value MEOS passes by value rather than through a pointer,
so it is a `readonly record struct` holding the scalar of its `cType`
(`S2CellId` is a `uint64_t`, a `ulong`), equal where the scalars are equal,
with explicit conversions from and to that scalar. Its methods receive the
value it holds, and every parameter, return, out-parameter and array the
catalog types with that `cType` is the struct: `TH3Index.StartValue()`
answers an `H3Index`, `Geo.ToQuadbinCell` a `Quadbin`. It reads and writes
its formats under the portable names, and its `ToString` is its text.

The operators the model assigns a class (`classes.<C>.operators`) are
built the same way, one overload of the method their `ooName` names:
`ever_eq_tfloat_float` is `TFloat.EEqual(double)` beside the inherited
`Temporal.EEqual(Temporal)`. An operator reflected onto its right operand
(`receiver: right`) is called on its second parameter, and the other operand
is typed as the `otherClass` the model instantiates it to where that class is
below the one its C type maps to. An operator the model makes static
(`receiver: none`, an operation with no SQL commutator onto its right
operand) is a static method of its class taking the operands in SQL order:
`sub_float_tfloat` is `TFloat.TSub(double, Temporal)`. Each pair of an operator's `instantiations` that narrows the other
operand is a member of the pair's receiver class, calling the same C function:
`contains_tnumber_numspan` is `TFloat.Contains(FloatSpan)` and
`TInt.Contains(IntSpan)`. A pair a class's own operator already takes the
arguments of is that operator.

C# looks at an ancestor's members only where none of the class applies, so an
overload taking types an ancestor's arguments convert to would take that
ancestor member's calls. The class then declares the ancestor's member again,
calling the same function, and C# prefers it as the closer match:
`TNumber.Contains(Span)` calls `contains_tnumber_numspan` and the
`TNumber.Contains(TsTzSpan)` beside it calls `contains_temporal_tstzspan`.
An overload C# could not tell from another one of the class, or one taking the
very parameter types of an ancestor's member, is recorded in `GAP-LEDGER.md`
rather than emitted.

A method whose marshalling the layer does not emit — a `GSERIALIZED *`
geometry, an `Interval *`, a counted array argument, a scalar
out-parameter — is reported by `--report` and left to the raw binding, which
carries every function either way.

## Type mapping

Pointer types of any depth map to `IntPtr`. `char *` parameters with
`StringMarshalling.Utf8` map to managed `string`. Scalar types
(`int`/`int32`/`int64`/`bool`/`double`/...) map per the table in
`SCALAR_MAP` inside `codegen.py`.
