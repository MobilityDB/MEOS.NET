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
    /// <summary>Temporal numbers; supports linear interpolation.</summary>
    [System.CodeDom.Compiler.GeneratedCode("MEOS.NET.ObjectGen", "0.1.0")]
    public class TNumber : Temporal
    {
        /// <summary>The value at <paramref name="ptr"/>, owned by
        /// <paramref name="owner"/>, or by a new owner releasing it with
        /// <c>meos_free</c> where none is given.</summary>
        internal TNumber(IntPtr ptr, MEOSHandle? owner = null)
            : base(ptr, owner ?? new MEOSHandle(ptr, static p => Meos.MeosFree(p))) { }

        public int? AOverlaps(TBox bbox)
        {
            using var _held = MEOSHold.Of(this, bbox);

            return Meos.AlwaysOverlapsTnumberTbox(this.Ptr, bbox?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public Temporal? Abs()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.TnumberAbs(this.Ptr));
        }

        public bool Adjacent(Span s)
        {
            using var _held = MEOSHold.Of(this, s);

            return Meos.AdjacentTnumberNumspan(this.Ptr, s?.Ptr ?? IntPtr.Zero);
        }

        public new bool Adjacent(TsTzSpan s)
        {
            using var _held = MEOSHold.Of(this, s);

            return Meos.AdjacentTemporalTstzspan(this.Ptr, s?.Ptr ?? IntPtr.Zero);
        }

        public bool Adjacent(TBox bbox)
        {
            using var _held = MEOSHold.Of(this, bbox);

            return Meos.AdjacentTnumberTbox(this.Ptr, bbox?.Ptr ?? IntPtr.Zero);
        }

        public bool Adjacent(TNumber temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.AdjacentTnumberTnumber(this.Ptr, temp2?.Ptr ?? IntPtr.Zero);
        }

        public bool After(TBox bbox)
        {
            using var _held = MEOSHold.Of(this, bbox);

            return Meos.AfterTnumberTbox(this.Ptr, bbox?.Ptr ?? IntPtr.Zero);
        }

        public bool After(TNumber temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.AfterTnumberTnumber(this.Ptr, temp2?.Ptr ?? IntPtr.Zero);
        }

        public int? AlwaysOverlaps(TBox bbox)
        {
            using var _held = MEOSHold.Of(this, bbox);

            return Meos.AlwaysOverlapsTnumberTbox(this.Ptr, bbox?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public Temporal? AngularDifference()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.TnumberAngularDifference(this.Ptr));
        }

        public Temporal? AtSpan(Span span)
        {
            using var _held = MEOSHold.Of(this, span);

            return MEOSFactory.WrapTemporal(Meos.TnumberAtSpan(this.Ptr, span?.Ptr ?? IntPtr.Zero));
        }

        public Temporal? AtSpanset(SpanSet ss)
        {
            using var _held = MEOSHold.Of(this, ss);

            return MEOSFactory.WrapTemporal(Meos.TnumberAtSpanset(this.Ptr, ss?.Ptr ?? IntPtr.Zero));
        }

        public Temporal? AtTbox(TBox bbox)
        {
            using var _held = MEOSHold.Of(this, bbox);

            return MEOSFactory.WrapTemporal(Meos.TnumberAtTbox(this.Ptr, bbox?.Ptr ?? IntPtr.Zero));
        }

        public double AvgValue()
        {
            using var _held = MEOSHold.Of(this);

            return Meos.TnumberAvgValue(this.Ptr);
        }

        public bool Before(TBox bbox)
        {
            using var _held = MEOSHold.Of(this, bbox);

            return Meos.BeforeTnumberTbox(this.Ptr, bbox?.Ptr ?? IntPtr.Zero);
        }

        public bool Before(TNumber temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.BeforeTnumberTnumber(this.Ptr, temp2?.Ptr ?? IntPtr.Zero);
        }

        public bool Contained(Span s)
        {
            using var _held = MEOSHold.Of(this, s);

            return Meos.ContainedTnumberNumspan(this.Ptr, s?.Ptr ?? IntPtr.Zero);
        }

        public new bool Contained(TsTzSpan s)
        {
            using var _held = MEOSHold.Of(this, s);

            return Meos.ContainedTemporalTstzspan(this.Ptr, s?.Ptr ?? IntPtr.Zero);
        }

        public bool Contained(TBox bbox)
        {
            using var _held = MEOSHold.Of(this, bbox);

            return Meos.ContainedTnumberTbox(this.Ptr, bbox?.Ptr ?? IntPtr.Zero);
        }

        public bool Contained(TNumber temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.ContainedTnumberTnumber(this.Ptr, temp2?.Ptr ?? IntPtr.Zero);
        }

        public bool Contains(Span s)
        {
            using var _held = MEOSHold.Of(this, s);

            return Meos.ContainsTnumberNumspan(this.Ptr, s?.Ptr ?? IntPtr.Zero);
        }

        public new bool Contains(TsTzSpan s)
        {
            using var _held = MEOSHold.Of(this, s);

            return Meos.ContainsTemporalTstzspan(this.Ptr, s?.Ptr ?? IntPtr.Zero);
        }

        public bool Contains(TBox bbox)
        {
            using var _held = MEOSHold.Of(this, bbox);

            return Meos.ContainsTnumberTbox(this.Ptr, bbox?.Ptr ?? IntPtr.Zero);
        }

        public bool Contains(TNumber temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.ContainsTnumberTnumber(this.Ptr, temp2?.Ptr ?? IntPtr.Zero);
        }

        public Temporal? DeltaValue()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.TnumberDeltaValue(this.Ptr));
        }

        public int? EOverlaps(TBox bbox)
        {
            using var _held = MEOSHold.Of(this, bbox);

            return Meos.EverOverlapsTnumberTbox(this.Ptr, bbox?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? EverOverlaps(TBox bbox)
        {
            using var _held = MEOSHold.Of(this, bbox);

            return Meos.EverOverlapsTnumberTbox(this.Ptr, bbox?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public double Integral()
        {
            using var _held = MEOSHold.Of(this);

            return Meos.TnumberIntegral(this.Ptr);
        }

        public bool Left(Span s)
        {
            using var _held = MEOSHold.Of(this, s);

            return Meos.LeftTnumberNumspan(this.Ptr, s?.Ptr ?? IntPtr.Zero);
        }

        public bool Left(TBox bbox)
        {
            using var _held = MEOSHold.Of(this, bbox);

            return Meos.LeftTnumberTbox(this.Ptr, bbox?.Ptr ?? IntPtr.Zero);
        }

        public bool Left(TNumber temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.LeftTnumberTnumber(this.Ptr, temp2?.Ptr ?? IntPtr.Zero);
        }

        public TBox?[] MergeEachNTboxes(int elem_count)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTBoxBlock(Meos.TnumberMergeEachNTboxes(this.Ptr, elem_count));
        }

        public TBox?[] MergeNTboxes(int box_count)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTBoxBlock(Meos.TnumberMergeNTboxes(this.Ptr, box_count));
        }

        public TBox?[] MergeQueryTboxes(TBox query)
        {
            using var _held = MEOSHold.Of(this, query);

            return MEOSFactory.WrapTBoxBlock(Meos.TnumberMergeQueryTboxes(this.Ptr, query?.Ptr ?? IntPtr.Zero));
        }

        public Temporal? MinusSpan(Span span)
        {
            using var _held = MEOSHold.Of(this, span);

            return MEOSFactory.WrapTemporal(Meos.TnumberMinusSpan(this.Ptr, span?.Ptr ?? IntPtr.Zero));
        }

        public Temporal? MinusSpanset(SpanSet ss)
        {
            using var _held = MEOSHold.Of(this, ss);

            return MEOSFactory.WrapTemporal(Meos.TnumberMinusSpanset(this.Ptr, ss?.Ptr ?? IntPtr.Zero));
        }

        public Temporal? MinusTbox(TBox bbox)
        {
            using var _held = MEOSHold.Of(this, bbox);

            return MEOSFactory.WrapTemporal(Meos.TnumberMinusTbox(this.Ptr, bbox?.Ptr ?? IntPtr.Zero));
        }

        public bool Overafter(TBox bbox)
        {
            using var _held = MEOSHold.Of(this, bbox);

            return Meos.OverafterTnumberTbox(this.Ptr, bbox?.Ptr ?? IntPtr.Zero);
        }

        public bool Overafter(TNumber temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.OverafterTnumberTnumber(this.Ptr, temp2?.Ptr ?? IntPtr.Zero);
        }

        public bool Overbefore(TBox bbox)
        {
            using var _held = MEOSHold.Of(this, bbox);

            return Meos.OverbeforeTnumberTbox(this.Ptr, bbox?.Ptr ?? IntPtr.Zero);
        }

        public bool Overbefore(TNumber temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.OverbeforeTnumberTnumber(this.Ptr, temp2?.Ptr ?? IntPtr.Zero);
        }

        public bool Overlaps(Span s)
        {
            using var _held = MEOSHold.Of(this, s);

            return Meos.OverlapsTnumberNumspan(this.Ptr, s?.Ptr ?? IntPtr.Zero);
        }

        public new bool Overlaps(TsTzSpan s)
        {
            using var _held = MEOSHold.Of(this, s);

            return Meos.OverlapsTemporalTstzspan(this.Ptr, s?.Ptr ?? IntPtr.Zero);
        }

        public bool Overlaps(TBox bbox)
        {
            using var _held = MEOSHold.Of(this, bbox);

            return Meos.OverlapsTnumberTbox(this.Ptr, bbox?.Ptr ?? IntPtr.Zero);
        }

        public bool Overlaps(TNumber temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.OverlapsTnumberTnumber(this.Ptr, temp2?.Ptr ?? IntPtr.Zero);
        }

        public bool Overleft(Span s)
        {
            using var _held = MEOSHold.Of(this, s);

            return Meos.OverleftTnumberNumspan(this.Ptr, s?.Ptr ?? IntPtr.Zero);
        }

        public bool Overleft(TBox bbox)
        {
            using var _held = MEOSHold.Of(this, bbox);

            return Meos.OverleftTnumberTbox(this.Ptr, bbox?.Ptr ?? IntPtr.Zero);
        }

        public bool Overleft(TNumber temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.OverleftTnumberTnumber(this.Ptr, temp2?.Ptr ?? IntPtr.Zero);
        }

        public bool Overright(Span s)
        {
            using var _held = MEOSHold.Of(this, s);

            return Meos.OverrightTnumberNumspan(this.Ptr, s?.Ptr ?? IntPtr.Zero);
        }

        public bool Overright(TBox bbox)
        {
            using var _held = MEOSHold.Of(this, bbox);

            return Meos.OverrightTnumberTbox(this.Ptr, bbox?.Ptr ?? IntPtr.Zero);
        }

        public bool Overright(TNumber temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.OverrightTnumberTnumber(this.Ptr, temp2?.Ptr ?? IntPtr.Zero);
        }

        public bool Right(Span s)
        {
            using var _held = MEOSHold.Of(this, s);

            return Meos.RightTnumberNumspan(this.Ptr, s?.Ptr ?? IntPtr.Zero);
        }

        public bool Right(TBox bbox)
        {
            using var _held = MEOSHold.Of(this, bbox);

            return Meos.RightTnumberTbox(this.Ptr, bbox?.Ptr ?? IntPtr.Zero);
        }

        public bool Right(TNumber temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.RightTnumberTnumber(this.Ptr, temp2?.Ptr ?? IntPtr.Zero);
        }

        public bool Same(Span s)
        {
            using var _held = MEOSHold.Of(this, s);

            return Meos.SameTnumberNumspan(this.Ptr, s?.Ptr ?? IntPtr.Zero);
        }

        public new bool Same(TsTzSpan s)
        {
            using var _held = MEOSHold.Of(this, s);

            return Meos.SameTemporalTstzspan(this.Ptr, s?.Ptr ?? IntPtr.Zero);
        }

        public bool Same(TBox bbox)
        {
            using var _held = MEOSHold.Of(this, bbox);

            return Meos.SameTnumberTbox(this.Ptr, bbox?.Ptr ?? IntPtr.Zero);
        }

        public bool Same(TNumber temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.SameTnumberTnumber(this.Ptr, temp2?.Ptr ?? IntPtr.Zero);
        }

        public TBox?[] SplitEachNTboxes(int elem_count)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTBoxBlock(Meos.TnumberSplitEachNTboxes(this.Ptr, elem_count));
        }

        public TBox?[] SplitNTboxes(int box_count)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTBoxBlock(Meos.TnumberSplitNTboxes(this.Ptr, box_count));
        }

        public Temporal? TAdd(TNumber tnumber2)
        {
            using var _held = MEOSHold.Of(this, tnumber2);

            return MEOSFactory.WrapTemporal(Meos.AddTnumberTnumber(this.Ptr, tnumber2?.Ptr ?? IntPtr.Zero));
        }

        public Temporal? TDistance(TNumber temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return MEOSFactory.WrapTemporal(Meos.TdistanceTnumberTnumber(this.Ptr, temp2?.Ptr ?? IntPtr.Zero));
        }

        public Temporal? TDiv(TNumber tnumber2)
        {
            using var _held = MEOSHold.Of(this, tnumber2);

            return MEOSFactory.WrapTemporal(Meos.DivTnumberTnumber(this.Ptr, tnumber2?.Ptr ?? IntPtr.Zero));
        }

        public Temporal? TMul(TNumber tnumber2)
        {
            using var _held = MEOSHold.Of(this, tnumber2);

            return MEOSFactory.WrapTemporal(Meos.MulTnumberTnumber(this.Ptr, tnumber2?.Ptr ?? IntPtr.Zero));
        }

        public Temporal? TSub(TNumber tnumber2)
        {
            using var _held = MEOSHold.Of(this, tnumber2);

            return MEOSFactory.WrapTemporal(Meos.SubTnumberTnumber(this.Ptr, tnumber2?.Ptr ?? IntPtr.Zero));
        }

        public TBox?[] Tboxes()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTBoxBlock(Meos.TnumberTboxes(this.Ptr));
        }

        public Span? ToSpan()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapSpan(Meos.TnumberToSpan(this.Ptr));
        }

        public TBox? ToTbox()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTBox(Meos.TnumberToTbox(this.Ptr));
        }

        public Temporal? Trend()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.TnumberTrend(this.Ptr));
        }

        public double TwAvg()
        {
            using var _held = MEOSHold.Of(this);

            return Meos.TnumberTwavg(this.Ptr);
        }

        public SpanSet? Valuespans()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapSpanSet(Meos.TnumberValuespans(this.Ptr));
        }

    }
}
