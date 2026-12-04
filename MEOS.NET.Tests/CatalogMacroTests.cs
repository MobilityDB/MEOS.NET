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
            StringAssert.StartsWith(Meos.GeoAsHexewkb(point, Meos.WkbXdr), "00");
            StringAssert.StartsWith(Meos.GeoAsHexewkb(point, Meos.WkbNdr), "01");
        }

        [TestMethod]
        public void TheBigEndianHexEwkbReadsBackAsTheSameGeometry()
        {
            IntPtr point = Meos.GeoFromText("POINT(1 1)", 4326);
            IntPtr back = Meos.GeomFromHexewkb(Meos.GeoAsHexewkb(point, Meos.WkbXdr));
            Assert.IsTrue(Meos.GeoSame(point, back));
        }
    }
}
