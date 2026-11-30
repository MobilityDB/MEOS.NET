using MEOS.NET.Functions;
using MEOS.NET.Types;

namespace MEOS.NET.Tests
{
    /// <summary>
    /// The extended WKB of a geometry is a buffer whose length MEOS states
    /// through a pointer, so the array a caller gets is exactly as long as the
    /// data — which the hex form of the same value states independently.
    /// </summary>
    [TestClass]
    public class ExtendedWkbTests : MeosTest
    {
        private const string Line = "LINESTRING(1 1, 2 2, 3 4)";

        [TestMethod]
        public void TheBufferIsAsLongAsTheHexFormSays()
        {
            Geo line = Geo.FromText(Line, 4326)!;

            byte[]? ewkb = line.AsEWKB(Meos.WkbVariantFromEndian("ndr"));
            string hex = line.AsHexEWKB(Meos.WkbVariantFromEndian("ndr"));

            Assert.IsNotNull(ewkb);
            Assert.AreEqual(hex.Length, ewkb!.Length * 2);
            Assert.AreEqual(hex.ToUpperInvariant(), Convert.ToHexString(ewkb));
        }

        [TestMethod]
        public void AGeometryRoundTripsThroughItsOwnEWKB()
        {
            Geo line = Geo.FromText(Line, 4326)!;

            Geo? read = Geo.FromEWKB(line.AsEWKB(Meos.WkbVariantFromEndian("ndr"))!, 4326);

            Assert.IsNotNull(read);
            Assert.AreEqual(line.ToString(), read!.ToString());
        }
    }
}
