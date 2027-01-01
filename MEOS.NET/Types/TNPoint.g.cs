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
    /// <summary>The TNPoint class of the MEOS object model.</summary>
    [System.CodeDom.Compiler.GeneratedCode("MEOS.NET.ObjectGen", "0.1.0")]
    public class TNPoint : TSpatial
    {
        /// <summary>The value at <paramref name="ptr"/>, owned by
        /// <paramref name="owner"/>, or by a new owner releasing it with
        /// <c>meos_free</c> where none is given.</summary>
        internal TNPoint(IntPtr ptr, MEOSHandle? owner = null)
            : base(ptr, owner ?? new MEOSHandle(ptr, static p => Meos.MeosFree(p))) { }

        /// <summary>The text MEOS writes this value as.</summary>
        public override string ToString()
            => this.AsText(15);

        public int AEqual(NPoint np)
        {
            using var _held = MEOSHold.Of(this, np);

            return Meos.AlwaysEqTnpointNpoint(this.Ptr, np?.Ptr ?? IntPtr.Zero);
        }

        public int? AEqual(TNPoint temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.AlwaysEqTnpointTnpoint(this.Ptr, temp2?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int ANotEqual(NPoint np)
        {
            using var _held = MEOSHold.Of(this, np);

            return Meos.AlwaysNeTnpointNpoint(this.Ptr, np?.Ptr ?? IntPtr.Zero);
        }

        public int? ANotEqual(TNPoint temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.AlwaysNeTnpointTnpoint(this.Ptr, temp2?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? AOverlaps(STBox bbox)
        {
            using var _held = MEOSHold.Of(this, bbox);

            return Meos.AlwaysOverlapsTnpointStbox(this.Ptr, bbox?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? AOverlaps(TNPoint temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.AlwaysOverlapsTnpointTnpoint(this.Ptr, temp2?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public bool Above(TNPoint temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.AboveTspatialTspatial(this.Ptr, temp2?.Ptr ?? IntPtr.Zero);
        }

        public bool Adjacent(TNPoint temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.AdjacentTspatialTspatial(this.Ptr, temp2?.Ptr ?? IntPtr.Zero);
        }

        public bool After(TNPoint temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.AfterTspatialTspatial(this.Ptr, temp2?.Ptr ?? IntPtr.Zero);
        }

        public int AlwaysEqual(NPoint np)
        {
            using var _held = MEOSHold.Of(this, np);

            return Meos.AlwaysEqTnpointNpoint(this.Ptr, np?.Ptr ?? IntPtr.Zero);
        }

        public int? AlwaysEqual(TNPoint temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.AlwaysEqTnpointTnpoint(this.Ptr, temp2?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int AlwaysNotEqual(NPoint np)
        {
            using var _held = MEOSHold.Of(this, np);

            return Meos.AlwaysNeTnpointNpoint(this.Ptr, np?.Ptr ?? IntPtr.Zero);
        }

        public int? AlwaysNotEqual(TNPoint temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.AlwaysNeTnpointTnpoint(this.Ptr, temp2?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? AlwaysOverlaps(STBox bbox)
        {
            using var _held = MEOSHold.Of(this, bbox);

            return Meos.AlwaysOverlapsTnpointStbox(this.Ptr, bbox?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? AlwaysOverlaps(TNPoint temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.AlwaysOverlapsTnpointTnpoint(this.Ptr, temp2?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public Temporal? AtGeometry(Geo gs)
        {
            using var _held = MEOSHold.Of(this, gs);

            return MEOSFactory.WrapTemporal(Meos.TnpointAtGeom(this.Ptr, gs?.Ptr ?? IntPtr.Zero));
        }

        public Temporal? AtStbox(STBox bbox, bool border_inc)
        {
            using var _held = MEOSHold.Of(this, bbox);

            return MEOSFactory.WrapTemporal(Meos.TnpointAtStbox(this.Ptr, bbox?.Ptr ?? IntPtr.Zero, border_inc));
        }

        public Temporal? AtValue(NPoint np)
        {
            using var _held = MEOSHold.Of(this, np);

            return MEOSFactory.WrapTemporal(Meos.TnpointAtNpoint(this.Ptr, np?.Ptr ?? IntPtr.Zero));
        }

        public new Temporal? AtValues(Set s)
        {
            using var _held = MEOSHold.Of(this, s);

            return MEOSFactory.WrapTemporal(Meos.TnpointAtNpointset(this.Ptr, s?.Ptr ?? IntPtr.Zero));
        }

        public bool Before(TNPoint temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.BeforeTspatialTspatial(this.Ptr, temp2?.Ptr ?? IntPtr.Zero);
        }

        public bool Below(TNPoint temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.BelowTspatialTspatial(this.Ptr, temp2?.Ptr ?? IntPtr.Zero);
        }

        public bool Contained(TNPoint temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.ContainedTspatialTspatial(this.Ptr, temp2?.Ptr ?? IntPtr.Zero);
        }

        public bool ContainedRid(BigIntSet s)
        {
            using var _held = MEOSHold.Of(this, s);

            return Meos.ContainedRidTnpointBigintset(this.Ptr, s?.Ptr ?? IntPtr.Zero);
        }

        public bool ContainedRid(TNPoint temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.ContainedRidTnpointTnpoint(this.Ptr, temp2?.Ptr ?? IntPtr.Zero);
        }

        public bool Contains(TNPoint temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.ContainsTspatialTspatial(this.Ptr, temp2?.Ptr ?? IntPtr.Zero);
        }

        public bool ContainsRid(long rid)
        {
            using var _held = MEOSHold.Of(this);

            return Meos.ContainsRidTnpointBigint(this.Ptr, rid);
        }

        public bool ContainsRid(BigIntSet s)
        {
            using var _held = MEOSHold.Of(this, s);

            return Meos.ContainsRidTnpointBigintset(this.Ptr, s?.Ptr ?? IntPtr.Zero);
        }

        public bool ContainsRid(NPoint np)
        {
            using var _held = MEOSHold.Of(this, np);

            return Meos.ContainsRidTnpointNpoint(this.Ptr, np?.Ptr ?? IntPtr.Zero);
        }

        public bool ContainsRid(TNPoint temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.ContainsRidTnpointTnpoint(this.Ptr, temp2?.Ptr ?? IntPtr.Zero);
        }

        public Temporal? CumulativeLength()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.TnpointCumulativeLength(this.Ptr));
        }

        public int? EDwithin(Geometry gs, double dist, bool spheroid)
        {
            using var _held = MEOSHold.Of(this, gs);

            return Meos.EdwithinTgeoGeo(this.Ptr, gs?.Ptr ?? IntPtr.Zero, dist, spheroid) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? EDwithin(TNPoint temp2, double dist, bool spheroid)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.EdwithinTgeoTgeo(this.Ptr, temp2?.Ptr ?? IntPtr.Zero, dist, spheroid) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int EEqual(NPoint np)
        {
            using var _held = MEOSHold.Of(this, np);

            return Meos.EverEqTnpointNpoint(this.Ptr, np?.Ptr ?? IntPtr.Zero);
        }

        public int? EEqual(TNPoint temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.EverEqTnpointTnpoint(this.Ptr, temp2?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? EIntersects(Geometry gs)
        {
            using var _held = MEOSHold.Of(this, gs);

            return Meos.EintersectsTgeoGeo(this.Ptr, gs?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? EIntersects(TNPoint temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.EintersectsTgeoTgeo(this.Ptr, temp2?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int ENotEqual(NPoint np)
        {
            using var _held = MEOSHold.Of(this, np);

            return Meos.EverNeTnpointNpoint(this.Ptr, np?.Ptr ?? IntPtr.Zero);
        }

        public int? ENotEqual(TNPoint temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.EverNeTnpointTnpoint(this.Ptr, temp2?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? EOverlaps(STBox bbox)
        {
            using var _held = MEOSHold.Of(this, bbox);

            return Meos.EverOverlapsTnpointStbox(this.Ptr, bbox?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? EOverlaps(TNPoint temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.EverOverlapsTnpointTnpoint(this.Ptr, temp2?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public NPoint? EndValue()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapNPoint(Meos.TnpointEndValue(this.Ptr));
        }

        public int? EverDwithin(Geometry gs, double dist, bool spheroid)
        {
            using var _held = MEOSHold.Of(this, gs);

            return Meos.EdwithinTgeoGeo(this.Ptr, gs?.Ptr ?? IntPtr.Zero, dist, spheroid) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? EverDwithin(TNPoint temp2, double dist, bool spheroid)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.EdwithinTgeoTgeo(this.Ptr, temp2?.Ptr ?? IntPtr.Zero, dist, spheroid) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int EverEqual(NPoint np)
        {
            using var _held = MEOSHold.Of(this, np);

            return Meos.EverEqTnpointNpoint(this.Ptr, np?.Ptr ?? IntPtr.Zero);
        }

        public int? EverEqual(TNPoint temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.EverEqTnpointTnpoint(this.Ptr, temp2?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? EverIntersects(Geometry gs)
        {
            using var _held = MEOSHold.Of(this, gs);

            return Meos.EintersectsTgeoGeo(this.Ptr, gs?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? EverIntersects(TNPoint temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.EintersectsTgeoTgeo(this.Ptr, temp2?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int EverNotEqual(NPoint np)
        {
            using var _held = MEOSHold.Of(this, np);

            return Meos.EverNeTnpointNpoint(this.Ptr, np?.Ptr ?? IntPtr.Zero);
        }

        public int? EverNotEqual(TNPoint temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.EverNeTnpointTnpoint(this.Ptr, temp2?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? EverOverlaps(STBox bbox)
        {
            using var _held = MEOSHold.Of(this, bbox);

            return Meos.EverOverlapsTnpointStbox(this.Ptr, bbox?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? EverOverlaps(TNPoint temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.EverOverlapsTnpointTnpoint(this.Ptr, temp2?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public bool Left(TNPoint temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.LeftTspatialTspatial(this.Ptr, temp2?.Ptr ?? IntPtr.Zero);
        }

        public double? Length()
        {
            using var _held = MEOSHold.Of(this);

            return Meos.TnpointLength(this.Ptr) switch { < 0 => (double?) null, var _answered => _answered };
        }

        public Temporal? MinusGeometry(Geo gs)
        {
            using var _held = MEOSHold.Of(this, gs);

            return MEOSFactory.WrapTemporal(Meos.TnpointMinusGeom(this.Ptr, gs?.Ptr ?? IntPtr.Zero));
        }

        public Temporal? MinusStbox(STBox bbox, bool border_inc)
        {
            using var _held = MEOSHold.Of(this, bbox);

            return MEOSFactory.WrapTemporal(Meos.TnpointMinusStbox(this.Ptr, bbox?.Ptr ?? IntPtr.Zero, border_inc));
        }

        public Temporal? MinusValue(NPoint np)
        {
            using var _held = MEOSHold.Of(this, np);

            return MEOSFactory.WrapTemporal(Meos.TnpointMinusNpoint(this.Ptr, np?.Ptr ?? IntPtr.Zero));
        }

        public new Temporal? MinusValues(Set s)
        {
            using var _held = MEOSHold.Of(this, s);

            return MEOSFactory.WrapTemporal(Meos.TnpointMinusNpointset(this.Ptr, s?.Ptr ?? IntPtr.Zero));
        }

        public double? Nad(Geometry gs)
        {
            using var _held = MEOSHold.Of(this, gs);

            return Meos.NadTnpointGeo(this.Ptr, gs?.Ptr ?? IntPtr.Zero) switch { < 0 => (double?) null, var _answered => _answered };
        }

        public double? Nad(NPoint np)
        {
            using var _held = MEOSHold.Of(this, np);

            return Meos.NadTnpointNpoint(this.Ptr, np?.Ptr ?? IntPtr.Zero) switch { < 0 => (double?) null, var _answered => _answered };
        }

        public double? Nad(STBox bbox)
        {
            using var _held = MEOSHold.Of(this, bbox);

            return Meos.NadTnpointStbox(this.Ptr, bbox?.Ptr ?? IntPtr.Zero) switch { < 0 => (double?) null, var _answered => _answered };
        }

        public double? Nad(TNPoint temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.NadTnpointTnpoint(this.Ptr, temp2?.Ptr ?? IntPtr.Zero) switch { < 0 => (double?) null, var _answered => _answered };
        }

        public Temporal? Nai(Geometry gs)
        {
            using var _held = MEOSHold.Of(this, gs);

            return MEOSFactory.WrapTemporal(Meos.NaiTnpointGeo(this.Ptr, gs?.Ptr ?? IntPtr.Zero));
        }

        public Temporal? Nai(NPoint np)
        {
            using var _held = MEOSHold.Of(this, np);

            return MEOSFactory.WrapTemporal(Meos.NaiTnpointNpoint(this.Ptr, np?.Ptr ?? IntPtr.Zero));
        }

        public Temporal? Nai(TNPoint temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return MEOSFactory.WrapTemporal(Meos.NaiTnpointTnpoint(this.Ptr, temp2?.Ptr ?? IntPtr.Zero));
        }

        public bool Overabove(TNPoint temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.OveraboveTspatialTspatial(this.Ptr, temp2?.Ptr ?? IntPtr.Zero);
        }

        public bool Overafter(TNPoint temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.OverafterTspatialTspatial(this.Ptr, temp2?.Ptr ?? IntPtr.Zero);
        }

        public bool Overbefore(TNPoint temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.OverbeforeTspatialTspatial(this.Ptr, temp2?.Ptr ?? IntPtr.Zero);
        }

        public bool Overbelow(TNPoint temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.OverbelowTspatialTspatial(this.Ptr, temp2?.Ptr ?? IntPtr.Zero);
        }

        public bool Overlaps(TNPoint temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.OverlapsTspatialTspatial(this.Ptr, temp2?.Ptr ?? IntPtr.Zero);
        }

        public bool OverlapsRid(BigIntSet s)
        {
            using var _held = MEOSHold.Of(this, s);

            return Meos.OverlapsRidTnpointBigintset(this.Ptr, s?.Ptr ?? IntPtr.Zero);
        }

        public bool OverlapsRid(TNPoint temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.OverlapsRidTnpointTnpoint(this.Ptr, temp2?.Ptr ?? IntPtr.Zero);
        }

        public bool Overleft(TNPoint temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.OverleftTspatialTspatial(this.Ptr, temp2?.Ptr ?? IntPtr.Zero);
        }

        public bool Overright(TNPoint temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.OverrightTspatialTspatial(this.Ptr, temp2?.Ptr ?? IntPtr.Zero);
        }

        public NSegment?[] Positions()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapNSegmentArray(Meos.TnpointPositions(this.Ptr));
        }

        public bool Right(TNPoint temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.RightTspatialTspatial(this.Ptr, temp2?.Ptr ?? IntPtr.Zero);
        }

        public long Route()
        {
            using var _held = MEOSHold.Of(this);

            return Meos.TnpointRoute(this.Ptr);
        }

        public Set? Routes()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapSet(Meos.TnpointRoutes(this.Ptr));
        }

        public bool Same(TNPoint temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.SameTspatialTspatial(this.Ptr, temp2?.Ptr ?? IntPtr.Zero);
        }

        public bool SameRid(long rid)
        {
            using var _held = MEOSHold.Of(this);

            return Meos.SameRidTnpointBigint(this.Ptr, rid);
        }

        public bool SameRid(BigIntSet s)
        {
            using var _held = MEOSHold.Of(this, s);

            return Meos.SameRidTnpointBigintset(this.Ptr, s?.Ptr ?? IntPtr.Zero);
        }

        public bool SameRid(NPoint np)
        {
            using var _held = MEOSHold.Of(this, np);

            return Meos.SameRidTnpointNpoint(this.Ptr, np?.Ptr ?? IntPtr.Zero);
        }

        public bool SameRid(TNPoint temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.SameRidTnpointTnpoint(this.Ptr, temp2?.Ptr ?? IntPtr.Zero);
        }

        public Geo? ShortestLine(Geometry gs)
        {
            using var _held = MEOSHold.Of(this, gs);

            return MEOSFactory.WrapGeo(Meos.ShortestlineTnpointGeo(this.Ptr, gs?.Ptr ?? IntPtr.Zero));
        }

        public Geo? ShortestLine(NPoint np)
        {
            using var _held = MEOSHold.Of(this, np);

            return MEOSFactory.WrapGeo(Meos.ShortestlineTnpointNpoint(this.Ptr, np?.Ptr ?? IntPtr.Zero));
        }

        public Geo? ShortestLine(TNPoint temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return MEOSFactory.WrapGeo(Meos.ShortestlineTnpointTnpoint(this.Ptr, temp2?.Ptr ?? IntPtr.Zero));
        }

        public Temporal? Speed()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.TnpointSpeed(this.Ptr));
        }

        public NPoint? StartValue()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapNPoint(Meos.TnpointStartValue(this.Ptr));
        }

        public Temporal? TDistance(NPoint np)
        {
            using var _held = MEOSHold.Of(this, np);

            return MEOSFactory.WrapTemporal(Meos.TdistanceTnpointNpoint(this.Ptr, np?.Ptr ?? IntPtr.Zero));
        }

        public Temporal? TDistance(Geometry gs)
        {
            using var _held = MEOSHold.Of(this, gs);

            return MEOSFactory.WrapTemporal(Meos.TdistanceTnpointGeo(this.Ptr, gs?.Ptr ?? IntPtr.Zero));
        }

        public Temporal? TDistance(TNPoint temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return MEOSFactory.WrapTemporal(Meos.TdistanceTnpointTnpoint(this.Ptr, temp2?.Ptr ?? IntPtr.Zero));
        }

        public Temporal? TEqual(NPoint np)
        {
            using var _held = MEOSHold.Of(this, np);

            return MEOSFactory.WrapTemporal(Meos.TeqTnpointNpoint(this.Ptr, np?.Ptr ?? IntPtr.Zero));
        }

        public Temporal? TEqual(TNPoint temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return MEOSFactory.WrapTemporal(Meos.TeqTemporalTemporal(this.Ptr, temp2?.Ptr ?? IntPtr.Zero));
        }

        public Temporal? TNotEqual(NPoint np)
        {
            using var _held = MEOSHold.Of(this, np);

            return MEOSFactory.WrapTemporal(Meos.TneTnpointNpoint(this.Ptr, np?.Ptr ?? IntPtr.Zero));
        }

        public Temporal? TNotEqual(TNPoint temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return MEOSFactory.WrapTemporal(Meos.TneTemporalTemporal(this.Ptr, temp2?.Ptr ?? IntPtr.Zero));
        }

        public Temporal? TemporalEqual(NPoint np)
        {
            using var _held = MEOSHold.Of(this, np);

            return MEOSFactory.WrapTemporal(Meos.TeqTnpointNpoint(this.Ptr, np?.Ptr ?? IntPtr.Zero));
        }

        public Temporal? TemporalEqual(TNPoint temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return MEOSFactory.WrapTemporal(Meos.TeqTemporalTemporal(this.Ptr, temp2?.Ptr ?? IntPtr.Zero));
        }

        public Temporal? TemporalNotEqual(NPoint np)
        {
            using var _held = MEOSHold.Of(this, np);

            return MEOSFactory.WrapTemporal(Meos.TneTnpointNpoint(this.Ptr, np?.Ptr ?? IntPtr.Zero));
        }

        public Temporal? TemporalNotEqual(TNPoint temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return MEOSFactory.WrapTemporal(Meos.TneTemporalTemporal(this.Ptr, temp2?.Ptr ?? IntPtr.Zero));
        }

        public List<TimeTNPoint> TimeSplit(Interval duration, DateTime torigin, bool border_inc, Text zone)
        {
            using var _held = MEOSHold.Of(this, zone);

            IntPtr _duration = Marshal.AllocHGlobal(Marshal.SizeOf<Interval>());
            try
            {
                Marshal.StructureToPtr(duration, _duration, false);
                var _answered = Meos.TemporalTimeSplit(this.Ptr, _duration, MEOSConvert.ToTimestampTz(torigin), border_inc, zone?.Ptr ?? IntPtr.Zero);

                var _p0 = MEOSFactory.WrapTemporalArray(_answered.Item1);
                var _p1 = MEOSConvert.ToDateTimeArray(_answered.Item2);
                var _rows = new List<TimeTNPoint>(_p1.Length);
                for (int _i = 0; _i < _p1.Length; _i++)
                {
                    _rows.Add(new TimeTNPoint(_p1[_i], (TNPoint?) _p0[_i]));
                }

                return _rows;
            }
            finally
            {
                Marshal.FreeHGlobal(_duration);
            }
        }

        public Temporal? ToTgeogpoint()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.TnpointToTgeogpoint(this.Ptr));
        }

        public Temporal? ToTgeompoint()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.TnpointToTgeompoint(this.Ptr));
        }

        public Geo? Trajectory()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapGeo(Meos.TnpointTrajectory(this.Ptr));
        }

        public Geo? TwCentroid()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapGeo(Meos.TnpointTwcentroid(this.Ptr));
        }

        public List<NPointTsTzSpanSet> Unnest()
        {
            using var _held = MEOSHold.Of(this);

            var _answered = Meos.TnpointUnnest(this.Ptr);

            var _p0 = MEOSFactory.WrapSpanSetArray(_answered.Item1);
            var _p1 = MEOSFactory.WrapNPointArray(_answered.Item2);
            var _rows = new List<NPointTsTzSpanSet>(_p1.Length);
            for (int _i = 0; _i < _p1.Length; _i++)
            {
                _rows.Add(new NPointTsTzSpanSet(_p1[_i], (TsTzSpanSet?) _p0[_i]));
            }

            return _rows;
        }

        public NPoint? Value()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapNPoint(Meos.TnpointValue(this.Ptr));
        }

        public NPoint? ValueAtTimestamp(DateTime t, bool strict)
        {
            using var _held = MEOSHold.Of(this);

            IntPtr _value = Marshal.AllocHGlobal(8);
            try
            {
                if (!Meos.TnpointValueAtTimestamptz(this.Ptr, MEOSConvert.ToTimestampTz(t), strict, _value))
                {
                    return null;
                }

                return MEOSFactory.WrapNPoint(Marshal.ReadIntPtr(_value));
            }
            finally
            {
                Marshal.FreeHGlobal(_value);
            }
        }

        public NPoint? ValueN(int n)
        {
            using var _held = MEOSHold.Of(this);

            IntPtr _result = Marshal.AllocHGlobal(8);
            try
            {
                if (!Meos.TnpointValueN(this.Ptr, n, _result))
                {
                    return null;
                }

                return MEOSFactory.WrapNPoint(Marshal.ReadIntPtr(_result));
            }
            finally
            {
                Marshal.FreeHGlobal(_result);
            }
        }

        public NPoint?[] Values()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapNPointArray(Meos.TnpointValues(this.Ptr));
        }

        public static Temporal? AppendInstantAgg(TNPoint[] values, string interp, double maxdist, Interval maxt)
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

        public static Temporal? AppendSequenceAgg(TNPoint[] values)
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

        public static STBox? Extent(TNPoint[] values)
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

        public static TNPoint? FromBaseTemp(NPoint np, Temporal temp)
        {
            using var _held = MEOSHold.Of(np, temp);

            return (TNPoint?) MEOSFactory.WrapTemporal(Meos.TnpointFromBaseTemp(np?.Ptr ?? IntPtr.Zero, temp?.Ptr ?? IntPtr.Zero));
        }

        public static Temporal? FromEWKB(byte[] wkb)
            => Temporal.FromBinary(wkb);

        public static TNPoint? FromEWKT(string str)
            => TNPoint.FromText(str);

        public static Temporal? FromHexEWKB(string hexwkb)
            => Temporal.FromHexWKB(hexwkb);

        public static TNPoint? FromMFJSON(string mfjson)
            => (TNPoint?) MEOSFactory.WrapTemporal(Meos.TnpointFromMfjson(mfjson));

        public static TNPoint? FromText(string str)
            => (TNPoint?) MEOSFactory.WrapTemporal(Meos.TnpointIn(str));

        public static Temporal? MergeAgg(TNPoint[] values)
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

        public static Temporal? TCentroid(TNPoint[] values)
        {
            using var _held = MEOSHold.Of([.. values]);

            IntPtr _state = IntPtr.Zero;
            foreach (var _v in values)
            {
                if (_v is null)
                {
                    continue;
                }

                _state = Meos.TnpointTcentroidTransfn(_state, _v?.Ptr ?? IntPtr.Zero);
            }

            return MEOSFactory.WrapTemporal(Meos.TpointTcentroidFinalfn(_state));
        }

        public static Temporal? TCount(TNPoint[] values)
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

        public static TemporalStats? TemporalStats(TNPoint[] values, int nbins)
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

        public static NDStats? TspatialStats(TNPoint[] values, int nbins)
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

        public static Temporal? WCount(TNPoint[] values, Interval interv)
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
