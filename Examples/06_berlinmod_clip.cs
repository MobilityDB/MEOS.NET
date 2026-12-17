/*****************************************************************************
 *
 * This MobilityDB code is provided under The PostgreSQL License.
 * Copyright (c) 2020-2026, Université libre de Bruxelles and MobilityDB
 * contributors
 *
 * Permission to use, copy, modify, and distribute this software and its
 * documentation for any purpose, without fee, and without a written
 * agreement is hereby granted, provided that the above copyright notice and
 * this paragraph and the following two paragraphs appear in all copies.
 *
 * IN NO EVENT SHALL UNIVERSITE LIBRE DE BRUXELLES BE LIABLE TO ANY PARTY FOR
 * DIRECT, INDIRECT, SPECIAL, INCIDENTAL, OR CONSEQUENTIAL DAMAGES, INCLUDING
 * LOST PROFITS, ARISING OUT OF THE USE OF THIS SOFTWARE AND ITS DOCUMENTATION,
 * EVEN IF UNIVERSITE LIBRE DE BRUXELLES HAS BEEN ADVISED OF THE POSSIBILITY
 * OF SUCH DAMAGE.
 *
 * UNIVERSITE LIBRE DE BRUXELLES SPECIFICALLY DISCLAIMS ANY WARRANTIES,
 * INCLUDING, BUT NOT LIMITED TO, THE IMPLIED WARRANTIES OF MERCHANTABILITY
 * AND FITNESS FOR A PARTICULAR PURPOSE. THE SOFTWARE PROVIDED HEREUNDER IS ON
 * AN "AS IS" BASIS, AND UNIVERSITE LIBRE DE BRUXELLES HAS NO OBLIGATIONS TO
 * PROVIDE MAINTENANCE, SUPPORT, UPDATES, ENHANCEMENTS, OR MODIFICATIONS.
 *
 *****************************************************************************/

// Port of meos/examples/06_berlinmod_clip.c, whose #read_communes,
// #read_brussels_region, #matrix_print and #main it mirrors: reads the
// BerlinMOD trips of data/berlinmod_trips.csv and prints, for each vehicle,
// the distance it travels in each commune of Brussels, inside and outside
// the region.

using System.Diagnostics;
using System.Text;

using MEOS.NET.Functions;
using MEOS.NET.Lifecycle;

namespace MEOS.NET.Examples
{
    public static class BerlinmodClip
    {
        private const int NUM_VEHICLES = 5;
        private const int NUM_COMMUNES = 19;

        // The distance of each vehicle, then of all, in total, in each commune,
        // inside and outside the region
        private static readonly double[,] distance = new double[NUM_VEHICLES + 1, NUM_COMMUNES + 3];

        private static void MatrixPrint(bool allCommunes)
        {
            var buf = new StringBuilder();
            bool Shown(int j) => allCommunes || distance[NUM_VEHICLES, j] != 0;
            void Rule(int from, int to)
            {
                for (int j = from; j < to; j++)
                {
                    if (Shown(j))
                    {
                        buf.Append("---------");
                    }
                }
            }

            buf.Append("\n                --");
            Rule(1, NUM_COMMUNES + 2);
            buf.Append("\n                | Communes");
            buf.Append("\n    --------------");
            Rule(1, NUM_COMMUNES + 2);
            buf.Append("\nVeh | Distance | ");
            for (int j = 1; j < NUM_COMMUNES + 1; j++)
            {
                if (Shown(j))
                {
                    buf.Append($"   {j,2}   ");
                }
            }
            buf.Append("|  Inside | Outside\n");
            Rule(0, NUM_COMMUNES + 3);
            buf.Append('\n');
            for (int i = 0; i < NUM_VEHICLES; i++)
            {
                buf.Append($" {i + 1,2} | {distance[i, 0],8:F3} |");
                for (int j = 1; j <= NUM_COMMUNES; j++)
                {
                    if (Shown(j))
                    {
                        buf.Append($" {distance[i, j],7:F3}");
                    }
                }
                for (int j = NUM_COMMUNES + 1; j < NUM_COMMUNES + 3; j++)
                {
                    buf.Append($" | {distance[i, j],7:F3}");
                }
                buf.Append('\n');
            }
            Rule(0, NUM_COMMUNES + 3);
            buf.Append($"\n    | {distance[NUM_VEHICLES, 0],8:F3} |");
            for (int j = 1; j <= NUM_COMMUNES; j++)
            {
                if (Shown(j))
                {
                    buf.Append($" {distance[NUM_VEHICLES, j],7:F3}");
                }
            }
            for (int j = NUM_COMMUNES + 1; j < NUM_COMMUNES + 3; j++)
            {
                if (Shown(j))
                {
                    buf.Append($" | {distance[NUM_VEHICLES, j],7:F3}");
                }
            }
            buf.Append('\n');
            Rule(0, NUM_COMMUNES + 3);
            buf.Append("\n\n");
            Console.Write(buf.ToString());
        }

        public static int Run()
        {
            var watch = Stopwatch.StartNew();
            // The zone of the process, as meos_initialize takes it
            MEOSLifecycle.Initialize(string.Empty);

            var communes = new List<IntPtr>();
            foreach (string line in File.ReadLines("data/brussels_communes.csv").Skip(1))
            {
                string[] f = line.Split(',', 4);
                if (f.Length != 4 || f.Contains(string.Empty))
                {
                    Console.WriteLine("Commune record with missing values");
                    MEOSLifecycle.Terminate();
                    return 1;
                }
                communes.Add(Meos.GeomIn(f[3], -1));
            }
            Console.WriteLine($"{communes.Count} commune records read");

            string[] region = File.ReadLines("data/brussels_region.csv").Skip(1).First().Split(',', 2);
            if (region.Length != 2 || region.Contains(string.Empty))
            {
                Console.WriteLine("Region record with missing values");
                MEOSLifecycle.Terminate();
                return 1;
            }
            IntPtr brussels = Meos.GeomIn(region[1], -1);
            Console.WriteLine("Brussels region record read");

            int numRecords = 0;
            Console.WriteLine("Processing trip records (one '*' marker per trip)");
            foreach (string line in File.ReadLines("data/berlinmod_trips.csv").Skip(1))
            {
                string[] f = line.Split(',', 5);
                if (f.Length != 5 || f.Contains(string.Empty))
                {
                    Console.WriteLine("Trip record with missing values");
                    MEOSLifecycle.Terminate();
                    return 1;
                }
                numRecords++;
                Console.Write("*");
                Console.Out.Flush();
                int veh = int.Parse(f[1]) - 1;
                IntPtr trip = Meos.TemporalFromHexwkb(f[4]);
                double d = Meos.TpointLength(trip, true) / 1000;
                distance[veh, 0] += d;
                distance[NUM_VEHICLES, 0] += d;
                for (int i = 0; i < NUM_COMMUNES; i++)
                {
                    IntPtr atgeom = Meos.TgeoAtGeom(trip, communes[i]);
                    if (atgeom != IntPtr.Zero)
                    {
                        d = Meos.TpointLength(atgeom, true) / 1000;
                        distance[veh, i + 1] += d;
                        distance[veh, NUM_COMMUNES + 1] += d;
                        distance[NUM_VEHICLES, i + 1] += d;
                        distance[NUM_VEHICLES, NUM_COMMUNES + 1] += d;
                    }
                }
                IntPtr minusgeom = Meos.TgeoMinusGeom(trip, brussels);
                if (minusgeom != IntPtr.Zero)
                {
                    d = Meos.TpointLength(minusgeom, true) / 1000;
                    distance[veh, NUM_COMMUNES + 2] += d;
                    distance[NUM_VEHICLES, NUM_COMMUNES + 2] += d;
                }
            }
            Console.Write($"\n{numRecords} trip records read.\n\n");
            // The argument states whether all communes, including those that
            // have a zero value, are printed
            MatrixPrint(false);

            MEOSLifecycle.Terminate();
            Console.WriteLine($"The program took {watch.Elapsed.TotalSeconds:F6} seconds to execute");
            return 0;
        }
    }
}
