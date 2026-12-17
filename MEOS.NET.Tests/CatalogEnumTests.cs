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

using MEOS.NET.Enums;
using MEOS.NET.Functions;

namespace MEOS.NET.Tests
{
    /// <summary>
    /// The generated enums carry MEOS's own constants, so MEOS names back the same
    /// thing the enum member does. A value that drifted would name something else,
    /// or nothing.
    /// </summary>
    [TestClass]
    public class CatalogEnumTests : MeosTest
    {
        [TestMethod]
        public void MeosNamesTheTypeTheEnumMemberDoes()
        {
            Assert.AreEqual("tfloat", Meos.MeostypeName((int)MeosType.TTfloat));
            Assert.AreEqual("tgeompoint", Meos.MeostypeName((int)MeosType.TTgeompoint));
            Assert.AreEqual("floatspan", Meos.MeostypeName((int)MeosType.TFloatspan));
        }

        [TestMethod]
        public void MeosNamesTheInterpolationTheEnumMemberDoes()
        {
            Assert.AreEqual("Discrete", Meos.InterptypeName((int)InterpType.Discrete));
            Assert.AreEqual("Step", Meos.InterptypeName((int)InterpType.Step));
            Assert.AreEqual("Linear", Meos.InterptypeName((int)InterpType.Linear));
        }

        [TestMethod]
        public void MeosNamesTheSubtypeTheEnumMemberDoes()
        {
            Assert.AreEqual("Instant", Meos.TempsubtypeName((int)TempSubtype.Tinstant));
            Assert.AreEqual("Sequence", Meos.TempsubtypeName((int)TempSubtype.Tsequence));
            Assert.AreEqual("SequenceSet", Meos.TempsubtypeName((int)TempSubtype.Tsequenceset));
        }

        [TestMethod]
        public void TheInterpolationNameReadsBackAsItsMember()
        {
            Assert.AreEqual((int)InterpType.Linear, Meos.InterptypeFromString("Linear"));
            Assert.AreEqual((int)InterpType.Step, Meos.InterptypeFromString("Step"));
        }
    }
}
