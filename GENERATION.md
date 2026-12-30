# MEOS.NET generation

MEOS.NET is a projection of the MEOS-API catalog (`meos-idl.json`), derived from MobilityDB master.
This document states the rule every MobilityDB binding follows, as MobilityDB's
`doc/contributing/generation/BINDINGS.md` writes it, and how MEOS.NET meets each part of it.

## The generators

- `tools/codegen.py` writes the flat layer, `MEOS.NET/Functions/`: the P/Invoke declarations of
  `Meos.Native.g.cs` and the public `Meos` class, one file per header the catalog's `file` names,
  which also holds a constant for each macro of that header the catalog states a value for, and
  `MeosNetVersion.g.cs`, the version pair of MEOS.NET under its own name, `MeosNetVersion` and
  `MeosNetFullVersion`, each name derived from the binding's name, `MEOS.NET`, as MobilityDuck writes
  `mobilityduckVersion`.
- `tools/objectgen.py` writes the object layer, `MEOS.NET/Types/`, the error taxonomy, the class
  opening and closing a MEOS session, `MEOS.NET/Lifecycle/`, and one C# enum
  per catalog enum under `MEOS.NET/Enums/`, from the catalog's `objectModel` and `enums`.
- `tools/refresh-from-master.sh` derives the catalog and libmeos from MobilityDB master through
  MEOS-API's `refresh-binding.sh` and regenerates both layers; `tools/refresh.conf` is its last leg.

## The rule, part by part

1. **A binding binds every catalog function of an enabled family.** `tools/codegen.py` binds every
   catalog function of every family; it keeps no list of headers or families, so a new family reaches
   `Functions/` with the next catalog. MEOS.NET departs from this part on two counts: no build option
   drops a family, and a `vendored` entry whose `api` is `public`, as `numeric_in` and `numeric_out`
   are, is bound (`#projected`), since libmeos exports it as MEOS's own.
2. **A binding has two layers.** `Functions/` binds every function rule 1 selects, the internal ones
   included. `Types/` leaves out the functions of the `meos_internal` group: over `main` it calls 3673
   distinct functions of `Meos`, and of the 693 of `Meos.meos_internal*.g.cs` only `skiplist_free`,
   which no method calls and the owner of a `SkipList` releases it with (see Who releases a value).
3. **A function is declared from its catalog signature.** Each `[LibraryImport]` declaration is
   written from the catalog signature and binds the C symbol by name; MEOS.NET includes no header
   and reads none.
4. **A binding generates from the catalog of the MEOS it builds against.** CI derives the catalog and
   libmeos from one MobilityDB commit, master, through MEOS-API's `provision-meos` action with
   `build-libmeos: "true"` (`.github/workflows/ci.yml`), regenerates both layers and builds and tests
   them against that libmeos.
5. **A binding's object layer is generated from the catalog's object model.** `tools/objectgen.py`
   removes `Types/` and writes every file of it again, 231 `.g.cs` files over the catalog of
   MobilityDB `b4b85824c2`: every class, method, name and default string comes from `objectModel`,
   and no hand-written class stands beside them.
   A function whose catalog signatures state the columns of its rows (`sqlSignatures[].columns`)
   answers a `List` of records, one a row, or the record of its one row, as every binding does:
   the record's fields are the columns, in their order, named in the C# idiom (`frame_id` is
   `FrameId`); the record is named after the SQL type of the row (`time_tfloat` is `TimeTFloat`,
   `warp` is `Warp`), each word spelled as the class of that name spells it, or after the SQL function where the row is a `record` (`jsonbEach` is
   `JsonbEach`), and a struct MEOS answers with those fields is that record (`GeomVal`). A member
   whose signatures over a class name several records goes to the classes below it, each
   answering its own (`TFloat.TimeSplit` answers `List<TimeTFloat>`). 66 records are written
   (`tools/objectgen.py` #as_rows).

## What is written by hand

`Functions/MeosSafeExecution.cs` and `ExampleApp/`.

## Who releases a value

MEOS allocates every value it answers with its allocator, which the .NET collector cannot see,
so each value of the object layer has one owner, a `MEOSHandle` (a `SafeHandle`), that releases it
once: when `Dispose` is called on any object standing for it, or else when the collector finalizes
the owner. What releases it is the catalog's to say (MEOS-API's `parser/ownership.py`): the
`release` every function answering one value of the class's C type states, the releaser taking
the pointer alone: `meos_free` for a value MEOS answers in one block (`MEOSHandle.FreeWithMeos`,
which also frees the strings, byte buffers and arrays MEOS answers), `RTree` is released
with `rtree_free`, `SkipList` with `skiplist_free`, `RTreeNNCursor` with `rtree_nn_cursor_close`);
that releaser's method disposes the value through the owner. A class whose values the catalog
states no release of (`MeosArray`, `PCSchema`, `Raster`) gets an owner releasing nothing
(`MEOSHandle.Unreleased`) (`tools/objectgen.py` #Model.release_of, #class_release, #unreleased).

- Only a pointer a MEOS call answers gets a new owner (`MEOSFactory.Wrap<Root>`). A value read as
  another class is the same object, by a C# cast, and values MEOS answers one after another in one
  block (`spanset_spans` answers a `Span *`) share the owner of the block (`Wrap<Root>Block`,
  #is_block): wrapping a pointer an object already holds would release it twice.
- Every method holds the owners of the values it hands MEOS until MEOS returns (`MEOSHold`,
  #hold_line), so a value collected or disposed during the call outlives it, and a disposed value
  raises `ObjectDisposedException` rather than reaching MEOS. A cursor's owner holds the tree it
  walks until the cursor is closed: the catalog states the tree `params[].ownership` "borrowed" (#borrowed_args).
- An argument the catalog states the call takes (`params[].ownership` `freed`, or `replaced` by
  the answer: `temporal_append_tinstant`'s `temp`) is given up by its owner after the call
  (`MEOSObject.Relinquish`, #TAKEN), which then never releases it; a member taking the values of
  an array argument (`tinstant_make_free`) stays in the flat layer (#takes_an_array). A result
  the catalog states MEOS keeps (`ownership` `borrowed`) gets no owner of this layer: a member
  answering one as a class stays in the flat layer.
- A null element of an array of objects is a NULL, which a method refuses before the call with the
  error MobilityDB raises for one, `null array element not allowed in this context`
  (`MEOSConvert.RefuseNull`); the method of an aggregate skips a null value, as an aggregate skips
  a NULL row. A null given for an argument is a NULL as well: MEOS answers its error for an
  argument it needs, and reads one whose NULL has a meaning (`shape.nullable`).
- A struct, a byte buffer or a block of structs MEOS answers is copied into .NET and released at
  once (`MEOSConvert.ToStruct`, `ToStructArray`).

A pointer read off `Ptr` and handed to `Meos` directly is valid while its object is alive; the
caller keeps the object alive across the call (`GC.KeepAlive`).
