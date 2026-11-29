#nullable enable

using System.Runtime.InteropServices;

using MEOS.NET.Enums;
using MEOS.NET.Functions;
using MEOS.NET.Structures;

namespace MEOS.NET.Types
{
    /// <summary>A TBool of subtype TSequenceSet.</summary>
    [System.CodeDom.Compiler.GeneratedCode("MEOS.NET.ObjectGen", "0.1.0")]
    public class TBoolSeqSet : TBool, ITSequenceSet
    {
        internal TBoolSeqSet(IntPtr ptr) : base(ptr) { }

        public static Temporal? FromBaseTstzspanset(bool b, SpanSet ss)
            => MEOSFactory.WrapTemporal(Meos.TboolseqsetFromBaseTstzspanset(b, ss.Ptr));

    }
}
