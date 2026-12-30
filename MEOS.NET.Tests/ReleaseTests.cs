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

using System.Runtime.CompilerServices;

using MEOS.NET.Types;

namespace MEOS.NET.Tests
{
    /// <summary>
    /// Who releases a MEOS value: its owner (<c>MEOSHandle</c>), once, when the
    /// value is disposed or when no object holds the owner any more, whatever
    /// number of objects stand for the value. Each test reads the count of values
    /// released (<c>MEOSHandle.Released</c>) after the collector has run every
    /// pending finalizer.
    /// </summary>
    [TestClass]
    public class ReleaseTests : MeosTest
    {
        private const string Sequence = "[1.0@2024-12-06, 3.0@2024-12-07]";

        private const int Count = 1000;

        /// The count of values released once every value no object holds is.
        private static long Released()
        {
            for (int i = 0; i < 2; i++)
            {
                GC.Collect();
                GC.WaitForPendingFinalizers();
            }

            return MEOSHandle.Released;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private static void MakeAndDrop(int count)
        {
            for (int i = 0; i < count; i++)
            {
                Assert.IsNotNull(TFloat.FromText(Sequence));
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private static void MakeCastAndDrop(int count)
        {
            for (int i = 0; i < count; i++)
            {
                Temporal temp = TFloat.FromText(Sequence)!;
                TNumber number = (TNumber)temp;
                TFloat tfloat = (TFloat)number;
                Assert.AreEqual(2, tfloat.NumInstants());
                Assert.AreEqual(2, number.NumInstants());
            }
        }

        [TestMethod]
        public void ValuesNoObjectHoldsAreReleased()
        {
            long before = Released();

            MakeAndDrop(Count);

            Assert.AreEqual(before + Count, Released());
        }

        [TestMethod]
        public void DisposingTwiceReleasesOnce()
        {
            Temporal temp = TFloat.FromText(Sequence)!;
            long before = Released();

            temp.Dispose();
            temp.Dispose();

            Assert.AreEqual(before + 1, MEOSHandle.Released);
            Assert.AreEqual(before + 1, Released());
        }

        [TestMethod]
        public void ADisposedValueRefusesACall()
        {
            Temporal temp = TFloat.FromText(Sequence)!;
            temp.Dispose();

            Assert.ThrowsException<ObjectDisposedException>(() => temp.NumInstants());
        }

        [TestMethod]
        public void AValueCastToAnotherClassIsReleasedOnce()
        {
            long before = Released();

            MakeCastAndDrop(Count);

            Assert.AreEqual(before + Count, Released());
        }

        [TestMethod]
        public void DisposingACastReleasesTheValueItIs()
        {
            Temporal temp = TFloat.FromText(Sequence)!;
            TNumber number = (TNumber)temp;
            long before = Released();

            number.Dispose();
            temp.Dispose();

            Assert.AreEqual(before + 1, Released());
            Assert.ThrowsException<ObjectDisposedException>(() => temp.NumInstants());
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private static Span?[] SpansOfADroppedSpanSet()
        {
            SpanSet spanset = FloatSpanSet.FromText("{[1, 2], [3, 4], [5, 6]}")!;
            return spanset.Spans();
        }

        /// spanset_spans answers its spans one after another in one block, which
        /// is released once, with the last of them.
        [TestMethod]
        public void TheValuesOfOneBlockShareItsOwner()
        {
            long before = Released();

            Span?[] spans = SpansOfADroppedSpanSet();

            Assert.AreEqual(before + 1, Released());
            Assert.AreEqual(3, spans.Length);
            Assert.AreEqual(5.0, ((FloatSpan)spans[2]!).Lower());

            spans[0]!.Dispose();

            Assert.AreEqual(before + 2, Released());
            Assert.ThrowsException<ObjectDisposedException>(() => ((FloatSpan)spans[1]!).Lower());
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private static RTreeNNCursor CursorOfADroppedTree()
        {
            RTree tree = RTree.CreateStbox()!;
            STBox near = STBox.FromText("STBOX X((1,1),(2,2))")!;
            STBox far = STBox.FromText("STBOX X((9,9),(10,10))")!;
            STBox query = STBox.FromText("STBOX X((0,0),(0,0))")!;
            Assert.IsTrue(tree.InsertStbox(near, 1));
            Assert.IsTrue(tree.InsertStbox(far, 2));
            return RTreeNNCursor.OpenStbox(tree, query)!;
        }

        /// rtree_nn_cursor_open_stbox keeps the tree it walks, so the cursor's owner
        /// holds the tree's until the cursor is closed.
        [TestMethod]
        public void ACursorHoldsTheTreeItWalks()
        {
            long before = Released();

            RTreeNNCursor cursor = CursorOfADroppedTree();

            // The three boxes are released, the tree is not.
            Assert.AreEqual(before + 3, Released());
            Assert.AreEqual(1L, cursor.Next()!.Value.Id);
            Assert.AreEqual(2L, cursor.Next()!.Value.Id);

            cursor.Close();

            Assert.AreEqual(before + 5, Released());
        }

        /// The member the catalog states as the release (rtree_free)
        /// releases through the owner, which then frees nothing more.
        [TestMethod]
        public void TheReleaseMemberReleasesOnce()
        {
            RTree tree = RTree.CreateFloatspan()!;
            long before = Released();

            tree.Free();
            tree.Dispose();

            Assert.AreEqual(before + 1, Released());
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private static void AppendAndDrop(int count)
        {
            for (int i = 0; i < count; i++)
            {
                Temporal seq = TFloat.FromText(Sequence)!;
                Temporal inst = TFloat.FromText("30.0@2024-12-08")!;
                Temporal appended = seq.AppendTinstant(inst, "linear", 0.0, null, true)!;
                Assert.AreEqual(3, appended.NumInstants());
                Assert.ThrowsException<ObjectDisposedException>(() => seq.NumInstants());
            }
        }

        /// The answer of temporal_append_tinstant replaces the sequence it is
        /// handed (`params[].ownership` replaced), so the sequence's owner gives
        /// it up and releases nothing: of the three values each call involves,
        /// the instant and the answer are released, once each.
        [TestMethod]
        public void AReplacedArgumentIsGivenUp()
        {
            long before = Released();

            AppendAndDrop(Count);

            Assert.AreEqual(before + 2 * Count, Released());
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private static void AppendAndKeep(int count)
        {
            for (int i = 0; i < count; i++)
            {
                Temporal seq = TFloat.FromText(Sequence)!;
                Temporal inst = TFloat.FromText("30.0@2024-12-08")!;
                Temporal appended = seq.AppendTinstant(inst, "linear", 0.0, null, false)!;
                Assert.AreEqual(3, appended.NumInstants());
                Assert.AreEqual(2, seq.NumInstants());
            }
        }

        /// temporal_append_tinstant takes the sequence it is handed only with
        /// expand true (`params[].ownershipWhen`), so with expand false the
        /// sequence stays usable, and it, the instant and the answer are
        /// released, once each.
        [TestMethod]
        public void AnArgumentLeftToTheCallerIsKept()
        {
            long before = Released();

            AppendAndKeep(Count);

            Assert.AreEqual(before + 3 * Count, Released());
        }
    }
}
