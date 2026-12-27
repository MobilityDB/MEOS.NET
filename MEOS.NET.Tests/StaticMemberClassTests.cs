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
    /// A static member the catalog says answers a value of its class is typed as
    /// that class, so its answer is used without a cast. The factory wraps the
    /// value in the class its header names, and the cast the member makes throws
    /// where the two differ, so each call here also holds the declared class to
    /// the value MEOS answers.
    /// </summary>
    [TestClass]
    public class StaticMemberClassTests : MeosTest
    {
        private static readonly DateTime Day = new(2000, 1, 1, 0, 0, 0, DateTimeKind.Utc);

        [TestMethod]
        public void AReaderAnswersItsClass()
        {
            TFloat temp = TFloat.FromText("[1@2000-01-01, 3@2000-01-03]")!;
            Assert.AreEqual(3.0, temp.MaxValue());
            TGeomPoint point = TGeomPoint.FromEWKT("SRID=3812;POINT(1 2)@2000-01-01")!;
            TGeomPoint read = TGeomPoint.FromMFJSON(point.AsMFJSON(0, 0, 6, "EPSG:3812"))!;
            Assert.AreEqual(point.ToString(), read.ToString());
            Geometry line = Geometry.FromEWKT("LINESTRING(0 0,2 0)")!;
            Assert.AreEqual(1.0, line.MinimumBoundingRadius().Radius);
            Geography place = Geography.FromEWKT("POINT(4 50)")!;
            Geography same = Geography.FromHexEWKB(place.AsHexEWKB(0)!)!;
            Assert.AreEqual(place.AsText(6), same.AsText(6));
            IntSet set = IntSet.FromText("{1, 2}")!;
            IntSpan span = IntSpan.FromText("[1, 3)")!;
            IntSpanSet spans = IntSpanSet.FromText("{[1, 3)}")!;
            Assert.AreEqual("{1, 2} [1, 3) {[1, 3)}", $"{set} {span} {spans}");
        }

        [TestMethod]
        public void AConstructorAnswersItsClass()
        {
            TFloatInst inst = TFloatInst.Make(1.5, Day)!;
            Assert.AreEqual(1.5, inst.MaxValue());
            IntSet set = IntSet.Make([1, 2])!;
            FloatSpan span = FloatSpan.Make(1, 2, true, false)!;
            Assert.AreEqual("{1, 2} [1, 2)", $"{set} {span}");
            TsTzSpan day = TsTzSpan.Make(Day, Day.AddDays(1), true, true)!;
            TFloatSeq constant = TFloatSeq.FromBaseTstzspan(2.0, day, "step")!;
            TFloat shaped = TFloat.FromBaseTemp(4.0, constant)!;
            Assert.AreEqual(4.0, shaped.MaxValue());
            TPoint geometric = TPoint.Make(Geometry.FromEWKT("POINT(1 2)")!, Day)!;
            Assert.IsInstanceOfType(geometric, typeof(TGeomPointInst));
            TPoint geodetic = TPoint.Make(Geography.FromEWKT("POINT(4 50)")!, Day)!;
            Assert.IsInstanceOfType(geodetic, typeof(TGeogPointInst));
        }

        [TestMethod]
        public void AnOperationOnAValueAnswersItsClass()
        {
            IntSet left = IntSet.Minus(3, IntSet.FromText("{1, 2}")!)!;
            Assert.AreEqual("{3}", left.ToString());
            TFloat rest = TFloat.TSub(5.0, TFloat.FromText("1@2000-01-01")!)!;
            Assert.AreEqual(4.0, rest.MaxValue());
            IntSpan bin = IntSpan.GetBin(7, 5, 0)!;
            Assert.AreEqual("[5, 10)", bin.ToString());
        }
    }
}
