#nullable enable

using System.Runtime.InteropServices;

using MEOS.NET.Enums;
using MEOS.NET.Functions;
using MEOS.NET.Structures;

namespace MEOS.NET.Types
{
    /// <summary>A TCBuffer of subtype TSequenceSet.</summary>
    [System.CodeDom.Compiler.GeneratedCode("MEOS.NET.ObjectGen", "0.1.0")]
    public class TCBufferSeqSet : TCBuffer, ITSequenceSet
    {
        internal TCBufferSeqSet(IntPtr ptr, MEOSHandle? owner = null) : base(ptr, owner) { }

        public static Temporal? FromBaseTstzspanset(CBuffer cb, SpanSet ss, string interp)
        {
            using var _held = MEOSHold.Of(cb, ss);

            return MEOSFactory.WrapTemporal(Meos.TcbufferseqsetFromBaseTstzspanset(cb.Ptr, ss.Ptr, Meos.InterptypeFromString(interp)));
        }

    }
}
