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
    /// <summary>The TCBuffer class of the MEOS object model.</summary>
    [System.CodeDom.Compiler.GeneratedCode("MEOS.NET.ObjectGen", "0.1.0")]
    public class TCBuffer : TSpatial
    {
        /// <summary>The value at <paramref name="ptr"/>, owned by
        /// <paramref name="owner"/>, or by a new owner releasing it with
        /// <c>meos_free</c> where none is given.</summary>
        internal TCBuffer(IntPtr ptr, MEOSHandle? owner = null)
            : base(ptr, owner ?? new MEOSHandle(ptr, static p => Meos.MeosFree(p))) { }

        /// <summary>The text MEOS writes this value as.</summary>
        public override string ToString()
            => this.AsText(15);

        public int? AContains(CBuffer cb)
        {
            using var _held = MEOSHold.Of(this, cb);

            return Meos.AcontainsTcbufferCbuffer(this.Ptr, cb?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? AContains(Geometry gs)
        {
            using var _held = MEOSHold.Of(this, gs);

            return Meos.AcontainsTcbufferGeo(this.Ptr, gs?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? AContains(TCBuffer temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.AcontainsTcbufferTcbuffer(this.Ptr, temp2?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? ACovers(CBuffer cb)
        {
            using var _held = MEOSHold.Of(this, cb);

            return Meos.AcoversTcbufferCbuffer(this.Ptr, cb?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? ACovers(Geometry gs)
        {
            using var _held = MEOSHold.Of(this, gs);

            return Meos.AcoversTcbufferGeo(this.Ptr, gs?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? ACovers(TCBuffer temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.AcoversTcbufferTcbuffer(this.Ptr, temp2?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? ADisjoint(Geometry gs)
        {
            using var _held = MEOSHold.Of(this, gs);

            return Meos.AdisjointTcbufferGeo(this.Ptr, gs?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? ADisjoint(CBuffer cb)
        {
            using var _held = MEOSHold.Of(this, cb);

            return Meos.AdisjointTcbufferCbuffer(this.Ptr, cb?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? ADisjoint(TCBuffer temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.AdisjointTcbufferTcbuffer(this.Ptr, temp2?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? ADwithin(Geometry gs, double dist)
        {
            using var _held = MEOSHold.Of(this, gs);

            return Meos.AdwithinTcbufferGeo(this.Ptr, gs?.Ptr ?? IntPtr.Zero, dist) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? ADwithin(CBuffer cb, double dist)
        {
            using var _held = MEOSHold.Of(this, cb);

            return Meos.AdwithinTcbufferCbuffer(this.Ptr, cb?.Ptr ?? IntPtr.Zero, dist) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? ADwithin(TCBuffer temp2, double dist)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.AdwithinTcbufferTcbuffer(this.Ptr, temp2?.Ptr ?? IntPtr.Zero, dist) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? AEqual(CBuffer cb)
        {
            using var _held = MEOSHold.Of(this, cb);

            return Meos.AlwaysEqTcbufferCbuffer(this.Ptr, cb?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? AEqual(TCBuffer temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.AlwaysEqTcbufferTcbuffer(this.Ptr, temp2?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? AIntersects(Geometry gs)
        {
            using var _held = MEOSHold.Of(this, gs);

            return Meos.AintersectsTcbufferGeo(this.Ptr, gs?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? AIntersects(CBuffer cb)
        {
            using var _held = MEOSHold.Of(this, cb);

            return Meos.AintersectsTcbufferCbuffer(this.Ptr, cb?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? AIntersects(TCBuffer temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.AintersectsTcbufferTcbuffer(this.Ptr, temp2?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? ANotEqual(CBuffer cb)
        {
            using var _held = MEOSHold.Of(this, cb);

            return Meos.AlwaysNeTcbufferCbuffer(this.Ptr, cb?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? ANotEqual(TCBuffer temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.AlwaysNeTcbufferTcbuffer(this.Ptr, temp2?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? AOverlaps(STBox bbox)
        {
            using var _held = MEOSHold.Of(this, bbox);

            return Meos.AlwaysOverlapsTcbufferStbox(this.Ptr, bbox?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? AOverlaps(TCBuffer temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.AlwaysOverlapsTcbufferTcbuffer(this.Ptr, temp2?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? ATouches(Geometry gs)
        {
            using var _held = MEOSHold.Of(this, gs);

            return Meos.AtouchesTcbufferGeo(this.Ptr, gs?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? ATouches(CBuffer cb)
        {
            using var _held = MEOSHold.Of(this, cb);

            return Meos.AtouchesTcbufferCbuffer(this.Ptr, cb?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? ATouches(TCBuffer temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.AtouchesTcbufferTcbuffer(this.Ptr, temp2?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public bool Above(TCBuffer temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.AboveTspatialTspatial(this.Ptr, temp2?.Ptr ?? IntPtr.Zero);
        }

        public bool Adjacent(TCBuffer temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.AdjacentTspatialTspatial(this.Ptr, temp2?.Ptr ?? IntPtr.Zero);
        }

        public bool After(TCBuffer temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.AfterTspatialTspatial(this.Ptr, temp2?.Ptr ?? IntPtr.Zero);
        }

        public int? AlwaysContains(CBuffer cb)
        {
            using var _held = MEOSHold.Of(this, cb);

            return Meos.AcontainsTcbufferCbuffer(this.Ptr, cb?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? AlwaysContains(Geometry gs)
        {
            using var _held = MEOSHold.Of(this, gs);

            return Meos.AcontainsTcbufferGeo(this.Ptr, gs?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? AlwaysContains(TCBuffer temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.AcontainsTcbufferTcbuffer(this.Ptr, temp2?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? AlwaysCovers(CBuffer cb)
        {
            using var _held = MEOSHold.Of(this, cb);

            return Meos.AcoversTcbufferCbuffer(this.Ptr, cb?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? AlwaysCovers(Geometry gs)
        {
            using var _held = MEOSHold.Of(this, gs);

            return Meos.AcoversTcbufferGeo(this.Ptr, gs?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? AlwaysCovers(TCBuffer temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.AcoversTcbufferTcbuffer(this.Ptr, temp2?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? AlwaysDisjoint(Geometry gs)
        {
            using var _held = MEOSHold.Of(this, gs);

            return Meos.AdisjointTcbufferGeo(this.Ptr, gs?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? AlwaysDisjoint(CBuffer cb)
        {
            using var _held = MEOSHold.Of(this, cb);

            return Meos.AdisjointTcbufferCbuffer(this.Ptr, cb?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? AlwaysDisjoint(TCBuffer temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.AdisjointTcbufferTcbuffer(this.Ptr, temp2?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? AlwaysDwithin(Geometry gs, double dist)
        {
            using var _held = MEOSHold.Of(this, gs);

            return Meos.AdwithinTcbufferGeo(this.Ptr, gs?.Ptr ?? IntPtr.Zero, dist) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? AlwaysDwithin(CBuffer cb, double dist)
        {
            using var _held = MEOSHold.Of(this, cb);

            return Meos.AdwithinTcbufferCbuffer(this.Ptr, cb?.Ptr ?? IntPtr.Zero, dist) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? AlwaysDwithin(TCBuffer temp2, double dist)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.AdwithinTcbufferTcbuffer(this.Ptr, temp2?.Ptr ?? IntPtr.Zero, dist) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? AlwaysEqual(CBuffer cb)
        {
            using var _held = MEOSHold.Of(this, cb);

            return Meos.AlwaysEqTcbufferCbuffer(this.Ptr, cb?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? AlwaysEqual(TCBuffer temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.AlwaysEqTcbufferTcbuffer(this.Ptr, temp2?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? AlwaysIntersects(Geometry gs)
        {
            using var _held = MEOSHold.Of(this, gs);

            return Meos.AintersectsTcbufferGeo(this.Ptr, gs?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? AlwaysIntersects(CBuffer cb)
        {
            using var _held = MEOSHold.Of(this, cb);

            return Meos.AintersectsTcbufferCbuffer(this.Ptr, cb?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? AlwaysIntersects(TCBuffer temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.AintersectsTcbufferTcbuffer(this.Ptr, temp2?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? AlwaysNotEqual(CBuffer cb)
        {
            using var _held = MEOSHold.Of(this, cb);

            return Meos.AlwaysNeTcbufferCbuffer(this.Ptr, cb?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? AlwaysNotEqual(TCBuffer temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.AlwaysNeTcbufferTcbuffer(this.Ptr, temp2?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? AlwaysOverlaps(STBox bbox)
        {
            using var _held = MEOSHold.Of(this, bbox);

            return Meos.AlwaysOverlapsTcbufferStbox(this.Ptr, bbox?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? AlwaysOverlaps(TCBuffer temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.AlwaysOverlapsTcbufferTcbuffer(this.Ptr, temp2?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? AlwaysTouches(Geometry gs)
        {
            using var _held = MEOSHold.Of(this, gs);

            return Meos.AtouchesTcbufferGeo(this.Ptr, gs?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? AlwaysTouches(CBuffer cb)
        {
            using var _held = MEOSHold.Of(this, cb);

            return Meos.AtouchesTcbufferCbuffer(this.Ptr, cb?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? AlwaysTouches(TCBuffer temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.AtouchesTcbufferTcbuffer(this.Ptr, temp2?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public Temporal? AtGeometry(Geo gs)
        {
            using var _held = MEOSHold.Of(this, gs);

            return MEOSFactory.WrapTemporal(Meos.TcbufferAtGeom(this.Ptr, gs?.Ptr ?? IntPtr.Zero));
        }

        public Temporal? AtStbox(STBox bbox, bool border_inc)
        {
            using var _held = MEOSHold.Of(this, bbox);

            return MEOSFactory.WrapTemporal(Meos.TcbufferAtStbox(this.Ptr, bbox?.Ptr ?? IntPtr.Zero, border_inc));
        }

        public Temporal? AtValue(CBuffer cb)
        {
            using var _held = MEOSHold.Of(this, cb);

            return MEOSFactory.WrapTemporal(Meos.TcbufferAtCbuffer(this.Ptr, cb?.Ptr ?? IntPtr.Zero));
        }

        public bool Before(TCBuffer temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.BeforeTspatialTspatial(this.Ptr, temp2?.Ptr ?? IntPtr.Zero);
        }

        public bool Below(TCBuffer temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.BelowTspatialTspatial(this.Ptr, temp2?.Ptr ?? IntPtr.Zero);
        }

        public bool Contained(TCBuffer temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.ContainedTspatialTspatial(this.Ptr, temp2?.Ptr ?? IntPtr.Zero);
        }

        public bool Contains(TCBuffer temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.ContainsTspatialTspatial(this.Ptr, temp2?.Ptr ?? IntPtr.Zero);
        }

        public Geo? ConvexHull()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapGeo(Meos.TcbufferConvexHull(this.Ptr));
        }

        public int? EContains(CBuffer cb)
        {
            using var _held = MEOSHold.Of(this, cb);

            return Meos.EcontainsTcbufferCbuffer(this.Ptr, cb?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? EContains(Geometry gs)
        {
            using var _held = MEOSHold.Of(this, gs);

            return Meos.EcontainsTcbufferGeo(this.Ptr, gs?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? EContains(TCBuffer temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.EcontainsTcbufferTcbuffer(this.Ptr, temp2?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? ECovers(CBuffer cb)
        {
            using var _held = MEOSHold.Of(this, cb);

            return Meos.EcoversTcbufferCbuffer(this.Ptr, cb?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? ECovers(Geometry gs)
        {
            using var _held = MEOSHold.Of(this, gs);

            return Meos.EcoversTcbufferGeo(this.Ptr, gs?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? ECovers(TCBuffer temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.EcoversTcbufferTcbuffer(this.Ptr, temp2?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? EDisjoint(Geometry gs)
        {
            using var _held = MEOSHold.Of(this, gs);

            return Meos.EdisjointTcbufferGeo(this.Ptr, gs?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? EDisjoint(CBuffer cb)
        {
            using var _held = MEOSHold.Of(this, cb);

            return Meos.EdisjointTcbufferCbuffer(this.Ptr, cb?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? EDisjoint(TCBuffer temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.EdisjointTcbufferTcbuffer(this.Ptr, temp2?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? EDwithin(Geometry gs, double dist)
        {
            using var _held = MEOSHold.Of(this, gs);

            return Meos.EdwithinTcbufferGeo(this.Ptr, gs?.Ptr ?? IntPtr.Zero, dist) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? EDwithin(CBuffer cb, double dist)
        {
            using var _held = MEOSHold.Of(this, cb);

            return Meos.EdwithinTcbufferCbuffer(this.Ptr, cb?.Ptr ?? IntPtr.Zero, dist) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? EDwithin(TCBuffer temp2, double dist)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.EdwithinTcbufferTcbuffer(this.Ptr, temp2?.Ptr ?? IntPtr.Zero, dist) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? EEqual(CBuffer cb)
        {
            using var _held = MEOSHold.Of(this, cb);

            return Meos.EverEqTcbufferCbuffer(this.Ptr, cb?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? EEqual(TCBuffer temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.EverEqTcbufferTcbuffer(this.Ptr, temp2?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? EIntersects(Geometry gs)
        {
            using var _held = MEOSHold.Of(this, gs);

            return Meos.EintersectsTcbufferGeo(this.Ptr, gs?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? EIntersects(CBuffer cb)
        {
            using var _held = MEOSHold.Of(this, cb);

            return Meos.EintersectsTcbufferCbuffer(this.Ptr, cb?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? EIntersects(TCBuffer temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.EintersectsTcbufferTcbuffer(this.Ptr, temp2?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? ENotEqual(CBuffer cb)
        {
            using var _held = MEOSHold.Of(this, cb);

            return Meos.EverNeTcbufferCbuffer(this.Ptr, cb?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? ENotEqual(TCBuffer temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.EverNeTcbufferTcbuffer(this.Ptr, temp2?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? EOverlaps(STBox bbox)
        {
            using var _held = MEOSHold.Of(this, bbox);

            return Meos.EverOverlapsTcbufferStbox(this.Ptr, bbox?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? EOverlaps(TCBuffer temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.EverOverlapsTcbufferTcbuffer(this.Ptr, temp2?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? ETouches(Geometry gs)
        {
            using var _held = MEOSHold.Of(this, gs);

            return Meos.EtouchesTcbufferGeo(this.Ptr, gs?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? ETouches(CBuffer cb)
        {
            using var _held = MEOSHold.Of(this, cb);

            return Meos.EtouchesTcbufferCbuffer(this.Ptr, cb?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? ETouches(TCBuffer temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.EtouchesTcbufferTcbuffer(this.Ptr, temp2?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public CBuffer? EndValue()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapCBuffer(Meos.TcbufferEndValue(this.Ptr));
        }

        public int? EverContains(CBuffer cb)
        {
            using var _held = MEOSHold.Of(this, cb);

            return Meos.EcontainsTcbufferCbuffer(this.Ptr, cb?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? EverContains(Geometry gs)
        {
            using var _held = MEOSHold.Of(this, gs);

            return Meos.EcontainsTcbufferGeo(this.Ptr, gs?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? EverContains(TCBuffer temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.EcontainsTcbufferTcbuffer(this.Ptr, temp2?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? EverCovers(CBuffer cb)
        {
            using var _held = MEOSHold.Of(this, cb);

            return Meos.EcoversTcbufferCbuffer(this.Ptr, cb?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? EverCovers(Geometry gs)
        {
            using var _held = MEOSHold.Of(this, gs);

            return Meos.EcoversTcbufferGeo(this.Ptr, gs?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? EverCovers(TCBuffer temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.EcoversTcbufferTcbuffer(this.Ptr, temp2?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? EverDisjoint(Geometry gs)
        {
            using var _held = MEOSHold.Of(this, gs);

            return Meos.EdisjointTcbufferGeo(this.Ptr, gs?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? EverDisjoint(CBuffer cb)
        {
            using var _held = MEOSHold.Of(this, cb);

            return Meos.EdisjointTcbufferCbuffer(this.Ptr, cb?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? EverDisjoint(TCBuffer temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.EdisjointTcbufferTcbuffer(this.Ptr, temp2?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? EverDwithin(Geometry gs, double dist)
        {
            using var _held = MEOSHold.Of(this, gs);

            return Meos.EdwithinTcbufferGeo(this.Ptr, gs?.Ptr ?? IntPtr.Zero, dist) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? EverDwithin(CBuffer cb, double dist)
        {
            using var _held = MEOSHold.Of(this, cb);

            return Meos.EdwithinTcbufferCbuffer(this.Ptr, cb?.Ptr ?? IntPtr.Zero, dist) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? EverDwithin(TCBuffer temp2, double dist)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.EdwithinTcbufferTcbuffer(this.Ptr, temp2?.Ptr ?? IntPtr.Zero, dist) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? EverEqual(CBuffer cb)
        {
            using var _held = MEOSHold.Of(this, cb);

            return Meos.EverEqTcbufferCbuffer(this.Ptr, cb?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? EverEqual(TCBuffer temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.EverEqTcbufferTcbuffer(this.Ptr, temp2?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? EverIntersects(Geometry gs)
        {
            using var _held = MEOSHold.Of(this, gs);

            return Meos.EintersectsTcbufferGeo(this.Ptr, gs?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? EverIntersects(CBuffer cb)
        {
            using var _held = MEOSHold.Of(this, cb);

            return Meos.EintersectsTcbufferCbuffer(this.Ptr, cb?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? EverIntersects(TCBuffer temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.EintersectsTcbufferTcbuffer(this.Ptr, temp2?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? EverNotEqual(CBuffer cb)
        {
            using var _held = MEOSHold.Of(this, cb);

            return Meos.EverNeTcbufferCbuffer(this.Ptr, cb?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? EverNotEqual(TCBuffer temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.EverNeTcbufferTcbuffer(this.Ptr, temp2?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? EverOverlaps(STBox bbox)
        {
            using var _held = MEOSHold.Of(this, bbox);

            return Meos.EverOverlapsTcbufferStbox(this.Ptr, bbox?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? EverOverlaps(TCBuffer temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.EverOverlapsTcbufferTcbuffer(this.Ptr, temp2?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? EverTouches(Geometry gs)
        {
            using var _held = MEOSHold.Of(this, gs);

            return Meos.EtouchesTcbufferGeo(this.Ptr, gs?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? EverTouches(CBuffer cb)
        {
            using var _held = MEOSHold.Of(this, cb);

            return Meos.EtouchesTcbufferCbuffer(this.Ptr, cb?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? EverTouches(TCBuffer temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.EtouchesTcbufferTcbuffer(this.Ptr, temp2?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public Temporal? Expand(double dist)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.TcbufferExpand(this.Ptr, dist));
        }

        public bool Left(TCBuffer temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.LeftTspatialTspatial(this.Ptr, temp2?.Ptr ?? IntPtr.Zero);
        }

        public Temporal? Make(Temporal tfloat)
        {
            using var _held = MEOSHold.Of(this, tfloat);

            return MEOSFactory.WrapTemporal(Meos.TcbufferMake(this.Ptr, tfloat?.Ptr ?? IntPtr.Zero));
        }

        public double Mindistance(TCBuffer temp2, double threshold)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.MindistanceTcbufferTcbuffer(this.Ptr, temp2?.Ptr ?? IntPtr.Zero, threshold);
        }

        public Temporal? MinusGeometry(Geo gs)
        {
            using var _held = MEOSHold.Of(this, gs);

            return MEOSFactory.WrapTemporal(Meos.TcbufferMinusGeom(this.Ptr, gs?.Ptr ?? IntPtr.Zero));
        }

        public Temporal? MinusStbox(STBox bbox, bool border_inc)
        {
            using var _held = MEOSHold.Of(this, bbox);

            return MEOSFactory.WrapTemporal(Meos.TcbufferMinusStbox(this.Ptr, bbox?.Ptr ?? IntPtr.Zero, border_inc));
        }

        public Temporal? MinusValue(CBuffer cb)
        {
            using var _held = MEOSHold.Of(this, cb);

            return MEOSFactory.WrapTemporal(Meos.TcbufferMinusCbuffer(this.Ptr, cb?.Ptr ?? IntPtr.Zero));
        }

        public double? Nad(CBuffer cb)
        {
            using var _held = MEOSHold.Of(this, cb);

            return Meos.NadTcbufferCbuffer(this.Ptr, cb?.Ptr ?? IntPtr.Zero) switch { < 0 => (double?) null, var _answered => _answered };
        }

        public double? Nad(Geometry gs)
        {
            using var _held = MEOSHold.Of(this, gs);

            return Meos.NadTcbufferGeo(this.Ptr, gs?.Ptr ?? IntPtr.Zero) switch { < 0 => (double?) null, var _answered => _answered };
        }

        public double? Nad(STBox bbox)
        {
            using var _held = MEOSHold.Of(this, bbox);

            return Meos.NadTcbufferStbox(this.Ptr, bbox?.Ptr ?? IntPtr.Zero) switch { < 0 => (double?) null, var _answered => _answered };
        }

        public double? Nad(TCBuffer temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.NadTcbufferTcbuffer(this.Ptr, temp2?.Ptr ?? IntPtr.Zero) switch { < 0 => (double?) null, var _answered => _answered };
        }

        public Temporal? Nai(CBuffer cb)
        {
            using var _held = MEOSHold.Of(this, cb);

            return MEOSFactory.WrapTemporal(Meos.NaiTcbufferCbuffer(this.Ptr, cb?.Ptr ?? IntPtr.Zero));
        }

        public Temporal? Nai(Geometry gs)
        {
            using var _held = MEOSHold.Of(this, gs);

            return MEOSFactory.WrapTemporal(Meos.NaiTcbufferGeo(this.Ptr, gs?.Ptr ?? IntPtr.Zero));
        }

        public Temporal? Nai(TCBuffer temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return MEOSFactory.WrapTemporal(Meos.NaiTcbufferTcbuffer(this.Ptr, temp2?.Ptr ?? IntPtr.Zero));
        }

        public bool Overabove(TCBuffer temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.OveraboveTspatialTspatial(this.Ptr, temp2?.Ptr ?? IntPtr.Zero);
        }

        public bool Overafter(TCBuffer temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.OverafterTspatialTspatial(this.Ptr, temp2?.Ptr ?? IntPtr.Zero);
        }

        public bool Overbefore(TCBuffer temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.OverbeforeTspatialTspatial(this.Ptr, temp2?.Ptr ?? IntPtr.Zero);
        }

        public bool Overbelow(TCBuffer temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.OverbelowTspatialTspatial(this.Ptr, temp2?.Ptr ?? IntPtr.Zero);
        }

        public bool Overlaps(TCBuffer temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.OverlapsTspatialTspatial(this.Ptr, temp2?.Ptr ?? IntPtr.Zero);
        }

        public bool Overleft(TCBuffer temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.OverleftTspatialTspatial(this.Ptr, temp2?.Ptr ?? IntPtr.Zero);
        }

        public bool Overright(TCBuffer temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.OverrightTspatialTspatial(this.Ptr, temp2?.Ptr ?? IntPtr.Zero);
        }

        public Set? Points()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapSet(Meos.TcbufferPoints(this.Ptr));
        }

        public Set? Radius()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapSet(Meos.TcbufferRadius(this.Ptr));
        }

        public bool Right(TCBuffer temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.RightTspatialTspatial(this.Ptr, temp2?.Ptr ?? IntPtr.Zero);
        }

        public Temporal? Rotate(double angle, double x0, double y0)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.TcbufferRotate(this.Ptr, angle, x0, y0));
        }

        public Temporal? RotateZ(double angle)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.TcbufferRotateZ(this.Ptr, angle));
        }

        public bool Same(TCBuffer temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.SameTspatialTspatial(this.Ptr, temp2?.Ptr ?? IntPtr.Zero);
        }

        public Geo? ShortestLine(CBuffer cb)
        {
            using var _held = MEOSHold.Of(this, cb);

            return MEOSFactory.WrapGeo(Meos.ShortestlineTcbufferCbuffer(this.Ptr, cb?.Ptr ?? IntPtr.Zero));
        }

        public Geo? ShortestLine(Geometry gs)
        {
            using var _held = MEOSHold.Of(this, gs);

            return MEOSFactory.WrapGeo(Meos.ShortestlineTcbufferGeo(this.Ptr, gs?.Ptr ?? IntPtr.Zero));
        }

        public Geo? ShortestLine(TCBuffer temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return MEOSFactory.WrapGeo(Meos.ShortestlineTcbufferTcbuffer(this.Ptr, temp2?.Ptr ?? IntPtr.Zero));
        }

        public double? SpaceTimeVolume()
        {
            using var _held = MEOSHold.Of(this);

            return Meos.TcbufferSpaceTimeVolume(this.Ptr) switch { < 0 => (double?) null, var _answered => _answered };
        }

        public CBuffer? StartValue()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapCBuffer(Meos.TcbufferStartValue(this.Ptr));
        }

        public Temporal? TContains(Geometry gs)
        {
            using var _held = MEOSHold.Of(this, gs);

            return MEOSFactory.WrapTemporal(Meos.TcontainsTcbufferGeo(this.Ptr, gs?.Ptr ?? IntPtr.Zero));
        }

        public Temporal? TContains(CBuffer cb)
        {
            using var _held = MEOSHold.Of(this, cb);

            return MEOSFactory.WrapTemporal(Meos.TcontainsTcbufferCbuffer(this.Ptr, cb?.Ptr ?? IntPtr.Zero));
        }

        public Temporal? TContains(TCBuffer temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return MEOSFactory.WrapTemporal(Meos.TcontainsTcbufferTcbuffer(this.Ptr, temp2?.Ptr ?? IntPtr.Zero));
        }

        public Temporal? TCovers(Geometry gs)
        {
            using var _held = MEOSHold.Of(this, gs);

            return MEOSFactory.WrapTemporal(Meos.TcoversTcbufferGeo(this.Ptr, gs?.Ptr ?? IntPtr.Zero));
        }

        public Temporal? TCovers(CBuffer cb)
        {
            using var _held = MEOSHold.Of(this, cb);

            return MEOSFactory.WrapTemporal(Meos.TcoversTcbufferCbuffer(this.Ptr, cb?.Ptr ?? IntPtr.Zero));
        }

        public Temporal? TCovers(TCBuffer temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return MEOSFactory.WrapTemporal(Meos.TcoversTcbufferTcbuffer(this.Ptr, temp2?.Ptr ?? IntPtr.Zero));
        }

        public Temporal? TDisjoint(Geometry gs)
        {
            using var _held = MEOSHold.Of(this, gs);

            return MEOSFactory.WrapTemporal(Meos.TdisjointTcbufferGeo(this.Ptr, gs?.Ptr ?? IntPtr.Zero));
        }

        public Temporal? TDisjoint(CBuffer cb)
        {
            using var _held = MEOSHold.Of(this, cb);

            return MEOSFactory.WrapTemporal(Meos.TdisjointTcbufferCbuffer(this.Ptr, cb?.Ptr ?? IntPtr.Zero));
        }

        public Temporal? TDisjoint(TCBuffer temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return MEOSFactory.WrapTemporal(Meos.TdisjointTcbufferTcbuffer(this.Ptr, temp2?.Ptr ?? IntPtr.Zero));
        }

        public Temporal? TDistance(CBuffer cb)
        {
            using var _held = MEOSHold.Of(this, cb);

            return MEOSFactory.WrapTemporal(Meos.TdistanceTcbufferCbuffer(this.Ptr, cb?.Ptr ?? IntPtr.Zero));
        }

        public Temporal? TDistance(Geometry gs)
        {
            using var _held = MEOSHold.Of(this, gs);

            return MEOSFactory.WrapTemporal(Meos.TdistanceTcbufferGeo(this.Ptr, gs?.Ptr ?? IntPtr.Zero));
        }

        public Temporal? TDistance(TCBuffer temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return MEOSFactory.WrapTemporal(Meos.TdistanceTcbufferTcbuffer(this.Ptr, temp2?.Ptr ?? IntPtr.Zero));
        }

        public Temporal? TDwithin(Geometry gs, double dist)
        {
            using var _held = MEOSHold.Of(this, gs);

            return MEOSFactory.WrapTemporal(Meos.TdwithinTcbufferGeo(this.Ptr, gs?.Ptr ?? IntPtr.Zero, dist));
        }

        public Temporal? TDwithin(CBuffer cb, double dist)
        {
            using var _held = MEOSHold.Of(this, cb);

            return MEOSFactory.WrapTemporal(Meos.TdwithinTcbufferCbuffer(this.Ptr, cb?.Ptr ?? IntPtr.Zero, dist));
        }

        public Temporal? TDwithin(TCBuffer temp2, double dist)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return MEOSFactory.WrapTemporal(Meos.TdwithinTcbufferTcbuffer(this.Ptr, temp2?.Ptr ?? IntPtr.Zero, dist));
        }

        public Temporal? TEqual(CBuffer cb)
        {
            using var _held = MEOSHold.Of(this, cb);

            return MEOSFactory.WrapTemporal(Meos.TeqTcbufferCbuffer(this.Ptr, cb?.Ptr ?? IntPtr.Zero));
        }

        public Temporal? TEqual(TCBuffer temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return MEOSFactory.WrapTemporal(Meos.TeqTemporalTemporal(this.Ptr, temp2?.Ptr ?? IntPtr.Zero));
        }

        public Temporal? TIntersects(Geometry gs)
        {
            using var _held = MEOSHold.Of(this, gs);

            return MEOSFactory.WrapTemporal(Meos.TintersectsTcbufferGeo(this.Ptr, gs?.Ptr ?? IntPtr.Zero));
        }

        public Temporal? TIntersects(CBuffer cb)
        {
            using var _held = MEOSHold.Of(this, cb);

            return MEOSFactory.WrapTemporal(Meos.TintersectsTcbufferCbuffer(this.Ptr, cb?.Ptr ?? IntPtr.Zero));
        }

        public Temporal? TIntersects(TCBuffer temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return MEOSFactory.WrapTemporal(Meos.TintersectsTcbufferTcbuffer(this.Ptr, temp2?.Ptr ?? IntPtr.Zero));
        }

        public Temporal? TNotEqual(CBuffer cb)
        {
            using var _held = MEOSHold.Of(this, cb);

            return MEOSFactory.WrapTemporal(Meos.TneTcbufferCbuffer(this.Ptr, cb?.Ptr ?? IntPtr.Zero));
        }

        public Temporal? TNotEqual(TCBuffer temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return MEOSFactory.WrapTemporal(Meos.TneTemporalTemporal(this.Ptr, temp2?.Ptr ?? IntPtr.Zero));
        }

        public Temporal? TTouches(Geometry gs)
        {
            using var _held = MEOSHold.Of(this, gs);

            return MEOSFactory.WrapTemporal(Meos.TtouchesTcbufferGeo(this.Ptr, gs?.Ptr ?? IntPtr.Zero));
        }

        public Temporal? TTouches(CBuffer cb)
        {
            using var _held = MEOSHold.Of(this, cb);

            return MEOSFactory.WrapTemporal(Meos.TtouchesTcbufferCbuffer(this.Ptr, cb?.Ptr ?? IntPtr.Zero));
        }

        public Temporal? TTouches(TCBuffer temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return MEOSFactory.WrapTemporal(Meos.TtouchesTcbufferTcbuffer(this.Ptr, temp2?.Ptr ?? IntPtr.Zero));
        }

        public Temporal? TemporalContains(Geometry gs)
        {
            using var _held = MEOSHold.Of(this, gs);

            return MEOSFactory.WrapTemporal(Meos.TcontainsTcbufferGeo(this.Ptr, gs?.Ptr ?? IntPtr.Zero));
        }

        public Temporal? TemporalContains(CBuffer cb)
        {
            using var _held = MEOSHold.Of(this, cb);

            return MEOSFactory.WrapTemporal(Meos.TcontainsTcbufferCbuffer(this.Ptr, cb?.Ptr ?? IntPtr.Zero));
        }

        public Temporal? TemporalContains(TCBuffer temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return MEOSFactory.WrapTemporal(Meos.TcontainsTcbufferTcbuffer(this.Ptr, temp2?.Ptr ?? IntPtr.Zero));
        }

        public Temporal? TemporalCovers(Geometry gs)
        {
            using var _held = MEOSHold.Of(this, gs);

            return MEOSFactory.WrapTemporal(Meos.TcoversTcbufferGeo(this.Ptr, gs?.Ptr ?? IntPtr.Zero));
        }

        public Temporal? TemporalCovers(CBuffer cb)
        {
            using var _held = MEOSHold.Of(this, cb);

            return MEOSFactory.WrapTemporal(Meos.TcoversTcbufferCbuffer(this.Ptr, cb?.Ptr ?? IntPtr.Zero));
        }

        public Temporal? TemporalCovers(TCBuffer temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return MEOSFactory.WrapTemporal(Meos.TcoversTcbufferTcbuffer(this.Ptr, temp2?.Ptr ?? IntPtr.Zero));
        }

        public Temporal? TemporalDisjoint(Geometry gs)
        {
            using var _held = MEOSHold.Of(this, gs);

            return MEOSFactory.WrapTemporal(Meos.TdisjointTcbufferGeo(this.Ptr, gs?.Ptr ?? IntPtr.Zero));
        }

        public Temporal? TemporalDisjoint(CBuffer cb)
        {
            using var _held = MEOSHold.Of(this, cb);

            return MEOSFactory.WrapTemporal(Meos.TdisjointTcbufferCbuffer(this.Ptr, cb?.Ptr ?? IntPtr.Zero));
        }

        public Temporal? TemporalDisjoint(TCBuffer temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return MEOSFactory.WrapTemporal(Meos.TdisjointTcbufferTcbuffer(this.Ptr, temp2?.Ptr ?? IntPtr.Zero));
        }

        public Temporal? TemporalDwithin(Geometry gs, double dist)
        {
            using var _held = MEOSHold.Of(this, gs);

            return MEOSFactory.WrapTemporal(Meos.TdwithinTcbufferGeo(this.Ptr, gs?.Ptr ?? IntPtr.Zero, dist));
        }

        public Temporal? TemporalDwithin(CBuffer cb, double dist)
        {
            using var _held = MEOSHold.Of(this, cb);

            return MEOSFactory.WrapTemporal(Meos.TdwithinTcbufferCbuffer(this.Ptr, cb?.Ptr ?? IntPtr.Zero, dist));
        }

        public Temporal? TemporalDwithin(TCBuffer temp2, double dist)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return MEOSFactory.WrapTemporal(Meos.TdwithinTcbufferTcbuffer(this.Ptr, temp2?.Ptr ?? IntPtr.Zero, dist));
        }

        public Temporal? TemporalEqual(CBuffer cb)
        {
            using var _held = MEOSHold.Of(this, cb);

            return MEOSFactory.WrapTemporal(Meos.TeqTcbufferCbuffer(this.Ptr, cb?.Ptr ?? IntPtr.Zero));
        }

        public Temporal? TemporalEqual(TCBuffer temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return MEOSFactory.WrapTemporal(Meos.TeqTemporalTemporal(this.Ptr, temp2?.Ptr ?? IntPtr.Zero));
        }

        public Temporal? TemporalIntersects(Geometry gs)
        {
            using var _held = MEOSHold.Of(this, gs);

            return MEOSFactory.WrapTemporal(Meos.TintersectsTcbufferGeo(this.Ptr, gs?.Ptr ?? IntPtr.Zero));
        }

        public Temporal? TemporalIntersects(CBuffer cb)
        {
            using var _held = MEOSHold.Of(this, cb);

            return MEOSFactory.WrapTemporal(Meos.TintersectsTcbufferCbuffer(this.Ptr, cb?.Ptr ?? IntPtr.Zero));
        }

        public Temporal? TemporalIntersects(TCBuffer temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return MEOSFactory.WrapTemporal(Meos.TintersectsTcbufferTcbuffer(this.Ptr, temp2?.Ptr ?? IntPtr.Zero));
        }

        public Temporal? TemporalNotEqual(CBuffer cb)
        {
            using var _held = MEOSHold.Of(this, cb);

            return MEOSFactory.WrapTemporal(Meos.TneTcbufferCbuffer(this.Ptr, cb?.Ptr ?? IntPtr.Zero));
        }

        public Temporal? TemporalNotEqual(TCBuffer temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return MEOSFactory.WrapTemporal(Meos.TneTemporalTemporal(this.Ptr, temp2?.Ptr ?? IntPtr.Zero));
        }

        public Temporal? TemporalTouches(Geometry gs)
        {
            using var _held = MEOSHold.Of(this, gs);

            return MEOSFactory.WrapTemporal(Meos.TtouchesTcbufferGeo(this.Ptr, gs?.Ptr ?? IntPtr.Zero));
        }

        public Temporal? TemporalTouches(CBuffer cb)
        {
            using var _held = MEOSHold.Of(this, cb);

            return MEOSFactory.WrapTemporal(Meos.TtouchesTcbufferCbuffer(this.Ptr, cb?.Ptr ?? IntPtr.Zero));
        }

        public Temporal? TemporalTouches(TCBuffer temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return MEOSFactory.WrapTemporal(Meos.TtouchesTcbufferTcbuffer(this.Ptr, temp2?.Ptr ?? IntPtr.Zero));
        }

        public List<TimeTCBuffer> TimeSplit(Interval duration, DateTime torigin, bool border_inc, Text zone)
        {
            using var _held = MEOSHold.Of(this, zone);

            IntPtr _duration = Marshal.AllocHGlobal(Marshal.SizeOf<Interval>());
            try
            {
                Marshal.StructureToPtr(duration, _duration, false);
                var _answered = Meos.TemporalTimeSplit(this.Ptr, _duration, MEOSConvert.ToTimestampTz(torigin), border_inc, zone?.Ptr ?? IntPtr.Zero);

                var _p0 = MEOSFactory.WrapTemporalArray(_answered.Item1);
                var _p1 = MEOSConvert.ToDateTimeArray(_answered.Item2);
                var _rows = new List<TimeTCBuffer>(_p1.Length);
                for (int _i = 0; _i < _p1.Length; _i++)
                {
                    _rows.Add(new TimeTCBuffer(_p1[_i], (TCBuffer?) _p0[_i]));
                }

                return _rows;
            }
            finally
            {
                Marshal.FreeHGlobal(_duration);
            }
        }

        public Geo? ToGeomeas()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapGeo(Meos.TcbufferToGeomeas(this.Ptr));
        }

        public Temporal? ToTfloat()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.TcbufferToTfloat(this.Ptr));
        }

        public Temporal? ToTgeogpoint()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.TcbufferToTgeogpoint(this.Ptr));
        }

        public Temporal? ToTgeompoint()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.TcbufferToTgeompoint(this.Ptr));
        }

        public Temporal? Translate(double deltax, double deltay)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.TcbufferTranslate(this.Ptr, deltax, deltay));
        }

        public Geo? TraversedArea(bool unary_union)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapGeo(Meos.TcbufferTraversedArea(this.Ptr, unary_union));
        }

        public List<CBufferTsTzSpanSet> Unnest()
        {
            using var _held = MEOSHold.Of(this);

            var _answered = Meos.TcbufferUnnest(this.Ptr);

            var _p0 = MEOSFactory.WrapSpanSetArray(_answered.Item1);
            var _p1 = MEOSFactory.WrapCBufferArray(_answered.Item2);
            var _rows = new List<CBufferTsTzSpanSet>(_p1.Length);
            for (int _i = 0; _i < _p1.Length; _i++)
            {
                _rows.Add(new CBufferTsTzSpanSet(_p1[_i], (TsTzSpanSet?) _p0[_i]));
            }

            return _rows;
        }

        public CBuffer? Value()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapCBuffer(Meos.TcbufferValue(this.Ptr));
        }

        public CBuffer? ValueAtTimestamp(DateTime t, bool strict)
        {
            using var _held = MEOSHold.Of(this);

            IntPtr _value = Marshal.AllocHGlobal(8);
            try
            {
                if (!Meos.TcbufferValueAtTimestamptz(this.Ptr, MEOSConvert.ToTimestampTz(t), strict, _value))
                {
                    return null;
                }

                return MEOSFactory.WrapCBuffer(Marshal.ReadIntPtr(_value));
            }
            finally
            {
                Marshal.FreeHGlobal(_value);
            }
        }

        public CBuffer? ValueN(int n)
        {
            using var _held = MEOSHold.Of(this);

            IntPtr _result = Marshal.AllocHGlobal(8);
            try
            {
                if (!Meos.TcbufferValueN(this.Ptr, n, _result))
                {
                    return null;
                }

                return MEOSFactory.WrapCBuffer(Marshal.ReadIntPtr(_result));
            }
            finally
            {
                Marshal.FreeHGlobal(_result);
            }
        }

        public CBuffer?[] Values()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapCBufferArray(Meos.TcbufferValues(this.Ptr));
        }

        public static Temporal? AppendInstantAgg(TCBuffer[] values, string interp, double maxdist, Interval maxt)
        {
            using var _held = MEOSHold.Of([.. values]);

            IntPtr _maxt = Marshal.AllocHGlobal(Marshal.SizeOf<Interval>());
            try
            {
                Marshal.StructureToPtr(maxt, _maxt, false);
                IntPtr _state = IntPtr.Zero;
                foreach (var _v in values)
                {
                    if (_v is null)
                    {
                        continue;
                    }

                    _state = Meos.TemporalAppTinstTransfn(_state, _v?.Ptr ?? IntPtr.Zero, Meos.InterptypeFromString(interp), maxdist, _maxt);
                }

                return MEOSFactory.WrapTemporal(Meos.TemporalAppendFinalfn(_state));
            }
            finally
            {
                Marshal.FreeHGlobal(_maxt);
            }
        }

        public static Temporal? AppendSequenceAgg(TCBuffer[] values)
        {
            using var _held = MEOSHold.Of([.. values]);

            IntPtr _state = IntPtr.Zero;
            foreach (var _v in values)
            {
                if (_v is null)
                {
                    continue;
                }

                _state = Meos.TemporalAppTseqTransfn(_state, _v?.Ptr ?? IntPtr.Zero);
            }

            return MEOSFactory.WrapTemporal(Meos.TemporalAppendFinalfn(_state));
        }

        public static STBox? Extent(TCBuffer[] values)
        {
            using var _held = MEOSHold.Of([.. values]);

            IntPtr _state = IntPtr.Zero;
            foreach (var _v in values)
            {
                if (_v is null)
                {
                    continue;
                }

                _state = Meos.TspatialExtentTransfn(_state, _v?.Ptr ?? IntPtr.Zero);
            }

            return MEOSFactory.WrapSTBox(_state);
        }

        public static TCBuffer? FromBaseTemp(CBuffer cb, Temporal temp)
        {
            using var _held = MEOSHold.Of(cb, temp);

            return (TCBuffer?) MEOSFactory.WrapTemporal(Meos.TcbufferFromBaseTemp(cb?.Ptr ?? IntPtr.Zero, temp?.Ptr ?? IntPtr.Zero));
        }

        public static Temporal? FromEWKB(byte[] wkb)
            => Temporal.FromBinary(wkb);

        public static TCBuffer? FromEWKT(string str)
            => TCBuffer.FromText(str);

        public static Temporal? FromHexEWKB(string hexwkb)
            => Temporal.FromHexWKB(hexwkb);

        public static TCBuffer? FromMFJSON(string mfjson)
            => (TCBuffer?) MEOSFactory.WrapTemporal(Meos.TcbufferFromMfjson(mfjson));

        public static TCBuffer? FromText(string str)
            => (TCBuffer?) MEOSFactory.WrapTemporal(Meos.TcbufferIn(str));

        public static Temporal? MergeAgg(TCBuffer[] values)
        {
            using var _held = MEOSHold.Of([.. values]);

            IntPtr _state = IntPtr.Zero;
            foreach (var _v in values)
            {
                if (_v is null)
                {
                    continue;
                }

                _state = Meos.TemporalMergeTransfn(_state, _v?.Ptr ?? IntPtr.Zero);
            }

            return MEOSFactory.WrapTemporal(Meos.TemporalTaggFinalfn(_state));
        }

        public static Temporal? TCount(TCBuffer[] values)
        {
            using var _held = MEOSHold.Of([.. values]);

            IntPtr _state = IntPtr.Zero;
            foreach (var _v in values)
            {
                if (_v is null)
                {
                    continue;
                }

                _state = Meos.TemporalTcountTransfn(_state, _v?.Ptr ?? IntPtr.Zero);
            }

            return MEOSFactory.WrapTemporal(Meos.TemporalTaggFinalfn(_state));
        }

        public static TemporalStats? TemporalStats(TCBuffer[] values, int nbins)
        {
            using var _held = MEOSHold.Of([.. values]);

            IntPtr _state = IntPtr.Zero;
            foreach (var _v in values)
            {
                if (_v is null)
                {
                    continue;
                }

                _state = Meos.TemporalStatsTransfn(_state, _v?.Ptr ?? IntPtr.Zero, nbins);
            }

            return MEOSFactory.WrapTemporalStats(Meos.TemporalStatsFinalfn(_state));
        }

        public static NDStats? TspatialStats(TCBuffer[] values, int nbins)
        {
            using var _held = MEOSHold.Of([.. values]);

            IntPtr _state = IntPtr.Zero;
            foreach (var _v in values)
            {
                if (_v is null)
                {
                    continue;
                }

                _state = Meos.TspatialStatsTransfn(_state, _v?.Ptr ?? IntPtr.Zero, nbins);
            }

            return MEOSFactory.WrapNDStats(Meos.TspatialStatsFinalfn(_state));
        }

        public static Temporal? WCount(TCBuffer[] values, Interval interv)
        {
            using var _held = MEOSHold.Of([.. values]);

            IntPtr _interv = Marshal.AllocHGlobal(Marshal.SizeOf<Interval>());
            try
            {
                Marshal.StructureToPtr(interv, _interv, false);
                IntPtr _state = IntPtr.Zero;
                foreach (var _v in values)
                {
                    if (_v is null)
                    {
                        continue;
                    }

                    _state = Meos.TemporalWcountTransfn(_state, _v?.Ptr ?? IntPtr.Zero, _interv);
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
