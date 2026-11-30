#nullable enable

using System.Runtime.InteropServices;

using MEOS.NET.Enums;
using MEOS.NET.Functions;
using MEOS.NET.Structures;

namespace MEOS.NET.Types
{
    /// <summary>The TPoseChain class of the MEOS object model.</summary>
    [System.CodeDom.Compiler.GeneratedCode("MEOS.NET.ObjectGen", "0.1.0")]
    public class TPoseChain : TSpatial
    {
        internal TPoseChain(IntPtr ptr) : base(ptr) { }

        /// <summary>The text MEOS writes this value as.</summary>
        public override string ToString()
            => this.AsText(15);

        public bool Above(TPoseChain temp2)
            => Meos.AboveTspatialTspatial(this.Ptr, temp2.Ptr);

        public bool Adjacent(TPoseChain temp2)
            => Meos.AdjacentTspatialTspatial(this.Ptr, temp2.Ptr);

        public bool After(TPoseChain temp2)
            => Meos.AfterTspatialTspatial(this.Ptr, temp2.Ptr);

        public int AlwaysEq(PoseChain posechain)
            => Meos.AlwaysEqTposechainPosechain(this.Ptr, posechain.Ptr);

        public int AlwaysEq(TPoseChain temp2)
            => Meos.AlwaysEqTposechainTposechain(this.Ptr, temp2.Ptr);

        public int AlwaysNe(PoseChain posechain)
            => Meos.AlwaysNeTposechainPosechain(this.Ptr, posechain.Ptr);

        public int AlwaysNe(TPoseChain temp2)
            => Meos.AlwaysNeTposechainTposechain(this.Ptr, temp2.Ptr);

        public int AlwaysOverlaps(STBox bbox)
            => Meos.AlwaysOverlapsTposechainStbox(this.Ptr, bbox.Ptr);

        public string AsGeoPose(int precision)
            => Meos.TposechainAsGeopose(this.Ptr, precision);

        public Temporal? AtStbox(STBox bbox, bool border_inc)
            => MEOSFactory.WrapTemporal(Meos.TposechainAtStbox(this.Ptr, bbox.Ptr, border_inc));

        public Temporal? AtValue(PoseChain pc)
            => MEOSFactory.WrapTemporal(Meos.TposechainAtValue(this.Ptr, pc.Ptr));

        public bool Back(TPoseChain temp2)
            => Meos.BackTspatialTspatial(this.Ptr, temp2.Ptr);

        public bool Before(TPoseChain temp2)
            => Meos.BeforeTspatialTspatial(this.Ptr, temp2.Ptr);

        public bool Below(TPoseChain temp2)
            => Meos.BelowTspatialTspatial(this.Ptr, temp2.Ptr);

        public bool Contained(TPoseChain temp2)
            => Meos.ContainedTspatialTspatial(this.Ptr, temp2.Ptr);

        public bool Contains(TPoseChain temp2)
            => Meos.ContainsTspatialTspatial(this.Ptr, temp2.Ptr);

        public int EDwithin(Geography gs, double dist, bool spheroid)
            => Meos.EdwithinTgeoGeo(this.Ptr, gs.Ptr, dist, spheroid);

        public int EDwithin(Geometry gs, double dist, bool spheroid)
            => Meos.EdwithinTgeoGeo(this.Ptr, gs.Ptr, dist, spheroid);

        public int EDwithin(TPoseChain temp2, double dist, bool spheroid)
            => Meos.EdwithinTgeoTgeo(this.Ptr, temp2.Ptr, dist, spheroid);

        public int EIntersects(Geography gs)
            => Meos.EintersectsTgeoGeo(this.Ptr, gs.Ptr);

        public int EIntersects(Geometry gs)
            => Meos.EintersectsTgeoGeo(this.Ptr, gs.Ptr);

        public int EIntersects(TPoseChain temp2)
            => Meos.EintersectsTgeoTgeo(this.Ptr, temp2.Ptr);

        public PoseChain? EndValue()
            => MEOSFactory.WrapPoseChain(Meos.TposechainEndValue(this.Ptr));

        public int EverEq(PoseChain posechain)
            => Meos.EverEqTposechainPosechain(this.Ptr, posechain.Ptr);

        public int EverEq(TPoseChain temp2)
            => Meos.EverEqTposechainTposechain(this.Ptr, temp2.Ptr);

        public int EverNe(PoseChain posechain)
            => Meos.EverNeTposechainPosechain(this.Ptr, posechain.Ptr);

        public int EverNe(TPoseChain temp2)
            => Meos.EverNeTposechainTposechain(this.Ptr, temp2.Ptr);

        public int EverOverlaps(STBox bbox)
            => Meos.EverOverlapsTposechainStbox(this.Ptr, bbox.Ptr);

        public bool Front(TPoseChain temp2)
            => Meos.FrontTspatialTspatial(this.Ptr, temp2.Ptr);

        public bool Left(TPoseChain temp2)
            => Meos.LeftTspatialTspatial(this.Ptr, temp2.Ptr);

        public Temporal? MinusStbox(STBox bbox, bool border_inc)
            => MEOSFactory.WrapTemporal(Meos.TposechainMinusStbox(this.Ptr, bbox.Ptr, border_inc));

        public Temporal? MinusValue(PoseChain pc)
            => MEOSFactory.WrapTemporal(Meos.TposechainMinusValue(this.Ptr, pc.Ptr));

        public double Nad(Geo gs)
            => Meos.NadTposechainGeo(this.Ptr, gs.Ptr);

        public double Nad(PoseChain pc)
            => Meos.NadTposechainPosechain(this.Ptr, pc.Ptr);

        public double Nad(STBox bbox)
            => Meos.NadTposechainStbox(this.Ptr, bbox.Ptr);

        public double Nad(TPoseChain temp2)
            => Meos.NadTposechainTposechain(this.Ptr, temp2.Ptr);

        public double Nad(Geography gs)
            => Meos.NadTposechainGeo(this.Ptr, gs.Ptr);

        public double Nad(Geometry gs)
            => Meos.NadTposechainGeo(this.Ptr, gs.Ptr);

        public Temporal? Nai(Geo gs)
            => MEOSFactory.WrapTemporal(Meos.NaiTposechainGeo(this.Ptr, gs.Ptr));

        public Temporal? Nai(PoseChain pc)
            => MEOSFactory.WrapTemporal(Meos.NaiTposechainPosechain(this.Ptr, pc.Ptr));

        public Temporal? Nai(TPoseChain temp2)
            => MEOSFactory.WrapTemporal(Meos.NaiTposechainTposechain(this.Ptr, temp2.Ptr));

        public Temporal? Nai(Geography gs)
            => MEOSFactory.WrapTemporal(Meos.NaiTposechainGeo(this.Ptr, gs.Ptr));

        public Temporal? Nai(Geometry gs)
            => MEOSFactory.WrapTemporal(Meos.NaiTposechainGeo(this.Ptr, gs.Ptr));

        public int NumPoses()
            => Meos.TposechainNumPoses(this.Ptr);

        public bool Overabove(TPoseChain temp2)
            => Meos.OveraboveTspatialTspatial(this.Ptr, temp2.Ptr);

        public bool Overafter(TPoseChain temp2)
            => Meos.OverafterTspatialTspatial(this.Ptr, temp2.Ptr);

        public bool Overback(TPoseChain temp2)
            => Meos.OverbackTspatialTspatial(this.Ptr, temp2.Ptr);

        public bool Overbefore(TPoseChain temp2)
            => Meos.OverbeforeTspatialTspatial(this.Ptr, temp2.Ptr);

        public bool Overbelow(TPoseChain temp2)
            => Meos.OverbelowTspatialTspatial(this.Ptr, temp2.Ptr);

        public bool Overfront(TPoseChain temp2)
            => Meos.OverfrontTspatialTspatial(this.Ptr, temp2.Ptr);

        public bool Overlaps(TPoseChain temp2)
            => Meos.OverlapsTspatialTspatial(this.Ptr, temp2.Ptr);

        public bool Overleft(TPoseChain temp2)
            => Meos.OverleftTspatialTspatial(this.Ptr, temp2.Ptr);

        public bool Overright(TPoseChain temp2)
            => Meos.OverrightTspatialTspatial(this.Ptr, temp2.Ptr);

        public bool Right(TPoseChain temp2)
            => Meos.RightTspatialTspatial(this.Ptr, temp2.Ptr);

        public Temporal? Rotate(double angle, double x0, double y0)
            => MEOSFactory.WrapTemporal(Meos.TposechainRotate(this.Ptr, angle, x0, y0));

        public Temporal? RotateX(double angle)
            => MEOSFactory.WrapTemporal(Meos.TposechainRotateX(this.Ptr, angle));

        public Temporal? RotateY(double angle)
            => MEOSFactory.WrapTemporal(Meos.TposechainRotateY(this.Ptr, angle));

        public Temporal? RotateZ(double angle)
            => MEOSFactory.WrapTemporal(Meos.TposechainRotateZ(this.Ptr, angle));

        public bool Same(TPoseChain temp2)
            => Meos.SameTspatialTspatial(this.Ptr, temp2.Ptr);

        public Geo? ShortestLine(Geo gs)
            => MEOSFactory.WrapGeo(Meos.ShortestlineTposechainGeo(this.Ptr, gs.Ptr));

        public Geo? ShortestLine(PoseChain pc)
            => MEOSFactory.WrapGeo(Meos.ShortestlineTposechainPosechain(this.Ptr, pc.Ptr));

        public Geo? ShortestLine(TPoseChain temp2)
            => MEOSFactory.WrapGeo(Meos.ShortestlineTposechainTposechain(this.Ptr, temp2.Ptr));

        public Geo? ShortestLine(Geography gs)
            => MEOSFactory.WrapGeo(Meos.ShortestlineTposechainGeo(this.Ptr, gs.Ptr));

        public Geo? ShortestLine(Geometry gs)
            => MEOSFactory.WrapGeo(Meos.ShortestlineTposechainGeo(this.Ptr, gs.Ptr));

        public PoseChain? StartValue()
            => MEOSFactory.WrapPoseChain(Meos.TposechainStartValue(this.Ptr));

        public Temporal? TDistance(Geo gs)
            => MEOSFactory.WrapTemporal(Meos.TdistanceTposechainGeo(this.Ptr, gs.Ptr));

        public Temporal? TDistance(PoseChain pc)
            => MEOSFactory.WrapTemporal(Meos.TdistanceTposechainPosechain(this.Ptr, pc.Ptr));

        public Temporal? TDistance(TPoseChain temp2)
            => MEOSFactory.WrapTemporal(Meos.TdistanceTposechainTposechain(this.Ptr, temp2.Ptr));

        public Temporal? TDistance(Geography gs)
            => MEOSFactory.WrapTemporal(Meos.TdistanceTposechainGeo(this.Ptr, gs.Ptr));

        public Temporal? TDistance(Geometry gs)
            => MEOSFactory.WrapTemporal(Meos.TdistanceTposechainGeo(this.Ptr, gs.Ptr));

        public Temporal? Teq(PoseChain posechain)
            => MEOSFactory.WrapTemporal(Meos.TeqTposechainPosechain(this.Ptr, posechain.Ptr));

        public Temporal? Teq(TPoseChain temp2)
            => MEOSFactory.WrapTemporal(Meos.TeqTemporalTemporal(this.Ptr, temp2.Ptr));

        public Temporal? Tne(PoseChain posechain)
            => MEOSFactory.WrapTemporal(Meos.TneTposechainPosechain(this.Ptr, posechain.Ptr));

        public Temporal? Tne(TPoseChain temp2)
            => MEOSFactory.WrapTemporal(Meos.TneTemporalTemporal(this.Ptr, temp2.Ptr));

        public Temporal? ToTgeogpoint()
            => MEOSFactory.WrapTemporal(Meos.TposechainToTgeogpoint(this.Ptr));

        public Temporal? ToTgeompoint()
            => MEOSFactory.WrapTemporal(Meos.TposechainToTgeompoint(this.Ptr));

        public Temporal? ToTpose()
            => MEOSFactory.WrapTemporal(Meos.TposechainToTpose(this.Ptr));

        public Temporal? Translate(double deltax, double deltay, double deltaz)
            => MEOSFactory.WrapTemporal(Meos.TposechainTranslate(this.Ptr, deltax, deltay, deltaz));

        public (SpanSet?[], PoseChain?[]) Unnest()
        {
            var _answered = Meos.TposechainUnnest(this.Ptr);

            return (MEOSFactory.WrapSpanSetArray(_answered.Item1), MEOSFactory.WrapPoseChainArray(_answered.Item2));
        }

        public PoseChain? Value()
            => MEOSFactory.WrapPoseChain(Meos.TposechainValue(this.Ptr));

        public PoseChain? ValueAtTimestamptz(DateTime t, bool strict)
        {
            IntPtr _result = Marshal.AllocHGlobal(8);
            try
            {
                if (!Meos.TposechainValueAtTimestamptz(this.Ptr, MEOSConvert.ToTimestampTz(t), strict, _result))
                {
                    return null;
                }

                return MEOSFactory.WrapPoseChain(Marshal.ReadIntPtr(_result));
            }
            finally
            {
                Marshal.FreeHGlobal(_result);
            }
        }

        public PoseChain? ValueN(int n)
        {
            IntPtr _result = Marshal.AllocHGlobal(8);
            try
            {
                if (!Meos.TposechainValueN(this.Ptr, n, _result))
                {
                    return null;
                }

                return MEOSFactory.WrapPoseChain(Marshal.ReadIntPtr(_result));
            }
            finally
            {
                Marshal.FreeHGlobal(_result);
            }
        }

        public PoseChain?[] Values()
            => MEOSFactory.WrapPoseChainArray(Meos.TposechainValues(this.Ptr));

        public static Temporal? AppendInstantAgg(TPoseChain[] values, string interp, double maxdist, Interval maxt)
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

        public static Temporal? AppendSequenceAgg(TPoseChain[] values)
        {
            IntPtr _state = IntPtr.Zero;
            foreach (var _v in values)
            {
                _state = Meos.TemporalAppTseqTransfn(_state, _v.Ptr);
            }

            return MEOSFactory.WrapTemporal(Meos.TemporalAppendFinalfn(_state));
        }

        public static Temporal? FromBaseTemp(PoseChain pc, Temporal temp)
            => MEOSFactory.WrapTemporal(Meos.TposechainFromBaseTemp(pc.Ptr, temp.Ptr));

        public static Temporal? FromEWKB(byte[] wkb)
            => Temporal.FromBinary(wkb);

        public static Temporal? FromEWKT(string str)
            => TPoseChain.FromText(str);

        public static Temporal? FromGeoPose(string json)
            => MEOSFactory.WrapTemporal(Meos.TposechainFromGeopose(json));

        public static Temporal? FromHexEWKB(string hexwkb)
            => Temporal.FromHexWKB(hexwkb);

        public static Temporal? FromMFJSON(string mfjson)
            => MEOSFactory.WrapTemporal(Meos.TposechainFromMfjson(mfjson));

        public static Temporal? FromText(string str)
            => MEOSFactory.WrapTemporal(Meos.TposechainIn(str));

        public static Temporal? MergeAgg(TPoseChain[] values)
        {
            IntPtr _state = IntPtr.Zero;
            foreach (var _v in values)
            {
                _state = Meos.TemporalMergeTransfn(_state, _v.Ptr);
            }

            return MEOSFactory.WrapTemporal(Meos.TemporalTaggFinalfn(_state));
        }

        public static Temporal? TCount(TPoseChain[] values)
        {
            IntPtr _state = IntPtr.Zero;
            foreach (var _v in values)
            {
                _state = Meos.TemporalTcountTransfn(_state, _v.Ptr);
            }

            return MEOSFactory.WrapTemporal(Meos.TemporalTaggFinalfn(_state));
        }

        public static Temporal? WCount(TPoseChain[] values, Interval interv)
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
