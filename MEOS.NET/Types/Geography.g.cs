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
    /// <summary>The Geography class of the MEOS object model.</summary>
    [System.CodeDom.Compiler.GeneratedCode("MEOS.NET.ObjectGen", "0.1.0")]
    public class Geography : Geo
    {
        /// <summary>The value at <paramref name="ptr"/>, owned by
        /// <paramref name="owner"/>, or by a new owner releasing it with
        /// <c>meos_free</c> where none is given.</summary>
        internal Geography(IntPtr ptr, MEOSHandle? owner = null)
            : base(ptr, owner ?? new MEOSHandle(ptr, static p => Meos.MeosFree(p))) { }

        public int? AContains(TGeogPoint temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AcontainsGeoTgeo(this.Ptr, temp?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? ACovers(TGeogPoint temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AcoversGeoTgeo(this.Ptr, temp?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? ADisjoint(TGeogPoint temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AdisjointGeoTgeo(this.Ptr, temp?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? ADisjoint(TGeography temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AdisjointGeoTgeo(this.Ptr, temp?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? ADwithin(TGeogPoint temp, double dist, bool spheroid)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AdwithinGeoTgeo(this.Ptr, temp?.Ptr ?? IntPtr.Zero, dist, spheroid) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? ADwithin(TGeography temp, double dist, bool spheroid)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AdwithinGeoTgeo(this.Ptr, temp?.Ptr ?? IntPtr.Zero, dist, spheroid) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? AEqual(TGeogPoint temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AlwaysEqGeoTgeo(this.Ptr, temp?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? AEqual(TGeography temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AlwaysEqGeoTgeo(this.Ptr, temp?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? AIntersects(TGeogPoint temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AintersectsGeoTgeo(this.Ptr, temp?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? AIntersects(TGeography temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AintersectsGeoTgeo(this.Ptr, temp?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? ANotEqual(TGeogPoint temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AlwaysNeGeoTgeo(this.Ptr, temp?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? ANotEqual(TGeography temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AlwaysNeGeoTgeo(this.Ptr, temp?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? ATouches(TGeogPoint temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AtouchesGeoTpoint(this.Ptr, temp?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? AlwaysContains(TGeogPoint temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AcontainsGeoTgeo(this.Ptr, temp?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? AlwaysCovers(TGeogPoint temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AcoversGeoTgeo(this.Ptr, temp?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? AlwaysDisjoint(TGeogPoint temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AdisjointGeoTgeo(this.Ptr, temp?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? AlwaysDisjoint(TGeography temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AdisjointGeoTgeo(this.Ptr, temp?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? AlwaysDwithin(TGeogPoint temp, double dist, bool spheroid)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AdwithinGeoTgeo(this.Ptr, temp?.Ptr ?? IntPtr.Zero, dist, spheroid) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? AlwaysDwithin(TGeography temp, double dist, bool spheroid)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AdwithinGeoTgeo(this.Ptr, temp?.Ptr ?? IntPtr.Zero, dist, spheroid) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? AlwaysEqual(TGeogPoint temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AlwaysEqGeoTgeo(this.Ptr, temp?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? AlwaysEqual(TGeography temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AlwaysEqGeoTgeo(this.Ptr, temp?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? AlwaysIntersects(TGeogPoint temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AintersectsGeoTgeo(this.Ptr, temp?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? AlwaysIntersects(TGeography temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AintersectsGeoTgeo(this.Ptr, temp?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? AlwaysNotEqual(TGeogPoint temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AlwaysNeGeoTgeo(this.Ptr, temp?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? AlwaysNotEqual(TGeography temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AlwaysNeGeoTgeo(this.Ptr, temp?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? AlwaysTouches(TGeogPoint temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AtouchesGeoTpoint(this.Ptr, temp?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public string AsMFJSON(int option, int maxdd, string srs)
            => this.AsGeoJSON(option, maxdd, srs);

        public double? Bearing(Geography gs2)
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

        public Temporal? Bearing(TGeogPoint temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return MEOSFactory.WrapTemporal(Meos.BearingPointTpoint(this.Ptr, temp?.Ptr ?? IntPtr.Zero));
        }

        public bool Contained(GeogSet s)
        {
            using var _held = MEOSHold.Of(this, s);

            return Meos.ContainedGeoSet(this.Ptr, s?.Ptr ?? IntPtr.Zero);
        }

        public int? EContains(TGeogPoint temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.EcontainsGeoTgeo(this.Ptr, temp?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? ECovers(TGeogPoint temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.EcoversGeoTgeo(this.Ptr, temp?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? EDisjoint(TGeogPoint temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.EdisjointGeoTgeo(this.Ptr, temp?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? EDisjoint(TGeography temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.EdisjointGeoTgeo(this.Ptr, temp?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? EDwithin(TGeogPoint temp, double dist, bool spheroid)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.EdwithinGeoTgeo(this.Ptr, temp?.Ptr ?? IntPtr.Zero, dist, spheroid) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? EDwithin(TGeography temp, double dist, bool spheroid)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.EdwithinGeoTgeo(this.Ptr, temp?.Ptr ?? IntPtr.Zero, dist, spheroid) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? EDwithin(TH3Index temp, double dist, bool spheroid)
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

        public int? EDwithin(TS2Cell temp, double dist, bool spheroid)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.EdwithinGeoTgeo(this.Ptr, temp?.Ptr ?? IntPtr.Zero, dist, spheroid) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? EEqual(TGeogPoint temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.EverEqGeoTgeo(this.Ptr, temp?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? EEqual(TGeography temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.EverEqGeoTgeo(this.Ptr, temp?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? EIntersects(TGeogPoint temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.EintersectsGeoTgeo(this.Ptr, temp?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? EIntersects(TGeography temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.EintersectsGeoTgeo(this.Ptr, temp?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? EIntersects(TH3Index temp)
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

        public int? EIntersects(TS2Cell temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.EintersectsGeoTgeo(this.Ptr, temp?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? ENotEqual(TGeogPoint temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.EverNeGeoTgeo(this.Ptr, temp?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? ENotEqual(TGeography temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.EverNeGeoTgeo(this.Ptr, temp?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? ETouches(TGeogPoint temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.EtouchesGeoTpoint(this.Ptr, temp?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? EverContains(TGeogPoint temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.EcontainsGeoTgeo(this.Ptr, temp?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? EverCovers(TGeogPoint temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.EcoversGeoTgeo(this.Ptr, temp?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? EverDisjoint(TGeogPoint temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.EdisjointGeoTgeo(this.Ptr, temp?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? EverDisjoint(TGeography temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.EdisjointGeoTgeo(this.Ptr, temp?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? EverDwithin(TGeogPoint temp, double dist, bool spheroid)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.EdwithinGeoTgeo(this.Ptr, temp?.Ptr ?? IntPtr.Zero, dist, spheroid) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? EverDwithin(TGeography temp, double dist, bool spheroid)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.EdwithinGeoTgeo(this.Ptr, temp?.Ptr ?? IntPtr.Zero, dist, spheroid) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? EverDwithin(TH3Index temp, double dist, bool spheroid)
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

        public int? EverDwithin(TS2Cell temp, double dist, bool spheroid)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.EdwithinGeoTgeo(this.Ptr, temp?.Ptr ?? IntPtr.Zero, dist, spheroid) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? EverEqual(TGeogPoint temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.EverEqGeoTgeo(this.Ptr, temp?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? EverEqual(TGeography temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.EverEqGeoTgeo(this.Ptr, temp?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? EverIntersects(TGeogPoint temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.EintersectsGeoTgeo(this.Ptr, temp?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? EverIntersects(TGeography temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.EintersectsGeoTgeo(this.Ptr, temp?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? EverIntersects(TH3Index temp)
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

        public int? EverIntersects(TS2Cell temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.EintersectsGeoTgeo(this.Ptr, temp?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? EverNotEqual(TGeogPoint temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.EverNeGeoTgeo(this.Ptr, temp?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? EverNotEqual(TGeography temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.EverNeGeoTgeo(this.Ptr, temp?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? EverTouches(TGeogPoint temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.EtouchesGeoTpoint(this.Ptr, temp?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public Set? Intersection(GeogSet s)
        {
            using var _held = MEOSHold.Of(this, s);

            return MEOSFactory.WrapSet(Meos.IntersectionGeoSet(this.Ptr, s?.Ptr ?? IntPtr.Zero));
        }

        public Set? Minus(GeogSet s)
        {
            using var _held = MEOSHold.Of(this, s);

            return MEOSFactory.WrapSet(Meos.MinusGeoSet(this.Ptr, s?.Ptr ?? IntPtr.Zero));
        }

        public Temporal? TContains(TGeogPoint temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return MEOSFactory.WrapTemporal(Meos.TcontainsGeoTgeo(this.Ptr, temp?.Ptr ?? IntPtr.Zero));
        }

        public Temporal? TCovers(TGeogPoint temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return MEOSFactory.WrapTemporal(Meos.TcoversGeoTgeo(this.Ptr, temp?.Ptr ?? IntPtr.Zero));
        }

        public Temporal? TDisjoint(TGeogPoint temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return MEOSFactory.WrapTemporal(Meos.TdisjointGeoTgeo(this.Ptr, temp?.Ptr ?? IntPtr.Zero));
        }

        public Temporal? TDisjoint(TGeography temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return MEOSFactory.WrapTemporal(Meos.TdisjointGeoTgeo(this.Ptr, temp?.Ptr ?? IntPtr.Zero));
        }

        public Temporal? TDwithin(TGeogPoint temp, double dist, bool spheroid)
        {
            using var _held = MEOSHold.Of(this, temp);

            return MEOSFactory.WrapTemporal(Meos.TdwithinGeoTgeo(this.Ptr, temp?.Ptr ?? IntPtr.Zero, dist, spheroid));
        }

        public Temporal? TDwithin(TGeography temp, double dist, bool spheroid)
        {
            using var _held = MEOSHold.Of(this, temp);

            return MEOSFactory.WrapTemporal(Meos.TdwithinGeoTgeo(this.Ptr, temp?.Ptr ?? IntPtr.Zero, dist, spheroid));
        }

        public Temporal? TEqual(TGeogPoint temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return MEOSFactory.WrapTemporal(Meos.TeqGeoTgeo(this.Ptr, temp?.Ptr ?? IntPtr.Zero));
        }

        public Temporal? TEqual(TGeography temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return MEOSFactory.WrapTemporal(Meos.TeqGeoTgeo(this.Ptr, temp?.Ptr ?? IntPtr.Zero));
        }

        public Temporal? TIntersects(TGeogPoint temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return MEOSFactory.WrapTemporal(Meos.TintersectsGeoTgeo(this.Ptr, temp?.Ptr ?? IntPtr.Zero));
        }

        public Temporal? TIntersects(TGeography temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return MEOSFactory.WrapTemporal(Meos.TintersectsGeoTgeo(this.Ptr, temp?.Ptr ?? IntPtr.Zero));
        }

        public Temporal? TNotEqual(TGeogPoint temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return MEOSFactory.WrapTemporal(Meos.TneGeoTgeo(this.Ptr, temp?.Ptr ?? IntPtr.Zero));
        }

        public Temporal? TNotEqual(TGeography temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return MEOSFactory.WrapTemporal(Meos.TneGeoTgeo(this.Ptr, temp?.Ptr ?? IntPtr.Zero));
        }

        public Temporal? TTouches(TGeogPoint temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return MEOSFactory.WrapTemporal(Meos.TtouchesGeoTgeo(this.Ptr, temp?.Ptr ?? IntPtr.Zero));
        }

        public Temporal? TemporalContains(TGeogPoint temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return MEOSFactory.WrapTemporal(Meos.TcontainsGeoTgeo(this.Ptr, temp?.Ptr ?? IntPtr.Zero));
        }

        public Temporal? TemporalCovers(TGeogPoint temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return MEOSFactory.WrapTemporal(Meos.TcoversGeoTgeo(this.Ptr, temp?.Ptr ?? IntPtr.Zero));
        }

        public Temporal? TemporalDisjoint(TGeogPoint temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return MEOSFactory.WrapTemporal(Meos.TdisjointGeoTgeo(this.Ptr, temp?.Ptr ?? IntPtr.Zero));
        }

        public Temporal? TemporalDisjoint(TGeography temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return MEOSFactory.WrapTemporal(Meos.TdisjointGeoTgeo(this.Ptr, temp?.Ptr ?? IntPtr.Zero));
        }

        public Temporal? TemporalDwithin(TGeogPoint temp, double dist, bool spheroid)
        {
            using var _held = MEOSHold.Of(this, temp);

            return MEOSFactory.WrapTemporal(Meos.TdwithinGeoTgeo(this.Ptr, temp?.Ptr ?? IntPtr.Zero, dist, spheroid));
        }

        public Temporal? TemporalDwithin(TGeography temp, double dist, bool spheroid)
        {
            using var _held = MEOSHold.Of(this, temp);

            return MEOSFactory.WrapTemporal(Meos.TdwithinGeoTgeo(this.Ptr, temp?.Ptr ?? IntPtr.Zero, dist, spheroid));
        }

        public Temporal? TemporalEqual(TGeogPoint temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return MEOSFactory.WrapTemporal(Meos.TeqGeoTgeo(this.Ptr, temp?.Ptr ?? IntPtr.Zero));
        }

        public Temporal? TemporalEqual(TGeography temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return MEOSFactory.WrapTemporal(Meos.TeqGeoTgeo(this.Ptr, temp?.Ptr ?? IntPtr.Zero));
        }

        public Temporal? TemporalIntersects(TGeogPoint temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return MEOSFactory.WrapTemporal(Meos.TintersectsGeoTgeo(this.Ptr, temp?.Ptr ?? IntPtr.Zero));
        }

        public Temporal? TemporalIntersects(TGeography temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return MEOSFactory.WrapTemporal(Meos.TintersectsGeoTgeo(this.Ptr, temp?.Ptr ?? IntPtr.Zero));
        }

        public Temporal? TemporalNotEqual(TGeogPoint temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return MEOSFactory.WrapTemporal(Meos.TneGeoTgeo(this.Ptr, temp?.Ptr ?? IntPtr.Zero));
        }

        public Temporal? TemporalNotEqual(TGeography temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return MEOSFactory.WrapTemporal(Meos.TneGeoTgeo(this.Ptr, temp?.Ptr ?? IntPtr.Zero));
        }

        public Temporal? TemporalTouches(TGeogPoint temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return MEOSFactory.WrapTemporal(Meos.TtouchesGeoTgeo(this.Ptr, temp?.Ptr ?? IntPtr.Zero));
        }

        public Geo? ToGeom()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapGeo(Meos.GeogToGeom(this.Ptr));
        }

        public Set? Union(GeogSet s)
        {
            using var _held = MEOSHold.Of(this, s);

            return MEOSFactory.WrapSet(Meos.UnionGeoSet(this.Ptr, s?.Ptr ?? IntPtr.Zero));
        }

        public static Geography? ArrayUnion(Geo[] gsarr)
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
                return (Geography?) MEOSFactory.WrapGeo(Meos.GeogArrayUnion(_gsarr.AddrOfPinnedObject(), gsarr.Length));
            }
            finally
            {
                _gsarr.Free();
            }
        }

        public static Geography? FromBinary(byte[] wkb)
            => Geography.FromEWKB(wkb);

        public static Geography? FromEWKB(byte[] wkb)
        {
            GCHandle _wkb = GCHandle.Alloc(wkb, GCHandleType.Pinned);
            try
            {
                return (Geography?) MEOSFactory.WrapGeo(Meos.GeogFromEwkb(_wkb.AddrOfPinnedObject(), (ulong) wkb.Length));
            }
            finally
            {
                _wkb.Free();
            }
        }

        public static Geography? FromEWKT(string ewkt)
            => (Geography?) MEOSFactory.WrapGeo(Meos.GeogFromEwkt(ewkt));

        public new static Geography? FromGeoJSON(string geojson)
            => (Geography?) MEOSFactory.WrapGeo(Meos.GeogFromGeojson(geojson));

        public static Geography? FromHexEWKB(string hexwkb)
            => (Geography?) MEOSFactory.WrapGeo(Meos.GeogFromHexewkb(hexwkb));

        public static Geography? FromHexWKB(string hexwkb)
            => Geography.FromHexEWKB(hexwkb);

        public static Geography? FromMFJSON(string geojson)
            => Geography.FromGeoJSON(geojson);

    }
}
