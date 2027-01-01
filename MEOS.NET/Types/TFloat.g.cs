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
    /// <summary>The TFloat class of the MEOS object model.</summary>
    [System.CodeDom.Compiler.GeneratedCode("MEOS.NET.ObjectGen", "0.1.0")]
    public class TFloat : TNumber
    {
        /// <summary>The value at <paramref name="ptr"/>, owned by
        /// <paramref name="owner"/>, or by a new owner releasing it with
        /// <c>meos_free</c> where none is given.</summary>
        internal TFloat(IntPtr ptr, MEOSHandle? owner = null)
            : base(ptr, owner ?? new MEOSHandle(ptr, static p => Meos.MeosFree(p))) { }

        /// <summary>The text MEOS writes this value as.</summary>
        public override string ToString()
            => this.AsText(15);

        public int AEqual(double d)
        {
            using var _held = MEOSHold.Of(this);

            return Meos.AlwaysEqTfloatFloat(this.Ptr, d);
        }

        public int? AEqual(TFloat temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.AlwaysEqTemporalTemporal(this.Ptr, temp2?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int AGreaterEqual(double d)
        {
            using var _held = MEOSHold.Of(this);

            return Meos.AlwaysGeTfloatFloat(this.Ptr, d);
        }

        public int? AGreaterEqual(TFloat temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.AlwaysGeTemporalTemporal(this.Ptr, temp2?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int AGreaterThan(double d)
        {
            using var _held = MEOSHold.Of(this);

            return Meos.AlwaysGtTfloatFloat(this.Ptr, d);
        }

        public int? AGreaterThan(TFloat temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.AlwaysGtTemporalTemporal(this.Ptr, temp2?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int ALessEqual(double d)
        {
            using var _held = MEOSHold.Of(this);

            return Meos.AlwaysLeTfloatFloat(this.Ptr, d);
        }

        public int? ALessEqual(TFloat temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.AlwaysLeTemporalTemporal(this.Ptr, temp2?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int ALessThan(double d)
        {
            using var _held = MEOSHold.Of(this);

            return Meos.AlwaysLtTfloatFloat(this.Ptr, d);
        }

        public int? ALessThan(TFloat temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.AlwaysLtTemporalTemporal(this.Ptr, temp2?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int ANotEqual(double d)
        {
            using var _held = MEOSHold.Of(this);

            return Meos.AlwaysNeTfloatFloat(this.Ptr, d);
        }

        public int? ANotEqual(TFloat temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.AlwaysNeTemporalTemporal(this.Ptr, temp2?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? AOverlaps(TFloat temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.AlwaysOverlapsTemporalTemporal(this.Ptr, temp2?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public bool Adjacent(FloatSpan s)
        {
            using var _held = MEOSHold.Of(this, s);

            return Meos.AdjacentTnumberNumspan(this.Ptr, s?.Ptr ?? IntPtr.Zero);
        }

        public bool Adjacent(TFloat temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.AdjacentTnumberTnumber(this.Ptr, temp2?.Ptr ?? IntPtr.Zero);
        }

        public bool After(TFloat temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.AfterTnumberTnumber(this.Ptr, temp2?.Ptr ?? IntPtr.Zero);
        }

        public int AlwaysEqual(double d)
        {
            using var _held = MEOSHold.Of(this);

            return Meos.AlwaysEqTfloatFloat(this.Ptr, d);
        }

        public int? AlwaysEqual(TFloat temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.AlwaysEqTemporalTemporal(this.Ptr, temp2?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int AlwaysGreaterEqual(double d)
        {
            using var _held = MEOSHold.Of(this);

            return Meos.AlwaysGeTfloatFloat(this.Ptr, d);
        }

        public int? AlwaysGreaterEqual(TFloat temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.AlwaysGeTemporalTemporal(this.Ptr, temp2?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int AlwaysGreaterThan(double d)
        {
            using var _held = MEOSHold.Of(this);

            return Meos.AlwaysGtTfloatFloat(this.Ptr, d);
        }

        public int? AlwaysGreaterThan(TFloat temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.AlwaysGtTemporalTemporal(this.Ptr, temp2?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int AlwaysLessEqual(double d)
        {
            using var _held = MEOSHold.Of(this);

            return Meos.AlwaysLeTfloatFloat(this.Ptr, d);
        }

        public int? AlwaysLessEqual(TFloat temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.AlwaysLeTemporalTemporal(this.Ptr, temp2?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int AlwaysLessThan(double d)
        {
            using var _held = MEOSHold.Of(this);

            return Meos.AlwaysLtTfloatFloat(this.Ptr, d);
        }

        public int? AlwaysLessThan(TFloat temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.AlwaysLtTemporalTemporal(this.Ptr, temp2?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int AlwaysNotEqual(double d)
        {
            using var _held = MEOSHold.Of(this);

            return Meos.AlwaysNeTfloatFloat(this.Ptr, d);
        }

        public int? AlwaysNotEqual(TFloat temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.AlwaysNeTemporalTemporal(this.Ptr, temp2?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? AlwaysOverlaps(TFloat temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.AlwaysOverlapsTemporalTemporal(this.Ptr, temp2?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public string AsCoverageJSON(Temporal traj)
        {
            using var _held = MEOSHold.Of(this, traj);

            return Meos.TfloatAsCoveragejson(this.Ptr, traj?.Ptr ?? IntPtr.Zero);
        }

        public Temporal? AtValue(double d)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.TfloatAtValue(this.Ptr, d));
        }

        public bool Before(TFloat temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.BeforeTnumberTnumber(this.Ptr, temp2?.Ptr ?? IntPtr.Zero);
        }

        public Temporal? Ceil()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.TfloatCeil(this.Ptr));
        }

        public bool Contained(FloatSpan s)
        {
            using var _held = MEOSHold.Of(this, s);

            return Meos.ContainedTnumberNumspan(this.Ptr, s?.Ptr ?? IntPtr.Zero);
        }

        public bool Contained(TFloat temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.ContainedTnumberTnumber(this.Ptr, temp2?.Ptr ?? IntPtr.Zero);
        }

        public bool Contains(FloatSpan s)
        {
            using var _held = MEOSHold.Of(this, s);

            return Meos.ContainsTnumberNumspan(this.Ptr, s?.Ptr ?? IntPtr.Zero);
        }

        public bool Contains(TFloat temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.ContainsTnumberTnumber(this.Ptr, temp2?.Ptr ?? IntPtr.Zero);
        }

        public Temporal? Cos()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.TfloatCos(this.Ptr));
        }

        public Temporal? Degrees(bool normalize)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.TfloatDegrees(this.Ptr, normalize));
        }

        public int EEqual(double d)
        {
            using var _held = MEOSHold.Of(this);

            return Meos.EverEqTfloatFloat(this.Ptr, d);
        }

        public int? EEqual(TFloat temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.EverEqTemporalTemporal(this.Ptr, temp2?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int EGreaterEqual(double d)
        {
            using var _held = MEOSHold.Of(this);

            return Meos.EverGeTfloatFloat(this.Ptr, d);
        }

        public int? EGreaterEqual(TFloat temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.EverGeTemporalTemporal(this.Ptr, temp2?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int EGreaterThan(double d)
        {
            using var _held = MEOSHold.Of(this);

            return Meos.EverGtTfloatFloat(this.Ptr, d);
        }

        public int? EGreaterThan(TFloat temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.EverGtTemporalTemporal(this.Ptr, temp2?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int ELessEqual(double d)
        {
            using var _held = MEOSHold.Of(this);

            return Meos.EverLeTfloatFloat(this.Ptr, d);
        }

        public int? ELessEqual(TFloat temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.EverLeTemporalTemporal(this.Ptr, temp2?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int ELessThan(double d)
        {
            using var _held = MEOSHold.Of(this);

            return Meos.EverLtTfloatFloat(this.Ptr, d);
        }

        public int? ELessThan(TFloat temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.EverLtTemporalTemporal(this.Ptr, temp2?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int ENotEqual(double d)
        {
            using var _held = MEOSHold.Of(this);

            return Meos.EverNeTfloatFloat(this.Ptr, d);
        }

        public int? ENotEqual(TFloat temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.EverNeTemporalTemporal(this.Ptr, temp2?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? EOverlaps(TFloat temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.EverOverlapsTemporalTemporal(this.Ptr, temp2?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public double EndValue()
        {
            using var _held = MEOSHold.Of(this);

            return Meos.TfloatEndValue(this.Ptr);
        }

        public int EverEqual(double d)
        {
            using var _held = MEOSHold.Of(this);

            return Meos.EverEqTfloatFloat(this.Ptr, d);
        }

        public int? EverEqual(TFloat temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.EverEqTemporalTemporal(this.Ptr, temp2?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int EverGreaterEqual(double d)
        {
            using var _held = MEOSHold.Of(this);

            return Meos.EverGeTfloatFloat(this.Ptr, d);
        }

        public int? EverGreaterEqual(TFloat temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.EverGeTemporalTemporal(this.Ptr, temp2?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int EverGreaterThan(double d)
        {
            using var _held = MEOSHold.Of(this);

            return Meos.EverGtTfloatFloat(this.Ptr, d);
        }

        public int? EverGreaterThan(TFloat temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.EverGtTemporalTemporal(this.Ptr, temp2?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int EverLessEqual(double d)
        {
            using var _held = MEOSHold.Of(this);

            return Meos.EverLeTfloatFloat(this.Ptr, d);
        }

        public int? EverLessEqual(TFloat temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.EverLeTemporalTemporal(this.Ptr, temp2?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int EverLessThan(double d)
        {
            using var _held = MEOSHold.Of(this);

            return Meos.EverLtTfloatFloat(this.Ptr, d);
        }

        public int? EverLessThan(TFloat temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.EverLtTemporalTemporal(this.Ptr, temp2?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int EverNotEqual(double d)
        {
            using var _held = MEOSHold.Of(this);

            return Meos.EverNeTfloatFloat(this.Ptr, d);
        }

        public int? EverNotEqual(TFloat temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.EverNeTemporalTemporal(this.Ptr, temp2?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? EverOverlaps(TFloat temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.EverOverlapsTemporalTemporal(this.Ptr, temp2?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public Temporal? Exp()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.TfloatExp(this.Ptr));
        }

        public Temporal? Floor()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.TfloatFloor(this.Ptr));
        }

        public bool Left(FloatSpan s)
        {
            using var _held = MEOSHold.Of(this, s);

            return Meos.LeftTnumberNumspan(this.Ptr, s?.Ptr ?? IntPtr.Zero);
        }

        public bool Left(TFloat temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.LeftTnumberTnumber(this.Ptr, temp2?.Ptr ?? IntPtr.Zero);
        }

        public Temporal? Ln()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.TfloatLn(this.Ptr));
        }

        public Temporal? Log10()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.TfloatLog10(this.Ptr));
        }

        public double MaxValue()
        {
            using var _held = MEOSHold.Of(this);

            return Meos.TfloatMaxValue(this.Ptr);
        }

        public double MinValue()
        {
            using var _held = MEOSHold.Of(this);

            return Meos.TfloatMinValue(this.Ptr);
        }

        public Temporal? MinusValue(double d)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.TfloatMinusValue(this.Ptr, d));
        }

        public double Nad(double d)
        {
            using var _held = MEOSHold.Of(this);

            return Meos.NadTfloatFloat(this.Ptr, d);
        }

        public double Nad(FloatSpan s)
        {
            using var _held = MEOSHold.Of(this, s);

            return Meos.NadTfloatFloatspan(this.Ptr, s?.Ptr ?? IntPtr.Zero);
        }

        public double? Nad(TFloat temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.NadTfloatTfloat(this.Ptr, temp2?.Ptr ?? IntPtr.Zero) switch { < 0 => (double?) null, var _answered => _answered };
        }

        public double? Nad(TBox bbox)
        {
            using var _held = MEOSHold.Of(this, bbox);

            return Meos.NadTfloatTbox(this.Ptr, bbox?.Ptr ?? IntPtr.Zero) switch { < 0 => (double?) null, var _answered => _answered };
        }

        public bool Overafter(TFloat temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.OverafterTnumberTnumber(this.Ptr, temp2?.Ptr ?? IntPtr.Zero);
        }

        public bool Overbefore(TFloat temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.OverbeforeTnumberTnumber(this.Ptr, temp2?.Ptr ?? IntPtr.Zero);
        }

        public bool Overlaps(FloatSpan s)
        {
            using var _held = MEOSHold.Of(this, s);

            return Meos.OverlapsTnumberNumspan(this.Ptr, s?.Ptr ?? IntPtr.Zero);
        }

        public bool Overlaps(TFloat temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.OverlapsTnumberTnumber(this.Ptr, temp2?.Ptr ?? IntPtr.Zero);
        }

        public bool Overleft(FloatSpan s)
        {
            using var _held = MEOSHold.Of(this, s);

            return Meos.OverleftTnumberNumspan(this.Ptr, s?.Ptr ?? IntPtr.Zero);
        }

        public bool Overleft(TFloat temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.OverleftTnumberTnumber(this.Ptr, temp2?.Ptr ?? IntPtr.Zero);
        }

        public bool Overright(FloatSpan s)
        {
            using var _held = MEOSHold.Of(this, s);

            return Meos.OverrightTnumberNumspan(this.Ptr, s?.Ptr ?? IntPtr.Zero);
        }

        public bool Overright(TFloat temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.OverrightTnumberTnumber(this.Ptr, temp2?.Ptr ?? IntPtr.Zero);
        }

        public Temporal? Radians()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.TfloatRadians(this.Ptr));
        }

        public bool Right(FloatSpan s)
        {
            using var _held = MEOSHold.Of(this, s);

            return Meos.RightTnumberNumspan(this.Ptr, s?.Ptr ?? IntPtr.Zero);
        }

        public bool Right(TFloat temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.RightTnumberTnumber(this.Ptr, temp2?.Ptr ?? IntPtr.Zero);
        }

        public bool Same(FloatSpan s)
        {
            using var _held = MEOSHold.Of(this, s);

            return Meos.SameTnumberNumspan(this.Ptr, s?.Ptr ?? IntPtr.Zero);
        }

        public bool Same(TFloat temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.SameTnumberTnumber(this.Ptr, temp2?.Ptr ?? IntPtr.Zero);
        }

        public Temporal? ScaleValue(double width)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.TfloatScaleValue(this.Ptr, width));
        }

        public Temporal? ShiftScaleValue(double shift, double width)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.TfloatShiftScaleValue(this.Ptr, shift, width));
        }

        public Temporal? ShiftValue(double shift)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.TfloatShiftValue(this.Ptr, shift));
        }

        public Temporal? Sin()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.TfloatSin(this.Ptr));
        }

        public double StartValue()
        {
            using var _held = MEOSHold.Of(this);

            return Meos.TfloatStartValue(this.Ptr);
        }

        public Temporal? TAdd(double d)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.AddTfloatFloat(this.Ptr, d));
        }

        public Temporal? TAdd(TFloat tnumber2)
        {
            using var _held = MEOSHold.Of(this, tnumber2);

            return MEOSFactory.WrapTemporal(Meos.AddTnumberTnumber(this.Ptr, tnumber2?.Ptr ?? IntPtr.Zero));
        }

        public Temporal? TDistance(double d)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.TdistanceTfloatFloat(this.Ptr, d));
        }

        public Temporal? TDistance(TFloat temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return MEOSFactory.WrapTemporal(Meos.TdistanceTnumberTnumber(this.Ptr, temp2?.Ptr ?? IntPtr.Zero));
        }

        public Temporal? TDiv(double d)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.DivTfloatFloat(this.Ptr, d));
        }

        public Temporal? TDiv(TFloat tnumber2)
        {
            using var _held = MEOSHold.Of(this, tnumber2);

            return MEOSFactory.WrapTemporal(Meos.DivTnumberTnumber(this.Ptr, tnumber2?.Ptr ?? IntPtr.Zero));
        }

        public Temporal? TEqual(double d)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.TeqTfloatFloat(this.Ptr, d));
        }

        public Temporal? TEqual(TFloat temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return MEOSFactory.WrapTemporal(Meos.TeqTemporalTemporal(this.Ptr, temp2?.Ptr ?? IntPtr.Zero));
        }

        public Temporal? TGreaterEqual(double d)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.TgeTfloatFloat(this.Ptr, d));
        }

        public Temporal? TGreaterEqual(TFloat temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return MEOSFactory.WrapTemporal(Meos.TgeTemporalTemporal(this.Ptr, temp2?.Ptr ?? IntPtr.Zero));
        }

        public Temporal? TGreaterThan(double d)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.TgtTfloatFloat(this.Ptr, d));
        }

        public Temporal? TGreaterThan(TFloat temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return MEOSFactory.WrapTemporal(Meos.TgtTemporalTemporal(this.Ptr, temp2?.Ptr ?? IntPtr.Zero));
        }

        public Temporal? TLessEqual(double d)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.TleTfloatFloat(this.Ptr, d));
        }

        public Temporal? TLessEqual(TFloat temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return MEOSFactory.WrapTemporal(Meos.TleTemporalTemporal(this.Ptr, temp2?.Ptr ?? IntPtr.Zero));
        }

        public Temporal? TLessThan(double d)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.TltTfloatFloat(this.Ptr, d));
        }

        public Temporal? TLessThan(TFloat temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return MEOSFactory.WrapTemporal(Meos.TltTemporalTemporal(this.Ptr, temp2?.Ptr ?? IntPtr.Zero));
        }

        public Temporal? TMul(double d)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.MulTfloatFloat(this.Ptr, d));
        }

        public Temporal? TMul(TFloat tnumber2)
        {
            using var _held = MEOSHold.Of(this, tnumber2);

            return MEOSFactory.WrapTemporal(Meos.MulTnumberTnumber(this.Ptr, tnumber2?.Ptr ?? IntPtr.Zero));
        }

        public Temporal? TNotEqual(double d)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.TneTfloatFloat(this.Ptr, d));
        }

        public Temporal? TNotEqual(TFloat temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return MEOSFactory.WrapTemporal(Meos.TneTemporalTemporal(this.Ptr, temp2?.Ptr ?? IntPtr.Zero));
        }

        public Temporal? TSub(double d)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.SubTfloatFloat(this.Ptr, d));
        }

        public Temporal? TSub(TFloat tnumber2)
        {
            using var _held = MEOSHold.Of(this, tnumber2);

            return MEOSFactory.WrapTemporal(Meos.SubTnumberTnumber(this.Ptr, tnumber2?.Ptr ?? IntPtr.Zero));
        }

        public Temporal? Tan()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.TfloatTan(this.Ptr));
        }

        public Temporal? TemporalEqual(double d)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.TeqTfloatFloat(this.Ptr, d));
        }

        public Temporal? TemporalEqual(TFloat temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return MEOSFactory.WrapTemporal(Meos.TeqTemporalTemporal(this.Ptr, temp2?.Ptr ?? IntPtr.Zero));
        }

        public Temporal? TemporalGreaterEqual(double d)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.TgeTfloatFloat(this.Ptr, d));
        }

        public Temporal? TemporalGreaterEqual(TFloat temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return MEOSFactory.WrapTemporal(Meos.TgeTemporalTemporal(this.Ptr, temp2?.Ptr ?? IntPtr.Zero));
        }

        public Temporal? TemporalGreaterThan(double d)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.TgtTfloatFloat(this.Ptr, d));
        }

        public Temporal? TemporalGreaterThan(TFloat temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return MEOSFactory.WrapTemporal(Meos.TgtTemporalTemporal(this.Ptr, temp2?.Ptr ?? IntPtr.Zero));
        }

        public Temporal? TemporalLessEqual(double d)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.TleTfloatFloat(this.Ptr, d));
        }

        public Temporal? TemporalLessEqual(TFloat temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return MEOSFactory.WrapTemporal(Meos.TleTemporalTemporal(this.Ptr, temp2?.Ptr ?? IntPtr.Zero));
        }

        public Temporal? TemporalLessThan(double d)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.TltTfloatFloat(this.Ptr, d));
        }

        public Temporal? TemporalLessThan(TFloat temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return MEOSFactory.WrapTemporal(Meos.TltTemporalTemporal(this.Ptr, temp2?.Ptr ?? IntPtr.Zero));
        }

        public Temporal? TemporalNotEqual(double d)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.TneTfloatFloat(this.Ptr, d));
        }

        public Temporal? TemporalNotEqual(TFloat temp2)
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
                return MEOSFactory.WrapTBoxBlock(Meos.TfloatTimeBoxes(this.Ptr, _duration, MEOSConvert.ToTimestampTz(torigin), border_inc, zone?.Ptr ?? IntPtr.Zero));
            }
            finally
            {
                Marshal.FreeHGlobal(_duration);
            }
        }

        public List<TimeTFloat> TimeSplit(Interval duration, DateTime torigin, bool border_inc, Text zone)
        {
            using var _held = MEOSHold.Of(this, zone);

            IntPtr _duration = Marshal.AllocHGlobal(Marshal.SizeOf<Interval>());
            try
            {
                Marshal.StructureToPtr(duration, _duration, false);
                var _answered = Meos.TemporalTimeSplit(this.Ptr, _duration, MEOSConvert.ToTimestampTz(torigin), border_inc, zone?.Ptr ?? IntPtr.Zero);

                var _p0 = MEOSFactory.WrapTemporalArray(_answered.Item1);
                var _p1 = MEOSConvert.ToDateTimeArray(_answered.Item2);
                var _rows = new List<TimeTFloat>(_p1.Length);
                for (int _i = 0; _i < _p1.Length; _i++)
                {
                    _rows.Add(new TimeTFloat(_p1[_i], (TFloat?) _p0[_i]));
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

            return MEOSFactory.WrapTemporal(Meos.TfloatToTbigint(this.Ptr));
        }

        public Temporal? ToTint()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.TfloatToTint(this.Ptr));
        }

        public List<FloatTsTzSpanSet> Unnest()
        {
            using var _held = MEOSHold.Of(this);

            var _answered = Meos.TfloatUnnest(this.Ptr);

            var _p0 = MEOSFactory.WrapSpanSetArray(_answered.Item1);
            var _p1 = _answered.Item2;
            var _rows = new List<FloatTsTzSpanSet>(_p1.Length);
            for (int _i = 0; _i < _p1.Length; _i++)
            {
                _rows.Add(new FloatTsTzSpanSet(_p1[_i], (TsTzSpanSet?) _p0[_i]));
            }

            return _rows;
        }

        public double Value()
        {
            using var _held = MEOSHold.Of(this);

            return Meos.TfloatValue(this.Ptr);
        }

        public double? ValueAtTimestamp(DateTime t, bool strict)
        {
            using var _held = MEOSHold.Of(this);

            IntPtr _value = Marshal.AllocHGlobal(8);
            try
            {
                if (!Meos.TfloatValueAtTimestamptz(this.Ptr, MEOSConvert.ToTimestampTz(t), strict, _value))
                {
                    return null;
                }

                return Marshal.PtrToStructure<double>(_value);
            }
            finally
            {
                Marshal.FreeHGlobal(_value);
            }
        }

        public Span?[] ValueBins(double vsize, double vorigin, bool border_inc)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapSpanBlock(Meos.TfloatValueBins(this.Ptr, vsize, vorigin, border_inc));
        }

        public TBox?[] ValueBoxes(double vsize, double vorigin, bool border_inc)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTBoxBlock(Meos.TfloatValueBoxes(this.Ptr, vsize, vorigin, border_inc));
        }

        public double? ValueN(int n)
        {
            using var _held = MEOSHold.Of(this);

            IntPtr _result = Marshal.AllocHGlobal(8);
            try
            {
                if (!Meos.TfloatValueN(this.Ptr, n, _result))
                {
                    return null;
                }

                return Marshal.PtrToStructure<double>(_result);
            }
            finally
            {
                Marshal.FreeHGlobal(_result);
            }
        }

        public List<NumberTFloat> ValueSplit(double vsize, double vorigin, bool border_inc)
        {
            using var _held = MEOSHold.Of(this);

            var _answered = Meos.TfloatValueSplit(this.Ptr, vsize, vorigin, border_inc);

            var _p0 = MEOSFactory.WrapTemporalArray(_answered.Item1);
            var _p1 = _answered.Item2;
            var _rows = new List<NumberTFloat>(_p1.Length);
            for (int _i = 0; _i < _p1.Length; _i++)
            {
                _rows.Add(new NumberTFloat(_p1[_i], (TFloat?) _p0[_i]));
            }

            return _rows;
        }

        public TBox?[] ValueTimeBoxes(double vsize, Interval duration, double vorigin, DateTime torigin, bool border_inc, Text zone)
        {
            using var _held = MEOSHold.Of(this, zone);

            IntPtr _duration = Marshal.AllocHGlobal(Marshal.SizeOf<Interval>());
            try
            {
                Marshal.StructureToPtr(duration, _duration, false);
                return MEOSFactory.WrapTBoxBlock(Meos.TfloatValueTimeBoxes(this.Ptr, vsize, _duration, vorigin, MEOSConvert.ToTimestampTz(torigin), border_inc, zone?.Ptr ?? IntPtr.Zero));
            }
            finally
            {
                Marshal.FreeHGlobal(_duration);
            }
        }

        public List<NumberTimeTFloat> ValueTimeSplit(double vsize, Interval duration, double vorigin, DateTime torigin, bool border_inc, Text zone)
        {
            using var _held = MEOSHold.Of(this, zone);

            IntPtr _duration = Marshal.AllocHGlobal(Marshal.SizeOf<Interval>());
            try
            {
                Marshal.StructureToPtr(duration, _duration, false);
                var _answered = Meos.TfloatValueTimeSplit(this.Ptr, vsize, _duration, vorigin, MEOSConvert.ToTimestampTz(torigin), border_inc, zone?.Ptr ?? IntPtr.Zero);

                var _p0 = MEOSFactory.WrapTemporalArray(_answered.Item1);
                var _p1 = _answered.Item2;
                var _p2 = MEOSConvert.ToDateTimeArray(_answered.Item3);
                var _rows = new List<NumberTimeTFloat>(_p1.Length);
                for (int _i = 0; _i < _p1.Length; _i++)
                {
                    _rows.Add(new NumberTimeTFloat(_p1[_i], _p2[_i], (TFloat?) _p0[_i]));
                }

                return _rows;
            }
            finally
            {
                Marshal.FreeHGlobal(_duration);
            }
        }

        public double[] Values()
        {
            using var _held = MEOSHold.Of(this);

            return Meos.TfloatValues(this.Ptr);
        }

        public static Temporal? AppendInstantAgg(TFloat[] values, string interp, double maxdist, Interval maxt)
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

        public static Temporal? AppendSequenceAgg(TFloat[] values)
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

        public static TBox? Extent(TFloat[] values)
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

        public static TFloat? FromBaseTemp(double d, Temporal temp)
        {
            using var _held = MEOSHold.Of(temp);

            return (TFloat?) MEOSFactory.WrapTemporal(Meos.TfloatFromBaseTemp(d, temp?.Ptr ?? IntPtr.Zero));
        }

        public static TFloat? FromMFJSON(string str)
            => (TFloat?) MEOSFactory.WrapTemporal(Meos.TfloatFromMfjson(str));

        public static TFloat? FromText(string str)
            => (TFloat?) MEOSFactory.WrapTemporal(Meos.TfloatIn(str));

        public static Temporal? MergeAgg(TFloat[] values)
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

        public static Temporal? ReachabilityFilterAgg(TFloat[] values, double maxspeed)
        {
            using var _held = MEOSHold.Of([.. values]);

            IntPtr _state = IntPtr.Zero;
            foreach (var _v in values)
            {
                if (_v is null)
                {
                    continue;
                }

                _state = Meos.TemporalReachabilityFilterTransfn(_state, _v?.Ptr ?? IntPtr.Zero, maxspeed);
            }

            return MEOSFactory.WrapTemporal(Meos.TemporalReachabilityFilterFinalfn(_state));
        }

        public static Temporal? TAvg(TFloat[] values)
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

        public static Temporal? TCount(TFloat[] values)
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

        public static TFloat? TDiv(double d, Temporal tnumber)
        {
            using var _held = MEOSHold.Of(tnumber);

            return (TFloat?) MEOSFactory.WrapTemporal(Meos.DivFloatTfloat(d, tnumber?.Ptr ?? IntPtr.Zero));
        }

        public static Temporal? TMaxAgg(TFloat[] values)
        {
            using var _held = MEOSHold.Of([.. values]);

            IntPtr _state = IntPtr.Zero;
            foreach (var _v in values)
            {
                if (_v is null)
                {
                    continue;
                }

                _state = Meos.TfloatTmaxTransfn(_state, _v?.Ptr ?? IntPtr.Zero);
            }

            return MEOSFactory.WrapTemporal(Meos.TemporalTaggFinalfn(_state));
        }

        public static Temporal? TMinAgg(TFloat[] values)
        {
            using var _held = MEOSHold.Of([.. values]);

            IntPtr _state = IntPtr.Zero;
            foreach (var _v in values)
            {
                if (_v is null)
                {
                    continue;
                }

                _state = Meos.TfloatTminTransfn(_state, _v?.Ptr ?? IntPtr.Zero);
            }

            return MEOSFactory.WrapTemporal(Meos.TemporalTaggFinalfn(_state));
        }

        public static TFloat? TSub(double d, Temporal tnumber)
        {
            using var _held = MEOSHold.Of(tnumber);

            return (TFloat?) MEOSFactory.WrapTemporal(Meos.SubFloatTfloat(d, tnumber?.Ptr ?? IntPtr.Zero));
        }

        public static Temporal? TSum(TFloat[] values)
        {
            using var _held = MEOSHold.Of([.. values]);

            IntPtr _state = IntPtr.Zero;
            foreach (var _v in values)
            {
                if (_v is null)
                {
                    continue;
                }

                _state = Meos.TfloatTsumTransfn(_state, _v?.Ptr ?? IntPtr.Zero);
            }

            return MEOSFactory.WrapTemporal(Meos.TemporalTaggFinalfn(_state));
        }

        public static TemporalStats? TemporalStats(TFloat[] values, int nbins)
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

        public static Temporal? WAvgAgg(TFloat[] values, Interval interv)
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

        public static Temporal? WCount(TFloat[] values, Interval interv)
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

        public static Temporal? WMax(TFloat[] values, Interval interv)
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

                    _state = Meos.TfloatWmaxTransfn(_state, _v?.Ptr ?? IntPtr.Zero, _interv);
                }

                return MEOSFactory.WrapTemporal(Meos.TemporalTaggFinalfn(_state));
            }
            finally
            {
                Marshal.FreeHGlobal(_interv);
            }
        }

        public static Temporal? WMin(TFloat[] values, Interval interv)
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

                    _state = Meos.TfloatWminTransfn(_state, _v?.Ptr ?? IntPtr.Zero, _interv);
                }

                return MEOSFactory.WrapTemporal(Meos.TemporalTaggFinalfn(_state));
            }
            finally
            {
                Marshal.FreeHGlobal(_interv);
            }
        }

        public static Temporal? WSum(TFloat[] values, Interval interv)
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

                    _state = Meos.TfloatWsumTransfn(_state, _v?.Ptr ?? IntPtr.Zero, _interv);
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
