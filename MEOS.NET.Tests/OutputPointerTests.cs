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
    /// A MEOS function that answers a value and writes an array beside it,
    /// counted through another pointer, hands back both; where MEOS answers
    /// NULL, the pair is null.
    /// </summary>
    [TestClass]
    public class OutputPointerTests : MeosTest
    {
        private const string Trip =
            "[POINT(1 1)@2000-01-01, POINT(2 2)@2000-01-02, POINT(3 3)@2000-01-03]";

        [TestMethod]
        public void AnMvtGeometryAnswersItsGeometryAndItsTimesInOrder()
        {
            TPoint trip = (TPoint)TGeomPoint.FromText(Trip)!;
            STBox bounds = STBox.FromText("STBOX XT(((0,0),(10,10)),[2000-01-01, 2000-01-04])")!;

            (Geo? geom, long[] times)? answer = trip.AsMVTGeom(bounds, 4096, 0, true);

            Assert.IsNotNull(answer);
            // The geometry is a GSERIALIZED the geometry functions read.
            Assert.IsNotNull(answer!.Value.geom);
            StringAssert.StartsWith(Meos.GeoAsText(answer.Value.geom!.Ptr, 6), "LINESTRING");
            GC.KeepAlive(answer.Value.geom);

            // The times are the array MEOS counted, in order.
            long[] times = answer.Value.times;
            Assert.IsTrue(times.Length > 0, $"count was {times.Length}");
            for (int i = 1; i < times.Length; i++)
            {
                Assert.IsTrue(times[i] > times[i - 1], $"timestamp {i} is out of order");
            }
        }

        [TestMethod]
        public void AnMvtGeometryOutsideTheTileIsNull()
        {
            // tpoint_as_mvtgeom answers NULL for a trip with no representation
            // in the tile, and writes no times.
            TPoint trip = (TPoint)TGeomPoint.FromText(Trip)!;
            STBox bounds = STBox.FromText("STBOX XT(((100,100),(110,110)),[2000-01-01, 2000-01-04])")!;

            Assert.IsNull(trip.AsMVTGeom(bounds, 4096, 0, true));
        }
    }
}
