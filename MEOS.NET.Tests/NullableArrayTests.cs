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
    /// An array MEOS takes as NULL (its <c>@nullable</c>) is a method's argument
    /// that can be null, which reaches MEOS as a null pointer and no elements.
    /// </summary>
    [TestClass]
    public class NullableArrayTests : MeosTest
    {
        private static readonly double[] X = { 1, 2 };
        private static readonly double[] Y = { 3, 5 };
        private static readonly long[] Times = { 0, 1000000 };

        private static Temporal Sequence(double[]? z) =>
            TPoint.MakeCoords(X, Y, z, Times, 0, false, true, true, "linear", true)!;

        private static Raster Grid() =>
            Raster.MakeEmpty(3, 2, 0, 2, 1, -1, 0, 0, 0)!
                .AddBand(1, "64BF", 7, -1, true)!
                .AddBand(2, "64BF", 8, -1, true)!;

        [TestMethod]
        public void ASequenceOfPointsIsMadeWithoutItsThirdCoordinate()
        {
            Assert.AreEqual(
                "[POINT(1 3)@2000-01-01 00:00:00+00, POINT(2 5)@2000-01-01 00:00:01+00]",
                ((TPoint) Sequence(null)).AsText(15));
        }

        [TestMethod]
        public void ASequenceOfPointsIsMadeWithItsThirdCoordinate()
        {
            Assert.AreEqual(
                "[POINT Z (1 3 7)@2000-01-01 00:00:00+00, POINT Z (2 5 8)@2000-01-01 00:00:01+00]",
                ((TPoint) Sequence(new double[] { 7, 8 })).AsText(15));
        }

        [TestMethod]
        public void AThirdCoordinateOfAnotherLengthIsRefused()
        {
            Assert.ThrowsException<ArgumentException>(() => Sequence(new double[] { 7 }));
        }

        [TestMethod]
        public void ARasterIsClippedOverEveryBandWithoutAListOfBands()
        {
            Geo cell = Geo.FromText("POLYGON((0 0,2 0,2 2,0 2,0 0))", 0)!;

            Assert.AreEqual(2, Grid().Clip(null, cell, null, true, false)!.NumBands());
            Assert.AreEqual(1, Grid().Clip(new[] { 2 }, cell, null, true, false)!.NumBands());
        }

        [TestMethod]
        public void EveryValueIsCountedWithoutAListOfValues()
        {
            ValueCount counted = Grid().ValueCount(1, true, null, 0).Single();

            Assert.AreEqual(7, counted.Value);
            Assert.AreEqual(6u, counted.Count);
            Assert.AreEqual(0u, Grid().ValueCount(1, true, new double[] { 9 }, 0).Single().Count);
        }

        [TestMethod]
        public void ARasterIsWrittenWithoutOptions()
        {
            byte[] plain = Grid().AsGdal("GTiff", null, 0)!;
            byte[] packed = Grid().AsGdal("GTiff", new[] { Text.FromCstring("COMPRESS=DEFLATE")! }, 0)!;

            // A TIFF file opens with its byte order, here little-endian.
            Assert.AreEqual((byte) 'I', plain[0]);
            Assert.AreEqual((byte) 'I', packed[0]);
            Assert.AreNotEqual(plain.Length, packed.Length);
        }
    }
}
