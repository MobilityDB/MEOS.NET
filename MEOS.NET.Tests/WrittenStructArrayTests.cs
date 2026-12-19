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
    /// A MEOS function that reads an array of structs of scalars and strings
    /// takes them as C# values: each is laid out at the offsets the catalog
    /// records, and its strings are copies the call frees, MEOS copying what it
    /// keeps.
    /// </summary>
    [TestClass]
    public class WrittenStructArrayTests : MeosTest
    {
        // The dimensions MobilityDB's meos/test/decimal_digits_test.c registers.
        private static PCDimensionSpec[] Dims() =>
        [
            new("X", "X coordinate", 1, "int32_t", 0.01, 0, true),
            new("Y", "Y coordinate", 2, "int32_t", 0.01, 0, true),
            new("Z", "Z coordinate", 3, "int32_t", 0.01, 0, true),
        ];

        [TestMethod]
        public void ASchemaRegisteredFromItsDimensionsStatesThem()
        {
            const uint pcid = 9101;

            Assert.IsTrue(PCSchema.RegisterDims(pcid, 4326, "none", Dims()));

            Assert.AreEqual(3, PCSchema.NDims(pcid));
            Assert.AreEqual(4326, PCSchema.SRID(pcid));
            Assert.AreEqual("none", PCSchema.Compression(pcid));
            // The names and interpretations are the copies MEOS keeps, read back
            // after the strings the call passed are freed; each field lands at
            // the offset MEOS reads it at.
            string xml = PCSchema.Xml(pcid)!;
            StringAssert.Contains(xml, "<pc:position>3</pc:position>");
            StringAssert.Contains(xml, "<pc:name>Z</pc:name>");
            StringAssert.Contains(xml, "<pc:interpretation>int32_t</pc:interpretation>");
            StringAssert.Contains(xml, "<pc:scale>0.01</pc:scale>");
            StringAssert.Contains(xml, "<pc:active>1</pc:active>");
        }

        [TestMethod]
        public void ASchemaIsBuiltFromItsDimensions()
        {
            Assert.IsNotNull(PCSchema.FromDims(9102, 0, "none", Dims()));
        }

        [TestMethod]
        public void ADimensionOfAnUnknownInterpretationIsRefused()
        {
            // pc_interpretation_number reads no such type, so MEOS refuses the
            // schema rather than storing a dimension it cannot read.
            PCDimensionSpec[] dims = [new("X", "X coordinate", 1, "nonsense", 1, 0, true)];

            Assert.ThrowsException<MeosInvalidArgValueException>(
                () => PCSchema.FromDims(9103, 0, "none", dims));
        }
    }
}
