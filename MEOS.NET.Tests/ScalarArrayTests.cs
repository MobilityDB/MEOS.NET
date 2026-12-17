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
    /// An array of scalars is read at the scalar's own width. Reading one as an
    /// array of pointers walks it eight bytes at a step, which runs off the end
    /// of a bool array and answers the values' own bytes as addresses.
    /// </summary>
    [TestClass]
    public class ScalarArrayTests : MeosTest
    {
        [TestMethod]
        public void ATemporalBooleanAnswersItsValuesAsBooleans()
        {
            TBool temp = (TBool)TBool.FromText(
                "{true@2024-12-06, false@2024-12-07, true@2024-12-08}")!;

            bool[] values = temp.Values();

            Assert.AreEqual(2, values.Length);
            CollectionAssert.AreEquivalent(new[] { false, true }, values);
        }

        [TestMethod]
        public void ATemporalFloatAnswersItsValuesAsDoubles()
        {
            TFloat temp = (TFloat)TFloat.FromText(
                "{1.5@2024-12-06, 2.5@2024-12-07}")!;

            double[] values = temp.Values();

            Assert.AreEqual(2, values.Length);
            CollectionAssert.AreEquivalent(new[] { 1.5, 2.5 }, values);
        }
    }
}
