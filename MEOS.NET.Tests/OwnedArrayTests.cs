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

using System.Diagnostics;
using System.Runtime.InteropServices;

using MEOS.NET.Functions;
using MEOS.NET.Types;

namespace MEOS.NET.Tests
{
    /// <summary>
    /// An array a MEOS function answers to its caller is read whole and then
    /// released: each text of an array of texts is a string, and repeated calls
    /// hold no memory.
    /// </summary>
    [TestClass]
    public class OwnedArrayTests : MeosTest
    {
        [TestMethod]
        public void AnArrayOfTextsAnswersOneStringPerValue()
        {
            Geo first = Geo.FromText("POINT(1 2)", 4326)!;
            Geo second = Geo.FromText("LINESTRING(0 0,1.5 1)", 4326)!;
            IntPtr values = Marshal.AllocHGlobal(2 * IntPtr.Size);
            try
            {
                Marshal.WriteIntPtr(values, 0, first.Ptr);
                Marshal.WriteIntPtr(values, IntPtr.Size, second.Ptr);

                CollectionAssert.AreEqual(
                    new[] { "POINT(1 2)", "LINESTRING(0 0,1.5 1)" },
                    Meos.GeoarrAsText(values, 2, 6));
                CollectionAssert.AreEqual(
                    new[] { "SRID=4326;POINT(1 2)", "SRID=4326;LINESTRING(0 0,1.5 1)" },
                    Meos.GeoarrAsEwkt(values, 2, 6));
            }
            finally
            {
                Marshal.FreeHGlobal(values);
                GC.KeepAlive(first);
                GC.KeepAlive(second);
            }
        }

        [TestMethod]
        public void TheArraysAnsweredAreReleasedOnceRead()
        {
            // 20,000 instants, no three of them in line: three arrays of 160 kB for each call of Coords.
            const int instants = 20000;
            DateTime start = new(2001, 1, 1, 0, 0, 0, DateTimeKind.Utc);
            string text = "[" + string.Join(", ", Enumerable.Range(0, instants).Select(
                i => $"POINT({i} {i % 2})@{start.AddSeconds(i):yyyy-MM-dd HH:mm:ss}+00")) + "]";
            TGeomPoint trip = TGeomPoint.FromText(text)!;
            Assert.AreEqual(instants, trip.Coords().Xcoords.Length);

            long before = Resident();
            for (int i = 0; i < 1000; i++)
            {
                trip.Coords();
            }

            // Without a release the calls hold 1000 * 3 * 160 kB, 480 MB.
            Assert.IsTrue(Resident() - before < 200L * 1024 * 1024);
        }

        [TestMethod]
        public void TheStatisticsOfAnArrayAreReleasedOnceByEitherWay()
        {
            Temporal[] trips = Enumerable.Range(0, 100).Select(
                i => (Temporal) TGeomPoint.FromText($"[POINT({i} 0)@2001-01-01, POINT({i} 5)@2001-01-02]")!).ToArray();
            for (int i = 0; i < 100; i++)
            {
                NDStats stats = NDStats.Make(trips, 10)!;
                Assert.AreEqual(100.0, stats.Histogram().Sum(c => c.Value), 1e-4);
                if (i % 2 == 0)
                {
                    stats.Free();
                }
            }

            GC.Collect();
            GC.WaitForPendingFinalizers();
        }

        private static long Resident()
        {
            GC.Collect();
            GC.WaitForPendingFinalizers();
            GC.Collect();
            using Process process = Process.GetCurrentProcess();
            return process.WorkingSet64;
        }
    }
}
