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
    /// An aggregate several transitions serve under one name, one per type of
    /// its values (tsum is tint_tsum_transfn over tint and tfloat_tsum_transfn
    /// over tfloat), is a static method of each value's class: the catalog names
    /// that class by the SQL type of the aggregate's values, the prefix of its
    /// leaf of the lattice. Each answer is the one MobilityDB's
    /// 040_temporal_aggfuncs test states for the same values, as
    /// AggregateTests states the raster aggregates'.
    /// </summary>
    [TestClass]
    public class AggregateOverloadTests : MeosTest
    {
        private static TFloat Float(string text) => (TFloat)TFloat.FromText(text)!;
        private static TInt Int(string text) => (TInt)TInt.FromText(text)!;

        [TestMethod]
        public void TheSumOfTwoTemporalFloatsAddsThemWhereTheyOverlap()
        {
            Temporal sum = TFloat.TSum(new[]
            {
                Float("[1@2001-01-01, 2@2001-01-03, 1@2001-01-05, 2@2001-01-07]"),
                Float("[3@2001-01-02, 4@2001-01-06]"),
            })!;

            Temporal expected = Float("{[1@2001-01-01, 1.5@2001-01-02), "
                + "[4.5@2001-01-02, 5.25@2001-01-03, 4.75@2001-01-05, 5.5@2001-01-06], "
                + "(1.5@2001-01-06, 2@2001-01-07]}");
            Assert.AreEqual(expected.AsText(15), sum.AsText(15));
        }

        [TestMethod]
        public void TheMinimumOfOneTemporalIntegerIsThatValue()
        {
            Temporal min = TInt.TMinAgg(new[] { Int("1@2001-01-01") })!;

            Assert.AreEqual(Int("{1@2001-01-01}").AsText(15), min.AsText(15));
        }

        [TestMethod]
        public void AnAggregateOverNoValuesIsNull()
        {
            Assert.IsNull(TInt.TMinAgg(Array.Empty<TInt>()));
            Assert.IsNull(TFloat.TSum(Array.Empty<TFloat>()));
        }
    }
}
