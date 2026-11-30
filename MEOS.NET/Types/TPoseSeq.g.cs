#nullable enable

using System.Runtime.InteropServices;

using MEOS.NET.Enums;
using MEOS.NET.Functions;
using MEOS.NET.Structures;

namespace MEOS.NET.Types
{
    /// <summary>A TPose of subtype TSequence.</summary>
    [System.CodeDom.Compiler.GeneratedCode("MEOS.NET.ObjectGen", "0.1.0")]
    public class TPoseSeq : TPose, ITSequence
    {
        internal TPoseSeq(IntPtr ptr, MEOSHandle? owner = null) : base(ptr, owner) { }

        public static Temporal? FromBaseTstzset(Pose pose, Set s)
        {
            using var _held = MEOSHold.Of(pose, s);

            return MEOSFactory.WrapTemporal(Meos.TposeseqFromBaseTstzset(pose.Ptr, s.Ptr));
        }

        public static Temporal? FromBaseTstzspan(Pose pose, Span s, string interp)
        {
            using var _held = MEOSHold.Of(pose, s);

            return MEOSFactory.WrapTemporal(Meos.TposeseqFromBaseTstzspan(pose.Ptr, s.Ptr, Meos.InterptypeFromString(interp)));
        }

    }
}
