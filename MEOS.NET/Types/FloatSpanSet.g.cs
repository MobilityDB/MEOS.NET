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
    /// <summary>The FloatSpanSet class of the MEOS object model.</summary>
    [System.CodeDom.Compiler.GeneratedCode("MEOS.NET.ObjectGen", "0.1.0")]
    public class FloatSpanSet : SpanSet
    {
        /// <summary>The value at <paramref name="ptr"/>, owned by
        /// <paramref name="owner"/>, or by a new owner releasing it with
        /// <c>meos_free</c> where none is given.</summary>
        internal FloatSpanSet(IntPtr ptr, MEOSHandle? owner = null)
            : base(ptr, owner ?? new MEOSHandle(ptr, static p => Meos.MeosFree(p))) { }

        public bool Adjacent(double d)
        {
            using var _held = MEOSHold.Of(this);

            return Meos.AdjacentSpansetFloat(this.Ptr, d);
        }

        public bool Adjacent(FloatSpan s)
        {
            using var _held = MEOSHold.Of(this, s);

            return Meos.AdjacentSpansetSpan(this.Ptr, s?.Ptr ?? IntPtr.Zero);
        }

        public bool Adjacent(FloatSpanSet ss2)
        {
            using var _held = MEOSHold.Of(this, ss2);

            return Meos.AdjacentSpansetSpanset(this.Ptr, ss2?.Ptr ?? IntPtr.Zero);
        }

        public Span?[] Bins(double vsize, double vorigin, bool border_inc)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapSpanBlock(Meos.FloatspansetBins(this.Ptr, vsize, vorigin, border_inc));
        }

        public SpanSet? Ceil()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapSpanSet(Meos.FloatspansetCeil(this.Ptr));
        }

        public bool Contained(FloatSpan s)
        {
            using var _held = MEOSHold.Of(this, s);

            return Meos.ContainedSpansetSpan(this.Ptr, s?.Ptr ?? IntPtr.Zero);
        }

        public bool Contained(FloatSpanSet ss2)
        {
            using var _held = MEOSHold.Of(this, ss2);

            return Meos.ContainedSpansetSpanset(this.Ptr, ss2?.Ptr ?? IntPtr.Zero);
        }

        public bool Contains(double d)
        {
            using var _held = MEOSHold.Of(this);

            return Meos.ContainsSpansetFloat(this.Ptr, d);
        }

        public bool Contains(FloatSpan s)
        {
            using var _held = MEOSHold.Of(this, s);

            return Meos.ContainsSpansetSpan(this.Ptr, s?.Ptr ?? IntPtr.Zero);
        }

        public bool Contains(FloatSpanSet ss2)
        {
            using var _held = MEOSHold.Of(this, ss2);

            return Meos.ContainsSpansetSpanset(this.Ptr, ss2?.Ptr ?? IntPtr.Zero);
        }

        public SpanSet? Degrees(bool normalize)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapSpanSet(Meos.FloatspansetDegrees(this.Ptr, normalize));
        }

        public double Distance(FloatSpan s)
        {
            using var _held = MEOSHold.Of(this, s);

            return Meos.DistanceFloatspansetFloatspan(this.Ptr, s?.Ptr ?? IntPtr.Zero);
        }

        public double Distance(FloatSpanSet ss2)
        {
            using var _held = MEOSHold.Of(this, ss2);

            return Meos.DistanceFloatspansetFloatspanset(this.Ptr, ss2?.Ptr ?? IntPtr.Zero);
        }

        public double Distance(double d)
        {
            using var _held = MEOSHold.Of(this);

            return Meos.DistanceSpansetFloat(this.Ptr, d);
        }

        public SpanSet? Floor()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapSpanSet(Meos.FloatspansetFloor(this.Ptr));
        }

        public SpanSet? Intersection(double d)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapSpanSet(Meos.IntersectionSpansetFloat(this.Ptr, d));
        }

        public SpanSet? Intersection(FloatSet set)
        {
            using var _held = MEOSHold.Of(this, set);

            return MEOSFactory.WrapSpanSet(Meos.IntersectionSpansetSet(this.Ptr, set?.Ptr ?? IntPtr.Zero));
        }

        public SpanSet? Intersection(FloatSpan s)
        {
            using var _held = MEOSHold.Of(this, s);

            return MEOSFactory.WrapSpanSet(Meos.IntersectionSpansetSpan(this.Ptr, s?.Ptr ?? IntPtr.Zero));
        }

        public SpanSet? Intersection(FloatSpanSet ss2)
        {
            using var _held = MEOSHold.Of(this, ss2);

            return MEOSFactory.WrapSpanSet(Meos.IntersectionSpansetSpanset(this.Ptr, ss2?.Ptr ?? IntPtr.Zero));
        }

        public bool Left(double d)
        {
            using var _held = MEOSHold.Of(this);

            return Meos.LeftSpansetFloat(this.Ptr, d);
        }

        public bool Left(FloatSpan s)
        {
            using var _held = MEOSHold.Of(this, s);

            return Meos.LeftSpansetSpan(this.Ptr, s?.Ptr ?? IntPtr.Zero);
        }

        public bool Left(FloatSpanSet ss2)
        {
            using var _held = MEOSHold.Of(this, ss2);

            return Meos.LeftSpansetSpanset(this.Ptr, ss2?.Ptr ?? IntPtr.Zero);
        }

        public double Lower()
        {
            using var _held = MEOSHold.Of(this);

            return Meos.FloatspansetLower(this.Ptr);
        }

        public SpanSet? Minus(double d)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapSpanSet(Meos.MinusSpansetFloat(this.Ptr, d));
        }

        public SpanSet? Minus(FloatSet set)
        {
            using var _held = MEOSHold.Of(this, set);

            return MEOSFactory.WrapSpanSet(Meos.MinusSpansetSet(this.Ptr, set?.Ptr ?? IntPtr.Zero));
        }

        public SpanSet? Minus(FloatSpan s)
        {
            using var _held = MEOSHold.Of(this, s);

            return MEOSFactory.WrapSpanSet(Meos.MinusSpansetSpan(this.Ptr, s?.Ptr ?? IntPtr.Zero));
        }

        public SpanSet? Minus(FloatSpanSet ss2)
        {
            using var _held = MEOSHold.Of(this, ss2);

            return MEOSFactory.WrapSpanSet(Meos.MinusSpansetSpanset(this.Ptr, ss2?.Ptr ?? IntPtr.Zero));
        }

        public bool Overlaps(FloatSpan s)
        {
            using var _held = MEOSHold.Of(this, s);

            return Meos.OverlapsSpansetSpan(this.Ptr, s?.Ptr ?? IntPtr.Zero);
        }

        public bool Overlaps(FloatSpanSet ss2)
        {
            using var _held = MEOSHold.Of(this, ss2);

            return Meos.OverlapsSpansetSpanset(this.Ptr, ss2?.Ptr ?? IntPtr.Zero);
        }

        public bool Overleft(double d)
        {
            using var _held = MEOSHold.Of(this);

            return Meos.OverleftSpansetFloat(this.Ptr, d);
        }

        public bool Overleft(FloatSpan s)
        {
            using var _held = MEOSHold.Of(this, s);

            return Meos.OverleftSpansetSpan(this.Ptr, s?.Ptr ?? IntPtr.Zero);
        }

        public bool Overleft(FloatSpanSet ss2)
        {
            using var _held = MEOSHold.Of(this, ss2);

            return Meos.OverleftSpansetSpanset(this.Ptr, ss2?.Ptr ?? IntPtr.Zero);
        }

        public bool Overright(double d)
        {
            using var _held = MEOSHold.Of(this);

            return Meos.OverrightSpansetFloat(this.Ptr, d);
        }

        public bool Overright(FloatSpan s)
        {
            using var _held = MEOSHold.Of(this, s);

            return Meos.OverrightSpansetSpan(this.Ptr, s?.Ptr ?? IntPtr.Zero);
        }

        public bool Overright(FloatSpanSet ss2)
        {
            using var _held = MEOSHold.Of(this, ss2);

            return Meos.OverrightSpansetSpanset(this.Ptr, ss2?.Ptr ?? IntPtr.Zero);
        }

        public SpanSet? Radians()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapSpanSet(Meos.FloatspansetRadians(this.Ptr));
        }

        public bool Right(double d)
        {
            using var _held = MEOSHold.Of(this);

            return Meos.RightSpansetFloat(this.Ptr, d);
        }

        public bool Right(FloatSpan s)
        {
            using var _held = MEOSHold.Of(this, s);

            return Meos.RightSpansetSpan(this.Ptr, s?.Ptr ?? IntPtr.Zero);
        }

        public bool Right(FloatSpanSet ss2)
        {
            using var _held = MEOSHold.Of(this, ss2);

            return Meos.RightSpansetSpanset(this.Ptr, ss2?.Ptr ?? IntPtr.Zero);
        }

        public SpanSet? Round(int maxdd)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapSpanSet(Meos.FloatspansetRound(this.Ptr, maxdd));
        }

        public SpanSet? Scale(double width)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapSpanSet(Meos.FloatspansetScale(this.Ptr, width));
        }

        public SpanSet? Shift(double shift)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapSpanSet(Meos.FloatspansetShift(this.Ptr, shift));
        }

        public SpanSet? ShiftScale(double shift, double width)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapSpanSet(Meos.FloatspansetShiftScale(this.Ptr, shift, width));
        }

        public SpanSet? ToIntspanset()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapSpanSet(Meos.FloatspansetToIntspanset(this.Ptr));
        }

        public SpanSet? Union(double d)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapSpanSet(Meos.UnionSpansetFloat(this.Ptr, d));
        }

        public SpanSet? Union(FloatSet set)
        {
            using var _held = MEOSHold.Of(this, set);

            return MEOSFactory.WrapSpanSet(Meos.UnionSpansetSet(this.Ptr, set?.Ptr ?? IntPtr.Zero));
        }

        public SpanSet? Union(FloatSpan s)
        {
            using var _held = MEOSHold.Of(this, s);

            return MEOSFactory.WrapSpanSet(Meos.UnionSpansetSpan(this.Ptr, s?.Ptr ?? IntPtr.Zero));
        }

        public SpanSet? Union(FloatSpanSet ss2)
        {
            using var _held = MEOSHold.Of(this, ss2);

            return MEOSFactory.WrapSpanSet(Meos.UnionSpansetSpanset(this.Ptr, ss2?.Ptr ?? IntPtr.Zero));
        }

        public double Upper()
        {
            using var _held = MEOSHold.Of(this);

            return Meos.FloatspansetUpper(this.Ptr);
        }

        public double Width(bool boundspan)
        {
            using var _held = MEOSHold.Of(this);

            return Meos.FloatspansetWidth(this.Ptr, boundspan);
        }

        public static FloatSpanSet? FromFloat(double d)
            => (FloatSpanSet?) MEOSFactory.WrapSpanSet(Meos.FloatToSpanset(d));

        public static FloatSpanSet? FromText(string str)
            => (FloatSpanSet?) MEOSFactory.WrapSpanSet(Meos.FloatspansetIn(str));

        public static FloatSpanSet? Minus(double d, SpanSet ss)
        {
            using var _held = MEOSHold.Of(ss);

            return (FloatSpanSet?) MEOSFactory.WrapSpanSet(Meos.MinusFloatSpanset(d, ss?.Ptr ?? IntPtr.Zero));
        }

        public static bool Overleft(double d, SpanSet ss)
        {
            using var _held = MEOSHold.Of(ss);

            return Meos.OverleftFloatSpanset(d, ss?.Ptr ?? IntPtr.Zero);
        }

        public static bool Overright(double d, SpanSet ss)
        {
            using var _held = MEOSHold.Of(ss);

            return Meos.OverrightFloatSpanset(d, ss?.Ptr ?? IntPtr.Zero);
        }

    }
}
