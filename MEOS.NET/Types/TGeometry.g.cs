#nullable enable

using System.Runtime.InteropServices;

using MEOS.NET.Enums;
using MEOS.NET.Functions;
using MEOS.NET.Structures;

namespace MEOS.NET.Types
{
    /// <summary>The TGeometry class of the MEOS object model.</summary>
    [System.CodeDom.Compiler.GeneratedCode("MEOS.NET.ObjectGen", "0.1.0")]
    public class TGeometry : TGeo
    {
        internal TGeometry(IntPtr ptr) : base(ptr) { }

        /// <summary>The text MEOS writes this value as.</summary>
        public override string ToString()
            => this.AsText(15);

        public int AContains(Geometry gs)
            => Meos.AcontainsTgeoGeo(this.Ptr, gs.Ptr);

        public int AContains(TGeometry temp2)
            => Meos.AcontainsTgeoTgeo(this.Ptr, temp2.Ptr);

        public int ACovers(Geometry gs)
            => Meos.AcoversTgeoGeo(this.Ptr, gs.Ptr);

        public int ACovers(TGeometry temp2)
            => Meos.AcoversTgeoTgeo(this.Ptr, temp2.Ptr);

        public int ADisjoint(Geometry gs)
            => Meos.AdisjointTgeoGeo(this.Ptr, gs.Ptr);

        public int ADisjoint(TGeometry temp2)
            => Meos.AdisjointTgeoTgeo(this.Ptr, temp2.Ptr);

        public int ADwithin(Geometry gs, double dist, bool spheroid)
            => Meos.AdwithinTgeoGeo(this.Ptr, gs.Ptr, dist, spheroid);

        public int ADwithin(TGeometry temp2, double dist, bool spheroid)
            => Meos.AdwithinTgeoTgeo(this.Ptr, temp2.Ptr, dist, spheroid);

        public int AIntersects(Geometry gs)
            => Meos.AintersectsTgeoGeo(this.Ptr, gs.Ptr);

        public int AIntersects(TGeometry temp2)
            => Meos.AintersectsTgeoTgeo(this.Ptr, temp2.Ptr);

        public int ATouches(Geometry gs)
            => Meos.AtouchesTgeoGeo(this.Ptr, gs.Ptr);

        public int ATouches(TGeometry temp2)
            => Meos.AtouchesTgeoTgeo(this.Ptr, temp2.Ptr);

        public bool Above(TGeometry temp2)
            => Meos.AboveTspatialTspatial(this.Ptr, temp2.Ptr);

        public bool Adjacent(TGeometry temp2)
            => Meos.AdjacentTspatialTspatial(this.Ptr, temp2.Ptr);

        public bool After(TGeometry temp2)
            => Meos.AfterTspatialTspatial(this.Ptr, temp2.Ptr);

        public int AlwaysEq(Geometry gs)
            => Meos.AlwaysEqTgeoGeo(this.Ptr, gs.Ptr);

        public int AlwaysEq(TGeometry temp2)
            => Meos.AlwaysEqTgeoTgeo(this.Ptr, temp2.Ptr);

        public int AlwaysNe(Geometry gs)
            => Meos.AlwaysNeTgeoGeo(this.Ptr, gs.Ptr);

        public int AlwaysNe(TGeometry temp2)
            => Meos.AlwaysNeTgeoTgeo(this.Ptr, temp2.Ptr);

        public int AlwaysOverlaps(TGeometry temp2)
            => Meos.AlwaysOverlapsTgeoTgeo(this.Ptr, temp2.Ptr);

        public bool Back(TGeometry temp2)
            => Meos.BackTspatialTspatial(this.Ptr, temp2.Ptr);

        public bool Before(TGeometry temp2)
            => Meos.BeforeTspatialTspatial(this.Ptr, temp2.Ptr);

        public bool Below(TGeometry temp2)
            => Meos.BelowTspatialTspatial(this.Ptr, temp2.Ptr);

        public bool Contained(TGeometry temp2)
            => Meos.ContainedTspatialTspatial(this.Ptr, temp2.Ptr);

        public bool Contains(TGeometry temp2)
            => Meos.ContainsTspatialTspatial(this.Ptr, temp2.Ptr);

        public int EContains(Geometry gs)
            => Meos.EcontainsTgeoGeo(this.Ptr, gs.Ptr);

        public int EContains(TGeometry temp2)
            => Meos.EcontainsTgeoTgeo(this.Ptr, temp2.Ptr);

        public int ECovers(Geometry gs)
            => Meos.EcoversTgeoGeo(this.Ptr, gs.Ptr);

        public int ECovers(TGeometry temp2)
            => Meos.EcoversTgeoTgeo(this.Ptr, temp2.Ptr);

        public int EDisjoint(Geometry gs)
            => Meos.EdisjointTgeoGeo(this.Ptr, gs.Ptr);

        public int EDisjoint(TGeometry temp2)
            => Meos.EdisjointTgeoTgeo(this.Ptr, temp2.Ptr);

        public int EDwithin(Geometry gs, double dist, bool spheroid)
            => Meos.EdwithinTgeoGeo(this.Ptr, gs.Ptr, dist, spheroid);

        public int EDwithin(TGeometry temp2, double dist, bool spheroid)
            => Meos.EdwithinTgeoTgeo(this.Ptr, temp2.Ptr, dist, spheroid);

        public int EIntersects(Geometry gs)
            => Meos.EintersectsTgeoGeo(this.Ptr, gs.Ptr);

        public int EIntersects(TGeometry temp2)
            => Meos.EintersectsTgeoTgeo(this.Ptr, temp2.Ptr);

        public int ETouches(Geometry gs)
            => Meos.EtouchesTgeoGeo(this.Ptr, gs.Ptr);

        public int ETouches(TGeometry temp2)
            => Meos.EtouchesTgeoTgeo(this.Ptr, temp2.Ptr);

        public int EverEq(Geometry gs)
            => Meos.EverEqTgeoGeo(this.Ptr, gs.Ptr);

        public int EverEq(TGeometry temp2)
            => Meos.EverEqTgeoTgeo(this.Ptr, temp2.Ptr);

        public int EverNe(Geometry gs)
            => Meos.EverNeTgeoGeo(this.Ptr, gs.Ptr);

        public int EverNe(TGeometry temp2)
            => Meos.EverNeTgeoTgeo(this.Ptr, temp2.Ptr);

        public int EverOverlaps(TGeometry temp2)
            => Meos.EverOverlapsTgeoTgeo(this.Ptr, temp2.Ptr);

        public bool Front(TGeometry temp2)
            => Meos.FrontTspatialTspatial(this.Ptr, temp2.Ptr);

        public bool Left(TGeometry temp2)
            => Meos.LeftTspatialTspatial(this.Ptr, temp2.Ptr);

        public double Nad(Geometry gs, bool spheroid)
            => Meos.NadTgeoGeo(this.Ptr, gs.Ptr, spheroid);

        public double Nad(TGeometry temp2, bool spheroid)
            => Meos.NadTgeoTgeo(this.Ptr, temp2.Ptr, spheroid);

        public Temporal? Nai(Geometry gs, bool spheroid)
            => MEOSFactory.WrapTemporal(Meos.NaiTgeoGeo(this.Ptr, gs.Ptr, spheroid));

        public Temporal? Nai(TGeometry temp2, bool spheroid)
            => MEOSFactory.WrapTemporal(Meos.NaiTgeoTgeo(this.Ptr, temp2.Ptr, spheroid));

        public bool Overabove(TGeometry temp2)
            => Meos.OveraboveTspatialTspatial(this.Ptr, temp2.Ptr);

        public bool Overafter(TGeometry temp2)
            => Meos.OverafterTspatialTspatial(this.Ptr, temp2.Ptr);

        public bool Overback(TGeometry temp2)
            => Meos.OverbackTspatialTspatial(this.Ptr, temp2.Ptr);

        public bool Overbefore(TGeometry temp2)
            => Meos.OverbeforeTspatialTspatial(this.Ptr, temp2.Ptr);

        public bool Overbelow(TGeometry temp2)
            => Meos.OverbelowTspatialTspatial(this.Ptr, temp2.Ptr);

        public bool Overfront(TGeometry temp2)
            => Meos.OverfrontTspatialTspatial(this.Ptr, temp2.Ptr);

        public bool Overlaps(TGeometry temp2)
            => Meos.OverlapsTspatialTspatial(this.Ptr, temp2.Ptr);

        public bool Overleft(TGeometry temp2)
            => Meos.OverleftTspatialTspatial(this.Ptr, temp2.Ptr);

        public bool Overright(TGeometry temp2)
            => Meos.OverrightTspatialTspatial(this.Ptr, temp2.Ptr);

        public bool Right(TGeometry temp2)
            => Meos.RightTspatialTspatial(this.Ptr, temp2.Ptr);

        public bool Same(TGeometry temp2)
            => Meos.SameTspatialTspatial(this.Ptr, temp2.Ptr);

        public Geo? ShortestLine(Geometry gs, bool spheroid)
            => MEOSFactory.WrapGeo(Meos.ShortestlineTgeoGeo(this.Ptr, gs.Ptr, spheroid));

        public Geo? ShortestLine(TGeometry temp2, bool spheroid)
            => MEOSFactory.WrapGeo(Meos.ShortestlineTgeoTgeo(this.Ptr, temp2.Ptr, spheroid));

        public Temporal? TContains(Geometry gs)
            => MEOSFactory.WrapTemporal(Meos.TcontainsTgeoGeo(this.Ptr, gs.Ptr));

        public Temporal? TContains(TGeometry temp2)
            => MEOSFactory.WrapTemporal(Meos.TcontainsTgeoTgeo(this.Ptr, temp2.Ptr));

        public Temporal? TCovers(Geometry gs)
            => MEOSFactory.WrapTemporal(Meos.TcoversTgeoGeo(this.Ptr, gs.Ptr));

        public Temporal? TCovers(TGeometry temp2)
            => MEOSFactory.WrapTemporal(Meos.TcoversTgeoTgeo(this.Ptr, temp2.Ptr));

        public Temporal? TDisjoint(Geometry gs)
            => MEOSFactory.WrapTemporal(Meos.TdisjointTgeoGeo(this.Ptr, gs.Ptr));

        public Temporal? TDisjoint(TGeometry temp2)
            => MEOSFactory.WrapTemporal(Meos.TdisjointTgeoTgeo(this.Ptr, temp2.Ptr));

        public Temporal? TDistance(Geometry gs, bool spheroid)
            => MEOSFactory.WrapTemporal(Meos.TdistanceTgeoGeo(this.Ptr, gs.Ptr, spheroid));

        public Temporal? TDistance(TGeometry temp2, bool spheroid)
            => MEOSFactory.WrapTemporal(Meos.TdistanceTgeoTgeo(this.Ptr, temp2.Ptr, spheroid));

        public Temporal? TDwithin(Geometry gs, double dist, bool spheroid)
            => MEOSFactory.WrapTemporal(Meos.TdwithinTgeoGeo(this.Ptr, gs.Ptr, dist, spheroid));

        public Temporal? TDwithin(TGeometry temp2, double dist, bool spheroid)
            => MEOSFactory.WrapTemporal(Meos.TdwithinTgeoTgeo(this.Ptr, temp2.Ptr, dist, spheroid));

        public Temporal? TIntersects(Geometry gs)
            => MEOSFactory.WrapTemporal(Meos.TintersectsTgeoGeo(this.Ptr, gs.Ptr));

        public Temporal? TIntersects(TGeometry temp2)
            => MEOSFactory.WrapTemporal(Meos.TintersectsTgeoTgeo(this.Ptr, temp2.Ptr));

        public Temporal? TTouches(TGeometry temp2)
            => MEOSFactory.WrapTemporal(Meos.TtouchesTgeoTgeo(this.Ptr, temp2.Ptr));

        public Temporal? Teq(TGeometry temp2)
            => MEOSFactory.WrapTemporal(Meos.TeqTemporalTemporal(this.Ptr, temp2.Ptr));

        public Temporal? Teq(Geometry gs)
            => MEOSFactory.WrapTemporal(Meos.TeqTgeoGeo(this.Ptr, gs.Ptr));

        public Temporal? Tne(TGeometry temp2)
            => MEOSFactory.WrapTemporal(Meos.TneTemporalTemporal(this.Ptr, temp2.Ptr));

        public Temporal? Tne(Geometry gs)
            => MEOSFactory.WrapTemporal(Meos.TneTgeoGeo(this.Ptr, gs.Ptr));

        public Temporal? ToTcbuffer()
            => MEOSFactory.WrapTemporal(Meos.TgeometryToTcbuffer(this.Ptr));

        public Temporal? ToTgeography()
            => MEOSFactory.WrapTemporal(Meos.TgeometryToTgeography(this.Ptr));

        public Temporal? ToTgeompoint()
            => MEOSFactory.WrapTemporal(Meos.TgeometryToTgeompoint(this.Ptr));

        public static Temporal? AppendInstantAgg(TGeometry[] values, string interp, double maxdist, Interval maxt)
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

        public static Temporal? AppendSequenceAgg(TGeometry[] values)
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
            => TGeometry.FromText(str);

        public static Temporal? FromHexEWKB(string hexwkb)
            => Temporal.FromHexWKB(hexwkb);

        public static Temporal? FromMFJSON(string str)
            => MEOSFactory.WrapTemporal(Meos.TgeometryFromMfjson(str));

        public static Temporal? FromText(string str)
            => MEOSFactory.WrapTemporal(Meos.TgeometryIn(str));

        public static Temporal? MergeAgg(TGeometry[] values)
        {
            IntPtr _state = IntPtr.Zero;
            foreach (var _v in values)
            {
                _state = Meos.TemporalMergeTransfn(_state, _v.Ptr);
            }

            return MEOSFactory.WrapTemporal(Meos.TemporalTaggFinalfn(_state));
        }

        public static Temporal? TCount(TGeometry[] values)
        {
            IntPtr _state = IntPtr.Zero;
            foreach (var _v in values)
            {
                _state = Meos.TemporalTcountTransfn(_state, _v.Ptr);
            }

            return MEOSFactory.WrapTemporal(Meos.TemporalTaggFinalfn(_state));
        }

        public static Temporal? WCount(TGeometry[] values, Interval interv)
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
