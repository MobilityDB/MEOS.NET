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
    /// MEOS states the length of a buffer it answers through a pointer, and reads
    /// one back as a pointer and a length. Both are one C# array to the caller.
    /// </summary>
    [TestClass]
    public class ByteBufferTests : MeosTest
    {
        [TestMethod]
        public void ASpanRoundTripsThroughItsOwnWKB()
        {
            Span span = FloatSpan.FromText("[8, 10]")!;

            byte[]? wkb = span.AsBinary(0);

            Assert.IsNotNull(wkb);
            Assert.IsTrue(wkb!.Length > 0);

            Span? read = Span.FromBinary(wkb);

            Assert.IsNotNull(read);
            Assert.AreEqual("[8, 10]", read!.ToString());
        }

        [TestMethod]
        public void ATemporalValueRoundTripsThroughItsOwnWKB()
        {
            Temporal temp = TFloat.FromText("[25.5@2024-12-06, 27.5@2024-12-08]")!;

            byte[]? wkb = temp.AsBinary(0);

            Assert.IsNotNull(wkb);

            Temporal? read = Temporal.FromBinary(wkb!);

            Assert.IsNotNull(read);
            Assert.AreEqual(temp.ToString(), read!.ToString());
        }

        [TestMethod]
        public void TheHexFormNeedsNoLengthOfItsOwn()
        {
            Span span = FloatSpan.FromText("[8, 10]")!;

            string hex = span.AsHexWKB(0);

            Assert.IsTrue(hex.Length > 0);
            Assert.AreEqual("[8, 10]", Span.FromHexWKB(hex)!.ToString());
        }
    }
}
