#nullable enable

using System.Runtime.InteropServices;

using MEOS.NET.Enums;
using MEOS.NET.Functions;
using MEOS.NET.Structures;

namespace MEOS.NET.Types
{
    /// <summary>A TQuadbin of subtype TInstant.</summary>
    [System.CodeDom.Compiler.GeneratedCode("MEOS.NET.ObjectGen", "0.1.0")]
    public class TQuadbinInst : TQuadbin, ITInstant
    {
        internal TQuadbinInst(IntPtr ptr, MEOSHandle? owner = null) : base(ptr, owner) { }

        public DateTime Timestamptz()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSConvert.ToDateTime(Meos.TinstantTimestamptz(this.Ptr));
        }

        public static Temporal? Make(Quadbin value, DateTime t)
            => MEOSFactory.WrapTemporal(Meos.TquadbininstMake(value.value, MEOSConvert.ToTimestampTz(t)));

    }
}
