#nullable enable

using System.Runtime.InteropServices;

using MEOS.NET.Enums;
using MEOS.NET.Functions;
using MEOS.NET.Structures;

namespace MEOS.NET.Types
{
    /// <summary>The TRGeometry class of the MEOS object model.</summary>
    [System.CodeDom.Compiler.GeneratedCode("MEOS.NET.ObjectGen", "0.1.0")]
    public class TRGeometry : TSpatial
    {
        internal TRGeometry(IntPtr ptr) : base(ptr) { }

        /// <summary>The text MEOS writes this value as.</summary>
        public override string ToString()
            => this.AsText(15);

        public int ACovers(Geometry gs)
            => Meos.AcoversTrgeometryGeo(this.Ptr, gs.Ptr);

        public int ADisjoint(Geometry gs)
            => Meos.AdisjointTrgeometryGeo(this.Ptr, gs.Ptr);

        public int ADisjoint(TRGeometry temp2)
            => Meos.AdisjointTrgeometryTrgeometry(this.Ptr, temp2.Ptr);

        public int ADwithin(Geometry gs, double dist)
            => Meos.AdwithinTrgeometryGeo(this.Ptr, gs.Ptr, dist);

        public int ADwithin(TRGeometry temp2, double dist)
            => Meos.AdwithinTrgeometryTrgeometry(this.Ptr, temp2.Ptr, dist);

        public int AIntersects(Geometry gs)
            => Meos.AintersectsTrgeometryGeo(this.Ptr, gs.Ptr);

        public int AIntersects(TRGeometry temp2)
            => Meos.AintersectsTrgeometryTrgeometry(this.Ptr, temp2.Ptr);

        public int ATouches(Geometry gs)
            => Meos.AtouchesTrgeometryGeo(this.Ptr, gs.Ptr);

        public bool Above(TRGeometry temp2)
            => Meos.AboveTspatialTspatial(this.Ptr, temp2.Ptr);

        public bool Adjacent(TRGeometry temp2)
            => Meos.AdjacentTspatialTspatial(this.Ptr, temp2.Ptr);

        public bool After(TRGeometry temp2)
            => Meos.AfterTspatialTspatial(this.Ptr, temp2.Ptr);

        public int AlwaysEq(Geometry gs)
            => Meos.AlwaysEqTrgeometryGeo(this.Ptr, gs.Ptr);

        public int AlwaysEq(TRGeometry temp2)
            => Meos.AlwaysEqTrgeometryTrgeometry(this.Ptr, temp2.Ptr);

        public int AlwaysNe(Geometry gs)
            => Meos.AlwaysNeTrgeometryGeo(this.Ptr, gs.Ptr);

        public int AlwaysNe(TRGeometry temp2)
            => Meos.AlwaysNeTrgeometryTrgeometry(this.Ptr, temp2.Ptr);

        public int AlwaysOverlaps(STBox bbox)
            => Meos.AlwaysOverlapsTrgeometryStbox(this.Ptr, bbox.Ptr);

        public Temporal? AngularSpeed()
            => MEOSFactory.WrapTemporal(Meos.TrgeometryAngularSpeed(this.Ptr));

        public new string AsEWKT(int maxdd)
            => Meos.TrgeometryAsEwkt(this.Ptr, maxdd);

        public new string AsText(int maxdd)
            => Meos.TrgeometryAsText(this.Ptr, maxdd);

        public new Temporal? AsTinstant()
            => MEOSFactory.WrapTemporal(Meos.TrgeometryAsTinstant(this.Ptr));

        public new Temporal? AsTsequence(string interp)
            => MEOSFactory.WrapTemporal(Meos.TrgeometryAsTsequence(this.Ptr, Meos.InterptypeFromString(interp)));

        public new Temporal? AsTsequenceset(string interp)
            => MEOSFactory.WrapTemporal(Meos.TrgeometryAsTsequenceset(this.Ptr, Meos.InterptypeFromString(interp)));

        public Temporal? AtGeom(Geo gs)
            => MEOSFactory.WrapTemporal(Meos.TrgeometryAtGeom(this.Ptr, gs.Ptr));

        public Temporal? AtStbox(STBox bbox, bool border_inc)
            => MEOSFactory.WrapTemporal(Meos.TrgeometryAtStbox(this.Ptr, bbox.Ptr, border_inc));

        public Temporal? AtValue(Pose pose)
            => MEOSFactory.WrapTemporal(Meos.TrgeometryAtValue(this.Ptr, pose.Ptr));

        public bool Back(TRGeometry temp2)
            => Meos.BackTspatialTspatial(this.Ptr, temp2.Ptr);

        public bool Before(TRGeometry temp2)
            => Meos.BeforeTspatialTspatial(this.Ptr, temp2.Ptr);

        public bool Below(TRGeometry temp2)
            => Meos.BelowTspatialTspatial(this.Ptr, temp2.Ptr);

        public Temporal? BodyPointTrajectory(Geo gs)
            => MEOSFactory.WrapTemporal(Meos.TrgeometryBodyPointTrajectory(this.Ptr, gs.Ptr));

        public Temporal? Centroid()
            => MEOSFactory.WrapTemporal(Meos.TrgeometryCentroid(this.Ptr));

        public bool Contained(TRGeometry temp2)
            => Meos.ContainedTspatialTspatial(this.Ptr, temp2.Ptr);

        public bool Contains(TRGeometry temp2)
            => Meos.ContainsTspatialTspatial(this.Ptr, temp2.Ptr);

        public Geo? ConvexHull()
            => MEOSFactory.WrapGeo(Meos.TrgeometryConvexHull(this.Ptr));

        public Temporal? CumulativeLength()
            => MEOSFactory.WrapTemporal(Meos.TrgeometryCumulativeLength(this.Ptr));

        public int ECovers(Geometry gs)
            => Meos.EcoversTrgeometryGeo(this.Ptr, gs.Ptr);

        public int EDisjoint(Geometry gs)
            => Meos.EdisjointTrgeometryGeo(this.Ptr, gs.Ptr);

        public int EDisjoint(TRGeometry temp2)
            => Meos.EdisjointTrgeometryTrgeometry(this.Ptr, temp2.Ptr);

        public int EDwithin(Geometry gs, double dist)
            => Meos.EdwithinTrgeometryGeo(this.Ptr, gs.Ptr, dist);

        public int EDwithin(TRGeometry temp2, double dist)
            => Meos.EdwithinTrgeometryTrgeometry(this.Ptr, temp2.Ptr, dist);

        public int EIntersects(Geometry gs)
            => Meos.EintersectsTrgeometryGeo(this.Ptr, gs.Ptr);

        public int EIntersects(TRGeometry temp2)
            => Meos.EintersectsTrgeometryTrgeometry(this.Ptr, temp2.Ptr);

        public int ETouches(Geometry gs)
            => Meos.EtouchesTrgeometryGeo(this.Ptr, gs.Ptr);

        public Geo? EndValue()
            => MEOSFactory.WrapGeo(Meos.TrgeometryEndValue(this.Ptr));

        public int EverEq(Geometry gs)
            => Meos.EverEqTrgeometryGeo(this.Ptr, gs.Ptr);

        public int EverEq(TRGeometry temp2)
            => Meos.EverEqTrgeometryTrgeometry(this.Ptr, temp2.Ptr);

        public int EverNe(Geometry gs)
            => Meos.EverNeTrgeometryGeo(this.Ptr, gs.Ptr);

        public int EverNe(TRGeometry temp2)
            => Meos.EverNeTrgeometryTrgeometry(this.Ptr, temp2.Ptr);

        public int EverOverlaps(STBox bbox)
            => Meos.EverOverlapsTrgeometryStbox(this.Ptr, bbox.Ptr);

        public Temporal? Force2D()
            => MEOSFactory.WrapTemporal(Meos.TrgeometryForce2d(this.Ptr));

        public bool Front(TRGeometry temp2)
            => Meos.FrontTspatialTspatial(this.Ptr, temp2.Ptr);

        public Geo? Geom()
            => MEOSFactory.WrapGeo(Meos.TrgeometryGeom(this.Ptr));

        public bool Left(TRGeometry temp2)
            => Meos.LeftTspatialTspatial(this.Ptr, temp2.Ptr);

        public double Length()
            => Meos.TrgeometryLength(this.Ptr);

        public STBox?[] MergeEachNStboxes(int elem_count)
            => MEOSFactory.WrapSTBoxArray(Meos.TrgeometryMergeEachNStboxes(this.Ptr, elem_count));

        public STBox?[] MergeNStboxes(int box_count)
            => MEOSFactory.WrapSTBoxArray(Meos.TrgeometryMergeNStboxes(this.Ptr, box_count));

        public STBox?[] MergeQueryStboxes(STBox query)
            => MEOSFactory.WrapSTBoxArray(Meos.TrgeometryMergeQueryStboxes(this.Ptr, query.Ptr));

        public Temporal? MinusGeom(Geo gs)
            => MEOSFactory.WrapTemporal(Meos.TrgeometryMinusGeom(this.Ptr, gs.Ptr));

        public Temporal? MinusStbox(STBox bbox, bool border_inc)
            => MEOSFactory.WrapTemporal(Meos.TrgeometryMinusStbox(this.Ptr, bbox.Ptr, border_inc));

        public Temporal? MinusValue(Pose pose)
            => MEOSFactory.WrapTemporal(Meos.TrgeometryMinusValue(this.Ptr, pose.Ptr));

        public double Nad(Geometry gs)
            => Meos.NadTrgeometryGeo(this.Ptr, gs.Ptr);

        public double Nad(STBox bbox)
            => Meos.NadTrgeometryStbox(this.Ptr, bbox.Ptr);

        public double Nad(TGeomPoint temp2)
            => Meos.NadTrgeometryTpoint(this.Ptr, temp2.Ptr);

        public double Nad(TRGeometry temp2)
            => Meos.NadTrgeometryTrgeometry(this.Ptr, temp2.Ptr);

        public Temporal? Nai(Geometry gs)
            => MEOSFactory.WrapTemporal(Meos.NaiTrgeometryGeo(this.Ptr, gs.Ptr));

        public Temporal? Nai(TGeomPoint temp2)
            => MEOSFactory.WrapTemporal(Meos.NaiTrgeometryTpoint(this.Ptr, temp2.Ptr));

        public Temporal? Nai(TRGeometry temp2)
            => MEOSFactory.WrapTemporal(Meos.NaiTrgeometryTrgeometry(this.Ptr, temp2.Ptr));

        public bool Overabove(TRGeometry temp2)
            => Meos.OveraboveTspatialTspatial(this.Ptr, temp2.Ptr);

        public bool Overafter(TRGeometry temp2)
            => Meos.OverafterTspatialTspatial(this.Ptr, temp2.Ptr);

        public bool Overback(TRGeometry temp2)
            => Meos.OverbackTspatialTspatial(this.Ptr, temp2.Ptr);

        public bool Overbefore(TRGeometry temp2)
            => Meos.OverbeforeTspatialTspatial(this.Ptr, temp2.Ptr);

        public bool Overbelow(TRGeometry temp2)
            => Meos.OverbelowTspatialTspatial(this.Ptr, temp2.Ptr);

        public bool Overfront(TRGeometry temp2)
            => Meos.OverfrontTspatialTspatial(this.Ptr, temp2.Ptr);

        public bool Overlaps(TRGeometry temp2)
            => Meos.OverlapsTspatialTspatial(this.Ptr, temp2.Ptr);

        public bool Overleft(TRGeometry temp2)
            => Meos.OverleftTspatialTspatial(this.Ptr, temp2.Ptr);

        public bool Overright(TRGeometry temp2)
            => Meos.OverrightTspatialTspatial(this.Ptr, temp2.Ptr);

        public Temporal? Pitch()
            => MEOSFactory.WrapTemporal(Meos.TrgeometryPitch(this.Ptr));

        public Set? Points()
            => MEOSFactory.WrapSet(Meos.TrgeometryPoints(this.Ptr));

        public bool Right(TRGeometry temp2)
            => Meos.RightTspatialTspatial(this.Ptr, temp2.Ptr);

        public Temporal? Roll()
            => MEOSFactory.WrapTemporal(Meos.TrgeometryRoll(this.Ptr));

        public Temporal? Rotate(double angle, double x0, double y0)
            => MEOSFactory.WrapTemporal(Meos.TrgeometryRotate(this.Ptr, angle, x0, y0));

        public Temporal? RotateX(double angle)
            => MEOSFactory.WrapTemporal(Meos.TrgeometryRotateX(this.Ptr, angle));

        public Temporal? RotateY(double angle)
            => MEOSFactory.WrapTemporal(Meos.TrgeometryRotateY(this.Ptr, angle));

        public Temporal? RotateZ(double angle)
            => MEOSFactory.WrapTemporal(Meos.TrgeometryRotateZ(this.Ptr, angle));

        public bool Same(TRGeometry temp2)
            => Meos.SameTspatialTspatial(this.Ptr, temp2.Ptr);

        public Geo? ShortestLine(Geometry gs)
            => MEOSFactory.WrapGeo(Meos.ShortestlineTrgeometryGeo(this.Ptr, gs.Ptr));

        public Geo? ShortestLine(TGeomPoint temp2)
            => MEOSFactory.WrapGeo(Meos.ShortestlineTrgeometryTpoint(this.Ptr, temp2.Ptr));

        public Geo? ShortestLine(TRGeometry temp2)
            => MEOSFactory.WrapGeo(Meos.ShortestlineTrgeometryTrgeometry(this.Ptr, temp2.Ptr));

        public STBox?[] SpaceBoxes(double xsize, double ysize, double zsize, Geo sorigin, bool bitmatrix, bool border_inc)
            => MEOSFactory.WrapSTBoxArray(Meos.TrgeometrySpaceBoxes(this.Ptr, xsize, ysize, zsize, sorigin.Ptr, bitmatrix, border_inc));

        public STBox?[] SpaceTimeBoxes(double xsize, double ysize, double zsize, Interval duration, Geo sorigin, DateTime torigin, bool bitmatrix, bool border_inc)
        {
            IntPtr _duration = Marshal.AllocHGlobal(Marshal.SizeOf<Interval>());
            try
            {
                Marshal.StructureToPtr(duration, _duration, false);
                return MEOSFactory.WrapSTBoxArray(Meos.TrgeometrySpaceTimeBoxes(this.Ptr, xsize, ysize, zsize, _duration, sorigin.Ptr, MEOSConvert.ToTimestampTz(torigin), bitmatrix, border_inc));
            }
            finally
            {
                Marshal.FreeHGlobal(_duration);
            }
        }

        public double SpaceTimeVolume()
            => Meos.TrgeometrySpaceTimeVolume(this.Ptr);

        public Temporal? Speed()
            => MEOSFactory.WrapTemporal(Meos.TrgeometrySpeed(this.Ptr));

        public STBox?[] SplitEachNStboxes(int elem_count)
            => MEOSFactory.WrapSTBoxArray(Meos.TrgeometrySplitEachNStboxes(this.Ptr, elem_count));

        public STBox?[] SplitNStboxes(int box_count)
            => MEOSFactory.WrapSTBoxArray(Meos.TrgeometrySplitNStboxes(this.Ptr, box_count));

        public Geo? StartValue()
            => MEOSFactory.WrapGeo(Meos.TrgeometryStartValue(this.Ptr));

        public STBox?[] Stboxes()
            => MEOSFactory.WrapSTBoxArray(Meos.TrgeometryStboxes(this.Ptr));

        public Temporal? TDisjoint(Geometry gs)
            => MEOSFactory.WrapTemporal(Meos.TdisjointTrgeometryGeo(this.Ptr, gs.Ptr));

        public Temporal? TDisjoint(TRGeometry temp2)
            => MEOSFactory.WrapTemporal(Meos.TdisjointTrgeometryTrgeometry(this.Ptr, temp2.Ptr));

        public Temporal? TDistance(Geometry gs)
            => MEOSFactory.WrapTemporal(Meos.TdistanceTrgeometryGeo(this.Ptr, gs.Ptr));

        public Temporal? TDistance(TGeomPoint temp2)
            => MEOSFactory.WrapTemporal(Meos.TdistanceTrgeometryTpoint(this.Ptr, temp2.Ptr));

        public Temporal? TDistance(TRGeometry temp2)
            => MEOSFactory.WrapTemporal(Meos.TdistanceTrgeometryTrgeometry(this.Ptr, temp2.Ptr));

        public Temporal? TDwithin(Geometry gs, double dist)
            => MEOSFactory.WrapTemporal(Meos.TdwithinTrgeometryGeo(this.Ptr, gs.Ptr, dist));

        public Temporal? TDwithin(TRGeometry temp2, double dist)
            => MEOSFactory.WrapTemporal(Meos.TdwithinTrgeometryTrgeometry(this.Ptr, temp2.Ptr, dist));

        public Temporal? TIntersects(Geometry gs)
            => MEOSFactory.WrapTemporal(Meos.TintersectsTrgeometryGeo(this.Ptr, gs.Ptr));

        public Temporal? TIntersects(TRGeometry temp2)
            => MEOSFactory.WrapTemporal(Meos.TintersectsTrgeometryTrgeometry(this.Ptr, temp2.Ptr));

        public Temporal? Teq(Geometry gs)
            => MEOSFactory.WrapTemporal(Meos.TeqTrgeometryGeo(this.Ptr, gs.Ptr));

        public Temporal? Teq(TRGeometry temp2)
            => MEOSFactory.WrapTemporal(Meos.TeqTemporalTemporal(this.Ptr, temp2.Ptr));

        public STBox?[] TimeBoxes(Interval duration, DateTime torigin, bool bitmatrix, bool border_inc)
        {
            IntPtr _duration = Marshal.AllocHGlobal(Marshal.SizeOf<Interval>());
            try
            {
                Marshal.StructureToPtr(duration, _duration, false);
                return MEOSFactory.WrapSTBoxArray(Meos.TrgeometryTimeBoxes(this.Ptr, _duration, MEOSConvert.ToTimestampTz(torigin), bitmatrix, border_inc));
            }
            finally
            {
                Marshal.FreeHGlobal(_duration);
            }
        }

        public Temporal? Tne(Geometry gs)
            => MEOSFactory.WrapTemporal(Meos.TneTrgeometryGeo(this.Ptr, gs.Ptr));

        public Temporal? Tne(TRGeometry temp2)
            => MEOSFactory.WrapTemporal(Meos.TneTemporalTemporal(this.Ptr, temp2.Ptr));

        public Temporal? ToTgeogpoint()
            => MEOSFactory.WrapTemporal(Meos.TrgeometryToTgeogpoint(this.Ptr));

        public Temporal? ToTgeography()
            => MEOSFactory.WrapTemporal(Meos.TrgeometryToTgeography(this.Ptr));

        public Temporal? ToTgeometry()
            => MEOSFactory.WrapTemporal(Meos.TrgeometryToTgeometry(this.Ptr));

        public Temporal? ToTgeompoint()
            => MEOSFactory.WrapTemporal(Meos.TrgeometryToTgeompoint(this.Ptr));

        public Temporal? ToTpose()
            => MEOSFactory.WrapTemporal(Meos.TrgeometryToTpose(this.Ptr));

        public Temporal? Translate(double deltax, double deltay, double deltaz)
            => MEOSFactory.WrapTemporal(Meos.TrgeometryTranslate(this.Ptr, deltax, deltay, deltaz));

        public Geo? TraversedArea(bool unary_union)
            => MEOSFactory.WrapGeo(Meos.TrgeometryTraversedArea(this.Ptr, unary_union));

        public Geo? TwCentroid()
            => MEOSFactory.WrapGeo(Meos.TrgeometryTwcentroid(this.Ptr));

        public (SpanSet?[], Geo?[]) Unnest()
        {
            var _answered = Meos.TrgeometryUnnest(this.Ptr);

            return (MEOSFactory.WrapSpanSetArray(_answered.Item1), MEOSFactory.WrapGeoArray(_answered.Item2));
        }

        public Pose? Value()
            => MEOSFactory.WrapPose(Meos.TrgeometryValue(this.Ptr));

        public Geo? ValueAtTimestamptz(DateTime t, bool strict)
        {
            IntPtr _result = Marshal.AllocHGlobal(8);
            try
            {
                if (!Meos.TrgeometryValueAtTimestamptz(this.Ptr, MEOSConvert.ToTimestampTz(t), strict, _result))
                {
                    return null;
                }

                return MEOSFactory.WrapGeo(Marshal.ReadIntPtr(_result));
            }
            finally
            {
                Marshal.FreeHGlobal(_result);
            }
        }

        public Geo? ValueN(int n)
        {
            IntPtr _result = Marshal.AllocHGlobal(8);
            try
            {
                if (!Meos.TrgeometryValueN(this.Ptr, n, _result))
                {
                    return null;
                }

                return MEOSFactory.WrapGeo(Marshal.ReadIntPtr(_result));
            }
            finally
            {
                Marshal.FreeHGlobal(_result);
            }
        }

        public Pose?[] Values()
            => MEOSFactory.WrapPoseArray(Meos.TrgeometryValues(this.Ptr));

        public Temporal? Yaw()
            => MEOSFactory.WrapTemporal(Meos.TrgeometryYaw(this.Ptr));

        public static Temporal? AppendInstantAgg(TRGeometry[] values, string interp, double maxdist, Interval maxt)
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

        public static Temporal? AppendSequenceAgg(TRGeometry[] values)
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
            => TRGeometry.FromText(str);

        public static Temporal? FromHexEWKB(string hexwkb)
            => Temporal.FromHexWKB(hexwkb);

        public static Temporal? FromMFJSON(string mfjson)
            => MEOSFactory.WrapTemporal(Meos.TrgeometryFromMfjson(mfjson));

        public static Temporal? FromText(string str)
            => MEOSFactory.WrapTemporal(Meos.TrgeometryIn(str));

        public static Temporal? MergeAgg(TRGeometry[] values)
        {
            IntPtr _state = IntPtr.Zero;
            foreach (var _v in values)
            {
                _state = Meos.TemporalMergeTransfn(_state, _v.Ptr);
            }

            return MEOSFactory.WrapTemporal(Meos.TemporalTaggFinalfn(_state));
        }

        public static Temporal? TCount(TRGeometry[] values)
        {
            IntPtr _state = IntPtr.Zero;
            foreach (var _v in values)
            {
                _state = Meos.TemporalTcountTransfn(_state, _v.Ptr);
            }

            return MEOSFactory.WrapTemporal(Meos.TemporalTaggFinalfn(_state));
        }

        public static Temporal? WCount(TRGeometry[] values, Interval interv)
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
