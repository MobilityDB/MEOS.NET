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

using MEOS.NET.Structures;
using MEOS.NET.Types;

namespace MEOS.NET.Tests
{
    /// <summary>
    /// Whatever the wrapper already states as a C# value — an enum the catalog
    /// names, a struct carried by value — the object layer hands on as that
    /// value, and a scalar behind a typedef the catalog gives a class held by
    /// value comes back as that class.
    /// </summary>
    [TestClass]
    public class CatalogValueTypeTests : MeosTest
    {
        [TestMethod]
        public void AnEnumArgumentIsTheTextMeosReadsThroughItsPair()
        {
            TJsonb temp = (TJsonb)TJsonb.FromText(
                "[{\"a\": [1, 2]}@2024-12-06, {\"a\": [1, 2]}@2024-12-08]")!;

            // The handling of a SQL NULL is passed as the SQL functions take it,
            // as text, which nullhandletype_from_string reads.
            Temporal? first = temp.ArrayElement(0, "use_json_null");

            Assert.IsNotNull(first);
        }

        [TestMethod]
        public void AScalarBehindACellTypedefComesBackAsItsClass()
        {
            Geo point = Geo.FromText("POINT(1 1)", 4326)!;

            S2Cell cell = point.ToS2cellCell(10);

            Assert.AreNotEqual(0UL, (ulong)cell);
            Assert.AreEqual(10u, cell.GetResolution());
        }
    }
}
