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
    /// MEOS.NET answers its own version under its own name and that of the MEOS it
    /// links under MEOS's, never another binding's, as
    /// <see cref="StringSizeTests"/> reads <c>MeosVersion</c>. The full version is
    /// the version of MEOS.NET followed by the full version of MEOS.
    /// </summary>
    [TestClass]
    public class VersionTests : MeosTest
    {
        [TestMethod]
        public void TheVersionOfMeosNetIsStatedUnderItsOwnName()
        {
            string own = Meos.MeosNetVersion();

            Assert.AreEqual("MEOS.NET 1.4.0", own);
        }

        [TestMethod]
        public void TheFullVersionIsTheOwnVersionFollowedByThatOfMeos()
        {
            string meosFull = Meos.MeosFullVersion();

            StringAssert.StartsWith(meosFull, "MEOS ");
            Assert.AreEqual(Meos.MeosNetVersion() + ", " + meosFull, Meos.MeosNetFullVersion());
        }
    }
}
