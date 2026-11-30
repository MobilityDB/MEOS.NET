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
        internal TNumber(IntPtr ptr) : base(ptr) { }

        public Temporal? Abs()
            => MEOSFactory.WrapTemporal(Meos.TnumberAbs(this.Ptr));

        public Temporal? Add(TNumber tnumber2)
            => MEOSFactory.WrapTemporal(Meos.AddTnumberTnumber(this.Ptr, tnumber2.Ptr));

        public bool Adjacent(Span s)
            => Meos.AdjacentTnumberNumspan(this.Ptr, s.Ptr);

        public new bool Adjacent(TsTzSpan s)
            => Meos.AdjacentTemporalTstzspan(this.Ptr, s.Ptr);

        public bool Adjacent(TBox bbox)
            => Meos.AdjacentTnumberTbox(this.Ptr, bbox.Ptr);

        public bool Adjacent(TNumber temp2)
            => Meos.AdjacentTnumberTnumber(this.Ptr, temp2.Ptr);

        public bool After(TBox bbox)
            => Meos.AfterTnumberTbox(this.Ptr, bbox.Ptr);

        public bool After(TNumber temp2)
            => Meos.AfterTnumberTnumber(this.Ptr, temp2.Ptr);

        public int AlwaysOverlaps(TBox bbox)
            => Meos.AlwaysOverlapsTnumberTbox(this.Ptr, bbox.Ptr);

        public Temporal? AngularDifference()
            => MEOSFactory.WrapTemporal(Meos.TnumberAngularDifference(this.Ptr));

        public Temporal? AtSpan(Span span)
            => MEOSFactory.WrapTemporal(Meos.TnumberAtSpan(this.Ptr, span.Ptr));

        public Temporal? AtSpanset(SpanSet ss)
            => MEOSFactory.WrapTemporal(Meos.TnumberAtSpanset(this.Ptr, ss.Ptr));

        public Temporal? AtTbox(TBox bbox)
            => MEOSFactory.WrapTemporal(Meos.TnumberAtTbox(this.Ptr, bbox.Ptr));

        public double AvgValue()
            => Meos.TnumberAvgValue(this.Ptr);

        public bool Before(TBox bbox)
            => Meos.BeforeTnumberTbox(this.Ptr, bbox.Ptr);

        public bool Before(TNumber temp2)
            => Meos.BeforeTnumberTnumber(this.Ptr, temp2.Ptr);

        public bool Contained(Span s)
            => Meos.ContainedTnumberNumspan(this.Ptr, s.Ptr);

        public new bool Contained(TsTzSpan s)
            => Meos.ContainedTemporalTstzspan(this.Ptr, s.Ptr);

        public bool Contained(TBox bbox)
            => Meos.ContainedTnumberTbox(this.Ptr, bbox.Ptr);

        public bool Contained(TNumber temp2)
            => Meos.ContainedTnumberTnumber(this.Ptr, temp2.Ptr);

        public bool Contains(Span s)
            => Meos.ContainsTnumberNumspan(this.Ptr, s.Ptr);

        public new bool Contains(TsTzSpan s)
            => Meos.ContainsTemporalTstzspan(this.Ptr, s.Ptr);

        public bool Contains(TBox bbox)
            => Meos.ContainsTnumberTbox(this.Ptr, bbox.Ptr);

        public bool Contains(TNumber temp2)
            => Meos.ContainsTnumberTnumber(this.Ptr, temp2.Ptr);

        public Temporal? DeltaValue()
            => MEOSFactory.WrapTemporal(Meos.TnumberDeltaValue(this.Ptr));

        public Temporal? Div(TNumber tnumber2)
            => MEOSFactory.WrapTemporal(Meos.DivTnumberTnumber(this.Ptr, tnumber2.Ptr));

        public int EverOverlaps(TBox bbox)
            => Meos.EverOverlapsTnumberTbox(this.Ptr, bbox.Ptr);

        public double Integral()
            => Meos.TnumberIntegral(this.Ptr);

        public bool Left(Span s)
            => Meos.LeftTnumberNumspan(this.Ptr, s.Ptr);

        public bool Left(TBox bbox)
            => Meos.LeftTnumberTbox(this.Ptr, bbox.Ptr);

        public bool Left(TNumber temp2)
            => Meos.LeftTnumberTnumber(this.Ptr, temp2.Ptr);

        public TBox?[] MergeEachNTboxes(int elem_count)
            => MEOSFactory.WrapTBoxArray(Meos.TnumberMergeEachNTboxes(this.Ptr, elem_count));

        public TBox?[] MergeNTboxes(int box_count)
            => MEOSFactory.WrapTBoxArray(Meos.TnumberMergeNTboxes(this.Ptr, box_count));

        public TBox?[] MergeQueryTboxes(TBox query)
            => MEOSFactory.WrapTBoxArray(Meos.TnumberMergeQueryTboxes(this.Ptr, query.Ptr));

        public Temporal? MinusSpan(Span span)
            => MEOSFactory.WrapTemporal(Meos.TnumberMinusSpan(this.Ptr, span.Ptr));

        public Temporal? MinusSpanset(SpanSet ss)
            => MEOSFactory.WrapTemporal(Meos.TnumberMinusSpanset(this.Ptr, ss.Ptr));

        public Temporal? MinusTbox(TBox bbox)
            => MEOSFactory.WrapTemporal(Meos.TnumberMinusTbox(this.Ptr, bbox.Ptr));

        public Temporal? Mul(TNumber tnumber2)
            => MEOSFactory.WrapTemporal(Meos.MulTnumberTnumber(this.Ptr, tnumber2.Ptr));

        public bool Overafter(TBox bbox)
            => Meos.OverafterTnumberTbox(this.Ptr, bbox.Ptr);

        public bool Overafter(TNumber temp2)
            => Meos.OverafterTnumberTnumber(this.Ptr, temp2.Ptr);

        public bool Overbefore(TBox bbox)
            => Meos.OverbeforeTnumberTbox(this.Ptr, bbox.Ptr);

        public bool Overbefore(TNumber temp2)
            => Meos.OverbeforeTnumberTnumber(this.Ptr, temp2.Ptr);

        public bool Overlaps(Span s)
            => Meos.OverlapsTnumberNumspan(this.Ptr, s.Ptr);

        public new bool Overlaps(TsTzSpan s)
            => Meos.OverlapsTemporalTstzspan(this.Ptr, s.Ptr);

        public bool Overlaps(TBox bbox)
            => Meos.OverlapsTnumberTbox(this.Ptr, bbox.Ptr);

        public bool Overlaps(TNumber temp2)
            => Meos.OverlapsTnumberTnumber(this.Ptr, temp2.Ptr);

        public bool Overleft(Span s)
            => Meos.OverleftTnumberNumspan(this.Ptr, s.Ptr);

        public bool Overleft(TBox bbox)
            => Meos.OverleftTnumberTbox(this.Ptr, bbox.Ptr);

        public bool Overleft(TNumber temp2)
            => Meos.OverleftTnumberTnumber(this.Ptr, temp2.Ptr);

        public bool Overright(Span s)
            => Meos.OverrightTnumberNumspan(this.Ptr, s.Ptr);

        public bool Overright(TBox bbox)
            => Meos.OverrightTnumberTbox(this.Ptr, bbox.Ptr);

        public bool Overright(TNumber temp2)
            => Meos.OverrightTnumberTnumber(this.Ptr, temp2.Ptr);

        public bool Right(Span s)
            => Meos.RightTnumberNumspan(this.Ptr, s.Ptr);

        public bool Right(TBox bbox)
            => Meos.RightTnumberTbox(this.Ptr, bbox.Ptr);

        public bool Right(TNumber temp2)
            => Meos.RightTnumberTnumber(this.Ptr, temp2.Ptr);

        public bool Same(Span s)
            => Meos.SameTnumberNumspan(this.Ptr, s.Ptr);

        public new bool Same(TsTzSpan s)
            => Meos.SameTemporalTstzspan(this.Ptr, s.Ptr);

        public bool Same(TBox bbox)
            => Meos.SameTnumberTbox(this.Ptr, bbox.Ptr);

        public bool Same(TNumber temp2)
            => Meos.SameTnumberTnumber(this.Ptr, temp2.Ptr);

        public TBox?[] SplitEachNTboxes(int elem_count)
            => MEOSFactory.WrapTBoxArray(Meos.TnumberSplitEachNTboxes(this.Ptr, elem_count));

        public TBox?[] SplitNTboxes(int box_count)
            => MEOSFactory.WrapTBoxArray(Meos.TnumberSplitNTboxes(this.Ptr, box_count));

        public Temporal? Sub(TNumber tnumber2)
            => MEOSFactory.WrapTemporal(Meos.SubTnumberTnumber(this.Ptr, tnumber2.Ptr));

        public Temporal? TDistance(TNumber temp2)
            => MEOSFactory.WrapTemporal(Meos.TdistanceTnumberTnumber(this.Ptr, temp2.Ptr));

        public TBox?[] Tboxes()
            => MEOSFactory.WrapTBoxArray(Meos.TnumberTboxes(this.Ptr));

        public Span? ToSpan()
            => MEOSFactory.WrapSpan(Meos.TnumberToSpan(this.Ptr));

        public TBox? ToTbox()
            => MEOSFactory.WrapTBox(Meos.TnumberToTbox(this.Ptr));

        public Temporal? Trend()
            => MEOSFactory.WrapTemporal(Meos.TnumberTrend(this.Ptr));

        public double TwAvg()
            => Meos.TnumberTwavg(this.Ptr);

        public SpanSet? Valuespans()
            => MEOSFactory.WrapSpanSet(Meos.TnumberValuespans(this.Ptr));

    }
}
