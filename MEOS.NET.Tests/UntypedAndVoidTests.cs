using MEOS.NET.Types;

namespace MEOS.NET.Tests
{
    /// <summary>
    /// A method MEOS states nothing about the pointee of, and a method that
    /// answers nothing, are both methods: the first takes the pointer of the
    /// value the caller means, the second is called for what it does.
    /// </summary>
    [TestClass]
    public class UntypedAndVoidTests : MeosTest
    {
        [TestMethod]
        public void AnIndexTakesTheSpansItIsGivenAsPointers()
        {
            RTree? tree = RTree.CreateFloatspan();

            Assert.IsNotNull(tree);

            Span first = FloatSpan.FromText("[1, 3]")!;
            Span second = FloatSpan.FromText("[8, 10]")!;

            Assert.IsTrue(tree!.Insert(first.Ptr, 1));
            Assert.IsTrue(tree.Insert(second.Ptr, 2));

            MeosArray? found = MeosArray.Create(8);

            Assert.IsNotNull(found);
            // The operator is passed by the name of its SQL function, which
            // indexsearchop_from_string reads.
            Assert.AreEqual(1, tree.Search("overlaps", second.Ptr, found!));
            // An untyped pointer is handed over as it stands, so the test keeps
            // the values it points at alive across the calls.
            GC.KeepAlive(first);
            GC.KeepAlive(second);
        }

        [TestMethod]
        public void ClearingTheSchemaCacheIsAMethodThatAnswersNothing()
        {
            // `meos_pc_schema_clear()` answers nothing and is called for what
            // it does; a cleared cache holds no schema, and MEOS says so by
            // raising rather than by answering null.
            Pcschema.Clear();

            Assert.ThrowsException<MEOS.NET.Exceptions.MEOSInternalErrorException>(
                () => Pcschema.Get(1));
        }
    }
}
