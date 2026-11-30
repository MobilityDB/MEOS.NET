#nullable enable

using System.Runtime.InteropServices;

using MEOS.NET.Enums;
using MEOS.NET.Functions;
using MEOS.NET.Structures;

namespace MEOS.NET.Types
{
    /// <summary>A TText of subtype TSequenceSet.</summary>
    [System.CodeDom.Compiler.GeneratedCode("MEOS.NET.ObjectGen", "0.1.0")]
    public class TTextSeqSet : TText, ITSequenceSet
    {
        internal TTextSeqSet(IntPtr ptr, MEOSHandle? owner = null) : base(ptr, owner) { }

        public static Temporal? FromBaseTstzspanset(Text txt, SpanSet ss)
        {
            using var _held = MEOSHold.Of(txt, ss);

            return MEOSFactory.WrapTemporal(Meos.TtextseqsetFromBaseTstzspanset(txt.Ptr, ss.Ptr));
        }

    }
}
