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
    /// A value prints as the text MEOS writes it as. MEOS publishes that text per
    /// concrete type, so a class carries <c>ToString</c> exactly where MEOS
    /// publishes an output for its own type.
    /// </summary>
    [TestClass]
    public class TextOutputTests : MeosTest
    {
        [TestMethod]
        public void ATemporalFloatPrintsAsMeosWritesIt()
        {
            Temporal temp = TFloat.FromText("[25.5@2024-12-06, 27.5@2024-12-07]")!;

            Assert.AreEqual(
                "[25.5@2024-12-06 00:00:00+00, 27.5@2024-12-07 00:00:00+00]",
                temp.ToString());
        }

        [TestMethod]
        public void ASpanPrintsAsMeosWritesIt()
        {
            SpanSet spanset = FloatSpanSet.FromText("{[8, 10], [11, 12]}")!;

            Assert.AreEqual("[8, 10]", spanset.StartSpan()!.ToString());
            Assert.AreEqual("{[8, 10], [11, 12]}", spanset.ToString());
        }

        [TestMethod]
        public void ABoxPrintsAsMeosWritesIt()
        {
            STBox box = STBox.FromText("STBOX X((1,1),(2,2))")!;

            Assert.AreEqual("STBOX X((1,1),(2,2))", box.ToString());
        }

        [TestMethod]
        public void TheTextComesFromTheClassOfTheValue()
        {
            // Wrapping answers the concrete class, so the text is that class's.
            Temporal instant = TFloat.FromText("25.5@2024-12-06")!;

            Assert.IsInstanceOfType(instant, typeof(TFloatInst));
            Assert.AreEqual("25.5@2024-12-06 00:00:00+00", instant.ToString());
        }
    }
}
