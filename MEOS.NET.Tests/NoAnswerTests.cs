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
    /// The catalog states how a result answers nothing: a scalar its
    /// `shape.noAnswerTest` holds for, or a `bool` false beside the one value
    /// MEOS writes. Either way the method answers null, as
    /// #OutParameterTests reads the second.
    /// </summary>
    [TestClass]
    public class NoAnswerTests : MeosTest
    {
        [TestMethod]
        public void AlwaysEqualAcrossDisjointTimesAnswersNull()
        {
            // always_eq_temporal_temporal answers -1 (`< 0`) when the two
            // values share no time, and 1 or 0 when they do.
            TFloat first = (TFloat)TFloat.FromText("[1.0@2024-12-06, 1.0@2024-12-07]")!;
            TFloat later = (TFloat)TFloat.FromText("[1.0@2024-12-08, 1.0@2024-12-09]")!;
            TFloat same = (TFloat)TFloat.FromText("[1.0@2024-12-06, 1.0@2024-12-07]")!;

            Assert.IsNull(first.AEqual(later));
            Assert.AreEqual(1, first.AEqual(same));
        }

        [TestMethod]
        public void ABigIntSetAnswersNullPastItsLastValue()
        {
            // bigintset_value_n answers false beside its result pointer past
            // the end of the set.
            BigIntSet set = (BigIntSet)BigIntSet.FromText("{1, 2, 3}")!;

            Assert.AreEqual(3L, set.ValueN(3));
            Assert.IsNull(set.ValueN(4));
        }
    }
}
