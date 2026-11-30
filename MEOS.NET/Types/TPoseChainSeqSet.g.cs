#nullable enable

using System.Runtime.InteropServices;

using MEOS.NET.Enums;
using MEOS.NET.Functions;
using MEOS.NET.Structures;

namespace MEOS.NET.Types
{
    /// <summary>A TPoseChain of subtype TSequenceSet.</summary>
    [System.CodeDom.Compiler.GeneratedCode("MEOS.NET.ObjectGen", "0.1.0")]
    public class TPoseChainSeqSet : TPoseChain, ITSequenceSet
    {
        internal TPoseChainSeqSet(IntPtr ptr, MEOSHandle? owner = null) : base(ptr, owner) { }

        public static Temporal? FromBaseTstzspanset(PoseChain pc, SpanSet ss, string interp)
        {
            using var _held = MEOSHold.Of(pc, ss);

            return MEOSFactory.WrapTemporal(Meos.TposechainseqsetFromBaseTstzspanset(pc.Ptr, ss.Ptr, Meos.InterptypeFromString(interp)));
        }

    }
}
