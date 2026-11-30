#nullable enable

using System.Runtime.InteropServices;

using MEOS.NET.Enums;
using MEOS.NET.Functions;
using MEOS.NET.Structures;

namespace MEOS.NET.Types
{
    /// <summary>A TPCPoint of subtype TInstant.</summary>
    [System.CodeDom.Compiler.GeneratedCode("MEOS.NET.ObjectGen", "0.1.0")]
    public class TPCPointInst : TPCPoint, ITInstant
    {
        internal TPCPointInst(IntPtr ptr, MEOSHandle? owner = null) : base(ptr, owner) { }

        public DateTime Timestamptz()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSConvert.ToDateTime(Meos.TinstantTimestamptz(this.Ptr));
        }

        public static Temporal? Make(PCPoint pt, DateTime t)
        {
            using var _held = MEOSHold.Of(pt);

            return MEOSFactory.WrapTemporal(Meos.TpcpointinstMake(pt.Ptr, MEOSConvert.ToTimestampTz(t)));
        }

    }
}
