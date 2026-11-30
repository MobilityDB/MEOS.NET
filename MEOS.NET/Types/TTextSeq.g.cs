#nullable enable

using System.Runtime.InteropServices;

using MEOS.NET.Enums;
using MEOS.NET.Functions;
using MEOS.NET.Structures;

namespace MEOS.NET.Types
{
    /// <summary>A TText of subtype TSequence.</summary>
    [System.CodeDom.Compiler.GeneratedCode("MEOS.NET.ObjectGen", "0.1.0")]
    public class TTextSeq : TText, ITSequence
    {
        internal TTextSeq(IntPtr ptr, MEOSHandle? owner = null) : base(ptr, owner) { }

        public static Temporal? FromBaseTstzset(Text txt, Set s)
        {
            using var _held = MEOSHold.Of(txt, s);

            return MEOSFactory.WrapTemporal(Meos.TtextseqFromBaseTstzset(txt.Ptr, s.Ptr));
        }

        public static Temporal? FromBaseTstzspan(Text txt, Span s)
        {
            using var _held = MEOSHold.Of(txt, s);

            return MEOSFactory.WrapTemporal(Meos.TtextseqFromBaseTstzspan(txt.Ptr, s.Ptr));
        }

    }
}
