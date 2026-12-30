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
    /// <summary>The DateSpan class of the MEOS object model.</summary>
    [System.CodeDom.Compiler.GeneratedCode("MEOS.NET.ObjectGen", "0.1.0")]
    public class DateSpan : Span
    {
        /// <summary>The value at <paramref name="ptr"/>, owned by
        /// <paramref name="owner"/>, or by a new owner releasing it with
        /// <c>meos_free</c> where none is given.</summary>
        internal DateSpan(IntPtr ptr, MEOSHandle? owner = null)
            : base(ptr, owner ?? new MEOSHandle(ptr, static p => Meos.MeosFree(p))) { }

        public bool Adjacent(DateOnly d)
        {
            using var _held = MEOSHold.Of(this);

            return Meos.AdjacentSpanDate(this.Ptr, MEOSConvert.ToDateADT(d));
        }

        public bool Adjacent(DateSpan s2)
        {
            using var _held = MEOSHold.Of(this, s2);

            return Meos.AdjacentSpanSpan(this.Ptr, s2?.Ptr ?? IntPtr.Zero);
        }

        public bool Adjacent(DateSpanSet ss)
        {
            using var _held = MEOSHold.Of(this, ss);

            return Meos.AdjacentSpanSpanset(this.Ptr, ss?.Ptr ?? IntPtr.Zero);
        }

        public bool After(DateOnly d)
        {
            using var _held = MEOSHold.Of(this);

            return Meos.AfterSpanDate(this.Ptr, MEOSConvert.ToDateADT(d));
        }

        public bool After(DateSpan s2)
        {
            using var _held = MEOSHold.Of(this, s2);

            return Meos.RightSpanSpan(this.Ptr, s2?.Ptr ?? IntPtr.Zero);
        }

        public bool After(DateSpanSet ss)
        {
            using var _held = MEOSHold.Of(this, ss);

            return Meos.RightSpanSpanset(this.Ptr, ss?.Ptr ?? IntPtr.Zero);
        }

        public bool Before(DateOnly d)
        {
            using var _held = MEOSHold.Of(this);

            return Meos.BeforeSpanDate(this.Ptr, MEOSConvert.ToDateADT(d));
        }

        public bool Before(DateSpan s2)
        {
            using var _held = MEOSHold.Of(this, s2);

            return Meos.LeftSpanSpan(this.Ptr, s2?.Ptr ?? IntPtr.Zero);
        }

        public bool Before(DateSpanSet ss)
        {
            using var _held = MEOSHold.Of(this, ss);

            return Meos.LeftSpanSpanset(this.Ptr, ss?.Ptr ?? IntPtr.Zero);
        }

        public Span?[] Bins(Interval duration, DateOnly torigin, bool border_inc)
        {
            using var _held = MEOSHold.Of(this);

            IntPtr _duration = Marshal.AllocHGlobal(Marshal.SizeOf<Interval>());
            try
            {
                Marshal.StructureToPtr(duration, _duration, false);
                return MEOSFactory.WrapSpanBlock(Meos.DatespanBins(this.Ptr, _duration, MEOSConvert.ToDateADT(torigin), border_inc));
            }
            finally
            {
                Marshal.FreeHGlobal(_duration);
            }
        }

        public bool Contained(DateSpan s2)
        {
            using var _held = MEOSHold.Of(this, s2);

            return Meos.ContainedSpanSpan(this.Ptr, s2?.Ptr ?? IntPtr.Zero);
        }

        public bool Contained(DateSpanSet ss)
        {
            using var _held = MEOSHold.Of(this, ss);

            return Meos.ContainedSpanSpanset(this.Ptr, ss?.Ptr ?? IntPtr.Zero);
        }

        public bool Contains(DateOnly d)
        {
            using var _held = MEOSHold.Of(this);

            return Meos.ContainsSpanDate(this.Ptr, MEOSConvert.ToDateADT(d));
        }

        public bool Contains(DateSpan s2)
        {
            using var _held = MEOSHold.Of(this, s2);

            return Meos.ContainsSpanSpan(this.Ptr, s2?.Ptr ?? IntPtr.Zero);
        }

        public bool Contains(DateSpanSet ss)
        {
            using var _held = MEOSHold.Of(this, ss);

            return Meos.ContainsSpanSpanset(this.Ptr, ss?.Ptr ?? IntPtr.Zero);
        }

        public int Distance(DateSpan s2)
        {
            using var _held = MEOSHold.Of(this, s2);

            return Meos.DistanceDatespanDatespan(this.Ptr, s2?.Ptr ?? IntPtr.Zero);
        }

        public int Distance(DateOnly d)
        {
            using var _held = MEOSHold.Of(this);

            return Meos.DistanceSpanDate(this.Ptr, MEOSConvert.ToDateADT(d));
        }

        public Interval? Duration()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSConvert.ToStruct<Interval>(Meos.DatespanDuration(this.Ptr));
        }

        public Span? Intersection(DateOnly d)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapSpan(Meos.IntersectionSpanDate(this.Ptr, MEOSConvert.ToDateADT(d)));
        }

        public SpanSet? Intersection(DateSet set)
        {
            using var _held = MEOSHold.Of(this, set);

            return MEOSFactory.WrapSpanSet(Meos.IntersectionSpanSet(this.Ptr, set?.Ptr ?? IntPtr.Zero));
        }

        public Span? Intersection(DateSpan s2)
        {
            using var _held = MEOSHold.Of(this, s2);

            return MEOSFactory.WrapSpan(Meos.IntersectionSpanSpan(this.Ptr, s2?.Ptr ?? IntPtr.Zero));
        }

        public SpanSet? Intersection(DateSpanSet ss)
        {
            using var _held = MEOSHold.Of(this, ss);

            return MEOSFactory.WrapSpanSet(Meos.IntersectionSpanSpanset(this.Ptr, ss?.Ptr ?? IntPtr.Zero));
        }

        public bool Left(DateSpan s2)
        {
            using var _held = MEOSHold.Of(this, s2);

            return Meos.LeftSpanSpan(this.Ptr, s2?.Ptr ?? IntPtr.Zero);
        }

        public bool Left(DateSpanSet ss)
        {
            using var _held = MEOSHold.Of(this, ss);

            return Meos.LeftSpanSpanset(this.Ptr, ss?.Ptr ?? IntPtr.Zero);
        }

        public DateOnly Lower()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSConvert.ToDateOnly(Meos.DatespanLower(this.Ptr));
        }

        public SpanSet? Minus(DateOnly d)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapSpanSet(Meos.MinusSpanDate(this.Ptr, MEOSConvert.ToDateADT(d)));
        }

        public SpanSet? Minus(DateSet set)
        {
            using var _held = MEOSHold.Of(this, set);

            return MEOSFactory.WrapSpanSet(Meos.MinusSpanSet(this.Ptr, set?.Ptr ?? IntPtr.Zero));
        }

        public SpanSet? Minus(DateSpan s2)
        {
            using var _held = MEOSHold.Of(this, s2);

            return MEOSFactory.WrapSpanSet(Meos.MinusSpanSpan(this.Ptr, s2?.Ptr ?? IntPtr.Zero));
        }

        public SpanSet? Minus(DateSpanSet ss)
        {
            using var _held = MEOSHold.Of(this, ss);

            return MEOSFactory.WrapSpanSet(Meos.MinusSpanSpanset(this.Ptr, ss?.Ptr ?? IntPtr.Zero));
        }

        public bool Overafter(DateOnly d)
        {
            using var _held = MEOSHold.Of(this);

            return Meos.OverafterSpanDate(this.Ptr, MEOSConvert.ToDateADT(d));
        }

        public bool Overafter(DateSpan s2)
        {
            using var _held = MEOSHold.Of(this, s2);

            return Meos.OverrightSpanSpan(this.Ptr, s2?.Ptr ?? IntPtr.Zero);
        }

        public bool Overafter(DateSpanSet ss)
        {
            using var _held = MEOSHold.Of(this, ss);

            return Meos.OverrightSpanSpanset(this.Ptr, ss?.Ptr ?? IntPtr.Zero);
        }

        public bool Overbefore(DateOnly d)
        {
            using var _held = MEOSHold.Of(this);

            return Meos.OverbeforeSpanDate(this.Ptr, MEOSConvert.ToDateADT(d));
        }

        public bool Overbefore(DateSpan s2)
        {
            using var _held = MEOSHold.Of(this, s2);

            return Meos.OverleftSpanSpan(this.Ptr, s2?.Ptr ?? IntPtr.Zero);
        }

        public bool Overbefore(DateSpanSet ss)
        {
            using var _held = MEOSHold.Of(this, ss);

            return Meos.OverleftSpanSpanset(this.Ptr, ss?.Ptr ?? IntPtr.Zero);
        }

        public bool Overlaps(DateSpan s2)
        {
            using var _held = MEOSHold.Of(this, s2);

            return Meos.OverlapsSpanSpan(this.Ptr, s2?.Ptr ?? IntPtr.Zero);
        }

        public bool Overlaps(DateSpanSet ss)
        {
            using var _held = MEOSHold.Of(this, ss);

            return Meos.OverlapsSpanSpanset(this.Ptr, ss?.Ptr ?? IntPtr.Zero);
        }

        public bool Overleft(DateSpan s2)
        {
            using var _held = MEOSHold.Of(this, s2);

            return Meos.OverleftSpanSpan(this.Ptr, s2?.Ptr ?? IntPtr.Zero);
        }

        public bool Overleft(DateSpanSet ss)
        {
            using var _held = MEOSHold.Of(this, ss);

            return Meos.OverleftSpanSpanset(this.Ptr, ss?.Ptr ?? IntPtr.Zero);
        }

        public bool Overright(DateSpan s2)
        {
            using var _held = MEOSHold.Of(this, s2);

            return Meos.OverrightSpanSpan(this.Ptr, s2?.Ptr ?? IntPtr.Zero);
        }

        public bool Overright(DateSpanSet ss)
        {
            using var _held = MEOSHold.Of(this, ss);

            return Meos.OverrightSpanSpanset(this.Ptr, ss?.Ptr ?? IntPtr.Zero);
        }

        public bool Right(DateSpan s2)
        {
            using var _held = MEOSHold.Of(this, s2);

            return Meos.RightSpanSpan(this.Ptr, s2?.Ptr ?? IntPtr.Zero);
        }

        public bool Right(DateSpanSet ss)
        {
            using var _held = MEOSHold.Of(this, ss);

            return Meos.RightSpanSpanset(this.Ptr, ss?.Ptr ?? IntPtr.Zero);
        }

        public Span? Scale(int width)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapSpan(Meos.DatespanScale(this.Ptr, width));
        }

        public Span? Shift(int shift)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapSpan(Meos.DatespanShift(this.Ptr, shift));
        }

        public Span? ShiftScale(int shift, int width)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapSpan(Meos.DatespanShiftScale(this.Ptr, shift, width));
        }

        public Span? ToTstzspan()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapSpan(Meos.DatespanToTstzspan(this.Ptr));
        }

        public SpanSet? Union(DateOnly d)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapSpanSet(Meos.UnionSpanDate(this.Ptr, MEOSConvert.ToDateADT(d)));
        }

        public SpanSet? Union(DateSet set)
        {
            using var _held = MEOSHold.Of(this, set);

            return MEOSFactory.WrapSpanSet(Meos.UnionSpanSet(this.Ptr, set?.Ptr ?? IntPtr.Zero));
        }

        public SpanSet? Union(DateSpan s2)
        {
            using var _held = MEOSHold.Of(this, s2);

            return MEOSFactory.WrapSpanSet(Meos.UnionSpanSpan(this.Ptr, s2?.Ptr ?? IntPtr.Zero));
        }

        public SpanSet? Union(DateSpanSet ss)
        {
            using var _held = MEOSHold.Of(this, ss);

            return MEOSFactory.WrapSpanSet(Meos.UnionSpanSpanset(this.Ptr, ss?.Ptr ?? IntPtr.Zero));
        }

        public DateOnly Upper()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSConvert.ToDateOnly(Meos.DatespanUpper(this.Ptr));
        }

        public Set? Weekdays(int weekdays)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapSet(Meos.DatespanWeekdays(this.Ptr, weekdays));
        }

        public static DateSpan? FromDate(DateOnly d)
            => (DateSpan?) MEOSFactory.WrapSpan(Meos.DateToSpan(MEOSConvert.ToDateADT(d)));

        public static DateSpan? FromText(string str)
            => (DateSpan?) MEOSFactory.WrapSpan(Meos.DatespanIn(str));

        public static DateSpan? GetBin(DateOnly d, Interval duration, DateOnly torigin)
        {
            IntPtr _duration = Marshal.AllocHGlobal(Marshal.SizeOf<Interval>());
            try
            {
                Marshal.StructureToPtr(duration, _duration, false);
                return (DateSpan?) MEOSFactory.WrapSpan(Meos.DatespanGetBin(MEOSConvert.ToDateADT(d), _duration, MEOSConvert.ToDateADT(torigin)));
            }
            finally
            {
                Marshal.FreeHGlobal(_duration);
            }
        }

        public static DateSpan? Make(DateOnly lower, DateOnly upper, bool lower_inc, bool upper_inc)
            => (DateSpan?) MEOSFactory.WrapSpan(Meos.DatespanMake(MEOSConvert.ToDateADT(lower), MEOSConvert.ToDateADT(upper), lower_inc, upper_inc));

        public static SpanSet? Minus(DateOnly d, Span s)
        {
            using var _held = MEOSHold.Of(s);

            return MEOSFactory.WrapSpanSet(Meos.MinusDateSpan(MEOSConvert.ToDateADT(d), s?.Ptr ?? IntPtr.Zero));
        }

        public static bool Overafter(DateOnly d, Span s)
        {
            using var _held = MEOSHold.Of(s);

            return Meos.OverafterDateSpan(MEOSConvert.ToDateADT(d), s?.Ptr ?? IntPtr.Zero);
        }

        public static bool Overbefore(DateOnly d, Span s)
        {
            using var _held = MEOSHold.Of(s);

            return Meos.OverbeforeDateSpan(MEOSConvert.ToDateADT(d), s?.Ptr ?? IntPtr.Zero);
        }

    }
}
