#nullable enable

using System.Runtime.InteropServices;

using MEOS.NET.Enums;
using MEOS.NET.Functions;
using MEOS.NET.Structures;

namespace MEOS.NET.Types
{
    /// <summary>A TPCPatch of subtype TSequenceSet.</summary>
    [System.CodeDom.Compiler.GeneratedCode("MEOS.NET.ObjectGen", "0.1.0")]
    public class TPCPatchSeqSet : TPCPatch, ITSequenceSet
    {
        internal TPCPatchSeqSet(IntPtr ptr, MEOSHandle? owner = null) : base(ptr, owner) { }

        public static Temporal? FromBaseTstzspanset(PCPatch pa, SpanSet ss)
        {
            using var _held = MEOSHold.Of(pa, ss);

            return MEOSFactory.WrapTemporal(Meos.TpcpatchseqsetFromBaseTstzspanset(pa.Ptr, ss.Ptr));
        }

    }
}
