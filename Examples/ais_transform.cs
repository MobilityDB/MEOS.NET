// Port of meos/examples/ais_transform.c, whose #main it mirrors: transforms
// an AIS trip from SRID 4326 to SRID 25832.

using MEOS.NET.Functions;
using MEOS.NET.Lifecycle;

namespace MEOS.NET.Examples
{
    public static class AisTransform
    {
        public static int Run()
        {
            // The zone of the process, as meos_initialize takes it
            MEOSLifecycle.Initialize(string.Empty);

            IntPtr trip = Meos.TgeompointIn(
                "SRID=4326;[POINT(6.369747 55.209627)@2023-01-08 18:21:44+01," +
                "POINT(6.368953 55.210777)@2023-01-08 18:22:55+01," +
                "POINT(6.368603 55.211165)@2023-01-08 18:23:15+01," +
                "POINT(6.367535 55.212192)@2023-01-08 18:23:44+01," +
                "POINT(6.36672 55.21301)@2023-01-08 18:24:05+01," +
                "POINT(6.355373 55.22781)@2023-01-08 18:30:15+01," +
                "POINT(6.35513 55.228128)@2023-01-08 18:30:25+01," +
                "POINT(6.352437 55.23207)@2023-01-08 18:32:54+01," +
                "POINT(6.352097 55.232548)@2023-01-08 18:33:15+01," +
                "POINT(6.351793 55.23299)@2023-01-08 18:33:34+01]");
            Console.WriteLine("----------------------------");
            Console.WriteLine(" Original trip in SRID 4326");
            Console.WriteLine($"----------------------------\n{Meos.TspatialAsEwkt(trip, 6)}");

            IntPtr tripOut = Meos.TspatialTransform(trip, 25832);
            Console.WriteLine("--------------------------------");
            Console.WriteLine(" Transformed trip in SRID 25832");
            Console.WriteLine($"--------------------------------\n{Meos.TspatialAsEwkt(tripOut, 6)}");

            MEOSLifecycle.Terminate();
            return 0;
        }
    }
}
