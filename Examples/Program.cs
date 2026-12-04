// Ports of the MEOS examples of MobilityDB (meos/examples). Each file is named
// after the C program it ports and prints what that program prints;
// tools/compare_examples.py holds each port to it.
//
// Usage: dotnet run --project Examples -- <program>, e.g. 01_hello_world, run
// from the meos/examples directory whose data/ the programs read and write.

using System.Runtime.InteropServices;

using MEOS.NET.Enums;
using MEOS.NET.Examples;
using MEOS.NET.Functions;

var ports = new Dictionary<string, Func<int>>
{
    ["01_hello_world"] = HelloWorld.Run,
    ["03_ais_assemble"] = AisAssemble.Run,
    ["05_berlinmod_disassemble"] = BerlinmodDisassemble.Run,
    ["06_berlinmod_clip"] = BerlinmodClip.Run,
    ["08_berlinmod_simplify"] = BerlinmodSimplify.Run,
    ["ais_transform"] = AisTransform.Run,
    ["floatspanset_agg"] = FloatspansetAgg.Run,
    ["geo_inout"] = GeoInout.Run,
};

if (args.Length != 1 || !ports.TryGetValue(args[0], out Func<int>? port))
{
    Console.Error.WriteLine($"usage: Examples <program>, one of: {string.Join(", ", ports.Keys)}");
    return 2;
}

return port();

namespace MEOS.NET.Examples
{
    public static class Sequences
    {
        /// <summary>
        /// The sequence tsequence_make makes of the instants, both bounds
        /// inclusive and normalized, as the C programs make their trips; the
        /// array is pinned for the call as PCPointSet's #Make pins its points.
        /// </summary>
        public static IntPtr Make(List<IntPtr> instants, InterpType interp)
        {
            IntPtr[] array = [.. instants];
            GCHandle pinned = GCHandle.Alloc(array, GCHandleType.Pinned);
            try
            {
                return Meos.TsequenceMake(pinned.AddrOfPinnedObject(), array.Length, true, true, (int)interp, true);
            }
            finally
            {
                pinned.Free();
            }
        }
    }
}
