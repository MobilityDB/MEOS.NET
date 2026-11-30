#nullable enable

using System.Runtime.InteropServices;

using MEOS.NET.Enums;
using MEOS.NET.Functions;
using MEOS.NET.Structures;

namespace MEOS.NET.Types
{
    /// <summary>The TText class of the MEOS object model.</summary>
    [System.CodeDom.Compiler.GeneratedCode("MEOS.NET.ObjectGen", "0.1.0")]
    public class TText : TAlpha
    {
        internal TText(IntPtr ptr, MEOSHandle? owner = null) : base(ptr, owner) { }

        /// <summary>The text MEOS writes this value as.</summary>
        public override string ToString()
            => this.AsText(15);

        public bool Adjacent(TText temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.AdjacentTemporalTemporal(this.Ptr, temp2.Ptr);
        }

        public bool After(TText temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.AfterTemporalTemporal(this.Ptr, temp2.Ptr);
        }

        public int AlwaysEq(Text txt)
        {
            using var _held = MEOSHold.Of(this, txt);

            return Meos.AlwaysEqTtextText(this.Ptr, txt.Ptr);
        }

        public int AlwaysEq(TText temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.AlwaysEqTemporalTemporal(this.Ptr, temp2.Ptr);
        }

        public int AlwaysGe(Text txt)
        {
            using var _held = MEOSHold.Of(this, txt);

            return Meos.AlwaysGeTtextText(this.Ptr, txt.Ptr);
        }

        public int AlwaysGe(TText temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.AlwaysGeTemporalTemporal(this.Ptr, temp2.Ptr);
        }

        public int AlwaysGt(Text txt)
        {
            using var _held = MEOSHold.Of(this, txt);

            return Meos.AlwaysGtTtextText(this.Ptr, txt.Ptr);
        }

        public int AlwaysGt(TText temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.AlwaysGtTemporalTemporal(this.Ptr, temp2.Ptr);
        }

        public int AlwaysLe(Text txt)
        {
            using var _held = MEOSHold.Of(this, txt);

            return Meos.AlwaysLeTtextText(this.Ptr, txt.Ptr);
        }

        public int AlwaysLe(TText temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.AlwaysLeTemporalTemporal(this.Ptr, temp2.Ptr);
        }

        public int AlwaysLt(Text txt)
        {
            using var _held = MEOSHold.Of(this, txt);

            return Meos.AlwaysLtTtextText(this.Ptr, txt.Ptr);
        }

        public int AlwaysLt(TText temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.AlwaysLtTemporalTemporal(this.Ptr, temp2.Ptr);
        }

        public int AlwaysNe(Text txt)
        {
            using var _held = MEOSHold.Of(this, txt);

            return Meos.AlwaysNeTtextText(this.Ptr, txt.Ptr);
        }

        public int AlwaysNe(TText temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.AlwaysNeTemporalTemporal(this.Ptr, temp2.Ptr);
        }

        public int AlwaysOverlaps(TText temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.AlwaysOverlapsTemporalTemporal(this.Ptr, temp2.Ptr);
        }

        public Temporal? AtValue(Text txt)
        {
            using var _held = MEOSHold.Of(this, txt);

            return MEOSFactory.WrapTemporal(Meos.TtextAtValue(this.Ptr, txt.Ptr));
        }

        public bool Before(TText temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.BeforeTemporalTemporal(this.Ptr, temp2.Ptr);
        }

        public bool Contained(TText temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.ContainedTemporalTemporal(this.Ptr, temp2.Ptr);
        }

        public bool Contains(TText temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.ContainsTemporalTemporal(this.Ptr, temp2.Ptr);
        }

        public Text? EndValue()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapText(Meos.TtextEndValue(this.Ptr));
        }

        public int EverEq(Text txt)
        {
            using var _held = MEOSHold.Of(this, txt);

            return Meos.EverEqTtextText(this.Ptr, txt.Ptr);
        }

        public int EverEq(TText temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.EverEqTemporalTemporal(this.Ptr, temp2.Ptr);
        }

        public int EverGe(Text txt)
        {
            using var _held = MEOSHold.Of(this, txt);

            return Meos.EverGeTtextText(this.Ptr, txt.Ptr);
        }

        public int EverGe(TText temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.EverGeTemporalTemporal(this.Ptr, temp2.Ptr);
        }

        public int EverGt(Text txt)
        {
            using var _held = MEOSHold.Of(this, txt);

            return Meos.EverGtTtextText(this.Ptr, txt.Ptr);
        }

        public int EverGt(TText temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.EverGtTemporalTemporal(this.Ptr, temp2.Ptr);
        }

        public int EverLe(Text txt)
        {
            using var _held = MEOSHold.Of(this, txt);

            return Meos.EverLeTtextText(this.Ptr, txt.Ptr);
        }

        public int EverLe(TText temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.EverLeTemporalTemporal(this.Ptr, temp2.Ptr);
        }

        public int EverLt(Text txt)
        {
            using var _held = MEOSHold.Of(this, txt);

            return Meos.EverLtTtextText(this.Ptr, txt.Ptr);
        }

        public int EverLt(TText temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.EverLtTemporalTemporal(this.Ptr, temp2.Ptr);
        }

        public int EverNe(Text txt)
        {
            using var _held = MEOSHold.Of(this, txt);

            return Meos.EverNeTtextText(this.Ptr, txt.Ptr);
        }

        public int EverNe(TText temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.EverNeTemporalTemporal(this.Ptr, temp2.Ptr);
        }

        public int EverOverlaps(TText temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.EverOverlapsTemporalTemporal(this.Ptr, temp2.Ptr);
        }

        public Temporal? Initcap()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.TtextInitcap(this.Ptr));
        }

        public Temporal? Lower()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.TtextLower(this.Ptr));
        }

        public Text? MaxValue()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapText(Meos.TtextMaxValue(this.Ptr));
        }

        public Text? MinValue()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapText(Meos.TtextMinValue(this.Ptr));
        }

        public Temporal? MinusValue(Text txt)
        {
            using var _held = MEOSHold.Of(this, txt);

            return MEOSFactory.WrapTemporal(Meos.TtextMinusValue(this.Ptr, txt.Ptr));
        }

        public bool Overafter(TText temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.OverafterTemporalTemporal(this.Ptr, temp2.Ptr);
        }

        public bool Overbefore(TText temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.OverbeforeTemporalTemporal(this.Ptr, temp2.Ptr);
        }

        public bool Overlaps(TText temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.OverlapsTemporalTemporal(this.Ptr, temp2.Ptr);
        }

        public bool Same(TText temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.SameTemporalTemporal(this.Ptr, temp2.Ptr);
        }

        public Text? StartValue()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapText(Meos.TtextStartValue(this.Ptr));
        }

        public Temporal? Teq(Text txt)
        {
            using var _held = MEOSHold.Of(this, txt);

            return MEOSFactory.WrapTemporal(Meos.TeqTtextText(this.Ptr, txt.Ptr));
        }

        public Temporal? Teq(TText temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return MEOSFactory.WrapTemporal(Meos.TeqTemporalTemporal(this.Ptr, temp2.Ptr));
        }

        public Temporal? Textcat(Text txt)
        {
            using var _held = MEOSHold.Of(this, txt);

            return MEOSFactory.WrapTemporal(Meos.TextcatTtextText(this.Ptr, txt.Ptr));
        }

        public Temporal? Textcat(TText temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return MEOSFactory.WrapTemporal(Meos.TextcatTtextTtext(this.Ptr, temp2.Ptr));
        }

        public Temporal? Tge(Text txt)
        {
            using var _held = MEOSHold.Of(this, txt);

            return MEOSFactory.WrapTemporal(Meos.TgeTtextText(this.Ptr, txt.Ptr));
        }

        public Temporal? Tge(TText temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return MEOSFactory.WrapTemporal(Meos.TgeTemporalTemporal(this.Ptr, temp2.Ptr));
        }

        public Temporal? Tgt(Text txt)
        {
            using var _held = MEOSHold.Of(this, txt);

            return MEOSFactory.WrapTemporal(Meos.TgtTtextText(this.Ptr, txt.Ptr));
        }

        public Temporal? Tgt(TText temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return MEOSFactory.WrapTemporal(Meos.TgtTemporalTemporal(this.Ptr, temp2.Ptr));
        }

        public Temporal? Tle(Text txt)
        {
            using var _held = MEOSHold.Of(this, txt);

            return MEOSFactory.WrapTemporal(Meos.TleTtextText(this.Ptr, txt.Ptr));
        }

        public Temporal? Tle(TText temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return MEOSFactory.WrapTemporal(Meos.TleTemporalTemporal(this.Ptr, temp2.Ptr));
        }

        public Temporal? Tlt(Text txt)
        {
            using var _held = MEOSHold.Of(this, txt);

            return MEOSFactory.WrapTemporal(Meos.TltTtextText(this.Ptr, txt.Ptr));
        }

        public Temporal? Tlt(TText temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return MEOSFactory.WrapTemporal(Meos.TltTemporalTemporal(this.Ptr, temp2.Ptr));
        }

        public Temporal? Tne(Text txt)
        {
            using var _held = MEOSHold.Of(this, txt);

            return MEOSFactory.WrapTemporal(Meos.TneTtextText(this.Ptr, txt.Ptr));
        }

        public Temporal? Tne(TText temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return MEOSFactory.WrapTemporal(Meos.TneTemporalTemporal(this.Ptr, temp2.Ptr));
        }

        public Temporal? ToTjsonb()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.TtextToTjsonb(this.Ptr));
        }

        public (SpanSet?[], Text?[]) Unnest()
        {
            using var _held = MEOSHold.Of(this);

            var _answered = Meos.TtextUnnest(this.Ptr);

            return (MEOSFactory.WrapSpanSetArray(_answered.Item1), MEOSFactory.WrapTextArray(_answered.Item2));
        }

        public Temporal? Upper()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.TtextUpper(this.Ptr));
        }

        public Text? Value()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapText(Meos.TtextValue(this.Ptr));
        }

        public Text? ValueAtTimestamptz(DateTime t, bool strict)
        {
            using var _held = MEOSHold.Of(this);

            IntPtr _value = Marshal.AllocHGlobal(8);
            try
            {
                if (!Meos.TtextValueAtTimestamptz(this.Ptr, MEOSConvert.ToTimestampTz(t), strict, _value))
                {
                    return null;
                }

                return MEOSFactory.WrapText(Marshal.ReadIntPtr(_value));
            }
            finally
            {
                Marshal.FreeHGlobal(_value);
            }
        }

        public Text? ValueN(int n)
        {
            using var _held = MEOSHold.Of(this);

            IntPtr _result = Marshal.AllocHGlobal(8);
            try
            {
                if (!Meos.TtextValueN(this.Ptr, n, _result))
                {
                    return null;
                }

                return MEOSFactory.WrapText(Marshal.ReadIntPtr(_result));
            }
            finally
            {
                Marshal.FreeHGlobal(_result);
            }
        }

        public Text?[] Values()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTextArray(Meos.TtextValues(this.Ptr));
        }

        public static Temporal? AppendInstantAgg(TText[] values, string interp, double maxdist, Interval maxt)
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

        public static Temporal? AppendSequenceAgg(TText[] values)
        {
            using var _held = MEOSHold.Of([.. values]);

            IntPtr _state = IntPtr.Zero;
            foreach (var _v in values)
            {
                _state = Meos.TemporalAppTseqTransfn(_state, _v.Ptr);
            }

            return MEOSFactory.WrapTemporal(Meos.TemporalAppendFinalfn(_state));
        }

        public static Temporal? FromBaseTemp(Text txt, Temporal temp)
        {
            using var _held = MEOSHold.Of(txt, temp);

            return MEOSFactory.WrapTemporal(Meos.TtextFromBaseTemp(txt.Ptr, temp.Ptr));
        }

        public static Temporal? FromMFJSON(string str)
            => MEOSFactory.WrapTemporal(Meos.TtextFromMfjson(str));

        public static Temporal? FromText(string str)
            => MEOSFactory.WrapTemporal(Meos.TtextIn(str));

        public static Temporal? MergeAgg(TText[] values)
        {
            using var _held = MEOSHold.Of([.. values]);

            IntPtr _state = IntPtr.Zero;
            foreach (var _v in values)
            {
                _state = Meos.TemporalMergeTransfn(_state, _v.Ptr);
            }

            return MEOSFactory.WrapTemporal(Meos.TemporalTaggFinalfn(_state));
        }

        public static Temporal? TCount(TText[] values)
        {
            using var _held = MEOSHold.Of([.. values]);

            IntPtr _state = IntPtr.Zero;
            foreach (var _v in values)
            {
                _state = Meos.TemporalTcountTransfn(_state, _v.Ptr);
            }

            return MEOSFactory.WrapTemporal(Meos.TemporalTaggFinalfn(_state));
        }

        public static Temporal? TMaxAgg(TText[] values)
        {
            using var _held = MEOSHold.Of([.. values]);

            IntPtr _state = IntPtr.Zero;
            foreach (var _v in values)
            {
                _state = Meos.TtextTmaxTransfn(_state, _v.Ptr);
            }

            return MEOSFactory.WrapTemporal(Meos.TemporalTaggFinalfn(_state));
        }

        public static Temporal? TMinAgg(TText[] values)
        {
            using var _held = MEOSHold.Of([.. values]);

            IntPtr _state = IntPtr.Zero;
            foreach (var _v in values)
            {
                _state = Meos.TtextTminTransfn(_state, _v.Ptr);
            }

            return MEOSFactory.WrapTemporal(Meos.TemporalTaggFinalfn(_state));
        }

    }
}
