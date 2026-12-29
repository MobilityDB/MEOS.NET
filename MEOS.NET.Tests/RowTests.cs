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

using MEOS.NET.Structures;
using MEOS.NET.Types;

namespace MEOS.NET.Tests
{
    /// <summary>
    /// A function answering rows answers a list of records, one a row, its
    /// fields the columns the catalog states, in their order: the record is
    /// named after the SQL type of the row, else after the function.
    /// </summary>
    [TestClass]
    public class RowTests : MeosTest
    {
        [TestMethod]
        public void UnnestAnswersEachValueWithItsTime()
        {
            TInt t = TInt.FromText("[1@2001-01-01, 2@2001-01-02, 1@2001-01-03]")!;

            List<IntTsTzSpanSet> rows = t.Unnest();

            CollectionAssert.AreEqual(new[] { 1, 2 }, rows.Select(r => r.Value).ToArray());
            Assert.AreEqual(
                "{[2001-01-01 00:00:00+00, 2001-01-02 00:00:00+00), [2001-01-03 00:00:00+00, 2001-01-03 00:00:00+00]}",
                rows[0].Time!.ToString());
            Assert.AreEqual("{[2001-01-02 00:00:00+00, 2001-01-03 00:00:00+00)}",
                rows[1].Time!.ToString());
        }

        [TestMethod]
        public void UnnestOfAGeometryAnswersItsGeometries()
        {
            TGeometry t = TGeometry.FromText(
                "{Point(1 1)@2001-01-01, Point(2 2)@2001-01-02}")!;

            List<GeomTsTzSpanSet> rows = t.Unnest();

            CollectionAssert.AreEqual(new[] { "POINT(1 1)", "POINT(2 2)" },
                rows.Select(r => r.Value!.AsText(15)).ToArray());
        }

        [TestMethod]
        public void SplittingByTimeAnswersEachPieceWithItsBin()
        {
            TFloat t = TFloat.FromText("[1@2024-12-06, 2@2024-12-07, 3@2024-12-08]")!;

            List<TimeTFloat> rows = t.TimeSplit(Interval.In("1 day")!.Value,
                new DateTime(2024, 12, 6, 0, 0, 0, DateTimeKind.Utc), true,
                Text.FromCstring("UTC")!);

            // The last instant is in the bin of its own day, so three pieces.
            Assert.AreEqual(3, rows.Count);
            Assert.AreEqual(new DateTime(2024, 12, 6, 0, 0, 0, DateTimeKind.Utc), rows[0].Time);
            Assert.AreEqual(new DateTime(2024, 12, 7, 0, 0, 0, DateTimeKind.Utc), rows[1].Time);
            Assert.AreEqual("[3@2024-12-08 00:00:00+00]", rows[2].Temp!.ToString());
            Assert.IsInstanceOfType(rows[0].Temp, typeof(TFloat));
        }

        [TestMethod]
        public void EachAnswersTheKeysWithTheirValues()
        {
            Jsonb j = Jsonb.FromText("{\"a\": 1, \"b\": \"x\"}")!;

            List<JsonbEach> rows = j.Each();

            CollectionAssert.AreEqual(new[] { "a", "b" },
                rows.Select(r => r.Key!.ToString()).ToArray());
            Assert.AreEqual("1", rows[0].Value!.ToString());
            CollectionAssert.AreEqual(new[] { "1", "x" },
                j.EachText().Select(r => r.Value!.ToString()).ToArray());
        }

        [TestMethod]
        public void TheWarpingPathIsItsPairsOfIndexes()
        {
            TFloat t = TFloat.FromText("[1@2001-01-01, 2@2001-01-02]")!;

            List<Warp> path = t.DynTimeWarpPath(t, false);

            CollectionAssert.AreEqual(new[] { new Warp(0, 0), new Warp(1, 1) }, path);
        }

        [TestMethod]
        public void TheTilesAreNumberedFromOne()
        {
            TBox box = TBox.FromText("TBOXINT XT([1,5),[2001-01-01, 2001-01-02])")!;

            List<IndexTBox> tiles = box.ValueTilesInt(2, 0, true);

            CollectionAssert.AreEqual(new[] { 1, 2, 3 }, tiles.Select(r => r.Index).ToArray());
        }

        [TestMethod]
        public void AQuaternionIsOneRow()
        {
            Pose p = Pose.FromText("Pose(Point(1 1), 0)")!;

            Assert.AreEqual(new Quaternion(1, 0, 0, 0), p.Quaternion());
        }
    }
}
