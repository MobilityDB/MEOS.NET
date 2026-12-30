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
    /// <summary>The DateSpanSet class of the MEOS object model.</summary>
    [System.CodeDom.Compiler.GeneratedCode("MEOS.NET.ObjectGen", "0.1.0")]
    public class DateSpanSet : SpanSet
    {
        /// <summary>The value at <paramref name="ptr"/>, owned by
        /// <paramref name="owner"/>, or by a new owner releasing it with
        /// <c>meos_free</c> where none is given.</summary>
        internal DateSpanSet(IntPtr ptr, MEOSHandle? owner = null)
            : base(ptr, owner ?? new MEOSHandle(ptr, static p => Meos.MeosFree(p))) { }

        public bool Adjacent(DateOnly d)
        {
            using var _held = MEOSHold.Of(this);

            return Meos.AdjacentSpansetDate(this.Ptr, MEOSConvert.ToDateADT(d));
        }

        public bool Adjacent(DateSpan s)
        {
            using var _held = MEOSHold.Of(this, s);

            return Meos.AdjacentSpansetSpan(this.Ptr, s?.Ptr ?? IntPtr.Zero);
        }

        public bool Adjacent(DateSpanSet ss2)
        {
            using var _held = MEOSHold.Of(this, ss2);

            return Meos.AdjacentSpansetSpanset(this.Ptr, ss2?.Ptr ?? IntPtr.Zero);
        }

        public bool After(DateOnly d)
        {
            using var _held = MEOSHold.Of(this);

            return Meos.AfterSpansetDate(this.Ptr, MEOSConvert.ToDateADT(d));
        }

        public bool After(DateSpan s)
        {
            using var _held = MEOSHold.Of(this, s);

            return Meos.RightSpansetSpan(this.Ptr, s?.Ptr ?? IntPtr.Zero);
        }

        public bool After(DateSpanSet ss2)
        {
            using var _held = MEOSHold.Of(this, ss2);

            return Meos.RightSpansetSpanset(this.Ptr, ss2?.Ptr ?? IntPtr.Zero);
        }

        public bool Before(DateOnly d)
        {
            using var _held = MEOSHold.Of(this);

            return Meos.BeforeSpansetDate(this.Ptr, MEOSConvert.ToDateADT(d));
        }

        public bool Before(DateSpan s)
        {
            using var _held = MEOSHold.Of(this, s);

            return Meos.LeftSpansetSpan(this.Ptr, s?.Ptr ?? IntPtr.Zero);
        }

        public bool Before(DateSpanSet ss2)
        {
            using var _held = MEOSHold.Of(this, ss2);

            return Meos.LeftSpansetSpanset(this.Ptr, ss2?.Ptr ?? IntPtr.Zero);
        }

        public Span?[] Bins(Interval duration, DateOnly torigin, bool border_inc)
        {
            using var _held = MEOSHold.Of(this);

            IntPtr _duration = Marshal.AllocHGlobal(Marshal.SizeOf<Interval>());
            try
            {
                Marshal.StructureToPtr(duration, _duration, false);
                return MEOSFactory.WrapSpanBlock(Meos.DatespansetBins(this.Ptr, _duration, MEOSConvert.ToDateADT(torigin), border_inc));
            }
            finally
            {
                Marshal.FreeHGlobal(_duration);
            }
        }

        public bool Contained(DateSpan s)
        {
            using var _held = MEOSHold.Of(this, s);

            return Meos.ContainedSpansetSpan(this.Ptr, s?.Ptr ?? IntPtr.Zero);
        }

        public bool Contained(DateSpanSet ss2)
        {
            using var _held = MEOSHold.Of(this, ss2);

            return Meos.ContainedSpansetSpanset(this.Ptr, ss2?.Ptr ?? IntPtr.Zero);
        }

        public bool Contains(DateOnly d)
        {
            using var _held = MEOSHold.Of(this);

            return Meos.ContainsSpansetDate(this.Ptr, MEOSConvert.ToDateADT(d));
        }

        public bool Contains(DateSpan s)
        {
            using var _held = MEOSHold.Of(this, s);

            return Meos.ContainsSpansetSpan(this.Ptr, s?.Ptr ?? IntPtr.Zero);
        }

        public bool Contains(DateSpanSet ss2)
        {
            using var _held = MEOSHold.Of(this, ss2);

            return Meos.ContainsSpansetSpanset(this.Ptr, ss2?.Ptr ?? IntPtr.Zero);
        }

        public DateOnly? DateN(int n)
        {
            using var _held = MEOSHold.Of(this);

            IntPtr _result = Marshal.AllocHGlobal(4);
            try
            {
                if (!Meos.DatespansetDateN(this.Ptr, n, _result))
                {
                    return null;
                }

                return MEOSConvert.ToDateOnly(Marshal.ReadInt32(_result));
            }
            finally
            {
                Marshal.FreeHGlobal(_result);
            }
        }

        public Set? Dates()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapSet(Meos.DatespansetDates(this.Ptr));
        }

        public int Distance(DateSpan s)
        {
            using var _held = MEOSHold.Of(this, s);

            return Meos.DistanceDatespansetDatespan(this.Ptr, s?.Ptr ?? IntPtr.Zero);
        }

        public int Distance(DateSpanSet ss2)
        {
            using var _held = MEOSHold.Of(this, ss2);

            return Meos.DistanceDatespansetDatespanset(this.Ptr, ss2?.Ptr ?? IntPtr.Zero);
        }

        public int Distance(DateOnly d)
        {
            using var _held = MEOSHold.Of(this);

            return Meos.DistanceSpansetDate(this.Ptr, MEOSConvert.ToDateADT(d));
        }

        public Interval? Duration(bool boundspan)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSConvert.ToStruct<Interval>(Meos.DatespansetDuration(this.Ptr, boundspan));
        }

        public DateOnly EndDate()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSConvert.ToDateOnly(Meos.DatespansetEndDate(this.Ptr));
        }

        public SpanSet? Intersection(DateOnly d)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapSpanSet(Meos.IntersectionSpansetDate(this.Ptr, MEOSConvert.ToDateADT(d)));
        }

        public SpanSet? Intersection(DateSet set)
        {
            using var _held = MEOSHold.Of(this, set);

            return MEOSFactory.WrapSpanSet(Meos.IntersectionSpansetSet(this.Ptr, set?.Ptr ?? IntPtr.Zero));
        }

        public SpanSet? Intersection(DateSpan s)
        {
            using var _held = MEOSHold.Of(this, s);

            return MEOSFactory.WrapSpanSet(Meos.IntersectionSpansetSpan(this.Ptr, s?.Ptr ?? IntPtr.Zero));
        }

        public SpanSet? Intersection(DateSpanSet ss2)
        {
            using var _held = MEOSHold.Of(this, ss2);

            return MEOSFactory.WrapSpanSet(Meos.IntersectionSpansetSpanset(this.Ptr, ss2?.Ptr ?? IntPtr.Zero));
        }

        public bool Left(DateSpan s)
        {
            using var _held = MEOSHold.Of(this, s);

            return Meos.LeftSpansetSpan(this.Ptr, s?.Ptr ?? IntPtr.Zero);
        }

        public bool Left(DateSpanSet ss2)
        {
            using var _held = MEOSHold.Of(this, ss2);

            return Meos.LeftSpansetSpanset(this.Ptr, ss2?.Ptr ?? IntPtr.Zero);
        }

        public DateOnly Lower()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSConvert.ToDateOnly(Meos.DatespansetLower(this.Ptr));
        }

        public SpanSet? Minus(DateOnly d)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapSpanSet(Meos.MinusSpansetDate(this.Ptr, MEOSConvert.ToDateADT(d)));
        }

        public SpanSet? Minus(DateSet set)
        {
            using var _held = MEOSHold.Of(this, set);

            return MEOSFactory.WrapSpanSet(Meos.MinusSpansetSet(this.Ptr, set?.Ptr ?? IntPtr.Zero));
        }

        public SpanSet? Minus(DateSpan s)
        {
            using var _held = MEOSHold.Of(this, s);

            return MEOSFactory.WrapSpanSet(Meos.MinusSpansetSpan(this.Ptr, s?.Ptr ?? IntPtr.Zero));
        }

        public SpanSet? Minus(DateSpanSet ss2)
        {
            using var _held = MEOSHold.Of(this, ss2);

            return MEOSFactory.WrapSpanSet(Meos.MinusSpansetSpanset(this.Ptr, ss2?.Ptr ?? IntPtr.Zero));
        }

        public int NumDates()
        {
            using var _held = MEOSHold.Of(this);

            return Meos.DatespansetNumDates(this.Ptr);
        }

        public bool Overafter(DateOnly d)
        {
            using var _held = MEOSHold.Of(this);

            return Meos.OverafterSpansetDate(this.Ptr, MEOSConvert.ToDateADT(d));
        }

        public bool Overafter(DateSpan s)
        {
            using var _held = MEOSHold.Of(this, s);

            return Meos.OverrightSpansetSpan(this.Ptr, s?.Ptr ?? IntPtr.Zero);
        }

        public bool Overafter(DateSpanSet ss2)
        {
            using var _held = MEOSHold.Of(this, ss2);

            return Meos.OverrightSpansetSpanset(this.Ptr, ss2?.Ptr ?? IntPtr.Zero);
        }

        public bool Overbefore(DateOnly d)
        {
            using var _held = MEOSHold.Of(this);

            return Meos.OverbeforeSpansetDate(this.Ptr, MEOSConvert.ToDateADT(d));
        }

        public bool Overbefore(DateSpan s)
        {
            using var _held = MEOSHold.Of(this, s);

            return Meos.OverleftSpansetSpan(this.Ptr, s?.Ptr ?? IntPtr.Zero);
        }

        public bool Overbefore(DateSpanSet ss2)
        {
            using var _held = MEOSHold.Of(this, ss2);

            return Meos.OverleftSpansetSpanset(this.Ptr, ss2?.Ptr ?? IntPtr.Zero);
        }

        public bool Overlaps(DateSpan s)
        {
            using var _held = MEOSHold.Of(this, s);

            return Meos.OverlapsSpansetSpan(this.Ptr, s?.Ptr ?? IntPtr.Zero);
        }

        public bool Overlaps(DateSpanSet ss2)
        {
            using var _held = MEOSHold.Of(this, ss2);

            return Meos.OverlapsSpansetSpanset(this.Ptr, ss2?.Ptr ?? IntPtr.Zero);
        }

        public bool Overleft(DateSpan s)
        {
            using var _held = MEOSHold.Of(this, s);

            return Meos.OverleftSpansetSpan(this.Ptr, s?.Ptr ?? IntPtr.Zero);
        }

        public bool Overleft(DateSpanSet ss2)
        {
            using var _held = MEOSHold.Of(this, ss2);

            return Meos.OverleftSpansetSpanset(this.Ptr, ss2?.Ptr ?? IntPtr.Zero);
        }

        public bool Overright(DateSpan s)
        {
            using var _held = MEOSHold.Of(this, s);

            return Meos.OverrightSpansetSpan(this.Ptr, s?.Ptr ?? IntPtr.Zero);
        }

        public bool Overright(DateSpanSet ss2)
        {
            using var _held = MEOSHold.Of(this, ss2);

            return Meos.OverrightSpansetSpanset(this.Ptr, ss2?.Ptr ?? IntPtr.Zero);
        }

        public bool Right(DateSpan s)
        {
            using var _held = MEOSHold.Of(this, s);

            return Meos.RightSpansetSpan(this.Ptr, s?.Ptr ?? IntPtr.Zero);
        }

        public bool Right(DateSpanSet ss2)
        {
            using var _held = MEOSHold.Of(this, ss2);

            return Meos.RightSpansetSpanset(this.Ptr, ss2?.Ptr ?? IntPtr.Zero);
        }

        public SpanSet? Scale(int width)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapSpanSet(Meos.DatespansetScale(this.Ptr, width));
        }

        public SpanSet? Shift(int shift)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapSpanSet(Meos.DatespansetShift(this.Ptr, shift));
        }

        public SpanSet? ShiftScale(int shift, int width)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapSpanSet(Meos.DatespansetShiftScale(this.Ptr, shift, width));
        }

        public DateOnly StartDate()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSConvert.ToDateOnly(Meos.DatespansetStartDate(this.Ptr));
        }

        public SpanSet? ToTstzspanset()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapSpanSet(Meos.DatespansetToTstzspanset(this.Ptr));
        }

        public SpanSet? Union(DateOnly d)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapSpanSet(Meos.UnionSpansetDate(this.Ptr, MEOSConvert.ToDateADT(d)));
        }

        public SpanSet? Union(DateSet set)
        {
            using var _held = MEOSHold.Of(this, set);

            return MEOSFactory.WrapSpanSet(Meos.UnionSpansetSet(this.Ptr, set?.Ptr ?? IntPtr.Zero));
        }

        public SpanSet? Union(DateSpan s)
        {
            using var _held = MEOSHold.Of(this, s);

            return MEOSFactory.WrapSpanSet(Meos.UnionSpansetSpan(this.Ptr, s?.Ptr ?? IntPtr.Zero));
        }

        public SpanSet? Union(DateSpanSet ss2)
        {
            using var _held = MEOSHold.Of(this, ss2);

            return MEOSFactory.WrapSpanSet(Meos.UnionSpansetSpanset(this.Ptr, ss2?.Ptr ?? IntPtr.Zero));
        }

        public DateOnly Upper()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSConvert.ToDateOnly(Meos.DatespansetUpper(this.Ptr));
        }

        public static DateSpanSet? FromDate(DateOnly d)
            => (DateSpanSet?) MEOSFactory.WrapSpanSet(Meos.DateToSpanset(MEOSConvert.ToDateADT(d)));

        public static DateSpanSet? FromText(string str)
            => (DateSpanSet?) MEOSFactory.WrapSpanSet(Meos.DatespansetIn(str));

        public static DateSpanSet? Minus(DateOnly d, SpanSet ss)
        {
            using var _held = MEOSHold.Of(ss);

            return (DateSpanSet?) MEOSFactory.WrapSpanSet(Meos.MinusDateSpanset(MEOSConvert.ToDateADT(d), ss?.Ptr ?? IntPtr.Zero));
        }

        public static bool Overafter(DateOnly d, SpanSet ss)
        {
            using var _held = MEOSHold.Of(ss);

            return Meos.OverafterDateSpanset(MEOSConvert.ToDateADT(d), ss?.Ptr ?? IntPtr.Zero);
        }

        public static bool Overbefore(DateOnly d, SpanSet ss)
        {
            using var _held = MEOSHold.Of(ss);

            return Meos.OverbeforeDateSpanset(MEOSConvert.ToDateADT(d), ss?.Ptr ?? IntPtr.Zero);
        }

    }
}
