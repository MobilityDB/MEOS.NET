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

using MEOS.NET.Exceptions;
using MEOS.NET.Types;

namespace MEOS.NET.Tests
{
    /// <summary>
    /// The object layer generated from the catalog's object model: that a MEOS
    /// pointer arrives wrapped in the class its own header names, that the values
    /// crossing the boundary are the values MEOS holds, and that a MEOS error
    /// reaches the caller as an exception rather than a null.
    /// </summary>
    [TestClass]
    public class GeneratedObjectLayerTests : MeosTest
    {
        private const string Instant = "25.0@2024-12-06";
        private const string Sequence = "[25.0@2024-12-06, 27.0@2024-12-07]";
        private const string SpanSetText = "{[8, 10], [11, 12]}";

        [TestMethod]
        public void InstantTextGivesTheConcreteInstantClass()
        {
            Temporal? temp = TFloat.FromText(Instant);

            Assert.IsInstanceOfType(temp, typeof(TFloatInst));
        }

        [TestMethod]
        public void SequenceTextGivesTheConcreteSequenceClass()
        {
            Temporal? temp = TFloat.FromText(Sequence);

            Assert.IsInstanceOfType(temp, typeof(TFloatSeq));
        }

        [TestMethod]
        public void InstantReachesTheMembersOfItsSubtype()
        {
            Temporal? temp = TFloat.FromText("1.5@2020-01-01");

            Assert.IsInstanceOfType(temp, typeof(TFloatInst));
            var inst = (TFloatInst)temp!;
            Assert.AreEqual(new DateTime(2020, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                inst.Timestamptz().ToUniversalTime());
        }

        [TestMethod]
        public void ConcreteClassesImplementTheirSubtype()
        {
            Assert.IsInstanceOfType(TFloat.FromText(Instant), typeof(ITInstant));
            Assert.IsInstanceOfType(TFloat.FromText(Sequence), typeof(ITSequence));
            Assert.IsInstanceOfType(TFloat.FromText("{[1@2020-01-01, 2@2020-01-02]}"), typeof(ITSequenceSet));

            ITInstant inst = (ITInstant)TFloat.FromText(Instant)!;
            Assert.AreEqual(new DateTime(2024, 12, 6, 0, 0, 0, DateTimeKind.Utc),
                inst.Timestamptz().ToUniversalTime());
        }

        /// A parameter MEOS accepts as NULL takes null, as #InstantReachesTheMembersOfItsSubtype
        /// reads its value from the factory: a box of a value span and no time span.
        [TestMethod]
        public void NullArgumentReachesMeosAsNull()
        {
            Span? x = FloatSpan.FromText("[1, 2]");

            TBox box = TBox.Make(x, null)!;

            Assert.IsTrue(box.HasX());
            Assert.IsFalse(box.HasT());
        }

        /// A value struct MEOS accepts as NULL takes null: no gap bound on the appended instant.
        [TestMethod]
        public void NullIntervalArgumentReachesMeosAsNull()
        {
            Temporal seq = TFloat.FromText(Sequence)!;
            Temporal inst = TFloat.FromText("30.0@2024-12-08")!;

            Temporal appended = seq.AppendTinstant(inst, "linear", 0.0, null, false)!;

            Assert.AreEqual(3, appended.NumInstants());
        }

        [TestMethod]
        public void SequenceHoldsItsTwoInstants()
        {
            Temporal temp = TFloat.FromText(Sequence)!;

            Assert.AreEqual(2, temp.NumInstants());
            Assert.AreEqual("Linear", temp.Interp());
        }

        [TestMethod]
        public void StartTimestamptzIsTheMomentTheTextNames()
        {
            Temporal temp = TFloat.FromText(Sequence)!;

            Assert.AreEqual(new DateTime(2024, 12, 6, 0, 0, 0, DateTimeKind.Utc),
                temp.StartTimestamptz().ToUniversalTime());
        }

        [TestMethod]
        public void RestrictingToAnInstantGivesThatInstant()
        {
            Temporal temp = TFloat.FromText(Sequence)!;
            DateTime start = temp.StartTimestamptz();

            Temporal? at = temp.AtTimestamptz(start);

            Assert.IsInstanceOfType(at, typeof(TFloatInst));
            Assert.AreEqual(1, at!.NumInstants());
        }

        [TestMethod]
        public void ValueSpanOfTheSequenceIsItsFloatExtent()
        {
            TNumber temp = (TNumber)TFloat.FromText(Sequence)!;

            Span span = temp.ToSpan()!;

            Assert.IsInstanceOfType(span, typeof(FloatSpan));
            Assert.AreEqual(25.0, ((FloatSpan)span).Lower());
            Assert.AreEqual(27.0, ((FloatSpan)span).Upper());
        }

        [TestMethod]
        public void SpanSetTextGivesTheConcreteFloatSpanSet()
        {
            SpanSet? spanset = FloatSpanSet.FromText(SpanSetText);

            Assert.IsInstanceOfType(spanset, typeof(FloatSpanSet));
            Assert.AreEqual(2, spanset!.NumSpans());
        }

        [TestMethod]
        public void EachSpanOfTheSetIsTheSpanTheTextNames()
        {
            SpanSet spanset = FloatSpanSet.FromText(SpanSetText)!;

            Span?[] spans = spanset.Spanarr();

            Assert.AreEqual(2, spans.Length);
            Assert.AreEqual(8.0, ((FloatSpan)spans[0]!).Lower());
            Assert.AreEqual(10.0, ((FloatSpan)spans[0]!).Upper());
            Assert.AreEqual(11.0, ((FloatSpan)spans[1]!).Lower());
            Assert.AreEqual(12.0, ((FloatSpan)spans[1]!).Upper());
        }

        [TestMethod]
        public void SpanTextIsWhatTheSpanHolds()
        {
            SpanSet spanset = FloatSpanSet.FromText(SpanSetText)!;

            Assert.AreEqual("[8, 10]", ((FloatSpan)spanset.StartSpan()!).AsText(15));
            Assert.AreEqual("[11, 12]", ((FloatSpan)spanset.EndSpan()!).AsText(15));
        }

        [TestMethod]
        public void TimeDomainOfTheSequenceIsATstzSpanSet()
        {
            Temporal temp = TFloat.FromText(Sequence)!;

            SpanSet time = temp.Time()!;

            Assert.IsInstanceOfType(time, typeof(TsTzSpanSet));
            Assert.AreEqual(1, time.NumSpans());
        }

        [TestMethod]
        public void MakingAnInstantFromAValueAndAMomentReadsBack()
        {
            DateTime moment = new DateTime(2024, 12, 6, 9, 30, 0, DateTimeKind.Utc);

            Temporal instant = TFloatInst.Make(25.0, moment)!;

            Assert.IsInstanceOfType(instant, typeof(TFloatInst));
            Assert.AreEqual(moment, instant.StartTimestamptz().ToUniversalTime());
        }

        [TestMethod]
        public void MalformedTextRaisesTheMeosError()
        {
            MEOSException raised = Assert.ThrowsException<MEOSTextInputException>(
                () => TFloat.FromText("e" + Instant));

            StringAssert.Contains(raised.Message, "e25.0");
        }
    }
}
