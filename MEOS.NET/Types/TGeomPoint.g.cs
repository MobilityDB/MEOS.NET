#nullable enable

using System.Runtime.InteropServices;

using MEOS.NET.Enums;
using MEOS.NET.Functions;
using MEOS.NET.Structures;

namespace MEOS.NET.Types
{
    /// <summary>The TGeomPoint class of the MEOS object model.</summary>
    [System.CodeDom.Compiler.GeneratedCode("MEOS.NET.ObjectGen", "0.1.0")]
    public class TGeomPoint : TPoint
    {
        internal TGeomPoint(IntPtr ptr) : base(ptr) { }

        /// <summary>The text MEOS writes this value as.</summary>
        public override string ToString()
            => this.AsText(15);

        public int ADisjoint(Geometry gs)
            => Meos.AdisjointTgeoGeo(this.Ptr, gs.Ptr);

        public int ADisjoint(TGeomPoint temp2)
            => Meos.AdisjointTgeoTgeo(this.Ptr, temp2.Ptr);

        public int ADwithin(Geometry gs, double dist, bool spheroid)
            => Meos.AdwithinTgeoGeo(this.Ptr, gs.Ptr, dist, spheroid);

        public int ADwithin(TGeomPoint temp2, double dist, bool spheroid)
            => Meos.AdwithinTgeoTgeo(this.Ptr, temp2.Ptr, dist, spheroid);

        public int AIntersects(Geometry gs)
            => Meos.AintersectsTgeoGeo(this.Ptr, gs.Ptr);

        public int AIntersects(TGeomPoint temp2)
            => Meos.AintersectsTgeoTgeo(this.Ptr, temp2.Ptr);

        public int ATouches(Geometry gs)
            => Meos.AtouchesTpointGeo(this.Ptr, gs.Ptr);

        public bool Above(TGeomPoint temp2)
            => Meos.AboveTspatialTspatial(this.Ptr, temp2.Ptr);

        public bool Adjacent(TGeomPoint temp2)
            => Meos.AdjacentTspatialTspatial(this.Ptr, temp2.Ptr);

        public bool After(TGeomPoint temp2)
            => Meos.AfterTspatialTspatial(this.Ptr, temp2.Ptr);

        public int AlwaysEq(Geometry gs)
            => Meos.AlwaysEqTgeoGeo(this.Ptr, gs.Ptr);

        public int AlwaysEq(TGeomPoint temp2)
            => Meos.AlwaysEqTgeoTgeo(this.Ptr, temp2.Ptr);

        public int AlwaysNe(Geometry gs)
            => Meos.AlwaysNeTgeoGeo(this.Ptr, gs.Ptr);

        public int AlwaysNe(TGeomPoint temp2)
            => Meos.AlwaysNeTgeoTgeo(this.Ptr, temp2.Ptr);

        public int AlwaysOverlaps(TGeomPoint temp2)
            => Meos.AlwaysOverlapsTgeoTgeo(this.Ptr, temp2.Ptr);

        public bool Back(TGeomPoint temp2)
            => Meos.BackTspatialTspatial(this.Ptr, temp2.Ptr);

        public Temporal? Bearing(TGeomPoint temp2)
            => MEOSFactory.WrapTemporal(Meos.BearingTpointTpoint(this.Ptr, temp2.Ptr));

        public Temporal? Bearing(Geometry gs)
            => MEOSFactory.WrapTemporal(Meos.BearingTpointPoint(this.Ptr, gs.Ptr));

        public bool Before(TGeomPoint temp2)
            => Meos.BeforeTspatialTspatial(this.Ptr, temp2.Ptr);

        public bool Below(TGeomPoint temp2)
            => Meos.BelowTspatialTspatial(this.Ptr, temp2.Ptr);

        public bool Contained(TGeomPoint temp2)
            => Meos.ContainedTspatialTspatial(this.Ptr, temp2.Ptr);

        public bool Contains(TGeomPoint temp2)
            => Meos.ContainsTspatialTspatial(this.Ptr, temp2.Ptr);

        public int EDisjoint(Geometry gs)
            => Meos.EdisjointTgeoGeo(this.Ptr, gs.Ptr);

        public int EDisjoint(TGeomPoint temp2)
            => Meos.EdisjointTgeoTgeo(this.Ptr, temp2.Ptr);

        public int EDwithin(Geometry gs, double dist, bool spheroid)
            => Meos.EdwithinTgeoGeo(this.Ptr, gs.Ptr, dist, spheroid);

        public int EDwithin(TGeomPoint temp2, double dist, bool spheroid)
            => Meos.EdwithinTgeoTgeo(this.Ptr, temp2.Ptr, dist, spheroid);

        public int EIntersects(Geometry gs)
            => Meos.EintersectsTgeoGeo(this.Ptr, gs.Ptr);

        public int EIntersects(TGeomPoint temp2)
            => Meos.EintersectsTgeoTgeo(this.Ptr, temp2.Ptr);

        public int ETouches(Geometry gs)
            => Meos.EtouchesTpointGeo(this.Ptr, gs.Ptr);

        public int EverEq(Geometry gs)
            => Meos.EverEqTgeoGeo(this.Ptr, gs.Ptr);

        public int EverEq(TGeomPoint temp2)
            => Meos.EverEqTgeoTgeo(this.Ptr, temp2.Ptr);

        public int EverNe(Geometry gs)
            => Meos.EverNeTgeoGeo(this.Ptr, gs.Ptr);

        public int EverNe(TGeomPoint temp2)
            => Meos.EverNeTgeoTgeo(this.Ptr, temp2.Ptr);

        public int EverOverlaps(TGeomPoint temp2)
            => Meos.EverOverlapsTgeoTgeo(this.Ptr, temp2.Ptr);

        public bool Front(TGeomPoint temp2)
            => Meos.FrontTspatialTspatial(this.Ptr, temp2.Ptr);

        public (Temporal?[], H3Index[]) H3indexSplit(int resolution, bool border_inc)
        {
            var _answered = Meos.TgeompointH3indexSplit(this.Ptr, resolution, border_inc);

            return (MEOSFactory.WrapTemporalArray(_answered.Item1), Array.ConvertAll(_answered.Item2, v => new H3Index(v)));
        }

        public bool Left(TGeomPoint temp2)
            => Meos.LeftTspatialTspatial(this.Ptr, temp2.Ptr);

        public double Nad(Geometry gs, bool spheroid)
            => Meos.NadTgeoGeo(this.Ptr, gs.Ptr, spheroid);

        public double Nad(TGeomPoint temp2, bool spheroid)
            => Meos.NadTgeoTgeo(this.Ptr, temp2.Ptr, spheroid);

        public Temporal? Nai(Geometry gs, bool spheroid)
            => MEOSFactory.WrapTemporal(Meos.NaiTgeoGeo(this.Ptr, gs.Ptr, spheroid));

        public Temporal? Nai(TGeomPoint temp2, bool spheroid)
            => MEOSFactory.WrapTemporal(Meos.NaiTgeoTgeo(this.Ptr, temp2.Ptr, spheroid));

        public bool Overabove(TGeomPoint temp2)
            => Meos.OveraboveTspatialTspatial(this.Ptr, temp2.Ptr);

        public bool Overafter(TGeomPoint temp2)
            => Meos.OverafterTspatialTspatial(this.Ptr, temp2.Ptr);

        public bool Overback(TGeomPoint temp2)
            => Meos.OverbackTspatialTspatial(this.Ptr, temp2.Ptr);

        public bool Overbefore(TGeomPoint temp2)
            => Meos.OverbeforeTspatialTspatial(this.Ptr, temp2.Ptr);

        public bool Overbelow(TGeomPoint temp2)
            => Meos.OverbelowTspatialTspatial(this.Ptr, temp2.Ptr);

        public bool Overfront(TGeomPoint temp2)
            => Meos.OverfrontTspatialTspatial(this.Ptr, temp2.Ptr);

        public bool Overlaps(TGeomPoint temp2)
            => Meos.OverlapsTspatialTspatial(this.Ptr, temp2.Ptr);

        public bool Overleft(TGeomPoint temp2)
            => Meos.OverleftTspatialTspatial(this.Ptr, temp2.Ptr);

        public bool Overright(TGeomPoint temp2)
            => Meos.OverrightTspatialTspatial(this.Ptr, temp2.Ptr);

        public (Temporal?[], Quadbin[]) QuadbinSplit(int resolution, bool border_inc)
        {
            var _answered = Meos.TgeompointQuadbinSplit(this.Ptr, resolution, border_inc);

            return (MEOSFactory.WrapTemporalArray(_answered.Item1), Array.ConvertAll(_answered.Item2, v => new Quadbin(v)));
        }

        public bool Right(TGeomPoint temp2)
            => Meos.RightTspatialTspatial(this.Ptr, temp2.Ptr);

        public (Temporal?[], S2Cell[]) S2cellSplit(int level, bool border_inc)
        {
            var _answered = Meos.TgeompointS2cellSplit(this.Ptr, level, border_inc);

            return (MEOSFactory.WrapTemporalArray(_answered.Item1), Array.ConvertAll(_answered.Item2, v => new S2Cell(v)));
        }

        public bool Same(TGeomPoint temp2)
            => Meos.SameTspatialTspatial(this.Ptr, temp2.Ptr);

        public Geo? ShortestLine(Geometry gs, bool spheroid)
            => MEOSFactory.WrapGeo(Meos.ShortestlineTgeoGeo(this.Ptr, gs.Ptr, spheroid));

        public Geo? ShortestLine(TGeomPoint temp2, bool spheroid)
            => MEOSFactory.WrapGeo(Meos.ShortestlineTgeoTgeo(this.Ptr, temp2.Ptr, spheroid));

        public Temporal? TDisjoint(Geometry gs)
            => MEOSFactory.WrapTemporal(Meos.TdisjointTgeoGeo(this.Ptr, gs.Ptr));

        public Temporal? TDisjoint(TGeomPoint temp2)
            => MEOSFactory.WrapTemporal(Meos.TdisjointTgeoTgeo(this.Ptr, temp2.Ptr));

        public Temporal? TDistance(Geometry gs, bool spheroid)
            => MEOSFactory.WrapTemporal(Meos.TdistanceTgeoGeo(this.Ptr, gs.Ptr, spheroid));

        public Temporal? TDistance(TGeomPoint temp2, bool spheroid)
            => MEOSFactory.WrapTemporal(Meos.TdistanceTgeoTgeo(this.Ptr, temp2.Ptr, spheroid));

        public Temporal? TDwithin(Geometry gs, double dist, bool spheroid)
            => MEOSFactory.WrapTemporal(Meos.TdwithinTgeoGeo(this.Ptr, gs.Ptr, dist, spheroid));

        public Temporal? TDwithin(TGeomPoint temp2, double dist, bool spheroid)
            => MEOSFactory.WrapTemporal(Meos.TdwithinTgeoTgeo(this.Ptr, temp2.Ptr, dist, spheroid));

        public Temporal? TIntersects(Geometry gs)
            => MEOSFactory.WrapTemporal(Meos.TintersectsTgeoGeo(this.Ptr, gs.Ptr));

        public Temporal? TIntersects(TGeomPoint temp2)
            => MEOSFactory.WrapTemporal(Meos.TintersectsTgeoTgeo(this.Ptr, temp2.Ptr));

        public Temporal? Teq(TGeomPoint temp2)
            => MEOSFactory.WrapTemporal(Meos.TeqTemporalTemporal(this.Ptr, temp2.Ptr));

        public Temporal? Teq(Geometry gs)
            => MEOSFactory.WrapTemporal(Meos.TeqTgeoGeo(this.Ptr, gs.Ptr));

        public Temporal? Tne(TGeomPoint temp2)
            => MEOSFactory.WrapTemporal(Meos.TneTemporalTemporal(this.Ptr, temp2.Ptr));

        public Temporal? Tne(Geometry gs)
            => MEOSFactory.WrapTemporal(Meos.TneTgeoGeo(this.Ptr, gs.Ptr));

        public Temporal? ToTgeogpoint()
            => MEOSFactory.WrapTemporal(Meos.TgeompointToTgeogpoint(this.Ptr));

        public Temporal? ToTgeometry()
            => MEOSFactory.WrapTemporal(Meos.TgeompointToTgeometry(this.Ptr));

        public Temporal? ToTh3index(int resolution, bool border_inc)
            => MEOSFactory.WrapTemporal(Meos.TgeompointToTh3index(this.Ptr, resolution, border_inc));

        public Temporal? ToTnpoint()
            => MEOSFactory.WrapTemporal(Meos.TgeompointToTnpoint(this.Ptr));

        public Temporal? ToTquadbin(int resolution, bool border_inc)
            => MEOSFactory.WrapTemporal(Meos.TgeompointToTquadbin(this.Ptr, resolution, border_inc));

        public Temporal? ToTs2cell(int level, bool border_inc)
            => MEOSFactory.WrapTemporal(Meos.TgeompointToTs2cell(this.Ptr, level, border_inc));

        public static Temporal? AppendInstantAgg(TGeomPoint[] values, string interp, double maxdist, Interval maxt)
        {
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

        public static Temporal? AppendSequenceAgg(TGeomPoint[] values)
        {
            IntPtr _state = IntPtr.Zero;
            foreach (var _v in values)
            {
                _state = Meos.TemporalAppTseqTransfn(_state, _v.Ptr);
            }

            return MEOSFactory.WrapTemporal(Meos.TemporalAppendFinalfn(_state));
        }

        public static Temporal? FromEWKB(byte[] wkb)
            => Temporal.FromBinary(wkb);

        public static Temporal? FromEWKT(string str)
            => TGeomPoint.FromText(str);

        public static Temporal? FromHexEWKB(string hexwkb)
            => Temporal.FromHexWKB(hexwkb);

        public static Temporal? FromMFJSON(string str)
            => MEOSFactory.WrapTemporal(Meos.TgeompointFromMfjson(str));

        public static Temporal? FromText(string str)
            => MEOSFactory.WrapTemporal(Meos.TgeompointIn(str));

        public static Temporal? MergeAgg(TGeomPoint[] values)
        {
            IntPtr _state = IntPtr.Zero;
            foreach (var _v in values)
            {
                _state = Meos.TemporalMergeTransfn(_state, _v.Ptr);
            }

            return MEOSFactory.WrapTemporal(Meos.TemporalTaggFinalfn(_state));
        }

        public static Temporal? ReachabilityFilterAgg(TGeomPoint[] values, double maxspeed)
        {
            IntPtr _state = IntPtr.Zero;
            foreach (var _v in values)
            {
                _state = Meos.TemporalReachabilityFilterTransfn(_state, _v.Ptr, maxspeed);
            }

            return MEOSFactory.WrapTemporal(Meos.TemporalReachabilityFilterFinalfn(_state));
        }

        public static Temporal? TCentroid(TGeomPoint[] values)
        {
            IntPtr _state = IntPtr.Zero;
            foreach (var _v in values)
            {
                _state = Meos.TpointTcentroidTransfn(_state, _v.Ptr);
            }

            return MEOSFactory.WrapTemporal(Meos.TpointTcentroidFinalfn(_state));
        }

        public static Temporal? TCount(TGeomPoint[] values)
        {
            IntPtr _state = IntPtr.Zero;
            foreach (var _v in values)
            {
                _state = Meos.TemporalTcountTransfn(_state, _v.Ptr);
            }

            return MEOSFactory.WrapTemporal(Meos.TemporalTaggFinalfn(_state));
        }

        public static Temporal? WCount(TGeomPoint[] values, Interval interv)
        {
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

    }
}
