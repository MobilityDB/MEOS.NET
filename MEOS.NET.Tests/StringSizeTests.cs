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

using MEOS.NET.Functions;

namespace MEOS.NET.Tests
{
    /// <summary>
    /// A string MEOS answers comes with its size, written through a `size_t *`, so
    /// its wrapper takes no such argument and reads the string for that size, as
    /// <see cref="BorrowedStringTests"/> reads a string MEOS keeps. The size counts
    /// bytes, its terminator included, and the string holds characters.
    /// </summary>
    [TestClass]
    public class StringSizeTests : MeosTest
    {
        [TestMethod]
        public void AValueHoldingTwoByteCharactersReadsBackWhole()
        {
            const string text = "{\"Zürich\"@2001-01-01 00:00:00+00, \"Liège\"@2001-01-02 00:00:00+00}";

            Assert.AreEqual(text, Meos.TemporalOut(Meos.TtextIn(text), 15));
        }

        [TestMethod]
        public void AStringBeyondTheLargeObjectThresholdReadsBackWhole()
        {
            string value = new('x', 200000);
            string text = $"\"{value}\"@2001-01-01 00:00:00+00";

            Assert.AreEqual(text, Meos.TemporalOut(Meos.TtextIn(text), 15));
        }

        [TestMethod]
        public void AFunctionWhoseOnlyParameterIsTheSizeTakesNoArgument()
        {
            StringAssert.StartsWith(Meos.MeosVersion(), "MEOS ");
        }
    }
}
