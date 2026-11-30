#nullable enable

using System.Runtime.InteropServices;

using MEOS.NET.Enums;
using MEOS.NET.Functions;
using MEOS.NET.Structures;

namespace MEOS.NET.Types
{
    /// <summary>A TPoseChain of subtype TInstant.</summary>
    [System.CodeDom.Compiler.GeneratedCode("MEOS.NET.ObjectGen", "0.1.0")]
    public class TPoseChainInst : TPoseChain, ITInstant
    {
        internal TPoseChainInst(IntPtr ptr, MEOSHandle? owner = null) : base(ptr, owner) { }

        public DateTime Timestamptz()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSConvert.ToDateTime(Meos.TinstantTimestamptz(this.Ptr));
        }

        public static Temporal? Make(PoseChain pc, DateTime t)
        {
            using var _held = MEOSHold.Of(pc);

            return MEOSFactory.WrapTemporal(Meos.TposechaininstMake(pc.Ptr, MEOSConvert.ToTimestampTz(t)));
        }

    }
}
