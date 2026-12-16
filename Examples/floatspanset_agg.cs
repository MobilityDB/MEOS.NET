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

// Port of meos/examples/floatspanset_agg.c, whose #main it mirrors: reads the
// float span sets of data/floatspanset.csv and prints the union of those of
// each of ten groups.

using System.Diagnostics;

using MEOS.NET.Functions;
using MEOS.NET.Lifecycle;

namespace MEOS.NET.Examples
{
    public static class FloatspansetAgg
    {
        private const int NUM_GROUPS = 10;

        public static int Run()
        {
            // The zone of the process, as meos_initialize takes it
            MEOSLifecycle.Initialize(string.Empty);
            var watch = Stopwatch.StartNew();

            var state = new IntPtr[NUM_GROUPS];
            int numRecords = 0;
            int numNulls = 0;
            foreach (string line in File.ReadLines("data/floatspanset.csv").Skip(1))
            {
                // A record is k,"<span set>", the span set not empty
                string[] f = line.Split(',', 2);
                if (f.Length != 2 || f[1].Length < 3 || f[1][0] != '"' || f[1][^1] != '"')
                {
                    Console.WriteLine("Record with missing values ignored");
                    numNulls++;
                    continue;
                }
                numRecords++;
                int k = int.Parse(f[0]);
                IntPtr ss = Meos.FloatspansetIn(f[1][1..^1]);
                state[k % NUM_GROUPS] = Meos.SpansetUnionTransfn(state[k % NUM_GROUPS], ss);
                Console.WriteLine($"k: {k}, spanset: {Meos.SpansetOut(ss, 3)}");
            }
            Console.Write($"\n{numRecords} records read.\n{numNulls} incomplete records ignored.\n");

            for (int i = 0; i < NUM_GROUPS; i++)
            {
                IntPtr final = Meos.SpansetUnionFinalfn(state[i]);
                Console.WriteLine("----------");
                Console.WriteLine($"Group: {i + 1}");
                Console.WriteLine("----------");
                Console.WriteLine($"spanset: {Meos.SpansetOut(final, 3)}");
            }

            Console.WriteLine($"The program took {watch.Elapsed.TotalSeconds:F6} seconds to execute");
            MEOSLifecycle.Terminate();
            return 0;
        }
    }
}
