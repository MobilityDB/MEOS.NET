#nullable enable

using System.Runtime.InteropServices;

using MEOS.NET.Enums;
using MEOS.NET.Functions;
using MEOS.NET.Structures;

namespace MEOS.NET.Types
{
    /// <summary>The TSequence class of the MEOS object model.</summary>
    [System.CodeDom.Compiler.GeneratedCode("MEOS.NET.ObjectGen", "0.1.0")]
    public class TSequence : Temporal
    {
        internal TSequence(IntPtr ptr, MEOSHandle? owner = null) : base(ptr, owner) { }

        public static Temporal? Make(Temporal[] instants, bool lower_inc, bool upper_inc, string interp, bool normalize)
        {
            using var _held = MEOSHold.Of([.. instants]);

            IntPtr[] _instantsValues = new IntPtr[instants.Length];
            for (int i = 0; i < instants.Length; i++)
            {
                _instantsValues[i] = instants[i].Ptr;
            }

            GCHandle _instants = GCHandle.Alloc(_instantsValues, GCHandleType.Pinned);
            try
            {
                return MEOSFactory.WrapTemporal(Meos.TsequenceMake(_instants.AddrOfPinnedObject(), instants.Length, lower_inc, upper_inc, Meos.InterptypeFromString(interp), normalize));
            }
            finally
            {
                _instants.Free();
            }
        }

    }
}
