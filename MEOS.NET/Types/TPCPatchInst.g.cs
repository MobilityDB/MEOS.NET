#nullable enable

using System.Runtime.InteropServices;

using MEOS.NET.Enums;
using MEOS.NET.Functions;
using MEOS.NET.Structures;

namespace MEOS.NET.Types
{
    /// <summary>A TPCPatch of subtype TInstant.</summary>
    [System.CodeDom.Compiler.GeneratedCode("MEOS.NET.ObjectGen", "0.1.0")]
    public class TPCPatchInst : TPCPatch, ITInstant
    {
        internal TPCPatchInst(IntPtr ptr) : base(ptr) { }

        public DateTime Timestamptz()
            => MEOSConvert.ToDateTime(Meos.TinstantTimestamptz(this.Ptr));

        public static Temporal? Make(PCPatch pa, DateTime t)
            => MEOSFactory.WrapTemporal(Meos.TpcpatchinstMake(pa.Ptr, MEOSConvert.ToTimestampTz(t)));

    }
}
