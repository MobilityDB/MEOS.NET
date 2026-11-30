#nullable enable

using System.Runtime.InteropServices;

using MEOS.NET.Enums;
using MEOS.NET.Functions;
using MEOS.NET.Structures;

namespace MEOS.NET.Types
{
    /// <summary>The TBigInt class of the MEOS object model.</summary>
    [System.CodeDom.Compiler.GeneratedCode("MEOS.NET.ObjectGen", "0.1.0")]
    public class TBigInt : TNumber
    {
        internal TBigInt(IntPtr ptr, MEOSHandle? owner = null) : base(ptr, owner) { }

        /// <summary>The text MEOS writes this value as.</summary>
        public override string ToString()
            => this.AsText(15);

        public Temporal? Add(long i)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.AddTbigintBigint(this.Ptr, i));
        }

        public Temporal? Add(TBigInt tnumber2)
        {
            using var _held = MEOSHold.Of(this, tnumber2);

            return MEOSFactory.WrapTemporal(Meos.AddTnumberTnumber(this.Ptr, tnumber2.Ptr));
        }

        public bool Adjacent(BigIntSpan s)
        {
            using var _held = MEOSHold.Of(this, s);

            return Meos.AdjacentTnumberNumspan(this.Ptr, s.Ptr);
        }

        public bool Adjacent(TBigInt temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.AdjacentTnumberTnumber(this.Ptr, temp2.Ptr);
        }

        public bool After(TBigInt temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.AfterTnumberTnumber(this.Ptr, temp2.Ptr);
        }

        public int AlwaysEq(long i)
        {
            using var _held = MEOSHold.Of(this);

            return Meos.AlwaysEqTbigintBigint(this.Ptr, i);
        }

        public int AlwaysEq(TBigInt temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.AlwaysEqTemporalTemporal(this.Ptr, temp2.Ptr);
        }

        public int AlwaysGe(long i)
        {
            using var _held = MEOSHold.Of(this);

            return Meos.AlwaysGeTbigintBigint(this.Ptr, i);
        }

        public int AlwaysGe(TBigInt temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.AlwaysGeTemporalTemporal(this.Ptr, temp2.Ptr);
        }

        public int AlwaysGt(long i)
        {
            using var _held = MEOSHold.Of(this);

            return Meos.AlwaysGtTbigintBigint(this.Ptr, i);
        }

        public int AlwaysGt(TBigInt temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.AlwaysGtTemporalTemporal(this.Ptr, temp2.Ptr);
        }

        public int AlwaysLe(long i)
        {
            using var _held = MEOSHold.Of(this);

            return Meos.AlwaysLeTbigintBigint(this.Ptr, i);
        }

        public int AlwaysLe(TBigInt temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.AlwaysLeTemporalTemporal(this.Ptr, temp2.Ptr);
        }

        public int AlwaysLt(long i)
        {
            using var _held = MEOSHold.Of(this);

            return Meos.AlwaysLtTbigintBigint(this.Ptr, i);
        }

        public int AlwaysLt(TBigInt temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.AlwaysLtTemporalTemporal(this.Ptr, temp2.Ptr);
        }

        public int AlwaysNe(long i)
        {
            using var _held = MEOSHold.Of(this);

            return Meos.AlwaysNeTbigintBigint(this.Ptr, i);
        }

        public int AlwaysNe(TBigInt temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.AlwaysNeTemporalTemporal(this.Ptr, temp2.Ptr);
        }

        public int AlwaysOverlaps(TBigInt temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.AlwaysOverlapsTemporalTemporal(this.Ptr, temp2.Ptr);
        }

        public Temporal? AtValue(long i)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.TbigintAtValue(this.Ptr, i));
        }

        public bool Before(TBigInt temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.BeforeTnumberTnumber(this.Ptr, temp2.Ptr);
        }

        public bool Contained(BigIntSpan s)
        {
            using var _held = MEOSHold.Of(this, s);

            return Meos.ContainedTnumberNumspan(this.Ptr, s.Ptr);
        }

        public bool Contained(TBigInt temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.ContainedTnumberTnumber(this.Ptr, temp2.Ptr);
        }

        public bool Contains(BigIntSpan s)
        {
            using var _held = MEOSHold.Of(this, s);

            return Meos.ContainsTnumberNumspan(this.Ptr, s.Ptr);
        }

        public bool Contains(TBigInt temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.ContainsTnumberTnumber(this.Ptr, temp2.Ptr);
        }

        public Temporal? Div(long i)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.DivTbigintBigint(this.Ptr, i));
        }

        public Temporal? Div(TBigInt tnumber2)
        {
            using var _held = MEOSHold.Of(this, tnumber2);

            return MEOSFactory.WrapTemporal(Meos.DivTnumberTnumber(this.Ptr, tnumber2.Ptr));
        }

        public long EndValue()
        {
            using var _held = MEOSHold.Of(this);

            return Meos.TbigintEndValue(this.Ptr);
        }

        public int EverEq(long i)
        {
            using var _held = MEOSHold.Of(this);

            return Meos.EverEqTbigintBigint(this.Ptr, i);
        }

        public int EverEq(TBigInt temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.EverEqTemporalTemporal(this.Ptr, temp2.Ptr);
        }

        public int EverGe(long i)
        {
            using var _held = MEOSHold.Of(this);

            return Meos.EverGeTbigintBigint(this.Ptr, i);
        }

        public int EverGe(TBigInt temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.EverGeTemporalTemporal(this.Ptr, temp2.Ptr);
        }

        public int EverGt(long i)
        {
            using var _held = MEOSHold.Of(this);

            return Meos.EverGtTbigintBigint(this.Ptr, i);
        }

        public int EverGt(TBigInt temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.EverGtTemporalTemporal(this.Ptr, temp2.Ptr);
        }

        public int EverLe(long i)
        {
            using var _held = MEOSHold.Of(this);

            return Meos.EverLeTbigintBigint(this.Ptr, i);
        }

        public int EverLe(TBigInt temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.EverLeTemporalTemporal(this.Ptr, temp2.Ptr);
        }

        public int EverLt(long i)
        {
            using var _held = MEOSHold.Of(this);

            return Meos.EverLtTbigintBigint(this.Ptr, i);
        }

        public int EverLt(TBigInt temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.EverLtTemporalTemporal(this.Ptr, temp2.Ptr);
        }

        public int EverNe(long i)
        {
            using var _held = MEOSHold.Of(this);

            return Meos.EverNeTbigintBigint(this.Ptr, i);
        }

        public int EverNe(TBigInt temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.EverNeTemporalTemporal(this.Ptr, temp2.Ptr);
        }

        public int EverOverlaps(TBigInt temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.EverOverlapsTemporalTemporal(this.Ptr, temp2.Ptr);
        }

        public bool Left(BigIntSpan s)
        {
            using var _held = MEOSHold.Of(this, s);

            return Meos.LeftTnumberNumspan(this.Ptr, s.Ptr);
        }

        public bool Left(TBigInt temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.LeftTnumberTnumber(this.Ptr, temp2.Ptr);
        }

        public long MaxValue()
        {
            using var _held = MEOSHold.Of(this);

            return Meos.TbigintMaxValue(this.Ptr);
        }

        public long MinValue()
        {
            using var _held = MEOSHold.Of(this);

            return Meos.TbigintMinValue(this.Ptr);
        }

        public Temporal? MinusValue(long i)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.TbigintMinusValue(this.Ptr, i));
        }

        public Temporal? Mul(long i)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.MulTbigintBigint(this.Ptr, i));
        }

        public Temporal? Mul(TBigInt tnumber2)
        {
            using var _held = MEOSHold.Of(this, tnumber2);

            return MEOSFactory.WrapTemporal(Meos.MulTnumberTnumber(this.Ptr, tnumber2.Ptr));
        }

        public long Nad(long i)
        {
            using var _held = MEOSHold.Of(this);

            return Meos.NadTbigintBigint(this.Ptr, i);
        }

        public long Nad(BigIntSpan s)
        {
            using var _held = MEOSHold.Of(this, s);

            return Meos.NadTbigintBigintspan(this.Ptr, s.Ptr);
        }

        public long Nad(TBox bbox)
        {
            using var _held = MEOSHold.Of(this, bbox);

            return Meos.NadTbigintTbox(this.Ptr, bbox.Ptr);
        }

        public long Nad(TBigInt temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.NadTbigintTbigint(this.Ptr, temp2.Ptr);
        }

        public bool Overafter(TBigInt temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.OverafterTnumberTnumber(this.Ptr, temp2.Ptr);
        }

        public bool Overbefore(TBigInt temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.OverbeforeTnumberTnumber(this.Ptr, temp2.Ptr);
        }

        public bool Overlaps(BigIntSpan s)
        {
            using var _held = MEOSHold.Of(this, s);

            return Meos.OverlapsTnumberNumspan(this.Ptr, s.Ptr);
        }

        public bool Overlaps(TBigInt temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.OverlapsTnumberTnumber(this.Ptr, temp2.Ptr);
        }

        public bool Overleft(BigIntSpan s)
        {
            using var _held = MEOSHold.Of(this, s);

            return Meos.OverleftTnumberNumspan(this.Ptr, s.Ptr);
        }

        public bool Overleft(TBigInt temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.OverleftTnumberTnumber(this.Ptr, temp2.Ptr);
        }

        public bool Overright(BigIntSpan s)
        {
            using var _held = MEOSHold.Of(this, s);

            return Meos.OverrightTnumberNumspan(this.Ptr, s.Ptr);
        }

        public bool Overright(TBigInt temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.OverrightTnumberTnumber(this.Ptr, temp2.Ptr);
        }

        public bool Right(BigIntSpan s)
        {
            using var _held = MEOSHold.Of(this, s);

            return Meos.RightTnumberNumspan(this.Ptr, s.Ptr);
        }

        public bool Right(TBigInt temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.RightTnumberTnumber(this.Ptr, temp2.Ptr);
        }

        public bool Same(BigIntSpan s)
        {
            using var _held = MEOSHold.Of(this, s);

            return Meos.SameTnumberNumspan(this.Ptr, s.Ptr);
        }

        public bool Same(TBigInt temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.SameTnumberTnumber(this.Ptr, temp2.Ptr);
        }

        public Temporal? ScaleValue(long width)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.TbigintScaleValue(this.Ptr, width));
        }

        public Temporal? ShiftScaleValue(long shift, long width)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.TbigintShiftScaleValue(this.Ptr, shift, width));
        }

        public Temporal? ShiftValue(long shift)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.TbigintShiftValue(this.Ptr, shift));
        }

        public long StartValue()
        {
            using var _held = MEOSHold.Of(this);

            return Meos.TbigintStartValue(this.Ptr);
        }

        public Temporal? Sub(long i)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.SubTbigintBigint(this.Ptr, i));
        }

        public Temporal? Sub(TBigInt tnumber2)
        {
            using var _held = MEOSHold.Of(this, tnumber2);

            return MEOSFactory.WrapTemporal(Meos.SubTnumberTnumber(this.Ptr, tnumber2.Ptr));
        }

        public Temporal? TDistance(TBigInt temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return MEOSFactory.WrapTemporal(Meos.TdistanceTnumberTnumber(this.Ptr, temp2.Ptr));
        }

        public Temporal? Teq(long i)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.TeqTbigintBigint(this.Ptr, i));
        }

        public Temporal? Teq(TBigInt temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return MEOSFactory.WrapTemporal(Meos.TeqTemporalTemporal(this.Ptr, temp2.Ptr));
        }

        public Temporal? Tge(long i)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.TgeTbigintBigint(this.Ptr, i));
        }

        public Temporal? Tge(TBigInt temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return MEOSFactory.WrapTemporal(Meos.TgeTemporalTemporal(this.Ptr, temp2.Ptr));
        }

        public Temporal? Tgt(long i)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.TgtTbigintBigint(this.Ptr, i));
        }

        public Temporal? Tgt(TBigInt temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return MEOSFactory.WrapTemporal(Meos.TgtTemporalTemporal(this.Ptr, temp2.Ptr));
        }

        public TBox?[] TimeBoxes(Interval duration, DateTime torigin, bool border_inc)
        {
            using var _held = MEOSHold.Of(this);

            IntPtr _duration = Marshal.AllocHGlobal(Marshal.SizeOf<Interval>());
            try
            {
                Marshal.StructureToPtr(duration, _duration, false);
                return MEOSFactory.WrapTBoxBlock(Meos.TbigintTimeBoxes(this.Ptr, _duration, MEOSConvert.ToTimestampTz(torigin), border_inc));
            }
            finally
            {
                Marshal.FreeHGlobal(_duration);
            }
        }

        public Temporal? Tle(long i)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.TleTbigintBigint(this.Ptr, i));
        }

        public Temporal? Tle(TBigInt temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return MEOSFactory.WrapTemporal(Meos.TleTemporalTemporal(this.Ptr, temp2.Ptr));
        }

        public Temporal? Tlt(long i)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.TltTbigintBigint(this.Ptr, i));
        }

        public Temporal? Tlt(TBigInt temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return MEOSFactory.WrapTemporal(Meos.TltTemporalTemporal(this.Ptr, temp2.Ptr));
        }

        public Temporal? Tne(long i)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.TneTbigintBigint(this.Ptr, i));
        }

        public Temporal? Tne(TBigInt temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return MEOSFactory.WrapTemporal(Meos.TneTemporalTemporal(this.Ptr, temp2.Ptr));
        }

        public Temporal? ToTfloat()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.TbigintToTfloat(this.Ptr));
        }

        public Temporal? ToTh3index()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.TbigintToTh3index(this.Ptr));
        }

        public Temporal? ToTint()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.TbigintToTint(this.Ptr));
        }

        public Temporal? ToTquadbin()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.TbigintToTquadbin(this.Ptr));
        }

        public Temporal? ToTs2cell()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.TbigintToTs2cell(this.Ptr));
        }

        public (SpanSet?[], long[]) Unnest()
        {
            using var _held = MEOSHold.Of(this);

            var _answered = Meos.TbigintUnnest(this.Ptr);

            return (MEOSFactory.WrapSpanSetArray(_answered.Item1), _answered.Item2);
        }

        public long Value()
        {
            using var _held = MEOSHold.Of(this);

            return Meos.TbigintValue(this.Ptr);
        }

        public long? ValueAtTimestamptz(DateTime t, bool strict)
        {
            using var _held = MEOSHold.Of(this);

            IntPtr _value = Marshal.AllocHGlobal(8);
            try
            {
                if (!Meos.TbigintValueAtTimestamptz(this.Ptr, MEOSConvert.ToTimestampTz(t), strict, _value))
                {
                    return null;
                }

                return Marshal.ReadInt64(_value);
            }
            finally
            {
                Marshal.FreeHGlobal(_value);
            }
        }

        public Span?[] ValueBins(long vsize, long vorigin, bool border_inc)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapSpanBlock(Meos.TbigintValueBins(this.Ptr, vsize, vorigin, border_inc));
        }

        public TBox?[] ValueBoxes(long vsize, long vorigin, bool border_inc)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTBoxBlock(Meos.TbigintValueBoxes(this.Ptr, vsize, vorigin, border_inc));
        }

        public long? ValueN(long n)
        {
            using var _held = MEOSHold.Of(this);

            IntPtr _result = Marshal.AllocHGlobal(8);
            try
            {
                if (!Meos.TbigintValueN(this.Ptr, n, _result))
                {
                    return null;
                }

                return Marshal.ReadInt64(_result);
            }
            finally
            {
                Marshal.FreeHGlobal(_result);
            }
        }

        public (Temporal?[], long[]) ValueSplit(long vsize, long vorigin, bool border_inc)
        {
            using var _held = MEOSHold.Of(this);

            var _answered = Meos.TbigintValueSplit(this.Ptr, vsize, vorigin, border_inc);

            return (MEOSFactory.WrapTemporalArray(_answered.Item1), _answered.Item2);
        }

        public TBox?[] ValueTimeBoxes(long vsize, Interval duration, long vorigin, DateTime torigin, bool border_inc)
        {
            using var _held = MEOSHold.Of(this);

            IntPtr _duration = Marshal.AllocHGlobal(Marshal.SizeOf<Interval>());
            try
            {
                Marshal.StructureToPtr(duration, _duration, false);
                return MEOSFactory.WrapTBoxBlock(Meos.TbigintValueTimeBoxes(this.Ptr, vsize, _duration, vorigin, MEOSConvert.ToTimestampTz(torigin), border_inc));
            }
            finally
            {
                Marshal.FreeHGlobal(_duration);
            }
        }

        public (Temporal?[], long[], DateTime[]) ValueTimeSplit(long vsize, Interval duration, long vorigin, DateTime torigin, bool border_inc)
        {
            using var _held = MEOSHold.Of(this);

            IntPtr _duration = Marshal.AllocHGlobal(Marshal.SizeOf<Interval>());
            try
            {
                Marshal.StructureToPtr(duration, _duration, false);
                var _answered = Meos.TbigintValueTimeSplit(this.Ptr, vsize, _duration, vorigin, MEOSConvert.ToTimestampTz(torigin), border_inc);

                return (MEOSFactory.WrapTemporalArray(_answered.Item1), _answered.Item2, MEOSConvert.ToDateTimeArray(_answered.Item3));
            }
            finally
            {
                Marshal.FreeHGlobal(_duration);
            }
        }

        public long[] Values()
        {
            using var _held = MEOSHold.Of(this);

            return Meos.TbigintValues(this.Ptr);
        }

        public static Temporal? AppendInstantAgg(TBigInt[] values, string interp, double maxdist, Interval maxt)
        {
            using var _held = MEOSHold.Of([.. values]);

            IntPtr _maxt = Marshal.AllocHGlobal(Marshal.SizeOf<Interval>());
            try
            {
                Marshal.StructureToPtr(maxt, _maxt, false);
                IntPtr _state = IntPtr.Zero;
                foreach (var _v in values)
                {
                    _state = Meos.TemporalAppTinstTransfn(_state, _v.Ptr, Meos.InterptypeFromString(interp), maxdist, _maxt);
                }

                return MEOSFactory.WrapTemporal(Meos.TemporalAppendFinalfn(_state));
            }
            finally
            {
                Marshal.FreeHGlobal(_maxt);
            }
        }

        public static Temporal? AppendSequenceAgg(TBigInt[] values)
        {
            using var _held = MEOSHold.Of([.. values]);

            IntPtr _state = IntPtr.Zero;
            foreach (var _v in values)
            {
                _state = Meos.TemporalAppTseqTransfn(_state, _v.Ptr);
            }

            return MEOSFactory.WrapTemporal(Meos.TemporalAppendFinalfn(_state));
        }

        public static Temporal? Div(long i, Temporal tnumber)
        {
            using var _held = MEOSHold.Of(tnumber);

            return MEOSFactory.WrapTemporal(Meos.DivBigintTbigint(i, tnumber.Ptr));
        }

        public static Temporal? FromBaseTemp(long i, Temporal temp)
        {
            using var _held = MEOSHold.Of(temp);

            return MEOSFactory.WrapTemporal(Meos.TbigintFromBaseTemp(i, temp.Ptr));
        }

        public static Temporal? FromMFJSON(string str)
            => MEOSFactory.WrapTemporal(Meos.TbigintFromMfjson(str));

        public static Temporal? FromText(string str)
            => MEOSFactory.WrapTemporal(Meos.TbigintIn(str));

        public static Temporal? MergeAgg(TBigInt[] values)
        {
            using var _held = MEOSHold.Of([.. values]);

            IntPtr _state = IntPtr.Zero;
            foreach (var _v in values)
            {
                _state = Meos.TemporalMergeTransfn(_state, _v.Ptr);
            }

            return MEOSFactory.WrapTemporal(Meos.TemporalTaggFinalfn(_state));
        }

        public static Temporal? Sub(long i, Temporal tnumber)
        {
            using var _held = MEOSHold.Of(tnumber);

            return MEOSFactory.WrapTemporal(Meos.SubBigintTbigint(i, tnumber.Ptr));
        }

        public static Temporal? TAvg(TBigInt[] values)
        {
            using var _held = MEOSHold.Of([.. values]);

            IntPtr _state = IntPtr.Zero;
            foreach (var _v in values)
            {
                _state = Meos.TnumberTavgTransfn(_state, _v.Ptr);
            }

            return MEOSFactory.WrapTemporal(Meos.TnumberTavgFinalfn(_state));
        }

        public static Temporal? TCount(TBigInt[] values)
        {
            using var _held = MEOSHold.Of([.. values]);

            IntPtr _state = IntPtr.Zero;
            foreach (var _v in values)
            {
                _state = Meos.TemporalTcountTransfn(_state, _v.Ptr);
            }

            return MEOSFactory.WrapTemporal(Meos.TemporalTaggFinalfn(_state));
        }

        public static Temporal? TMaxAgg(TBigInt[] values)
        {
            using var _held = MEOSHold.Of([.. values]);

            IntPtr _state = IntPtr.Zero;
            foreach (var _v in values)
            {
                _state = Meos.TbigintTmaxTransfn(_state, _v.Ptr);
            }

            return MEOSFactory.WrapTemporal(Meos.TemporalTaggFinalfn(_state));
        }

        public static Temporal? TMinAgg(TBigInt[] values)
        {
            using var _held = MEOSHold.Of([.. values]);

            IntPtr _state = IntPtr.Zero;
            foreach (var _v in values)
            {
                _state = Meos.TbigintTminTransfn(_state, _v.Ptr);
            }

            return MEOSFactory.WrapTemporal(Meos.TemporalTaggFinalfn(_state));
        }

        public static Temporal? TSum(TBigInt[] values)
        {
            using var _held = MEOSHold.Of([.. values]);

            IntPtr _state = IntPtr.Zero;
            foreach (var _v in values)
            {
                _state = Meos.TbigintTsumTransfn(_state, _v.Ptr);
            }

            return MEOSFactory.WrapTemporal(Meos.TemporalTaggFinalfn(_state));
        }

        public static Temporal? WAvgAgg(TBigInt[] values, Interval interv)
        {
            using var _held = MEOSHold.Of([.. values]);

            IntPtr _interv = Marshal.AllocHGlobal(Marshal.SizeOf<Interval>());
            try
            {
                Marshal.StructureToPtr(interv, _interv, false);
                IntPtr _state = IntPtr.Zero;
                foreach (var _v in values)
                {
                    _state = Meos.TnumberWavgTransfn(_state, _v.Ptr, _interv);
                }

                return MEOSFactory.WrapTemporal(Meos.TnumberTavgFinalfn(_state));
            }
            finally
            {
                Marshal.FreeHGlobal(_interv);
            }
        }

        public static Temporal? WCount(TBigInt[] values, Interval interv)
        {
            using var _held = MEOSHold.Of([.. values]);

            IntPtr _interv = Marshal.AllocHGlobal(Marshal.SizeOf<Interval>());
            try
            {
                Marshal.StructureToPtr(interv, _interv, false);
                IntPtr _state = IntPtr.Zero;
                foreach (var _v in values)
                {
                    _state = Meos.TemporalWcountTransfn(_state, _v.Ptr, _interv);
                }

                return MEOSFactory.WrapTemporal(Meos.TemporalTaggFinalfn(_state));
            }
            finally
            {
                Marshal.FreeHGlobal(_interv);
            }
        }

        public static Temporal? WMax(TBigInt[] values, Interval interv)
        {
            using var _held = MEOSHold.Of([.. values]);

            IntPtr _interv = Marshal.AllocHGlobal(Marshal.SizeOf<Interval>());
            try
            {
                Marshal.StructureToPtr(interv, _interv, false);
                IntPtr _state = IntPtr.Zero;
                foreach (var _v in values)
                {
                    _state = Meos.TbigintWmaxTransfn(_state, _v.Ptr, _interv);
                }

                return MEOSFactory.WrapTemporal(Meos.TemporalTaggFinalfn(_state));
            }
            finally
            {
                Marshal.FreeHGlobal(_interv);
            }
        }

        public static Temporal? WMin(TBigInt[] values, Interval interv)
        {
            using var _held = MEOSHold.Of([.. values]);

            IntPtr _interv = Marshal.AllocHGlobal(Marshal.SizeOf<Interval>());
            try
            {
                Marshal.StructureToPtr(interv, _interv, false);
                IntPtr _state = IntPtr.Zero;
                foreach (var _v in values)
                {
                    _state = Meos.TbigintWminTransfn(_state, _v.Ptr, _interv);
                }

                return MEOSFactory.WrapTemporal(Meos.TemporalTaggFinalfn(_state));
            }
            finally
            {
                Marshal.FreeHGlobal(_interv);
            }
        }

        public static Temporal? WSum(TBigInt[] values, Interval interv)
        {
            using var _held = MEOSHold.Of([.. values]);

            IntPtr _interv = Marshal.AllocHGlobal(Marshal.SizeOf<Interval>());
            try
            {
                Marshal.StructureToPtr(interv, _interv, false);
                IntPtr _state = IntPtr.Zero;
                foreach (var _v in values)
                {
                    _state = Meos.TbigintWsumTransfn(_state, _v.Ptr, _interv);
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
