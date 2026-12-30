/*****************************************************************************
 *
 * This MobilityDB code is provided under The PostgreSQL License.
 * Copyright (c) 2020-2026, Université libre de Bruxelles and MobilityDB
 * contributors
 *
 * Permission to use, copy, modify, and distribute this software and its
 * documentation for any purpose, without fee, and without a written
 * agreement is hereby granted, provided that the above copyright notice and
 * this paragraph and the following two paragraphs appear in all copies.
 *
 * IN NO EVENT SHALL UNIVERSITE LIBRE DE BRUXELLES BE LIABLE TO ANY PARTY FOR
 * DIRECT, INDIRECT, SPECIAL, INCIDENTAL, OR CONSEQUENTIAL DAMAGES, INCLUDING
 * LOST PROFITS, ARISING OUT OF THE USE OF THIS SOFTWARE AND ITS DOCUMENTATION,
 * EVEN IF UNIVERSITE LIBRE DE BRUXELLES HAS BEEN ADVISED OF THE POSSIBILITY
 * OF SUCH DAMAGE.
 *
 * UNIVERSITE LIBRE DE BRUXELLES SPECIFICALLY DISCLAIMS ANY WARRANTIES,
 * INCLUDING, BUT NOT LIMITED TO, THE IMPLIED WARRANTIES OF MERCHANTABILITY
 * AND FITNESS FOR A PARTICULAR PURPOSE. THE SOFTWARE PROVIDED HEREUNDER IS ON
 * AN "AS IS" BASIS, AND UNIVERSITE LIBRE DE BRUXELLES HAS NO OBLIGATIONS TO
 * PROVIDE MAINTENANCE, SUPPORT, UPDATES, ENHANCEMENTS, OR MODIFICATIONS.
 *
 *****************************************************************************/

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
        /// <summary>The value at <paramref name="ptr"/>, owned by
        /// <paramref name="owner"/>, or by a new owner releasing it with
        /// <c>meos_free</c> where none is given.</summary>
        internal TRGeometrySeqSet(IntPtr ptr, MEOSHandle? owner = null)
            : base(ptr, owner ?? new MEOSHandle(ptr, static p => Meos.MeosFree(p))) { }

        public static TRGeometrySeqSet? Make(Geo geom, Temporal[] sequences, bool normalize)
        {
            using var _held = MEOSHold.Of([geom, .. sequences]);

            MEOSConvert.RefuseNull(sequences);

            IntPtr[] _sequencesValues = new IntPtr[sequences.Length];
            for (int i = 0; i < sequences.Length; i++)
            {
                _sequencesValues[i] = sequences[i].Ptr;
            }

            GCHandle _sequences = GCHandle.Alloc(_sequencesValues, GCHandleType.Pinned);
            try
            {
                return (TRGeometrySeqSet?) MEOSFactory.WrapTemporal(Meos.TrgeometryseqsetMake(geom?.Ptr ?? IntPtr.Zero, _sequences.AddrOfPinnedObject(), sequences.Length, normalize));
            }
            finally
            {
                _sequences.Free();
            }
        }

        public static Temporal? MakeGaps(Geo geom, Temporal[] instants, string interp, Interval? maxt, double maxdist)
        {
            using var _held = MEOSHold.Of([geom, .. instants]);

            MEOSConvert.RefuseNull(instants);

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
                return MEOSFactory.WrapTemporal(Meos.TrgeometryseqsetMakeGaps(geom?.Ptr ?? IntPtr.Zero, _instants.AddrOfPinnedObject(), instants.Length, Meos.InterptypeFromString(interp), _maxt, maxdist));
            }
            finally
            {
                Marshal.FreeHGlobal(_maxt);
                _instants.Free();
            }
        }

    }
}
