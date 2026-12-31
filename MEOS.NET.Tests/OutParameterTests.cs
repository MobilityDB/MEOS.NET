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
    /// MEOS answers some values through an out-parameter and returns whether the
    /// value exists at all, so those methods answer the value or null.
    /// </summary>
    [TestClass]
    public class OutParameterTests : MeosTest
    {
        [TestMethod]
        public void ABoxAnswersTheBoundsItHas()
        {
            TBox box = TBox.FromText("TBOXFLOAT XT([1.0, 3.0],[2024-12-06, 2024-12-08])")!;

            Assert.AreEqual(1.0, box.XMin());
            Assert.AreEqual(3.0, box.XMax());
            Assert.AreEqual(true, box.TMinInc());
        }

        [TestMethod]
        public void ATemporalH3IndexAnswersTheCellsItHolds()
        {
            // th3index_value_n and th3index_value_at_timestamptz write an
            // H3Index, a uint64_t, through their result pointer, and the
            // method answers it as the H3Index it is.
            TH3Index cells = TH3Index.FromText(
                "[831c02fffffffff@2001-01-01, 831c00fffffffff@2001-01-02]")!;
            DateTime second = new DateTime(2001, 1, 2, 0, 0, 0, DateTimeKind.Utc);

            Assert.AreEqual<H3Index?>(new H3Index(0x831c02fffffffffUL), cells.ValueN(1));
            Assert.AreEqual<H3Index?>(new H3Index(0x831c00fffffffffUL), cells.ValueN(2));
            Assert.IsNull(cells.ValueN(3));
            Assert.AreEqual<H3Index?>(new H3Index(0x831c00fffffffffUL),
                cells.ValueAtTimestamp(second, true));
        }

        [TestMethod]
        public void AnH3IndexSetAnswersTheCellsItHolds()
        {
            // h3indexset_value_n, over a set MEOS keeps in ascending order.
            H3IndexSet set = (H3IndexSet)H3IndexSet.FromText("{831c02fffffffff, 831c00fffffffff}")!;

            Assert.AreEqual<H3Index?>(new H3Index(0x831c00fffffffffUL), set.ValueN(1));
            Assert.AreEqual<H3Index?>(new H3Index(0x831c02fffffffffUL), set.ValueN(2));
        }

        [TestMethod]
        public void ABoxAnswersNullForABoundItDoesNotHave()
        {
            TBox box = TBox.FromText("TBOX T([2024-12-06, 2024-12-08])")!;

            Assert.IsNull(box.XMin());
            Assert.IsNull(box.XMax());
            Assert.IsNotNull(box.TMinInc());
        }

        [TestMethod]
        public void ASetAnswersTheValueAtAnIndex()
        {
            Set set = FloatSet.FromText("{1.5, 2.5, 3.5}")!;

            Assert.AreEqual(1.5, ((FloatSet)set).ValueN(1));
            Assert.AreEqual(3.5, ((FloatSet)set).ValueN(3));
            Assert.IsNull(((FloatSet)set).ValueN(4));
        }

        [TestMethod]
        public void ATemporalFloatAnswersItsValueAtAMoment()
        {
            TFloat temp = TFloat.FromText("[25.0@2024-12-06, 27.0@2024-12-08]")!;

            Assert.AreEqual(25.0,
                temp.ValueAtTimestamp(new DateTime(2024, 12, 6, 0, 0, 0, DateTimeKind.Utc), true));
            Assert.IsNull(
                temp.ValueAtTimestamp(new DateTime(2024, 12, 9, 0, 0, 0, DateTimeKind.Utc), true));
        }

        [TestMethod]
        public void ASearchFillsTheArrayItIsGiven()
        {
            RTree tree = RTree.CreateFloatspan()!;
            Span first = FloatSpan.FromText("[1, 3]")!;
            Span second = FloatSpan.FromText("[8, 10]")!;

            Assert.IsTrue(tree.InsertSpan(first, 1));
            Assert.IsTrue(tree.InsertSpan(second, 2));

            MeosArray found = MeosArray.CreateIndexResult()!;

            // The operator is passed by the name of its SQL function, which
            // indexsearchop_from_string reads.
            Assert.AreEqual(1, tree.SearchSpan("overlaps", second, found));
            Assert.AreEqual(1, found.Count());
            Assert.AreEqual(2L, found.Id(0));
        }

        [TestMethod]
        public void ALoadTakesOneBoxForEachId()
        {
            RTree tree = RTree.CreateFloatspan()!;
            Span first = FloatSpan.FromText("[1, 3]")!;
            Span second = FloatSpan.FromText("[8, 10]")!;
            Span third = FloatSpan.FromText("[9, 12]")!;

            Assert.IsTrue(tree.LoadSpan([first, second, third], [1, 2, 3]));

            // Every box is read, the last one included.
            MeosArray found = MeosArray.CreateIndexResult()!;
            Assert.AreEqual(2, tree.SearchSpan("overlaps", second, found));

            Assert.ThrowsException<ArgumentException>(
                () => RTree.CreateFloatspan()!.LoadSpan([first, second], [1]));
        }

        [TestMethod]
        public void ANearestNeighbourStepAnswersTheEntryAndItsDistance()
        {
            RTree tree = RTree.CreateStbox()!;
            STBox near = STBox.FromText("STBOX X((1,1),(2,2))")!;
            STBox far = STBox.FromText("STBOX X((9,9),(10,10))")!;
            Assert.IsTrue(tree.InsertStbox(near, 1));
            Assert.IsTrue(tree.InsertStbox(far, 2));

            STBox query = STBox.FromText("STBOX X((0,0),(0,0))")!;
            RTreeNNCursor walk = RTreeNNCursor.OpenStbox(tree, query)!;
            try
            {
                IndexNeighbor? nearest = walk.Next();
                IndexNeighbor? next = walk.Next();

                Assert.IsNotNull(nearest);
                Assert.IsNotNull(next);
                Assert.AreEqual(1L, nearest!.Value.Id);
                Assert.AreEqual(2L, next!.Value.Id);
                Assert.IsTrue(next.Value.Distance > nearest.Value.Distance);
                Assert.IsNull(walk.Next());
            }
            finally
            {
                walk.Close();
            }
        }

        [TestMethod]
        public void ABoundingCircleAnswersItsCenterAndItsRadius()
        {
            var line = Geometry.FromEWKT("LINESTRING(0 0,2 0)")!;
            BoundingCircle circle = line.MinimumBoundingRadius();
            Assert.AreEqual("POINT(1 0)", circle.Center!.AsText(6));
            Assert.AreEqual(1.0, circle.Radius);
        }

        [TestMethod]
        [DataRow("[Point(1 2)@2000-01-01, Point(3 4)@2000-01-02]", new double[0])]
        [DataRow("[Point Z(1 2 3)@2000-01-01, Point Z(3 4 6)@2000-01-02]", new[] { 3.0, 6.0 })]
        public void TheInstantsOfAPointAreParallelArrays(string text, double[] z)
        {
            // A point without Z has no z coordinates, as ExampleTPoint_Coords
            // of GoMEOS's types/example_filled_arrays_test.go reads them.
            PointCoords coords = TGeomPoint.FromText(text)!.Coords();
            CollectionAssert.AreEqual(new[] { 1.0, 3.0 }, coords.Xcoords);
            CollectionAssert.AreEqual(new[] { 2.0, 4.0 }, coords.Ycoords);
            CollectionAssert.AreEqual(z, coords.Zcoords);
            Assert.AreEqual(TimeSpan.FromDays(1), coords.Times[1] - coords.Times[0]);
        }
    }
}
