#nullable enable

using System.Runtime.InteropServices;

using MEOS.NET.Enums;
using MEOS.NET.Functions;
using MEOS.NET.Structures;

namespace MEOS.NET.Types
{
    /// <summary>Temporal points. API-level intermediate (C predicate tpoint_type + the tpoint_* method family); NOT drawn in the manual Figure 7.1 (a conceptual diagram) but required so the tpoint_* methods bind to a class — see correction OM-M6.</summary>
    [System.CodeDom.Compiler.GeneratedCode("MEOS.NET.ObjectGen", "0.1.0")]
    public class TPoint : TGeo
    {
        internal TPoint(IntPtr ptr) : base(ptr) { }

        public Temporal? AngularDifference()
            => MEOSFactory.WrapTemporal(Meos.TpointAngularDifference(this.Ptr));

        public (Geo?, long[])? AsMVTGeom(STBox bounds, int extent, int buffer, bool clip_geom)
        {
            var _answered = Meos.TpointAsMvtgeom(this.Ptr, bounds.Ptr, extent, buffer, clip_geom);

            return _answered is null ? null : (MEOSFactory.WrapGeo(_answered.Value.Item1), _answered.Value.Item2);
        }

        public Temporal? AtElevation(Span s)
            => MEOSFactory.WrapTemporal(Meos.TpointAtElevation(this.Ptr, s.Ptr));

        public Temporal? Azimuth()
            => MEOSFactory.WrapTemporal(Meos.TpointAzimuth(this.Ptr));

        public Temporal? Bearing(Geo gs)
            => MEOSFactory.WrapTemporal(Meos.BearingTpointPoint(this.Ptr, gs.Ptr));

        public (double[], double[], double[], DateTime[]) Coords()
        {
            var _answered = Meos.TpointCoords(this.Ptr);

            return (_answered.Item1, _answered.Item2, _answered.Item3, MEOSConvert.ToDateTimeArray(_answered.Item4));
        }

        public Temporal? CumulativeLength(bool spheroid)
            => MEOSFactory.WrapTemporal(Meos.TpointCumulativeLength(this.Ptr, spheroid));

        public double? Direction()
        {
            IntPtr _result = Marshal.AllocHGlobal(8);
            try
            {
                if (!Meos.TpointDirection(this.Ptr, _result))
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

        public Temporal? GetX()
            => MEOSFactory.WrapTemporal(Meos.TpointGetX(this.Ptr));

        public Temporal? GetY()
            => MEOSFactory.WrapTemporal(Meos.TpointGetY(this.Ptr));

        public Temporal? GetZ()
            => MEOSFactory.WrapTemporal(Meos.TpointGetZ(this.Ptr));

        public bool IsSimple()
            => Meos.TpointIsSimple(this.Ptr);

        public double Length(bool spheroid)
            => Meos.TpointLength(this.Ptr, spheroid);

        public Temporal?[] MakeSimple()
            => MEOSFactory.WrapTemporalArray(Meos.TpointMakeSimple(this.Ptr));

        public Temporal? MinusElevation(Span s)
            => MEOSFactory.WrapTemporal(Meos.TpointMinusElevation(this.Ptr, s.Ptr));

        public Temporal? Speed(bool spheroid)
            => MEOSFactory.WrapTemporal(Meos.TpointSpeed(this.Ptr, spheroid));

        public Geo? TfloatToGeomeas(Temporal measure, bool segmentize)
        {
            IntPtr _result = Marshal.AllocHGlobal(8);
            try
            {
                if (!Meos.TpointTfloatToGeomeas(this.Ptr, measure.Ptr, segmentize, _result))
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

        public Geo? ToGeomeas(bool segmentize)
            => MEOSFactory.WrapGeo(Meos.TpointToGeomeas(this.Ptr, segmentize));

        public Geo? Trajectory(bool unary_union)
            => MEOSFactory.WrapGeo(Meos.TpointTrajectory(this.Ptr, unary_union));

        public Geo? Twcentroid()
            => MEOSFactory.WrapGeo(Meos.TpointTwcentroid(this.Ptr));

        public new static Temporal? FromBaseTemp(Geo gs, Temporal temp)
            => MEOSFactory.WrapTemporal(Meos.TpointFromBaseTemp(gs.Ptr, temp.Ptr));

        public static Temporal? FromGeomeas(Geo gs)
            => MEOSFactory.WrapTemporal(Meos.GeomeasToTpoint(gs.Ptr));

    }
}
