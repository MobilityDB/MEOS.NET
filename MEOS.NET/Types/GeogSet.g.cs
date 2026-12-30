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
    /// <summary>The GeogSet class of the MEOS object model.</summary>
    [System.CodeDom.Compiler.GeneratedCode("MEOS.NET.ObjectGen", "0.1.0")]
    public class GeogSet : GeoSet
    {
        /// <summary>The value at <paramref name="ptr"/>, owned by
        /// <paramref name="owner"/>, or by a new owner releasing it with
        /// <c>meos_free</c> where none is given.</summary>
        internal GeogSet(IntPtr ptr, MEOSHandle? owner = null)
            : base(ptr, owner ?? new MEOSHandle(ptr, static p => Meos.MeosFree(p))) { }

        /// <summary>The text MEOS writes this value as.</summary>
        public override string ToString()
            => this.AsText(15);

        public bool Contained(GeogSet s2)
        {
            using var _held = MEOSHold.Of(this, s2);

            return Meos.ContainedSetSet(this.Ptr, s2?.Ptr ?? IntPtr.Zero);
        }

        public bool Contains(GeogSet s2)
        {
            using var _held = MEOSHold.Of(this, s2);

            return Meos.ContainsSetSet(this.Ptr, s2?.Ptr ?? IntPtr.Zero);
        }

        public bool Contains(Geography gs)
        {
            using var _held = MEOSHold.Of(this, gs);

            return Meos.ContainsSetGeo(this.Ptr, gs?.Ptr ?? IntPtr.Zero);
        }

        public double? Distance(GeogSet s2, bool spheroid)
        {
            using var _held = MEOSHold.Of(this, s2);

            return Meos.DistanceGeosetGeoset(this.Ptr, s2?.Ptr ?? IntPtr.Zero, spheroid) switch { < 0 => (double?) null, var _answered => _answered };
        }

        public double? Distance(Geography gs, bool spheroid)
        {
            using var _held = MEOSHold.Of(this, gs);

            return Meos.DistanceSetGeo(this.Ptr, gs?.Ptr ?? IntPtr.Zero, spheroid) switch { < 0 => (double?) null, var _answered => _answered };
        }

        public Set? Intersection(GeogSet s2)
        {
            using var _held = MEOSHold.Of(this, s2);

            return MEOSFactory.WrapSet(Meos.IntersectionSetSet(this.Ptr, s2?.Ptr ?? IntPtr.Zero));
        }

        public Set? Intersection(Geography gs)
        {
            using var _held = MEOSHold.Of(this, gs);

            return MEOSFactory.WrapSet(Meos.IntersectionSetGeo(this.Ptr, gs?.Ptr ?? IntPtr.Zero));
        }

        public Set? Minus(GeogSet s2)
        {
            using var _held = MEOSHold.Of(this, s2);

            return MEOSFactory.WrapSet(Meos.MinusSetSet(this.Ptr, s2?.Ptr ?? IntPtr.Zero));
        }

        public Set? Minus(Geography gs)
        {
            using var _held = MEOSHold.Of(this, gs);

            return MEOSFactory.WrapSet(Meos.MinusSetGeo(this.Ptr, gs?.Ptr ?? IntPtr.Zero));
        }

        public bool Overlaps(GeogSet s2)
        {
            using var _held = MEOSHold.Of(this, s2);

            return Meos.OverlapsSetSet(this.Ptr, s2?.Ptr ?? IntPtr.Zero);
        }

        public Set? ToGeomset()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapSet(Meos.GeogsetToGeomset(this.Ptr));
        }

        public Set? Union(GeogSet s2)
        {
            using var _held = MEOSHold.Of(this, s2);

            return MEOSFactory.WrapSet(Meos.UnionSetSet(this.Ptr, s2?.Ptr ?? IntPtr.Zero));
        }

        public Set? Union(Geography gs)
        {
            using var _held = MEOSHold.Of(this, gs);

            return MEOSFactory.WrapSet(Meos.UnionSetGeo(this.Ptr, gs?.Ptr ?? IntPtr.Zero));
        }

        public static Set? FromEWKB(byte[] wkb)
            => Set.FromBinary(wkb);

        public static GeogSet? FromEWKT(string str)
            => GeogSet.FromText(str);

        public static Set? FromHexEWKB(string hexwkb)
            => Set.FromHexWKB(hexwkb);

        public static GeogSet? FromText(string str)
            => (GeogSet?) MEOSFactory.WrapSet(Meos.GeogsetIn(str));

    }
}
