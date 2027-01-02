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
    /// <summary>Temporal types carrying an STBox spatial bounding box.</summary>
    [System.CodeDom.Compiler.GeneratedCode("MEOS.NET.ObjectGen", "0.1.0")]
    public class TSpatial : Temporal
    {
        /// <summary>The value at <paramref name="ptr"/>, owned by
        /// <paramref name="owner"/>, or by a new owner releasing it with
        /// <c>meos_free</c> where none is given.</summary>
        internal TSpatial(IntPtr ptr, MEOSHandle? owner = null)
            : base(ptr, owner ?? new MEOSHandle(ptr, static p => Meos.MeosFree(p))) { }

        public bool Above(STBox bbox)
        {
            using var _held = MEOSHold.Of(this, bbox);

            return Meos.AboveTspatialStbox(this.Ptr, bbox?.Ptr ?? IntPtr.Zero);
        }

        public bool Above(TSpatial temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.AboveTspatialTspatial(this.Ptr, temp2?.Ptr ?? IntPtr.Zero);
        }

        public bool Adjacent(STBox bbox)
        {
            using var _held = MEOSHold.Of(this, bbox);

            return Meos.AdjacentTspatialStbox(this.Ptr, bbox?.Ptr ?? IntPtr.Zero);
        }

        public bool Adjacent(TSpatial temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.AdjacentTspatialTspatial(this.Ptr, temp2?.Ptr ?? IntPtr.Zero);
        }

        public bool After(STBox bbox)
        {
            using var _held = MEOSHold.Of(this, bbox);

            return Meos.AfterTspatialStbox(this.Ptr, bbox?.Ptr ?? IntPtr.Zero);
        }

        public bool After(TSpatial temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.AfterTspatialTspatial(this.Ptr, temp2?.Ptr ?? IntPtr.Zero);
        }

        public byte[]? AsEWKB(byte variant)
        {
            using var _held = MEOSHold.Of(this);

            IntPtr _size_out = Marshal.AllocHGlobal(sizeof(long));
            try
            {
                IntPtr _bytes = Meos.TspatialAsEwkb(this.Ptr, variant, _size_out);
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

            return Meos.TspatialAsEwkt(this.Ptr, maxdd);
        }

        public string AsHexEWKB(byte variant)
        {
            using var _held = MEOSHold.Of(this);

            return Meos.TspatialAsHexewkb(this.Ptr, variant);
        }

        public new string AsText(int maxdd)
        {
            using var _held = MEOSHold.Of(this);

            return Meos.TspatialAsText(this.Ptr, maxdd);
        }

        public bool Back(STBox bbox)
        {
            using var _held = MEOSHold.Of(this, bbox);

            return Meos.BackTspatialStbox(this.Ptr, bbox?.Ptr ?? IntPtr.Zero);
        }

        public bool Back(TSpatial temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.BackTspatialTspatial(this.Ptr, temp2?.Ptr ?? IntPtr.Zero);
        }

        public bool Before(STBox bbox)
        {
            using var _held = MEOSHold.Of(this, bbox);

            return Meos.BeforeTspatialStbox(this.Ptr, bbox?.Ptr ?? IntPtr.Zero);
        }

        public bool Before(TSpatial temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.BeforeTspatialTspatial(this.Ptr, temp2?.Ptr ?? IntPtr.Zero);
        }

        public bool Below(STBox bbox)
        {
            using var _held = MEOSHold.Of(this, bbox);

            return Meos.BelowTspatialStbox(this.Ptr, bbox?.Ptr ?? IntPtr.Zero);
        }

        public bool Below(TSpatial temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.BelowTspatialTspatial(this.Ptr, temp2?.Ptr ?? IntPtr.Zero);
        }

        public bool Contained(STBox bbox)
        {
            using var _held = MEOSHold.Of(this, bbox);

            return Meos.ContainedTspatialStbox(this.Ptr, bbox?.Ptr ?? IntPtr.Zero);
        }

        public bool Contained(TSpatial temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.ContainedTspatialTspatial(this.Ptr, temp2?.Ptr ?? IntPtr.Zero);
        }

        public bool Contains(STBox bbox)
        {
            using var _held = MEOSHold.Of(this, bbox);

            return Meos.ContainsTspatialStbox(this.Ptr, bbox?.Ptr ?? IntPtr.Zero);
        }

        public bool Contains(TSpatial temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.ContainsTspatialTspatial(this.Ptr, temp2?.Ptr ?? IntPtr.Zero);
        }

        public bool Front(STBox bbox)
        {
            using var _held = MEOSHold.Of(this, bbox);

            return Meos.FrontTspatialStbox(this.Ptr, bbox?.Ptr ?? IntPtr.Zero);
        }

        public bool Front(TSpatial temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.FrontTspatialTspatial(this.Ptr, temp2?.Ptr ?? IntPtr.Zero);
        }

        public bool Left(STBox bbox)
        {
            using var _held = MEOSHold.Of(this, bbox);

            return Meos.LeftTspatialStbox(this.Ptr, bbox?.Ptr ?? IntPtr.Zero);
        }

        public bool Left(TSpatial temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.LeftTspatialTspatial(this.Ptr, temp2?.Ptr ?? IntPtr.Zero);
        }

        public bool Overabove(STBox bbox)
        {
            using var _held = MEOSHold.Of(this, bbox);

            return Meos.OveraboveTspatialStbox(this.Ptr, bbox?.Ptr ?? IntPtr.Zero);
        }

        public bool Overabove(TSpatial temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.OveraboveTspatialTspatial(this.Ptr, temp2?.Ptr ?? IntPtr.Zero);
        }

        public bool Overafter(STBox bbox)
        {
            using var _held = MEOSHold.Of(this, bbox);

            return Meos.OverafterTspatialStbox(this.Ptr, bbox?.Ptr ?? IntPtr.Zero);
        }

        public bool Overafter(TSpatial temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.OverafterTspatialTspatial(this.Ptr, temp2?.Ptr ?? IntPtr.Zero);
        }

        public bool Overback(STBox bbox)
        {
            using var _held = MEOSHold.Of(this, bbox);

            return Meos.OverbackTspatialStbox(this.Ptr, bbox?.Ptr ?? IntPtr.Zero);
        }

        public bool Overback(TSpatial temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.OverbackTspatialTspatial(this.Ptr, temp2?.Ptr ?? IntPtr.Zero);
        }

        public bool Overbefore(STBox bbox)
        {
            using var _held = MEOSHold.Of(this, bbox);

            return Meos.OverbeforeTspatialStbox(this.Ptr, bbox?.Ptr ?? IntPtr.Zero);
        }

        public bool Overbefore(TSpatial temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.OverbeforeTspatialTspatial(this.Ptr, temp2?.Ptr ?? IntPtr.Zero);
        }

        public bool Overbelow(STBox bbox)
        {
            using var _held = MEOSHold.Of(this, bbox);

            return Meos.OverbelowTspatialStbox(this.Ptr, bbox?.Ptr ?? IntPtr.Zero);
        }

        public bool Overbelow(TSpatial temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.OverbelowTspatialTspatial(this.Ptr, temp2?.Ptr ?? IntPtr.Zero);
        }

        public bool Overfront(STBox bbox)
        {
            using var _held = MEOSHold.Of(this, bbox);

            return Meos.OverfrontTspatialStbox(this.Ptr, bbox?.Ptr ?? IntPtr.Zero);
        }

        public bool Overfront(TSpatial temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.OverfrontTspatialTspatial(this.Ptr, temp2?.Ptr ?? IntPtr.Zero);
        }

        public bool Overlaps(STBox bbox)
        {
            using var _held = MEOSHold.Of(this, bbox);

            return Meos.OverlapsTspatialStbox(this.Ptr, bbox?.Ptr ?? IntPtr.Zero);
        }

        public bool Overlaps(TSpatial temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.OverlapsTspatialTspatial(this.Ptr, temp2?.Ptr ?? IntPtr.Zero);
        }

        public bool Overleft(STBox bbox)
        {
            using var _held = MEOSHold.Of(this, bbox);

            return Meos.OverleftTspatialStbox(this.Ptr, bbox?.Ptr ?? IntPtr.Zero);
        }

        public bool Overleft(TSpatial temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.OverleftTspatialTspatial(this.Ptr, temp2?.Ptr ?? IntPtr.Zero);
        }

        public bool Overright(STBox bbox)
        {
            using var _held = MEOSHold.Of(this, bbox);

            return Meos.OverrightTspatialStbox(this.Ptr, bbox?.Ptr ?? IntPtr.Zero);
        }

        public bool Overright(TSpatial temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.OverrightTspatialTspatial(this.Ptr, temp2?.Ptr ?? IntPtr.Zero);
        }

        public bool Right(STBox bbox)
        {
            using var _held = MEOSHold.Of(this, bbox);

            return Meos.RightTspatialStbox(this.Ptr, bbox?.Ptr ?? IntPtr.Zero);
        }

        public bool Right(TSpatial temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.RightTspatialTspatial(this.Ptr, temp2?.Ptr ?? IntPtr.Zero);
        }

        public int SRID()
        {
            using var _held = MEOSHold.Of(this);

            return Meos.TspatialSrid(this.Ptr);
        }

        public bool Same(STBox bbox)
        {
            using var _held = MEOSHold.Of(this, bbox);

            return Meos.SameTspatialStbox(this.Ptr, bbox?.Ptr ?? IntPtr.Zero);
        }

        public bool Same(TSpatial temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.SameTspatialTspatial(this.Ptr, temp2?.Ptr ?? IntPtr.Zero);
        }

        public Temporal? SetSRID(int srid)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.TspatialSetSrid(this.Ptr, srid));
        }

        public STBox? ToStbox()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapSTBox(Meos.TspatialToStbox(this.Ptr));
        }

        public Temporal? Transform(int srid)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.TspatialTransform(this.Ptr, srid));
        }

        public Temporal? TransformPipeline(string pipelinestr, int srid, bool is_forward)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.TspatialTransformPipeline(this.Ptr, pipelinestr, srid, is_forward));
        }

        public static string[] AsEWKTArray(Temporal[] temparr, int maxdd)
        {
            using var _held = MEOSHold.Of([.. temparr]);

            MEOSConvert.RefuseNull(temparr);

            IntPtr[] _temparrValues = new IntPtr[temparr.Length];
            for (int i = 0; i < temparr.Length; i++)
            {
                _temparrValues[i] = temparr[i].Ptr;
            }

            GCHandle _temparr = GCHandle.Alloc(_temparrValues, GCHandleType.Pinned);
            try
            {
                return Meos.TspatialarrAsEwkt(_temparr.AddrOfPinnedObject(), temparr.Length, maxdd);
            }
            finally
            {
                _temparr.Free();
            }
        }

        public new static string[] AsTextArray(Temporal[] temparr, int maxdd)
        {
            using var _held = MEOSHold.Of([.. temparr]);

            MEOSConvert.RefuseNull(temparr);

            IntPtr[] _temparrValues = new IntPtr[temparr.Length];
            for (int i = 0; i < temparr.Length; i++)
            {
                _temparrValues[i] = temparr[i].Ptr;
            }

            GCHandle _temparr = GCHandle.Alloc(_temparrValues, GCHandleType.Pinned);
            try
            {
                return Meos.TspatialarrAsText(_temparr.AddrOfPinnedObject(), temparr.Length, maxdd);
            }
            finally
            {
                _temparr.Free();
            }
        }

    }
}
