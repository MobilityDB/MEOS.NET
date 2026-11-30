#nullable enable

using System.Runtime.InteropServices;

using MEOS.NET.Enums;
using MEOS.NET.Functions;
using MEOS.NET.Structures;

namespace MEOS.NET.Types
{
    /// <summary>A TJsonb of subtype TInstant.</summary>
    [System.CodeDom.Compiler.GeneratedCode("MEOS.NET.ObjectGen", "0.1.0")]
    public class TJsonbInst : TJsonb, ITInstant
    {
        internal TJsonbInst(IntPtr ptr, MEOSHandle? owner = null) : base(ptr, owner) { }

        public DateTime Timestamptz()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSConvert.ToDateTime(Meos.TinstantTimestamptz(this.Ptr));
        }

        public static Temporal? Make(Jsonb jsonb, DateTime t)
        {
            using var _held = MEOSHold.Of(jsonb);

            return MEOSFactory.WrapTemporal(Meos.TjsonbinstMake(jsonb.Ptr, MEOSConvert.ToTimestampTz(t)));
        }

    }
}
