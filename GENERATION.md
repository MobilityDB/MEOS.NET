# MEOS.NET generation

MEOS.NET is a projection of the MEOS-API catalog (`meos-idl.json`), derived from MobilityDB master.
This document states the rule every MobilityDB binding follows, as MobilityDB's
`doc/contributing/generation/BINDINGS.md` writes it, and how MEOS.NET meets each part of it.

## The generators

- `tools/codegen.py` writes the flat layer, `MEOS.NET/Functions/`: the P/Invoke declarations of
  `Meos.Native.g.cs` and the public `Meos` class, one file per header the catalog's `file` names.
- `tools/objectgen.py` writes the object layer, `MEOS.NET/Types/`, the error taxonomy and one C# enum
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
   included. `Types/` leaves out the functions of the `meos_internal` group: over `main` it calls 3674
   distinct functions of `Meos`, and none of the 693 of `Meos.meos_internal*.g.cs`.
3. **A function is declared from its catalog signature.** Each `[LibraryImport]` declaration is
   written from the catalog signature and binds the C symbol by name; MEOS.NET includes no header
   and reads none.
4. **A binding generates from the catalog of the MEOS it builds against.** CI derives the catalog and
   libmeos from one MobilityDB commit, master, through MEOS-API's `provision-meos` action with
   `build-libmeos: "true"` (`.github/workflows/ci.yml`), regenerates both layers and builds and tests
   them against that libmeos.
5. **A binding's object layer is generated from the catalog's object model.** `tools/objectgen.py`
   removes `Types/` and writes every file of it again, 161 `.g.cs` files on `main`: every class,
   method, name and default string comes from `objectModel`, and no hand-written class stands beside
   them.

## What is written by hand

`Functions/MeosNetVersion.cs` (MEOS.NET's own version, which the catalog does not state),
`Functions/MeosSafeExecution.cs`, `Lifecycle/MEOSLifecycle.cs` and `ExampleApp/`.
