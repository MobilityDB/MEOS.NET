#nullable enable

using System.Runtime.InteropServices;

using MEOS.NET.Enums;
using MEOS.NET.Functions;
using MEOS.NET.Structures;

namespace MEOS.NET.Types
{
    /// <summary>A TBigInt of subtype TSequence.</summary>
    [System.CodeDom.Compiler.GeneratedCode("MEOS.NET.ObjectGen", "0.1.0")]
    public class TBigIntSeq : TBigInt, ITSequence
    {
        internal TBigIntSeq(IntPtr ptr, MEOSHandle? owner = null) : base(ptr, owner) { }

        public static Temporal? FromBaseTstzset(long i, Set s)
        {
            using var _held = MEOSHold.Of(s);

            return MEOSFactory.WrapTemporal(Meos.TbigintseqFromBaseTstzset(i, s.Ptr));
        }

        public static Temporal? FromBaseTstzspan(long i, Span s)
        {
            using var _held = MEOSHold.Of(s);

            return MEOSFactory.WrapTemporal(Meos.TbigintseqFromBaseTstzspan(i, s.Ptr));
        }

    }
}
