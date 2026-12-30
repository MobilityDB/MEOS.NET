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
    /// <summary>The S2CellSet class of the MEOS object model.</summary>
    [System.CodeDom.Compiler.GeneratedCode("MEOS.NET.ObjectGen", "0.1.0")]
    public class S2CellSet : SpatialSet
    {
        /// <summary>The value at <paramref name="ptr"/>, owned by
        /// <paramref name="owner"/>, or by a new owner releasing it with
        /// <c>meos_free</c> where none is given.</summary>
        internal S2CellSet(IntPtr ptr, MEOSHandle? owner = null)
            : base(ptr, owner ?? new MEOSHandle(ptr, static p => Meos.MeosFree(p))) { }

        /// <summary>The text MEOS writes this value as.</summary>
        public override string ToString()
            => this.AsText(15);

        public int? AEqual(TS2Cell temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AlwaysEqS2cellsetTs2cell(this.Ptr, temp?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? AlwaysEqual(TS2Cell temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AlwaysEqS2cellsetTs2cell(this.Ptr, temp?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public Set? CompactCells()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapSet(Meos.S2cellsetCompactCells(this.Ptr));
        }

        public bool Contained(S2CellSet s2)
        {
            using var _held = MEOSHold.Of(this, s2);

            return Meos.ContainedSetSet(this.Ptr, s2?.Ptr ?? IntPtr.Zero);
        }

        public bool Contains(S2Cell cell)
        {
            using var _held = MEOSHold.Of(this);

            return Meos.ContainsSetS2cell(this.Ptr, cell.value);
        }

        public bool Contains(S2CellSet s2)
        {
            using var _held = MEOSHold.Of(this, s2);

            return Meos.ContainsSetSet(this.Ptr, s2?.Ptr ?? IntPtr.Zero);
        }

        public Set? CoverCells(int resolution)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapSet(Meos.S2cellsetCoverCells(this.Ptr, resolution));
        }

        public int? EEqual(TS2Cell temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.EverEqS2cellsetTs2cell(this.Ptr, temp?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public S2Cell EndValue()
        {
            using var _held = MEOSHold.Of(this);

            return new S2Cell(Meos.S2cellsetEndValue(this.Ptr));
        }

        public int? EverEqual(TS2Cell temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.EverEqS2cellsetTs2cell(this.Ptr, temp?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public Set? Intersection(S2Cell cell)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapSet(Meos.IntersectionSetS2cell(this.Ptr, cell.value));
        }

        public Set? Intersection(S2CellSet s2)
        {
            using var _held = MEOSHold.Of(this, s2);

            return MEOSFactory.WrapSet(Meos.IntersectionSetSet(this.Ptr, s2?.Ptr ?? IntPtr.Zero));
        }

        public Set? Minus(S2Cell cell)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapSet(Meos.MinusSetS2cell(this.Ptr, cell.value));
        }

        public Set? Minus(S2CellSet s2)
        {
            using var _held = MEOSHold.Of(this, s2);

            return MEOSFactory.WrapSet(Meos.MinusSetSet(this.Ptr, s2?.Ptr ?? IntPtr.Zero));
        }

        public bool Overlaps(S2CellSet s2)
        {
            using var _held = MEOSHold.Of(this, s2);

            return Meos.OverlapsSetSet(this.Ptr, s2?.Ptr ?? IntPtr.Zero);
        }

        public S2Cell StartValue()
        {
            using var _held = MEOSHold.Of(this);

            return new S2Cell(Meos.S2cellsetStartValue(this.Ptr));
        }

        public Set? UncompactCells(int resolution)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapSet(Meos.S2cellsetUncompactCells(this.Ptr, resolution));
        }

        public Set? Union(S2Cell cell)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapSet(Meos.UnionSetS2cell(this.Ptr, cell.value));
        }

        public Set? Union(S2CellSet s2)
        {
            using var _held = MEOSHold.Of(this, s2);

            return MEOSFactory.WrapSet(Meos.UnionSetSet(this.Ptr, s2?.Ptr ?? IntPtr.Zero));
        }

        public S2Cell? ValueN(int n)
        {
            using var _held = MEOSHold.Of(this);

            IntPtr _result = Marshal.AllocHGlobal(8);
            try
            {
                if (!Meos.S2cellsetValueN(this.Ptr, n, _result))
                {
                    return null;
                }

                return new S2Cell(Marshal.PtrToStructure<ulong>(_result));
            }
            finally
            {
                Marshal.FreeHGlobal(_result);
            }
        }

        public S2Cell[] Values()
        {
            using var _held = MEOSHold.Of(this);

            return Array.ConvertAll(Meos.S2cellsetValues(this.Ptr), v => new S2Cell(v));
        }

        public static Set? FromEWKB(byte[] wkb)
            => Set.FromBinary(wkb);

        public static S2CellSet? FromEWKT(string str)
            => S2CellSet.FromText(str);

        public static Set? FromHexEWKB(string hexwkb)
            => Set.FromHexWKB(hexwkb);

        public static S2CellSet? FromText(string str)
            => (S2CellSet?) MEOSFactory.WrapSet(Meos.S2cellsetIn(str));

        public static S2CellSet? Make(S2Cell[] values)
        {
            GCHandle _values = GCHandle.Alloc(values, GCHandleType.Pinned);
            try
            {
                return (S2CellSet?) MEOSFactory.WrapSet(Meos.S2cellsetMake(_values.AddrOfPinnedObject(), values.Length));
            }
            finally
            {
                _values.Free();
            }
        }

        public static S2CellSet? Minus(S2Cell cell, Set s)
        {
            using var _held = MEOSHold.Of(s);

            return (S2CellSet?) MEOSFactory.WrapSet(Meos.MinusS2cellSet(cell.value, s?.Ptr ?? IntPtr.Zero));
        }

    }
}
