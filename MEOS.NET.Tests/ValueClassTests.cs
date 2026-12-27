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
    /// A base value MEOS passes by reference is a class of its own, so a method
    /// taking or answering one says which value it means rather than handing back
    /// a pointer.
    /// </summary>
    [TestClass]
    public class ValueClassTests : MeosTest
    {
        [TestMethod]
        public void ATextAnswersTheTextMeosWritesItAs()
        {
            Text text = Text.FromCstring("mobility")!;

            Assert.AreEqual("mobility", text.ToString());
            Assert.AreEqual("MOBILITY", text.Upper()!.ToString());
            Assert.AreEqual("Mobility", text.Initcap()!.ToString());
        }

        [TestMethod]
        public void AGeometryIsAGeoAndAnswersItsOwnMeasures()
        {
            Geo square = Geo.FromText("POLYGON((0 0,0 2,2 2,2 0,0 0))", 4326)!;

            Assert.IsInstanceOfType(square, typeof(Geometry));
            Assert.AreEqual(4326, square.SRID());
            StringAssert.StartsWith(square.AsText(6), "POLYGON(");
        }

        [TestMethod]
        public void AGeographyIsAValueOfItsOwnClass()
        {
            Geo geodetic = Geography.FromEWKT("POINT(4 50)")!;
            Assert.IsInstanceOfType(geodetic, typeof(Geography));
            Assert.IsInstanceOfType(Geography.FromHexEWKB(geodetic.AsHexEWKB(0)!), typeof(Geography));
            Assert.IsInstanceOfType(Geometry.FromEWKT("POINT(4 50)"), typeof(Geometry));
        }

        [TestMethod]
        public void ATemporalPointIsRelatedToAGeometryReadFromText()
        {
            var trip = (TGeomPoint)TGeomPoint.FromText("[POINT(0 0)@2000-01-01, POINT(2 0)@2000-01-02]")!;
            Assert.IsInstanceOfType(trip.StartValue(), typeof(Geometry));
            var line = (Geometry)Geo.FromText("LINESTRING(0 0,2 0)", 0)!;
            Assert.AreEqual(1.0, line.MinimumBoundingRadius().Radius);
        }

        [TestMethod]
        public void ACbufferAnswersItsCentreAsAGeometry()
        {
            CBuffer buffer = CBuffer.FromText("Cbuffer(Point(1 1),5)")!;

            Assert.AreEqual(5.0, buffer.Radius());

            Geo? centre = buffer.Point();

            Assert.IsNotNull(centre);
            Assert.AreEqual("POINT(1 1)", centre!.AsText(6));
        }

        [TestMethod]
        public void ATemporalGeoIsRestrictedByAGeometry()
        {
            Temporal trip = TGeomPoint.FromText(
                "[POINT(0 0)@2024-12-06, POINT(4 4)@2024-12-08]")!;
            Geo half = Geo.FromText("POLYGON((0 0,0 2,2 2,2 0,0 0))", 0)!;

            Temporal? inside = ((TGeo)trip).AtGeometry(half);

            // The trip leaves the square at (2,2), halfway along, so what the
            // restriction answers ends there rather than at the trip's own end.
            Assert.IsNotNull(inside);
            string text = inside!.ToString() ?? string.Empty;
            StringAssert.Contains(text, "2024-12-07");
            Assert.IsFalse(text.Contains("2024-12-08"));
        }
    }
}
