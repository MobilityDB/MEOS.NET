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
    /// Some values MEOS writes through a pointer to a pointer, saying whether the
    /// value exists at all: the method answers the value as its own class, or
    /// null.
    /// </summary>
    [TestClass]
    public class WrappedOutParameterTests : MeosTest
    {
        [TestMethod]
        public void AGeometrySetAnswersTheGeometryAtAnIndex()
        {
            GeomSet set = (GeomSet)GeomSet.FromText("{POINT(1 1), POINT(2 2)}")!;

            Geo? first = set.ValueN(1);

            Assert.IsNotNull(first);
            Assert.AreEqual("POINT(1 1)", first!.AsText(6));
            Assert.IsNull(set.ValueN(3));
        }

        [TestMethod]
        public void ATemporalTextAnswersItsValueAtAMoment()
        {
            TText temp = (TText)TText.FromText("[AA@2024-12-06, AA@2024-12-08]")!;

            Text? inside = temp.ValueAtTimestamptz(
                new DateTime(2024, 12, 7, 0, 0, 0, DateTimeKind.Utc), true);

            Assert.IsNotNull(inside);
            Assert.AreEqual("AA", inside!.ToString());
            Assert.IsNull(temp.ValueAtTimestamptz(
                new DateTime(2024, 12, 9, 0, 0, 0, DateTimeKind.Utc), true));
        }
    }
}
