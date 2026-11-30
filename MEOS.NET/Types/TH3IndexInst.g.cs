#nullable enable

using System.Runtime.InteropServices;

using MEOS.NET.Enums;
using MEOS.NET.Functions;
using MEOS.NET.Structures;

namespace MEOS.NET.Types
{
    /// <summary>A TH3Index of subtype TInstant.</summary>
    [System.CodeDom.Compiler.GeneratedCode("MEOS.NET.ObjectGen", "0.1.0")]
    public class TH3IndexInst : TH3Index, ITInstant
    {
        internal TH3IndexInst(IntPtr ptr, MEOSHandle? owner = null) : base(ptr, owner) { }

        public DateTime Timestamptz()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSConvert.ToDateTime(Meos.TinstantTimestamptz(this.Ptr));
        }

        public static Temporal? Make(H3Index value, DateTime t)
            => MEOSFactory.WrapTemporal(Meos.Th3indexinstMake(value.value, MEOSConvert.ToTimestampTz(t)));

    }
}
