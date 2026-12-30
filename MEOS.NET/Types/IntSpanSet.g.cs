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
    /// <summary>The IntSpanSet class of the MEOS object model.</summary>
    [System.CodeDom.Compiler.GeneratedCode("MEOS.NET.ObjectGen", "0.1.0")]
    public class IntSpanSet : SpanSet
    {
        /// <summary>The value at <paramref name="ptr"/>, owned by
        /// <paramref name="owner"/>, or by a new owner releasing it with
        /// <c>meos_free</c> where none is given.</summary>
        internal IntSpanSet(IntPtr ptr, MEOSHandle? owner = null)
            : base(ptr, owner ?? new MEOSHandle(ptr, static p => Meos.MeosFree(p))) { }

        public bool Adjacent(int i)
        {
            using var _held = MEOSHold.Of(this);

            return Meos.AdjacentSpansetInt(this.Ptr, i);
        }

        public bool Adjacent(IntSpan s)
        {
            using var _held = MEOSHold.Of(this, s);

            return Meos.AdjacentSpansetSpan(this.Ptr, s?.Ptr ?? IntPtr.Zero);
        }

        public bool Adjacent(IntSpanSet ss2)
        {
            using var _held = MEOSHold.Of(this, ss2);

            return Meos.AdjacentSpansetSpanset(this.Ptr, ss2?.Ptr ?? IntPtr.Zero);
        }

        public Span?[] Bins(int vsize, int vorigin, bool border_inc)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapSpanBlock(Meos.IntspansetBins(this.Ptr, vsize, vorigin, border_inc));
        }

        public bool Contained(IntSpan s)
        {
            using var _held = MEOSHold.Of(this, s);

            return Meos.ContainedSpansetSpan(this.Ptr, s?.Ptr ?? IntPtr.Zero);
        }

        public bool Contained(IntSpanSet ss2)
        {
            using var _held = MEOSHold.Of(this, ss2);

            return Meos.ContainedSpansetSpanset(this.Ptr, ss2?.Ptr ?? IntPtr.Zero);
        }

        public bool Contains(int i)
        {
            using var _held = MEOSHold.Of(this);

            return Meos.ContainsSpansetInt(this.Ptr, i);
        }

        public bool Contains(IntSpan s)
        {
            using var _held = MEOSHold.Of(this, s);

            return Meos.ContainsSpansetSpan(this.Ptr, s?.Ptr ?? IntPtr.Zero);
        }

        public bool Contains(IntSpanSet ss2)
        {
            using var _held = MEOSHold.Of(this, ss2);

            return Meos.ContainsSpansetSpanset(this.Ptr, ss2?.Ptr ?? IntPtr.Zero);
        }

        public int Distance(IntSpan s)
        {
            using var _held = MEOSHold.Of(this, s);

            return Meos.DistanceIntspansetIntspan(this.Ptr, s?.Ptr ?? IntPtr.Zero);
        }

        public int Distance(IntSpanSet ss2)
        {
            using var _held = MEOSHold.Of(this, ss2);

            return Meos.DistanceIntspansetIntspanset(this.Ptr, ss2?.Ptr ?? IntPtr.Zero);
        }

        public int Distance(int i)
        {
            using var _held = MEOSHold.Of(this);

            return Meos.DistanceSpansetInt(this.Ptr, i);
        }

        public SpanSet? Intersection(int i)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapSpanSet(Meos.IntersectionSpansetInt(this.Ptr, i));
        }

        public SpanSet? Intersection(IntSet set)
        {
            using var _held = MEOSHold.Of(this, set);

            return MEOSFactory.WrapSpanSet(Meos.IntersectionSpansetSet(this.Ptr, set?.Ptr ?? IntPtr.Zero));
        }

        public SpanSet? Intersection(IntSpan s)
        {
            using var _held = MEOSHold.Of(this, s);

            return MEOSFactory.WrapSpanSet(Meos.IntersectionSpansetSpan(this.Ptr, s?.Ptr ?? IntPtr.Zero));
        }

        public SpanSet? Intersection(IntSpanSet ss2)
        {
            using var _held = MEOSHold.Of(this, ss2);

            return MEOSFactory.WrapSpanSet(Meos.IntersectionSpansetSpanset(this.Ptr, ss2?.Ptr ?? IntPtr.Zero));
        }

        public bool Left(int i)
        {
            using var _held = MEOSHold.Of(this);

            return Meos.LeftSpansetInt(this.Ptr, i);
        }

        public bool Left(IntSpan s)
        {
            using var _held = MEOSHold.Of(this, s);

            return Meos.LeftSpansetSpan(this.Ptr, s?.Ptr ?? IntPtr.Zero);
        }

        public bool Left(IntSpanSet ss2)
        {
            using var _held = MEOSHold.Of(this, ss2);

            return Meos.LeftSpansetSpanset(this.Ptr, ss2?.Ptr ?? IntPtr.Zero);
        }

        public int Lower()
        {
            using var _held = MEOSHold.Of(this);

            return Meos.IntspansetLower(this.Ptr);
        }

        public SpanSet? Minus(int i)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapSpanSet(Meos.MinusSpansetInt(this.Ptr, i));
        }

        public SpanSet? Minus(IntSet set)
        {
            using var _held = MEOSHold.Of(this, set);

            return MEOSFactory.WrapSpanSet(Meos.MinusSpansetSet(this.Ptr, set?.Ptr ?? IntPtr.Zero));
        }

        public SpanSet? Minus(IntSpan s)
        {
            using var _held = MEOSHold.Of(this, s);

            return MEOSFactory.WrapSpanSet(Meos.MinusSpansetSpan(this.Ptr, s?.Ptr ?? IntPtr.Zero));
        }

        public SpanSet? Minus(IntSpanSet ss2)
        {
            using var _held = MEOSHold.Of(this, ss2);

            return MEOSFactory.WrapSpanSet(Meos.MinusSpansetSpanset(this.Ptr, ss2?.Ptr ?? IntPtr.Zero));
        }

        public bool Overlaps(IntSpan s)
        {
            using var _held = MEOSHold.Of(this, s);

            return Meos.OverlapsSpansetSpan(this.Ptr, s?.Ptr ?? IntPtr.Zero);
        }

        public bool Overlaps(IntSpanSet ss2)
        {
            using var _held = MEOSHold.Of(this, ss2);

            return Meos.OverlapsSpansetSpanset(this.Ptr, ss2?.Ptr ?? IntPtr.Zero);
        }

        public bool Overleft(int i)
        {
            using var _held = MEOSHold.Of(this);

            return Meos.OverleftSpansetInt(this.Ptr, i);
        }

        public bool Overleft(IntSpan s)
        {
            using var _held = MEOSHold.Of(this, s);

            return Meos.OverleftSpansetSpan(this.Ptr, s?.Ptr ?? IntPtr.Zero);
        }

        public bool Overleft(IntSpanSet ss2)
        {
            using var _held = MEOSHold.Of(this, ss2);

            return Meos.OverleftSpansetSpanset(this.Ptr, ss2?.Ptr ?? IntPtr.Zero);
        }

        public bool Overright(int i)
        {
            using var _held = MEOSHold.Of(this);

            return Meos.OverrightSpansetInt(this.Ptr, i);
        }

        public bool Overright(IntSpan s)
        {
            using var _held = MEOSHold.Of(this, s);

            return Meos.OverrightSpansetSpan(this.Ptr, s?.Ptr ?? IntPtr.Zero);
        }

        public bool Overright(IntSpanSet ss2)
        {
            using var _held = MEOSHold.Of(this, ss2);

            return Meos.OverrightSpansetSpanset(this.Ptr, ss2?.Ptr ?? IntPtr.Zero);
        }

        public bool Right(int i)
        {
            using var _held = MEOSHold.Of(this);

            return Meos.RightSpansetInt(this.Ptr, i);
        }

        public bool Right(IntSpan s)
        {
            using var _held = MEOSHold.Of(this, s);

            return Meos.RightSpansetSpan(this.Ptr, s?.Ptr ?? IntPtr.Zero);
        }

        public bool Right(IntSpanSet ss2)
        {
            using var _held = MEOSHold.Of(this, ss2);

            return Meos.RightSpansetSpanset(this.Ptr, ss2?.Ptr ?? IntPtr.Zero);
        }

        public SpanSet? Scale(int width)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapSpanSet(Meos.IntspansetScale(this.Ptr, width));
        }

        public SpanSet? Shift(int shift)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapSpanSet(Meos.IntspansetShift(this.Ptr, shift));
        }

        public SpanSet? ShiftScale(int shift, int width)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapSpanSet(Meos.IntspansetShiftScale(this.Ptr, shift, width));
        }

        public SpanSet? ToFloatspanset()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapSpanSet(Meos.IntspansetToFloatspanset(this.Ptr));
        }

        public SpanSet? Union(int i)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapSpanSet(Meos.UnionSpansetInt(this.Ptr, i));
        }

        public SpanSet? Union(IntSet set)
        {
            using var _held = MEOSHold.Of(this, set);

            return MEOSFactory.WrapSpanSet(Meos.UnionSpansetSet(this.Ptr, set?.Ptr ?? IntPtr.Zero));
        }

        public SpanSet? Union(IntSpan s)
        {
            using var _held = MEOSHold.Of(this, s);

            return MEOSFactory.WrapSpanSet(Meos.UnionSpansetSpan(this.Ptr, s?.Ptr ?? IntPtr.Zero));
        }

        public SpanSet? Union(IntSpanSet ss2)
        {
            using var _held = MEOSHold.Of(this, ss2);

            return MEOSFactory.WrapSpanSet(Meos.UnionSpansetSpanset(this.Ptr, ss2?.Ptr ?? IntPtr.Zero));
        }

        public int Upper()
        {
            using var _held = MEOSHold.Of(this);

            return Meos.IntspansetUpper(this.Ptr);
        }

        public int Width(bool boundspan)
        {
            using var _held = MEOSHold.Of(this);

            return Meos.IntspansetWidth(this.Ptr, boundspan);
        }

        public static IntSpanSet? FromInt(int i)
            => (IntSpanSet?) MEOSFactory.WrapSpanSet(Meos.IntToSpanset(i));

        public static IntSpanSet? FromText(string str)
            => (IntSpanSet?) MEOSFactory.WrapSpanSet(Meos.IntspansetIn(str));

        public static IntSpanSet? Minus(int i, SpanSet ss)
        {
            using var _held = MEOSHold.Of(ss);

            return (IntSpanSet?) MEOSFactory.WrapSpanSet(Meos.MinusIntSpanset(i, ss?.Ptr ?? IntPtr.Zero));
        }

        public static bool Overleft(int i, SpanSet ss)
        {
            using var _held = MEOSHold.Of(ss);

            return Meos.OverleftIntSpanset(i, ss?.Ptr ?? IntPtr.Zero);
        }

        public static bool Overright(int i, SpanSet ss)
        {
            using var _held = MEOSHold.Of(ss);

            return Meos.OverrightIntSpanset(i, ss?.Ptr ?? IntPtr.Zero);
        }

    }
}
