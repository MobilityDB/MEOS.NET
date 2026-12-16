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
using MEOS.NET.Types;

namespace MEOS.NET.Tests
{
    /// <summary>
    /// The extended WKB of a geometry is a buffer whose length MEOS states
    /// through a pointer, so the array a caller gets is exactly as long as the
    /// data — which the hex form of the same value states independently.
    /// </summary>
    [TestClass]
    public class ExtendedWkbTests : MeosTest
    {
        private const string Line = "LINESTRING(1 1, 2 2, 3 4)";

        [TestMethod]
        public void TheBufferIsAsLongAsTheHexFormSays()
        {
            Geo line = Geo.FromText(Line, 4326)!;

            byte[]? ewkb = line.AsEWKB(Meos.WkbVariantFromEndian("ndr"));
            string hex = line.AsHexEWKB(Meos.WkbVariantFromEndian("ndr"));

            Assert.IsNotNull(ewkb);
            Assert.AreEqual(hex.Length, ewkb!.Length * 2);
            Assert.AreEqual(hex.ToUpperInvariant(), Convert.ToHexString(ewkb));
        }

        [TestMethod]
        public void AGeometryRoundTripsThroughItsOwnEWKB()
        {
            Geo line = Geo.FromText(Line, 4326)!;

            Geo? read = Geo.FromEWKB(line.AsEWKB(Meos.WkbVariantFromEndian("ndr"))!, 4326);

            Assert.IsNotNull(read);
            Assert.AreEqual(line.ToString(), read!.ToString());
        }
    }
}
