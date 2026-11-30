#nullable enable

using System.Runtime.InteropServices;

using MEOS.NET.Enums;
using MEOS.NET.Functions;
using MEOS.NET.Structures;

namespace MEOS.NET.Types
{
    /// <summary>A TFloat of subtype TSequenceSet.</summary>
    [System.CodeDom.Compiler.GeneratedCode("MEOS.NET.ObjectGen", "0.1.0")]
    public class TFloatSeqSet : TFloat, ITSequenceSet
    {
        internal TFloatSeqSet(IntPtr ptr, MEOSHandle? owner = null) : base(ptr, owner) { }

        public static Temporal? FromBaseTstzspanset(double d, SpanSet ss, string interp)
        {
            using var _held = MEOSHold.Of(ss);

            return MEOSFactory.WrapTemporal(Meos.TfloatseqsetFromBaseTstzspanset(d, ss.Ptr, Meos.InterptypeFromString(interp)));
        }

    }
}
