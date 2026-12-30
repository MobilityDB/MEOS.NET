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
    /// <summary>Non-numeric, non-spatial temporal types (step/discrete interpolation only). A real MEOS grouping (talpha_type) with no user-facing class name in MEOS — see corrections.</summary>
    [System.CodeDom.Compiler.GeneratedCode("MEOS.NET.ObjectGen", "0.1.0")]
    public class TAlpha : Temporal
    {
        /// <summary>The value at <paramref name="ptr"/>, owned by
        /// <paramref name="owner"/>, or by a new owner releasing it with
        /// <c>meos_free</c> where none is given.</summary>
        internal TAlpha(IntPtr ptr, MEOSHandle? owner = null)
            : base(ptr, owner ?? new MEOSHandle(ptr, static p => Meos.MeosFree(p))) { }

        public int? AOverlaps(TsTzSpan s)
        {
            using var _held = MEOSHold.Of(this, s);

            return Meos.AlwaysOverlapsTemporalTstzspan(this.Ptr, s?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? AOverlaps(TsTzSpanSet ss)
        {
            using var _held = MEOSHold.Of(this, ss);

            return Meos.AlwaysOverlapsTemporalTstzspanset(this.Ptr, ss?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public bool Adjacent(TAlpha temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.AdjacentTemporalTemporal(this.Ptr, temp2?.Ptr ?? IntPtr.Zero);
        }

        public bool After(TAlpha temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.AfterTemporalTemporal(this.Ptr, temp2?.Ptr ?? IntPtr.Zero);
        }

        public int? AlwaysOverlaps(TsTzSpan s)
        {
            using var _held = MEOSHold.Of(this, s);

            return Meos.AlwaysOverlapsTemporalTstzspan(this.Ptr, s?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? AlwaysOverlaps(TsTzSpanSet ss)
        {
            using var _held = MEOSHold.Of(this, ss);

            return Meos.AlwaysOverlapsTemporalTstzspanset(this.Ptr, ss?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public bool Before(TAlpha temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.BeforeTemporalTemporal(this.Ptr, temp2?.Ptr ?? IntPtr.Zero);
        }

        public bool Contained(TAlpha temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.ContainedTemporalTemporal(this.Ptr, temp2?.Ptr ?? IntPtr.Zero);
        }

        public bool Contains(TAlpha temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.ContainsTemporalTemporal(this.Ptr, temp2?.Ptr ?? IntPtr.Zero);
        }

        public int? EOverlaps(TsTzSpan s)
        {
            using var _held = MEOSHold.Of(this, s);

            return Meos.EverOverlapsTemporalTstzspan(this.Ptr, s?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? EOverlaps(TsTzSpanSet ss)
        {
            using var _held = MEOSHold.Of(this, ss);

            return Meos.EverOverlapsTemporalTstzspanset(this.Ptr, ss?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? EverOverlaps(TsTzSpan s)
        {
            using var _held = MEOSHold.Of(this, s);

            return Meos.EverOverlapsTemporalTstzspan(this.Ptr, s?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? EverOverlaps(TsTzSpanSet ss)
        {
            using var _held = MEOSHold.Of(this, ss);

            return Meos.EverOverlapsTemporalTstzspanset(this.Ptr, ss?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public bool Overafter(TAlpha temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.OverafterTemporalTemporal(this.Ptr, temp2?.Ptr ?? IntPtr.Zero);
        }

        public bool Overbefore(TAlpha temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.OverbeforeTemporalTemporal(this.Ptr, temp2?.Ptr ?? IntPtr.Zero);
        }

        public bool Overlaps(TAlpha temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.OverlapsTemporalTemporal(this.Ptr, temp2?.Ptr ?? IntPtr.Zero);
        }

        public bool Same(TAlpha temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.SameTemporalTemporal(this.Ptr, temp2?.Ptr ?? IntPtr.Zero);
        }

    }
}
