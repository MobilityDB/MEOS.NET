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
    /// <summary>A TS2Cell of subtype TSequence.</summary>
    [System.CodeDom.Compiler.GeneratedCode("MEOS.NET.ObjectGen", "0.1.0")]
    public class TS2CellSeq : TS2Cell, ITSequence
    {
        /// <summary>The value at <paramref name="ptr"/>, owned by
        /// <paramref name="owner"/>, or by a new owner releasing it with
        /// <c>meos_free</c> where none is given.</summary>
        internal TS2CellSeq(IntPtr ptr, MEOSHandle? owner = null)
            : base(ptr, owner ?? new MEOSHandle(ptr, static p => Meos.MeosFree(p))) { }

        public static TS2CellSeq? FromBaseTstzset(S2Cell value, Set s)
        {
            using var _held = MEOSHold.Of(s);

            return (TS2CellSeq?) MEOSFactory.WrapTemporal(Meos.Ts2cellseqFromBaseTstzset(value.value, s?.Ptr ?? IntPtr.Zero));
        }

        public static TS2CellSeq? FromBaseTstzspan(S2Cell value, Span s)
        {
            using var _held = MEOSHold.Of(s);

            return (TS2CellSeq?) MEOSFactory.WrapTemporal(Meos.Ts2cellseqFromBaseTstzspan(value.value, s?.Ptr ?? IntPtr.Zero));
        }

        public static TS2CellSeq? Make(S2Cell[] values, long[] times, bool lower_inc, bool upper_inc)
        {
            if (values.Length != times.Length)
            {
                throw new ArgumentException(
                    "values and times are read in step, so they hold the same number of elements.");
            }

            GCHandle _values = GCHandle.Alloc(values, GCHandleType.Pinned);
            GCHandle _times = GCHandle.Alloc(times, GCHandleType.Pinned);
            try
            {
                return (TS2CellSeq?) MEOSFactory.WrapTemporal(Meos.Ts2cellseqMake(_values.AddrOfPinnedObject(), _times.AddrOfPinnedObject(), values.Length, lower_inc, upper_inc));
            }
            finally
            {
                _values.Free();
                _times.Free();
            }
        }

    }
}
