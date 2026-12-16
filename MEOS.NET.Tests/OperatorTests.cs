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
    /// The operators the catalog's object model assigns each class
    /// (<c>classes.&lt;C&gt;.operators</c>) and the constructors it builds from base
    /// values (<c>scope: fromBase</c>): that each reaches the MEOS function the
    /// model names, called on the operand the model says is the receiver, and that
    /// one name covers every operand type as C# overloads.
    /// </summary>
    [TestClass]
    public class OperatorTests : MeosTest
    {
        private const string Sequence = "[1.0@2024-12-06, 3.0@2024-12-07]";

        private static TFloat Rising() => (TFloat)TFloat.FromText(Sequence)!;

        [TestMethod]
        public void EverEqualToAScalarIsTheOverloadTakingThatScalar()
        {
            // ever_eq_tfloat_float: the sequence passes through 2 and never 5.
            Assert.AreEqual(1, Rising().EEqual(2.0));
            Assert.AreEqual(0, Rising().EEqual(5.0));
        }

        [TestMethod]
        public void TheReadableNameOfAComparisonAnswersAsItsShortName()
        {
            // ever_eq_tfloat_float under EEqual and EverEqual, always_lt_tfloat_float
            // under ALessThan and AlwaysLessThan, as #EverEqualToAScalarIsTheOverloadTakingThatScalar
            // reads EEqual.
            Assert.AreEqual(Rising().EEqual(2.0), Rising().EverEqual(2.0));
            Assert.AreEqual(1, Rising().EverEqual(2.0));
            Assert.AreEqual(Rising().ALessThan(5.0), Rising().AlwaysLessThan(5.0));
            Assert.AreEqual(1, Rising().AlwaysLessThan(5.0));
            Assert.AreEqual(0, Rising().AlwaysLessThan(2.0));
        }

        [TestMethod]
        public void AddingATemporalNumberIsTheOverloadTakingTheClass()
        {
            // add_tnumber_tnumber, its other operand typed as the TNumber its SQL
            // signatures instantiate rather than any Temporal.
            TNumber sum = (TNumber)Rising().TAdd((TNumber)Rising())!;

            Assert.AreEqual(2.0, ((TFloat)sum).StartValue());
        }

        [TestMethod]
        public void LeftOfABoxAndLeftOfATemporalNumberAreOverloadsOfOneName()
        {
            TBox low = TBox.FromText("TBOXFLOAT X([1.0, 2.0])")!;
            TBox high = TBox.FromText("TBOXFLOAT X([5.0, 6.0])")!;
            TNumber temp = (TNumber)TFloat.FromText("[7.0@2024-12-06, 8.0@2024-12-07]")!;

            // left_tbox_tbox and left_tbox_tnumber.
            Assert.IsTrue(low.Left(high));
            Assert.IsFalse(high.Left(low));
            Assert.IsTrue(high.Left(temp));
        }

        [TestMethod]
        public void SubtractionFromAValueIsAStaticOfTheClass()
        {
            // sub_float_tfloat(10, temp) is 10 - temp, the static TFloat.TSub
            // taking its operands in SQL order, so it starts at 9; the
            // left-receiver sub_tfloat_float(temp, 10) starts at -9.
            Assert.AreEqual(9.0, ((TFloat)TFloat.TSub(10.0, Rising())!).StartValue());
            Assert.AreEqual(-9.0, ((TFloat)Rising().TSub(10.0)!).StartValue());
        }

        [TestMethod]
        public void ContainsOnAnIntSetTakesAnInt()
        {
            // contains_set_int, instantiated onto IntSet from the template Set.
            IntSet set = (IntSet)IntSet.FromText("{1, 3, 5}")!;

            Assert.IsTrue(set.Contains(3));
            Assert.IsFalse(set.Contains(4));
        }

        [TestMethod]
        public void ContainsOnATemporalFloatTakesAFloatSpan()
        {
            // contains_tnumber_numspan, a member of TNumber whose SQL signatures
            // pair a tfloat with a floatspan, instantiated onto TFloat.
            FloatSpan inside = (FloatSpan)FloatSpan.FromText("[1.5, 2.5]")!;
            FloatSpan outside = (FloatSpan)FloatSpan.FromText("[5.0, 6.0]")!;

            Assert.IsTrue(Rising().Contains(inside));
            Assert.IsFalse(Rising().Contains(outside));
        }

        [TestMethod]
        public void ATimeSpanIsBeforeAnotherAsSpanBeforeAnswers()
        {
            // left_span_span, the SQL spanBefore over two tstzspans: its
            // (TsTzSpan, TsTzSpan) pair is named before, and the pair is also a
            // member under the entry's own name, Left.
            TsTzSpan early = (TsTzSpan)TsTzSpan.FromText("[2024-12-06, 2024-12-07]")!;
            TsTzSpan late = (TsTzSpan)TsTzSpan.FromText("[2025-01-01, 2025-01-02]")!;

            Assert.IsTrue(early.Before(late));
            Assert.IsFalse(late.Before(early));
            Assert.IsTrue(late.After(early));
            Assert.AreEqual(early.Left(late), early.Before(late));
        }

        [TestMethod]
        public void ContainsOnATemporalNumberTakesANumberSpanAndATimeSpan()
        {
            // On the common class: contains_tnumber_numspan takes the number
            // span, and the time span still reaches contains_temporal_tstzspan,
            // the Temporal member TNumber declares again beside it.
            TNumber temp = Rising();
            Span values = FloatSpan.FromText("[1.5, 2.5]")!;
            Span far = FloatSpan.FromText("[5.0, 6.0]")!;
            TsTzSpan period = (TsTzSpan)TsTzSpan.FromText("[2024-12-06, 2024-12-07]")!;
            TsTzSpan later = (TsTzSpan)TsTzSpan.FromText("[2025-01-01, 2025-01-02]")!;

            Assert.IsTrue(temp.Contains(values));
            Assert.IsFalse(temp.Contains(far));
            Assert.IsTrue(temp.Contains(period));
            Assert.IsFalse(temp.Contains(later));
        }

        [TestMethod]
        public void TemporalEqualityOfTwoH3IndexesTakesAnH3Index()
        {
            // teq_th3index_th3index, SQL's tEqual(th3index, th3index): its other
            // operand is the TH3Index its type token names.
            TH3Index cells = (TH3Index)TH3Index.FromText(
                "[831c02fffffffff@2001-01-01, 831c00fffffffff@2001-01-02]")!;
            TH3Index first = (TH3Index)TH3Index.FromText("831c02fffffffff@2001-01-01")!;

            // The overload is TH3Index's own, not the inherited TEqual(Temporal).
            Assert.AreEqual(typeof(TH3Index),
                typeof(TH3Index).GetMethod("TEqual", new[] { typeof(TH3Index) })?.DeclaringType);
            Assert.AreEqual("t@2001-01-01 00:00:00+00", cells.TEqual(first)!.ToString());
        }

        [TestMethod]
        public void FromFloatBuildsTheBoxOfThatValue()
        {
            // float_to_tbox.
            TBox box = TBox.FromFloat(1.5)!;

            Assert.AreEqual(1.5, box.XMin());
            Assert.AreEqual(1.5, box.XMax());
        }

        [TestMethod]
        public void FromIntBuildsTheIntSetOfThatValue()
        {
            // int_to_set, refined from Set onto IntSet by its SQL signature.
            Set? set = IntSet.FromInt(7);

            Assert.IsInstanceOfType(set, typeof(IntSet));
            Assert.IsTrue(((IntSet)set!).Contains(7));
        }
    }
}
