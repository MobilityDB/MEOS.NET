// Port of meos/examples/01_hello_world.c: reads temporal points in WKT and
// prints them in MF-JSON.

using MEOS.NET.Functions;
using MEOS.NET.Lifecycle;

namespace MEOS.NET.Examples
{
    public static class HelloWorld
    {
        private static void Show(string banner, string wkt)
        {
            IntPtr temp = Meos.TgeompointIn(wkt);
            string mfjson = Meos.TemporalAsMfjson(temp, 1, 3, 6, null!);
            Console.Write($"\n{banner}WKT:\n----\n{wkt}\n\nMF-JSON:\n--------\n{mfjson}\n");
        }

        public static int Run()
        {
            // The zone of the process, as meos_initialize takes it
            MEOSLifecycle.Initialize(string.Empty);

            Show("--------------------\n" +
                 "| Temporal Instant |\n" +
                 "--------------------\n\n",
                 "POINT(1 1)@2000-01-01");
            Show("-------------------------------------------------\n" +
                 "| Temporal Sequence with Discrete Interpolation |\n" +
                 "-------------------------------------------------\n",
                 "{POINT(1 1)@2000-01-01, POINT(2 2)@2000-01-02}");
            Show("-----------------------------------------------\n" +
                 "| Temporal Sequence with Linear Interpolation |\n" +
                 "-----------------------------------------------\n",
                 "[POINT(1 1)@2000-01-01, POINT(2 2)@2000-01-02]");
            Show("--------------------------------------------\n" +
                 "| Temporal Sequence with Step Interpolation |\n" +
                 "--------------------------------------------\n",
                 "Interp=Step;[POINT(1 1)@2000-01-01, POINT(2 2)@2000-01-02]");
            Show("---------------------------------------------------\n" +
                 "| Temporal Sequence Set with Linear Interpolation |\n" +
                 "---------------------------------------------------\n",
                 "{[POINT(1 1)@2000-01-01, POINT(2 2)@2000-01-02]," +
                 "[POINT(3 3)@2000-01-03, POINT(3 3)@2000-01-04]}");
            Show("------------------------------------------------\n" +
                 "| Temporal Sequence Set with Step Interpolation |\n" +
                 "------------------------------------------------\n",
                 "Interp=Step;{[POINT(1 1)@2000-01-01, POINT(2 2)@2000-01-02]," +
                 "[POINT(3 3)@2000-01-03, POINT(3 3)@2000-01-04]}");

            MEOSLifecycle.Terminate();
            return 0;
        }
    }
}
