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
    /// The MEOS functions that answer with a `const char *` hand back a pointer
    /// into a static table, so the caller reads it and does not free it. Freeing
    /// it takes the process down, which is what these read.
    /// </summary>
    [TestClass]
    public class BorrowedStringTests : MeosTest
    {
        [TestMethod]
        public void InterpolationOfALinearSequenceIsRead()
        {
            Temporal temp = TFloat.FromText("[25.0@2024-12-06, 27.0@2024-12-07]")!;

            Assert.AreEqual("Linear", temp.Interp());
        }

        [TestMethod]
        public void InterpolationOfADiscreteSequenceIsRead()
        {
            Temporal temp = TFloat.FromText("{25.0@2024-12-06, 27.0@2024-12-07}")!;

            Assert.AreEqual("Discrete", temp.Interp());
        }

        [TestMethod]
        public void TheSameBorrowedNameIsReadableTwice()
        {
            Temporal first = TFloat.FromText("[25.0@2024-12-06, 27.0@2024-12-07]")!;
            Temporal second = TFloat.FromText("[1.0@2024-12-06, 2.0@2024-12-07]")!;

            Assert.AreEqual(first.Interp(), second.Interp());
        }

        [TestMethod]
        public void SubtypeOfASequenceIsRead()
        {
            Temporal temp = TFloat.FromText("[25.0@2024-12-06, 27.0@2024-12-07]")!;

            Assert.AreEqual("Sequence", temp.Subtype());
        }
    }
}
