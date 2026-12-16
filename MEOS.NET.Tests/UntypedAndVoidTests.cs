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
    /// A method MEOS states nothing about the pointee of, and a method that
    /// answers nothing, are both methods: the first takes the pointer of the
    /// value the caller means, the second is called for what it does.
    /// </summary>
    [TestClass]
    public class UntypedAndVoidTests : MeosTest
    {
        [TestMethod]
        public void AnIndexTakesTheSpansItIsGivenAsPointers()
        {
            RTree? tree = RTree.CreateFloatspan();

            Assert.IsNotNull(tree);

            Span first = FloatSpan.FromText("[1, 3]")!;
            Span second = FloatSpan.FromText("[8, 10]")!;

            Assert.IsTrue(tree!.Insert(first.Ptr, 1));
            Assert.IsTrue(tree.Insert(second.Ptr, 2));

            MeosArray? found = MeosArray.Create(8);

            Assert.IsNotNull(found);
            // The operator is passed by the name of its SQL function, which
            // indexsearchop_from_string reads.
            Assert.AreEqual(1, tree.Search("overlaps", second.Ptr, found!));
            // An untyped pointer is handed over as it stands, so the test keeps
            // the values it points at alive across the calls.
            GC.KeepAlive(first);
            GC.KeepAlive(second);
        }

        [TestMethod]
        public void ClearingTheSchemaCacheIsAMethodThatAnswersNothing()
        {
            // `meos_pc_schema_clear()` answers nothing and is called for what
            // it does; a cleared cache holds no schema, and MEOS says so by
            // raising rather than by answering null.
            PCSchema.Clear();

            Assert.ThrowsException<MEOS.NET.Exceptions.MEOSInternalErrorException>(
                () => PCSchema.Get(1));
        }
    }
}
