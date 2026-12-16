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
    /// MEOS reads an array of its own values through a pointer to the first
    /// element and a count, so a method taking one takes a C# array and answers
    /// its length to MEOS.
    /// </summary>
    [TestClass]
    public class CountedArrayTests : MeosTest
    {
        [TestMethod]
        public void ASequenceIsMadeOfItsInstants()
        {
            Temporal[] instants =
            [
                TFloat.FromText("25.0@2024-12-06")!,
                TFloat.FromText("27.0@2024-12-07")!,
                TFloat.FromText("30.0@2024-12-09")!,
            ];

            // The interpolation is passed as text, which interptype_from_string reads.
            Temporal sequence = TSequence.Make(instants, true, true, "linear", true)!;

            Assert.AreEqual(3, sequence.NumInstants());
            Assert.AreEqual(
                "[25@2024-12-06 00:00:00+00, 27@2024-12-07 00:00:00+00, 30@2024-12-09 00:00:00+00]",
                sequence.ToString());
        }

        [TestMethod]
        public void ASpanSetIsMadeOfItsSpans()
        {
            // spanset_make reads its spans as Span values one after another, not
            // as pointers to them.
            Span[] spans =
            [
                FloatSpan.FromText("[1.0, 2.0]")!,
                FloatSpan.FromText("[3.0, 4.0]")!,
            ];

            SpanSet set = SpanSet.Make(spans)!;

            Assert.IsInstanceOfType(set, typeof(FloatSpanSet));
            Assert.AreEqual("{[1, 2], [3, 4]}", set.ToString());
        }

        [TestMethod]
        public void ACbufferSetIsMadeOfItsCircularBuffers()
        {
            // cbufferset_make reads its buffers as CBuffer values one after
            // another.
            CBuffer[] values =
            [
                CBuffer.FromText("Cbuffer(Point(1 1),0.5)")!,
                CBuffer.FromText("Cbuffer(Point(2 2),1.5)")!,
            ];

            Set set = CBufferSet.Make(values)!;

            Assert.AreEqual(2, set.NumValues());
            Assert.AreEqual(
                "{\"Cbuffer(POINT(1 1),0.5)\", \"Cbuffer(POINT(2 2),1.5)\"}", set.ToString());
        }

        [TestMethod]
        public void MergingAnArrayOfTemporalValuesJoinsThem()
        {
            Temporal[] parts =
            [
                TFloat.FromText("[25.0@2024-12-06, 27.0@2024-12-07]")!,
                TFloat.FromText("[30.0@2024-12-09, 32.0@2024-12-10]")!,
            ];

            Temporal merged = Temporal.MergeArray(parts)!;

            Assert.AreEqual(4, merged.NumInstants());
            Assert.AreEqual(2, merged.NumSequences());
        }

        [TestMethod]
        public void AnEmptyArrayIsARequestMeosRefuses()
        {
            Assert.ThrowsException<MEOS.NET.Exceptions.MEOSInvalidArgValueException>(
                () => TSequence.Make([], true, true, "linear", true));
        }
    }
}
