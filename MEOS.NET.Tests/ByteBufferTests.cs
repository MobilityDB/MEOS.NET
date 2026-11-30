using MEOS.NET.Types;

namespace MEOS.NET.Tests
{
    /// <summary>
    /// MEOS states the length of a buffer it answers through a pointer, and reads
    /// one back as a pointer and a length. Both are one C# array to the caller.
    /// </summary>
    [TestClass]
    public class ByteBufferTests : MeosTest
    {
        [TestMethod]
        public void ASpanRoundTripsThroughItsOwnWKB()
        {
            Span span = FloatSpan.FromText("[8, 10]")!;

            byte[]? wkb = span.AsBinary(0);

            Assert.IsNotNull(wkb);
            Assert.IsTrue(wkb!.Length > 0);

            Span? read = Span.FromBinary(wkb);

            Assert.IsNotNull(read);
            Assert.AreEqual("[8, 10]", read!.ToString());
        }

        [TestMethod]
        public void ATemporalValueRoundTripsThroughItsOwnWKB()
        {
            Temporal temp = TFloat.FromText("[25.5@2024-12-06, 27.5@2024-12-08]")!;

            byte[]? wkb = temp.AsBinary(0);

            Assert.IsNotNull(wkb);

            Temporal? read = Temporal.FromBinary(wkb!);

            Assert.IsNotNull(read);
            Assert.AreEqual(temp.ToString(), read!.ToString());
        }

        [TestMethod]
        public void TheHexFormNeedsNoLengthOfItsOwn()
        {
            Span span = FloatSpan.FromText("[8, 10]")!;

            string hex = span.AsHexWKB(0);

            Assert.IsTrue(hex.Length > 0);
            Assert.AreEqual("[8, 10]", Span.FromHexWKB(hex)!.ToString());
        }
    }
}
