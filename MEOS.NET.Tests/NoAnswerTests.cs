using MEOS.NET.Types;

namespace MEOS.NET.Tests
{
    /// <summary>
    /// The catalog states how a result answers nothing: a scalar its
    /// `shape.noAnswerTest` holds for, or a `bool` false beside the one value
    /// MEOS writes. Either way the method answers null, as
    /// #OutParameterTests reads the second.
    /// </summary>
    [TestClass]
    public class NoAnswerTests : MeosTest
    {
        [TestMethod]
        public void AlwaysEqualAcrossDisjointTimesAnswersNull()
        {
            // always_eq_temporal_temporal answers -1 (`< 0`) when the two
            // values share no time, and 1 or 0 when they do.
            TFloat first = (TFloat)TFloat.FromText("[1.0@2024-12-06, 1.0@2024-12-07]")!;
            TFloat later = (TFloat)TFloat.FromText("[1.0@2024-12-08, 1.0@2024-12-09]")!;
            TFloat same = (TFloat)TFloat.FromText("[1.0@2024-12-06, 1.0@2024-12-07]")!;

            Assert.IsNull(first.AEqual(later));
            Assert.AreEqual(1, first.AEqual(same));
        }

        [TestMethod]
        public void ABigIntSetAnswersNullPastItsLastValue()
        {
            // bigintset_value_n answers false beside its result pointer past
            // the end of the set.
            BigIntSet set = (BigIntSet)BigIntSet.FromText("{1, 2, 3}")!;

            Assert.AreEqual(3L, set.ValueN(3));
            Assert.IsNull(set.ValueN(4));
        }
    }
}
