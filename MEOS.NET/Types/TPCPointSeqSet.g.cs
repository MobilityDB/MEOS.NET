#nullable enable

using System.Runtime.InteropServices;

using MEOS.NET.Enums;
using MEOS.NET.Functions;
using MEOS.NET.Structures;

namespace MEOS.NET.Types
{
    /// <summary>A TPCPoint of subtype TSequenceSet.</summary>
    [System.CodeDom.Compiler.GeneratedCode("MEOS.NET.ObjectGen", "0.1.0")]
    public class TPCPointSeqSet : TPCPoint, ITSequenceSet
    {
        internal TPCPointSeqSet(IntPtr ptr, MEOSHandle? owner = null) : base(ptr, owner) { }

        public static Temporal? FromBaseTstzspanset(PCPoint pt, SpanSet ss, string interp)
        {
            using var _held = MEOSHold.Of(pt, ss);

            return MEOSFactory.WrapTemporal(Meos.TpcpointseqsetFromBaseTstzspanset(pt.Ptr, ss.Ptr, Meos.InterptypeFromString(interp)));
        }

    }
}
