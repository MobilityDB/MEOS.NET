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
    /// <summary>The TS2Cell class of the MEOS object model.</summary>
    [System.CodeDom.Compiler.GeneratedCode("MEOS.NET.ObjectGen", "0.1.0")]
    public class TS2Cell : TCellIndex
    {
        /// <summary>The value at <paramref name="ptr"/>, owned by
        /// <paramref name="owner"/>, or by a new owner releasing it with
        /// <c>meos_free</c> where none is given.</summary>
        internal TS2Cell(IntPtr ptr, MEOSHandle? owner = null)
            : base(ptr, owner ?? new MEOSHandle(ptr, static p => Meos.MeosFree(p))) { }

        /// <summary>The text MEOS writes this value as.</summary>
        public override string ToString()
            => this.AsText(15);

        public int? AEqual(S2CellSet cells)
        {
            using var _held = MEOSHold.Of(this, cells);

            return Meos.AlwaysEqTs2cellS2cellset(this.Ptr, cells?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int AEqual(S2Cell cell)
        {
            using var _held = MEOSHold.Of(this);

            return Meos.AlwaysEqTs2cellS2cell(this.Ptr, cell.value);
        }

        public int AEqual(TS2Cell temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.AlwaysEqTs2cellTs2cell(this.Ptr, temp2?.Ptr ?? IntPtr.Zero);
        }

        public int ANotEqual(S2Cell cell)
        {
            using var _held = MEOSHold.Of(this);

            return Meos.AlwaysNeTs2cellS2cell(this.Ptr, cell.value);
        }

        public int ANotEqual(TS2Cell temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.AlwaysNeTs2cellTs2cell(this.Ptr, temp2?.Ptr ?? IntPtr.Zero);
        }

        public bool Above(TS2Cell temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.AboveTspatialTspatial(this.Ptr, temp2?.Ptr ?? IntPtr.Zero);
        }

        public bool Adjacent(TS2Cell temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.AdjacentTspatialTspatial(this.Ptr, temp2?.Ptr ?? IntPtr.Zero);
        }

        public bool After(TS2Cell temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.AfterTspatialTspatial(this.Ptr, temp2?.Ptr ?? IntPtr.Zero);
        }

        public int? AlwaysEqual(S2CellSet cells)
        {
            using var _held = MEOSHold.Of(this, cells);

            return Meos.AlwaysEqTs2cellS2cellset(this.Ptr, cells?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int AlwaysEqual(S2Cell cell)
        {
            using var _held = MEOSHold.Of(this);

            return Meos.AlwaysEqTs2cellS2cell(this.Ptr, cell.value);
        }

        public int AlwaysEqual(TS2Cell temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.AlwaysEqTs2cellTs2cell(this.Ptr, temp2?.Ptr ?? IntPtr.Zero);
        }

        public int AlwaysNotEqual(S2Cell cell)
        {
            using var _held = MEOSHold.Of(this);

            return Meos.AlwaysNeTs2cellS2cell(this.Ptr, cell.value);
        }

        public int AlwaysNotEqual(TS2Cell temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.AlwaysNeTs2cellTs2cell(this.Ptr, temp2?.Ptr ?? IntPtr.Zero);
        }

        public Temporal? AtValue(S2Cell cell)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.Ts2cellAtValue(this.Ptr, cell.value));
        }

        public bool Before(TS2Cell temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.BeforeTspatialTspatial(this.Ptr, temp2?.Ptr ?? IntPtr.Zero);
        }

        public bool Below(TS2Cell temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.BelowTspatialTspatial(this.Ptr, temp2?.Ptr ?? IntPtr.Zero);
        }

        public Temporal? CellToToken()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.Ts2cellCellToToken(this.Ptr));
        }

        public bool Contained(TS2Cell temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.ContainedTspatialTspatial(this.Ptr, temp2?.Ptr ?? IntPtr.Zero);
        }

        public bool Contains(TS2Cell temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.ContainsTspatialTspatial(this.Ptr, temp2?.Ptr ?? IntPtr.Zero);
        }

        public int? EDwithin(Geography gs, double dist, bool spheroid)
        {
            using var _held = MEOSHold.Of(this, gs);

            return Meos.EdwithinTgeoGeo(this.Ptr, gs?.Ptr ?? IntPtr.Zero, dist, spheroid) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? EDwithin(TS2Cell temp2, double dist, bool spheroid)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.EdwithinTgeoTgeo(this.Ptr, temp2?.Ptr ?? IntPtr.Zero, dist, spheroid) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? EEqual(S2CellSet cells)
        {
            using var _held = MEOSHold.Of(this, cells);

            return Meos.EverEqTs2cellS2cellset(this.Ptr, cells?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int EEqual(S2Cell cell)
        {
            using var _held = MEOSHold.Of(this);

            return Meos.EverEqTs2cellS2cell(this.Ptr, cell.value);
        }

        public int EEqual(TS2Cell temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.EverEqTs2cellTs2cell(this.Ptr, temp2?.Ptr ?? IntPtr.Zero);
        }

        public int? EIntersects(Geography gs)
        {
            using var _held = MEOSHold.Of(this, gs);

            return Meos.EintersectsTgeoGeo(this.Ptr, gs?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? EIntersects(TS2Cell temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.EintersectsTgeoTgeo(this.Ptr, temp2?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int ENotEqual(S2Cell cell)
        {
            using var _held = MEOSHold.Of(this);

            return Meos.EverNeTs2cellS2cell(this.Ptr, cell.value);
        }

        public int ENotEqual(TS2Cell temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.EverNeTs2cellTs2cell(this.Ptr, temp2?.Ptr ?? IntPtr.Zero);
        }

        public S2Cell EndValue()
        {
            using var _held = MEOSHold.Of(this);

            return new S2Cell(Meos.Ts2cellEndValue(this.Ptr));
        }

        public int? EverDwithin(Geography gs, double dist, bool spheroid)
        {
            using var _held = MEOSHold.Of(this, gs);

            return Meos.EdwithinTgeoGeo(this.Ptr, gs?.Ptr ?? IntPtr.Zero, dist, spheroid) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? EverDwithin(TS2Cell temp2, double dist, bool spheroid)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.EdwithinTgeoTgeo(this.Ptr, temp2?.Ptr ?? IntPtr.Zero, dist, spheroid) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? EverEqual(S2CellSet cells)
        {
            using var _held = MEOSHold.Of(this, cells);

            return Meos.EverEqTs2cellS2cellset(this.Ptr, cells?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int EverEqual(S2Cell cell)
        {
            using var _held = MEOSHold.Of(this);

            return Meos.EverEqTs2cellS2cell(this.Ptr, cell.value);
        }

        public int EverEqual(TS2Cell temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.EverEqTs2cellTs2cell(this.Ptr, temp2?.Ptr ?? IntPtr.Zero);
        }

        public int? EverIntersects(Geography gs)
        {
            using var _held = MEOSHold.Of(this, gs);

            return Meos.EintersectsTgeoGeo(this.Ptr, gs?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? EverIntersects(TS2Cell temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.EintersectsTgeoTgeo(this.Ptr, temp2?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int EverNotEqual(S2Cell cell)
        {
            using var _held = MEOSHold.Of(this);

            return Meos.EverNeTs2cellS2cell(this.Ptr, cell.value);
        }

        public int EverNotEqual(TS2Cell temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.EverNeTs2cellTs2cell(this.Ptr, temp2?.Ptr ?? IntPtr.Zero);
        }

        public Temporal? GridDistance(Temporal dest)
        {
            using var _held = MEOSHold.Of(this, dest);

            return MEOSFactory.WrapTemporal(Meos.Ts2cellGridDistance(this.Ptr, dest?.Ptr ?? IntPtr.Zero));
        }

        public Temporal? MinusValue(S2Cell cell)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.Ts2cellMinusValue(this.Ptr, cell.value));
        }

        public bool Overabove(TS2Cell temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.OveraboveTspatialTspatial(this.Ptr, temp2?.Ptr ?? IntPtr.Zero);
        }

        public bool Overafter(TS2Cell temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.OverafterTspatialTspatial(this.Ptr, temp2?.Ptr ?? IntPtr.Zero);
        }

        public bool Overbefore(TS2Cell temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.OverbeforeTspatialTspatial(this.Ptr, temp2?.Ptr ?? IntPtr.Zero);
        }

        public bool Overbelow(TS2Cell temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.OverbelowTspatialTspatial(this.Ptr, temp2?.Ptr ?? IntPtr.Zero);
        }

        public bool Overlaps(TS2Cell temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.OverlapsTspatialTspatial(this.Ptr, temp2?.Ptr ?? IntPtr.Zero);
        }

        public bool Same(TS2Cell temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.SameTspatialTspatial(this.Ptr, temp2?.Ptr ?? IntPtr.Zero);
        }

        public S2Cell StartValue()
        {
            using var _held = MEOSHold.Of(this);

            return new S2Cell(Meos.Ts2cellStartValue(this.Ptr));
        }

        public Temporal? TEqual(S2Cell cell)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.TeqTs2cellS2cell(this.Ptr, cell.value));
        }

        public Temporal? TEqual(TS2Cell temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return MEOSFactory.WrapTemporal(Meos.TeqTemporalTemporal(this.Ptr, temp2?.Ptr ?? IntPtr.Zero));
        }

        public Temporal? TNotEqual(S2Cell cell)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.TneTs2cellS2cell(this.Ptr, cell.value));
        }

        public Temporal? TNotEqual(TS2Cell temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return MEOSFactory.WrapTemporal(Meos.TneTemporalTemporal(this.Ptr, temp2?.Ptr ?? IntPtr.Zero));
        }

        public Temporal? TemporalEqual(S2Cell cell)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.TeqTs2cellS2cell(this.Ptr, cell.value));
        }

        public Temporal? TemporalEqual(TS2Cell temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return MEOSFactory.WrapTemporal(Meos.TeqTemporalTemporal(this.Ptr, temp2?.Ptr ?? IntPtr.Zero));
        }

        public Temporal? TemporalNotEqual(S2Cell cell)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.TneTs2cellS2cell(this.Ptr, cell.value));
        }

        public Temporal? TemporalNotEqual(TS2Cell temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return MEOSFactory.WrapTemporal(Meos.TneTemporalTemporal(this.Ptr, temp2?.Ptr ?? IntPtr.Zero));
        }

        public List<TimeTS2Cell> TimeSplit(Interval duration, DateTime torigin, bool border_inc, Text zone)
        {
            using var _held = MEOSHold.Of(this, zone);

            IntPtr _duration = Marshal.AllocHGlobal(Marshal.SizeOf<Interval>());
            try
            {
                Marshal.StructureToPtr(duration, _duration, false);
                var _answered = Meos.TemporalTimeSplit(this.Ptr, _duration, MEOSConvert.ToTimestampTz(torigin), border_inc, zone?.Ptr ?? IntPtr.Zero);

                var _p0 = MEOSFactory.WrapTemporalArray(_answered.Item1);
                var _p1 = MEOSConvert.ToDateTimeArray(_answered.Item2);
                var _rows = new List<TimeTS2Cell>(_p1.Length);
                for (int _i = 0; _i < _p1.Length; _i++)
                {
                    _rows.Add(new TimeTS2Cell(_p1[_i], (TS2Cell?) _p0[_i]));
                }

                return _rows;
            }
            finally
            {
                Marshal.FreeHGlobal(_duration);
            }
        }

        public Temporal? ToTbigint()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.Ts2cellToTbigint(this.Ptr));
        }

        public Temporal? ToTgeometry()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.Ts2cellToTgeometry(this.Ptr));
        }

        public Temporal? ToTgeompoint()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.Ts2cellToTgeompoint(this.Ptr));
        }

        public List<S2CellTsTzSpanSet> Unnest()
        {
            using var _held = MEOSHold.Of(this);

            var _answered = Meos.Ts2cellUnnest(this.Ptr);

            var _p0 = MEOSFactory.WrapSpanSetArray(_answered.Item1);
            var _p1 = Array.ConvertAll(_answered.Item2, v => new S2Cell(v));
            var _rows = new List<S2CellTsTzSpanSet>(_p1.Length);
            for (int _i = 0; _i < _p1.Length; _i++)
            {
                _rows.Add(new S2CellTsTzSpanSet(_p1[_i], (TsTzSpanSet?) _p0[_i]));
            }

            return _rows;
        }

        public S2Cell Value()
        {
            using var _held = MEOSHold.Of(this);

            return new S2Cell(Meos.Ts2cellValue(this.Ptr));
        }

        public S2Cell? ValueAtTimestamp(DateTime t, bool strict)
        {
            using var _held = MEOSHold.Of(this);

            IntPtr _result = Marshal.AllocHGlobal(8);
            try
            {
                if (!Meos.Ts2cellValueAtTimestamptz(this.Ptr, MEOSConvert.ToTimestampTz(t), strict, _result))
                {
                    return null;
                }

                return new S2Cell(Marshal.PtrToStructure<ulong>(_result));
            }
            finally
            {
                Marshal.FreeHGlobal(_result);
            }
        }

        public S2Cell? ValueN(int n)
        {
            using var _held = MEOSHold.Of(this);

            IntPtr _result = Marshal.AllocHGlobal(8);
            try
            {
                if (!Meos.Ts2cellValueN(this.Ptr, n, _result))
                {
                    return null;
                }

                return new S2Cell(Marshal.PtrToStructure<ulong>(_result));
            }
            finally
            {
                Marshal.FreeHGlobal(_result);
            }
        }

        public S2Cell[] Values()
        {
            using var _held = MEOSHold.Of(this);

            return Array.ConvertAll(Meos.Ts2cellValues(this.Ptr), v => new S2Cell(v));
        }

        public static Temporal? AppendInstantAgg(TS2Cell[] values, string interp, double maxdist, Interval maxt)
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

        public static Temporal? AppendSequenceAgg(TS2Cell[] values)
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

        public static STBox? Extent(TS2Cell[] values)
        {
            using var _held = MEOSHold.Of([.. values]);

            IntPtr _state = IntPtr.Zero;
            foreach (var _v in values)
            {
                if (_v is null)
                {
                    continue;
                }

                _state = Meos.TspatialExtentTransfn(_state, _v?.Ptr ?? IntPtr.Zero);
            }

            return MEOSFactory.WrapSTBox(_state);
        }

        public static TS2Cell? FromBaseTemp(S2Cell value, Temporal temp)
        {
            using var _held = MEOSHold.Of(temp);

            return (TS2Cell?) MEOSFactory.WrapTemporal(Meos.Ts2cellFromBaseTemp(value.value, temp?.Ptr ?? IntPtr.Zero));
        }

        public static Temporal? FromEWKB(byte[] wkb)
            => Temporal.FromBinary(wkb);

        public static TS2Cell? FromEWKT(string str)
            => TS2Cell.FromText(str);

        public static Temporal? FromHexEWKB(string hexwkb)
            => Temporal.FromHexWKB(hexwkb);

        public static TS2Cell? FromMFJSON(string mfjson)
            => (TS2Cell?) MEOSFactory.WrapTemporal(Meos.Ts2cellFromMfjson(mfjson));

        public static TS2Cell? FromText(string str)
            => (TS2Cell?) MEOSFactory.WrapTemporal(Meos.Ts2cellIn(str));

        public static Temporal? MergeAgg(TS2Cell[] values)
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

        public static Temporal? TCount(TS2Cell[] values)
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

        public static TemporalStats? TemporalStats(TS2Cell[] values, int nbins)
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

        public static NDStats? TspatialStats(TS2Cell[] values, int nbins)
        {
            using var _held = MEOSHold.Of([.. values]);

            IntPtr _state = IntPtr.Zero;
            foreach (var _v in values)
            {
                if (_v is null)
                {
                    continue;
                }

                _state = Meos.TspatialStatsTransfn(_state, _v?.Ptr ?? IntPtr.Zero, nbins);
            }

            return MEOSFactory.WrapNDStats(Meos.TspatialStatsFinalfn(_state));
        }

        public static Temporal? WCount(TS2Cell[] values, Interval interv)
        {
            using var _held = MEOSHold.Of([.. values]);

            IntPtr _interv = Marshal.AllocHGlobal(Marshal.SizeOf<Interval>());
            try
            {
                Marshal.StructureToPtr(interv, _interv, false);
                IntPtr _state = IntPtr.Zero;
                foreach (var _v in values)
                {
                    if (_v is null)
                    {
                        continue;
                    }

                    _state = Meos.TemporalWcountTransfn(_state, _v?.Ptr ?? IntPtr.Zero, _interv);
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
