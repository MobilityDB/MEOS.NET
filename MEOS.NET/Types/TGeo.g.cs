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
    /// <summary>All PostGIS-derived spatiotemporal types (geometry/geography-based). Authoritative parent per MobilityDB manual Ch.7 Figure 7.1 (= the broad C predicate tgeo_type_all). NOTE: the narrower C predicate tgeo_type() and most tgeo_* functions reject points — class membership (manual) is broader than tgeo_* API applicability; see correction OM-M1.</summary>
    [System.CodeDom.Compiler.GeneratedCode("MEOS.NET.ObjectGen", "0.1.0")]
    public class TGeo : TSpatial
    {
        /// <summary>The value at <paramref name="ptr"/>, owned by
        /// <paramref name="owner"/>, or by a new owner releasing it with
        /// <c>meos_free</c> where none is given.</summary>
        internal TGeo(IntPtr ptr, MEOSHandle? owner = null)
            : base(ptr, owner ?? new MEOSHandle(ptr, static p => Meos.MeosFree(p))) { }

        public int? ADisjoint(Geo gs)
        {
            using var _held = MEOSHold.Of(this, gs);

            return Meos.AdisjointTgeoGeo(this.Ptr, gs?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? ADisjoint(TGeo temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.AdisjointTgeoTgeo(this.Ptr, temp2?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? ADwithin(Geo gs, double dist, bool spheroid)
        {
            using var _held = MEOSHold.Of(this, gs);

            return Meos.AdwithinTgeoGeo(this.Ptr, gs?.Ptr ?? IntPtr.Zero, dist, spheroid) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? ADwithin(TGeo temp2, double dist, bool spheroid)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.AdwithinTgeoTgeo(this.Ptr, temp2?.Ptr ?? IntPtr.Zero, dist, spheroid) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? AEqual(Geo gs)
        {
            using var _held = MEOSHold.Of(this, gs);

            return Meos.AlwaysEqTgeoGeo(this.Ptr, gs?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? AEqual(TGeo temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.AlwaysEqTgeoTgeo(this.Ptr, temp2?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? AIntersects(Geo gs)
        {
            using var _held = MEOSHold.Of(this, gs);

            return Meos.AintersectsTgeoGeo(this.Ptr, gs?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? AIntersects(TGeo temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.AintersectsTgeoTgeo(this.Ptr, temp2?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? ANotEqual(Geo gs)
        {
            using var _held = MEOSHold.Of(this, gs);

            return Meos.AlwaysNeTgeoGeo(this.Ptr, gs?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? ANotEqual(TGeo temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.AlwaysNeTgeoTgeo(this.Ptr, temp2?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? AOverlaps(STBox bbox)
        {
            using var _held = MEOSHold.Of(this, bbox);

            return Meos.AlwaysOverlapsTgeoStbox(this.Ptr, bbox?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? AOverlaps(TGeo temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.AlwaysOverlapsTgeoTgeo(this.Ptr, temp2?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public Temporal? Affine(double a, double b, double c, double d, double e, double f, double g, double h, double i, double xoff, double yoff, double zoff)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.TgeoAffine(this.Ptr, a, b, c, d, e, f, g, h, i, xoff, yoff, zoff));
        }

        public int? AlwaysDisjoint(Geo gs)
        {
            using var _held = MEOSHold.Of(this, gs);

            return Meos.AdisjointTgeoGeo(this.Ptr, gs?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? AlwaysDisjoint(TGeo temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.AdisjointTgeoTgeo(this.Ptr, temp2?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? AlwaysDwithin(Geo gs, double dist, bool spheroid)
        {
            using var _held = MEOSHold.Of(this, gs);

            return Meos.AdwithinTgeoGeo(this.Ptr, gs?.Ptr ?? IntPtr.Zero, dist, spheroid) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? AlwaysDwithin(TGeo temp2, double dist, bool spheroid)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.AdwithinTgeoTgeo(this.Ptr, temp2?.Ptr ?? IntPtr.Zero, dist, spheroid) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? AlwaysEqual(Geo gs)
        {
            using var _held = MEOSHold.Of(this, gs);

            return Meos.AlwaysEqTgeoGeo(this.Ptr, gs?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? AlwaysEqual(TGeo temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.AlwaysEqTgeoTgeo(this.Ptr, temp2?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? AlwaysIntersects(Geo gs)
        {
            using var _held = MEOSHold.Of(this, gs);

            return Meos.AintersectsTgeoGeo(this.Ptr, gs?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? AlwaysIntersects(TGeo temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.AintersectsTgeoTgeo(this.Ptr, temp2?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? AlwaysNotEqual(Geo gs)
        {
            using var _held = MEOSHold.Of(this, gs);

            return Meos.AlwaysNeTgeoGeo(this.Ptr, gs?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? AlwaysNotEqual(TGeo temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.AlwaysNeTgeoTgeo(this.Ptr, temp2?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? AlwaysOverlaps(STBox bbox)
        {
            using var _held = MEOSHold.Of(this, bbox);

            return Meos.AlwaysOverlapsTgeoStbox(this.Ptr, bbox?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? AlwaysOverlaps(TGeo temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.AlwaysOverlapsTgeoTgeo(this.Ptr, temp2?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public Temporal? AtGeometry(Geo gs)
        {
            using var _held = MEOSHold.Of(this, gs);

            return MEOSFactory.WrapTemporal(Meos.TgeoAtGeom(this.Ptr, gs?.Ptr ?? IntPtr.Zero));
        }

        public Temporal? AtStbox(STBox bbox, bool border_inc)
        {
            using var _held = MEOSHold.Of(this, bbox);

            return MEOSFactory.WrapTemporal(Meos.TgeoAtStbox(this.Ptr, bbox?.Ptr ?? IntPtr.Zero, border_inc));
        }

        public Temporal? AtValue(Geo gs)
        {
            using var _held = MEOSHold.Of(this, gs);

            return MEOSFactory.WrapTemporal(Meos.TgeoAtValue(this.Ptr, gs?.Ptr ?? IntPtr.Zero));
        }

        public Temporal? Centroid(bool spheroid)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.TgeoCentroid(this.Ptr, spheroid));
        }

        public Geo? ConvexHull()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapGeo(Meos.TgeoConvexHull(this.Ptr));
        }

        public int? EDisjoint(Geo gs)
        {
            using var _held = MEOSHold.Of(this, gs);

            return Meos.EdisjointTgeoGeo(this.Ptr, gs?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? EDisjoint(TGeo temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.EdisjointTgeoTgeo(this.Ptr, temp2?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? EDwithin(Geo gs, double dist, bool spheroid)
        {
            using var _held = MEOSHold.Of(this, gs);

            return Meos.EdwithinTgeoGeo(this.Ptr, gs?.Ptr ?? IntPtr.Zero, dist, spheroid) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? EDwithin(TSpatial temp2, double dist, bool spheroid)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.EdwithinTgeoTgeo(this.Ptr, temp2?.Ptr ?? IntPtr.Zero, dist, spheroid) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? EEqual(Geo gs)
        {
            using var _held = MEOSHold.Of(this, gs);

            return Meos.EverEqTgeoGeo(this.Ptr, gs?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? EEqual(TGeo temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.EverEqTgeoTgeo(this.Ptr, temp2?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? EIntersects(Geo gs)
        {
            using var _held = MEOSHold.Of(this, gs);

            return Meos.EintersectsTgeoGeo(this.Ptr, gs?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? EIntersects(TSpatial temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.EintersectsTgeoTgeo(this.Ptr, temp2?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? ENotEqual(Geo gs)
        {
            using var _held = MEOSHold.Of(this, gs);

            return Meos.EverNeTgeoGeo(this.Ptr, gs?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? ENotEqual(TGeo temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.EverNeTgeoTgeo(this.Ptr, temp2?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? EOverlaps(STBox bbox)
        {
            using var _held = MEOSHold.Of(this, bbox);

            return Meos.EverOverlapsTgeoStbox(this.Ptr, bbox?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? EOverlaps(TGeo temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.EverOverlapsTgeoTgeo(this.Ptr, temp2?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public Geo? EndValue()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapGeo(Meos.TgeoEndValue(this.Ptr));
        }

        public int? EverDisjoint(Geo gs)
        {
            using var _held = MEOSHold.Of(this, gs);

            return Meos.EdisjointTgeoGeo(this.Ptr, gs?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? EverDisjoint(TGeo temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.EdisjointTgeoTgeo(this.Ptr, temp2?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? EverDwithin(Geo gs, double dist, bool spheroid)
        {
            using var _held = MEOSHold.Of(this, gs);

            return Meos.EdwithinTgeoGeo(this.Ptr, gs?.Ptr ?? IntPtr.Zero, dist, spheroid) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? EverDwithin(TSpatial temp2, double dist, bool spheroid)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.EdwithinTgeoTgeo(this.Ptr, temp2?.Ptr ?? IntPtr.Zero, dist, spheroid) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? EverEqual(Geo gs)
        {
            using var _held = MEOSHold.Of(this, gs);

            return Meos.EverEqTgeoGeo(this.Ptr, gs?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? EverEqual(TGeo temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.EverEqTgeoTgeo(this.Ptr, temp2?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? EverIntersects(Geo gs)
        {
            using var _held = MEOSHold.Of(this, gs);

            return Meos.EintersectsTgeoGeo(this.Ptr, gs?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? EverIntersects(TSpatial temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.EintersectsTgeoTgeo(this.Ptr, temp2?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? EverNotEqual(Geo gs)
        {
            using var _held = MEOSHold.Of(this, gs);

            return Meos.EverNeTgeoGeo(this.Ptr, gs?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? EverNotEqual(TGeo temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.EverNeTgeoTgeo(this.Ptr, temp2?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? EverOverlaps(STBox bbox)
        {
            using var _held = MEOSHold.Of(this, bbox);

            return Meos.EverOverlapsTgeoStbox(this.Ptr, bbox?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? EverOverlaps(TGeo temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.EverOverlapsTgeoTgeo(this.Ptr, temp2?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public Temporal? Force2D()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.TgeoForce2d(this.Ptr));
        }

        public Temporal? Force3D(double zvalue)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.TgeoForce3d(this.Ptr, zvalue));
        }

        public STBox?[] MergeEachNStboxes(int elem_count)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapSTBoxBlock(Meos.TgeoMergeEachNStboxes(this.Ptr, elem_count));
        }

        public STBox?[] MergeNStboxes(int box_count)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapSTBoxBlock(Meos.TgeoMergeNStboxes(this.Ptr, box_count));
        }

        public STBox?[] MergeQueryStboxes(STBox query)
        {
            using var _held = MEOSHold.Of(this, query);

            return MEOSFactory.WrapSTBoxBlock(Meos.TgeoMergeQueryStboxes(this.Ptr, query?.Ptr ?? IntPtr.Zero));
        }

        public Temporal? MinusGeometry(Geo gs)
        {
            using var _held = MEOSHold.Of(this, gs);

            return MEOSFactory.WrapTemporal(Meos.TgeoMinusGeom(this.Ptr, gs?.Ptr ?? IntPtr.Zero));
        }

        public Temporal? MinusStbox(STBox bbox, bool border_inc)
        {
            using var _held = MEOSHold.Of(this, bbox);

            return MEOSFactory.WrapTemporal(Meos.TgeoMinusStbox(this.Ptr, bbox?.Ptr ?? IntPtr.Zero, border_inc));
        }

        public Temporal? MinusValue(Geo gs)
        {
            using var _held = MEOSHold.Of(this, gs);

            return MEOSFactory.WrapTemporal(Meos.TgeoMinusValue(this.Ptr, gs?.Ptr ?? IntPtr.Zero));
        }

        public double? Nad(Geo gs, bool spheroid)
        {
            using var _held = MEOSHold.Of(this, gs);

            return Meos.NadTgeoGeo(this.Ptr, gs?.Ptr ?? IntPtr.Zero, spheroid) switch { < 0 => (double?) null, var _answered => _answered };
        }

        public double? Nad(STBox bbox, bool spheroid)
        {
            using var _held = MEOSHold.Of(this, bbox);

            return Meos.NadTgeoStbox(this.Ptr, bbox?.Ptr ?? IntPtr.Zero, spheroid) switch { < 0 => (double?) null, var _answered => _answered };
        }

        public double? Nad(TGeo temp2, bool spheroid)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.NadTgeoTgeo(this.Ptr, temp2?.Ptr ?? IntPtr.Zero, spheroid) switch { < 0 => (double?) null, var _answered => _answered };
        }

        public Temporal? Nai(Geo gs, bool spheroid)
        {
            using var _held = MEOSHold.Of(this, gs);

            return MEOSFactory.WrapTemporal(Meos.NaiTgeoGeo(this.Ptr, gs?.Ptr ?? IntPtr.Zero, spheroid));
        }

        public Temporal? Nai(TGeo temp2, bool spheroid)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return MEOSFactory.WrapTemporal(Meos.NaiTgeoTgeo(this.Ptr, temp2?.Ptr ?? IntPtr.Zero, spheroid));
        }

        public Temporal? Rotate(double angle, double x0, double y0)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.TgeoRotate(this.Ptr, angle, x0, y0));
        }

        public Temporal? RotateOrigin(double angle, Geo origin)
        {
            using var _held = MEOSHold.Of(this, origin);

            return MEOSFactory.WrapTemporal(Meos.TgeoRotateOrigin(this.Ptr, angle, origin?.Ptr ?? IntPtr.Zero));
        }

        public Temporal? RotateX(double angle)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.TgeoRotateX(this.Ptr, angle));
        }

        public Temporal? RotateY(double angle)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.TgeoRotateY(this.Ptr, angle));
        }

        public Temporal? RotateZ(double angle)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.TgeoRotateZ(this.Ptr, angle));
        }

        public Temporal? Scale(double xfactor, double yfactor, double zfactor)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.TgeoScale(this.Ptr, xfactor, yfactor, zfactor));
        }

        public Temporal? ScaleGeo(Geo scale)
        {
            using var _held = MEOSHold.Of(this, scale);

            return MEOSFactory.WrapTemporal(Meos.TgeoScaleGeo(this.Ptr, scale?.Ptr ?? IntPtr.Zero));
        }

        public Temporal? ScaleGeoOrigin(Geo scale, Geo sorigin)
        {
            using var _held = MEOSHold.Of(this, scale, sorigin);

            return MEOSFactory.WrapTemporal(Meos.TgeoScaleGeoOrigin(this.Ptr, scale?.Ptr ?? IntPtr.Zero, sorigin?.Ptr ?? IntPtr.Zero));
        }

        public Geo? ShortestLine(Geo gs, bool spheroid)
        {
            using var _held = MEOSHold.Of(this, gs);

            return MEOSFactory.WrapGeo(Meos.ShortestlineTgeoGeo(this.Ptr, gs?.Ptr ?? IntPtr.Zero, spheroid));
        }

        public Geo? ShortestLine(TGeo temp2, bool spheroid)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return MEOSFactory.WrapGeo(Meos.ShortestlineTgeoTgeo(this.Ptr, temp2?.Ptr ?? IntPtr.Zero, spheroid));
        }

        public STBox?[] SpaceBoxes(double xsize, double ysize, double zsize, Geo sorigin, bool bitmatrix, bool border_inc)
        {
            using var _held = MEOSHold.Of(this, sorigin);

            return MEOSFactory.WrapSTBoxBlock(Meos.TgeoSpaceBoxes(this.Ptr, xsize, ysize, zsize, sorigin?.Ptr ?? IntPtr.Zero, bitmatrix, border_inc));
        }

        public STBox?[] SpaceTimeBoxes(double xsize, double ysize, double zsize, Interval duration, Geo sorigin, DateTime torigin, bool bitmatrix, bool border_inc, Text zone)
        {
            using var _held = MEOSHold.Of(this, sorigin, zone);

            IntPtr _duration = Marshal.AllocHGlobal(Marshal.SizeOf<Interval>());
            try
            {
                Marshal.StructureToPtr(duration, _duration, false);
                return MEOSFactory.WrapSTBoxBlock(Meos.TgeoSpaceTimeBoxes(this.Ptr, xsize, ysize, zsize, _duration, sorigin?.Ptr ?? IntPtr.Zero, MEOSConvert.ToTimestampTz(torigin), bitmatrix, border_inc, zone?.Ptr ?? IntPtr.Zero));
            }
            finally
            {
                Marshal.FreeHGlobal(_duration);
            }
        }

        public double? SpaceTimeVolume(bool spheroid)
        {
            using var _held = MEOSHold.Of(this);

            return Meos.TgeoSpaceTimeVolume(this.Ptr, spheroid) switch { < 0 => (double?) null, var _answered => _answered };
        }

        public STBox?[] SplitEachNStboxes(int elem_count)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapSTBoxBlock(Meos.TgeoSplitEachNStboxes(this.Ptr, elem_count));
        }

        public STBox?[] SplitNStboxes(int box_count)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapSTBoxBlock(Meos.TgeoSplitNStboxes(this.Ptr, box_count));
        }

        public Geo? StartValue()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapGeo(Meos.TgeoStartValue(this.Ptr));
        }

        public STBox?[] Stboxes()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapSTBoxBlock(Meos.TgeoStboxes(this.Ptr));
        }

        public Temporal? TDisjoint(Geo gs)
        {
            using var _held = MEOSHold.Of(this, gs);

            return MEOSFactory.WrapTemporal(Meos.TdisjointTgeoGeo(this.Ptr, gs?.Ptr ?? IntPtr.Zero));
        }

        public Temporal? TDisjoint(TGeo temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return MEOSFactory.WrapTemporal(Meos.TdisjointTgeoTgeo(this.Ptr, temp2?.Ptr ?? IntPtr.Zero));
        }

        public Temporal? TDistance(Geo gs, bool spheroid)
        {
            using var _held = MEOSHold.Of(this, gs);

            return MEOSFactory.WrapTemporal(Meos.TdistanceTgeoGeo(this.Ptr, gs?.Ptr ?? IntPtr.Zero, spheroid));
        }

        public Temporal? TDistance(TGeo temp2, bool spheroid)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return MEOSFactory.WrapTemporal(Meos.TdistanceTgeoTgeo(this.Ptr, temp2?.Ptr ?? IntPtr.Zero, spheroid));
        }

        public Temporal? TDwithin(Geo gs, double dist, bool spheroid)
        {
            using var _held = MEOSHold.Of(this, gs);

            return MEOSFactory.WrapTemporal(Meos.TdwithinTgeoGeo(this.Ptr, gs?.Ptr ?? IntPtr.Zero, dist, spheroid));
        }

        public Temporal? TDwithin(TGeo temp2, double dist, bool spheroid)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return MEOSFactory.WrapTemporal(Meos.TdwithinTgeoTgeo(this.Ptr, temp2?.Ptr ?? IntPtr.Zero, dist, spheroid));
        }

        public Temporal? TEqual(Geo gs)
        {
            using var _held = MEOSHold.Of(this, gs);

            return MEOSFactory.WrapTemporal(Meos.TeqTgeoGeo(this.Ptr, gs?.Ptr ?? IntPtr.Zero));
        }

        public Temporal? TIntersects(Geo gs)
        {
            using var _held = MEOSHold.Of(this, gs);

            return MEOSFactory.WrapTemporal(Meos.TintersectsTgeoGeo(this.Ptr, gs?.Ptr ?? IntPtr.Zero));
        }

        public Temporal? TIntersects(TGeo temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return MEOSFactory.WrapTemporal(Meos.TintersectsTgeoTgeo(this.Ptr, temp2?.Ptr ?? IntPtr.Zero));
        }

        public Temporal? TNotEqual(Geo gs)
        {
            using var _held = MEOSHold.Of(this, gs);

            return MEOSFactory.WrapTemporal(Meos.TneTgeoGeo(this.Ptr, gs?.Ptr ?? IntPtr.Zero));
        }

        public Temporal? TTouches(Geo gs)
        {
            using var _held = MEOSHold.Of(this, gs);

            return MEOSFactory.WrapTemporal(Meos.TtouchesTgeoGeo(this.Ptr, gs?.Ptr ?? IntPtr.Zero));
        }

        public Temporal? TemporalDisjoint(Geo gs)
        {
            using var _held = MEOSHold.Of(this, gs);

            return MEOSFactory.WrapTemporal(Meos.TdisjointTgeoGeo(this.Ptr, gs?.Ptr ?? IntPtr.Zero));
        }

        public Temporal? TemporalDisjoint(TGeo temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return MEOSFactory.WrapTemporal(Meos.TdisjointTgeoTgeo(this.Ptr, temp2?.Ptr ?? IntPtr.Zero));
        }

        public Temporal? TemporalDwithin(Geo gs, double dist, bool spheroid)
        {
            using var _held = MEOSHold.Of(this, gs);

            return MEOSFactory.WrapTemporal(Meos.TdwithinTgeoGeo(this.Ptr, gs?.Ptr ?? IntPtr.Zero, dist, spheroid));
        }

        public Temporal? TemporalDwithin(TGeo temp2, double dist, bool spheroid)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return MEOSFactory.WrapTemporal(Meos.TdwithinTgeoTgeo(this.Ptr, temp2?.Ptr ?? IntPtr.Zero, dist, spheroid));
        }

        public Temporal? TemporalEqual(Geo gs)
        {
            using var _held = MEOSHold.Of(this, gs);

            return MEOSFactory.WrapTemporal(Meos.TeqTgeoGeo(this.Ptr, gs?.Ptr ?? IntPtr.Zero));
        }

        public Temporal? TemporalIntersects(Geo gs)
        {
            using var _held = MEOSHold.Of(this, gs);

            return MEOSFactory.WrapTemporal(Meos.TintersectsTgeoGeo(this.Ptr, gs?.Ptr ?? IntPtr.Zero));
        }

        public Temporal? TemporalIntersects(TGeo temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return MEOSFactory.WrapTemporal(Meos.TintersectsTgeoTgeo(this.Ptr, temp2?.Ptr ?? IntPtr.Zero));
        }

        public Temporal? TemporalNotEqual(Geo gs)
        {
            using var _held = MEOSHold.Of(this, gs);

            return MEOSFactory.WrapTemporal(Meos.TneTgeoGeo(this.Ptr, gs?.Ptr ?? IntPtr.Zero));
        }

        public Temporal? TemporalTouches(Geo gs)
        {
            using var _held = MEOSHold.Of(this, gs);

            return MEOSFactory.WrapTemporal(Meos.TtouchesTgeoGeo(this.Ptr, gs?.Ptr ?? IntPtr.Zero));
        }

        public STBox?[] TimeBoxes(Interval duration, DateTime torigin, bool bitmatrix, bool border_inc, Text zone)
        {
            using var _held = MEOSHold.Of(this, zone);

            IntPtr _duration = Marshal.AllocHGlobal(Marshal.SizeOf<Interval>());
            try
            {
                Marshal.StructureToPtr(duration, _duration, false);
                return MEOSFactory.WrapSTBoxBlock(Meos.TgeoTimeBoxes(this.Ptr, _duration, MEOSConvert.ToTimestampTz(torigin), bitmatrix, border_inc, zone?.Ptr ?? IntPtr.Zero));
            }
            finally
            {
                Marshal.FreeHGlobal(_duration);
            }
        }

        public Geo? ToGeomeas()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapGeo(Meos.TgeoToGeomeas(this.Ptr));
        }

        public Temporal? Translate(double deltax, double deltay, double deltaz)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.TgeoTranslate(this.Ptr, deltax, deltay, deltaz));
        }

        public Temporal? Transscale(double deltax, double deltay, double xfactor, double yfactor)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.TgeoTransscale(this.Ptr, deltax, deltay, xfactor, yfactor));
        }

        public Geo? TraversedArea(bool unary_union)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapGeo(Meos.TgeoTraversedArea(this.Ptr, unary_union));
        }

        public Geo? Value()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapGeo(Meos.TgeoValue(this.Ptr));
        }

        public Geo? ValueAtTimestamp(DateTime t, bool strict)
        {
            using var _held = MEOSHold.Of(this);

            IntPtr _result = Marshal.AllocHGlobal(8);
            try
            {
                if (!Meos.TgeoValueAtTimestamptz(this.Ptr, MEOSConvert.ToTimestampTz(t), strict, _result))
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
            using var _held = MEOSHold.Of(this);

            IntPtr _result = Marshal.AllocHGlobal(8);
            try
            {
                if (!Meos.TgeoValueN(this.Ptr, n, _result))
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

        public Geo?[] Values()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapGeoArray(Meos.TgeoValues(this.Ptr));
        }

        public static TGeo? FromBaseTemp(Geo gs, Temporal temp)
        {
            using var _held = MEOSHold.Of(gs, temp);

            return (TGeo?) MEOSFactory.WrapTemporal(Meos.TgeoFromBaseTemp(gs?.Ptr ?? IntPtr.Zero, temp?.Ptr ?? IntPtr.Zero));
        }

        public static TGeo? FromBaseTstzset(Geo gs, Set s)
        {
            using var _held = MEOSHold.Of(gs, s);

            return (TGeo?) MEOSFactory.WrapTemporal(Meos.TgeoseqFromBaseTstzset(gs?.Ptr ?? IntPtr.Zero, s?.Ptr ?? IntPtr.Zero));
        }

        public static TGeo? FromBaseTstzspan(Geo gs, Span s, string interp)
        {
            using var _held = MEOSHold.Of(gs, s);

            return (TGeo?) MEOSFactory.WrapTemporal(Meos.TgeoseqFromBaseTstzspan(gs?.Ptr ?? IntPtr.Zero, s?.Ptr ?? IntPtr.Zero, Meos.InterptypeFromString(interp)));
        }

        public static TGeo? FromBaseTstzspanset(Geo gs, SpanSet ss, string interp)
        {
            using var _held = MEOSHold.Of(gs, ss);

            return (TGeo?) MEOSFactory.WrapTemporal(Meos.TgeoseqsetFromBaseTstzspanset(gs?.Ptr ?? IntPtr.Zero, ss?.Ptr ?? IntPtr.Zero, Meos.InterptypeFromString(interp)));
        }

        public static TGeo? Make(Geo gs, DateTime t)
        {
            using var _held = MEOSHold.Of(gs);

            return (TGeo?) MEOSFactory.WrapTemporal(Meos.TgeoinstMake(gs?.Ptr ?? IntPtr.Zero, MEOSConvert.ToTimestampTz(t)));
        }

    }
}
