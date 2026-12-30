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
    /// <summary>Temporal points. API-level intermediate (C predicate tpoint_type + the tpoint_* method family); NOT drawn in the manual Figure 7.1 (a conceptual diagram) but required so the tpoint_* methods bind to a class — see correction OM-M6.</summary>
    [System.CodeDom.Compiler.GeneratedCode("MEOS.NET.ObjectGen", "0.1.0")]
    public class TPoint : TGeo
    {
        /// <summary>The value at <paramref name="ptr"/>, owned by
        /// <paramref name="owner"/>, or by a new owner releasing it with
        /// <c>meos_free</c> where none is given.</summary>
        internal TPoint(IntPtr ptr, MEOSHandle? owner = null)
            : base(ptr, owner ?? new MEOSHandle(ptr, static p => Meos.MeosFree(p))) { }

        public int? ATouches(Geo gs)
        {
            using var _held = MEOSHold.Of(this, gs);

            return Meos.AtouchesTpointGeo(this.Ptr, gs?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? AlwaysTouches(Geo gs)
        {
            using var _held = MEOSHold.Of(this, gs);

            return Meos.AtouchesTpointGeo(this.Ptr, gs?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public Temporal? AngularDifference()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.TpointAngularDifference(this.Ptr));
        }

        public GeomTimes? AsMVTGeom(STBox bounds, int extent, int buffer, bool clip_geom, bool syncdist)
        {
            using var _held = MEOSHold.Of(this, bounds);

            var _answered = Meos.TpointAsMvtgeom(this.Ptr, bounds?.Ptr ?? IntPtr.Zero, extent, buffer, clip_geom, syncdist);

            if (_answered is null)
            {
                return null;
            }

            var _p0 = MEOSFactory.WrapGeo(_answered.Value.Item1);
            var _p1 = _answered.Value.Item2;
            return new GeomTimes(_p0 is Geo _vp0 ? new Geometry(_vp0.Ptr, _vp0.Handle) : null, _p1);
        }

        public Temporal? AtElevation(Span s)
        {
            using var _held = MEOSHold.Of(this, s);

            return MEOSFactory.WrapTemporal(Meos.TpointAtElevation(this.Ptr, s?.Ptr ?? IntPtr.Zero));
        }

        public Temporal? Azimuth()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.TpointAzimuth(this.Ptr));
        }

        public Temporal? Bearing(Geo gs)
        {
            using var _held = MEOSHold.Of(this, gs);

            return MEOSFactory.WrapTemporal(Meos.BearingTpointPoint(this.Ptr, gs?.Ptr ?? IntPtr.Zero));
        }

        public (double[], double[], double[], DateTime[]) Coords()
        {
            using var _held = MEOSHold.Of(this);

            var _answered = Meos.TpointCoords(this.Ptr);

            return (_answered.Item1, _answered.Item2, _answered.Item3, MEOSConvert.ToDateTimeArray(_answered.Item4));
        }

        public Temporal? CumulativeLength(bool spheroid)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.TpointCumulativeLength(this.Ptr, spheroid));
        }

        public double? Direction()
        {
            using var _held = MEOSHold.Of(this);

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

        public int? ETouches(Geo gs)
        {
            using var _held = MEOSHold.Of(this, gs);

            return Meos.EtouchesTpointGeo(this.Ptr, gs?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? EverTouches(Geo gs)
        {
            using var _held = MEOSHold.Of(this, gs);

            return Meos.EtouchesTpointGeo(this.Ptr, gs?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public Temporal? GetX()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.TpointGetX(this.Ptr));
        }

        public Temporal? GetY()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.TpointGetY(this.Ptr));
        }

        public Temporal? GetZ()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.TpointGetZ(this.Ptr));
        }

        public bool IsSimple()
        {
            using var _held = MEOSHold.Of(this);

            return Meos.TpointIsSimple(this.Ptr);
        }

        public double? Length(bool spheroid)
        {
            using var _held = MEOSHold.Of(this);

            return Meos.TpointLength(this.Ptr, spheroid) switch { < 0 => (double?) null, var _answered => _answered };
        }

        public Temporal?[] MakeSimple()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporalArray(Meos.TpointMakeSimple(this.Ptr));
        }

        public Temporal? MinusElevation(Span s)
        {
            using var _held = MEOSHold.Of(this, s);

            return MEOSFactory.WrapTemporal(Meos.TpointMinusElevation(this.Ptr, s?.Ptr ?? IntPtr.Zero));
        }

        public Temporal? Speed(bool spheroid)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.TpointSpeed(this.Ptr, spheroid));
        }

        public Geo? TfloatToGeomeas(Temporal measure, bool segmentize)
        {
            using var _held = MEOSHold.Of(this, measure);

            IntPtr _result = Marshal.AllocHGlobal(8);
            try
            {
                if (!Meos.TpointTfloatToGeomeas(this.Ptr, measure?.Ptr ?? IntPtr.Zero, segmentize, _result))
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
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapGeo(Meos.TpointToGeomeas(this.Ptr, segmentize));
        }

        public Geo? Trajectory(bool unary_union)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapGeo(Meos.TpointTrajectory(this.Ptr, unary_union));
        }

        public Geo? TwCentroid()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapGeo(Meos.TpointTwcentroid(this.Ptr));
        }

        public new static TPoint? FromBaseTemp(Geo gs, Temporal temp)
        {
            using var _held = MEOSHold.Of(gs, temp);

            return (TPoint?) MEOSFactory.WrapTemporal(Meos.TpointFromBaseTemp(gs?.Ptr ?? IntPtr.Zero, temp?.Ptr ?? IntPtr.Zero));
        }

        public new static TPoint? FromBaseTstzset(Geo gs, Set s)
        {
            using var _held = MEOSHold.Of(gs, s);

            return (TPoint?) MEOSFactory.WrapTemporal(Meos.TpointseqFromBaseTstzset(gs?.Ptr ?? IntPtr.Zero, s?.Ptr ?? IntPtr.Zero));
        }

        public new static TPoint? FromBaseTstzspan(Geo gs, Span s, string interp)
        {
            using var _held = MEOSHold.Of(gs, s);

            return (TPoint?) MEOSFactory.WrapTemporal(Meos.TpointseqFromBaseTstzspan(gs?.Ptr ?? IntPtr.Zero, s?.Ptr ?? IntPtr.Zero, Meos.InterptypeFromString(interp)));
        }

        public new static TPoint? FromBaseTstzspanset(Geo gs, SpanSet ss, string interp)
        {
            using var _held = MEOSHold.Of(gs, ss);

            return (TPoint?) MEOSFactory.WrapTemporal(Meos.TpointseqsetFromBaseTstzspanset(gs?.Ptr ?? IntPtr.Zero, ss?.Ptr ?? IntPtr.Zero, Meos.InterptypeFromString(interp)));
        }

        public static TPoint? FromGeomeas(Geo gs)
        {
            using var _held = MEOSHold.Of(gs);

            return (TPoint?) MEOSFactory.WrapTemporal(Meos.GeomeasToTpoint(gs?.Ptr ?? IntPtr.Zero));
        }

        public new static TPoint? Make(Geo gs, DateTime t)
        {
            using var _held = MEOSHold.Of(gs);

            return (TPoint?) MEOSFactory.WrapTemporal(Meos.TpointinstMake(gs?.Ptr ?? IntPtr.Zero, MEOSConvert.ToTimestampTz(t)));
        }

        public static Temporal? MakeCoords(double[] xcoords, double[] ycoords, double[]? zcoords, long[] times, int srid, bool geodetic, bool lower_inc, bool upper_inc, string interp, bool normalize)
        {
            if (xcoords.Length != ycoords.Length || (zcoords is not null && xcoords.Length != zcoords.Length) || xcoords.Length != times.Length)
            {
                throw new ArgumentException(
                    "xcoords, ycoords, zcoords and times are read in step, so they hold the same number of elements.");
            }

            GCHandle _xcoords = GCHandle.Alloc(xcoords, GCHandleType.Pinned);
            GCHandle _ycoords = GCHandle.Alloc(ycoords, GCHandleType.Pinned);
            GCHandle _zcoords = GCHandle.Alloc(zcoords, GCHandleType.Pinned);
            GCHandle _times = GCHandle.Alloc(times, GCHandleType.Pinned);
            try
            {
                return MEOSFactory.WrapTemporal(Meos.TpointseqMakeCoords(_xcoords.AddrOfPinnedObject(), _ycoords.AddrOfPinnedObject(), _zcoords.AddrOfPinnedObject(), _times.AddrOfPinnedObject(), xcoords.Length, srid, geodetic, lower_inc, upper_inc, Meos.InterptypeFromString(interp), normalize));
            }
            finally
            {
                _xcoords.Free();
                _ycoords.Free();
                _zcoords.Free();
                _times.Free();
            }
        }

    }
}
