#nullable enable

using System.Runtime.InteropServices;

using MEOS.NET.Enums;
using MEOS.NET.Functions;
using MEOS.NET.Structures;

namespace MEOS.NET.Types
{
    /// <summary>A TPCPoint of subtype TSequence.</summary>
    [System.CodeDom.Compiler.GeneratedCode("MEOS.NET.ObjectGen", "0.1.0")]
    public class TPCPointSeq : TPCPoint, ITSequence
    {
        internal TPCPointSeq(IntPtr ptr, MEOSHandle? owner = null) : base(ptr, owner) { }

        public static Temporal? FromBaseTstzset(PCPoint pt, Set s)
        {
            using var _held = MEOSHold.Of(pt, s);

            return MEOSFactory.WrapTemporal(Meos.TpcpointseqFromBaseTstzset(pt.Ptr, s.Ptr));
        }

        public static Temporal? FromBaseTstzspan(PCPoint pt, Span sp, string interp)
        {
            using var _held = MEOSHold.Of(pt, sp);

            return MEOSFactory.WrapTemporal(Meos.TpcpointseqFromBaseTstzspan(pt.Ptr, sp.Ptr, Meos.InterptypeFromString(interp)));
        }

    }
}
