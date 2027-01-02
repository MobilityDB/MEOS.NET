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
    /// <summary>The IntSpan class of the MEOS object model.</summary>
    [System.CodeDom.Compiler.GeneratedCode("MEOS.NET.ObjectGen", "0.1.0")]
    public class IntSpan : Span
    {
        /// <summary>The value at <paramref name="ptr"/>, owned by
        /// <paramref name="owner"/>, or by a new owner releasing it with
        /// <c>meos_free</c> where none is given.</summary>
        internal IntSpan(IntPtr ptr, MEOSHandle? owner = null)
            : base(ptr, owner ?? new MEOSHandle(ptr, static p => Meos.MeosFree(p))) { }

        public bool Adjacent(int i)
        {
            using var _held = MEOSHold.Of(this);

            return Meos.AdjacentSpanInt(this.Ptr, i);
        }

        public bool Adjacent(TBox bbox)
        {
            using var _held = MEOSHold.Of(this, bbox);

            return Meos.AdjacentNumspanTbox(this.Ptr, bbox?.Ptr ?? IntPtr.Zero);
        }

        public bool Adjacent(TInt temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AdjacentNumspanTnumber(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Adjacent(IntSpan s2)
        {
            using var _held = MEOSHold.Of(this, s2);

            return Meos.AdjacentSpanSpan(this.Ptr, s2?.Ptr ?? IntPtr.Zero);
        }

        public bool Adjacent(IntSpanSet ss)
        {
            using var _held = MEOSHold.Of(this, ss);

            return Meos.AdjacentSpanSpanset(this.Ptr, ss?.Ptr ?? IntPtr.Zero);
        }

        public Span?[] Bins(int vsize, int vorigin, bool border_inc)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapSpanBlock(Meos.IntspanBins(this.Ptr, vsize, vorigin, border_inc));
        }

        public bool Contained(TBox bbox)
        {
            using var _held = MEOSHold.Of(this, bbox);

            return Meos.ContainedNumspanTbox(this.Ptr, bbox?.Ptr ?? IntPtr.Zero);
        }

        public bool Contained(TInt temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.ContainedNumspanTnumber(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Contained(IntSpan s2)
        {
            using var _held = MEOSHold.Of(this, s2);

            return Meos.ContainedSpanSpan(this.Ptr, s2?.Ptr ?? IntPtr.Zero);
        }

        public bool Contained(IntSpanSet ss)
        {
            using var _held = MEOSHold.Of(this, ss);

            return Meos.ContainedSpanSpanset(this.Ptr, ss?.Ptr ?? IntPtr.Zero);
        }

        public bool Contains(int i)
        {
            using var _held = MEOSHold.Of(this);

            return Meos.ContainsSpanInt(this.Ptr, i);
        }

        public bool Contains(TBox bbox)
        {
            using var _held = MEOSHold.Of(this, bbox);

            return Meos.ContainsNumspanTbox(this.Ptr, bbox?.Ptr ?? IntPtr.Zero);
        }

        public bool Contains(TInt temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.ContainsNumspanTnumber(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Contains(IntSpan s2)
        {
            using var _held = MEOSHold.Of(this, s2);

            return Meos.ContainsSpanSpan(this.Ptr, s2?.Ptr ?? IntPtr.Zero);
        }

        public bool Contains(IntSpanSet ss)
        {
            using var _held = MEOSHold.Of(this, ss);

            return Meos.ContainsSpanSpanset(this.Ptr, ss?.Ptr ?? IntPtr.Zero);
        }

        public int Distance(IntSpan s2)
        {
            using var _held = MEOSHold.Of(this, s2);

            return Meos.DistanceIntspanIntspan(this.Ptr, s2?.Ptr ?? IntPtr.Zero);
        }

        public int Distance(int i)
        {
            using var _held = MEOSHold.Of(this);

            return Meos.DistanceSpanInt(this.Ptr, i);
        }

        public Span? Expand(int value)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapSpan(Meos.IntspanExpand(this.Ptr, value));
        }

        public Span? Intersection(int i)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapSpan(Meos.IntersectionSpanInt(this.Ptr, i));
        }

        public SpanSet? Intersection(IntSet set)
        {
            using var _held = MEOSHold.Of(this, set);

            return MEOSFactory.WrapSpanSet(Meos.IntersectionSpanSet(this.Ptr, set?.Ptr ?? IntPtr.Zero));
        }

        public Span? Intersection(IntSpan s2)
        {
            using var _held = MEOSHold.Of(this, s2);

            return MEOSFactory.WrapSpan(Meos.IntersectionSpanSpan(this.Ptr, s2?.Ptr ?? IntPtr.Zero));
        }

        public SpanSet? Intersection(IntSpanSet ss)
        {
            using var _held = MEOSHold.Of(this, ss);

            return MEOSFactory.WrapSpanSet(Meos.IntersectionSpanSpanset(this.Ptr, ss?.Ptr ?? IntPtr.Zero));
        }

        public bool Left(int i)
        {
            using var _held = MEOSHold.Of(this);

            return Meos.LeftSpanInt(this.Ptr, i);
        }

        public bool Left(TBox bbox)
        {
            using var _held = MEOSHold.Of(this, bbox);

            return Meos.LeftNumspanTbox(this.Ptr, bbox?.Ptr ?? IntPtr.Zero);
        }

        public bool Left(TInt temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.LeftNumspanTnumber(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Left(IntSpan s2)
        {
            using var _held = MEOSHold.Of(this, s2);

            return Meos.LeftSpanSpan(this.Ptr, s2?.Ptr ?? IntPtr.Zero);
        }

        public bool Left(IntSpanSet ss)
        {
            using var _held = MEOSHold.Of(this, ss);

            return Meos.LeftSpanSpanset(this.Ptr, ss?.Ptr ?? IntPtr.Zero);
        }

        public int Lower()
        {
            using var _held = MEOSHold.Of(this);

            return Meos.IntspanLower(this.Ptr);
        }

        public SpanSet? Minus(int i)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapSpanSet(Meos.MinusSpanInt(this.Ptr, i));
        }

        public SpanSet? Minus(IntSet set)
        {
            using var _held = MEOSHold.Of(this, set);

            return MEOSFactory.WrapSpanSet(Meos.MinusSpanSet(this.Ptr, set?.Ptr ?? IntPtr.Zero));
        }

        public SpanSet? Minus(IntSpan s2)
        {
            using var _held = MEOSHold.Of(this, s2);

            return MEOSFactory.WrapSpanSet(Meos.MinusSpanSpan(this.Ptr, s2?.Ptr ?? IntPtr.Zero));
        }

        public SpanSet? Minus(IntSpanSet ss)
        {
            using var _held = MEOSHold.Of(this, ss);

            return MEOSFactory.WrapSpanSet(Meos.MinusSpanSpanset(this.Ptr, ss?.Ptr ?? IntPtr.Zero));
        }

        public int Nad(TBox bbox)
        {
            using var _held = MEOSHold.Of(this, bbox);

            return Meos.NadIntspanTbox(this.Ptr, bbox?.Ptr ?? IntPtr.Zero);
        }

        public bool Overlaps(TBox bbox)
        {
            using var _held = MEOSHold.Of(this, bbox);

            return Meos.OverlapsNumspanTbox(this.Ptr, bbox?.Ptr ?? IntPtr.Zero);
        }

        public bool Overlaps(TInt temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.OverlapsNumspanTnumber(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Overlaps(IntSpan s2)
        {
            using var _held = MEOSHold.Of(this, s2);

            return Meos.OverlapsSpanSpan(this.Ptr, s2?.Ptr ?? IntPtr.Zero);
        }

        public bool Overlaps(IntSpanSet ss)
        {
            using var _held = MEOSHold.Of(this, ss);

            return Meos.OverlapsSpanSpanset(this.Ptr, ss?.Ptr ?? IntPtr.Zero);
        }

        public bool Overleft(int i)
        {
            using var _held = MEOSHold.Of(this);

            return Meos.OverleftSpanInt(this.Ptr, i);
        }

        public bool Overleft(TBox bbox)
        {
            using var _held = MEOSHold.Of(this, bbox);

            return Meos.OverleftNumspanTbox(this.Ptr, bbox?.Ptr ?? IntPtr.Zero);
        }

        public bool Overleft(TInt temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.OverleftNumspanTnumber(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Overleft(IntSpan s2)
        {
            using var _held = MEOSHold.Of(this, s2);

            return Meos.OverleftSpanSpan(this.Ptr, s2?.Ptr ?? IntPtr.Zero);
        }

        public bool Overleft(IntSpanSet ss)
        {
            using var _held = MEOSHold.Of(this, ss);

            return Meos.OverleftSpanSpanset(this.Ptr, ss?.Ptr ?? IntPtr.Zero);
        }

        public bool Overright(int i)
        {
            using var _held = MEOSHold.Of(this);

            return Meos.OverrightSpanInt(this.Ptr, i);
        }

        public bool Overright(TBox bbox)
        {
            using var _held = MEOSHold.Of(this, bbox);

            return Meos.OverrightNumspanTbox(this.Ptr, bbox?.Ptr ?? IntPtr.Zero);
        }

        public bool Overright(TInt temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.OverrightNumspanTnumber(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Overright(IntSpan s2)
        {
            using var _held = MEOSHold.Of(this, s2);

            return Meos.OverrightSpanSpan(this.Ptr, s2?.Ptr ?? IntPtr.Zero);
        }

        public bool Overright(IntSpanSet ss)
        {
            using var _held = MEOSHold.Of(this, ss);

            return Meos.OverrightSpanSpanset(this.Ptr, ss?.Ptr ?? IntPtr.Zero);
        }

        public bool Right(int i)
        {
            using var _held = MEOSHold.Of(this);

            return Meos.RightSpanInt(this.Ptr, i);
        }

        public bool Right(TBox bbox)
        {
            using var _held = MEOSHold.Of(this, bbox);

            return Meos.RightNumspanTbox(this.Ptr, bbox?.Ptr ?? IntPtr.Zero);
        }

        public bool Right(TInt temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.RightNumspanTnumber(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Right(IntSpan s2)
        {
            using var _held = MEOSHold.Of(this, s2);

            return Meos.RightSpanSpan(this.Ptr, s2?.Ptr ?? IntPtr.Zero);
        }

        public bool Right(IntSpanSet ss)
        {
            using var _held = MEOSHold.Of(this, ss);

            return Meos.RightSpanSpanset(this.Ptr, ss?.Ptr ?? IntPtr.Zero);
        }

        public bool Same(TBox bbox)
        {
            using var _held = MEOSHold.Of(this, bbox);

            return Meos.SameNumspanTbox(this.Ptr, bbox?.Ptr ?? IntPtr.Zero);
        }

        public bool Same(TInt temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.SameNumspanTnumber(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public Span? Scale(int width)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapSpan(Meos.IntspanScale(this.Ptr, width));
        }

        public Span? Shift(int shift)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapSpan(Meos.IntspanShift(this.Ptr, shift));
        }

        public Span? ShiftScale(int shift, int width)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapSpan(Meos.IntspanShiftScale(this.Ptr, shift, width));
        }

        public Span? ToBigintspan()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapSpan(Meos.IntspanToBigintspan(this.Ptr));
        }

        public Span? ToFloatspan()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapSpan(Meos.IntspanToFloatspan(this.Ptr));
        }

        public SpanSet? Union(int i)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapSpanSet(Meos.UnionSpanInt(this.Ptr, i));
        }

        public SpanSet? Union(IntSet set)
        {
            using var _held = MEOSHold.Of(this, set);

            return MEOSFactory.WrapSpanSet(Meos.UnionSpanSet(this.Ptr, set?.Ptr ?? IntPtr.Zero));
        }

        public SpanSet? Union(IntSpan s2)
        {
            using var _held = MEOSHold.Of(this, s2);

            return MEOSFactory.WrapSpanSet(Meos.UnionSpanSpan(this.Ptr, s2?.Ptr ?? IntPtr.Zero));
        }

        public SpanSet? Union(IntSpanSet ss)
        {
            using var _held = MEOSHold.Of(this, ss);

            return MEOSFactory.WrapSpanSet(Meos.UnionSpanSpanset(this.Ptr, ss?.Ptr ?? IntPtr.Zero));
        }

        public int Upper()
        {
            using var _held = MEOSHold.Of(this);

            return Meos.IntspanUpper(this.Ptr);
        }

        public int Width()
        {
            using var _held = MEOSHold.Of(this);

            return Meos.IntspanWidth(this.Ptr);
        }

        public static IntSpan? FromInt(int i)
            => (IntSpan?) MEOSFactory.WrapSpan(Meos.IntToSpan(i));

        public static IntSpan? FromText(string str)
            => (IntSpan?) MEOSFactory.WrapSpan(Meos.IntspanIn(str));

        public static IntSpan? GetBin(int value, int vsize, int vorigin)
            => (IntSpan?) MEOSFactory.WrapSpan(Meos.IntspanGetBin(value, vsize, vorigin));

        public static IntSpan? Make(int lower, int upper, bool lower_inc, bool upper_inc)
            => (IntSpan?) MEOSFactory.WrapSpan(Meos.IntspanMake(lower, upper, lower_inc, upper_inc));

        public static SpanSet? Minus(int i, Span s)
        {
            using var _held = MEOSHold.Of(s);

            return MEOSFactory.WrapSpanSet(Meos.MinusIntSpan(i, s?.Ptr ?? IntPtr.Zero));
        }

        public static bool Overleft(int i, Span s)
        {
            using var _held = MEOSHold.Of(s);

            return Meos.OverleftIntSpan(i, s?.Ptr ?? IntPtr.Zero);
        }

        public static bool Overright(int i, Span s)
        {
            using var _held = MEOSHold.Of(s);

            return Meos.OverrightIntSpan(i, s?.Ptr ?? IntPtr.Zero);
        }

    }
}
