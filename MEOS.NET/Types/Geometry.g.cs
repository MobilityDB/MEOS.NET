#nullable enable

using System.Runtime.InteropServices;

using MEOS.NET.Enums;
using MEOS.NET.Functions;
using MEOS.NET.Structures;

namespace MEOS.NET.Types
{
    /// <summary>The Geometry class of the MEOS object model.</summary>
    [System.CodeDom.Compiler.GeneratedCode("MEOS.NET.ObjectGen", "0.1.0")]
    public class Geometry : Geo
    {
        internal Geometry(IntPtr ptr) : base(ptr) { }

        public int AContains(TGeo temp)
            => Meos.AcontainsGeoTgeo(this.Ptr, temp.Ptr);

        public int AContains(TCBuffer temp)
            => Meos.AcontainsGeoTcbuffer(this.Ptr, temp.Ptr);

        public int AContains(TRGeometry temp)
            => Meos.AcontainsGeoTrgeometry(this.Ptr, temp.Ptr);

        public int AContains(TGeomPoint temp)
            => Meos.AcontainsGeoTgeo(this.Ptr, temp.Ptr);

        public int AContains(TGeometry temp)
            => Meos.AcontainsGeoTgeo(this.Ptr, temp.Ptr);

        public int ACovers(TGeo temp)
            => Meos.AcoversGeoTgeo(this.Ptr, temp.Ptr);

        public int ACovers(TCBuffer temp)
            => Meos.AcoversGeoTcbuffer(this.Ptr, temp.Ptr);

        public int ACovers(TRGeometry temp)
            => Meos.AcoversGeoTrgeometry(this.Ptr, temp.Ptr);

        public int ACovers(TGeomPoint temp)
            => Meos.AcoversGeoTgeo(this.Ptr, temp.Ptr);

        public int ACovers(TGeometry temp)
            => Meos.AcoversGeoTgeo(this.Ptr, temp.Ptr);

        public int ADisjoint(TCBuffer temp)
            => Meos.AdisjointGeoTcbuffer(this.Ptr, temp.Ptr);

        public int ADisjoint(TGeomPoint temp)
            => Meos.AdisjointGeoTgeo(this.Ptr, temp.Ptr);

        public int ADisjoint(TGeometry temp)
            => Meos.AdisjointGeoTgeo(this.Ptr, temp.Ptr);

        public int ADwithin(TCBuffer temp, double dist)
            => Meos.AdwithinGeoTcbuffer(this.Ptr, temp.Ptr, dist);

        public int ADwithin(TGeomPoint temp, double dist, bool spheroid)
            => Meos.AdwithinGeoTgeo(this.Ptr, temp.Ptr, dist, spheroid);

        public int ADwithin(TGeometry temp, double dist, bool spheroid)
            => Meos.AdwithinGeoTgeo(this.Ptr, temp.Ptr, dist, spheroid);

        public int AIntersects(TCBuffer temp)
            => Meos.AintersectsGeoTcbuffer(this.Ptr, temp.Ptr);

        public int AIntersects(TGeomPoint temp)
            => Meos.AintersectsGeoTgeo(this.Ptr, temp.Ptr);

        public int AIntersects(TGeometry temp)
            => Meos.AintersectsGeoTgeo(this.Ptr, temp.Ptr);

        public int ATouches(TGeometry temp)
            => Meos.AtouchesGeoTgeo(this.Ptr, temp.Ptr);

        public int ATouches(TGeomPoint temp)
            => Meos.AtouchesGeoTpoint(this.Ptr, temp.Ptr);

        public int ATouches(TCBuffer temp)
            => Meos.AtouchesGeoTcbuffer(this.Ptr, temp.Ptr);

        public int AlwaysEq(TRGeometry temp)
            => Meos.AlwaysEqGeoTrgeometry(this.Ptr, temp.Ptr);

        public int AlwaysEq(TGeomPoint temp)
            => Meos.AlwaysEqGeoTgeo(this.Ptr, temp.Ptr);

        public int AlwaysEq(TGeometry temp)
            => Meos.AlwaysEqGeoTgeo(this.Ptr, temp.Ptr);

        public int AlwaysNe(TRGeometry temp)
            => Meos.AlwaysNeGeoTrgeometry(this.Ptr, temp.Ptr);

        public int AlwaysNe(TGeomPoint temp)
            => Meos.AlwaysNeGeoTgeo(this.Ptr, temp.Ptr);

        public int AlwaysNe(TGeometry temp)
            => Meos.AlwaysNeGeoTgeo(this.Ptr, temp.Ptr);

        public string AsMFJSON(int option, int precision, string srs)
            => this.AsGeoJSON(option, precision, srs);

        public double? Azimuth(Geo gs2)
        {
            IntPtr _result = Marshal.AllocHGlobal(8);
            try
            {
                if (!Meos.GeomAzimuth(this.Ptr, gs2.Ptr, _result))
                {
                    return null;
                }

                return Marshal.PtrToStructure<double>(_result);
            }
            finally
            {
                Marshal.FreeHGlobal(_result);
            }
        }

        public double? Bearing(Geometry gs2)
        {
            IntPtr _result = Marshal.AllocHGlobal(8);
            try
            {
                if (!Meos.BearingPointPoint(this.Ptr, gs2.Ptr, _result))
                {
                    return null;
                }

                return Marshal.PtrToStructure<double>(_result);
            }
            finally
            {
                Marshal.FreeHGlobal(_result);
            }
        }

        public Temporal? Bearing(TGeomPoint temp)
            => MEOSFactory.WrapTemporal(Meos.BearingPointTpoint(this.Ptr, temp.Ptr));

        public Geo? Boundary()
            => MEOSFactory.WrapGeo(Meos.GeomBoundary(this.Ptr));

        public Geo? Buffer(double size, string options)
            => MEOSFactory.WrapGeo(Meos.GeomBuffer(this.Ptr, size, options));

        public bool Contained(GeomSet s)
            => Meos.ContainedGeoSet(this.Ptr, s.Ptr);

        public bool Contains(Geo gs2)
            => Meos.GeomContains(this.Ptr, gs2.Ptr);

        public Geo? ConvexHull()
            => MEOSFactory.WrapGeo(Meos.GeomConvexHull(this.Ptr));

        public bool Covers(Geo gs2)
            => Meos.GeomCovers(this.Ptr, gs2.Ptr);

        public Geo? Difference2d(Geo gs2)
            => MEOSFactory.WrapGeo(Meos.GeomDifference2d(this.Ptr, gs2.Ptr));

        public bool Disjoint(Geo gs2)
            => Meos.GeomDisjoint(this.Ptr, gs2.Ptr);

        public bool Disjoint2d(Geo gs2)
            => Meos.GeomDisjoint2d(this.Ptr, gs2.Ptr);

        public double Distance(Geo gs2)
            => Meos.GeomDistance(this.Ptr, gs2.Ptr);

        public double Distance2d(Geo gs2)
            => Meos.GeomDistance2d(this.Ptr, gs2.Ptr);

        public double Distance3d(Geo gs2)
            => Meos.GeomDistance3d(this.Ptr, gs2.Ptr);

        public bool Dwithin(Geo gs2, double dist)
            => Meos.GeomDwithin(this.Ptr, gs2.Ptr, dist);

        public int EContains(TGeo temp)
            => Meos.EcontainsGeoTgeo(this.Ptr, temp.Ptr);

        public int EContains(TCBuffer temp)
            => Meos.EcontainsGeoTcbuffer(this.Ptr, temp.Ptr);

        public int EContains(TRGeometry temp)
            => Meos.EcontainsGeoTrgeometry(this.Ptr, temp.Ptr);

        public int EContains(TGeomPoint temp)
            => Meos.EcontainsGeoTgeo(this.Ptr, temp.Ptr);

        public int EContains(TGeometry temp)
            => Meos.EcontainsGeoTgeo(this.Ptr, temp.Ptr);

        public int ECovers(TGeo temp)
            => Meos.EcoversGeoTgeo(this.Ptr, temp.Ptr);

        public int ECovers(TCBuffer temp)
            => Meos.EcoversGeoTcbuffer(this.Ptr, temp.Ptr);

        public int ECovers(TRGeometry temp)
            => Meos.EcoversGeoTrgeometry(this.Ptr, temp.Ptr);

        public int ECovers(TGeomPoint temp)
            => Meos.EcoversGeoTgeo(this.Ptr, temp.Ptr);

        public int ECovers(TGeometry temp)
            => Meos.EcoversGeoTgeo(this.Ptr, temp.Ptr);

        public int EDisjoint(TCBuffer temp)
            => Meos.EdisjointGeoTcbuffer(this.Ptr, temp.Ptr);

        public int EDisjoint(TGeomPoint temp)
            => Meos.EdisjointGeoTgeo(this.Ptr, temp.Ptr);

        public int EDisjoint(TGeometry temp)
            => Meos.EdisjointGeoTgeo(this.Ptr, temp.Ptr);

        public int EDwithin(TCBuffer temp, double dist)
            => Meos.EdwithinGeoTcbuffer(this.Ptr, temp.Ptr, dist);

        public int EDwithin(TGeomPoint temp, double dist, bool spheroid)
            => Meos.EdwithinGeoTgeo(this.Ptr, temp.Ptr, dist, spheroid);

        public int EDwithin(TGeometry temp, double dist, bool spheroid)
            => Meos.EdwithinGeoTgeo(this.Ptr, temp.Ptr, dist, spheroid);

        public int EDwithin(TNPoint temp, double dist, bool spheroid)
            => Meos.EdwithinGeoTgeo(this.Ptr, temp.Ptr, dist, spheroid);

        public int EDwithin(TPose temp, double dist, bool spheroid)
            => Meos.EdwithinGeoTgeo(this.Ptr, temp.Ptr, dist, spheroid);

        public int EDwithin(TPoseChain temp, double dist, bool spheroid)
            => Meos.EdwithinGeoTgeo(this.Ptr, temp.Ptr, dist, spheroid);

        public int EDwithin(TQuadbin temp, double dist, bool spheroid)
            => Meos.EdwithinGeoTgeo(this.Ptr, temp.Ptr, dist, spheroid);

        public int EIntersects(TCBuffer temp)
            => Meos.EintersectsGeoTcbuffer(this.Ptr, temp.Ptr);

        public int EIntersects(TGeomPoint temp)
            => Meos.EintersectsGeoTgeo(this.Ptr, temp.Ptr);

        public int EIntersects(TGeometry temp)
            => Meos.EintersectsGeoTgeo(this.Ptr, temp.Ptr);

        public int EIntersects(TNPoint temp)
            => Meos.EintersectsGeoTgeo(this.Ptr, temp.Ptr);

        public int EIntersects(TPose temp)
            => Meos.EintersectsGeoTgeo(this.Ptr, temp.Ptr);

        public int EIntersects(TPoseChain temp)
            => Meos.EintersectsGeoTgeo(this.Ptr, temp.Ptr);

        public int EIntersects(TQuadbin temp)
            => Meos.EintersectsGeoTgeo(this.Ptr, temp.Ptr);

        public int ETouches(TGeometry temp)
            => Meos.EtouchesGeoTgeo(this.Ptr, temp.Ptr);

        public int ETouches(TGeomPoint temp)
            => Meos.EtouchesGeoTpoint(this.Ptr, temp.Ptr);

        public int ETouches(TCBuffer temp)
            => Meos.EtouchesGeoTcbuffer(this.Ptr, temp.Ptr);

        public int EverEq(TRGeometry temp)
            => Meos.EverEqGeoTrgeometry(this.Ptr, temp.Ptr);

        public int EverEq(TGeomPoint temp)
            => Meos.EverEqGeoTgeo(this.Ptr, temp.Ptr);

        public int EverEq(TGeometry temp)
            => Meos.EverEqGeoTgeo(this.Ptr, temp.Ptr);

        public int EverNe(TRGeometry temp)
            => Meos.EverNeGeoTrgeometry(this.Ptr, temp.Ptr);

        public int EverNe(TGeomPoint temp)
            => Meos.EverNeGeoTgeo(this.Ptr, temp.Ptr);

        public int EverNe(TGeometry temp)
            => Meos.EverNeGeoTgeo(this.Ptr, temp.Ptr);

        public Set? Intersection(GeomSet s)
            => MEOSFactory.WrapSet(Meos.IntersectionGeoSet(this.Ptr, s.Ptr));

        public Geo? Intersection2d(Geo gs2)
            => MEOSFactory.WrapGeo(Meos.GeomIntersection2d(this.Ptr, gs2.Ptr));

        public Geo? Intersection2dColl(Geo gs2)
            => MEOSFactory.WrapGeo(Meos.GeomIntersection2dColl(this.Ptr, gs2.Ptr));

        public bool Intersects(Geo gs2)
            => Meos.GeomIntersects(this.Ptr, gs2.Ptr);

        public bool IsSimple()
            => Meos.GeomIsSimple(this.Ptr);

        public double MaxDistance(Geo gs2)
            => Meos.GeomMaxDistance(this.Ptr, gs2.Ptr);

        public (Geo?, double) MinimumBoundingRadius()
        {
            IntPtr _radius = Marshal.AllocHGlobal(8);
            try
            {
                var _answered = Meos.GeomMinimumBoundingRadius(this.Ptr, _radius);

                return (MEOSFactory.WrapGeo(_answered), Marshal.PtrToStructure<double>(_radius));
            }
            finally
            {
                Marshal.FreeHGlobal(_radius);
            }
        }

        public Set? Minus(GeomSet s)
            => MEOSFactory.WrapSet(Meos.MinusGeoSet(this.Ptr, s.Ptr));

        public Geo? OrientedEnvelope()
            => MEOSFactory.WrapGeo(Meos.GeomOrientedEnvelope(this.Ptr));

        public string Relate(Geo gs2)
            => Meos.GeomRelate(this.Ptr, gs2.Ptr);

        public bool RelatePattern(Geo gs2, string patt)
            => Meos.GeomRelatePattern(this.Ptr, gs2.Ptr, patt);

        public Geo? Shortestline2d(Geo gs2)
            => MEOSFactory.WrapGeo(Meos.GeomShortestline2d(this.Ptr, gs2.Ptr));

        public Geo? Shortestline3d(Geo gs2)
            => MEOSFactory.WrapGeo(Meos.GeomShortestline3d(this.Ptr, gs2.Ptr));

        public Geo? Symdifference2d(Geo gs2)
            => MEOSFactory.WrapGeo(Meos.GeomSymdifference2d(this.Ptr, gs2.Ptr));

        public Temporal? TContains(TGeo temp)
            => MEOSFactory.WrapTemporal(Meos.TcontainsGeoTgeo(this.Ptr, temp.Ptr));

        public Temporal? TContains(TCBuffer temp)
            => MEOSFactory.WrapTemporal(Meos.TcontainsGeoTcbuffer(this.Ptr, temp.Ptr));

        public Temporal? TContains(TGeomPoint temp)
            => MEOSFactory.WrapTemporal(Meos.TcontainsGeoTgeo(this.Ptr, temp.Ptr));

        public Temporal? TContains(TGeometry temp)
            => MEOSFactory.WrapTemporal(Meos.TcontainsGeoTgeo(this.Ptr, temp.Ptr));

        public Temporal? TCovers(TGeo temp)
            => MEOSFactory.WrapTemporal(Meos.TcoversGeoTgeo(this.Ptr, temp.Ptr));

        public Temporal? TCovers(TCBuffer temp)
            => MEOSFactory.WrapTemporal(Meos.TcoversGeoTcbuffer(this.Ptr, temp.Ptr));

        public Temporal? TCovers(TGeomPoint temp)
            => MEOSFactory.WrapTemporal(Meos.TcoversGeoTgeo(this.Ptr, temp.Ptr));

        public Temporal? TCovers(TGeometry temp)
            => MEOSFactory.WrapTemporal(Meos.TcoversGeoTgeo(this.Ptr, temp.Ptr));

        public Temporal? TDisjoint(TCBuffer temp)
            => MEOSFactory.WrapTemporal(Meos.TdisjointGeoTcbuffer(this.Ptr, temp.Ptr));

        public Temporal? TDisjoint(TRGeometry temp)
            => MEOSFactory.WrapTemporal(Meos.TdisjointGeoTrgeometry(this.Ptr, temp.Ptr));

        public Temporal? TDisjoint(TGeomPoint temp)
            => MEOSFactory.WrapTemporal(Meos.TdisjointGeoTgeo(this.Ptr, temp.Ptr));

        public Temporal? TDisjoint(TGeometry temp)
            => MEOSFactory.WrapTemporal(Meos.TdisjointGeoTgeo(this.Ptr, temp.Ptr));

        public Temporal? TDwithin(TCBuffer temp, double dist)
            => MEOSFactory.WrapTemporal(Meos.TdwithinGeoTcbuffer(this.Ptr, temp.Ptr, dist));

        public Temporal? TDwithin(TRGeometry temp, double dist)
            => MEOSFactory.WrapTemporal(Meos.TdwithinGeoTrgeometry(this.Ptr, temp.Ptr, dist));

        public Temporal? TDwithin(TGeomPoint temp, double dist, bool spheroid)
            => MEOSFactory.WrapTemporal(Meos.TdwithinGeoTgeo(this.Ptr, temp.Ptr, dist, spheroid));

        public Temporal? TDwithin(TGeometry temp, double dist, bool spheroid)
            => MEOSFactory.WrapTemporal(Meos.TdwithinGeoTgeo(this.Ptr, temp.Ptr, dist, spheroid));

        public Temporal? TIntersects(TCBuffer temp)
            => MEOSFactory.WrapTemporal(Meos.TintersectsGeoTcbuffer(this.Ptr, temp.Ptr));

        public Temporal? TIntersects(TRGeometry temp)
            => MEOSFactory.WrapTemporal(Meos.TintersectsGeoTrgeometry(this.Ptr, temp.Ptr));

        public Temporal? TIntersects(TGeomPoint temp)
            => MEOSFactory.WrapTemporal(Meos.TintersectsGeoTgeo(this.Ptr, temp.Ptr));

        public Temporal? TIntersects(TGeometry temp)
            => MEOSFactory.WrapTemporal(Meos.TintersectsGeoTgeo(this.Ptr, temp.Ptr));

        public Temporal? TTouches(TGeo temp)
            => MEOSFactory.WrapTemporal(Meos.TtouchesGeoTgeo(this.Ptr, temp.Ptr));

        public Temporal? TTouches(TCBuffer temp)
            => MEOSFactory.WrapTemporal(Meos.TtouchesGeoTcbuffer(this.Ptr, temp.Ptr));

        public Temporal? TTouches(TGeomPoint temp)
            => MEOSFactory.WrapTemporal(Meos.TtouchesGeoTgeo(this.Ptr, temp.Ptr));

        public Temporal? TTouches(TGeometry temp)
            => MEOSFactory.WrapTemporal(Meos.TtouchesGeoTgeo(this.Ptr, temp.Ptr));

        public Temporal? Teq(TRGeometry temp)
            => MEOSFactory.WrapTemporal(Meos.TeqGeoTrgeometry(this.Ptr, temp.Ptr));

        public Temporal? Teq(TGeomPoint temp)
            => MEOSFactory.WrapTemporal(Meos.TeqGeoTgeo(this.Ptr, temp.Ptr));

        public Temporal? Teq(TGeometry temp)
            => MEOSFactory.WrapTemporal(Meos.TeqGeoTgeo(this.Ptr, temp.Ptr));

        public Temporal? Tne(TRGeometry temp)
            => MEOSFactory.WrapTemporal(Meos.TneGeoTrgeometry(this.Ptr, temp.Ptr));

        public Temporal? Tne(TGeomPoint temp)
            => MEOSFactory.WrapTemporal(Meos.TneGeoTgeo(this.Ptr, temp.Ptr));

        public Temporal? Tne(TGeometry temp)
            => MEOSFactory.WrapTemporal(Meos.TneGeoTgeo(this.Ptr, temp.Ptr));

        public CBuffer? ToCbuffer()
            => MEOSFactory.WrapCBuffer(Meos.GeomToCbuffer(this.Ptr));

        public Geo? ToGeog()
            => MEOSFactory.WrapGeo(Meos.GeomToGeog(this.Ptr));

        public NSegment? ToNsegment()
            => MEOSFactory.WrapNSegment(Meos.GeomToNsegment(this.Ptr));

        public bool Touches(Geo gs2)
            => Meos.GeomTouches(this.Ptr, gs2.Ptr);

        public Temporal? TposeToTrgeometry(Temporal temp)
            => MEOSFactory.WrapTemporal(Meos.GeometryTposeToTrgeometry(this.Ptr, temp.Ptr));

        public Geo? UnaryUnion()
            => MEOSFactory.WrapGeo(Meos.GeomUnaryUnion(this.Ptr));

        public Set? Union(GeomSet s)
            => MEOSFactory.WrapSet(Meos.UnionGeoSet(this.Ptr, s.Ptr));

        public Geo? Union2d(Geo gs2)
            => MEOSFactory.WrapGeo(Meos.GeomUnion2d(this.Ptr, gs2.Ptr));

        public static Geo? ArrayUnion(Geo[] gsarr)
        {
            IntPtr[] _gsarrValues = new IntPtr[gsarr.Length];
            for (int i = 0; i < gsarr.Length; i++)
            {
                _gsarrValues[i] = gsarr[i].Ptr;
            }

            GCHandle _gsarr = GCHandle.Alloc(_gsarrValues, GCHandleType.Pinned);
            try
            {
                return MEOSFactory.WrapGeo(Meos.GeomArrayUnion(_gsarr.AddrOfPinnedObject(), gsarr.Length));
            }
            finally
            {
                _gsarr.Free();
            }
        }

        public static Geo? FromBinary(byte[] wkb, int srid)
            => Geo.FromEWKB(wkb, srid);

        public static Geo? FromCbufferarr(CBuffer[] cbarr)
        {
            IntPtr[] _cbarrValues = new IntPtr[cbarr.Length];
            for (int i = 0; i < cbarr.Length; i++)
            {
                _cbarrValues[i] = cbarr[i].Ptr;
            }

            GCHandle _cbarr = GCHandle.Alloc(_cbarrValues, GCHandleType.Pinned);
            try
            {
                return MEOSFactory.WrapGeo(Meos.CbufferarrToGeom(_cbarr.AddrOfPinnedObject(), cbarr.Length));
            }
            finally
            {
                _cbarr.Free();
            }
        }

        public static Geo? FromEWKT(string ewkt)
            => MEOSFactory.WrapGeo(Meos.GeomFromEwkt(ewkt));

        public static Geo? FromHexEWKB(string hexwkb)
            => MEOSFactory.WrapGeo(Meos.GeomFromHexewkb(hexwkb));

        public static Geo? FromHexWKB(string hexwkb)
            => Geometry.FromHexEWKB(hexwkb);

        public static Geo? FromMFJSON(string geojson)
            => Geo.FromGeoJSON(geojson);

    }
}
