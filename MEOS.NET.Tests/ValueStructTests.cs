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

using MEOS.NET.Structures;
using MEOS.NET.Types;

namespace MEOS.NET.Tests
{
    /// <summary>
    /// A MEOS struct whose layout is all scalars and that no class stands for is
    /// carried as a value: the method takes and answers the value itself rather
    /// than an address into MEOS.
    /// </summary>
    [TestClass]
    public class ValueStructTests : MeosTest
    {
        [TestMethod]
        public void ASpanAnswersItsDurationAsAnInterval()
        {
            TsTzSpan span = (TsTzSpan)TsTzSpan.FromText("[2024-12-06, 2024-12-08]")!;

            Interval? duration = span.Duration();

            Assert.IsNotNull(duration);
            Assert.AreEqual(2, duration!.Value.day);
            Assert.AreEqual(0, duration!.Value.month);
            Assert.AreEqual("2 days", duration.ToString());
        }

        [TestMethod]
        public void AnIntervalReadsAndWritesTheTextMeosDoes()
        {
            Interval? day = Interval.In("1 day");

            Assert.IsNotNull(day);
            Assert.AreEqual(1, day!.Value.day);
            Assert.AreEqual(0, day!.Value.time);
            Assert.AreEqual("1 day", day.ToString());
            Assert.ThrowsException<MEOS.NET.Exceptions.MEOSTextInputException>(
                () => Interval.In("not an interval"));
        }

        [TestMethod]
        public void ASpanIsShiftedByAnIntervalItIsGivenAsAValue()
        {
            TsTzSpan span = (TsTzSpan)TsTzSpan.FromText("[2024-12-06, 2024-12-08]")!;

            Span? shifted = span.ShiftScale(Interval.In("1 day")!.Value,
                                            Interval.In("4 days")!.Value);

            Assert.IsNotNull(shifted);
            Assert.AreEqual("[2024-12-07 00:00:00+00, 2024-12-11 00:00:00+00]",
                shifted!.ToString());
        }

        [TestMethod]
        public void AFrechetPathComesBackAsTheMatchesThemselves()
        {
            Temporal trip = TFloat.FromText("[1@2024-12-06, 3@2024-12-08]")!;
            Temporal other = TFloat.FromText("[2@2024-12-06, 4@2024-12-08]")!;

            Match[] path = trip.FrechetDistancePath(other, true);

            // A match pairs an instant of the first value (i) with an instant
            // of the second (j), and MEOS answers the path in its own order,
            // from the first instants (0,0) to the last ones.
            Assert.IsTrue(path.Length > 0);
            foreach (Match match in path)
            {
                Assert.IsTrue(match.i >= 0 && match.i < 2, $"i={match.i}");
                Assert.IsTrue(match.j >= 0 && match.j < 2, $"j={match.j}");
            }

            Assert.AreEqual(0, path[0].i);
            Assert.AreEqual(0, path[0].j);
            Assert.AreEqual(1, path[path.Length - 1].i);
            Assert.AreEqual(1, path[path.Length - 1].j);
        }
    }
}
