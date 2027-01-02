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
    /// <summary>PostGIS-derived values, both of them a GSERIALIZED. Parent of Geometry and Geography exactly as TGeo parents TGeometry and TGeography, so a signature naming the C type alone is typed by the parent and the two spellings stay distinct classes.</summary>
    [System.CodeDom.Compiler.GeneratedCode("MEOS.NET.ObjectGen", "0.1.0")]
    public class Geo : Value
    {
        /// <summary>The value at <paramref name="ptr"/>, owned by
        /// <paramref name="owner"/>, or by a new owner releasing it with
        /// <c>meos_free</c> where none is given.</summary>
        internal Geo(IntPtr ptr, MEOSHandle? owner = null)
            : base(ptr, owner ?? new MEOSHandle(ptr, static p => Meos.MeosFree(p))) { }

        /// <summary>The text MEOS writes this value as.</summary>
        public override string ToString()
            => this.AsText(15);

        public int? AContains(TGeo temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AcontainsGeoTgeo(this.Ptr, temp?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? ACovers(TGeo temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AcoversGeoTgeo(this.Ptr, temp?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? ADisjoint(TGeo temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AdisjointGeoTgeo(this.Ptr, temp?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? ADwithin(TGeo temp, double dist, bool spheroid)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AdwithinGeoTgeo(this.Ptr, temp?.Ptr ?? IntPtr.Zero, dist, spheroid) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? AEqual(TGeo temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AlwaysEqGeoTgeo(this.Ptr, temp?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? AIntersects(TGeo temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AintersectsGeoTgeo(this.Ptr, temp?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? ANotEqual(TGeo temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AlwaysNeGeoTgeo(this.Ptr, temp?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? ATouches(TPoint temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AtouchesGeoTpoint(this.Ptr, temp?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public Geo? Affine(double a, double b, double c, double d, double e, double f, double g, double h, double i, double xoff, double yoff, double zoff)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapGeo(Meos.GeoAffine(this.Ptr, a, b, c, d, e, f, g, h, i, xoff, yoff, zoff));
        }

        public int? AlwaysContains(TGeo temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AcontainsGeoTgeo(this.Ptr, temp?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? AlwaysCovers(TGeo temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AcoversGeoTgeo(this.Ptr, temp?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? AlwaysDisjoint(TGeo temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AdisjointGeoTgeo(this.Ptr, temp?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? AlwaysDwithin(TGeo temp, double dist, bool spheroid)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AdwithinGeoTgeo(this.Ptr, temp?.Ptr ?? IntPtr.Zero, dist, spheroid) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? AlwaysEqual(TGeo temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AlwaysEqGeoTgeo(this.Ptr, temp?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? AlwaysIntersects(TGeo temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AintersectsGeoTgeo(this.Ptr, temp?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? AlwaysNotEqual(TGeo temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AlwaysNeGeoTgeo(this.Ptr, temp?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? AlwaysTouches(TPoint temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AtouchesGeoTpoint(this.Ptr, temp?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public double? Area(bool spheroid)
        {
            using var _held = MEOSHold.Of(this);

            return Meos.GeoArea(this.Ptr, spheroid) switch { < 0 => (double?) null, var _answered => _answered };
        }

        public byte[]? AsBinary(byte variant)
        {
            using var _held = MEOSHold.Of(this);

            IntPtr _size = Marshal.AllocHGlobal(sizeof(long));
            try
            {
                IntPtr _bytes = Meos.GeoAsWkb(this.Ptr, variant, _size);
                if (_bytes == IntPtr.Zero)
                {
                    return null;
                }

                try
                {
                    byte[] _wkb = new byte[Marshal.ReadInt64(_size)];
                    Marshal.Copy(_bytes, _wkb, 0, _wkb.Length);
                    return _wkb;
                }
                finally
                {
                    MEOSHandle.FreeWithMeos(_bytes);
                }
            }
            finally
            {
                Marshal.FreeHGlobal(_size);
            }
        }

        public byte[]? AsEWKB(byte variant)
        {
            using var _held = MEOSHold.Of(this);

            IntPtr _size = Marshal.AllocHGlobal(sizeof(long));
            try
            {
                IntPtr _bytes = Meos.GeoAsEwkb(this.Ptr, variant, _size);
                if (_bytes == IntPtr.Zero)
                {
                    return null;
                }

                try
                {
                    byte[] _wkb = new byte[Marshal.ReadInt64(_size)];
                    Marshal.Copy(_bytes, _wkb, 0, _wkb.Length);
                    return _wkb;
                }
                finally
                {
                    MEOSHandle.FreeWithMeos(_bytes);
                }
            }
            finally
            {
                Marshal.FreeHGlobal(_size);
            }
        }

        public string AsEWKT(int maxdd)
        {
            using var _held = MEOSHold.Of(this);

            return Meos.GeoAsEwkt(this.Ptr, maxdd);
        }

        public string AsGeoJSON(int option, int maxdd, string srs)
        {
            using var _held = MEOSHold.Of(this);

            return Meos.GeoAsGeojson(this.Ptr, option, maxdd, srs);
        }

        public string AsHexEWKB(byte variant)
        {
            using var _held = MEOSHold.Of(this);

            return Meos.GeoAsHexewkb(this.Ptr, variant);
        }

        public string AsHexWKB(byte variant)
        {
            using var _held = MEOSHold.Of(this);

            return Meos.GeoAsHexwkb(this.Ptr, variant);
        }

        public string AsSvg(bool relative, int maxdd)
        {
            using var _held = MEOSHold.Of(this);

            return Meos.GeoAsSvg(this.Ptr, relative, maxdd);
        }

        public string AsText(int maxdd)
        {
            using var _held = MEOSHold.Of(this);

            return Meos.GeoAsText(this.Ptr, maxdd);
        }

        public double? Bearing(Geo gs2)
        {
            using var _held = MEOSHold.Of(this, gs2);

            IntPtr _result = Marshal.AllocHGlobal(8);
            try
            {
                if (!Meos.BearingPointPoint(this.Ptr, gs2?.Ptr ?? IntPtr.Zero, _result))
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

        public Temporal? Bearing(TPoint temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return MEOSFactory.WrapTemporal(Meos.BearingPointTpoint(this.Ptr, temp?.Ptr ?? IntPtr.Zero));
        }

        public Geo? Centroid(bool spheroid)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapGeo(Meos.GeoCentroid(this.Ptr, spheroid));
        }

        public bool Contained(GeoSet s)
        {
            using var _held = MEOSHold.Of(this, s);

            return Meos.ContainedGeoSet(this.Ptr, s?.Ptr ?? IntPtr.Zero);
        }

        public bool Contains(Geo gs2)
        {
            using var _held = MEOSHold.Of(this, gs2);

            return Meos.GeoContains(this.Ptr, gs2?.Ptr ?? IntPtr.Zero);
        }

        public Geo? Copy()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapGeo(Meos.GeoCopy(this.Ptr));
        }

        public bool Covers(Geo gs2)
        {
            using var _held = MEOSHold.Of(this, gs2);

            return Meos.GeoCovers(this.Ptr, gs2?.Ptr ?? IntPtr.Zero);
        }

        public bool Disjoint(Geo gs2, bool spheroid)
        {
            using var _held = MEOSHold.Of(this, gs2);

            return Meos.GeoDisjoint(this.Ptr, gs2?.Ptr ?? IntPtr.Zero, spheroid);
        }

        public double? Distance(Geo gs2, bool spheroid)
        {
            using var _held = MEOSHold.Of(this, gs2);

            return Meos.GeoDistance(this.Ptr, gs2?.Ptr ?? IntPtr.Zero, spheroid) switch { < 0 => (double?) null, var _answered => _answered };
        }

        public bool Dwithin(Geo gs2, double dist, bool spheroid)
        {
            using var _held = MEOSHold.Of(this, gs2);

            return Meos.GeoDwithin(this.Ptr, gs2?.Ptr ?? IntPtr.Zero, dist, spheroid);
        }

        public int? EContains(TGeo temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.EcontainsGeoTgeo(this.Ptr, temp?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? ECovers(TGeo temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.EcoversGeoTgeo(this.Ptr, temp?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? EDisjoint(TGeo temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.EdisjointGeoTgeo(this.Ptr, temp?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? EDwithin(TGeo temp, double dist, bool spheroid)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.EdwithinGeoTgeo(this.Ptr, temp?.Ptr ?? IntPtr.Zero, dist, spheroid) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? EEqual(TGeo temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.EverEqGeoTgeo(this.Ptr, temp?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? EIntersects(TGeo temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.EintersectsGeoTgeo(this.Ptr, temp?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? ENotEqual(TGeo temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.EverNeGeoTgeo(this.Ptr, temp?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? ETouches(TPoint temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.EtouchesGeoTpoint(this.Ptr, temp?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int Equals(Geo gs2)
        {
            using var _held = MEOSHold.Of(this, gs2);

            return Meos.GeoEquals(this.Ptr, gs2?.Ptr ?? IntPtr.Zero);
        }

        public int? EverContains(TGeo temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.EcontainsGeoTgeo(this.Ptr, temp?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? EverCovers(TGeo temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.EcoversGeoTgeo(this.Ptr, temp?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? EverDisjoint(TGeo temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.EdisjointGeoTgeo(this.Ptr, temp?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? EverDwithin(TGeo temp, double dist, bool spheroid)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.EdwithinGeoTgeo(this.Ptr, temp?.Ptr ?? IntPtr.Zero, dist, spheroid) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? EverEqual(TGeo temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.EverEqGeoTgeo(this.Ptr, temp?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? EverIntersects(TGeo temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.EintersectsGeoTgeo(this.Ptr, temp?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? EverNotEqual(TGeo temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.EverNeGeoTgeo(this.Ptr, temp?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? EverTouches(TPoint temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.EtouchesGeoTpoint(this.Ptr, temp?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public Geo? GeometryN(int n)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapGeo(Meos.GeoGeometryN(this.Ptr, n));
        }

        public Set? Intersection(GeoSet s)
        {
            using var _held = MEOSHold.Of(this, s);

            return MEOSFactory.WrapSet(Meos.IntersectionGeoSet(this.Ptr, s?.Ptr ?? IntPtr.Zero));
        }

        public bool Intersects(Geo gs2, bool spheroid)
        {
            using var _held = MEOSHold.Of(this, gs2);

            return Meos.GeoIntersects(this.Ptr, gs2?.Ptr ?? IntPtr.Zero, spheroid);
        }

        public bool IsEmpty()
        {
            using var _held = MEOSHold.Of(this);

            return Meos.GeoIsEmpty(this.Ptr);
        }

        public bool IsUnitary()
        {
            using var _held = MEOSHold.Of(this);

            return Meos.GeoIsUnitary(this.Ptr);
        }

        public double? Length(bool spheroid)
        {
            using var _held = MEOSHold.Of(this);

            return Meos.GeoLength(this.Ptr, spheroid) switch { < 0 => (double?) null, var _answered => _answered };
        }

        public Geo? LineInterpolatePoint(double distance_fraction, bool repeat, bool spheroid)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapGeo(Meos.LineInterpolatePoint(this.Ptr, distance_fraction, repeat, spheroid));
        }

        public double? LineLocatePoint(Geo gs2, bool spheroid)
        {
            using var _held = MEOSHold.Of(this, gs2);

            return Meos.LineLocatePoint(this.Ptr, gs2?.Ptr ?? IntPtr.Zero, spheroid) switch { < 0 => (double?) null, var _answered => _answered };
        }

        public Geo? LineSubstring(double origin, double to, bool spheroid)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapGeo(Meos.LineSubstring(this.Ptr, origin, to, spheroid));
        }

        public double? MaxDistance(Geo gs2)
        {
            using var _held = MEOSHold.Of(this, gs2);

            return Meos.GeoMaxDistance(this.Ptr, gs2?.Ptr ?? IntPtr.Zero) switch { < 0 => (double?) null, var _answered => _answered };
        }

        public int MemSize()
        {
            using var _held = MEOSHold.Of(this);

            return Meos.GeoMemSize(this.Ptr);
        }

        public STBox?[] MergeEachNStboxes(int elem_count)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapSTBoxBlock(Meos.GeoMergeEachNStboxes(this.Ptr, elem_count));
        }

        public STBox?[] MergeNStboxes(int box_count)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapSTBoxBlock(Meos.GeoMergeNStboxes(this.Ptr, box_count));
        }

        public STBox?[] MergeQueryStboxes(STBox query)
        {
            using var _held = MEOSHold.Of(this, query);

            return MEOSFactory.WrapSTBoxBlock(Meos.GeoMergeQueryStboxes(this.Ptr, query?.Ptr ?? IntPtr.Zero));
        }

        public Set? Minus(GeoSet s)
        {
            using var _held = MEOSHold.Of(this, s);

            return MEOSFactory.WrapSet(Meos.MinusGeoSet(this.Ptr, s?.Ptr ?? IntPtr.Zero));
        }

        public int NumGeometries()
        {
            using var _held = MEOSHold.Of(this);

            return Meos.GeoNumGeometries(this.Ptr);
        }

        public int NumPoints()
        {
            using var _held = MEOSHold.Of(this);

            return Meos.GeoNumPoints(this.Ptr);
        }

        public double? Perimeter(bool spheroid)
        {
            using var _held = MEOSHold.Of(this);

            return Meos.GeoPerimeter(this.Ptr, spheroid) switch { < 0 => (double?) null, var _answered => _answered };
        }

        public Geo?[] Pointarr()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapGeoArray(Meos.GeoPointarr(this.Ptr));
        }

        public Geo? Points()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapGeo(Meos.GeoPoints(this.Ptr));
        }

        public string Relate(Geo gs2)
        {
            using var _held = MEOSHold.Of(this, gs2);

            return Meos.GeoRelate(this.Ptr, gs2?.Ptr ?? IntPtr.Zero);
        }

        public bool RelatePattern(Geo gs2, string patt)
        {
            using var _held = MEOSHold.Of(this, gs2);

            return Meos.GeoRelatePattern(this.Ptr, gs2?.Ptr ?? IntPtr.Zero, patt);
        }

        public Geo? Reverse()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapGeo(Meos.GeoReverse(this.Ptr));
        }

        public Geo? Rotate(double angle, double x0, double y0)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapGeo(Meos.GeoRotate(this.Ptr, angle, x0, y0));
        }

        public Geo? RotateOrigin(double angle, Geo origin)
        {
            using var _held = MEOSHold.Of(this, origin);

            return MEOSFactory.WrapGeo(Meos.GeoRotateOrigin(this.Ptr, angle, origin?.Ptr ?? IntPtr.Zero));
        }

        public Geo? RotateX(double angle)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapGeo(Meos.GeoRotateX(this.Ptr, angle));
        }

        public Geo? RotateY(double angle)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapGeo(Meos.GeoRotateY(this.Ptr, angle));
        }

        public Geo? RotateZ(double angle)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapGeo(Meos.GeoRotateZ(this.Ptr, angle));
        }

        public Geo? Round(int maxdd)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapGeo(Meos.GeoRound(this.Ptr, maxdd));
        }

        public int SRID()
        {
            using var _held = MEOSHold.Of(this);

            return Meos.GeoSrid(this.Ptr);
        }

        public bool Same(Geo gs2)
        {
            using var _held = MEOSHold.Of(this, gs2);

            return Meos.GeoSame(this.Ptr, gs2?.Ptr ?? IntPtr.Zero);
        }

        public Geo? Scale(double xfactor, double yfactor, double zfactor)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapGeo(Meos.GeoScale(this.Ptr, xfactor, yfactor, zfactor));
        }

        public Geo? ScaleGeo(Geo scale)
        {
            using var _held = MEOSHold.Of(this, scale);

            return MEOSFactory.WrapGeo(Meos.GeoScaleGeo(this.Ptr, scale?.Ptr ?? IntPtr.Zero));
        }

        public Geo? ScaleGeoOrigin(Geo scale, Geo sorigin)
        {
            using var _held = MEOSHold.Of(this, scale, sorigin);

            return MEOSFactory.WrapGeo(Meos.GeoScaleGeoOrigin(this.Ptr, scale?.Ptr ?? IntPtr.Zero, sorigin?.Ptr ?? IntPtr.Zero));
        }

        public Geo? Segmentize(double max_seg_length)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapGeo(Meos.GeoSegmentize(this.Ptr, max_seg_length));
        }

        public Geo? SetSRID(int srid)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapGeo(Meos.GeoSetSrid(this.Ptr, srid));
        }

        public Geo? ShortestLine(Geo gs2, bool spheroid)
        {
            using var _held = MEOSHold.Of(this, gs2);

            return MEOSFactory.WrapGeo(Meos.GeoShortestline(this.Ptr, gs2?.Ptr ?? IntPtr.Zero, spheroid));
        }

        public STBox?[] SplitEachNStboxes(int elem_count)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapSTBoxBlock(Meos.GeoSplitEachNStboxes(this.Ptr, elem_count));
        }

        public STBox?[] SplitNStboxes(int box_count)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapSTBoxBlock(Meos.GeoSplitNStboxes(this.Ptr, box_count));
        }

        public STBox?[] Stboxes()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapSTBoxBlock(Meos.GeoStboxes(this.Ptr));
        }

        public Temporal? TContains(TGeo temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return MEOSFactory.WrapTemporal(Meos.TcontainsGeoTgeo(this.Ptr, temp?.Ptr ?? IntPtr.Zero));
        }

        public Temporal? TCovers(TGeo temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return MEOSFactory.WrapTemporal(Meos.TcoversGeoTgeo(this.Ptr, temp?.Ptr ?? IntPtr.Zero));
        }

        public Temporal? TDisjoint(TGeo temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return MEOSFactory.WrapTemporal(Meos.TdisjointGeoTgeo(this.Ptr, temp?.Ptr ?? IntPtr.Zero));
        }

        public Temporal? TDwithin(TGeo temp, double dist, bool spheroid)
        {
            using var _held = MEOSHold.Of(this, temp);

            return MEOSFactory.WrapTemporal(Meos.TdwithinGeoTgeo(this.Ptr, temp?.Ptr ?? IntPtr.Zero, dist, spheroid));
        }

        public Temporal? TEqual(TGeo temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return MEOSFactory.WrapTemporal(Meos.TeqGeoTgeo(this.Ptr, temp?.Ptr ?? IntPtr.Zero));
        }

        public Temporal? TIntersects(TGeo temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return MEOSFactory.WrapTemporal(Meos.TintersectsGeoTgeo(this.Ptr, temp?.Ptr ?? IntPtr.Zero));
        }

        public Temporal? TNotEqual(TGeo temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return MEOSFactory.WrapTemporal(Meos.TneGeoTgeo(this.Ptr, temp?.Ptr ?? IntPtr.Zero));
        }

        public Temporal? TTouches(TGeo temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return MEOSFactory.WrapTemporal(Meos.TtouchesGeoTgeo(this.Ptr, temp?.Ptr ?? IntPtr.Zero));
        }

        public Temporal? TemporalContains(TGeo temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return MEOSFactory.WrapTemporal(Meos.TcontainsGeoTgeo(this.Ptr, temp?.Ptr ?? IntPtr.Zero));
        }

        public Temporal? TemporalCovers(TGeo temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return MEOSFactory.WrapTemporal(Meos.TcoversGeoTgeo(this.Ptr, temp?.Ptr ?? IntPtr.Zero));
        }

        public Temporal? TemporalDisjoint(TGeo temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return MEOSFactory.WrapTemporal(Meos.TdisjointGeoTgeo(this.Ptr, temp?.Ptr ?? IntPtr.Zero));
        }

        public Temporal? TemporalDwithin(TGeo temp, double dist, bool spheroid)
        {
            using var _held = MEOSHold.Of(this, temp);

            return MEOSFactory.WrapTemporal(Meos.TdwithinGeoTgeo(this.Ptr, temp?.Ptr ?? IntPtr.Zero, dist, spheroid));
        }

        public Temporal? TemporalEqual(TGeo temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return MEOSFactory.WrapTemporal(Meos.TeqGeoTgeo(this.Ptr, temp?.Ptr ?? IntPtr.Zero));
        }

        public Temporal? TemporalIntersects(TGeo temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return MEOSFactory.WrapTemporal(Meos.TintersectsGeoTgeo(this.Ptr, temp?.Ptr ?? IntPtr.Zero));
        }

        public Temporal? TemporalNotEqual(TGeo temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return MEOSFactory.WrapTemporal(Meos.TneGeoTgeo(this.Ptr, temp?.Ptr ?? IntPtr.Zero));
        }

        public Temporal? TemporalTouches(TGeo temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return MEOSFactory.WrapTemporal(Meos.TtouchesGeoTgeo(this.Ptr, temp?.Ptr ?? IntPtr.Zero));
        }

        public H3Index? ToH3indexCell(int resolution)
        {
            using var _held = MEOSHold.Of(this);

            return Meos.GeoToH3indexCell(this.Ptr, resolution) switch { 0 => (H3Index?) null, var _answered => new H3Index(_answered) };
        }

        public Set? ToH3indexSet(int resolution)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapSet(Meos.GeoToH3indexSet(this.Ptr, resolution));
        }

        public Quadbin ToQuadbinCell(int resolution)
        {
            using var _held = MEOSHold.Of(this);

            return new Quadbin(Meos.GeoToQuadbinCell(this.Ptr, resolution));
        }

        public Set? ToQuadbinSet(int resolution)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapSet(Meos.GeoToQuadbinSet(this.Ptr, resolution));
        }

        public S2Cell ToS2cellCell(int resolution)
        {
            using var _held = MEOSHold.Of(this);

            return new S2Cell(Meos.GeoToS2cellCell(this.Ptr, resolution));
        }

        public Set? ToS2cellSet(int resolution)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapSet(Meos.GeoToS2cellSet(this.Ptr, resolution));
        }

        public Set? ToSet()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapSet(Meos.GeoToSet(this.Ptr));
        }

        public STBox? ToStbox()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapSTBox(Meos.GeoToStbox(this.Ptr));
        }

        public bool Touches(Geo gs2)
        {
            using var _held = MEOSHold.Of(this, gs2);

            return Meos.GeoTouches(this.Ptr, gs2?.Ptr ?? IntPtr.Zero);
        }

        public Geo? Transform(int srid_to)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapGeo(Meos.GeoTransform(this.Ptr, srid_to));
        }

        public Geo? TransformPipeline(string pipelinestr, int srid, bool is_forward)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapGeo(Meos.GeoTransformPipeline(this.Ptr, pipelinestr, srid, is_forward));
        }

        public Geo? Translate(double deltax, double deltay, double deltaz)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapGeo(Meos.GeoTranslate(this.Ptr, deltax, deltay, deltaz));
        }

        public Geo? Transscale(double deltax, double deltay, double xfactor, double yfactor)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapGeo(Meos.GeoTransscale(this.Ptr, deltax, deltay, xfactor, yfactor));
        }

        public Set? Union(GeoSet s)
        {
            using var _held = MEOSHold.Of(this, s);

            return MEOSFactory.WrapSet(Meos.UnionGeoSet(this.Ptr, s?.Ptr ?? IntPtr.Zero));
        }

        public static string[] AsEWKTArray(Geo[] geoarr, int maxdd)
        {
            using var _held = MEOSHold.Of([.. geoarr]);

            MEOSConvert.RefuseNull(geoarr);

            IntPtr[] _geoarrValues = new IntPtr[geoarr.Length];
            for (int i = 0; i < geoarr.Length; i++)
            {
                _geoarrValues[i] = geoarr[i].Ptr;
            }

            GCHandle _geoarr = GCHandle.Alloc(_geoarrValues, GCHandleType.Pinned);
            try
            {
                return Meos.GeoarrAsEwkt(_geoarr.AddrOfPinnedObject(), geoarr.Length, maxdd);
            }
            finally
            {
                _geoarr.Free();
            }
        }

        public static string[] AsTextArray(Geo[] geoarr, int maxdd)
        {
            using var _held = MEOSHold.Of([.. geoarr]);

            MEOSConvert.RefuseNull(geoarr);

            IntPtr[] _geoarrValues = new IntPtr[geoarr.Length];
            for (int i = 0; i < geoarr.Length; i++)
            {
                _geoarrValues[i] = geoarr[i].Ptr;
            }

            GCHandle _geoarr = GCHandle.Alloc(_geoarrValues, GCHandleType.Pinned);
            try
            {
                return Meos.GeoarrAsText(_geoarr.AddrOfPinnedObject(), geoarr.Length, maxdd);
            }
            finally
            {
                _geoarr.Free();
            }
        }

        public static uint[] ClusterDBSCAN(Geo[] geoms, double tolerance, int minpoints)
        {
            using var _held = MEOSHold.Of([.. geoms]);

            MEOSConvert.RefuseNull(geoms);

            IntPtr[] _geomsValues = new IntPtr[geoms.Length];
            for (int i = 0; i < geoms.Length; i++)
            {
                _geomsValues[i] = geoms[i].Ptr;
            }

            GCHandle _geoms = GCHandle.Alloc(_geomsValues, GCHandleType.Pinned);
            try
            {
                return Meos.GeoClusterDbscan(_geoms.AddrOfPinnedObject(), (uint) geoms.Length, tolerance, minpoints);
            }
            finally
            {
                _geoms.Free();
            }
        }

        public static Geo?[] ClusterIntersecting(Geo[] geoms)
        {
            using var _held = MEOSHold.Of([.. geoms]);

            MEOSConvert.RefuseNull(geoms);

            IntPtr[] _geomsValues = new IntPtr[geoms.Length];
            for (int i = 0; i < geoms.Length; i++)
            {
                _geomsValues[i] = geoms[i].Ptr;
            }

            GCHandle _geoms = GCHandle.Alloc(_geomsValues, GCHandleType.Pinned);
            try
            {
                return MEOSFactory.WrapGeoArray(Meos.GeoClusterIntersecting(_geoms.AddrOfPinnedObject(), (uint) geoms.Length));
            }
            finally
            {
                _geoms.Free();
            }
        }

        public static int[] ClusterKMeans(Geo[] geoms, uint k)
        {
            using var _held = MEOSHold.Of([.. geoms]);

            MEOSConvert.RefuseNull(geoms);

            IntPtr[] _geomsValues = new IntPtr[geoms.Length];
            for (int i = 0; i < geoms.Length; i++)
            {
                _geomsValues[i] = geoms[i].Ptr;
            }

            GCHandle _geoms = GCHandle.Alloc(_geomsValues, GCHandleType.Pinned);
            try
            {
                return Meos.GeoClusterKmeans(_geoms.AddrOfPinnedObject(), (uint) geoms.Length, k);
            }
            finally
            {
                _geoms.Free();
            }
        }

        public static Geo?[] ClusterWithin(Geo[] geoms, double tolerance)
        {
            using var _held = MEOSHold.Of([.. geoms]);

            MEOSConvert.RefuseNull(geoms);

            IntPtr[] _geomsValues = new IntPtr[geoms.Length];
            for (int i = 0; i < geoms.Length; i++)
            {
                _geomsValues[i] = geoms[i].Ptr;
            }

            GCHandle _geoms = GCHandle.Alloc(_geomsValues, GCHandleType.Pinned);
            try
            {
                return MEOSFactory.WrapGeoArray(Meos.GeoClusterWithin(_geoms.AddrOfPinnedObject(), (uint) geoms.Length, tolerance));
            }
            finally
            {
                _geoms.Free();
            }
        }

        public static Geo? CollectGarray(Geo[] gsarr)
        {
            using var _held = MEOSHold.Of([.. gsarr]);

            MEOSConvert.RefuseNull(gsarr);

            IntPtr[] _gsarrValues = new IntPtr[gsarr.Length];
            for (int i = 0; i < gsarr.Length; i++)
            {
                _gsarrValues[i] = gsarr[i].Ptr;
            }

            GCHandle _gsarr = GCHandle.Alloc(_gsarrValues, GCHandleType.Pinned);
            try
            {
                return MEOSFactory.WrapGeo(Meos.GeoCollectGarray(_gsarr.AddrOfPinnedObject(), gsarr.Length));
            }
            finally
            {
                _gsarr.Free();
            }
        }

        public static Geo? FromEWKB(byte[] wkb, int srid)
        {
            GCHandle _wkb = GCHandle.Alloc(wkb, GCHandleType.Pinned);
            try
            {
                return MEOSFactory.WrapGeo(Meos.GeoFromEwkb(_wkb.AddrOfPinnedObject(), (ulong) wkb.Length, srid));
            }
            finally
            {
                _wkb.Free();
            }
        }

        public static Geo? FromGeoJSON(string geojson)
            => MEOSFactory.WrapGeo(Meos.GeoFromGeojson(geojson));

        public static Geo? FromText(string wkt, int srid)
            => MEOSFactory.WrapGeo(Meos.GeoFromText(wkt, srid));

        public static NDStats? GeoStats(Geo[] values, int nbins)
        {
            using var _held = MEOSHold.Of([.. values]);

            IntPtr _state = IntPtr.Zero;
            foreach (var _v in values)
            {
                if (_v is null)
                {
                    continue;
                }

                _state = Meos.GeoStatsTransfn(_state, _v?.Ptr ?? IntPtr.Zero, nbins);
            }

            return MEOSFactory.WrapNDStats(Meos.GeoStatsFinalfn(_state));
        }

        public static Geo? MakelineGarray(Geo[] gsarr)
        {
            using var _held = MEOSHold.Of([.. gsarr]);

            MEOSConvert.RefuseNull(gsarr);

            IntPtr[] _gsarrValues = new IntPtr[gsarr.Length];
            for (int i = 0; i < gsarr.Length; i++)
            {
                _gsarrValues[i] = gsarr[i].Ptr;
            }

            GCHandle _gsarr = GCHandle.Alloc(_gsarrValues, GCHandleType.Pinned);
            try
            {
                return MEOSFactory.WrapGeo(Meos.GeoMakelineGarray(_gsarr.AddrOfPinnedObject(), gsarr.Length));
            }
            finally
            {
                _gsarr.Free();
            }
        }

        public static Set? SetUnionAgg(Geo[] values)
        {
            using var _held = MEOSHold.Of([.. values]);

            IntPtr _state = IntPtr.Zero;
            foreach (var _v in values)
            {
                if (_v is null)
                {
                    continue;
                }

                _state = Meos.GeoUnionTransfn(_state, _v?.Ptr ?? IntPtr.Zero);
            }

            return MEOSFactory.WrapSet(Meos.SetUnionFinalfn(_state));
        }

        public static string? Typename(int geotype)
            => Meos.GeoTypename(geotype);

    }
}
