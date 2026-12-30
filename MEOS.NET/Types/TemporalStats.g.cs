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
    /// <summary>The statistics of an array of temporal values: the SpanStats of their time spans, which time answers, and, for temporal numbers, the one of their value spans, which value answers. MEOS registers it in no enum, so it names no temptype.</summary>
    [System.CodeDom.Compiler.GeneratedCode("MEOS.NET.ObjectGen", "0.1.0")]
    public class TemporalStats : Value
    {
        /// <summary>The value at <paramref name="ptr"/>, owned by
        /// <paramref name="owner"/>, or by a new owner releasing it with
        /// <c>temporal_stats_free</c> where none is given.</summary>
        internal TemporalStats(IntPtr ptr, MEOSHandle? owner = null)
            : base(ptr, owner ?? new MEOSHandle(ptr, static p => Meos.TemporalStatsFree(p))) { }

        public void Free()
        {
            this.Dispose();
        }

        public double Joinsel(string oper, TemporalStats stats2)
        {
            using var _held = MEOSHold.Of(this, stats2);

            return Meos.TemporalStatsJoinsel(this.Ptr, Meos.MeosoperFromString(oper), stats2?.Ptr ?? IntPtr.Zero);
        }

        public double Sel(string oper, TBox bbox)
        {
            using var _held = MEOSHold.Of(this, bbox);

            return Meos.TemporalStatsSel(this.Ptr, Meos.MeosoperFromString(oper), bbox?.Ptr ?? IntPtr.Zero);
        }

        public byte[]? Serialize()
        {
            using var _held = MEOSHold.Of(this);

            IntPtr _size_out = Marshal.AllocHGlobal(sizeof(long));
            try
            {
                IntPtr _bytes = Meos.TemporalStatsSerialize(this.Ptr, _size_out);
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

        public SpanStats? Time()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapSpanStats(Meos.TemporalStatsTime(this.Ptr));
        }

        public SpanStats? Value()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapSpanStats(Meos.TemporalStatsValue(this.Ptr));
        }

        public static TemporalStats? Deserialize(byte[] bytes)
        {
            GCHandle _bytes = GCHandle.Alloc(bytes, GCHandleType.Pinned);
            try
            {
                return MEOSFactory.WrapTemporalStats(Meos.TemporalStatsDeserialize(_bytes.AddrOfPinnedObject(), (ulong) bytes.Length));
            }
            finally
            {
                _bytes.Free();
            }
        }

        public static TemporalStats? Make(Temporal[] temparr, int nbins)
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
                return MEOSFactory.WrapTemporalStats(Meos.TemporalStatsMake(_temparr.AddrOfPinnedObject(), temparr.Length, nbins));
            }
            finally
            {
                _temparr.Free();
            }
        }

    }
}
