#nullable enable

using System.Runtime.InteropServices;

using MEOS.NET.Enums;
using MEOS.NET.Functions;
using MEOS.NET.Structures;

namespace MEOS.NET.Types
{
    /// <summary>A TBigInt of subtype TSequenceSet.</summary>
    [System.CodeDom.Compiler.GeneratedCode("MEOS.NET.ObjectGen", "0.1.0")]
    public class TBigIntSeqSet : TBigInt, ITSequenceSet
    {
        internal TBigIntSeqSet(IntPtr ptr, MEOSHandle? owner = null) : base(ptr, owner) { }

        public static Temporal? FromBaseTstzspanset(long i, SpanSet ss)
        {
            using var _held = MEOSHold.Of(ss);

            return MEOSFactory.WrapTemporal(Meos.TbigintseqsetFromBaseTstzspanset(i, ss.Ptr));
        }

    }
}
