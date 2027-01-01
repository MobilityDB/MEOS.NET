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
    /// <summary>The TInt class of the MEOS object model.</summary>
    [System.CodeDom.Compiler.GeneratedCode("MEOS.NET.ObjectGen", "0.1.0")]
    public class TInt : TNumber
    {
        /// <summary>The value at <paramref name="ptr"/>, owned by
        /// <paramref name="owner"/>, or by a new owner releasing it with
        /// <c>meos_free</c> where none is given.</summary>
        internal TInt(IntPtr ptr, MEOSHandle? owner = null)
            : base(ptr, owner ?? new MEOSHandle(ptr, static p => Meos.MeosFree(p))) { }

        /// <summary>The text MEOS writes this value as.</summary>
        public override string ToString()
            => this.AsText(15);

        public int AEqual(int i)
        {
            using var _held = MEOSHold.Of(this);

            return Meos.AlwaysEqTintInt(this.Ptr, i);
        }

        public int? AEqual(TInt temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.AlwaysEqTemporalTemporal(this.Ptr, temp2?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int AGreaterEqual(int i)
        {
            using var _held = MEOSHold.Of(this);

            return Meos.AlwaysGeTintInt(this.Ptr, i);
        }

        public int? AGreaterEqual(TInt temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.AlwaysGeTemporalTemporal(this.Ptr, temp2?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int AGreaterThan(int i)
        {
            using var _held = MEOSHold.Of(this);

            return Meos.AlwaysGtTintInt(this.Ptr, i);
        }

        public int? AGreaterThan(TInt temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.AlwaysGtTemporalTemporal(this.Ptr, temp2?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int ALessEqual(int i)
        {
            using var _held = MEOSHold.Of(this);

            return Meos.AlwaysLeTintInt(this.Ptr, i);
        }

        public int? ALessEqual(TInt temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.AlwaysLeTemporalTemporal(this.Ptr, temp2?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int ALessThan(int i)
        {
            using var _held = MEOSHold.Of(this);

            return Meos.AlwaysLtTintInt(this.Ptr, i);
        }

        public int? ALessThan(TInt temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.AlwaysLtTemporalTemporal(this.Ptr, temp2?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int ANotEqual(int i)
        {
            using var _held = MEOSHold.Of(this);

            return Meos.AlwaysNeTintInt(this.Ptr, i);
        }

        public int? ANotEqual(TInt temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.AlwaysNeTemporalTemporal(this.Ptr, temp2?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? AOverlaps(TInt temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.AlwaysOverlapsTemporalTemporal(this.Ptr, temp2?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public bool Adjacent(IntSpan s)
        {
            using var _held = MEOSHold.Of(this, s);

            return Meos.AdjacentTnumberNumspan(this.Ptr, s?.Ptr ?? IntPtr.Zero);
        }

        public bool Adjacent(TInt temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.AdjacentTnumberTnumber(this.Ptr, temp2?.Ptr ?? IntPtr.Zero);
        }

        public bool After(TInt temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.AfterTnumberTnumber(this.Ptr, temp2?.Ptr ?? IntPtr.Zero);
        }

        public int AlwaysEqual(int i)
        {
            using var _held = MEOSHold.Of(this);

            return Meos.AlwaysEqTintInt(this.Ptr, i);
        }

        public int? AlwaysEqual(TInt temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.AlwaysEqTemporalTemporal(this.Ptr, temp2?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int AlwaysGreaterEqual(int i)
        {
            using var _held = MEOSHold.Of(this);

            return Meos.AlwaysGeTintInt(this.Ptr, i);
        }

        public int? AlwaysGreaterEqual(TInt temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.AlwaysGeTemporalTemporal(this.Ptr, temp2?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int AlwaysGreaterThan(int i)
        {
            using var _held = MEOSHold.Of(this);

            return Meos.AlwaysGtTintInt(this.Ptr, i);
        }

        public int? AlwaysGreaterThan(TInt temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.AlwaysGtTemporalTemporal(this.Ptr, temp2?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int AlwaysLessEqual(int i)
        {
            using var _held = MEOSHold.Of(this);

            return Meos.AlwaysLeTintInt(this.Ptr, i);
        }

        public int? AlwaysLessEqual(TInt temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.AlwaysLeTemporalTemporal(this.Ptr, temp2?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int AlwaysLessThan(int i)
        {
            using var _held = MEOSHold.Of(this);

            return Meos.AlwaysLtTintInt(this.Ptr, i);
        }

        public int? AlwaysLessThan(TInt temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.AlwaysLtTemporalTemporal(this.Ptr, temp2?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int AlwaysNotEqual(int i)
        {
            using var _held = MEOSHold.Of(this);

            return Meos.AlwaysNeTintInt(this.Ptr, i);
        }

        public int? AlwaysNotEqual(TInt temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.AlwaysNeTemporalTemporal(this.Ptr, temp2?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? AlwaysOverlaps(TInt temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.AlwaysOverlapsTemporalTemporal(this.Ptr, temp2?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public Temporal? AtValue(int i)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.TintAtValue(this.Ptr, i));
        }

        public bool Before(TInt temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.BeforeTnumberTnumber(this.Ptr, temp2?.Ptr ?? IntPtr.Zero);
        }

        public bool Contained(IntSpan s)
        {
            using var _held = MEOSHold.Of(this, s);

            return Meos.ContainedTnumberNumspan(this.Ptr, s?.Ptr ?? IntPtr.Zero);
        }

        public bool Contained(TInt temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.ContainedTnumberTnumber(this.Ptr, temp2?.Ptr ?? IntPtr.Zero);
        }

        public bool Contains(IntSpan s)
        {
            using var _held = MEOSHold.Of(this, s);

            return Meos.ContainsTnumberNumspan(this.Ptr, s?.Ptr ?? IntPtr.Zero);
        }

        public bool Contains(TInt temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.ContainsTnumberTnumber(this.Ptr, temp2?.Ptr ?? IntPtr.Zero);
        }

        public int EEqual(int i)
        {
            using var _held = MEOSHold.Of(this);

            return Meos.EverEqTintInt(this.Ptr, i);
        }

        public int? EEqual(TInt temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.EverEqTemporalTemporal(this.Ptr, temp2?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int EGreaterEqual(int i)
        {
            using var _held = MEOSHold.Of(this);

            return Meos.EverGeTintInt(this.Ptr, i);
        }

        public int? EGreaterEqual(TInt temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.EverGeTemporalTemporal(this.Ptr, temp2?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int EGreaterThan(int i)
        {
            using var _held = MEOSHold.Of(this);

            return Meos.EverGtTintInt(this.Ptr, i);
        }

        public int? EGreaterThan(TInt temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.EverGtTemporalTemporal(this.Ptr, temp2?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int ELessEqual(int i)
        {
            using var _held = MEOSHold.Of(this);

            return Meos.EverLeTintInt(this.Ptr, i);
        }

        public int? ELessEqual(TInt temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.EverLeTemporalTemporal(this.Ptr, temp2?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int ELessThan(int i)
        {
            using var _held = MEOSHold.Of(this);

            return Meos.EverLtTintInt(this.Ptr, i);
        }

        public int? ELessThan(TInt temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.EverLtTemporalTemporal(this.Ptr, temp2?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int ENotEqual(int i)
        {
            using var _held = MEOSHold.Of(this);

            return Meos.EverNeTintInt(this.Ptr, i);
        }

        public int? ENotEqual(TInt temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.EverNeTemporalTemporal(this.Ptr, temp2?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? EOverlaps(TInt temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.EverOverlapsTemporalTemporal(this.Ptr, temp2?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int EndValue()
        {
            using var _held = MEOSHold.Of(this);

            return Meos.TintEndValue(this.Ptr);
        }

        public int EverEqual(int i)
        {
            using var _held = MEOSHold.Of(this);

            return Meos.EverEqTintInt(this.Ptr, i);
        }

        public int? EverEqual(TInt temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.EverEqTemporalTemporal(this.Ptr, temp2?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int EverGreaterEqual(int i)
        {
            using var _held = MEOSHold.Of(this);

            return Meos.EverGeTintInt(this.Ptr, i);
        }

        public int? EverGreaterEqual(TInt temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.EverGeTemporalTemporal(this.Ptr, temp2?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int EverGreaterThan(int i)
        {
            using var _held = MEOSHold.Of(this);

            return Meos.EverGtTintInt(this.Ptr, i);
        }

        public int? EverGreaterThan(TInt temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.EverGtTemporalTemporal(this.Ptr, temp2?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int EverLessEqual(int i)
        {
            using var _held = MEOSHold.Of(this);

            return Meos.EverLeTintInt(this.Ptr, i);
        }

        public int? EverLessEqual(TInt temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.EverLeTemporalTemporal(this.Ptr, temp2?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int EverLessThan(int i)
        {
            using var _held = MEOSHold.Of(this);

            return Meos.EverLtTintInt(this.Ptr, i);
        }

        public int? EverLessThan(TInt temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.EverLtTemporalTemporal(this.Ptr, temp2?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int EverNotEqual(int i)
        {
            using var _held = MEOSHold.Of(this);

            return Meos.EverNeTintInt(this.Ptr, i);
        }

        public int? EverNotEqual(TInt temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.EverNeTemporalTemporal(this.Ptr, temp2?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? EverOverlaps(TInt temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.EverOverlapsTemporalTemporal(this.Ptr, temp2?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public bool Left(IntSpan s)
        {
            using var _held = MEOSHold.Of(this, s);

            return Meos.LeftTnumberNumspan(this.Ptr, s?.Ptr ?? IntPtr.Zero);
        }

        public bool Left(TInt temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.LeftTnumberTnumber(this.Ptr, temp2?.Ptr ?? IntPtr.Zero);
        }

        public int MaxValue()
        {
            using var _held = MEOSHold.Of(this);

            return Meos.TintMaxValue(this.Ptr);
        }

        public int MinValue()
        {
            using var _held = MEOSHold.Of(this);

            return Meos.TintMinValue(this.Ptr);
        }

        public Temporal? MinusValue(int i)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.TintMinusValue(this.Ptr, i));
        }

        public int Nad(int i)
        {
            using var _held = MEOSHold.Of(this);

            return Meos.NadTintInt(this.Ptr, i);
        }

        public int Nad(IntSpan s)
        {
            using var _held = MEOSHold.Of(this, s);

            return Meos.NadTintIntspan(this.Ptr, s?.Ptr ?? IntPtr.Zero);
        }

        public int? Nad(TBox bbox)
        {
            using var _held = MEOSHold.Of(this, bbox);

            return Meos.NadTintTbox(this.Ptr, bbox?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? Nad(TInt temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.NadTintTint(this.Ptr, temp2?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public bool Overafter(TInt temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.OverafterTnumberTnumber(this.Ptr, temp2?.Ptr ?? IntPtr.Zero);
        }

        public bool Overbefore(TInt temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.OverbeforeTnumberTnumber(this.Ptr, temp2?.Ptr ?? IntPtr.Zero);
        }

        public bool Overlaps(IntSpan s)
        {
            using var _held = MEOSHold.Of(this, s);

            return Meos.OverlapsTnumberNumspan(this.Ptr, s?.Ptr ?? IntPtr.Zero);
        }

        public bool Overlaps(TInt temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.OverlapsTnumberTnumber(this.Ptr, temp2?.Ptr ?? IntPtr.Zero);
        }

        public bool Overleft(IntSpan s)
        {
            using var _held = MEOSHold.Of(this, s);

            return Meos.OverleftTnumberNumspan(this.Ptr, s?.Ptr ?? IntPtr.Zero);
        }

        public bool Overleft(TInt temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.OverleftTnumberTnumber(this.Ptr, temp2?.Ptr ?? IntPtr.Zero);
        }

        public bool Overright(IntSpan s)
        {
            using var _held = MEOSHold.Of(this, s);

            return Meos.OverrightTnumberNumspan(this.Ptr, s?.Ptr ?? IntPtr.Zero);
        }

        public bool Overright(TInt temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.OverrightTnumberTnumber(this.Ptr, temp2?.Ptr ?? IntPtr.Zero);
        }

        public bool Right(IntSpan s)
        {
            using var _held = MEOSHold.Of(this, s);

            return Meos.RightTnumberNumspan(this.Ptr, s?.Ptr ?? IntPtr.Zero);
        }

        public bool Right(TInt temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.RightTnumberTnumber(this.Ptr, temp2?.Ptr ?? IntPtr.Zero);
        }

        public bool Same(IntSpan s)
        {
            using var _held = MEOSHold.Of(this, s);

            return Meos.SameTnumberNumspan(this.Ptr, s?.Ptr ?? IntPtr.Zero);
        }

        public bool Same(TInt temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.SameTnumberTnumber(this.Ptr, temp2?.Ptr ?? IntPtr.Zero);
        }

        public Temporal? ScaleValue(int width)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.TintScaleValue(this.Ptr, width));
        }

        public Temporal? ShiftScaleValue(int shift, int width)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.TintShiftScaleValue(this.Ptr, shift, width));
        }

        public Temporal? ShiftValue(int shift)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.TintShiftValue(this.Ptr, shift));
        }

        public int StartValue()
        {
            using var _held = MEOSHold.Of(this);

            return Meos.TintStartValue(this.Ptr);
        }

        public Temporal? TAdd(int i)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.AddTintInt(this.Ptr, i));
        }

        public Temporal? TAdd(TInt tnumber2)
        {
            using var _held = MEOSHold.Of(this, tnumber2);

            return MEOSFactory.WrapTemporal(Meos.AddTnumberTnumber(this.Ptr, tnumber2?.Ptr ?? IntPtr.Zero));
        }

        public Temporal? TDistance(int i)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.TdistanceTintInt(this.Ptr, i));
        }

        public Temporal? TDistance(TInt temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return MEOSFactory.WrapTemporal(Meos.TdistanceTnumberTnumber(this.Ptr, temp2?.Ptr ?? IntPtr.Zero));
        }

        public Temporal? TDiv(int i)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.DivTintInt(this.Ptr, i));
        }

        public Temporal? TDiv(TInt tnumber2)
        {
            using var _held = MEOSHold.Of(this, tnumber2);

            return MEOSFactory.WrapTemporal(Meos.DivTnumberTnumber(this.Ptr, tnumber2?.Ptr ?? IntPtr.Zero));
        }

        public Temporal? TEqual(int i)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.TeqTintInt(this.Ptr, i));
        }

        public Temporal? TEqual(TInt temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return MEOSFactory.WrapTemporal(Meos.TeqTemporalTemporal(this.Ptr, temp2?.Ptr ?? IntPtr.Zero));
        }

        public Temporal? TGreaterEqual(int i)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.TgeTintInt(this.Ptr, i));
        }

        public Temporal? TGreaterEqual(TInt temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return MEOSFactory.WrapTemporal(Meos.TgeTemporalTemporal(this.Ptr, temp2?.Ptr ?? IntPtr.Zero));
        }

        public Temporal? TGreaterThan(int i)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.TgtTintInt(this.Ptr, i));
        }

        public Temporal? TGreaterThan(TInt temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return MEOSFactory.WrapTemporal(Meos.TgtTemporalTemporal(this.Ptr, temp2?.Ptr ?? IntPtr.Zero));
        }

        public Temporal? TLessEqual(int i)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.TleTintInt(this.Ptr, i));
        }

        public Temporal? TLessEqual(TInt temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return MEOSFactory.WrapTemporal(Meos.TleTemporalTemporal(this.Ptr, temp2?.Ptr ?? IntPtr.Zero));
        }

        public Temporal? TLessThan(int i)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.TltTintInt(this.Ptr, i));
        }

        public Temporal? TLessThan(TInt temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return MEOSFactory.WrapTemporal(Meos.TltTemporalTemporal(this.Ptr, temp2?.Ptr ?? IntPtr.Zero));
        }

        public Temporal? TMul(int i)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.MulTintInt(this.Ptr, i));
        }

        public Temporal? TMul(TInt tnumber2)
        {
            using var _held = MEOSHold.Of(this, tnumber2);

            return MEOSFactory.WrapTemporal(Meos.MulTnumberTnumber(this.Ptr, tnumber2?.Ptr ?? IntPtr.Zero));
        }

        public Temporal? TNotEqual(int i)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.TneTintInt(this.Ptr, i));
        }

        public Temporal? TNotEqual(TInt temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return MEOSFactory.WrapTemporal(Meos.TneTemporalTemporal(this.Ptr, temp2?.Ptr ?? IntPtr.Zero));
        }

        public Temporal? TSub(int i)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.SubTintInt(this.Ptr, i));
        }

        public Temporal? TSub(TInt tnumber2)
        {
            using var _held = MEOSHold.Of(this, tnumber2);

            return MEOSFactory.WrapTemporal(Meos.SubTnumberTnumber(this.Ptr, tnumber2?.Ptr ?? IntPtr.Zero));
        }

        public Temporal? TemporalEqual(int i)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.TeqTintInt(this.Ptr, i));
        }

        public Temporal? TemporalEqual(TInt temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return MEOSFactory.WrapTemporal(Meos.TeqTemporalTemporal(this.Ptr, temp2?.Ptr ?? IntPtr.Zero));
        }

        public Temporal? TemporalGreaterEqual(int i)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.TgeTintInt(this.Ptr, i));
        }

        public Temporal? TemporalGreaterEqual(TInt temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return MEOSFactory.WrapTemporal(Meos.TgeTemporalTemporal(this.Ptr, temp2?.Ptr ?? IntPtr.Zero));
        }

        public Temporal? TemporalGreaterThan(int i)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.TgtTintInt(this.Ptr, i));
        }

        public Temporal? TemporalGreaterThan(TInt temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return MEOSFactory.WrapTemporal(Meos.TgtTemporalTemporal(this.Ptr, temp2?.Ptr ?? IntPtr.Zero));
        }

        public Temporal? TemporalLessEqual(int i)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.TleTintInt(this.Ptr, i));
        }

        public Temporal? TemporalLessEqual(TInt temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return MEOSFactory.WrapTemporal(Meos.TleTemporalTemporal(this.Ptr, temp2?.Ptr ?? IntPtr.Zero));
        }

        public Temporal? TemporalLessThan(int i)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.TltTintInt(this.Ptr, i));
        }

        public Temporal? TemporalLessThan(TInt temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return MEOSFactory.WrapTemporal(Meos.TltTemporalTemporal(this.Ptr, temp2?.Ptr ?? IntPtr.Zero));
        }

        public Temporal? TemporalNotEqual(int i)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.TneTintInt(this.Ptr, i));
        }

        public Temporal? TemporalNotEqual(TInt temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return MEOSFactory.WrapTemporal(Meos.TneTemporalTemporal(this.Ptr, temp2?.Ptr ?? IntPtr.Zero));
        }

        public TBox?[] TimeBoxes(Interval duration, DateTime torigin, bool border_inc, Text zone)
        {
            using var _held = MEOSHold.Of(this, zone);

            IntPtr _duration = Marshal.AllocHGlobal(Marshal.SizeOf<Interval>());
            try
            {
                Marshal.StructureToPtr(duration, _duration, false);
                return MEOSFactory.WrapTBoxBlock(Meos.TintTimeBoxes(this.Ptr, _duration, MEOSConvert.ToTimestampTz(torigin), border_inc, zone?.Ptr ?? IntPtr.Zero));
            }
            finally
            {
                Marshal.FreeHGlobal(_duration);
            }
        }

        public List<TimeTInt> TimeSplit(Interval duration, DateTime torigin, bool border_inc, Text zone)
        {
            using var _held = MEOSHold.Of(this, zone);

            IntPtr _duration = Marshal.AllocHGlobal(Marshal.SizeOf<Interval>());
            try
            {
                Marshal.StructureToPtr(duration, _duration, false);
                var _answered = Meos.TemporalTimeSplit(this.Ptr, _duration, MEOSConvert.ToTimestampTz(torigin), border_inc, zone?.Ptr ?? IntPtr.Zero);

                var _p0 = MEOSFactory.WrapTemporalArray(_answered.Item1);
                var _p1 = MEOSConvert.ToDateTimeArray(_answered.Item2);
                var _rows = new List<TimeTInt>(_p1.Length);
                for (int _i = 0; _i < _p1.Length; _i++)
                {
                    _rows.Add(new TimeTInt(_p1[_i], (TInt?) _p0[_i]));
                }

                return _rows;
            }
            finally
            {
                Marshal.FreeHGlobal(_duration);
            }
        }

        public Temporal? ToTbigint()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.TintToTbigint(this.Ptr));
        }

        public Temporal? ToTfloat()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.TintToTfloat(this.Ptr));
        }

        public List<IntTsTzSpanSet> Unnest()
        {
            using var _held = MEOSHold.Of(this);

            var _answered = Meos.TintUnnest(this.Ptr);

            var _p0 = MEOSFactory.WrapSpanSetArray(_answered.Item1);
            var _p1 = _answered.Item2;
            var _rows = new List<IntTsTzSpanSet>(_p1.Length);
            for (int _i = 0; _i < _p1.Length; _i++)
            {
                _rows.Add(new IntTsTzSpanSet(_p1[_i], (TsTzSpanSet?) _p0[_i]));
            }

            return _rows;
        }

        public int Value()
        {
            using var _held = MEOSHold.Of(this);

            return Meos.TintValue(this.Ptr);
        }

        public int? ValueAtTimestamp(DateTime t, bool strict)
        {
            using var _held = MEOSHold.Of(this);

            IntPtr _value = Marshal.AllocHGlobal(4);
            try
            {
                if (!Meos.TintValueAtTimestamptz(this.Ptr, MEOSConvert.ToTimestampTz(t), strict, _value))
                {
                    return null;
                }

                return Marshal.ReadInt32(_value);
            }
            finally
            {
                Marshal.FreeHGlobal(_value);
            }
        }

        public Span?[] ValueBins(int vsize, int vorigin, bool border_inc)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapSpanBlock(Meos.TintValueBins(this.Ptr, vsize, vorigin, border_inc));
        }

        public TBox?[] ValueBoxes(int vsize, int vorigin, bool border_inc)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTBoxBlock(Meos.TintValueBoxes(this.Ptr, vsize, vorigin, border_inc));
        }

        public int? ValueN(int n)
        {
            using var _held = MEOSHold.Of(this);

            IntPtr _result = Marshal.AllocHGlobal(4);
            try
            {
                if (!Meos.TintValueN(this.Ptr, n, _result))
                {
                    return null;
                }

                return Marshal.ReadInt32(_result);
            }
            finally
            {
                Marshal.FreeHGlobal(_result);
            }
        }

        public List<NumberTInt> ValueSplit(int vsize, int vorigin, bool border_inc)
        {
            using var _held = MEOSHold.Of(this);

            var _answered = Meos.TintValueSplit(this.Ptr, vsize, vorigin, border_inc);

            var _p0 = MEOSFactory.WrapTemporalArray(_answered.Item1);
            var _p1 = _answered.Item2;
            var _rows = new List<NumberTInt>(_p1.Length);
            for (int _i = 0; _i < _p1.Length; _i++)
            {
                _rows.Add(new NumberTInt(_p1[_i], (TInt?) _p0[_i]));
            }

            return _rows;
        }

        public TBox?[] ValueTimeBoxes(int vsize, Interval duration, int vorigin, DateTime torigin, bool border_inc, Text zone)
        {
            using var _held = MEOSHold.Of(this, zone);

            IntPtr _duration = Marshal.AllocHGlobal(Marshal.SizeOf<Interval>());
            try
            {
                Marshal.StructureToPtr(duration, _duration, false);
                return MEOSFactory.WrapTBoxBlock(Meos.TintValueTimeBoxes(this.Ptr, vsize, _duration, vorigin, MEOSConvert.ToTimestampTz(torigin), border_inc, zone?.Ptr ?? IntPtr.Zero));
            }
            finally
            {
                Marshal.FreeHGlobal(_duration);
            }
        }

        public List<NumberTimeTInt> ValueTimeSplit(int vsize, Interval duration, int vorigin, DateTime torigin, bool border_inc, Text zone)
        {
            using var _held = MEOSHold.Of(this, zone);

            IntPtr _duration = Marshal.AllocHGlobal(Marshal.SizeOf<Interval>());
            try
            {
                Marshal.StructureToPtr(duration, _duration, false);
                var _answered = Meos.TintValueTimeSplit(this.Ptr, vsize, _duration, vorigin, MEOSConvert.ToTimestampTz(torigin), border_inc, zone?.Ptr ?? IntPtr.Zero);

                var _p0 = MEOSFactory.WrapTemporalArray(_answered.Item1);
                var _p1 = _answered.Item2;
                var _p2 = MEOSConvert.ToDateTimeArray(_answered.Item3);
                var _rows = new List<NumberTimeTInt>(_p1.Length);
                for (int _i = 0; _i < _p1.Length; _i++)
                {
                    _rows.Add(new NumberTimeTInt(_p1[_i], _p2[_i], (TInt?) _p0[_i]));
                }

                return _rows;
            }
            finally
            {
                Marshal.FreeHGlobal(_duration);
            }
        }

        public int[] Values()
        {
            using var _held = MEOSHold.Of(this);

            return Meos.TintValues(this.Ptr);
        }

        public static Temporal? AppendInstantAgg(TInt[] values, string interp, double maxdist, Interval maxt)
        {
            using var _held = MEOSHold.Of([.. values]);

            IntPtr _maxt = Marshal.AllocHGlobal(Marshal.SizeOf<Interval>());
            try
            {
                Marshal.StructureToPtr(maxt, _maxt, false);
                IntPtr _state = IntPtr.Zero;
                foreach (var _v in values)
                {
                    if (_v is null)
                    {
                        continue;
                    }

                    _state = Meos.TemporalAppTinstTransfn(_state, _v?.Ptr ?? IntPtr.Zero, Meos.InterptypeFromString(interp), maxdist, _maxt);
                }

                return MEOSFactory.WrapTemporal(Meos.TemporalAppendFinalfn(_state));
            }
            finally
            {
                Marshal.FreeHGlobal(_maxt);
            }
        }

        public static Temporal? AppendSequenceAgg(TInt[] values)
        {
            using var _held = MEOSHold.Of([.. values]);

            IntPtr _state = IntPtr.Zero;
            foreach (var _v in values)
            {
                if (_v is null)
                {
                    continue;
                }

                _state = Meos.TemporalAppTseqTransfn(_state, _v?.Ptr ?? IntPtr.Zero);
            }

            return MEOSFactory.WrapTemporal(Meos.TemporalAppendFinalfn(_state));
        }

        public static TBox? Extent(TInt[] values)
        {
            using var _held = MEOSHold.Of([.. values]);

            IntPtr _state = IntPtr.Zero;
            foreach (var _v in values)
            {
                if (_v is null)
                {
                    continue;
                }

                _state = Meos.TnumberExtentTransfn(_state, _v?.Ptr ?? IntPtr.Zero);
            }

            return MEOSFactory.WrapTBox(_state);
        }

        public static TInt? FromBaseTemp(int i, Temporal temp)
        {
            using var _held = MEOSHold.Of(temp);

            return (TInt?) MEOSFactory.WrapTemporal(Meos.TintFromBaseTemp(i, temp?.Ptr ?? IntPtr.Zero));
        }

        public static TInt? FromMFJSON(string str)
            => (TInt?) MEOSFactory.WrapTemporal(Meos.TintFromMfjson(str));

        public static TInt? FromText(string str)
            => (TInt?) MEOSFactory.WrapTemporal(Meos.TintIn(str));

        public static Temporal? MergeAgg(TInt[] values)
        {
            using var _held = MEOSHold.Of([.. values]);

            IntPtr _state = IntPtr.Zero;
            foreach (var _v in values)
            {
                if (_v is null)
                {
                    continue;
                }

                _state = Meos.TemporalMergeTransfn(_state, _v?.Ptr ?? IntPtr.Zero);
            }

            return MEOSFactory.WrapTemporal(Meos.TemporalTaggFinalfn(_state));
        }

        public static Temporal? TAvg(TInt[] values)
        {
            using var _held = MEOSHold.Of([.. values]);

            IntPtr _state = IntPtr.Zero;
            foreach (var _v in values)
            {
                if (_v is null)
                {
                    continue;
                }

                _state = Meos.TnumberTavgTransfn(_state, _v?.Ptr ?? IntPtr.Zero);
            }

            return MEOSFactory.WrapTemporal(Meos.TnumberTavgFinalfn(_state));
        }

        public static Temporal? TCount(TInt[] values)
        {
            using var _held = MEOSHold.Of([.. values]);

            IntPtr _state = IntPtr.Zero;
            foreach (var _v in values)
            {
                if (_v is null)
                {
                    continue;
                }

                _state = Meos.TemporalTcountTransfn(_state, _v?.Ptr ?? IntPtr.Zero);
            }

            return MEOSFactory.WrapTemporal(Meos.TemporalTaggFinalfn(_state));
        }

        public static TInt? TDiv(int i, Temporal tnumber)
        {
            using var _held = MEOSHold.Of(tnumber);

            return (TInt?) MEOSFactory.WrapTemporal(Meos.DivIntTint(i, tnumber?.Ptr ?? IntPtr.Zero));
        }

        public static Temporal? TMaxAgg(TInt[] values)
        {
            using var _held = MEOSHold.Of([.. values]);

            IntPtr _state = IntPtr.Zero;
            foreach (var _v in values)
            {
                if (_v is null)
                {
                    continue;
                }

                _state = Meos.TintTmaxTransfn(_state, _v?.Ptr ?? IntPtr.Zero);
            }

            return MEOSFactory.WrapTemporal(Meos.TemporalTaggFinalfn(_state));
        }

        public static Temporal? TMinAgg(TInt[] values)
        {
            using var _held = MEOSHold.Of([.. values]);

            IntPtr _state = IntPtr.Zero;
            foreach (var _v in values)
            {
                if (_v is null)
                {
                    continue;
                }

                _state = Meos.TintTminTransfn(_state, _v?.Ptr ?? IntPtr.Zero);
            }

            return MEOSFactory.WrapTemporal(Meos.TemporalTaggFinalfn(_state));
        }

        public static TInt? TSub(int i, Temporal tnumber)
        {
            using var _held = MEOSHold.Of(tnumber);

            return (TInt?) MEOSFactory.WrapTemporal(Meos.SubIntTint(i, tnumber?.Ptr ?? IntPtr.Zero));
        }

        public static Temporal? TSum(TInt[] values)
        {
            using var _held = MEOSHold.Of([.. values]);

            IntPtr _state = IntPtr.Zero;
            foreach (var _v in values)
            {
                if (_v is null)
                {
                    continue;
                }

                _state = Meos.TintTsumTransfn(_state, _v?.Ptr ?? IntPtr.Zero);
            }

            return MEOSFactory.WrapTemporal(Meos.TemporalTaggFinalfn(_state));
        }

        public static TemporalStats? TemporalStats(TInt[] values, int nbins)
        {
            using var _held = MEOSHold.Of([.. values]);

            IntPtr _state = IntPtr.Zero;
            foreach (var _v in values)
            {
                if (_v is null)
                {
                    continue;
                }

                _state = Meos.TemporalStatsTransfn(_state, _v?.Ptr ?? IntPtr.Zero, nbins);
            }

            return MEOSFactory.WrapTemporalStats(Meos.TemporalStatsFinalfn(_state));
        }

        public static Temporal? WAvgAgg(TInt[] values, Interval interv)
        {
            using var _held = MEOSHold.Of([.. values]);

            IntPtr _interv = Marshal.AllocHGlobal(Marshal.SizeOf<Interval>());
            try
            {
                Marshal.StructureToPtr(interv, _interv, false);
                IntPtr _state = IntPtr.Zero;
                foreach (var _v in values)
                {
                    if (_v is null)
                    {
                        continue;
                    }

                    _state = Meos.TnumberWavgTransfn(_state, _v?.Ptr ?? IntPtr.Zero, _interv);
                }

                return MEOSFactory.WrapTemporal(Meos.TnumberTavgFinalfn(_state));
            }
            finally
            {
                Marshal.FreeHGlobal(_interv);
            }
        }

        public static Temporal? WCount(TInt[] values, Interval interv)
        {
            using var _held = MEOSHold.Of([.. values]);

            IntPtr _interv = Marshal.AllocHGlobal(Marshal.SizeOf<Interval>());
            try
            {
                Marshal.StructureToPtr(interv, _interv, false);
                IntPtr _state = IntPtr.Zero;
                foreach (var _v in values)
                {
                    if (_v is null)
                    {
                        continue;
                    }

                    _state = Meos.TemporalWcountTransfn(_state, _v?.Ptr ?? IntPtr.Zero, _interv);
                }

                return MEOSFactory.WrapTemporal(Meos.TemporalTaggFinalfn(_state));
            }
            finally
            {
                Marshal.FreeHGlobal(_interv);
            }
        }

        public static Temporal? WMax(TInt[] values, Interval interv)
        {
            using var _held = MEOSHold.Of([.. values]);

            IntPtr _interv = Marshal.AllocHGlobal(Marshal.SizeOf<Interval>());
            try
            {
                Marshal.StructureToPtr(interv, _interv, false);
                IntPtr _state = IntPtr.Zero;
                foreach (var _v in values)
                {
                    if (_v is null)
                    {
                        continue;
                    }

                    _state = Meos.TintWmaxTransfn(_state, _v?.Ptr ?? IntPtr.Zero, _interv);
                }

                return MEOSFactory.WrapTemporal(Meos.TemporalTaggFinalfn(_state));
            }
            finally
            {
                Marshal.FreeHGlobal(_interv);
            }
        }

        public static Temporal? WMin(TInt[] values, Interval interv)
        {
            using var _held = MEOSHold.Of([.. values]);

            IntPtr _interv = Marshal.AllocHGlobal(Marshal.SizeOf<Interval>());
            try
            {
                Marshal.StructureToPtr(interv, _interv, false);
                IntPtr _state = IntPtr.Zero;
                foreach (var _v in values)
                {
                    if (_v is null)
                    {
                        continue;
                    }

                    _state = Meos.TintWminTransfn(_state, _v?.Ptr ?? IntPtr.Zero, _interv);
                }

                return MEOSFactory.WrapTemporal(Meos.TemporalTaggFinalfn(_state));
            }
            finally
            {
                Marshal.FreeHGlobal(_interv);
            }
        }

        public static Temporal? WSum(TInt[] values, Interval interv)
        {
            using var _held = MEOSHold.Of([.. values]);

            IntPtr _interv = Marshal.AllocHGlobal(Marshal.SizeOf<Interval>());
            try
            {
                Marshal.StructureToPtr(interv, _interv, false);
                IntPtr _state = IntPtr.Zero;
                foreach (var _v in values)
                {
                    if (_v is null)
                    {
                        continue;
                    }

                    _state = Meos.TintWsumTransfn(_state, _v?.Ptr ?? IntPtr.Zero, _interv);
                }

                return MEOSFactory.WrapTemporal(Meos.TemporalTaggFinalfn(_state));
            }
            finally
            {
                Marshal.FreeHGlobal(_interv);
            }
        }

    }
}
