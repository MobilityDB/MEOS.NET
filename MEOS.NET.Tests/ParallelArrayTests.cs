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
    /// Arrays a MEOS function reads in parallel are counted once, so the method
    /// takes both and passes the one length — and states that they agree, since
    /// a shorter one is read past the end of and MEOS cannot see it happen.
    /// </summary>
    [TestClass]
    public class ParallelArrayTests : MeosTest
    {
        private static Text[] Texts(params string[] parts)
        {
            Text[] texts = new Text[parts.Length];
            for (int i = 0; i < parts.Length; i++)
            {
                texts[i] = Text.FromCstring(parts[i])!;
            }

            return texts;
        }

        [TestMethod]
        public void AJsonbIsBuiltFromItsKeysAndItsValues()
        {
            Jsonb? made = Jsonb.MakeTwoArg(Texts("a", "b"), Texts("one", "two"));

            Assert.IsNotNull(made);
            Assert.AreEqual("{\"a\": \"one\", \"b\": \"two\"}", made!.ToString());
        }

        [TestMethod]
        public void ArraysOfDifferentLengthsAreRefusedBeforeTheCall()
        {
            Assert.ThrowsException<ArgumentException>(
                () => Jsonb.MakeTwoArg(Texts("a", "b", "c"), Texts("one", "two")));
        }
    }
}
