// Port of meos/examples/03_ais_assemble.c, whose #main it mirrors step by
// step: reads the AIS instants of data/ais_instants.csv, assembles the trip
// and the speed over ground of each ship, and writes them to
// data/ais_trips_new.csv.

using System.Diagnostics;

using MEOS.NET.Enums;
using MEOS.NET.Functions;
using MEOS.NET.Lifecycle;

namespace MEOS.NET.Examples
{
    public static class AisAssemble
    {
        // One '*' marker is printed every NUM_INSTS_BATCH instants
        private const int NUM_INSTS_BATCH = 10000;
        // The number of ships in the input file
        private const int MAX_TRIPS = 5;

        public static int Run()
        {
            MEOSLifecycle.Initialize("UTC");
            var watch = Stopwatch.StartNew();

            // The ships in the order they first appear, and the instants of each
            var mmsis = new List<long>();
            var tripInstants = new List<List<IntPtr>>();
            var sogInstants = new List<List<IntPtr>>();
            int numRecords = 0;
            int numNulls = 0;

            Console.WriteLine($"Reading the instants (one '*' marker every {NUM_INSTS_BATCH} instants)");
            foreach (string line in File.ReadLines("data/ais_instants.csv").Skip(1))
            {
                string[] f = line.Split(',');
                if (f.Length != 5 || f.Contains(string.Empty))
                {
                    Console.WriteLine("Record with missing values ignored");
                    numNulls++;
                    continue;
                }
                numRecords++;
                if (numRecords % NUM_INSTS_BATCH == 0)
                {
                    Console.Write("*");
                    Console.Out.Flush();
                }
                long t = Meos.TimestampIn(f[0], -1);
                long mmsi = long.Parse(f[1]);
                int ship = mmsis.IndexOf(mmsi);
                if (ship < 0)
                {
                    if (mmsis.Count == MAX_TRIPS)
                    {
                        Console.Write($"The maximum number of ships in the input file is bigger than {MAX_TRIPS}");
                        MEOSLifecycle.Terminate();
                        return 1;
                    }
                    ship = mmsis.Count;
                    mmsis.Add(mmsi);
                    tripInstants.Add([]);
                    sogInstants.Add([]);
                }
                // The coordinates are WGS84 longitude and latitude, and the
                // timestamps are in UTC
                IntPtr gs = Meos.GeogpointMake2d(4326, double.Parse(f[3]), double.Parse(f[2]));
                tripInstants[ship].Add(Meos.TpointinstMake(gs, t));
                sogInstants[ship].Add(Meos.TfloatinstMake(double.Parse(f[4]), t));
            }
            Console.Write($"\n{numRecords} records read.\n{numNulls} incomplete records ignored.\n");
            Console.WriteLine($"{mmsis.Count} trips read.");

            var trips = new IntPtr[mmsis.Count];
            var sogs = new IntPtr[mmsis.Count];
            for (int i = 0; i < mmsis.Count; i++)
            {
                trips[i] = Sequences.Make(tripInstants[i], InterpType.Linear);
                sogs[i] = Sequences.Make(sogInstants[i], InterpType.Linear);
                Console.WriteLine($"MMSI: {mmsis[i]}, Number of input instants: {tripInstants[i].Count}");
                Console.WriteLine($"  Trip -> Number of instants: {Meos.TemporalNumInstants(trips[i])}, " +
                    $"Distance travelled {Meos.TpointLength(trips[i], true):F6}");
                Console.WriteLine($"  SOG -> Number of instants: {Meos.TemporalNumInstants(sogs[i])}, " +
                    $"Time-weighted average {Meos.TnumberTwavg(sogs[i]):F6}");
            }

            var lines = new List<string> { "mmsi,trip,sog" };
            for (int i = 0; i < mmsis.Count; i++)
            {
                lines.Add($"{mmsis[i]},{Meos.TemporalOut(trips[i], 6)},{Meos.TemporalOut(sogs[i], 6)}");
            }
            File.WriteAllText("data/ais_trips_new.csv", string.Join("\n", lines) + "\n");

            Console.WriteLine($"The program took {watch.Elapsed.TotalSeconds:F6} seconds to execute");
            MEOSLifecycle.Terminate();
            return 0;
        }
    }
}
