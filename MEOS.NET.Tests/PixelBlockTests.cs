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
    /// A block of pixels is one rectangular array: its rows and columns are the
    /// array's own, a null element is a pixel left without data, and the block
    /// of pixels to leave unset is null where every pixel is set.
    /// </summary>
    [TestClass]
    public class PixelBlockTests : MeosTest
    {
        private static Raster Grid(double initial) =>
            Raster.MakeEmpty(3, 2, 0, 2, 1, -1, 0, 0, 4326)!
                .AddBand(1, "64BF", initial, -1, true)!;

        [TestMethod]
        public void ABlockSetsItsPixelsRowByRowAndANullElementHasNoData()
        {
            Raster raster = Grid(0).SetValues(1, 1, 1, new double?[,]
            {
                { 1.5, null, 3.5 },
                { 4.5, 5.5, 6.5 },
            }, null, false)!;

            List<PixelAsPoints> pixels = raster.PixelAsPoints(1, true);

            // Five pixels hold data; the one given null has none.
            Assert.AreEqual(5, pixels.Count);
            Assert.AreEqual(1.5 + 3.5 + 4.5 + 5.5 + 6.5, pixels.Sum(p => p.Val));
            // The first row of the array is the first row of the raster.
            Assert.AreEqual(3.5, pixels.Single(p => p.X == 3 && p.Y == 1).Val);
            Assert.AreEqual(4.5, pixels.Single(p => p.X == 1 && p.Y == 2).Val);
        }

        [TestMethod]
        public void APixelTheBlockLeavesUnsetKeepsItsValue()
        {
            Raster raster = Grid(7).SetValues(1, 1, 1, new double?[,]
            {
                { 1, 2, 3 },
                { 4, 5, 6 },
            }, new bool?[,]
            {
                { false, true, false },
                { false, false, true },
            }, false)!;

            List<PixelAsPoints> pixels = raster.PixelAsPoints(1, true);

            Assert.AreEqual(6, pixels.Count);
            Assert.AreEqual(7.0, pixels.Single(p => p.X == 2 && p.Y == 1).Val);
            Assert.AreEqual(7.0, pixels.Single(p => p.X == 3 && p.Y == 2).Val);
            Assert.AreEqual(1 + 7 + 3 + 4 + 5 + 7, pixels.Sum(p => p.Val));
        }
    }
}
