#nullable enable

using System.Runtime.InteropServices;

using MEOS.NET.Enums;
using MEOS.NET.Functions;
using MEOS.NET.Structures;

namespace MEOS.NET.Types
{
    /// <summary>A TGeometry of subtype TSequenceSet.</summary>
    [System.CodeDom.Compiler.GeneratedCode("MEOS.NET.ObjectGen", "0.1.0")]
    public class TGeometrySeqSet : TGeometry, ITSequenceSet
    {
        internal TGeometrySeqSet(IntPtr ptr, MEOSHandle? owner = null) : base(ptr, owner) { }

    }
}
