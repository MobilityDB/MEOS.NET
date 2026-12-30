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
    /// <summary>A segment of a network route. A MeosType no membership predicate admits, so the coverage gate does not demand it; the 20 signatures naming it do.</summary>
    [System.CodeDom.Compiler.GeneratedCode("MEOS.NET.ObjectGen", "0.1.0")]
    public class NSegment : Value
    {
        /// <summary>The value at <paramref name="ptr"/>, owned by
        /// <paramref name="owner"/>, or by a new owner releasing it with
        /// <c>meos_free</c> where none is given.</summary>
        internal NSegment(IntPtr ptr, MEOSHandle? owner = null)
            : base(ptr, owner ?? new MEOSHandle(ptr, static p => Meos.MeosFree(p))) { }

        /// <summary>The text MEOS writes this value as.</summary>
        public override string ToString()
            => this.AsText(15);

        public byte[]? AsBinary(byte variant)
        {
            using var _held = MEOSHold.Of(this);

            IntPtr _size_out = Marshal.AllocHGlobal(sizeof(long));
            try
            {
                IntPtr _bytes = Meos.NsegmentAsWkb(this.Ptr, variant, _size_out);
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
                IntPtr _bytes = Meos.NsegmentAsEwkb(this.Ptr, variant, _size_out);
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

            return Meos.NsegmentAsEwkt(this.Ptr, maxdd);
        }

        public string AsHexEWKB(byte variant)
        {
            using var _held = MEOSHold.Of(this);

            return Meos.NsegmentAsHexewkb(this.Ptr, variant);
        }

        public string AsHexWKB(byte variant)
        {
            using var _held = MEOSHold.Of(this);

            return Meos.NsegmentAsHexwkb(this.Ptr, variant);
        }

        public string AsText(int maxdd)
        {
            using var _held = MEOSHold.Of(this);

            return Meos.NsegmentAsText(this.Ptr, maxdd);
        }

        public int Cmp(NSegment ns2)
        {
            using var _held = MEOSHold.Of(this, ns2);

            return Meos.NsegmentCmp(this.Ptr, ns2?.Ptr ?? IntPtr.Zero);
        }

        public NSegment? Copy()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapNSegment(Meos.NsegmentCopy(this.Ptr));
        }

        public double EndPosition()
        {
            using var _held = MEOSHold.Of(this);

            return Meos.NsegmentEndPosition(this.Ptr);
        }

        public bool Eq(NSegment ns2)
        {
            using var _held = MEOSHold.Of(this, ns2);

            return Meos.NsegmentEq(this.Ptr, ns2?.Ptr ?? IntPtr.Zero);
        }

        public bool Ge(NSegment ns2)
        {
            using var _held = MEOSHold.Of(this, ns2);

            return Meos.NsegmentGe(this.Ptr, ns2?.Ptr ?? IntPtr.Zero);
        }

        public bool Gt(NSegment ns2)
        {
            using var _held = MEOSHold.Of(this, ns2);

            return Meos.NsegmentGt(this.Ptr, ns2?.Ptr ?? IntPtr.Zero);
        }

        public uint Hash()
        {
            using var _held = MEOSHold.Of(this);

            return Meos.NsegmentHash(this.Ptr);
        }

        public ulong HashExtended(ulong seed)
        {
            using var _held = MEOSHold.Of(this);

            return Meos.NsegmentHashExtended(this.Ptr, seed);
        }

        public bool Le(NSegment ns2)
        {
            using var _held = MEOSHold.Of(this, ns2);

            return Meos.NsegmentLe(this.Ptr, ns2?.Ptr ?? IntPtr.Zero);
        }

        public bool Lt(NSegment ns2)
        {
            using var _held = MEOSHold.Of(this, ns2);

            return Meos.NsegmentLt(this.Ptr, ns2?.Ptr ?? IntPtr.Zero);
        }

        public bool Ne(NSegment ns2)
        {
            using var _held = MEOSHold.Of(this, ns2);

            return Meos.NsegmentNe(this.Ptr, ns2?.Ptr ?? IntPtr.Zero);
        }

        public NSegment? Round(int maxdd)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapNSegment(Meos.NsegmentRound(this.Ptr, maxdd));
        }

        public long Route()
        {
            using var _held = MEOSHold.Of(this);

            return Meos.NsegmentRoute(this.Ptr);
        }

        public int SRID()
        {
            using var _held = MEOSHold.Of(this);

            return Meos.NsegmentSrid(this.Ptr);
        }

        public byte[]? Sortkey()
        {
            using var _held = MEOSHold.Of(this);

            IntPtr _size = Marshal.AllocHGlobal(sizeof(long));
            try
            {
                IntPtr _bytes = Meos.NsegmentSortkey(this.Ptr, _size);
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

        public double StartPosition()
        {
            using var _held = MEOSHold.Of(this);

            return Meos.NsegmentStartPosition(this.Ptr);
        }

        public Geo? ToGeog()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapGeo(Meos.NsegmentToGeog(this.Ptr));
        }

        public Geo? ToGeom()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapGeo(Meos.NsegmentToGeom(this.Ptr));
        }

        public STBox? ToStbox()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapSTBox(Meos.NsegmentToStbox(this.Ptr));
        }

        public static NSegment? FromBinary(byte[] wkb)
        {
            GCHandle _wkb = GCHandle.Alloc(wkb, GCHandleType.Pinned);
            try
            {
                return MEOSFactory.WrapNSegment(Meos.NsegmentFromWkb(_wkb.AddrOfPinnedObject(), (ulong) wkb.Length));
            }
            finally
            {
                _wkb.Free();
            }
        }

        public static NSegment? FromEWKB(byte[] wkb)
            => NSegment.FromBinary(wkb);

        public static NSegment? FromEWKT(string str)
            => NSegment.FromText(str);

        public static NSegment? FromHexEWKB(string hexwkb)
            => NSegment.FromHexWKB(hexwkb);

        public static NSegment? FromHexWKB(string hexwkb)
            => MEOSFactory.WrapNSegment(Meos.NsegmentFromHexwkb(hexwkb));

        public static NSegment? FromText(string str)
            => MEOSFactory.WrapNSegment(Meos.NsegmentIn(str));

        public static NSegment? Make(long rid, double pos1, double pos2)
            => MEOSFactory.WrapNSegment(Meos.NsegmentMake(rid, pos1, pos2));

    }
}
