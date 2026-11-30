#nullable enable

using System.Runtime.InteropServices;

using MEOS.NET.Enums;
using MEOS.NET.Functions;
using MEOS.NET.Structures;

namespace MEOS.NET.Types
{
    /// <summary>A TRGeometry of subtype TSequenceSet.</summary>
    [System.CodeDom.Compiler.GeneratedCode("MEOS.NET.ObjectGen", "0.1.0")]
    public class TRGeometrySeqSet : TRGeometry, ITSequenceSet
    {
        internal TRGeometrySeqSet(IntPtr ptr, MEOSHandle? owner = null) : base(ptr, owner) { }

        public static Temporal? Make(Geo geom, Temporal[] sequences, bool normalize)
        {
            using var _held = MEOSHold.Of([geom, .. sequences]);

            IntPtr[] _sequencesValues = new IntPtr[sequences.Length];
            for (int i = 0; i < sequences.Length; i++)
            {
                _sequencesValues[i] = sequences[i].Ptr;
            }

            GCHandle _sequences = GCHandle.Alloc(_sequencesValues, GCHandleType.Pinned);
            try
            {
                return MEOSFactory.WrapTemporal(Meos.TrgeometryseqsetMake(geom.Ptr, _sequences.AddrOfPinnedObject(), sequences.Length, normalize));
            }
            finally
            {
                _sequences.Free();
            }
        }

        public static Temporal? MakeGaps(Geo geom, Temporal[] instants, string interp, Interval? maxt, double maxdist)
        {
            using var _held = MEOSHold.Of([geom, .. instants]);

            IntPtr _maxt = maxt is null ? IntPtr.Zero : Marshal.AllocHGlobal(Marshal.SizeOf<Interval>());
            IntPtr[] _instantsValues = new IntPtr[instants.Length];
            for (int i = 0; i < instants.Length; i++)
            {
                _instantsValues[i] = instants[i].Ptr;
            }

            GCHandle _instants = GCHandle.Alloc(_instantsValues, GCHandleType.Pinned);
            try
            {
                if (maxt is not null) Marshal.StructureToPtr(maxt.Value, _maxt, false);
                return MEOSFactory.WrapTemporal(Meos.TrgeometryseqsetMakeGaps(geom.Ptr, _instants.AddrOfPinnedObject(), instants.Length, Meos.InterptypeFromString(interp), _maxt, maxdist));
            }
            finally
            {
                Marshal.FreeHGlobal(_maxt);
                _instants.Free();
            }
        }

    }
}
