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
    /// <summary>Space x time box (bbox of TSpatial).</summary>
    [System.CodeDom.Compiler.GeneratedCode("MEOS.NET.ObjectGen", "0.1.0")]
    public class STBox : Box
    {
        /// <summary>The value at <paramref name="ptr"/>, owned by
        /// <paramref name="owner"/>, or by a new owner releasing it with
        /// <c>meos_free</c> where none is given.</summary>
        internal STBox(IntPtr ptr, MEOSHandle? owner = null)
            : base(ptr, owner ?? new MEOSHandle(ptr, static p => Meos.MeosFree(p))) { }

        /// <summary>The text MEOS writes this value as.</summary>
        public override string ToString()
            => this.AsText(15);

        public int? AOverlaps(TGeo temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AlwaysOverlapsStboxTgeo(this.Ptr, temp?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? AOverlaps(TCBuffer temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AlwaysOverlapsStboxTcbuffer(this.Ptr, temp?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? AOverlaps(TCellIndex temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AlwaysOverlapsStboxTcellindex(this.Ptr, temp?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? AOverlaps(TNPoint temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AlwaysOverlapsStboxTnpoint(this.Ptr, temp?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? AOverlaps(TPose temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AlwaysOverlapsStboxTpose(this.Ptr, temp?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? AOverlaps(TPoseChain temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AlwaysOverlapsStboxTposechain(this.Ptr, temp?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? AOverlaps(TRGeometry temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AlwaysOverlapsStboxTrgeometry(this.Ptr, temp?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? AOverlaps(TGeogPoint temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AlwaysOverlapsStboxTgeo(this.Ptr, temp?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? AOverlaps(TGeography temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AlwaysOverlapsStboxTgeo(this.Ptr, temp?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? AOverlaps(TGeomPoint temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AlwaysOverlapsStboxTgeo(this.Ptr, temp?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? AOverlaps(TGeometry temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AlwaysOverlapsStboxTgeo(this.Ptr, temp?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? AOverlaps(TH3Index temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AlwaysOverlapsStboxTcellindex(this.Ptr, temp?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? AOverlaps(TQuadbin temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AlwaysOverlapsStboxTcellindex(this.Ptr, temp?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? AOverlaps(TS2Cell temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AlwaysOverlapsStboxTcellindex(this.Ptr, temp?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public bool Above(STBox box2)
        {
            using var _held = MEOSHold.Of(this, box2);

            return Meos.AboveStboxStbox(this.Ptr, box2?.Ptr ?? IntPtr.Zero);
        }

        public bool Above(TSpatial temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AboveStboxTspatial(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Above(TCBuffer temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AboveStboxTspatial(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Above(TGeogPoint temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AboveStboxTspatial(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Above(TGeography temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AboveStboxTspatial(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Above(TGeomPoint temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AboveStboxTspatial(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Above(TGeometry temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AboveStboxTspatial(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Above(TH3Index temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AboveStboxTspatial(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Above(TNPoint temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AboveStboxTspatial(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Above(TPose temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AboveStboxTspatial(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Above(TPoseChain temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AboveStboxTspatial(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Above(TQuadbin temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AboveStboxTspatial(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Above(TRGeometry temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AboveStboxTspatial(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Above(TS2Cell temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AboveStboxTspatial(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Adjacent(STBox box2)
        {
            using var _held = MEOSHold.Of(this, box2);

            return Meos.AdjacentStboxStbox(this.Ptr, box2?.Ptr ?? IntPtr.Zero);
        }

        public bool Adjacent(TsTzSpan s)
        {
            using var _held = MEOSHold.Of(this, s);

            return Meos.AdjacentStboxTstzspan(this.Ptr, s?.Ptr ?? IntPtr.Zero);
        }

        public bool Adjacent(TsTzSpanSet ss)
        {
            using var _held = MEOSHold.Of(this, ss);

            return Meos.AdjacentStboxTstzspanset(this.Ptr, ss?.Ptr ?? IntPtr.Zero);
        }

        public bool Adjacent(TSpatial temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AdjacentStboxTspatial(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Adjacent(TCBuffer temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AdjacentStboxTspatial(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Adjacent(TGeogPoint temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AdjacentStboxTspatial(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Adjacent(TGeography temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AdjacentStboxTspatial(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Adjacent(TGeomPoint temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AdjacentStboxTspatial(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Adjacent(TGeometry temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AdjacentStboxTspatial(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Adjacent(TH3Index temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AdjacentStboxTspatial(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Adjacent(TNPoint temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AdjacentStboxTspatial(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Adjacent(TPose temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AdjacentStboxTspatial(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Adjacent(TPoseChain temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AdjacentStboxTspatial(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Adjacent(TQuadbin temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AdjacentStboxTspatial(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Adjacent(TRGeometry temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AdjacentStboxTspatial(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Adjacent(TS2Cell temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AdjacentStboxTspatial(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool After(STBox box2)
        {
            using var _held = MEOSHold.Of(this, box2);

            return Meos.AfterStboxStbox(this.Ptr, box2?.Ptr ?? IntPtr.Zero);
        }

        public bool After(TsTzSpan s)
        {
            using var _held = MEOSHold.Of(this, s);

            return Meos.AfterStboxTstzspan(this.Ptr, s?.Ptr ?? IntPtr.Zero);
        }

        public bool After(TsTzSpanSet ss)
        {
            using var _held = MEOSHold.Of(this, ss);

            return Meos.AfterStboxTstzspanset(this.Ptr, ss?.Ptr ?? IntPtr.Zero);
        }

        public bool After(TSpatial temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AfterStboxTspatial(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool After(TCBuffer temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AfterStboxTspatial(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool After(TGeogPoint temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AfterStboxTspatial(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool After(TGeography temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AfterStboxTspatial(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool After(TGeomPoint temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AfterStboxTspatial(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool After(TGeometry temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AfterStboxTspatial(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool After(TH3Index temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AfterStboxTspatial(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool After(TNPoint temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AfterStboxTspatial(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool After(TPose temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AfterStboxTspatial(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool After(TPoseChain temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AfterStboxTspatial(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool After(TQuadbin temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AfterStboxTspatial(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool After(TRGeometry temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AfterStboxTspatial(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool After(TS2Cell temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AfterStboxTspatial(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public int? AlwaysOverlaps(TGeo temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AlwaysOverlapsStboxTgeo(this.Ptr, temp?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? AlwaysOverlaps(TCBuffer temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AlwaysOverlapsStboxTcbuffer(this.Ptr, temp?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? AlwaysOverlaps(TCellIndex temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AlwaysOverlapsStboxTcellindex(this.Ptr, temp?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? AlwaysOverlaps(TNPoint temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AlwaysOverlapsStboxTnpoint(this.Ptr, temp?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? AlwaysOverlaps(TPose temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AlwaysOverlapsStboxTpose(this.Ptr, temp?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? AlwaysOverlaps(TPoseChain temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AlwaysOverlapsStboxTposechain(this.Ptr, temp?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? AlwaysOverlaps(TRGeometry temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AlwaysOverlapsStboxTrgeometry(this.Ptr, temp?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? AlwaysOverlaps(TGeogPoint temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AlwaysOverlapsStboxTgeo(this.Ptr, temp?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? AlwaysOverlaps(TGeography temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AlwaysOverlapsStboxTgeo(this.Ptr, temp?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? AlwaysOverlaps(TGeomPoint temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AlwaysOverlapsStboxTgeo(this.Ptr, temp?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? AlwaysOverlaps(TGeometry temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AlwaysOverlapsStboxTgeo(this.Ptr, temp?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? AlwaysOverlaps(TH3Index temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AlwaysOverlapsStboxTcellindex(this.Ptr, temp?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? AlwaysOverlaps(TQuadbin temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AlwaysOverlapsStboxTcellindex(this.Ptr, temp?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? AlwaysOverlaps(TS2Cell temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AlwaysOverlapsStboxTcellindex(this.Ptr, temp?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public double? Area(bool spheroid)
        {
            using var _held = MEOSHold.Of(this);

            return Meos.StboxArea(this.Ptr, spheroid) switch { < 0 => (double?) null, var _answered => _answered };
        }

        public byte[]? AsBinary(byte variant)
        {
            using var _held = MEOSHold.Of(this);

            IntPtr _size_out = Marshal.AllocHGlobal(sizeof(long));
            try
            {
                IntPtr _bytes = Meos.StboxAsWkb(this.Ptr, variant, _size_out);
                if (_bytes == IntPtr.Zero)
                {
                    return null;
                }

                try
                {
                    byte[] _wkb = new byte[Marshal.ReadInt64(_size_out)];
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
                Marshal.FreeHGlobal(_size_out);
            }
        }

        public byte[]? AsEWKB(byte variant)
        {
            using var _held = MEOSHold.Of(this);

            IntPtr _size_out = Marshal.AllocHGlobal(sizeof(long));
            try
            {
                IntPtr _bytes = Meos.StboxAsEwkb(this.Ptr, variant, _size_out);
                if (_bytes == IntPtr.Zero)
                {
                    return null;
                }

                try
                {
                    byte[] _wkb = new byte[Marshal.ReadInt64(_size_out)];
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
                Marshal.FreeHGlobal(_size_out);
            }
        }

        public string AsEWKT(int maxdd)
        {
            using var _held = MEOSHold.Of(this);

            return Meos.StboxOut(this.Ptr, maxdd);
        }

        public string AsHexEWKB(byte variant)
        {
            using var _held = MEOSHold.Of(this);

            return Meos.StboxAsHexewkb(this.Ptr, variant);
        }

        public string AsHexWKB(byte variant)
        {
            using var _held = MEOSHold.Of(this);

            return Meos.StboxAsHexwkb(this.Ptr, variant);
        }

        public string AsText(int maxdd)
        {
            using var _held = MEOSHold.Of(this);

            return Meos.StboxAsText(this.Ptr, maxdd);
        }

        public bool Back(STBox box2)
        {
            using var _held = MEOSHold.Of(this, box2);

            return Meos.BackStboxStbox(this.Ptr, box2?.Ptr ?? IntPtr.Zero);
        }

        public bool Back(TSpatial temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.BackStboxTspatial(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Back(TGeomPoint temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.BackStboxTspatial(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Back(TGeometry temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.BackStboxTspatial(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Back(TPose temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.BackStboxTspatial(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Back(TPoseChain temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.BackStboxTspatial(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Back(TRGeometry temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.BackStboxTspatial(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Before(STBox box2)
        {
            using var _held = MEOSHold.Of(this, box2);

            return Meos.BeforeStboxStbox(this.Ptr, box2?.Ptr ?? IntPtr.Zero);
        }

        public bool Before(TsTzSpan s)
        {
            using var _held = MEOSHold.Of(this, s);

            return Meos.BeforeStboxTstzspan(this.Ptr, s?.Ptr ?? IntPtr.Zero);
        }

        public bool Before(TsTzSpanSet ss)
        {
            using var _held = MEOSHold.Of(this, ss);

            return Meos.BeforeStboxTstzspanset(this.Ptr, ss?.Ptr ?? IntPtr.Zero);
        }

        public bool Before(TSpatial temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.BeforeStboxTspatial(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Before(TCBuffer temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.BeforeStboxTspatial(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Before(TGeogPoint temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.BeforeStboxTspatial(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Before(TGeography temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.BeforeStboxTspatial(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Before(TGeomPoint temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.BeforeStboxTspatial(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Before(TGeometry temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.BeforeStboxTspatial(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Before(TH3Index temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.BeforeStboxTspatial(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Before(TNPoint temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.BeforeStboxTspatial(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Before(TPose temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.BeforeStboxTspatial(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Before(TPoseChain temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.BeforeStboxTspatial(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Before(TQuadbin temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.BeforeStboxTspatial(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Before(TRGeometry temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.BeforeStboxTspatial(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Before(TS2Cell temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.BeforeStboxTspatial(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Below(STBox box2)
        {
            using var _held = MEOSHold.Of(this, box2);

            return Meos.BelowStboxStbox(this.Ptr, box2?.Ptr ?? IntPtr.Zero);
        }

        public bool Below(TSpatial temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.BelowStboxTspatial(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Below(TCBuffer temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.BelowStboxTspatial(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Below(TGeogPoint temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.BelowStboxTspatial(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Below(TGeography temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.BelowStboxTspatial(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Below(TGeomPoint temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.BelowStboxTspatial(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Below(TGeometry temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.BelowStboxTspatial(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Below(TH3Index temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.BelowStboxTspatial(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Below(TNPoint temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.BelowStboxTspatial(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Below(TPose temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.BelowStboxTspatial(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Below(TPoseChain temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.BelowStboxTspatial(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Below(TQuadbin temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.BelowStboxTspatial(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Below(TRGeometry temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.BelowStboxTspatial(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Below(TS2Cell temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.BelowStboxTspatial(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public int Cmp(STBox box2)
        {
            using var _held = MEOSHold.Of(this, box2);

            return Meos.StboxCmp(this.Ptr, box2?.Ptr ?? IntPtr.Zero);
        }

        public bool Contained(STBox box2)
        {
            using var _held = MEOSHold.Of(this, box2);

            return Meos.ContainedStboxStbox(this.Ptr, box2?.Ptr ?? IntPtr.Zero);
        }

        public bool Contained(TsTzSpan s)
        {
            using var _held = MEOSHold.Of(this, s);

            return Meos.ContainedStboxTstzspan(this.Ptr, s?.Ptr ?? IntPtr.Zero);
        }

        public bool Contained(TsTzSpanSet ss)
        {
            using var _held = MEOSHold.Of(this, ss);

            return Meos.ContainedStboxTstzspanset(this.Ptr, ss?.Ptr ?? IntPtr.Zero);
        }

        public bool Contained(TSpatial temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.ContainedStboxTspatial(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Contained(TCBuffer temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.ContainedStboxTspatial(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Contained(TGeogPoint temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.ContainedStboxTspatial(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Contained(TGeography temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.ContainedStboxTspatial(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Contained(TGeomPoint temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.ContainedStboxTspatial(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Contained(TGeometry temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.ContainedStboxTspatial(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Contained(TH3Index temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.ContainedStboxTspatial(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Contained(TNPoint temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.ContainedStboxTspatial(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Contained(TPose temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.ContainedStboxTspatial(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Contained(TPoseChain temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.ContainedStboxTspatial(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Contained(TQuadbin temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.ContainedStboxTspatial(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Contained(TRGeometry temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.ContainedStboxTspatial(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Contained(TS2Cell temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.ContainedStboxTspatial(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Contains(STBox box2)
        {
            using var _held = MEOSHold.Of(this, box2);

            return Meos.ContainsStboxStbox(this.Ptr, box2?.Ptr ?? IntPtr.Zero);
        }

        public bool Contains(TsTzSpan s)
        {
            using var _held = MEOSHold.Of(this, s);

            return Meos.ContainsStboxTstzspan(this.Ptr, s?.Ptr ?? IntPtr.Zero);
        }

        public bool Contains(TsTzSpanSet ss)
        {
            using var _held = MEOSHold.Of(this, ss);

            return Meos.ContainsStboxTstzspanset(this.Ptr, ss?.Ptr ?? IntPtr.Zero);
        }

        public bool Contains(TSpatial temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.ContainsStboxTspatial(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Contains(TCBuffer temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.ContainsStboxTspatial(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Contains(TGeogPoint temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.ContainsStboxTspatial(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Contains(TGeography temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.ContainsStboxTspatial(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Contains(TGeomPoint temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.ContainsStboxTspatial(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Contains(TGeometry temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.ContainsStboxTspatial(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Contains(TH3Index temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.ContainsStboxTspatial(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Contains(TNPoint temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.ContainsStboxTspatial(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Contains(TPose temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.ContainsStboxTspatial(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Contains(TPoseChain temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.ContainsStboxTspatial(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Contains(TQuadbin temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.ContainsStboxTspatial(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Contains(TRGeometry temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.ContainsStboxTspatial(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Contains(TS2Cell temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.ContainsStboxTspatial(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public STBox? Copy()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapSTBox(Meos.StboxCopy(this.Ptr));
        }

        public int? EOverlaps(TGeo temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.EverOverlapsStboxTgeo(this.Ptr, temp?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? EOverlaps(TCBuffer temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.EverOverlapsStboxTcbuffer(this.Ptr, temp?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? EOverlaps(TCellIndex temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.EverOverlapsStboxTcellindex(this.Ptr, temp?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? EOverlaps(TNPoint temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.EverOverlapsStboxTnpoint(this.Ptr, temp?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? EOverlaps(TPose temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.EverOverlapsStboxTpose(this.Ptr, temp?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? EOverlaps(TPoseChain temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.EverOverlapsStboxTposechain(this.Ptr, temp?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? EOverlaps(TRGeometry temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.EverOverlapsStboxTrgeometry(this.Ptr, temp?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? EOverlaps(TGeogPoint temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.EverOverlapsStboxTgeo(this.Ptr, temp?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? EOverlaps(TGeography temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.EverOverlapsStboxTgeo(this.Ptr, temp?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? EOverlaps(TGeomPoint temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.EverOverlapsStboxTgeo(this.Ptr, temp?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? EOverlaps(TGeometry temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.EverOverlapsStboxTgeo(this.Ptr, temp?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? EOverlaps(TH3Index temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.EverOverlapsStboxTcellindex(this.Ptr, temp?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? EOverlaps(TQuadbin temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.EverOverlapsStboxTcellindex(this.Ptr, temp?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? EOverlaps(TS2Cell temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.EverOverlapsStboxTcellindex(this.Ptr, temp?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public bool Eq(STBox box2)
        {
            using var _held = MEOSHold.Of(this, box2);

            return Meos.StboxEq(this.Ptr, box2?.Ptr ?? IntPtr.Zero);
        }

        public int? EverOverlaps(TGeo temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.EverOverlapsStboxTgeo(this.Ptr, temp?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? EverOverlaps(TCBuffer temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.EverOverlapsStboxTcbuffer(this.Ptr, temp?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? EverOverlaps(TCellIndex temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.EverOverlapsStboxTcellindex(this.Ptr, temp?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? EverOverlaps(TNPoint temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.EverOverlapsStboxTnpoint(this.Ptr, temp?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? EverOverlaps(TPose temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.EverOverlapsStboxTpose(this.Ptr, temp?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? EverOverlaps(TPoseChain temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.EverOverlapsStboxTposechain(this.Ptr, temp?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? EverOverlaps(TRGeometry temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.EverOverlapsStboxTrgeometry(this.Ptr, temp?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? EverOverlaps(TGeogPoint temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.EverOverlapsStboxTgeo(this.Ptr, temp?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? EverOverlaps(TGeography temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.EverOverlapsStboxTgeo(this.Ptr, temp?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? EverOverlaps(TGeomPoint temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.EverOverlapsStboxTgeo(this.Ptr, temp?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? EverOverlaps(TGeometry temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.EverOverlapsStboxTgeo(this.Ptr, temp?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? EverOverlaps(TH3Index temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.EverOverlapsStboxTcellindex(this.Ptr, temp?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? EverOverlaps(TQuadbin temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.EverOverlapsStboxTcellindex(this.Ptr, temp?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? EverOverlaps(TS2Cell temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.EverOverlapsStboxTcellindex(this.Ptr, temp?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public STBox? ExpandSpace(double d)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapSTBox(Meos.StboxExpandSpace(this.Ptr, d));
        }

        public STBox? ExpandTime(Interval interv)
        {
            using var _held = MEOSHold.Of(this);

            IntPtr _interv = Marshal.AllocHGlobal(Marshal.SizeOf<Interval>());
            try
            {
                Marshal.StructureToPtr(interv, _interv, false);
                return MEOSFactory.WrapSTBox(Meos.StboxExpandTime(this.Ptr, _interv));
            }
            finally
            {
                Marshal.FreeHGlobal(_interv);
            }
        }

        public bool Front(STBox box2)
        {
            using var _held = MEOSHold.Of(this, box2);

            return Meos.FrontStboxStbox(this.Ptr, box2?.Ptr ?? IntPtr.Zero);
        }

        public bool Front(TSpatial temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.FrontStboxTspatial(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Front(TGeomPoint temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.FrontStboxTspatial(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Front(TGeometry temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.FrontStboxTspatial(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Front(TPose temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.FrontStboxTspatial(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Front(TPoseChain temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.FrontStboxTspatial(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Front(TRGeometry temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.FrontStboxTspatial(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Ge(STBox box2)
        {
            using var _held = MEOSHold.Of(this, box2);

            return Meos.StboxGe(this.Ptr, box2?.Ptr ?? IntPtr.Zero);
        }

        public STBox? GetSpace()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapSTBox(Meos.StboxGetSpace(this.Ptr));
        }

        public bool Gt(STBox box2)
        {
            using var _held = MEOSHold.Of(this, box2);

            return Meos.StboxGt(this.Ptr, box2?.Ptr ?? IntPtr.Zero);
        }

        public bool HasT()
        {
            using var _held = MEOSHold.Of(this);

            return Meos.StboxHast(this.Ptr);
        }

        public bool HasX()
        {
            using var _held = MEOSHold.Of(this);

            return Meos.StboxHasx(this.Ptr);
        }

        public bool HasZ()
        {
            using var _held = MEOSHold.Of(this);

            return Meos.StboxHasz(this.Ptr);
        }

        public uint Hash()
        {
            using var _held = MEOSHold.Of(this);

            return Meos.StboxHash(this.Ptr);
        }

        public ulong HashExtended(ulong seed)
        {
            using var _held = MEOSHold.Of(this);

            return Meos.StboxHashExtended(this.Ptr, seed);
        }

        public STBox? Intersection(STBox box2)
        {
            using var _held = MEOSHold.Of(this, box2);

            return MEOSFactory.WrapSTBox(Meos.IntersectionStboxStbox(this.Ptr, box2?.Ptr ?? IntPtr.Zero));
        }

        public bool IsGeodetic()
        {
            using var _held = MEOSHold.Of(this);

            return Meos.StboxIsgeodetic(this.Ptr);
        }

        public bool Le(STBox box2)
        {
            using var _held = MEOSHold.Of(this, box2);

            return Meos.StboxLe(this.Ptr, box2?.Ptr ?? IntPtr.Zero);
        }

        public bool Left(STBox box2)
        {
            using var _held = MEOSHold.Of(this, box2);

            return Meos.LeftStboxStbox(this.Ptr, box2?.Ptr ?? IntPtr.Zero);
        }

        public bool Left(TSpatial temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.LeftStboxTspatial(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Left(TCBuffer temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.LeftStboxTspatial(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Left(TGeomPoint temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.LeftStboxTspatial(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Left(TGeometry temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.LeftStboxTspatial(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Left(TNPoint temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.LeftStboxTspatial(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Left(TPose temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.LeftStboxTspatial(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Left(TPoseChain temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.LeftStboxTspatial(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Left(TQuadbin temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.LeftStboxTspatial(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Left(TRGeometry temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.LeftStboxTspatial(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Lt(STBox box2)
        {
            using var _held = MEOSHold.Of(this, box2);

            return Meos.StboxLt(this.Ptr, box2?.Ptr ?? IntPtr.Zero);
        }

        public double? Nad(Geo gs, bool spheroid)
        {
            using var _held = MEOSHold.Of(this, gs);

            return Meos.NadStboxGeo(this.Ptr, gs?.Ptr ?? IntPtr.Zero, spheroid) switch { < 0 => (double?) null, var _answered => _answered };
        }

        public double? Nad(STBox box2, bool spheroid)
        {
            using var _held = MEOSHold.Of(this, box2);

            return Meos.NadStboxStbox(this.Ptr, box2?.Ptr ?? IntPtr.Zero, spheroid) switch { < 0 => (double?) null, var _answered => _answered };
        }

        public double Nad(TRGeometry temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.NadStboxTrgeometry(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public double? Nad(Geography gs, bool spheroid)
        {
            using var _held = MEOSHold.Of(this, gs);

            return Meos.NadStboxGeo(this.Ptr, gs?.Ptr ?? IntPtr.Zero, spheroid) switch { < 0 => (double?) null, var _answered => _answered };
        }

        public double? Nad(Geometry gs, bool spheroid)
        {
            using var _held = MEOSHold.Of(this, gs);

            return Meos.NadStboxGeo(this.Ptr, gs?.Ptr ?? IntPtr.Zero, spheroid) switch { < 0 => (double?) null, var _answered => _answered };
        }

        public bool Ne(STBox box2)
        {
            using var _held = MEOSHold.Of(this, box2);

            return Meos.StboxNe(this.Ptr, box2?.Ptr ?? IntPtr.Zero);
        }

        public bool Overabove(STBox box2)
        {
            using var _held = MEOSHold.Of(this, box2);

            return Meos.OveraboveStboxStbox(this.Ptr, box2?.Ptr ?? IntPtr.Zero);
        }

        public bool Overabove(TSpatial temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.OveraboveStboxTspatial(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Overabove(TCBuffer temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.OveraboveStboxTspatial(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Overabove(TGeogPoint temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.OveraboveStboxTspatial(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Overabove(TGeography temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.OveraboveStboxTspatial(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Overabove(TGeomPoint temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.OveraboveStboxTspatial(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Overabove(TGeometry temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.OveraboveStboxTspatial(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Overabove(TH3Index temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.OveraboveStboxTspatial(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Overabove(TNPoint temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.OveraboveStboxTspatial(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Overabove(TPose temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.OveraboveStboxTspatial(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Overabove(TPoseChain temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.OveraboveStboxTspatial(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Overabove(TQuadbin temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.OveraboveStboxTspatial(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Overabove(TRGeometry temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.OveraboveStboxTspatial(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Overabove(TS2Cell temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.OveraboveStboxTspatial(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Overafter(STBox box2)
        {
            using var _held = MEOSHold.Of(this, box2);

            return Meos.OverafterStboxStbox(this.Ptr, box2?.Ptr ?? IntPtr.Zero);
        }

        public bool Overafter(TsTzSpan s)
        {
            using var _held = MEOSHold.Of(this, s);

            return Meos.OverafterStboxTstzspan(this.Ptr, s?.Ptr ?? IntPtr.Zero);
        }

        public bool Overafter(TsTzSpanSet ss)
        {
            using var _held = MEOSHold.Of(this, ss);

            return Meos.OverafterStboxTstzspanset(this.Ptr, ss?.Ptr ?? IntPtr.Zero);
        }

        public bool Overafter(TSpatial temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.OverafterStboxTspatial(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Overafter(TCBuffer temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.OverafterStboxTspatial(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Overafter(TGeogPoint temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.OverafterStboxTspatial(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Overafter(TGeography temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.OverafterStboxTspatial(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Overafter(TGeomPoint temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.OverafterStboxTspatial(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Overafter(TGeometry temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.OverafterStboxTspatial(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Overafter(TH3Index temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.OverafterStboxTspatial(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Overafter(TNPoint temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.OverafterStboxTspatial(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Overafter(TPose temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.OverafterStboxTspatial(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Overafter(TPoseChain temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.OverafterStboxTspatial(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Overafter(TQuadbin temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.OverafterStboxTspatial(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Overafter(TRGeometry temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.OverafterStboxTspatial(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Overafter(TS2Cell temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.OverafterStboxTspatial(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Overback(STBox box2)
        {
            using var _held = MEOSHold.Of(this, box2);

            return Meos.OverbackStboxStbox(this.Ptr, box2?.Ptr ?? IntPtr.Zero);
        }

        public bool Overback(TSpatial temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.OverbackStboxTspatial(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Overback(TGeomPoint temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.OverbackStboxTspatial(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Overback(TGeometry temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.OverbackStboxTspatial(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Overback(TPose temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.OverbackStboxTspatial(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Overback(TPoseChain temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.OverbackStboxTspatial(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Overback(TRGeometry temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.OverbackStboxTspatial(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Overbefore(STBox box2)
        {
            using var _held = MEOSHold.Of(this, box2);

            return Meos.OverbeforeStboxStbox(this.Ptr, box2?.Ptr ?? IntPtr.Zero);
        }

        public bool Overbefore(TsTzSpan s)
        {
            using var _held = MEOSHold.Of(this, s);

            return Meos.OverbeforeStboxTstzspan(this.Ptr, s?.Ptr ?? IntPtr.Zero);
        }

        public bool Overbefore(TsTzSpanSet ss)
        {
            using var _held = MEOSHold.Of(this, ss);

            return Meos.OverbeforeStboxTstzspanset(this.Ptr, ss?.Ptr ?? IntPtr.Zero);
        }

        public bool Overbefore(TSpatial temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.OverbeforeStboxTspatial(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Overbefore(TCBuffer temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.OverbeforeStboxTspatial(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Overbefore(TGeogPoint temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.OverbeforeStboxTspatial(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Overbefore(TGeography temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.OverbeforeStboxTspatial(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Overbefore(TGeomPoint temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.OverbeforeStboxTspatial(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Overbefore(TGeometry temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.OverbeforeStboxTspatial(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Overbefore(TH3Index temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.OverbeforeStboxTspatial(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Overbefore(TNPoint temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.OverbeforeStboxTspatial(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Overbefore(TPose temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.OverbeforeStboxTspatial(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Overbefore(TPoseChain temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.OverbeforeStboxTspatial(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Overbefore(TQuadbin temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.OverbeforeStboxTspatial(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Overbefore(TRGeometry temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.OverbeforeStboxTspatial(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Overbefore(TS2Cell temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.OverbeforeStboxTspatial(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Overbelow(STBox box2)
        {
            using var _held = MEOSHold.Of(this, box2);

            return Meos.OverbelowStboxStbox(this.Ptr, box2?.Ptr ?? IntPtr.Zero);
        }

        public bool Overbelow(TSpatial temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.OverbelowStboxTspatial(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Overbelow(TCBuffer temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.OverbelowStboxTspatial(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Overbelow(TGeogPoint temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.OverbelowStboxTspatial(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Overbelow(TGeography temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.OverbelowStboxTspatial(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Overbelow(TGeomPoint temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.OverbelowStboxTspatial(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Overbelow(TGeometry temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.OverbelowStboxTspatial(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Overbelow(TH3Index temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.OverbelowStboxTspatial(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Overbelow(TNPoint temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.OverbelowStboxTspatial(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Overbelow(TPose temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.OverbelowStboxTspatial(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Overbelow(TPoseChain temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.OverbelowStboxTspatial(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Overbelow(TQuadbin temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.OverbelowStboxTspatial(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Overbelow(TRGeometry temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.OverbelowStboxTspatial(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Overbelow(TS2Cell temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.OverbelowStboxTspatial(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Overfront(STBox box2)
        {
            using var _held = MEOSHold.Of(this, box2);

            return Meos.OverfrontStboxStbox(this.Ptr, box2?.Ptr ?? IntPtr.Zero);
        }

        public bool Overfront(TSpatial temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.OverfrontStboxTspatial(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Overfront(TGeomPoint temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.OverfrontStboxTspatial(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Overfront(TGeometry temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.OverfrontStboxTspatial(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Overfront(TPose temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.OverfrontStboxTspatial(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Overfront(TPoseChain temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.OverfrontStboxTspatial(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Overfront(TRGeometry temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.OverfrontStboxTspatial(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Overlaps(STBox box2)
        {
            using var _held = MEOSHold.Of(this, box2);

            return Meos.OverlapsStboxStbox(this.Ptr, box2?.Ptr ?? IntPtr.Zero);
        }

        public bool Overlaps(TsTzSpan s)
        {
            using var _held = MEOSHold.Of(this, s);

            return Meos.OverlapsStboxTstzspan(this.Ptr, s?.Ptr ?? IntPtr.Zero);
        }

        public bool Overlaps(TsTzSpanSet ss)
        {
            using var _held = MEOSHold.Of(this, ss);

            return Meos.OverlapsStboxTstzspanset(this.Ptr, ss?.Ptr ?? IntPtr.Zero);
        }

        public bool Overlaps(TSpatial temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.OverlapsStboxTspatial(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Overlaps(TCBuffer temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.OverlapsStboxTspatial(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Overlaps(TGeogPoint temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.OverlapsStboxTspatial(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Overlaps(TGeography temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.OverlapsStboxTspatial(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Overlaps(TGeomPoint temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.OverlapsStboxTspatial(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Overlaps(TGeometry temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.OverlapsStboxTspatial(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Overlaps(TH3Index temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.OverlapsStboxTspatial(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Overlaps(TNPoint temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.OverlapsStboxTspatial(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Overlaps(TPose temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.OverlapsStboxTspatial(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Overlaps(TPoseChain temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.OverlapsStboxTspatial(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Overlaps(TQuadbin temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.OverlapsStboxTspatial(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Overlaps(TRGeometry temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.OverlapsStboxTspatial(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Overlaps(TS2Cell temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.OverlapsStboxTspatial(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Overleft(STBox box2)
        {
            using var _held = MEOSHold.Of(this, box2);

            return Meos.OverleftStboxStbox(this.Ptr, box2?.Ptr ?? IntPtr.Zero);
        }

        public bool Overleft(TSpatial temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.OverleftStboxTspatial(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Overleft(TCBuffer temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.OverleftStboxTspatial(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Overleft(TGeomPoint temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.OverleftStboxTspatial(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Overleft(TGeometry temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.OverleftStboxTspatial(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Overleft(TNPoint temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.OverleftStboxTspatial(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Overleft(TPose temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.OverleftStboxTspatial(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Overleft(TPoseChain temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.OverleftStboxTspatial(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Overleft(TQuadbin temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.OverleftStboxTspatial(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Overleft(TRGeometry temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.OverleftStboxTspatial(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Overright(STBox box2)
        {
            using var _held = MEOSHold.Of(this, box2);

            return Meos.OverrightStboxStbox(this.Ptr, box2?.Ptr ?? IntPtr.Zero);
        }

        public bool Overright(TSpatial temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.OverrightStboxTspatial(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Overright(TCBuffer temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.OverrightStboxTspatial(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Overright(TGeomPoint temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.OverrightStboxTspatial(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Overright(TGeometry temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.OverrightStboxTspatial(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Overright(TNPoint temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.OverrightStboxTspatial(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Overright(TPose temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.OverrightStboxTspatial(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Overright(TPoseChain temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.OverrightStboxTspatial(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Overright(TQuadbin temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.OverrightStboxTspatial(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Overright(TRGeometry temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.OverrightStboxTspatial(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public double? Perimeter(bool spheroid)
        {
            using var _held = MEOSHold.Of(this);

            return Meos.StboxPerimeter(this.Ptr, spheroid) switch { < 0 => (double?) null, var _answered => _answered };
        }

        public STBox?[] QuadSplit()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapSTBoxBlock(Meos.StboxQuadSplit(this.Ptr));
        }

        public bool Right(STBox box2)
        {
            using var _held = MEOSHold.Of(this, box2);

            return Meos.RightStboxStbox(this.Ptr, box2?.Ptr ?? IntPtr.Zero);
        }

        public bool Right(TSpatial temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.RightStboxTspatial(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Right(TCBuffer temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.RightStboxTspatial(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Right(TGeomPoint temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.RightStboxTspatial(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Right(TGeometry temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.RightStboxTspatial(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Right(TNPoint temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.RightStboxTspatial(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Right(TPose temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.RightStboxTspatial(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Right(TPoseChain temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.RightStboxTspatial(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Right(TQuadbin temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.RightStboxTspatial(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Right(TRGeometry temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.RightStboxTspatial(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public STBox? Round(int maxdd)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapSTBox(Meos.StboxRound(this.Ptr, maxdd));
        }

        public int SRID()
        {
            using var _held = MEOSHold.Of(this);

            return Meos.StboxSrid(this.Ptr);
        }

        public bool Same(STBox box2)
        {
            using var _held = MEOSHold.Of(this, box2);

            return Meos.SameStboxStbox(this.Ptr, box2?.Ptr ?? IntPtr.Zero);
        }

        public bool Same(TsTzSpan s)
        {
            using var _held = MEOSHold.Of(this, s);

            return Meos.SameStboxTstzspan(this.Ptr, s?.Ptr ?? IntPtr.Zero);
        }

        public bool Same(TsTzSpanSet ss)
        {
            using var _held = MEOSHold.Of(this, ss);

            return Meos.SameStboxTstzspanset(this.Ptr, ss?.Ptr ?? IntPtr.Zero);
        }

        public bool Same(TSpatial temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.SameStboxTspatial(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Same(TCBuffer temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.SameStboxTspatial(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Same(TGeogPoint temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.SameStboxTspatial(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Same(TGeography temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.SameStboxTspatial(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Same(TGeomPoint temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.SameStboxTspatial(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Same(TGeometry temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.SameStboxTspatial(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Same(TH3Index temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.SameStboxTspatial(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Same(TNPoint temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.SameStboxTspatial(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Same(TPose temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.SameStboxTspatial(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Same(TPoseChain temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.SameStboxTspatial(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Same(TQuadbin temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.SameStboxTspatial(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Same(TRGeometry temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.SameStboxTspatial(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Same(TS2Cell temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.SameStboxTspatial(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public STBox? ScaleTime(Interval duration)
        {
            using var _held = MEOSHold.Of(this);

            IntPtr _duration = Marshal.AllocHGlobal(Marshal.SizeOf<Interval>());
            try
            {
                Marshal.StructureToPtr(duration, _duration, false);
                return MEOSFactory.WrapSTBox(Meos.StboxScaleTime(this.Ptr, _duration));
            }
            finally
            {
                Marshal.FreeHGlobal(_duration);
            }
        }

        public STBox? SetSRID(int srid)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapSTBox(Meos.StboxSetSrid(this.Ptr, srid));
        }

        public STBox? ShiftScaleTime(Interval shift, Interval duration)
        {
            using var _held = MEOSHold.Of(this);

            IntPtr _shift = Marshal.AllocHGlobal(Marshal.SizeOf<Interval>());
            IntPtr _duration = Marshal.AllocHGlobal(Marshal.SizeOf<Interval>());
            try
            {
                Marshal.StructureToPtr(shift, _shift, false);
                Marshal.StructureToPtr(duration, _duration, false);
                return MEOSFactory.WrapSTBox(Meos.StboxShiftScaleTime(this.Ptr, _shift, _duration));
            }
            finally
            {
                Marshal.FreeHGlobal(_shift);
                Marshal.FreeHGlobal(_duration);
            }
        }

        public STBox? ShiftTime(Interval shift)
        {
            using var _held = MEOSHold.Of(this);

            IntPtr _shift = Marshal.AllocHGlobal(Marshal.SizeOf<Interval>());
            try
            {
                Marshal.StructureToPtr(shift, _shift, false);
                return MEOSFactory.WrapSTBox(Meos.StboxShiftTime(this.Ptr, _shift));
            }
            finally
            {
                Marshal.FreeHGlobal(_shift);
            }
        }

        public byte[]? Sortkey()
        {
            using var _held = MEOSHold.Of(this);

            IntPtr _size = Marshal.AllocHGlobal(sizeof(long));
            try
            {
                IntPtr _bytes = Meos.StboxSortkey(this.Ptr, _size);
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

        public List<IndexSTBox> SpaceTiles(double xsize, double ysize, double zsize, Geo sorigin, bool border_inc)
        {
            using var _held = MEOSHold.Of(this, sorigin);

            var _answered = Meos.StboxSpaceTiles(this.Ptr, xsize, ysize, zsize, sorigin?.Ptr ?? IntPtr.Zero, border_inc);

            var _p0 = MEOSFactory.WrapSTBoxBlock(_answered);
            var _rows = new List<IndexSTBox>(_p0.Length);
            for (int _i = 0; _i < _p0.Length; _i++)
            {
                _rows.Add(new IndexSTBox(_i + 1, _p0[_i]));
            }

            return _rows;
        }

        public List<IndexSTBox> SpaceTimeTiles(double xsize, double ysize, double zsize, Interval duration, Geo sorigin, DateTime torigin, bool border_inc, Text zone)
        {
            using var _held = MEOSHold.Of(this, sorigin, zone);

            IntPtr _duration = Marshal.AllocHGlobal(Marshal.SizeOf<Interval>());
            try
            {
                Marshal.StructureToPtr(duration, _duration, false);
                var _answered = Meos.StboxSpaceTimeTiles(this.Ptr, xsize, ysize, zsize, _duration, sorigin?.Ptr ?? IntPtr.Zero, MEOSConvert.ToTimestampTz(torigin), border_inc, zone?.Ptr ?? IntPtr.Zero);

                var _p0 = MEOSFactory.WrapSTBoxBlock(_answered);
                var _rows = new List<IndexSTBox>(_p0.Length);
                for (int _i = 0; _i < _p0.Length; _i++)
                {
                    _rows.Add(new IndexSTBox(_i + 1, _p0[_i]));
                }

                return _rows;
            }
            finally
            {
                Marshal.FreeHGlobal(_duration);
            }
        }

        public double SpatialDistance(STBox box2)
        {
            using var _held = MEOSHold.Of(this, box2);

            return Meos.StboxSpatialDistance(this.Ptr, box2?.Ptr ?? IntPtr.Zero);
        }

        public DateTime? TMax()
        {
            using var _held = MEOSHold.Of(this);

            IntPtr _result = Marshal.AllocHGlobal(8);
            try
            {
                if (!Meos.StboxTmax(this.Ptr, _result))
                {
                    return null;
                }

                return MEOSConvert.ToDateTime(Marshal.ReadInt64(_result));
            }
            finally
            {
                Marshal.FreeHGlobal(_result);
            }
        }

        public bool? TMaxInc()
        {
            using var _held = MEOSHold.Of(this);

            IntPtr _result = Marshal.AllocHGlobal(1);
            try
            {
                if (!Meos.StboxTmaxInc(this.Ptr, _result))
                {
                    return null;
                }

                return Marshal.ReadByte(_result) != 0;
            }
            finally
            {
                Marshal.FreeHGlobal(_result);
            }
        }

        public DateTime? TMin()
        {
            using var _held = MEOSHold.Of(this);

            IntPtr _result = Marshal.AllocHGlobal(8);
            try
            {
                if (!Meos.StboxTmin(this.Ptr, _result))
                {
                    return null;
                }

                return MEOSConvert.ToDateTime(Marshal.ReadInt64(_result));
            }
            finally
            {
                Marshal.FreeHGlobal(_result);
            }
        }

        public bool? TMinInc()
        {
            using var _held = MEOSHold.Of(this);

            IntPtr _result = Marshal.AllocHGlobal(1);
            try
            {
                if (!Meos.StboxTminInc(this.Ptr, _result))
                {
                    return null;
                }

                return Marshal.ReadByte(_result) != 0;
            }
            finally
            {
                Marshal.FreeHGlobal(_result);
            }
        }

        public List<IndexSTBox> TimeTiles(Interval duration, DateTime torigin, bool border_inc, Text zone)
        {
            using var _held = MEOSHold.Of(this, zone);

            IntPtr _duration = Marshal.AllocHGlobal(Marshal.SizeOf<Interval>());
            try
            {
                Marshal.StructureToPtr(duration, _duration, false);
                var _answered = Meos.StboxTimeTiles(this.Ptr, _duration, MEOSConvert.ToTimestampTz(torigin), border_inc, zone?.Ptr ?? IntPtr.Zero);

                var _p0 = MEOSFactory.WrapSTBoxBlock(_answered);
                var _rows = new List<IndexSTBox>(_p0.Length);
                for (int _i = 0; _i < _p0.Length; _i++)
                {
                    _rows.Add(new IndexSTBox(_i + 1, _p0[_i]));
                }

                return _rows;
            }
            finally
            {
                Marshal.FreeHGlobal(_duration);
            }
        }

        public BOX3D? ToBox3d()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSConvert.ToStruct<BOX3D>(Meos.StboxToBox3d(this.Ptr));
        }

        public GBOX? ToGbox()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSConvert.ToStruct<GBOX>(Meos.StboxToGbox(this.Ptr));
        }

        public Geo? ToGeo()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapGeo(Meos.StboxToGeo(this.Ptr));
        }

        public Geo? ToGeog()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapGeo(Meos.StboxToGeog(this.Ptr));
        }

        public Geo? ToGeom()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapGeo(Meos.StboxToGeom(this.Ptr));
        }

        public Span? ToTstzspan()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapSpan(Meos.StboxToTstzspan(this.Ptr));
        }

        public STBox? Transform(int srid)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapSTBox(Meos.StboxTransform(this.Ptr, srid));
        }

        public STBox? TransformPipeline(string pipelinestr, int srid, bool is_forward)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapSTBox(Meos.StboxTransformPipeline(this.Ptr, pipelinestr, srid, is_forward));
        }

        public STBox? Union(STBox box2, bool strict)
        {
            using var _held = MEOSHold.Of(this, box2);

            return MEOSFactory.WrapSTBox(Meos.UnionStboxStbox(this.Ptr, box2?.Ptr ?? IntPtr.Zero, strict));
        }

        public double? Volume()
        {
            using var _held = MEOSHold.Of(this);

            return Meos.StboxVolume(this.Ptr) switch { < 0 => (double?) null, var _answered => _answered };
        }

        public double? XMax()
        {
            using var _held = MEOSHold.Of(this);

            IntPtr _result = Marshal.AllocHGlobal(8);
            try
            {
                if (!Meos.StboxXmax(this.Ptr, _result))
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

        public double? XMin()
        {
            using var _held = MEOSHold.Of(this);

            IntPtr _result = Marshal.AllocHGlobal(8);
            try
            {
                if (!Meos.StboxXmin(this.Ptr, _result))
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

        public double? YMax()
        {
            using var _held = MEOSHold.Of(this);

            IntPtr _result = Marshal.AllocHGlobal(8);
            try
            {
                if (!Meos.StboxYmax(this.Ptr, _result))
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

        public double? YMin()
        {
            using var _held = MEOSHold.Of(this);

            IntPtr _result = Marshal.AllocHGlobal(8);
            try
            {
                if (!Meos.StboxYmin(this.Ptr, _result))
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

        public double? ZMax()
        {
            using var _held = MEOSHold.Of(this);

            IntPtr _result = Marshal.AllocHGlobal(8);
            try
            {
                if (!Meos.StboxZmax(this.Ptr, _result))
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

        public double? ZMin()
        {
            using var _held = MEOSHold.Of(this);

            IntPtr _result = Marshal.AllocHGlobal(8);
            try
            {
                if (!Meos.StboxZmin(this.Ptr, _result))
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

        public static STBox? Extent(STBox[] values)
        {
            using var _held = MEOSHold.Of([.. values]);

            IntPtr _state = IntPtr.Zero;
            foreach (var _v in values)
            {
                if (_v is null)
                {
                    continue;
                }

                _state = Meos.StboxExtentTransfn(_state, _v?.Ptr ?? IntPtr.Zero);
            }

            return MEOSFactory.WrapSTBox(_state);
        }

        public static STBox? FromBinary(byte[] wkb)
        {
            GCHandle _wkb = GCHandle.Alloc(wkb, GCHandleType.Pinned);
            try
            {
                return MEOSFactory.WrapSTBox(Meos.StboxFromWkb(_wkb.AddrOfPinnedObject(), (ulong) wkb.Length));
            }
            finally
            {
                _wkb.Free();
            }
        }

        public static STBox? FromBox3d(BOX3D bbox)
        {
            IntPtr _bbox = Marshal.AllocHGlobal(Marshal.SizeOf<BOX3D>());
            try
            {
                Marshal.StructureToPtr(bbox, _bbox, false);
                return MEOSFactory.WrapSTBox(Meos.Box3dToStbox(_bbox));
            }
            finally
            {
                Marshal.FreeHGlobal(_bbox);
            }
        }

        public static STBox? FromCbufferTimestamptz(CBuffer cb, DateTime t)
        {
            using var _held = MEOSHold.Of(cb);

            return MEOSFactory.WrapSTBox(Meos.CbufferTimestamptzToStbox(cb?.Ptr ?? IntPtr.Zero, MEOSConvert.ToTimestampTz(t)));
        }

        public static STBox? FromCbufferTstzspan(CBuffer cb, Span s)
        {
            using var _held = MEOSHold.Of(cb, s);

            return MEOSFactory.WrapSTBox(Meos.CbufferTstzspanToStbox(cb?.Ptr ?? IntPtr.Zero, s?.Ptr ?? IntPtr.Zero));
        }

        public static STBox? FromEWKB(byte[] wkb)
            => STBox.FromBinary(wkb);

        public static STBox? FromEWKT(string str)
            => STBox.FromText(str);

        public static STBox? FromGbox(GBOX bbox)
        {
            IntPtr _bbox = Marshal.AllocHGlobal(Marshal.SizeOf<GBOX>());
            try
            {
                Marshal.StructureToPtr(bbox, _bbox, false);
                return MEOSFactory.WrapSTBox(Meos.GboxToStbox(_bbox));
            }
            finally
            {
                Marshal.FreeHGlobal(_bbox);
            }
        }

        public static STBox? FromGeoTimestamptz(Geo gs, DateTime t)
        {
            using var _held = MEOSHold.Of(gs);

            return MEOSFactory.WrapSTBox(Meos.GeoTimestamptzToStbox(gs?.Ptr ?? IntPtr.Zero, MEOSConvert.ToTimestampTz(t)));
        }

        public static STBox? FromGeoTstzspan(Geo gs, Span s)
        {
            using var _held = MEOSHold.Of(gs, s);

            return MEOSFactory.WrapSTBox(Meos.GeoTstzspanToStbox(gs?.Ptr ?? IntPtr.Zero, s?.Ptr ?? IntPtr.Zero));
        }

        public static STBox? FromH3indexTimestamptz(H3Index cell, DateTime t)
            => MEOSFactory.WrapSTBox(Meos.H3indexTimestamptzToStbox(cell.value, MEOSConvert.ToTimestampTz(t)));

        public static STBox? FromH3indexTstzspan(H3Index cell, Span s)
        {
            using var _held = MEOSHold.Of(s);

            return MEOSFactory.WrapSTBox(Meos.H3indexTstzspanToStbox(cell.value, s?.Ptr ?? IntPtr.Zero));
        }

        public static STBox? FromHexEWKB(string hexwkb)
            => STBox.FromHexWKB(hexwkb);

        public static STBox? FromHexWKB(string hexwkb)
            => MEOSFactory.WrapSTBox(Meos.StboxFromHexwkb(hexwkb));

        public static STBox? FromNpointTimestamptz(NPoint np, DateTime t)
        {
            using var _held = MEOSHold.Of(np);

            return MEOSFactory.WrapSTBox(Meos.NpointTimestamptzToStbox(np?.Ptr ?? IntPtr.Zero, MEOSConvert.ToTimestampTz(t)));
        }

        public static STBox? FromNpointTstzspan(NPoint np, Span s)
        {
            using var _held = MEOSHold.Of(np, s);

            return MEOSFactory.WrapSTBox(Meos.NpointTstzspanToStbox(np?.Ptr ?? IntPtr.Zero, s?.Ptr ?? IntPtr.Zero));
        }

        public static STBox? FromPoseTimestamptz(Pose pose, DateTime t)
        {
            using var _held = MEOSHold.Of(pose);

            return MEOSFactory.WrapSTBox(Meos.PoseTimestamptzToStbox(pose?.Ptr ?? IntPtr.Zero, MEOSConvert.ToTimestampTz(t)));
        }

        public static STBox? FromPoseTstzspan(Pose pose, Span s)
        {
            using var _held = MEOSHold.Of(pose, s);

            return MEOSFactory.WrapSTBox(Meos.PoseTstzspanToStbox(pose?.Ptr ?? IntPtr.Zero, s?.Ptr ?? IntPtr.Zero));
        }

        public static STBox? FromPosechainTimestamptz(PoseChain pc, DateTime t)
        {
            using var _held = MEOSHold.Of(pc);

            return MEOSFactory.WrapSTBox(Meos.PosechainTimestamptzToStbox(pc?.Ptr ?? IntPtr.Zero, MEOSConvert.ToTimestampTz(t)));
        }

        public static STBox? FromPosechainTstzspan(PoseChain pc, Span s)
        {
            using var _held = MEOSHold.Of(pc, s);

            return MEOSFactory.WrapSTBox(Meos.PosechainTstzspanToStbox(pc?.Ptr ?? IntPtr.Zero, s?.Ptr ?? IntPtr.Zero));
        }

        public static STBox? FromQuadbinTimestamptz(Quadbin cell, DateTime t)
            => MEOSFactory.WrapSTBox(Meos.QuadbinTimestamptzToStbox(cell.value, MEOSConvert.ToTimestampTz(t)));

        public static STBox? FromQuadbinTstzspan(Quadbin cell, Span s)
        {
            using var _held = MEOSHold.Of(s);

            return MEOSFactory.WrapSTBox(Meos.QuadbinTstzspanToStbox(cell.value, s?.Ptr ?? IntPtr.Zero));
        }

        public static STBox? FromS2cellTimestamptz(S2Cell cell, DateTime t)
            => MEOSFactory.WrapSTBox(Meos.S2cellTimestamptzToStbox(cell.value, MEOSConvert.ToTimestampTz(t)));

        public static STBox? FromS2cellTstzspan(S2Cell cell, Span s)
        {
            using var _held = MEOSHold.Of(s);

            return MEOSFactory.WrapSTBox(Meos.S2cellTstzspanToStbox(cell.value, s?.Ptr ?? IntPtr.Zero));
        }

        public static STBox? FromText(string str)
            => MEOSFactory.WrapSTBox(Meos.StboxIn(str));

        public static STBox? FromTimestamptz(DateTime t)
            => MEOSFactory.WrapSTBox(Meos.TimestamptzToStbox(MEOSConvert.ToTimestampTz(t)));

        public static STBox? GetSpaceTile(Geo point, double xsize, double ysize, double zsize, Geo sorigin)
        {
            using var _held = MEOSHold.Of(point, sorigin);

            return MEOSFactory.WrapSTBox(Meos.StboxGetSpaceTile(point?.Ptr ?? IntPtr.Zero, xsize, ysize, zsize, sorigin?.Ptr ?? IntPtr.Zero));
        }

        public static STBox? GetSpaceTimeTile(Geo point, DateTime t, double xsize, double ysize, double zsize, Interval duration, Geo sorigin, DateTime torigin, Text zone)
        {
            using var _held = MEOSHold.Of(point, sorigin, zone);

            IntPtr _duration = Marshal.AllocHGlobal(Marshal.SizeOf<Interval>());
            try
            {
                Marshal.StructureToPtr(duration, _duration, false);
                return MEOSFactory.WrapSTBox(Meos.StboxGetSpaceTimeTile(point?.Ptr ?? IntPtr.Zero, MEOSConvert.ToTimestampTz(t), xsize, ysize, zsize, _duration, sorigin?.Ptr ?? IntPtr.Zero, MEOSConvert.ToTimestampTz(torigin), zone?.Ptr ?? IntPtr.Zero));
            }
            finally
            {
                Marshal.FreeHGlobal(_duration);
            }
        }

        public static STBox? GetTimeTile(DateTime t, Interval duration, DateTime torigin, Text zone)
        {
            using var _held = MEOSHold.Of(zone);

            IntPtr _duration = Marshal.AllocHGlobal(Marshal.SizeOf<Interval>());
            try
            {
                Marshal.StructureToPtr(duration, _duration, false);
                return MEOSFactory.WrapSTBox(Meos.StboxGetTimeTile(MEOSConvert.ToTimestampTz(t), _duration, MEOSConvert.ToTimestampTz(torigin), zone?.Ptr ?? IntPtr.Zero));
            }
            finally
            {
                Marshal.FreeHGlobal(_duration);
            }
        }

        public static STBox? Make(bool hasx, bool hasz, bool geodetic, int srid, double xmin, double xmax, double ymin, double ymax, double zmin, double zmax, Span? s)
        {
            using var _held = MEOSHold.Of(s);

            return MEOSFactory.WrapSTBox(Meos.StboxMake(hasx, hasz, geodetic, srid, xmin, xmax, ymin, ymax, zmin, zmax, s?.Ptr ?? IntPtr.Zero));
        }

    }
}
