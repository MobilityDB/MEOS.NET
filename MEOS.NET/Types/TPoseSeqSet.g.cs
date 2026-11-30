#nullable enable

using System.Runtime.InteropServices;

using MEOS.NET.Enums;
using MEOS.NET.Functions;
using MEOS.NET.Structures;

namespace MEOS.NET.Types
{
    /// <summary>A TPose of subtype TSequenceSet.</summary>
    [System.CodeDom.Compiler.GeneratedCode("MEOS.NET.ObjectGen", "0.1.0")]
    public class TPoseSeqSet : TPose, ITSequenceSet
    {
        internal TPoseSeqSet(IntPtr ptr, MEOSHandle? owner = null) : base(ptr, owner) { }

        public static Temporal? FromBaseTstzspanset(Pose pose, SpanSet ss, string interp)
        {
            using var _held = MEOSHold.Of(pose, ss);

            return MEOSFactory.WrapTemporal(Meos.TposeseqsetFromBaseTstzspanset(pose.Ptr, ss.Ptr, Meos.InterptypeFromString(interp)));
        }

    }
}
