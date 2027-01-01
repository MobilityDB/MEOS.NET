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
    /// <summary>The TH3Index class of the MEOS object model.</summary>
    [System.CodeDom.Compiler.GeneratedCode("MEOS.NET.ObjectGen", "0.1.0")]
    public class TH3Index : TCellIndex
    {
        /// <summary>The value at <paramref name="ptr"/>, owned by
        /// <paramref name="owner"/>, or by a new owner releasing it with
        /// <c>meos_free</c> where none is given.</summary>
        internal TH3Index(IntPtr ptr, MEOSHandle? owner = null)
            : base(ptr, owner ?? new MEOSHandle(ptr, static p => Meos.MeosFree(p))) { }

        /// <summary>The text MEOS writes this value as.</summary>
        public override string ToString()
            => this.AsText(15);

        public int AEqual(H3Index cell)
        {
            using var _held = MEOSHold.Of(this);

            return Meos.AlwaysEqTh3indexH3index(this.Ptr, cell.value);
        }

        public int AEqual(TH3Index temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.AlwaysEqTh3indexTh3index(this.Ptr, temp2?.Ptr ?? IntPtr.Zero);
        }

        public int? AEqual(H3IndexSet cells)
        {
            using var _held = MEOSHold.Of(this, cells);

            return Meos.AlwaysEqTh3indexH3indexset(this.Ptr, cells?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int ANotEqual(H3Index cell)
        {
            using var _held = MEOSHold.Of(this);

            return Meos.AlwaysNeTh3indexH3index(this.Ptr, cell.value);
        }

        public int ANotEqual(TH3Index temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.AlwaysNeTh3indexTh3index(this.Ptr, temp2?.Ptr ?? IntPtr.Zero);
        }

        public bool Above(TH3Index temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.AboveTspatialTspatial(this.Ptr, temp2?.Ptr ?? IntPtr.Zero);
        }

        public bool Adjacent(TH3Index temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.AdjacentTspatialTspatial(this.Ptr, temp2?.Ptr ?? IntPtr.Zero);
        }

        public bool After(TH3Index temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.AfterTspatialTspatial(this.Ptr, temp2?.Ptr ?? IntPtr.Zero);
        }

        public int AlwaysEqual(H3Index cell)
        {
            using var _held = MEOSHold.Of(this);

            return Meos.AlwaysEqTh3indexH3index(this.Ptr, cell.value);
        }

        public int AlwaysEqual(TH3Index temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.AlwaysEqTh3indexTh3index(this.Ptr, temp2?.Ptr ?? IntPtr.Zero);
        }

        public int? AlwaysEqual(H3IndexSet cells)
        {
            using var _held = MEOSHold.Of(this, cells);

            return Meos.AlwaysEqTh3indexH3indexset(this.Ptr, cells?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int AlwaysNotEqual(H3Index cell)
        {
            using var _held = MEOSHold.Of(this);

            return Meos.AlwaysNeTh3indexH3index(this.Ptr, cell.value);
        }

        public int AlwaysNotEqual(TH3Index temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.AlwaysNeTh3indexTh3index(this.Ptr, temp2?.Ptr ?? IntPtr.Zero);
        }

        public Temporal? AreNeighborCells(Temporal dest)
        {
            using var _held = MEOSHold.Of(this, dest);

            return MEOSFactory.WrapTemporal(Meos.Th3indexAreNeighborCells(this.Ptr, dest?.Ptr ?? IntPtr.Zero));
        }

        public Temporal? AtValue(H3Index cell)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.Th3indexAtValue(this.Ptr, cell.value));
        }

        public bool Before(TH3Index temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.BeforeTspatialTspatial(this.Ptr, temp2?.Ptr ?? IntPtr.Zero);
        }

        public bool Below(TH3Index temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.BelowTspatialTspatial(this.Ptr, temp2?.Ptr ?? IntPtr.Zero);
        }

        public Temporal? CellToCenterChild(int resolution)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.Th3indexCellToCenterChild(this.Ptr, resolution));
        }

        public Temporal? CellToCenterChildNext()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.Th3indexCellToCenterChildNext(this.Ptr));
        }

        public Temporal? CellToChildPos(int resolution)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.Th3indexCellToChildPos(this.Ptr, resolution));
        }

        public Temporal? CellToLocalIj(Temporal cell)
        {
            using var _held = MEOSHold.Of(this, cell);

            return MEOSFactory.WrapTemporal(Meos.Th3indexCellToLocalIj(this.Ptr, cell?.Ptr ?? IntPtr.Zero));
        }

        public Temporal? CellToParentNext()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.Th3indexCellToParentNext(this.Ptr));
        }

        public Temporal? CellToVertex(int vertex_num)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.Th3indexCellToVertex(this.Ptr, vertex_num));
        }

        public Temporal? CellsToDirectedEdge(Temporal dest)
        {
            using var _held = MEOSHold.Of(this, dest);

            return MEOSFactory.WrapTemporal(Meos.Th3indexCellsToDirectedEdge(this.Ptr, dest?.Ptr ?? IntPtr.Zero));
        }

        public Temporal? ChildPosToCell(Temporal parent, int resolution)
        {
            using var _held = MEOSHold.Of(this, parent);

            return MEOSFactory.WrapTemporal(Meos.Th3indexChildPosToCell(this.Ptr, parent?.Ptr ?? IntPtr.Zero, resolution));
        }

        public bool Contained(TH3Index temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.ContainedTspatialTspatial(this.Ptr, temp2?.Ptr ?? IntPtr.Zero);
        }

        public bool Contains(TH3Index temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.ContainsTspatialTspatial(this.Ptr, temp2?.Ptr ?? IntPtr.Zero);
        }

        public Temporal? DirectedEdgeToBoundary()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.Th3indexDirectedEdgeToBoundary(this.Ptr));
        }

        public int? EDwithin(Geography gs, double dist, bool spheroid)
        {
            using var _held = MEOSHold.Of(this, gs);

            return Meos.EdwithinTgeoGeo(this.Ptr, gs?.Ptr ?? IntPtr.Zero, dist, spheroid) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? EDwithin(TH3Index temp2, double dist, bool spheroid)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.EdwithinTgeoTgeo(this.Ptr, temp2?.Ptr ?? IntPtr.Zero, dist, spheroid) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int EEqual(H3Index cell)
        {
            using var _held = MEOSHold.Of(this);

            return Meos.EverEqTh3indexH3index(this.Ptr, cell.value);
        }

        public int EEqual(TH3Index temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.EverEqTh3indexTh3index(this.Ptr, temp2?.Ptr ?? IntPtr.Zero);
        }

        public int? EEqual(H3IndexSet cells)
        {
            using var _held = MEOSHold.Of(this, cells);

            return Meos.EverEqTh3indexH3indexset(this.Ptr, cells?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? EIntersects(Geography gs)
        {
            using var _held = MEOSHold.Of(this, gs);

            return Meos.EintersectsTgeoGeo(this.Ptr, gs?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? EIntersects(TH3Index temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.EintersectsTgeoTgeo(this.Ptr, temp2?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int ENotEqual(H3Index cell)
        {
            using var _held = MEOSHold.Of(this);

            return Meos.EverNeTh3indexH3index(this.Ptr, cell.value);
        }

        public int ENotEqual(TH3Index temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.EverNeTh3indexTh3index(this.Ptr, temp2?.Ptr ?? IntPtr.Zero);
        }

        public Temporal? EdgeLength()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.Th3indexEdgeLength(this.Ptr));
        }

        public H3Index EndValue()
        {
            using var _held = MEOSHold.Of(this);

            return new H3Index(Meos.Th3indexEndValue(this.Ptr));
        }

        public int? EverDwithin(Geography gs, double dist, bool spheroid)
        {
            using var _held = MEOSHold.Of(this, gs);

            return Meos.EdwithinTgeoGeo(this.Ptr, gs?.Ptr ?? IntPtr.Zero, dist, spheroid) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? EverDwithin(TH3Index temp2, double dist, bool spheroid)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.EdwithinTgeoTgeo(this.Ptr, temp2?.Ptr ?? IntPtr.Zero, dist, spheroid) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int EverEqual(H3Index cell)
        {
            using var _held = MEOSHold.Of(this);

            return Meos.EverEqTh3indexH3index(this.Ptr, cell.value);
        }

        public int EverEqual(TH3Index temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.EverEqTh3indexTh3index(this.Ptr, temp2?.Ptr ?? IntPtr.Zero);
        }

        public int? EverEqual(H3IndexSet cells)
        {
            using var _held = MEOSHold.Of(this, cells);

            return Meos.EverEqTh3indexH3indexset(this.Ptr, cells?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? EverIntersects(Geography gs)
        {
            using var _held = MEOSHold.Of(this, gs);

            return Meos.EintersectsTgeoGeo(this.Ptr, gs?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? EverIntersects(TH3Index temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.EintersectsTgeoTgeo(this.Ptr, temp2?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int EverNotEqual(H3Index cell)
        {
            using var _held = MEOSHold.Of(this);

            return Meos.EverNeTh3indexH3index(this.Ptr, cell.value);
        }

        public int EverNotEqual(TH3Index temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.EverNeTh3indexTh3index(this.Ptr, temp2?.Ptr ?? IntPtr.Zero);
        }

        public Temporal? GetBaseCellNumber()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.Th3indexGetBaseCellNumber(this.Ptr));
        }

        public Temporal? GetDirectedEdgeDestination()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.Th3indexGetDirectedEdgeDestination(this.Ptr));
        }

        public Temporal? GetDirectedEdgeOrigin()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.Th3indexGetDirectedEdgeOrigin(this.Ptr));
        }

        public Temporal? GridDistance(Temporal dest)
        {
            using var _held = MEOSHold.Of(this, dest);

            return MEOSFactory.WrapTemporal(Meos.Th3indexGridDistance(this.Ptr, dest?.Ptr ?? IntPtr.Zero));
        }

        public Temporal? IsPentagon()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.Th3indexIsPentagon(this.Ptr));
        }

        public Temporal? IsResClassIii()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.Th3indexIsResClassIii(this.Ptr));
        }

        public Temporal? IsValidDirectedEdge()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.Th3indexIsValidDirectedEdge(this.Ptr));
        }

        public Temporal? IsValidVertex()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.Th3indexIsValidVertex(this.Ptr));
        }

        public Temporal? LocalIjToCell(Temporal coord)
        {
            using var _held = MEOSHold.Of(this, coord);

            return MEOSFactory.WrapTemporal(Meos.Th3indexLocalIjToCell(this.Ptr, coord?.Ptr ?? IntPtr.Zero));
        }

        public Temporal? MinusValue(H3Index cell)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.Th3indexMinusValue(this.Ptr, cell.value));
        }

        public bool Overabove(TH3Index temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.OveraboveTspatialTspatial(this.Ptr, temp2?.Ptr ?? IntPtr.Zero);
        }

        public bool Overafter(TH3Index temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.OverafterTspatialTspatial(this.Ptr, temp2?.Ptr ?? IntPtr.Zero);
        }

        public bool Overbefore(TH3Index temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.OverbeforeTspatialTspatial(this.Ptr, temp2?.Ptr ?? IntPtr.Zero);
        }

        public bool Overbelow(TH3Index temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.OverbelowTspatialTspatial(this.Ptr, temp2?.Ptr ?? IntPtr.Zero);
        }

        public bool Overlaps(TH3Index temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.OverlapsTspatialTspatial(this.Ptr, temp2?.Ptr ?? IntPtr.Zero);
        }

        public bool Same(TH3Index temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.SameTspatialTspatial(this.Ptr, temp2?.Ptr ?? IntPtr.Zero);
        }

        public H3Index StartValue()
        {
            using var _held = MEOSHold.Of(this);

            return new H3Index(Meos.Th3indexStartValue(this.Ptr));
        }

        public Temporal? TEqual(H3Index cell)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.TeqTh3indexH3index(this.Ptr, cell.value));
        }

        public Temporal? TEqual(TH3Index temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return MEOSFactory.WrapTemporal(Meos.TeqTemporalTemporal(this.Ptr, temp2?.Ptr ?? IntPtr.Zero));
        }

        public Temporal? TNotEqual(H3Index cell)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.TneTh3indexH3index(this.Ptr, cell.value));
        }

        public Temporal? TNotEqual(TH3Index temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return MEOSFactory.WrapTemporal(Meos.TneTemporalTemporal(this.Ptr, temp2?.Ptr ?? IntPtr.Zero));
        }

        public Temporal? TemporalEqual(H3Index cell)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.TeqTh3indexH3index(this.Ptr, cell.value));
        }

        public Temporal? TemporalEqual(TH3Index temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return MEOSFactory.WrapTemporal(Meos.TeqTemporalTemporal(this.Ptr, temp2?.Ptr ?? IntPtr.Zero));
        }

        public Temporal? TemporalNotEqual(H3Index cell)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.TneTh3indexH3index(this.Ptr, cell.value));
        }

        public Temporal? TemporalNotEqual(TH3Index temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return MEOSFactory.WrapTemporal(Meos.TneTemporalTemporal(this.Ptr, temp2?.Ptr ?? IntPtr.Zero));
        }

        public List<TimeTH3Index> TimeSplit(Interval duration, DateTime torigin, bool border_inc, Text zone)
        {
            using var _held = MEOSHold.Of(this, zone);

            IntPtr _duration = Marshal.AllocHGlobal(Marshal.SizeOf<Interval>());
            try
            {
                Marshal.StructureToPtr(duration, _duration, false);
                var _answered = Meos.TemporalTimeSplit(this.Ptr, _duration, MEOSConvert.ToTimestampTz(torigin), border_inc, zone?.Ptr ?? IntPtr.Zero);

                var _p0 = MEOSFactory.WrapTemporalArray(_answered.Item1);
                var _p1 = MEOSConvert.ToDateTimeArray(_answered.Item2);
                var _rows = new List<TimeTH3Index>(_p1.Length);
                for (int _i = 0; _i < _p1.Length; _i++)
                {
                    _rows.Add(new TimeTH3Index(_p1[_i], (TH3Index?) _p0[_i]));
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

            return MEOSFactory.WrapTemporal(Meos.Th3indexToTbigint(this.Ptr));
        }

        public Temporal? ToTgeogpoint()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.Th3indexToTgeogpoint(this.Ptr));
        }

        public Temporal? ToTgeometry()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.Th3indexToTgeometry(this.Ptr));
        }

        public Temporal? ToTgeompoint()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.Th3indexToTgeompoint(this.Ptr));
        }

        public List<H3IndexTsTzSpanSet> Unnest()
        {
            using var _held = MEOSHold.Of(this);

            var _answered = Meos.Th3indexUnnest(this.Ptr);

            var _p0 = MEOSFactory.WrapSpanSetArray(_answered.Item1);
            var _p1 = Array.ConvertAll(_answered.Item2, v => new H3Index(v));
            var _rows = new List<H3IndexTsTzSpanSet>(_p1.Length);
            for (int _i = 0; _i < _p1.Length; _i++)
            {
                _rows.Add(new H3IndexTsTzSpanSet(_p1[_i], (TsTzSpanSet?) _p0[_i]));
            }

            return _rows;
        }

        public H3Index Value()
        {
            using var _held = MEOSHold.Of(this);

            return new H3Index(Meos.Th3indexValue(this.Ptr));
        }

        public H3Index? ValueAtTimestamp(DateTime t, bool strict)
        {
            using var _held = MEOSHold.Of(this);

            IntPtr _result = Marshal.AllocHGlobal(8);
            try
            {
                if (!Meos.Th3indexValueAtTimestamptz(this.Ptr, MEOSConvert.ToTimestampTz(t), strict, _result))
                {
                    return null;
                }

                return new H3Index(Marshal.PtrToStructure<ulong>(_result));
            }
            finally
            {
                Marshal.FreeHGlobal(_result);
            }
        }

        public H3Index? ValueN(int n)
        {
            using var _held = MEOSHold.Of(this);

            IntPtr _result = Marshal.AllocHGlobal(8);
            try
            {
                if (!Meos.Th3indexValueN(this.Ptr, n, _result))
                {
                    return null;
                }

                return new H3Index(Marshal.PtrToStructure<ulong>(_result));
            }
            finally
            {
                Marshal.FreeHGlobal(_result);
            }
        }

        public H3Index[] Values()
        {
            using var _held = MEOSHold.Of(this);

            return Array.ConvertAll(Meos.Th3indexValues(this.Ptr), v => new H3Index(v));
        }

        public Temporal? VertexToLatlng()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.Th3indexVertexToLatlng(this.Ptr));
        }

        public static Temporal? AppendInstantAgg(TH3Index[] values, string interp, double maxdist, Interval maxt)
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

        public static Temporal? AppendSequenceAgg(TH3Index[] values)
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

        public static STBox? Extent(TH3Index[] values)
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

        public static TH3Index? FromBaseTemp(H3Index value, Temporal temp)
        {
            using var _held = MEOSHold.Of(temp);

            return (TH3Index?) MEOSFactory.WrapTemporal(Meos.Th3indexFromBaseTemp(value.value, temp?.Ptr ?? IntPtr.Zero));
        }

        public static Temporal? FromEWKB(byte[] wkb)
            => Temporal.FromBinary(wkb);

        public static TH3Index? FromEWKT(string str)
            => TH3Index.FromText(str);

        public static Temporal? FromHexEWKB(string hexwkb)
            => Temporal.FromHexWKB(hexwkb);

        public static TH3Index? FromMFJSON(string mfjson)
            => (TH3Index?) MEOSFactory.WrapTemporal(Meos.Th3indexFromMfjson(mfjson));

        public static TH3Index? FromText(string str)
            => (TH3Index?) MEOSFactory.WrapTemporal(Meos.Th3indexIn(str));

        public static Temporal? MergeAgg(TH3Index[] values)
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

        public static Temporal? TCount(TH3Index[] values)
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

        public static TemporalStats? TemporalStats(TH3Index[] values, int nbins)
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

        public static NDStats? TspatialStats(TH3Index[] values, int nbins)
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

        public static Temporal? WCount(TH3Index[] values, Interval interv)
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
