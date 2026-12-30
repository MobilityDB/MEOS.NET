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
    /// <summary>The BigIntSpanSet class of the MEOS object model.</summary>
    [System.CodeDom.Compiler.GeneratedCode("MEOS.NET.ObjectGen", "0.1.0")]
    public class BigIntSpanSet : SpanSet
    {
        /// <summary>The value at <paramref name="ptr"/>, owned by
        /// <paramref name="owner"/>, or by a new owner releasing it with
        /// <c>meos_free</c> where none is given.</summary>
        internal BigIntSpanSet(IntPtr ptr, MEOSHandle? owner = null)
            : base(ptr, owner ?? new MEOSHandle(ptr, static p => Meos.MeosFree(p))) { }

        public bool Adjacent(long i)
        {
            using var _held = MEOSHold.Of(this);

            return Meos.AdjacentSpansetBigint(this.Ptr, i);
        }

        public bool Adjacent(BigIntSpan s)
        {
            using var _held = MEOSHold.Of(this, s);

            return Meos.AdjacentSpansetSpan(this.Ptr, s?.Ptr ?? IntPtr.Zero);
        }

        public bool Adjacent(BigIntSpanSet ss2)
        {
            using var _held = MEOSHold.Of(this, ss2);

            return Meos.AdjacentSpansetSpanset(this.Ptr, ss2?.Ptr ?? IntPtr.Zero);
        }

        public Span?[] Bins(long vsize, long vorigin, bool border_inc)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapSpanBlock(Meos.BigintspansetBins(this.Ptr, vsize, vorigin, border_inc));
        }

        public bool Contained(BigIntSpan s)
        {
            using var _held = MEOSHold.Of(this, s);

            return Meos.ContainedSpansetSpan(this.Ptr, s?.Ptr ?? IntPtr.Zero);
        }

        public bool Contained(BigIntSpanSet ss2)
        {
            using var _held = MEOSHold.Of(this, ss2);

            return Meos.ContainedSpansetSpanset(this.Ptr, ss2?.Ptr ?? IntPtr.Zero);
        }

        public bool Contains(long i)
        {
            using var _held = MEOSHold.Of(this);

            return Meos.ContainsSpansetBigint(this.Ptr, i);
        }

        public bool Contains(BigIntSpan s)
        {
            using var _held = MEOSHold.Of(this, s);

            return Meos.ContainsSpansetSpan(this.Ptr, s?.Ptr ?? IntPtr.Zero);
        }

        public bool Contains(BigIntSpanSet ss2)
        {
            using var _held = MEOSHold.Of(this, ss2);

            return Meos.ContainsSpansetSpanset(this.Ptr, ss2?.Ptr ?? IntPtr.Zero);
        }

        public long Distance(BigIntSpan s)
        {
            using var _held = MEOSHold.Of(this, s);

            return Meos.DistanceBigintspansetBigintspan(this.Ptr, s?.Ptr ?? IntPtr.Zero);
        }

        public long Distance(BigIntSpanSet ss2)
        {
            using var _held = MEOSHold.Of(this, ss2);

            return Meos.DistanceBigintspansetBigintspanset(this.Ptr, ss2?.Ptr ?? IntPtr.Zero);
        }

        public long Distance(long i)
        {
            using var _held = MEOSHold.Of(this);

            return Meos.DistanceSpansetBigint(this.Ptr, i);
        }

        public SpanSet? Intersection(long i)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapSpanSet(Meos.IntersectionSpansetBigint(this.Ptr, i));
        }

        public SpanSet? Intersection(BigIntSet set)
        {
            using var _held = MEOSHold.Of(this, set);

            return MEOSFactory.WrapSpanSet(Meos.IntersectionSpansetSet(this.Ptr, set?.Ptr ?? IntPtr.Zero));
        }

        public SpanSet? Intersection(BigIntSpan s)
        {
            using var _held = MEOSHold.Of(this, s);

            return MEOSFactory.WrapSpanSet(Meos.IntersectionSpansetSpan(this.Ptr, s?.Ptr ?? IntPtr.Zero));
        }

        public SpanSet? Intersection(BigIntSpanSet ss2)
        {
            using var _held = MEOSHold.Of(this, ss2);

            return MEOSFactory.WrapSpanSet(Meos.IntersectionSpansetSpanset(this.Ptr, ss2?.Ptr ?? IntPtr.Zero));
        }

        public bool Left(long i)
        {
            using var _held = MEOSHold.Of(this);

            return Meos.LeftSpansetBigint(this.Ptr, i);
        }

        public bool Left(BigIntSpan s)
        {
            using var _held = MEOSHold.Of(this, s);

            return Meos.LeftSpansetSpan(this.Ptr, s?.Ptr ?? IntPtr.Zero);
        }

        public bool Left(BigIntSpanSet ss2)
        {
            using var _held = MEOSHold.Of(this, ss2);

            return Meos.LeftSpansetSpanset(this.Ptr, ss2?.Ptr ?? IntPtr.Zero);
        }

        public long Lower()
        {
            using var _held = MEOSHold.Of(this);

            return Meos.BigintspansetLower(this.Ptr);
        }

        public SpanSet? Minus(long i)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapSpanSet(Meos.MinusSpansetBigint(this.Ptr, i));
        }

        public SpanSet? Minus(BigIntSet set)
        {
            using var _held = MEOSHold.Of(this, set);

            return MEOSFactory.WrapSpanSet(Meos.MinusSpansetSet(this.Ptr, set?.Ptr ?? IntPtr.Zero));
        }

        public SpanSet? Minus(BigIntSpan s)
        {
            using var _held = MEOSHold.Of(this, s);

            return MEOSFactory.WrapSpanSet(Meos.MinusSpansetSpan(this.Ptr, s?.Ptr ?? IntPtr.Zero));
        }

        public SpanSet? Minus(BigIntSpanSet ss2)
        {
            using var _held = MEOSHold.Of(this, ss2);

            return MEOSFactory.WrapSpanSet(Meos.MinusSpansetSpanset(this.Ptr, ss2?.Ptr ?? IntPtr.Zero));
        }

        public bool Overlaps(BigIntSpan s)
        {
            using var _held = MEOSHold.Of(this, s);

            return Meos.OverlapsSpansetSpan(this.Ptr, s?.Ptr ?? IntPtr.Zero);
        }

        public bool Overlaps(BigIntSpanSet ss2)
        {
            using var _held = MEOSHold.Of(this, ss2);

            return Meos.OverlapsSpansetSpanset(this.Ptr, ss2?.Ptr ?? IntPtr.Zero);
        }

        public bool Overleft(long i)
        {
            using var _held = MEOSHold.Of(this);

            return Meos.OverleftSpansetBigint(this.Ptr, i);
        }

        public bool Overleft(BigIntSpan s)
        {
            using var _held = MEOSHold.Of(this, s);

            return Meos.OverleftSpansetSpan(this.Ptr, s?.Ptr ?? IntPtr.Zero);
        }

        public bool Overleft(BigIntSpanSet ss2)
        {
            using var _held = MEOSHold.Of(this, ss2);

            return Meos.OverleftSpansetSpanset(this.Ptr, ss2?.Ptr ?? IntPtr.Zero);
        }

        public bool Overright(long i)
        {
            using var _held = MEOSHold.Of(this);

            return Meos.OverrightSpansetBigint(this.Ptr, i);
        }

        public bool Overright(BigIntSpan s)
        {
            using var _held = MEOSHold.Of(this, s);

            return Meos.OverrightSpansetSpan(this.Ptr, s?.Ptr ?? IntPtr.Zero);
        }

        public bool Overright(BigIntSpanSet ss2)
        {
            using var _held = MEOSHold.Of(this, ss2);

            return Meos.OverrightSpansetSpanset(this.Ptr, ss2?.Ptr ?? IntPtr.Zero);
        }

        public bool Right(long i)
        {
            using var _held = MEOSHold.Of(this);

            return Meos.RightSpansetBigint(this.Ptr, i);
        }

        public bool Right(BigIntSpan s)
        {
            using var _held = MEOSHold.Of(this, s);

            return Meos.RightSpansetSpan(this.Ptr, s?.Ptr ?? IntPtr.Zero);
        }

        public bool Right(BigIntSpanSet ss2)
        {
            using var _held = MEOSHold.Of(this, ss2);

            return Meos.RightSpansetSpanset(this.Ptr, ss2?.Ptr ?? IntPtr.Zero);
        }

        public SpanSet? Scale(long width)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapSpanSet(Meos.BigintspansetScale(this.Ptr, width));
        }

        public SpanSet? Shift(long shift)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapSpanSet(Meos.BigintspansetShift(this.Ptr, shift));
        }

        public SpanSet? ShiftScale(long shift, long width)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapSpanSet(Meos.BigintspansetShiftScale(this.Ptr, shift, width));
        }

        public SpanSet? Union(long i)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapSpanSet(Meos.UnionSpansetBigint(this.Ptr, i));
        }

        public SpanSet? Union(BigIntSet set)
        {
            using var _held = MEOSHold.Of(this, set);

            return MEOSFactory.WrapSpanSet(Meos.UnionSpansetSet(this.Ptr, set?.Ptr ?? IntPtr.Zero));
        }

        public SpanSet? Union(BigIntSpan s)
        {
            using var _held = MEOSHold.Of(this, s);

            return MEOSFactory.WrapSpanSet(Meos.UnionSpansetSpan(this.Ptr, s?.Ptr ?? IntPtr.Zero));
        }

        public SpanSet? Union(BigIntSpanSet ss2)
        {
            using var _held = MEOSHold.Of(this, ss2);

            return MEOSFactory.WrapSpanSet(Meos.UnionSpansetSpanset(this.Ptr, ss2?.Ptr ?? IntPtr.Zero));
        }

        public long Upper()
        {
            using var _held = MEOSHold.Of(this);

            return Meos.BigintspansetUpper(this.Ptr);
        }

        public long Width(bool boundspan)
        {
            using var _held = MEOSHold.Of(this);

            return Meos.BigintspansetWidth(this.Ptr, boundspan);
        }

        public static BigIntSpanSet? FromBigint(long i)
            => (BigIntSpanSet?) MEOSFactory.WrapSpanSet(Meos.BigintToSpanset(i));

        public static BigIntSpanSet? FromText(string str)
            => (BigIntSpanSet?) MEOSFactory.WrapSpanSet(Meos.BigintspansetIn(str));

        public static BigIntSpanSet? Minus(long i, SpanSet ss)
        {
            using var _held = MEOSHold.Of(ss);

            return (BigIntSpanSet?) MEOSFactory.WrapSpanSet(Meos.MinusBigintSpanset(i, ss?.Ptr ?? IntPtr.Zero));
        }

        public static bool Overleft(long i, SpanSet ss)
        {
            using var _held = MEOSHold.Of(ss);

            return Meos.OverleftBigintSpanset(i, ss?.Ptr ?? IntPtr.Zero);
        }

        public static bool Overright(long i, SpanSet ss)
        {
            using var _held = MEOSHold.Of(ss);

            return Meos.OverrightBigintSpanset(i, ss?.Ptr ?? IntPtr.Zero);
        }

    }
}
