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
    /// <summary>The TBool class of the MEOS object model.</summary>
    [System.CodeDom.Compiler.GeneratedCode("MEOS.NET.ObjectGen", "0.1.0")]
    public class TBool : TAlpha
    {
        /// <summary>The value at <paramref name="ptr"/>, owned by
        /// <paramref name="owner"/>, or by a new owner releasing it with
        /// <c>meos_free</c> where none is given.</summary>
        internal TBool(IntPtr ptr, MEOSHandle? owner = null)
            : base(ptr, owner ?? new MEOSHandle(ptr, static p => Meos.MeosFree(p))) { }

        /// <summary>The text MEOS writes this value as.</summary>
        public override string ToString()
            => this.AsText(15);

        public int AEqual(bool b)
        {
            using var _held = MEOSHold.Of(this);

            return Meos.AlwaysEqTboolBool(this.Ptr, b);
        }

        public int? AEqual(TBool temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.AlwaysEqTemporalTemporal(this.Ptr, temp2?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int ANotEqual(bool b)
        {
            using var _held = MEOSHold.Of(this);

            return Meos.AlwaysNeTboolBool(this.Ptr, b);
        }

        public int? ANotEqual(TBool temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.AlwaysNeTemporalTemporal(this.Ptr, temp2?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? AOverlaps(TBool temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.AlwaysOverlapsTemporalTemporal(this.Ptr, temp2?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public bool Adjacent(TBool temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.AdjacentTemporalTemporal(this.Ptr, temp2?.Ptr ?? IntPtr.Zero);
        }

        public bool After(TBool temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.AfterTemporalTemporal(this.Ptr, temp2?.Ptr ?? IntPtr.Zero);
        }

        public int AlwaysEqual(bool b)
        {
            using var _held = MEOSHold.Of(this);

            return Meos.AlwaysEqTboolBool(this.Ptr, b);
        }

        public int? AlwaysEqual(TBool temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.AlwaysEqTemporalTemporal(this.Ptr, temp2?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int AlwaysNotEqual(bool b)
        {
            using var _held = MEOSHold.Of(this);

            return Meos.AlwaysNeTboolBool(this.Ptr, b);
        }

        public int? AlwaysNotEqual(TBool temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.AlwaysNeTemporalTemporal(this.Ptr, temp2?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? AlwaysOverlaps(TBool temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.AlwaysOverlapsTemporalTemporal(this.Ptr, temp2?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public Temporal? AtValue(bool b)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.TboolAtValue(this.Ptr, b));
        }

        public bool Before(TBool temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.BeforeTemporalTemporal(this.Ptr, temp2?.Ptr ?? IntPtr.Zero);
        }

        public bool Contained(TBool temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.ContainedTemporalTemporal(this.Ptr, temp2?.Ptr ?? IntPtr.Zero);
        }

        public bool Contains(TBool temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.ContainsTemporalTemporal(this.Ptr, temp2?.Ptr ?? IntPtr.Zero);
        }

        public int EEqual(bool b)
        {
            using var _held = MEOSHold.Of(this);

            return Meos.EverEqTboolBool(this.Ptr, b);
        }

        public int? EEqual(TBool temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.EverEqTemporalTemporal(this.Ptr, temp2?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int ENotEqual(bool b)
        {
            using var _held = MEOSHold.Of(this);

            return Meos.EverNeTboolBool(this.Ptr, b);
        }

        public int? ENotEqual(TBool temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.EverNeTemporalTemporal(this.Ptr, temp2?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? EOverlaps(TBool temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.EverOverlapsTemporalTemporal(this.Ptr, temp2?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public bool EndValue()
        {
            using var _held = MEOSHold.Of(this);

            return Meos.TboolEndValue(this.Ptr);
        }

        public int EverEqual(bool b)
        {
            using var _held = MEOSHold.Of(this);

            return Meos.EverEqTboolBool(this.Ptr, b);
        }

        public int? EverEqual(TBool temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.EverEqTemporalTemporal(this.Ptr, temp2?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int EverNotEqual(bool b)
        {
            using var _held = MEOSHold.Of(this);

            return Meos.EverNeTboolBool(this.Ptr, b);
        }

        public int? EverNotEqual(TBool temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.EverNeTemporalTemporal(this.Ptr, temp2?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? EverOverlaps(TBool temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.EverOverlapsTemporalTemporal(this.Ptr, temp2?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public Temporal? MinusValue(bool b)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.TboolMinusValue(this.Ptr, b));
        }

        public bool Overafter(TBool temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.OverafterTemporalTemporal(this.Ptr, temp2?.Ptr ?? IntPtr.Zero);
        }

        public bool Overbefore(TBool temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.OverbeforeTemporalTemporal(this.Ptr, temp2?.Ptr ?? IntPtr.Zero);
        }

        public bool Overlaps(TBool temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.OverlapsTemporalTemporal(this.Ptr, temp2?.Ptr ?? IntPtr.Zero);
        }

        public bool Same(TBool temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.SameTemporalTemporal(this.Ptr, temp2?.Ptr ?? IntPtr.Zero);
        }

        public bool StartValue()
        {
            using var _held = MEOSHold.Of(this);

            return Meos.TboolStartValue(this.Ptr);
        }

        public Temporal? TAnd(bool b)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.TandTboolBool(this.Ptr, b));
        }

        public Temporal? TAnd(TBool temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return MEOSFactory.WrapTemporal(Meos.TandTboolTbool(this.Ptr, temp2?.Ptr ?? IntPtr.Zero));
        }

        public Temporal? TEqual(bool b)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.TeqTboolBool(this.Ptr, b));
        }

        public Temporal? TEqual(TBool temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return MEOSFactory.WrapTemporal(Meos.TeqTemporalTemporal(this.Ptr, temp2?.Ptr ?? IntPtr.Zero));
        }

        public Temporal? TNot()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.TnotTbool(this.Ptr));
        }

        public Temporal? TNotEqual(bool b)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.TneTboolBool(this.Ptr, b));
        }

        public Temporal? TNotEqual(TBool temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return MEOSFactory.WrapTemporal(Meos.TneTemporalTemporal(this.Ptr, temp2?.Ptr ?? IntPtr.Zero));
        }

        public Temporal? TOr(bool b)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.TorTboolBool(this.Ptr, b));
        }

        public Temporal? TOr(TBool temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return MEOSFactory.WrapTemporal(Meos.TorTboolTbool(this.Ptr, temp2?.Ptr ?? IntPtr.Zero));
        }

        public Temporal? TemporalEqual(bool b)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.TeqTboolBool(this.Ptr, b));
        }

        public Temporal? TemporalEqual(TBool temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return MEOSFactory.WrapTemporal(Meos.TeqTemporalTemporal(this.Ptr, temp2?.Ptr ?? IntPtr.Zero));
        }

        public Temporal? TemporalNotEqual(bool b)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.TneTboolBool(this.Ptr, b));
        }

        public Temporal? TemporalNotEqual(TBool temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return MEOSFactory.WrapTemporal(Meos.TneTemporalTemporal(this.Ptr, temp2?.Ptr ?? IntPtr.Zero));
        }

        public List<TimeTBool> TimeSplit(Interval duration, DateTime torigin, bool border_inc, Text zone)
        {
            using var _held = MEOSHold.Of(this, zone);

            IntPtr _duration = Marshal.AllocHGlobal(Marshal.SizeOf<Interval>());
            try
            {
                Marshal.StructureToPtr(duration, _duration, false);
                var _answered = Meos.TemporalTimeSplit(this.Ptr, _duration, MEOSConvert.ToTimestampTz(torigin), border_inc, zone?.Ptr ?? IntPtr.Zero);

                var _p0 = MEOSFactory.WrapTemporalArray(_answered.Item1);
                var _p1 = MEOSConvert.ToDateTimeArray(_answered.Item2);
                var _rows = new List<TimeTBool>(_p1.Length);
                for (int _i = 0; _i < _p1.Length; _i++)
                {
                    _rows.Add(new TimeTBool(_p1[_i], (TBool?) _p0[_i]));
                }

                return _rows;
            }
            finally
            {
                Marshal.FreeHGlobal(_duration);
            }
        }

        public Temporal? ToTint()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.TboolToTint(this.Ptr));
        }

        public List<BoolTsTzSpanSet> Unnest()
        {
            using var _held = MEOSHold.Of(this);

            var _answered = Meos.TboolUnnest(this.Ptr);

            var _p0 = MEOSFactory.WrapSpanSetArray(_answered.Item1);
            var _p1 = _answered.Item2;
            var _rows = new List<BoolTsTzSpanSet>(_p1.Length);
            for (int _i = 0; _i < _p1.Length; _i++)
            {
                _rows.Add(new BoolTsTzSpanSet(_p1[_i], (TsTzSpanSet?) _p0[_i]));
            }

            return _rows;
        }

        public bool Value()
        {
            using var _held = MEOSHold.Of(this);

            return Meos.TboolValue(this.Ptr);
        }

        public bool? ValueAtTimestamp(DateTime t, bool strict)
        {
            using var _held = MEOSHold.Of(this);

            IntPtr _value = Marshal.AllocHGlobal(1);
            try
            {
                if (!Meos.TboolValueAtTimestamptz(this.Ptr, MEOSConvert.ToTimestampTz(t), strict, _value))
                {
                    return null;
                }

                return Marshal.ReadByte(_value) != 0;
            }
            finally
            {
                Marshal.FreeHGlobal(_value);
            }
        }

        public bool? ValueN(int n)
        {
            using var _held = MEOSHold.Of(this);

            IntPtr _result = Marshal.AllocHGlobal(1);
            try
            {
                if (!Meos.TboolValueN(this.Ptr, n, _result))
                {
                    return null;
                }

                return Marshal.ReadByte(_result) != 0;
            }
            finally
            {
                Marshal.FreeHGlobal(_result);
            }
        }

        public bool[] Values()
        {
            using var _held = MEOSHold.Of(this);

            return Meos.TboolValues(this.Ptr);
        }

        public SpanSet? WhenTrue()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapSpanSet(Meos.TboolWhenTrue(this.Ptr));
        }

        public static Temporal? AppendInstantAgg(TBool[] values, string interp, double maxdist, Interval maxt)
        {
            using var _held = MEOSHold.Of([.. values]);

            IntPtr _maxt = Marshal.AllocHGlobal(Marshal.SizeOf<Interval>());
            try
            {
                Marshal.StructureToPtr(maxt, _maxt, false);
                IntPtr _state = IntPtr.Zero;
                foreach (var _v in values)
                {
                    if (_v is null)
                    {
                        continue;
                    }

                    _state = Meos.TemporalAppTinstTransfn(_state, _v?.Ptr ?? IntPtr.Zero, Meos.InterptypeFromString(interp), maxdist, _maxt);
                }

                return MEOSFactory.WrapTemporal(Meos.TemporalAppendFinalfn(_state));
            }
            finally
            {
                Marshal.FreeHGlobal(_maxt);
            }
        }

        public static Temporal? AppendSequenceAgg(TBool[] values)
        {
            using var _held = MEOSHold.Of([.. values]);

            IntPtr _state = IntPtr.Zero;
            foreach (var _v in values)
            {
                if (_v is null)
                {
                    continue;
                }

                _state = Meos.TemporalAppTseqTransfn(_state, _v?.Ptr ?? IntPtr.Zero);
            }

            return MEOSFactory.WrapTemporal(Meos.TemporalAppendFinalfn(_state));
        }

        public static Span? Extent(TBool[] values)
        {
            using var _held = MEOSHold.Of([.. values]);

            IntPtr _state = IntPtr.Zero;
            foreach (var _v in values)
            {
                if (_v is null)
                {
                    continue;
                }

                _state = Meos.TemporalExtentTransfn(_state, _v?.Ptr ?? IntPtr.Zero);
            }

            return MEOSFactory.WrapSpan(_state);
        }

        public static TBool? FromBaseTemp(bool b, Temporal temp)
        {
            using var _held = MEOSHold.Of(temp);

            return (TBool?) MEOSFactory.WrapTemporal(Meos.TboolFromBaseTemp(b, temp?.Ptr ?? IntPtr.Zero));
        }

        public static TBool? FromMFJSON(string str)
            => (TBool?) MEOSFactory.WrapTemporal(Meos.TboolFromMfjson(str));

        public static TBool? FromText(string str)
            => (TBool?) MEOSFactory.WrapTemporal(Meos.TboolIn(str));

        public static Temporal? MergeAgg(TBool[] values)
        {
            using var _held = MEOSHold.Of([.. values]);

            IntPtr _state = IntPtr.Zero;
            foreach (var _v in values)
            {
                if (_v is null)
                {
                    continue;
                }

                _state = Meos.TemporalMergeTransfn(_state, _v?.Ptr ?? IntPtr.Zero);
            }

            return MEOSFactory.WrapTemporal(Meos.TemporalTaggFinalfn(_state));
        }

        public static Temporal? TAndAgg(TBool[] values)
        {
            using var _held = MEOSHold.Of([.. values]);

            IntPtr _state = IntPtr.Zero;
            foreach (var _v in values)
            {
                if (_v is null)
                {
                    continue;
                }

                _state = Meos.TboolTandTransfn(_state, _v?.Ptr ?? IntPtr.Zero);
            }

            return MEOSFactory.WrapTemporal(Meos.TemporalTaggFinalfn(_state));
        }

        public static Temporal? TCount(TBool[] values)
        {
            using var _held = MEOSHold.Of([.. values]);

            IntPtr _state = IntPtr.Zero;
            foreach (var _v in values)
            {
                if (_v is null)
                {
                    continue;
                }

                _state = Meos.TemporalTcountTransfn(_state, _v?.Ptr ?? IntPtr.Zero);
            }

            return MEOSFactory.WrapTemporal(Meos.TemporalTaggFinalfn(_state));
        }

        public static Temporal? TOrAgg(TBool[] values)
        {
            using var _held = MEOSHold.Of([.. values]);

            IntPtr _state = IntPtr.Zero;
            foreach (var _v in values)
            {
                if (_v is null)
                {
                    continue;
                }

                _state = Meos.TboolTorTransfn(_state, _v?.Ptr ?? IntPtr.Zero);
            }

            return MEOSFactory.WrapTemporal(Meos.TemporalTaggFinalfn(_state));
        }

        public static TemporalStats? TemporalStats(TBool[] values, int nbins)
        {
            using var _held = MEOSHold.Of([.. values]);

            IntPtr _state = IntPtr.Zero;
            foreach (var _v in values)
            {
                if (_v is null)
                {
                    continue;
                }

                _state = Meos.TemporalStatsTransfn(_state, _v?.Ptr ?? IntPtr.Zero, nbins);
            }

            return MEOSFactory.WrapTemporalStats(Meos.TemporalStatsFinalfn(_state));
        }

    }
}
