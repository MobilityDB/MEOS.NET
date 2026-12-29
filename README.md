# MEOS.NET

__Author__: Dudziak Thomas

__My website__ : https://dudziak-thomas.be/

MEOS.NET is the .NET binding of [MEOS](https://libmeos.org/), the C library of [MobilityDB](https://github.com/MobilityDB/MobilityDB). Both of its layers are generated from the catalog of the MEOS functions: `MEOS.NET.Functions`, one method per MEOS function, and `MEOS.NET.Types`, one class per MEOS type. [GENERATION.md](GENERATION.md) states how.

## What's in this project?

The solution holds :

- The MEOS.NET wrapper
- The unit tests of MEOS.NET
- An example application based on the wrapper

## Build

The build needs the .NET 8 SDK alone. At the root of the solution, run:

```
dotnet build
```

Running a program that uses MEOS.NET needs `libmeos`, built from MobilityDB with `-DMEOS=ON -DALL=ON`, where the system loader finds it: `LD_LIBRARY_PATH` on Linux, `DYLD_LIBRARY_PATH` on macOS, `PATH` on Windows.

## Run the unit tests

To run the unit tests, run the following command in the MEOS.NET.Tests folder. 

```
dotnet test
```

## Run the sample application

A sample application is provided under the ExampleApp/ folder. To run the application, please run the following command under the ExampleApp/ folder :

```
dotnet run
```

## More examples

[MEOS.NET-Examples](https://github.com/MobilityDB/MEOS.NET-Examples) ports the C programs of
MobilityDB's meos/examples to MEOS.NET, each printing what its C program prints.
