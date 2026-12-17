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
    /// A method that answers many MEOS values answers them as the classes their
    /// own headers name, whether MEOS returns an array of pointers or an array of
    /// the values themselves walked at the struct's stride.
    /// </summary>
    [TestClass]
    public class ValueArrayTests : MeosTest
    {
        [TestMethod]
        public void TheSpansOfASpanSetComeBackAsSpans()
        {
            SpanSet spanset = FloatSpanSet.FromText("{[8, 10], [11, 12]}")!;

            Span?[] spans = spanset.Spans();

            Assert.AreEqual(2, spans.Length);
            Assert.IsInstanceOfType(spans[0], typeof(FloatSpan));
            Assert.AreEqual("[8, 10]", spans[0]!.ToString());
            Assert.AreEqual("[11, 12]", spans[1]!.ToString());
        }

        [TestMethod]
        public void TheQuadrantsOfABoxComeBackAsBoxes()
        {
            STBox box = STBox.FromText("STBOX X((0,0),(4,4))")!;

            STBox?[] quadrants = box.QuadSplit();

            Assert.AreEqual(4, quadrants.Length);
            foreach (STBox? quadrant in quadrants)
            {
                StringAssert.StartsWith(quadrant!.ToString(), "STBOX X(");
            }
        }

        [TestMethod]
        public void TheInstantsOfASequenceComeBackAsTemporalValues()
        {
            Temporal temp = TFloat.FromText("[25.0@2024-12-06, 27.0@2024-12-07]")!;

            Temporal?[] instants = temp.Instants();

            Assert.AreEqual(2, instants.Length);
            Assert.IsInstanceOfType(instants[0], typeof(TFloatInst));
            Assert.AreEqual("25@2024-12-06 00:00:00+00", instants[0]!.ToString());
        }
    }
}
