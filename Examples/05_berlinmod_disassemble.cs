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

// Port of meos/examples/05_berlinmod_disassemble.c, whose #main it mirrors:
// reads the BerlinMOD trips of data/berlinmod_trips.csv and writes their
// instants to data/berlinmod_instants.csv in the order of their timestamps,
// an instant of a lower trip first on a tie, as the C program's search for
// the earliest next instant orders them.

using System.Diagnostics;

using MEOS.NET.Functions;
using MEOS.NET.Lifecycle;

namespace MEOS.NET.Examples
{
    public static class BerlinmodDisassemble
    {
        private record Trip(int TripId, int VehId, int Day, int Seq, IntPtr[] Instants);

        public static int Run()
        {
            var watch = Stopwatch.StartNew();
            // The zone of the process, as meos_initialize takes it
            MEOSLifecycle.Initialize(string.Empty);

            var trips = new List<Trip>();
            foreach (string line in File.ReadLines("data/berlinmod_trips.csv").Skip(1))
            {
                string[] f = line.Split(',', 5);
                if (f.Length != 5 || f.Contains(string.Empty))
                {
                    Console.WriteLine("Trip record with missing values");
                    MEOSLifecycle.Terminate();
                    return 1;
                }
                IntPtr trip = Meos.TemporalFromHexwkb(f[4]);
                trips.Add(new Trip(int.Parse(f[0]), int.Parse(f[1]), Meos.DateIn(f[2]), int.Parse(f[3]),
                    Meos.TemporalInstants(trip)));
            }

            // The next instant of each trip, the earliest first
            var next = new PriorityQueue<(int Trip, int N), (long T, int Trip)>();
            for (int i = 0; i < trips.Count; i++)
            {
                next.Enqueue((i, 0), (Meos.TemporalStartTimestamptz(trips[i].Instants[0]), i));
            }

            var lines = new List<string> { "tripid,vehid,day,seqno,geom,t" };
            while (next.TryDequeue(out (int Trip, int N) at, out (long T, int Trip) key))
            {
                Trip trip = trips[at.Trip];
                IntPtr inst = trip.Instants[at.N];
                string geom = Meos.GeoAsEwkt(Meos.TgeoStartValue(inst), 6);
                lines.Add($"{trip.TripId},{trip.VehId},{Meos.DateOut(trip.Day)},{trip.Seq},{geom}," +
                    Meos.TimestamptzOut(key.T));
                if (at.N + 1 < trip.Instants.Length)
                {
                    next.Enqueue((at.Trip, at.N + 1),
                        (Meos.TemporalStartTimestamptz(trip.Instants[at.N + 1]), at.Trip));
                }
            }
            File.WriteAllText("data/berlinmod_instants.csv", string.Join("\n", lines) + "\n");

            Console.Write($"{trips.Count} trip records read from file 'berlinmod_trips.csv'.");
            Console.Write($"\n{lines.Count - 1} observation records written in file 'berlinmod_instants.csv'.\n");
            Console.WriteLine($"The program took {watch.Elapsed.TotalSeconds:F6} seconds to execute");
            MEOSLifecycle.Terminate();
            return 0;
        }
    }
}
