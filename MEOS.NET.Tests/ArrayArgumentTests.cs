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
    /// An array MEOS reads is one parameter to the caller and two to MEOS, the
    /// pointer and its length. The catalog names both, so a method takes the
    /// array whatever MEOS calls the length.
    /// </summary>
    [TestClass]
    public class ArrayArgumentTests : MeosTest
    {
        [TestMethod]
        public void ASetIsBuiltFromAnArrayOfGeometries()
        {
            Geo[] points =
            {
                Geo.FromText("POINT(1 1)", 0)!,
                Geo.FromText("POINT(2 2)", 0)!,
            };

            Set? set = GeomSet.Make(points);

            Assert.IsNotNull(set);
            Assert.AreEqual(2, set!.NumValues());
        }

        [TestMethod]
        public void ANullElementIsRefusedBeforeTheCall()
        {
            // MobilityDB refuses a NULL element of an array, one of pointers and
            // one of values laid end to end alike.
            Geo point = Geo.FromText("POINT(1 1)", 0)!;
            Span span = IntSpan.FromText("[0, 1)")!;
            foreach (Action call in new Action[]
            {
                () => GeomSet.Make(new[] { point, null! }),
                () => Geo.CollectGarray(new[] { null!, point }),
                () => SpanSet.Make(new[] { span, null! }),
                () => Jsonb.MakeTwoArg(new[] { Text.FromCstring("a")!, null! },
                    new[] { Text.FromCstring("1"), Text.FromCstring("2") }),
            })
            {
                ArgumentException refused = Assert.ThrowsException<ArgumentException>(call);
                Assert.AreEqual("null array element not allowed in this context", refused.Message);
            }
        }

        [TestMethod]
        public void ANullArgumentIsPassedToMeosAsNull()
        {
            // MEOS answers its error for a value it needs, unlike the element that
            // #ANullElementIsRefusedBeforeTheCall refuses, and reads the one of a merge.
            Temporal value = TInt.FromText("1@2000-01-01")!;

            MeosException refused = Assert.ThrowsException<MeosInvalidArgException>(() => value.Eq(null!));

            StringAssert.Contains(refused.Message, "Null pointer not allowed");
            Assert.IsTrue(value.Merge(null)!.Eq(value));
        }

        [TestMethod]
        public void ANullValueOfAnObjectIsTheJsonNull()
        {
            Text[] keys = { Text.FromCstring("a")!, Text.FromCstring("b")! };

            Jsonb made = Jsonb.MakeTwoArg(keys, new[] { Text.FromCstring("1"), null })!;

            Assert.AreEqual(Jsonb.FromText("{\"a\": \"1\", \"b\": null}")!.ToString(), made.ToString());
        }

        [TestMethod]
        public void AJsonbIsQueriedWithAnArrayOfKeysWhoseLengthIsNotNamedCount()
        {
            // `jsonb_exists_array(jb, text **keys_elems, int keys_len, bool any)`
            // — the length is `keys_len`, and the catalog is what says so.
            Jsonb jb = Jsonb.FromText("{\"a\": 1, \"b\": 2}")!;
            Text[] keys = { Text.FromCstring("a")!, Text.FromCstring("z")! };

            Assert.IsTrue(jb.ExistsArray(keys, true));
            Assert.IsFalse(jb.ExistsArray(keys, false));

            Text[] missing = { Text.FromCstring("y")!, Text.FromCstring("z")! };

            Assert.IsFalse(jb.ExistsArray(missing, true));
        }
    }
}
