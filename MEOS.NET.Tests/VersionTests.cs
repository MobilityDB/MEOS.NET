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

            StringAssert.StartsWith(own, "MEOS.NET ");
            Assert.IsFalse(own.Contains('+'), own);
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
