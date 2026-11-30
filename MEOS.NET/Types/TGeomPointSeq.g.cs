#nullable enable

using System.Runtime.InteropServices;

using MEOS.NET.Enums;
using MEOS.NET.Functions;
using MEOS.NET.Structures;

namespace MEOS.NET.Types
{
    /// <summary>A TGeomPoint of subtype TSequence.</summary>
    [System.CodeDom.Compiler.GeneratedCode("MEOS.NET.ObjectGen", "0.1.0")]
    public class TGeomPointSeq : TGeomPoint, ITSequence
    {
        internal TGeomPointSeq(IntPtr ptr, MEOSHandle? owner = null) : base(ptr, owner) { }

    }
}
