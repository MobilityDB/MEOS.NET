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
    /// The generated constants carry the values of MEOS's own macros, as
    /// CatalogEnumTests holds the generated enums to MEOS: MEOS answers with a
    /// constant what it answers with the macro. A value that drifted would ask
    /// MEOS for something else.
    /// </summary>
    [TestClass]
    public class CatalogMacroTests : MeosTest
    {
        [TestMethod]
        public void MeosWritesTheByteOrderTheConstantNames()
        {
            IntPtr point = Meos.GeoFromText("POINT(1 1)", 4326);
            // HexEWKB opens with the byte order: 00 big-endian, 01 little-endian
            StringAssert.StartsWith(Meos.GeoAsHexewkb(point, Meos.WKB_XDR), "00");
            StringAssert.StartsWith(Meos.GeoAsHexewkb(point, Meos.WKB_NDR), "01");
        }

        [TestMethod]
        public void TheBigEndianHexEwkbReadsBackAsTheSameGeometry()
        {
            IntPtr point = Meos.GeoFromText("POINT(1 1)", 4326);
            IntPtr back = Meos.GeomFromHexewkb(Meos.GeoAsHexewkb(point, Meos.WKB_XDR));
            Assert.IsTrue(Meos.GeoSame(point, back));
        }
    }
}
