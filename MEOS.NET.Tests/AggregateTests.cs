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

using MEOS.NET.Types;

namespace MEOS.NET.Tests
{
    /// <summary>
    /// An aggregate of the catalog's `aggregates` is a static method of the
    /// class of its values: the transition threaded over the values from a NULL
    /// state, then the final function. Each answer is the one MobilityDB's
    /// 500_raster test states for the same tiles.
    /// </summary>
    [TestClass]
    public class AggregateTests : MeosTest
    {
        // The example of the manual: two 2x2 tiles of one 32BF band, the second
        // one pixel east and one south of the first, holding 1 and 3.
        private static Raster[] Tiles() => new[]
        {
            Raster.MakeEmpty(2, 2, 0, 2, 1, -1, 0, 0, 3857)!.AddBand(1, "32BF", 1, -9999, true)!,
            Raster.MakeEmpty(2, 2, 1, 1, 1, -1, 0, 0, 3857)!.AddBand(1, "32BF", 3, -9999, true)!,
        };

        [TestMethod]
        public void TheUnionOfTwoTilesTakesTheMeanWhereTheyOverlap()
        {
            Raster union = Raster.RasterUnion(Tiles(), 1, "MEAN")!;

            // {{1,1,NULL},{1,2,3},{NULL,3,3}}
            var (values, nodata) = union.DumpValues(1, true);
            CollectionAssert.AreEqual(
                new[] { false, false, true, false, false, false, true, false, false }, nodata);
            CollectionAssert.AreEqual(new[] { 1.0, 1, 1, 2, 3, 3, 3 },
                values.Where((_v, i) => !nodata[i]).ToArray());
        }

        [TestMethod]
        public void TheStatisticsOfABandSpanTheTiles()
        {
            BandStats stats = Raster.SummaryStatsAgg(Tiles(), 1, true)!;

            Assert.AreEqual(8, stats.Count());
            Assert.AreEqual(16.0, stats.Sum());
            Assert.AreEqual(2.0, stats.Mean());
            Assert.AreEqual(1.0, stats.Stddev());
            Assert.AreEqual(1.0, stats.Min());
            Assert.AreEqual(3.0, stats.Max());
        }

        [TestMethod]
        public void ANullValueIsARowTheAggregateSkips()
        {
            Raster[] tiles = Tiles();
            BandStats stats = Raster.SummaryStatsAgg(
                new[] { null!, tiles[0], null!, tiles[1] }, 1, true)!;

            Assert.AreEqual(8, stats.Count());
            Assert.AreEqual(16.0, stats.Sum());
        }

        [TestMethod]
        public void AnAggregateOverNoValuesIsNull()
        {
            Assert.IsNull(Raster.RasterUnion(Array.Empty<Raster>(), 1, "MEAN"));
            Assert.IsNull(Raster.SummaryStatsAgg(Array.Empty<Raster>(), 1, true));
            Assert.IsNull(TFloat.Extent(Array.Empty<TFloat>()));
            Assert.IsNull(TBool.Extent(Array.Empty<TBool>()));
        }

        // An aggregate the catalog states without a final function answers its
        // state, as #TheStatisticsOfABandSpanTheTiles answers its final
        // function's result; each answer the one PyMEOS's
        // tests/aggregators/aggregators_test.py states for the same values.
        [TestMethod]
        public void TheExtentOfTemporalNumbersIsTheirBox()
        {
            var floats = new[]
            {
                TFloat.FromText("[1@2000-01-01, 3@2000-01-03]")!,
                TFloat.FromText("[2@2000-01-02, 2@2000-01-04]")!,
            };
            Assert.AreEqual(TBox.FromText("TBOXFLOAT XT([1, 3],[2000-01-01, 2000-01-04])")!.ToString(),
                TFloat.Extent(floats)!.ToString());
        }

        [TestMethod]
        public void TheExtentOfTemporalBooleansIsTheirPeriod()
        {
            var bools = new[]
            {
                TBool.FromText("[t@2000-01-01, f@2000-01-03]")!,
                TBool.FromText("[t@2000-01-02, t@2000-01-04]")!,
            };
            Assert.AreEqual(TsTzSpan.FromText("[2000-01-01, 2000-01-04]")!.ToString(),
                TBool.Extent(bools)!.ToString());
        }
    }
}
