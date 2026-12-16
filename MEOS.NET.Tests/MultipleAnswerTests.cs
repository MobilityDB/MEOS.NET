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

using MEOS.NET.Functions;
using MEOS.NET.Structures;
using MEOS.NET.Types;

namespace MEOS.NET.Tests
{
    /// <summary>
    /// A call that answers several values answers them together, so the method
    /// answers a tuple and the call is made once — the halves of one answer
    /// come from one call.
    /// </summary>
    [TestClass]
    public class MultipleAnswerTests : MeosTest
    {
        private const string Trip =
            "[POINT(1 1)@2000-01-01, POINT(2 2)@2000-01-02, POINT(3 3)@2000-01-03]";

        [TestMethod]
        public void SplittingByTimeAnswersThePiecesAndTheirBins()
        {
            Temporal trip = TFloat.FromText(
                "[1@2024-12-06, 2@2024-12-07, 3@2024-12-08]")!;

            (Temporal?[] pieces, DateTime[] bins) = trip.TimeSplit(
                Interval.In("1 day")!.Value,
                new DateTime(2024, 12, 6, 0, 0, 0, DateTimeKind.Utc),
                true);

            Assert.AreEqual(pieces.Length, bins.Length);
            Assert.IsTrue(pieces.Length > 1);
            Assert.AreEqual(new DateTime(2024, 12, 6, 0, 0, 0, DateTimeKind.Utc),
                bins[0]);
        }

        [TestMethod]
        public void SplittingBySpaceAnswersThePiecesAndTheirBins()
        {
            Temporal trip = TGeomPoint.FromText(Trip)!;
            IntPtr origin = Meos.GeomIn("POINT(0 0)", -1);

            (IntPtr[] fragments, IntPtr[] bins) = Meos.TgeoSpaceSplit(
                trip.Ptr, 2.0, 2.0, 2.0, origin, false, true);
            GC.KeepAlive(trip);

            Assert.AreEqual(fragments.Length, bins.Length);
            Assert.IsTrue(fragments.Length > 0, $"count was {fragments.Length}");
            for (int i = 0; i < fragments.Length; i++)
            {
                // Each fragment is a temporal point and each bin the geometry it
                // falls in, so both read back through their own MEOS functions.
                StringAssert.Contains(Meos.TspatialAsText(fragments[i], 6), "POINT");
                StringAssert.StartsWith(Meos.GeoAsText(bins[i], 6), "POINT");
            }
        }

        [TestMethod]
        public void EachAnswersTheKeysAndTheirValues()
        {
            Jsonb jb = Jsonb.FromText("{\"a\": 1, \"b\": \"two\"}")!;

            (IntPtr[] keys, IntPtr[] values) = Meos.JsonbEach(jb.Ptr);
            GC.KeepAlive(jb);

            Assert.AreEqual(2, keys.Length);
            Assert.AreEqual(keys.Length, values.Length);
            Assert.AreEqual("a", Meos.TextOut(keys[0]));
            Assert.AreEqual("b", Meos.TextOut(keys[1]));
            Assert.AreEqual("1", Meos.JsonbOut(values[0]));
            Assert.AreEqual("\"two\"", Meos.JsonbOut(values[1]));
        }
    }
}
