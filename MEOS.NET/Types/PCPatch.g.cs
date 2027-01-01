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
    /// <summary>The PCPatch class of the MEOS object model.</summary>
    [System.CodeDom.Compiler.GeneratedCode("MEOS.NET.ObjectGen", "0.1.0")]
    public class PCPatch : Value
    {
        /// <summary>The value at <paramref name="ptr"/>, owned by
        /// <paramref name="owner"/>, or by a new owner releasing it with
        /// <c>meos_free</c> where none is given.</summary>
        internal PCPatch(IntPtr ptr, MEOSHandle? owner = null)
            : base(ptr, owner ?? new MEOSHandle(ptr, static p => Meos.MeosFree(p))) { }

        /// <summary>The text MEOS writes this value as.</summary>
        public override string ToString()
            => this.AsText(15);

        public int? AEqual(TPCPatch temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AlwaysEqPcpatchTpcpatch(this.Ptr, temp?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? ANotEqual(TPCPatch temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AlwaysNePcpatchTpcpatch(this.Ptr, temp?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? AlwaysEqual(TPCPatch temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AlwaysEqPcpatchTpcpatch(this.Ptr, temp?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? AlwaysNotEqual(TPCPatch temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AlwaysNePcpatchTpcpatch(this.Ptr, temp?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public byte[]? AsBinary(byte variant)
        {
            using var _held = MEOSHold.Of(this);

            IntPtr _size_out = Marshal.AllocHGlobal(sizeof(long));
            try
            {
                IntPtr _bytes = Meos.PcpatchAsWkb(this.Ptr, variant, _size_out);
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

        public string AsHexWKB(byte variant)
        {
            using var _held = MEOSHold.Of(this);

            return Meos.PcpatchAsHexwkb(this.Ptr, variant);
        }

        public string AsText(int maxdd)
        {
            using var _held = MEOSHold.Of(this);

            return Meos.PcpatchHexOut(this.Ptr, maxdd);
        }

        public int Cmp(PCPatch pa2)
        {
            using var _held = MEOSHold.Of(this, pa2);

            return Meos.PcpatchCmp(this.Ptr, pa2?.Ptr ?? IntPtr.Zero);
        }

        public bool Contained(PCPatchSet s)
        {
            using var _held = MEOSHold.Of(this, s);

            return Meos.ContainedPcpatchSet(this.Ptr, s?.Ptr ?? IntPtr.Zero);
        }

        public PCPatch? Copy()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapPCPatch(Meos.PcpatchCopy(this.Ptr));
        }

        public int? EEqual(TPCPatch temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.EverEqPcpatchTpcpatch(this.Ptr, temp?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? ENotEqual(TPCPatch temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.EverNePcpatchTpcpatch(this.Ptr, temp?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public bool Eq(PCPatch pa2)
        {
            using var _held = MEOSHold.Of(this, pa2);

            return Meos.PcpatchEq(this.Ptr, pa2?.Ptr ?? IntPtr.Zero);
        }

        public int? EverEqual(TPCPatch temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.EverEqPcpatchTpcpatch(this.Ptr, temp?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? EverNotEqual(TPCPatch temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.EverNePcpatchTpcpatch(this.Ptr, temp?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public bool Ge(PCPatch pa2)
        {
            using var _held = MEOSHold.Of(this, pa2);

            return Meos.PcpatchGe(this.Ptr, pa2?.Ptr ?? IntPtr.Zero);
        }

        public uint GetPcid()
        {
            using var _held = MEOSHold.Of(this);

            return Meos.PcpatchGetPcid(this.Ptr);
        }

        public bool Gt(PCPatch pa2)
        {
            using var _held = MEOSHold.Of(this, pa2);

            return Meos.PcpatchGt(this.Ptr, pa2?.Ptr ?? IntPtr.Zero);
        }

        public uint Hash()
        {
            using var _held = MEOSHold.Of(this);

            return Meos.PcpatchHash(this.Ptr);
        }

        public ulong HashExtended(ulong seed)
        {
            using var _held = MEOSHold.Of(this);

            return Meos.PcpatchHashExtended(this.Ptr, seed);
        }

        public Set? Intersection(PCPatchSet s)
        {
            using var _held = MEOSHold.Of(this, s);

            return MEOSFactory.WrapSet(Meos.IntersectionPcpatchSet(this.Ptr, s?.Ptr ?? IntPtr.Zero));
        }

        public bool Le(PCPatch pa2)
        {
            using var _held = MEOSHold.Of(this, pa2);

            return Meos.PcpatchLe(this.Ptr, pa2?.Ptr ?? IntPtr.Zero);
        }

        public bool Lt(PCPatch pa2)
        {
            using var _held = MEOSHold.Of(this, pa2);

            return Meos.PcpatchLt(this.Ptr, pa2?.Ptr ?? IntPtr.Zero);
        }

        public int MemSize()
        {
            using var _held = MEOSHold.Of(this);

            return Meos.PcpatchMemSize(this.Ptr);
        }

        public Set? Minus(PCPatchSet s)
        {
            using var _held = MEOSHold.Of(this, s);

            return MEOSFactory.WrapSet(Meos.MinusPcpatchSet(this.Ptr, s?.Ptr ?? IntPtr.Zero));
        }

        public bool Ne(PCPatch pa2)
        {
            using var _held = MEOSHold.Of(this, pa2);

            return Meos.PcpatchNe(this.Ptr, pa2?.Ptr ?? IntPtr.Zero);
        }

        public uint NumPoints()
        {
            using var _held = MEOSHold.Of(this);

            return Meos.PcpatchNumPoints(this.Ptr);
        }

        public PCPoint? PointN(int n)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapPCPoint(Meos.PcpatchPointN(this.Ptr, n));
        }

        public PCPoint?[] Points()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapPCPointArray(Meos.PcpatchPoints(this.Ptr));
        }

        public int SRID()
        {
            using var _held = MEOSHold.Of(this);

            return Meos.PcpatchSrid(this.Ptr);
        }

        public Temporal? TEqual(TPCPatch temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return MEOSFactory.WrapTemporal(Meos.TeqPcpatchTpcpatch(this.Ptr, temp?.Ptr ?? IntPtr.Zero));
        }

        public Temporal? TNotEqual(TPCPatch temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return MEOSFactory.WrapTemporal(Meos.TnePcpatchTpcpatch(this.Ptr, temp?.Ptr ?? IntPtr.Zero));
        }

        public Temporal? TemporalEqual(TPCPatch temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return MEOSFactory.WrapTemporal(Meos.TeqPcpatchTpcpatch(this.Ptr, temp?.Ptr ?? IntPtr.Zero));
        }

        public Temporal? TemporalNotEqual(TPCPatch temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return MEOSFactory.WrapTemporal(Meos.TnePcpatchTpcpatch(this.Ptr, temp?.Ptr ?? IntPtr.Zero));
        }

        public Geo? ToGeog()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapGeo(Meos.PcpatchToGeog(this.Ptr));
        }

        public Geo? ToGeom()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapGeo(Meos.PcpatchToGeom(this.Ptr));
        }

        public Set? ToSet()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapSet(Meos.PcpatchToSet(this.Ptr));
        }

        public TPCBox? ToTpcbox()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTPCBox(Meos.PcpatchToTpcbox(this.Ptr));
        }

        public PCPatch? Transform(uint pcid)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapPCPatch(Meos.PcpatchTransform(this.Ptr, pcid));
        }

        public Set? Union(PCPatchSet s)
        {
            using var _held = MEOSHold.Of(this, s);

            return MEOSFactory.WrapSet(Meos.UnionPcpatchSet(this.Ptr, s?.Ptr ?? IntPtr.Zero));
        }

        public static PCPatch? FromBinary(byte[] wkb)
        {
            GCHandle _wkb = GCHandle.Alloc(wkb, GCHandleType.Pinned);
            try
            {
                return MEOSFactory.WrapPCPatch(Meos.PcpatchFromWkb(_wkb.AddrOfPinnedObject(), (ulong) wkb.Length));
            }
            finally
            {
                _wkb.Free();
            }
        }

        public static PCPatch? FromHexWKB(string hexwkb)
            => MEOSFactory.WrapPCPatch(Meos.PcpatchFromHexwkb(hexwkb));

        public static PCPatch? FromText(string str)
            => MEOSFactory.WrapPCPatch(Meos.PcpatchHexIn(str));

        public static PCPatch? Make(PCPoint[] points)
        {
            using var _held = MEOSHold.Of([.. points]);

            MEOSConvert.RefuseNull(points);

            IntPtr[] _pointsValues = new IntPtr[points.Length];
            for (int i = 0; i < points.Length; i++)
            {
                _pointsValues[i] = points[i].Ptr;
            }

            GCHandle _points = GCHandle.Alloc(_pointsValues, GCHandleType.Pinned);
            try
            {
                return MEOSFactory.WrapPCPatch(Meos.PcpatchMake(_points.AddrOfPinnedObject(), points.Length));
            }
            finally
            {
                _points.Free();
            }
        }

        public static PCPatch? MakeCoords(uint pcid, double[] values)
        {
            GCHandle _values = GCHandle.Alloc(values, GCHandleType.Pinned);
            try
            {
                return MEOSFactory.WrapPCPatch(Meos.PcpatchMakeCoords(pcid, _values.AddrOfPinnedObject(), values.Length));
            }
            finally
            {
                _values.Free();
            }
        }

        public static Set? SetUnionAgg(PCPatch[] values)
        {
            using var _held = MEOSHold.Of([.. values]);

            IntPtr _state = IntPtr.Zero;
            foreach (var _v in values)
            {
                if (_v is null)
                {
                    continue;
                }

                _state = Meos.PcpatchUnionTransfn(_state, _v?.Ptr ?? IntPtr.Zero);
            }

            return MEOSFactory.WrapSet(Meos.SetUnionFinalfn(_state));
        }

    }
}
