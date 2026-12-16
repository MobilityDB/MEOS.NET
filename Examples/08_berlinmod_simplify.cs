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

// Port of meos/examples/08_berlinmod_simplify.c, whose #main it mirrors:
// reads the BerlinMOD trips of data/berlinmod_trips.csv and prints how many
// instants each keeps when simplified by Douglas-Peucker and by its
// synchronized distance variant.

using System.Diagnostics;

using MEOS.NET.Functions;
using MEOS.NET.Lifecycle;

namespace MEOS.NET.Examples
{
    public static class BerlinmodSimplify
    {
        // The distance below which an instant is dropped
        private const double DELTA_DISTANCE = 2;

        private record Trip(int VehId, int Day, int Seq, IntPtr Temp);

        public static int Run()
        {
            var watch = Stopwatch.StartNew();
            // The zone of the process, as meos_initialize takes it
            MEOSLifecycle.Initialize(string.Empty);

            var trips = new List<Trip>();
            int nulls = 0;
            foreach (string line in File.ReadLines("data/berlinmod_trips.csv").Skip(1))
            {
                string[] f = line.Split(',', 5);
                if (f.Length != 5 || f.Contains(string.Empty))
                {
                    Console.WriteLine("Record with missing values ignored");
                    nulls++;
                    continue;
                }
                trips.Add(new Trip(int.Parse(f[1]), Meos.DateIn(f[2]), int.Parse(f[3]),
                    Meos.TemporalFromHexwkb(f[4])));
            }
            Console.Write($"\n{trips.Count} records read.\n{nulls} incomplete records ignored.\n");

            foreach (Trip trip in trips)
            {
                IntPtr dp = Meos.TemporalDouglasPeuckerSimplify(trip.Temp, DELTA_DISTANCE, false);
                IntPtr sed = Meos.TemporalDouglasPeuckerSimplify(trip.Temp, DELTA_DISTANCE, true);
                Console.WriteLine($"Vehicle: {trip.VehId}, Date: {Meos.DateOut(trip.Day)}, Seq: {trip.Seq}, " +
                    $"No. of instants: {Meos.TemporalNumInstants(trip.Temp)}, " +
                    $"No. of instants DP: {Meos.TemporalNumInstants(dp)}, " +
                    $"No. of instants SED: {Meos.TemporalNumInstants(sed)}");
            }

            Console.WriteLine($"The program took {watch.Elapsed.TotalSeconds:F6} seconds to execute");
            MEOSLifecycle.Terminate();
            return 0;
        }
    }
}
