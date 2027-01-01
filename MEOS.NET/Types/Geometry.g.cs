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
    /// <summary>The Geometry class of the MEOS object model.</summary>
    [System.CodeDom.Compiler.GeneratedCode("MEOS.NET.ObjectGen", "0.1.0")]
    public class Geometry : Geo
    {
        /// <summary>The value at <paramref name="ptr"/>, owned by
        /// <paramref name="owner"/>, or by a new owner releasing it with
        /// <c>meos_free</c> where none is given.</summary>
        internal Geometry(IntPtr ptr, MEOSHandle? owner = null)
            : base(ptr, owner ?? new MEOSHandle(ptr, static p => Meos.MeosFree(p))) { }

        public int? AContains(TCBuffer temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AcontainsGeoTcbuffer(this.Ptr, temp?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? AContains(TRGeometry temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AcontainsGeoTrgeometry(this.Ptr, temp?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? AContains(TGeomPoint temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AcontainsGeoTgeo(this.Ptr, temp?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? AContains(TGeometry temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AcontainsGeoTgeo(this.Ptr, temp?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? ACovers(TCBuffer temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AcoversGeoTcbuffer(this.Ptr, temp?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? ACovers(TRGeometry temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AcoversGeoTrgeometry(this.Ptr, temp?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? ACovers(TGeomPoint temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AcoversGeoTgeo(this.Ptr, temp?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? ACovers(TGeometry temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AcoversGeoTgeo(this.Ptr, temp?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? ADisjoint(TCBuffer temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AdisjointGeoTcbuffer(this.Ptr, temp?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? ADisjoint(TGeomPoint temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AdisjointGeoTgeo(this.Ptr, temp?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? ADisjoint(TGeometry temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AdisjointGeoTgeo(this.Ptr, temp?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? ADwithin(TCBuffer temp, double dist)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AdwithinGeoTcbuffer(this.Ptr, temp?.Ptr ?? IntPtr.Zero, dist) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? ADwithin(TGeomPoint temp, double dist, bool spheroid)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AdwithinGeoTgeo(this.Ptr, temp?.Ptr ?? IntPtr.Zero, dist, spheroid) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? ADwithin(TGeometry temp, double dist, bool spheroid)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AdwithinGeoTgeo(this.Ptr, temp?.Ptr ?? IntPtr.Zero, dist, spheroid) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? AEqual(TRGeometry temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AlwaysEqGeoTrgeometry(this.Ptr, temp?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? AEqual(TGeomPoint temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AlwaysEqGeoTgeo(this.Ptr, temp?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? AEqual(TGeometry temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AlwaysEqGeoTgeo(this.Ptr, temp?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? AIntersects(TCBuffer temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AintersectsGeoTcbuffer(this.Ptr, temp?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? AIntersects(TGeomPoint temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AintersectsGeoTgeo(this.Ptr, temp?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? AIntersects(TGeometry temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AintersectsGeoTgeo(this.Ptr, temp?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? ANotEqual(TRGeometry temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AlwaysNeGeoTrgeometry(this.Ptr, temp?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? ANotEqual(TGeomPoint temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AlwaysNeGeoTgeo(this.Ptr, temp?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? ANotEqual(TGeometry temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AlwaysNeGeoTgeo(this.Ptr, temp?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? ATouches(TGeometry temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AtouchesGeoTgeo(this.Ptr, temp?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? ATouches(TCBuffer temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AtouchesGeoTcbuffer(this.Ptr, temp?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? ATouches(TGeomPoint temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AtouchesGeoTpoint(this.Ptr, temp?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? AlwaysContains(TCBuffer temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AcontainsGeoTcbuffer(this.Ptr, temp?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? AlwaysContains(TRGeometry temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AcontainsGeoTrgeometry(this.Ptr, temp?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? AlwaysContains(TGeomPoint temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AcontainsGeoTgeo(this.Ptr, temp?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? AlwaysContains(TGeometry temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AcontainsGeoTgeo(this.Ptr, temp?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? AlwaysCovers(TCBuffer temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AcoversGeoTcbuffer(this.Ptr, temp?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? AlwaysCovers(TRGeometry temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AcoversGeoTrgeometry(this.Ptr, temp?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? AlwaysCovers(TGeomPoint temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AcoversGeoTgeo(this.Ptr, temp?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? AlwaysCovers(TGeometry temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AcoversGeoTgeo(this.Ptr, temp?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? AlwaysDisjoint(TCBuffer temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AdisjointGeoTcbuffer(this.Ptr, temp?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? AlwaysDisjoint(TGeomPoint temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AdisjointGeoTgeo(this.Ptr, temp?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? AlwaysDisjoint(TGeometry temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AdisjointGeoTgeo(this.Ptr, temp?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? AlwaysDwithin(TCBuffer temp, double dist)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AdwithinGeoTcbuffer(this.Ptr, temp?.Ptr ?? IntPtr.Zero, dist) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? AlwaysDwithin(TGeomPoint temp, double dist, bool spheroid)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AdwithinGeoTgeo(this.Ptr, temp?.Ptr ?? IntPtr.Zero, dist, spheroid) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? AlwaysDwithin(TGeometry temp, double dist, bool spheroid)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AdwithinGeoTgeo(this.Ptr, temp?.Ptr ?? IntPtr.Zero, dist, spheroid) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? AlwaysEqual(TRGeometry temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AlwaysEqGeoTrgeometry(this.Ptr, temp?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? AlwaysEqual(TGeomPoint temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AlwaysEqGeoTgeo(this.Ptr, temp?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? AlwaysEqual(TGeometry temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AlwaysEqGeoTgeo(this.Ptr, temp?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? AlwaysIntersects(TCBuffer temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AintersectsGeoTcbuffer(this.Ptr, temp?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? AlwaysIntersects(TGeomPoint temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AintersectsGeoTgeo(this.Ptr, temp?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? AlwaysIntersects(TGeometry temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AintersectsGeoTgeo(this.Ptr, temp?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? AlwaysNotEqual(TRGeometry temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AlwaysNeGeoTrgeometry(this.Ptr, temp?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? AlwaysNotEqual(TGeomPoint temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AlwaysNeGeoTgeo(this.Ptr, temp?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? AlwaysNotEqual(TGeometry temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AlwaysNeGeoTgeo(this.Ptr, temp?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? AlwaysTouches(TGeometry temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AtouchesGeoTgeo(this.Ptr, temp?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? AlwaysTouches(TCBuffer temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AtouchesGeoTcbuffer(this.Ptr, temp?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? AlwaysTouches(TGeomPoint temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AtouchesGeoTpoint(this.Ptr, temp?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public string AsMFJSON(int option, int maxdd, string srs)
            => this.AsGeoJSON(option, maxdd, srs);

        public double? Azimuth(Geo gs2)
        {
            using var _held = MEOSHold.Of(this, gs2);

            IntPtr _result = Marshal.AllocHGlobal(8);
            try
            {
                if (!Meos.GeomAzimuth(this.Ptr, gs2?.Ptr ?? IntPtr.Zero, _result))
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

        public Temporal? Bearing(TGeomPoint temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return MEOSFactory.WrapTemporal(Meos.BearingPointTpoint(this.Ptr, temp?.Ptr ?? IntPtr.Zero));
        }

        public Geo? Boundary()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapGeo(Meos.GeomBoundary(this.Ptr));
        }

        public Geo? Buffer(double size, string options)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapGeo(Meos.GeomBuffer(this.Ptr, size, options));
        }

        public bool Contained(GeomSet s)
        {
            using var _held = MEOSHold.Of(this, s);

            return Meos.ContainedGeoSet(this.Ptr, s?.Ptr ?? IntPtr.Zero);
        }

        public Geo? ConvexHull()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapGeo(Meos.GeomConvexHull(this.Ptr));
        }

        public Geo? Difference2d(Geo gs2)
        {
            using var _held = MEOSHold.Of(this, gs2);

            return MEOSFactory.WrapGeo(Meos.GeomDifference2d(this.Ptr, gs2?.Ptr ?? IntPtr.Zero));
        }

        public int? EContains(TCBuffer temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.EcontainsGeoTcbuffer(this.Ptr, temp?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? EContains(TRGeometry temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.EcontainsGeoTrgeometry(this.Ptr, temp?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? EContains(TGeomPoint temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.EcontainsGeoTgeo(this.Ptr, temp?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? EContains(TGeometry temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.EcontainsGeoTgeo(this.Ptr, temp?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? ECovers(TCBuffer temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.EcoversGeoTcbuffer(this.Ptr, temp?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? ECovers(TRGeometry temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.EcoversGeoTrgeometry(this.Ptr, temp?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? ECovers(TGeomPoint temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.EcoversGeoTgeo(this.Ptr, temp?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? ECovers(TGeometry temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.EcoversGeoTgeo(this.Ptr, temp?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? EDisjoint(TCBuffer temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.EdisjointGeoTcbuffer(this.Ptr, temp?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? EDisjoint(TGeomPoint temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.EdisjointGeoTgeo(this.Ptr, temp?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? EDisjoint(TGeometry temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.EdisjointGeoTgeo(this.Ptr, temp?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? EDwithin(TCBuffer temp, double dist)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.EdwithinGeoTcbuffer(this.Ptr, temp?.Ptr ?? IntPtr.Zero, dist) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? EDwithin(TGeomPoint temp, double dist, bool spheroid)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.EdwithinGeoTgeo(this.Ptr, temp?.Ptr ?? IntPtr.Zero, dist, spheroid) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? EDwithin(TGeometry temp, double dist, bool spheroid)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.EdwithinGeoTgeo(this.Ptr, temp?.Ptr ?? IntPtr.Zero, dist, spheroid) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? EDwithin(TNPoint temp, double dist, bool spheroid)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.EdwithinGeoTgeo(this.Ptr, temp?.Ptr ?? IntPtr.Zero, dist, spheroid) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? EDwithin(TPose temp, double dist, bool spheroid)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.EdwithinGeoTgeo(this.Ptr, temp?.Ptr ?? IntPtr.Zero, dist, spheroid) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? EDwithin(TPoseChain temp, double dist, bool spheroid)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.EdwithinGeoTgeo(this.Ptr, temp?.Ptr ?? IntPtr.Zero, dist, spheroid) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? EDwithin(TQuadbin temp, double dist, bool spheroid)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.EdwithinGeoTgeo(this.Ptr, temp?.Ptr ?? IntPtr.Zero, dist, spheroid) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? EEqual(TRGeometry temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.EverEqGeoTrgeometry(this.Ptr, temp?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? EEqual(TGeomPoint temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.EverEqGeoTgeo(this.Ptr, temp?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? EEqual(TGeometry temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.EverEqGeoTgeo(this.Ptr, temp?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? EIntersects(TCBuffer temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.EintersectsGeoTcbuffer(this.Ptr, temp?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? EIntersects(TGeomPoint temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.EintersectsGeoTgeo(this.Ptr, temp?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? EIntersects(TGeometry temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.EintersectsGeoTgeo(this.Ptr, temp?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? EIntersects(TNPoint temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.EintersectsGeoTgeo(this.Ptr, temp?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? EIntersects(TPose temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.EintersectsGeoTgeo(this.Ptr, temp?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? EIntersects(TPoseChain temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.EintersectsGeoTgeo(this.Ptr, temp?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? EIntersects(TQuadbin temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.EintersectsGeoTgeo(this.Ptr, temp?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? ENotEqual(TRGeometry temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.EverNeGeoTrgeometry(this.Ptr, temp?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? ENotEqual(TGeomPoint temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.EverNeGeoTgeo(this.Ptr, temp?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? ENotEqual(TGeometry temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.EverNeGeoTgeo(this.Ptr, temp?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? ETouches(TGeometry temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.EtouchesGeoTgeo(this.Ptr, temp?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? ETouches(TCBuffer temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.EtouchesGeoTcbuffer(this.Ptr, temp?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? ETouches(TGeomPoint temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.EtouchesGeoTpoint(this.Ptr, temp?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? EverContains(TCBuffer temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.EcontainsGeoTcbuffer(this.Ptr, temp?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? EverContains(TRGeometry temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.EcontainsGeoTrgeometry(this.Ptr, temp?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? EverContains(TGeomPoint temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.EcontainsGeoTgeo(this.Ptr, temp?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? EverContains(TGeometry temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.EcontainsGeoTgeo(this.Ptr, temp?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? EverCovers(TCBuffer temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.EcoversGeoTcbuffer(this.Ptr, temp?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? EverCovers(TRGeometry temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.EcoversGeoTrgeometry(this.Ptr, temp?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? EverCovers(TGeomPoint temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.EcoversGeoTgeo(this.Ptr, temp?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? EverCovers(TGeometry temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.EcoversGeoTgeo(this.Ptr, temp?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? EverDisjoint(TCBuffer temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.EdisjointGeoTcbuffer(this.Ptr, temp?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? EverDisjoint(TGeomPoint temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.EdisjointGeoTgeo(this.Ptr, temp?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? EverDisjoint(TGeometry temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.EdisjointGeoTgeo(this.Ptr, temp?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? EverDwithin(TCBuffer temp, double dist)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.EdwithinGeoTcbuffer(this.Ptr, temp?.Ptr ?? IntPtr.Zero, dist) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? EverDwithin(TGeomPoint temp, double dist, bool spheroid)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.EdwithinGeoTgeo(this.Ptr, temp?.Ptr ?? IntPtr.Zero, dist, spheroid) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? EverDwithin(TGeometry temp, double dist, bool spheroid)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.EdwithinGeoTgeo(this.Ptr, temp?.Ptr ?? IntPtr.Zero, dist, spheroid) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? EverDwithin(TNPoint temp, double dist, bool spheroid)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.EdwithinGeoTgeo(this.Ptr, temp?.Ptr ?? IntPtr.Zero, dist, spheroid) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? EverDwithin(TPose temp, double dist, bool spheroid)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.EdwithinGeoTgeo(this.Ptr, temp?.Ptr ?? IntPtr.Zero, dist, spheroid) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? EverDwithin(TPoseChain temp, double dist, bool spheroid)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.EdwithinGeoTgeo(this.Ptr, temp?.Ptr ?? IntPtr.Zero, dist, spheroid) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? EverDwithin(TQuadbin temp, double dist, bool spheroid)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.EdwithinGeoTgeo(this.Ptr, temp?.Ptr ?? IntPtr.Zero, dist, spheroid) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? EverEqual(TRGeometry temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.EverEqGeoTrgeometry(this.Ptr, temp?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? EverEqual(TGeomPoint temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.EverEqGeoTgeo(this.Ptr, temp?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? EverEqual(TGeometry temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.EverEqGeoTgeo(this.Ptr, temp?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? EverIntersects(TCBuffer temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.EintersectsGeoTcbuffer(this.Ptr, temp?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? EverIntersects(TGeomPoint temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.EintersectsGeoTgeo(this.Ptr, temp?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? EverIntersects(TGeometry temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.EintersectsGeoTgeo(this.Ptr, temp?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? EverIntersects(TNPoint temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.EintersectsGeoTgeo(this.Ptr, temp?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? EverIntersects(TPose temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.EintersectsGeoTgeo(this.Ptr, temp?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? EverIntersects(TPoseChain temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.EintersectsGeoTgeo(this.Ptr, temp?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? EverIntersects(TQuadbin temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.EintersectsGeoTgeo(this.Ptr, temp?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? EverNotEqual(TRGeometry temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.EverNeGeoTrgeometry(this.Ptr, temp?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? EverNotEqual(TGeomPoint temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.EverNeGeoTgeo(this.Ptr, temp?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? EverNotEqual(TGeometry temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.EverNeGeoTgeo(this.Ptr, temp?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? EverTouches(TGeometry temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.EtouchesGeoTgeo(this.Ptr, temp?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? EverTouches(TCBuffer temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.EtouchesGeoTcbuffer(this.Ptr, temp?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? EverTouches(TGeomPoint temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.EtouchesGeoTpoint(this.Ptr, temp?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public Set? Intersection(GeomSet s)
        {
            using var _held = MEOSHold.Of(this, s);

            return MEOSFactory.WrapSet(Meos.IntersectionGeoSet(this.Ptr, s?.Ptr ?? IntPtr.Zero));
        }

        public Geo? Intersection2d(Geo gs2)
        {
            using var _held = MEOSHold.Of(this, gs2);

            return MEOSFactory.WrapGeo(Meos.GeomIntersection2d(this.Ptr, gs2?.Ptr ?? IntPtr.Zero));
        }

        public Geo? Intersection2dColl(Geo gs2)
        {
            using var _held = MEOSHold.Of(this, gs2);

            return MEOSFactory.WrapGeo(Meos.GeomIntersection2dColl(this.Ptr, gs2?.Ptr ?? IntPtr.Zero));
        }

        public bool IsSimple()
        {
            using var _held = MEOSHold.Of(this);

            return Meos.GeomIsSimple(this.Ptr);
        }

        public BoundingCircle MinimumBoundingRadius()
        {
            using var _held = MEOSHold.Of(this);

            IntPtr _radius = Marshal.AllocHGlobal(8);
            try
            {
                var _answered = Meos.GeomMinimumBoundingRadius(this.Ptr, _radius);

                return new BoundingCircle(MEOSFactory.WrapGeo(_answered), Marshal.PtrToStructure<double>(_radius));
            }
            finally
            {
                Marshal.FreeHGlobal(_radius);
            }
        }

        public Set? Minus(GeomSet s)
        {
            using var _held = MEOSHold.Of(this, s);

            return MEOSFactory.WrapSet(Meos.MinusGeoSet(this.Ptr, s?.Ptr ?? IntPtr.Zero));
        }

        public Geo? OrientedEnvelope()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapGeo(Meos.GeomOrientedEnvelope(this.Ptr));
        }

        public Geo? Symdifference2d(Geo gs2)
        {
            using var _held = MEOSHold.Of(this, gs2);

            return MEOSFactory.WrapGeo(Meos.GeomSymdifference2d(this.Ptr, gs2?.Ptr ?? IntPtr.Zero));
        }

        public Temporal? TContains(TCBuffer temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return MEOSFactory.WrapTemporal(Meos.TcontainsGeoTcbuffer(this.Ptr, temp?.Ptr ?? IntPtr.Zero));
        }

        public Temporal? TContains(TRGeometry temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return MEOSFactory.WrapTemporal(Meos.TcontainsGeoTrgeometry(this.Ptr, temp?.Ptr ?? IntPtr.Zero));
        }

        public Temporal? TContains(TGeomPoint temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return MEOSFactory.WrapTemporal(Meos.TcontainsGeoTgeo(this.Ptr, temp?.Ptr ?? IntPtr.Zero));
        }

        public Temporal? TContains(TGeometry temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return MEOSFactory.WrapTemporal(Meos.TcontainsGeoTgeo(this.Ptr, temp?.Ptr ?? IntPtr.Zero));
        }

        public Temporal? TCovers(TCBuffer temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return MEOSFactory.WrapTemporal(Meos.TcoversGeoTcbuffer(this.Ptr, temp?.Ptr ?? IntPtr.Zero));
        }

        public Temporal? TCovers(TRGeometry temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return MEOSFactory.WrapTemporal(Meos.TcoversGeoTrgeometry(this.Ptr, temp?.Ptr ?? IntPtr.Zero));
        }

        public Temporal? TCovers(TGeomPoint temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return MEOSFactory.WrapTemporal(Meos.TcoversGeoTgeo(this.Ptr, temp?.Ptr ?? IntPtr.Zero));
        }

        public Temporal? TCovers(TGeometry temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return MEOSFactory.WrapTemporal(Meos.TcoversGeoTgeo(this.Ptr, temp?.Ptr ?? IntPtr.Zero));
        }

        public Temporal? TDisjoint(TCBuffer temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return MEOSFactory.WrapTemporal(Meos.TdisjointGeoTcbuffer(this.Ptr, temp?.Ptr ?? IntPtr.Zero));
        }

        public Temporal? TDisjoint(TRGeometry temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return MEOSFactory.WrapTemporal(Meos.TdisjointGeoTrgeometry(this.Ptr, temp?.Ptr ?? IntPtr.Zero));
        }

        public Temporal? TDisjoint(TGeomPoint temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return MEOSFactory.WrapTemporal(Meos.TdisjointGeoTgeo(this.Ptr, temp?.Ptr ?? IntPtr.Zero));
        }

        public Temporal? TDisjoint(TGeometry temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return MEOSFactory.WrapTemporal(Meos.TdisjointGeoTgeo(this.Ptr, temp?.Ptr ?? IntPtr.Zero));
        }

        public Temporal? TDwithin(TCBuffer temp, double dist)
        {
            using var _held = MEOSHold.Of(this, temp);

            return MEOSFactory.WrapTemporal(Meos.TdwithinGeoTcbuffer(this.Ptr, temp?.Ptr ?? IntPtr.Zero, dist));
        }

        public Temporal? TDwithin(TRGeometry temp, double dist)
        {
            using var _held = MEOSHold.Of(this, temp);

            return MEOSFactory.WrapTemporal(Meos.TdwithinGeoTrgeometry(this.Ptr, temp?.Ptr ?? IntPtr.Zero, dist));
        }

        public Temporal? TDwithin(TGeomPoint temp, double dist, bool spheroid)
        {
            using var _held = MEOSHold.Of(this, temp);

            return MEOSFactory.WrapTemporal(Meos.TdwithinGeoTgeo(this.Ptr, temp?.Ptr ?? IntPtr.Zero, dist, spheroid));
        }

        public Temporal? TDwithin(TGeometry temp, double dist, bool spheroid)
        {
            using var _held = MEOSHold.Of(this, temp);

            return MEOSFactory.WrapTemporal(Meos.TdwithinGeoTgeo(this.Ptr, temp?.Ptr ?? IntPtr.Zero, dist, spheroid));
        }

        public Temporal? TEqual(TRGeometry temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return MEOSFactory.WrapTemporal(Meos.TeqGeoTrgeometry(this.Ptr, temp?.Ptr ?? IntPtr.Zero));
        }

        public Temporal? TEqual(TGeomPoint temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return MEOSFactory.WrapTemporal(Meos.TeqGeoTgeo(this.Ptr, temp?.Ptr ?? IntPtr.Zero));
        }

        public Temporal? TEqual(TGeometry temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return MEOSFactory.WrapTemporal(Meos.TeqGeoTgeo(this.Ptr, temp?.Ptr ?? IntPtr.Zero));
        }

        public Temporal? TIntersects(TCBuffer temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return MEOSFactory.WrapTemporal(Meos.TintersectsGeoTcbuffer(this.Ptr, temp?.Ptr ?? IntPtr.Zero));
        }

        public Temporal? TIntersects(TRGeometry temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return MEOSFactory.WrapTemporal(Meos.TintersectsGeoTrgeometry(this.Ptr, temp?.Ptr ?? IntPtr.Zero));
        }

        public Temporal? TIntersects(TGeomPoint temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return MEOSFactory.WrapTemporal(Meos.TintersectsGeoTgeo(this.Ptr, temp?.Ptr ?? IntPtr.Zero));
        }

        public Temporal? TIntersects(TGeometry temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return MEOSFactory.WrapTemporal(Meos.TintersectsGeoTgeo(this.Ptr, temp?.Ptr ?? IntPtr.Zero));
        }

        public Temporal? TNotEqual(TRGeometry temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return MEOSFactory.WrapTemporal(Meos.TneGeoTrgeometry(this.Ptr, temp?.Ptr ?? IntPtr.Zero));
        }

        public Temporal? TNotEqual(TGeomPoint temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return MEOSFactory.WrapTemporal(Meos.TneGeoTgeo(this.Ptr, temp?.Ptr ?? IntPtr.Zero));
        }

        public Temporal? TNotEqual(TGeometry temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return MEOSFactory.WrapTemporal(Meos.TneGeoTgeo(this.Ptr, temp?.Ptr ?? IntPtr.Zero));
        }

        public Temporal? TTouches(TCBuffer temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return MEOSFactory.WrapTemporal(Meos.TtouchesGeoTcbuffer(this.Ptr, temp?.Ptr ?? IntPtr.Zero));
        }

        public Temporal? TTouches(TRGeometry temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return MEOSFactory.WrapTemporal(Meos.TtouchesGeoTrgeometry(this.Ptr, temp?.Ptr ?? IntPtr.Zero));
        }

        public Temporal? TTouches(TGeomPoint temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return MEOSFactory.WrapTemporal(Meos.TtouchesGeoTgeo(this.Ptr, temp?.Ptr ?? IntPtr.Zero));
        }

        public Temporal? TTouches(TGeometry temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return MEOSFactory.WrapTemporal(Meos.TtouchesGeoTgeo(this.Ptr, temp?.Ptr ?? IntPtr.Zero));
        }

        public Temporal? TemporalContains(TCBuffer temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return MEOSFactory.WrapTemporal(Meos.TcontainsGeoTcbuffer(this.Ptr, temp?.Ptr ?? IntPtr.Zero));
        }

        public Temporal? TemporalContains(TRGeometry temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return MEOSFactory.WrapTemporal(Meos.TcontainsGeoTrgeometry(this.Ptr, temp?.Ptr ?? IntPtr.Zero));
        }

        public Temporal? TemporalContains(TGeomPoint temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return MEOSFactory.WrapTemporal(Meos.TcontainsGeoTgeo(this.Ptr, temp?.Ptr ?? IntPtr.Zero));
        }

        public Temporal? TemporalContains(TGeometry temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return MEOSFactory.WrapTemporal(Meos.TcontainsGeoTgeo(this.Ptr, temp?.Ptr ?? IntPtr.Zero));
        }

        public Temporal? TemporalCovers(TCBuffer temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return MEOSFactory.WrapTemporal(Meos.TcoversGeoTcbuffer(this.Ptr, temp?.Ptr ?? IntPtr.Zero));
        }

        public Temporal? TemporalCovers(TRGeometry temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return MEOSFactory.WrapTemporal(Meos.TcoversGeoTrgeometry(this.Ptr, temp?.Ptr ?? IntPtr.Zero));
        }

        public Temporal? TemporalCovers(TGeomPoint temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return MEOSFactory.WrapTemporal(Meos.TcoversGeoTgeo(this.Ptr, temp?.Ptr ?? IntPtr.Zero));
        }

        public Temporal? TemporalCovers(TGeometry temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return MEOSFactory.WrapTemporal(Meos.TcoversGeoTgeo(this.Ptr, temp?.Ptr ?? IntPtr.Zero));
        }

        public Temporal? TemporalDisjoint(TCBuffer temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return MEOSFactory.WrapTemporal(Meos.TdisjointGeoTcbuffer(this.Ptr, temp?.Ptr ?? IntPtr.Zero));
        }

        public Temporal? TemporalDisjoint(TRGeometry temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return MEOSFactory.WrapTemporal(Meos.TdisjointGeoTrgeometry(this.Ptr, temp?.Ptr ?? IntPtr.Zero));
        }

        public Temporal? TemporalDisjoint(TGeomPoint temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return MEOSFactory.WrapTemporal(Meos.TdisjointGeoTgeo(this.Ptr, temp?.Ptr ?? IntPtr.Zero));
        }

        public Temporal? TemporalDisjoint(TGeometry temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return MEOSFactory.WrapTemporal(Meos.TdisjointGeoTgeo(this.Ptr, temp?.Ptr ?? IntPtr.Zero));
        }

        public Temporal? TemporalDwithin(TCBuffer temp, double dist)
        {
            using var _held = MEOSHold.Of(this, temp);

            return MEOSFactory.WrapTemporal(Meos.TdwithinGeoTcbuffer(this.Ptr, temp?.Ptr ?? IntPtr.Zero, dist));
        }

        public Temporal? TemporalDwithin(TRGeometry temp, double dist)
        {
            using var _held = MEOSHold.Of(this, temp);

            return MEOSFactory.WrapTemporal(Meos.TdwithinGeoTrgeometry(this.Ptr, temp?.Ptr ?? IntPtr.Zero, dist));
        }

        public Temporal? TemporalDwithin(TGeomPoint temp, double dist, bool spheroid)
        {
            using var _held = MEOSHold.Of(this, temp);

            return MEOSFactory.WrapTemporal(Meos.TdwithinGeoTgeo(this.Ptr, temp?.Ptr ?? IntPtr.Zero, dist, spheroid));
        }

        public Temporal? TemporalDwithin(TGeometry temp, double dist, bool spheroid)
        {
            using var _held = MEOSHold.Of(this, temp);

            return MEOSFactory.WrapTemporal(Meos.TdwithinGeoTgeo(this.Ptr, temp?.Ptr ?? IntPtr.Zero, dist, spheroid));
        }

        public Temporal? TemporalEqual(TRGeometry temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return MEOSFactory.WrapTemporal(Meos.TeqGeoTrgeometry(this.Ptr, temp?.Ptr ?? IntPtr.Zero));
        }

        public Temporal? TemporalEqual(TGeomPoint temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return MEOSFactory.WrapTemporal(Meos.TeqGeoTgeo(this.Ptr, temp?.Ptr ?? IntPtr.Zero));
        }

        public Temporal? TemporalEqual(TGeometry temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return MEOSFactory.WrapTemporal(Meos.TeqGeoTgeo(this.Ptr, temp?.Ptr ?? IntPtr.Zero));
        }

        public Temporal? TemporalIntersects(TCBuffer temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return MEOSFactory.WrapTemporal(Meos.TintersectsGeoTcbuffer(this.Ptr, temp?.Ptr ?? IntPtr.Zero));
        }

        public Temporal? TemporalIntersects(TRGeometry temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return MEOSFactory.WrapTemporal(Meos.TintersectsGeoTrgeometry(this.Ptr, temp?.Ptr ?? IntPtr.Zero));
        }

        public Temporal? TemporalIntersects(TGeomPoint temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return MEOSFactory.WrapTemporal(Meos.TintersectsGeoTgeo(this.Ptr, temp?.Ptr ?? IntPtr.Zero));
        }

        public Temporal? TemporalIntersects(TGeometry temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return MEOSFactory.WrapTemporal(Meos.TintersectsGeoTgeo(this.Ptr, temp?.Ptr ?? IntPtr.Zero));
        }

        public Temporal? TemporalNotEqual(TRGeometry temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return MEOSFactory.WrapTemporal(Meos.TneGeoTrgeometry(this.Ptr, temp?.Ptr ?? IntPtr.Zero));
        }

        public Temporal? TemporalNotEqual(TGeomPoint temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return MEOSFactory.WrapTemporal(Meos.TneGeoTgeo(this.Ptr, temp?.Ptr ?? IntPtr.Zero));
        }

        public Temporal? TemporalNotEqual(TGeometry temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return MEOSFactory.WrapTemporal(Meos.TneGeoTgeo(this.Ptr, temp?.Ptr ?? IntPtr.Zero));
        }

        public Temporal? TemporalTouches(TCBuffer temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return MEOSFactory.WrapTemporal(Meos.TtouchesGeoTcbuffer(this.Ptr, temp?.Ptr ?? IntPtr.Zero));
        }

        public Temporal? TemporalTouches(TRGeometry temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return MEOSFactory.WrapTemporal(Meos.TtouchesGeoTrgeometry(this.Ptr, temp?.Ptr ?? IntPtr.Zero));
        }

        public Temporal? TemporalTouches(TGeomPoint temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return MEOSFactory.WrapTemporal(Meos.TtouchesGeoTgeo(this.Ptr, temp?.Ptr ?? IntPtr.Zero));
        }

        public Temporal? TemporalTouches(TGeometry temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return MEOSFactory.WrapTemporal(Meos.TtouchesGeoTgeo(this.Ptr, temp?.Ptr ?? IntPtr.Zero));
        }

        public CBuffer? ToCbuffer()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapCBuffer(Meos.GeomToCbuffer(this.Ptr));
        }

        public Geo? ToGeog()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapGeo(Meos.GeomToGeog(this.Ptr));
        }

        public NSegment? ToNsegment()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapNSegment(Meos.GeomToNsegment(this.Ptr));
        }

        public Geo? UnaryUnion()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapGeo(Meos.GeomUnaryUnion(this.Ptr));
        }

        public Set? Union(GeomSet s)
        {
            using var _held = MEOSHold.Of(this, s);

            return MEOSFactory.WrapSet(Meos.UnionGeoSet(this.Ptr, s?.Ptr ?? IntPtr.Zero));
        }

        public Geo? Union2d(Geo gs2)
        {
            using var _held = MEOSHold.Of(this, gs2);

            return MEOSFactory.WrapGeo(Meos.GeomUnion2d(this.Ptr, gs2?.Ptr ?? IntPtr.Zero));
        }

        public static Geometry? ArrayUnion(Geo[] gsarr)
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
                return (Geometry?) MEOSFactory.WrapGeo(Meos.GeomArrayUnion(_gsarr.AddrOfPinnedObject(), gsarr.Length));
            }
            finally
            {
                _gsarr.Free();
            }
        }

        public static Geo? FromBinary(byte[] wkb, int srid)
            => Geo.FromEWKB(wkb, srid);

        public static Geometry? FromCbufferarr(CBuffer[] cbarr)
        {
            using var _held = MEOSHold.Of([.. cbarr]);

            MEOSConvert.RefuseNull(cbarr);

            IntPtr[] _cbarrValues = new IntPtr[cbarr.Length];
            for (int i = 0; i < cbarr.Length; i++)
            {
                _cbarrValues[i] = cbarr[i].Ptr;
            }

            GCHandle _cbarr = GCHandle.Alloc(_cbarrValues, GCHandleType.Pinned);
            try
            {
                return (Geometry?) MEOSFactory.WrapGeo(Meos.CbufferarrToGeom(_cbarr.AddrOfPinnedObject(), cbarr.Length));
            }
            finally
            {
                _cbarr.Free();
            }
        }

        public static Geometry? FromEWKT(string ewkt)
            => (Geometry?) MEOSFactory.WrapGeo(Meos.GeomFromEwkt(ewkt));

        public static Geometry? FromHexEWKB(string hexwkb)
            => (Geometry?) MEOSFactory.WrapGeo(Meos.GeomFromHexewkb(hexwkb));

        public static Geometry? FromHexWKB(string hexwkb)
            => Geometry.FromHexEWKB(hexwkb);

        public static Geo? FromMFJSON(string geojson)
            => Geo.FromGeoJSON(geojson);

    }
}
