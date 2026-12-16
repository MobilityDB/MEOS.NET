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

        public int AEqual(Text txt)
        {
            using var _held = MEOSHold.Of(this, txt);

            return Meos.AlwaysEqTtextText(this.Ptr, txt.Ptr);
        }

        public int? AEqual(TText temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.AlwaysEqTemporalTemporal(this.Ptr, temp2.Ptr) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int AGreaterEqual(Text txt)
        {
            using var _held = MEOSHold.Of(this, txt);

            return Meos.AlwaysGeTtextText(this.Ptr, txt.Ptr);
        }

        public int? AGreaterEqual(TText temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.AlwaysGeTemporalTemporal(this.Ptr, temp2.Ptr) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int AGreaterThan(Text txt)
        {
            using var _held = MEOSHold.Of(this, txt);

            return Meos.AlwaysGtTtextText(this.Ptr, txt.Ptr);
        }

        public int? AGreaterThan(TText temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.AlwaysGtTemporalTemporal(this.Ptr, temp2.Ptr) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int ALessEqual(Text txt)
        {
            using var _held = MEOSHold.Of(this, txt);

            return Meos.AlwaysLeTtextText(this.Ptr, txt.Ptr);
        }

        public int? ALessEqual(TText temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.AlwaysLeTemporalTemporal(this.Ptr, temp2.Ptr) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int ALessThan(Text txt)
        {
            using var _held = MEOSHold.Of(this, txt);

            return Meos.AlwaysLtTtextText(this.Ptr, txt.Ptr);
        }

        public int? ALessThan(TText temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.AlwaysLtTemporalTemporal(this.Ptr, temp2.Ptr) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int ANotEqual(Text txt)
        {
            using var _held = MEOSHold.Of(this, txt);

            return Meos.AlwaysNeTtextText(this.Ptr, txt.Ptr);
        }

        public int? ANotEqual(TText temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.AlwaysNeTemporalTemporal(this.Ptr, temp2.Ptr) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? AOverlaps(TText temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.AlwaysOverlapsTemporalTemporal(this.Ptr, temp2.Ptr) switch { < 0 => (int?) null, var _answered => _answered };
        }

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

        public int AlwaysEqual(Text txt)
        {
            using var _held = MEOSHold.Of(this, txt);

            return Meos.AlwaysEqTtextText(this.Ptr, txt.Ptr);
        }

        public int? AlwaysEqual(TText temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.AlwaysEqTemporalTemporal(this.Ptr, temp2.Ptr) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int AlwaysGreaterEqual(Text txt)
        {
            using var _held = MEOSHold.Of(this, txt);

            return Meos.AlwaysGeTtextText(this.Ptr, txt.Ptr);
        }

        public int? AlwaysGreaterEqual(TText temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.AlwaysGeTemporalTemporal(this.Ptr, temp2.Ptr) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int AlwaysGreaterThan(Text txt)
        {
            using var _held = MEOSHold.Of(this, txt);

            return Meos.AlwaysGtTtextText(this.Ptr, txt.Ptr);
        }

        public int? AlwaysGreaterThan(TText temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.AlwaysGtTemporalTemporal(this.Ptr, temp2.Ptr) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int AlwaysLessEqual(Text txt)
        {
            using var _held = MEOSHold.Of(this, txt);

            return Meos.AlwaysLeTtextText(this.Ptr, txt.Ptr);
        }

        public int? AlwaysLessEqual(TText temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.AlwaysLeTemporalTemporal(this.Ptr, temp2.Ptr) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int AlwaysLessThan(Text txt)
        {
            using var _held = MEOSHold.Of(this, txt);

            return Meos.AlwaysLtTtextText(this.Ptr, txt.Ptr);
        }

        public int? AlwaysLessThan(TText temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.AlwaysLtTemporalTemporal(this.Ptr, temp2.Ptr) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int AlwaysNotEqual(Text txt)
        {
            using var _held = MEOSHold.Of(this, txt);

            return Meos.AlwaysNeTtextText(this.Ptr, txt.Ptr);
        }

        public int? AlwaysNotEqual(TText temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.AlwaysNeTemporalTemporal(this.Ptr, temp2.Ptr) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? AlwaysOverlaps(TText temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.AlwaysOverlapsTemporalTemporal(this.Ptr, temp2.Ptr) switch { < 0 => (int?) null, var _answered => _answered };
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

        public int EEqual(Text txt)
        {
            using var _held = MEOSHold.Of(this, txt);

            return Meos.EverEqTtextText(this.Ptr, txt.Ptr);
        }

        public int? EEqual(TText temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.EverEqTemporalTemporal(this.Ptr, temp2.Ptr) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int EGreaterEqual(Text txt)
        {
            using var _held = MEOSHold.Of(this, txt);

            return Meos.EverGeTtextText(this.Ptr, txt.Ptr);
        }

        public int? EGreaterEqual(TText temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.EverGeTemporalTemporal(this.Ptr, temp2.Ptr) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int EGreaterThan(Text txt)
        {
            using var _held = MEOSHold.Of(this, txt);

            return Meos.EverGtTtextText(this.Ptr, txt.Ptr);
        }

        public int? EGreaterThan(TText temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.EverGtTemporalTemporal(this.Ptr, temp2.Ptr) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int ELessEqual(Text txt)
        {
            using var _held = MEOSHold.Of(this, txt);

            return Meos.EverLeTtextText(this.Ptr, txt.Ptr);
        }

        public int? ELessEqual(TText temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.EverLeTemporalTemporal(this.Ptr, temp2.Ptr) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int ELessThan(Text txt)
        {
            using var _held = MEOSHold.Of(this, txt);

            return Meos.EverLtTtextText(this.Ptr, txt.Ptr);
        }

        public int? ELessThan(TText temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.EverLtTemporalTemporal(this.Ptr, temp2.Ptr) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int ENotEqual(Text txt)
        {
            using var _held = MEOSHold.Of(this, txt);

            return Meos.EverNeTtextText(this.Ptr, txt.Ptr);
        }

        public int? ENotEqual(TText temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.EverNeTemporalTemporal(this.Ptr, temp2.Ptr) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? EOverlaps(TText temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.EverOverlapsTemporalTemporal(this.Ptr, temp2.Ptr) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public Text? EndValue()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapText(Meos.TtextEndValue(this.Ptr));
        }

        public int EverEqual(Text txt)
        {
            using var _held = MEOSHold.Of(this, txt);

            return Meos.EverEqTtextText(this.Ptr, txt.Ptr);
        }

        public int? EverEqual(TText temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.EverEqTemporalTemporal(this.Ptr, temp2.Ptr) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int EverGreaterEqual(Text txt)
        {
            using var _held = MEOSHold.Of(this, txt);

            return Meos.EverGeTtextText(this.Ptr, txt.Ptr);
        }

        public int? EverGreaterEqual(TText temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.EverGeTemporalTemporal(this.Ptr, temp2.Ptr) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int EverGreaterThan(Text txt)
        {
            using var _held = MEOSHold.Of(this, txt);

            return Meos.EverGtTtextText(this.Ptr, txt.Ptr);
        }

        public int? EverGreaterThan(TText temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.EverGtTemporalTemporal(this.Ptr, temp2.Ptr) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int EverLessEqual(Text txt)
        {
            using var _held = MEOSHold.Of(this, txt);

            return Meos.EverLeTtextText(this.Ptr, txt.Ptr);
        }

        public int? EverLessEqual(TText temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.EverLeTemporalTemporal(this.Ptr, temp2.Ptr) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int EverLessThan(Text txt)
        {
            using var _held = MEOSHold.Of(this, txt);

            return Meos.EverLtTtextText(this.Ptr, txt.Ptr);
        }

        public int? EverLessThan(TText temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.EverLtTemporalTemporal(this.Ptr, temp2.Ptr) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int EverNotEqual(Text txt)
        {
            using var _held = MEOSHold.Of(this, txt);

            return Meos.EverNeTtextText(this.Ptr, txt.Ptr);
        }

        public int? EverNotEqual(TText temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.EverNeTemporalTemporal(this.Ptr, temp2.Ptr) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? EverOverlaps(TText temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.EverOverlapsTemporalTemporal(this.Ptr, temp2.Ptr) switch { < 0 => (int?) null, var _answered => _answered };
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

        public Temporal? TConcat(Text txt)
        {
            using var _held = MEOSHold.Of(this, txt);

            return MEOSFactory.WrapTemporal(Meos.TextcatTtextText(this.Ptr, txt.Ptr));
        }

        public Temporal? TConcat(TText temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return MEOSFactory.WrapTemporal(Meos.TextcatTtextTtext(this.Ptr, temp2.Ptr));
        }

        public Temporal? TEqual(Text txt)
        {
            using var _held = MEOSHold.Of(this, txt);

            return MEOSFactory.WrapTemporal(Meos.TeqTtextText(this.Ptr, txt.Ptr));
        }

        public Temporal? TEqual(TText temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return MEOSFactory.WrapTemporal(Meos.TeqTemporalTemporal(this.Ptr, temp2.Ptr));
        }

        public Temporal? TGreaterEqual(Text txt)
        {
            using var _held = MEOSHold.Of(this, txt);

            return MEOSFactory.WrapTemporal(Meos.TgeTtextText(this.Ptr, txt.Ptr));
        }

        public Temporal? TGreaterEqual(TText temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return MEOSFactory.WrapTemporal(Meos.TgeTemporalTemporal(this.Ptr, temp2.Ptr));
        }

        public Temporal? TGreaterThan(Text txt)
        {
            using var _held = MEOSHold.Of(this, txt);

            return MEOSFactory.WrapTemporal(Meos.TgtTtextText(this.Ptr, txt.Ptr));
        }

        public Temporal? TGreaterThan(TText temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return MEOSFactory.WrapTemporal(Meos.TgtTemporalTemporal(this.Ptr, temp2.Ptr));
        }

        public Temporal? TLessEqual(Text txt)
        {
            using var _held = MEOSHold.Of(this, txt);

            return MEOSFactory.WrapTemporal(Meos.TleTtextText(this.Ptr, txt.Ptr));
        }

        public Temporal? TLessEqual(TText temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return MEOSFactory.WrapTemporal(Meos.TleTemporalTemporal(this.Ptr, temp2.Ptr));
        }

        public Temporal? TLessThan(Text txt)
        {
            using var _held = MEOSHold.Of(this, txt);

            return MEOSFactory.WrapTemporal(Meos.TltTtextText(this.Ptr, txt.Ptr));
        }

        public Temporal? TLessThan(TText temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return MEOSFactory.WrapTemporal(Meos.TltTemporalTemporal(this.Ptr, temp2.Ptr));
        }

        public Temporal? TNotEqual(Text txt)
        {
            using var _held = MEOSHold.Of(this, txt);

            return MEOSFactory.WrapTemporal(Meos.TneTtextText(this.Ptr, txt.Ptr));
        }

        public Temporal? TNotEqual(TText temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return MEOSFactory.WrapTemporal(Meos.TneTemporalTemporal(this.Ptr, temp2.Ptr));
        }

        public Temporal? TemporalEqual(Text txt)
        {
            using var _held = MEOSHold.Of(this, txt);

            return MEOSFactory.WrapTemporal(Meos.TeqTtextText(this.Ptr, txt.Ptr));
        }

        public Temporal? TemporalEqual(TText temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return MEOSFactory.WrapTemporal(Meos.TeqTemporalTemporal(this.Ptr, temp2.Ptr));
        }

        public Temporal? TemporalGreaterEqual(Text txt)
        {
            using var _held = MEOSHold.Of(this, txt);

            return MEOSFactory.WrapTemporal(Meos.TgeTtextText(this.Ptr, txt.Ptr));
        }

        public Temporal? TemporalGreaterEqual(TText temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return MEOSFactory.WrapTemporal(Meos.TgeTemporalTemporal(this.Ptr, temp2.Ptr));
        }

        public Temporal? TemporalGreaterThan(Text txt)
        {
            using var _held = MEOSHold.Of(this, txt);

            return MEOSFactory.WrapTemporal(Meos.TgtTtextText(this.Ptr, txt.Ptr));
        }

        public Temporal? TemporalGreaterThan(TText temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return MEOSFactory.WrapTemporal(Meos.TgtTemporalTemporal(this.Ptr, temp2.Ptr));
        }

        public Temporal? TemporalLessEqual(Text txt)
        {
            using var _held = MEOSHold.Of(this, txt);

            return MEOSFactory.WrapTemporal(Meos.TleTtextText(this.Ptr, txt.Ptr));
        }

        public Temporal? TemporalLessEqual(TText temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return MEOSFactory.WrapTemporal(Meos.TleTemporalTemporal(this.Ptr, temp2.Ptr));
        }

        public Temporal? TemporalLessThan(Text txt)
        {
            using var _held = MEOSHold.Of(this, txt);

            return MEOSFactory.WrapTemporal(Meos.TltTtextText(this.Ptr, txt.Ptr));
        }

        public Temporal? TemporalLessThan(TText temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return MEOSFactory.WrapTemporal(Meos.TltTemporalTemporal(this.Ptr, temp2.Ptr));
        }

        public Temporal? TemporalNotEqual(Text txt)
        {
            using var _held = MEOSHold.Of(this, txt);

            return MEOSFactory.WrapTemporal(Meos.TneTtextText(this.Ptr, txt.Ptr));
        }

        public Temporal? TemporalNotEqual(TText temp2)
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

        public static Span? Extent(TText[] values)
        {
            using var _held = MEOSHold.Of([.. values]);

            IntPtr _state = IntPtr.Zero;
            foreach (var _v in values)
            {
                _state = Meos.TemporalExtentTransfn(_state, _v.Ptr);
            }

            return MEOSFactory.WrapSpan(_state);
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
