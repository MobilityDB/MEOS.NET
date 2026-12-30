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
    /// <summary>MEOS's in-memory SP-tree, the R-tree's sibling over the same key types. MEOS registers it in no enum, so it names no temptype.</summary>
    [System.CodeDom.Compiler.GeneratedCode("MEOS.NET.ObjectGen", "0.1.0")]
    public class SPTree : Value
    {
        /// <summary>The value at <paramref name="ptr"/>, owned by
        /// <paramref name="owner"/>, or by a new owner releasing it with
        /// <c>sptree_free</c> where none is given.</summary>
        internal SPTree(IntPtr ptr, MEOSHandle? owner = null)
            : base(ptr, owner ?? new MEOSHandle(ptr, static p => Meos.SptreeFree(p))) { }

        public void Free()
        {
            this.Dispose();
        }

        public int Height()
        {
            using var _held = MEOSHold.Of(this);

            return Meos.SptreeHeight(this.Ptr);
        }

        public bool InsertSpan(Span bbox, long id)
        {
            using var _held = MEOSHold.Of(this, bbox);

            return Meos.SptreeInsertSpan(this.Ptr, bbox?.Ptr ?? IntPtr.Zero, id);
        }

        public bool InsertStbox(STBox bbox, long id)
        {
            using var _held = MEOSHold.Of(this, bbox);

            return Meos.SptreeInsertStbox(this.Ptr, bbox?.Ptr ?? IntPtr.Zero, id);
        }

        public bool InsertTbox(TBox bbox, long id)
        {
            using var _held = MEOSHold.Of(this, bbox);

            return Meos.SptreeInsertTbox(this.Ptr, bbox?.Ptr ?? IntPtr.Zero, id);
        }

        public bool InsertTemporal(Temporal temp, long id)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.SptreeInsertTemporal(this.Ptr, temp?.Ptr ?? IntPtr.Zero, id);
        }

        public bool InsertTemporalSplit(Temporal temp, long id, int maxboxes)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.SptreeInsertTemporalSplit(this.Ptr, temp?.Ptr ?? IntPtr.Zero, id, maxboxes);
        }

        public bool InsertTpcbox(TPCBox bbox, long id)
        {
            using var _held = MEOSHold.Of(this, bbox);

            return Meos.SptreeInsertTpcbox(this.Ptr, bbox?.Ptr ?? IntPtr.Zero, id);
        }

        public int Join(SPTree sptree2, string op, MeosArray result)
        {
            using var _held = MEOSHold.Of(this, sptree2, result);

            return Meos.SptreeJoin(this.Ptr, sptree2?.Ptr ?? IntPtr.Zero, Meos.IndexsearchopFromString(op), result?.Ptr ?? IntPtr.Zero);
        }

        public bool LoadSpan(Span[] boxes, long[] ids)
        {
            using var _held = MEOSHold.Of([this, .. boxes]);

            if (ids.Length != boxes.Length)
            {
                throw new ArgumentException(
                    "ids and boxes are read in step, so they hold the same number of elements.");
            }

            MEOSConvert.RefuseNull(boxes);

            IntPtr _boxes = Marshal.AllocHGlobal(24 * Math.Max(boxes.Length, 1));
            byte[] _boxesValue = new byte[24];
            for (int i = 0; i < boxes.Length; i++)
            {
                Marshal.Copy(boxes[i].Ptr, _boxesValue, 0, 24);
                Marshal.Copy(_boxesValue, 0, IntPtr.Add(_boxes, i * 24), 24);
            }

            GCHandle _ids = GCHandle.Alloc(ids, GCHandleType.Pinned);
            try
            {
                return Meos.SptreeLoadSpan(this.Ptr, _boxes, _ids.AddrOfPinnedObject(), ids.Length);
            }
            finally
            {
                Marshal.FreeHGlobal(_boxes);
                _ids.Free();
            }
        }

        public bool LoadStbox(STBox[] boxes, long[] ids)
        {
            using var _held = MEOSHold.Of([this, .. boxes]);

            if (ids.Length != boxes.Length)
            {
                throw new ArgumentException(
                    "ids and boxes are read in step, so they hold the same number of elements.");
            }

            MEOSConvert.RefuseNull(boxes);

            IntPtr _boxes = Marshal.AllocHGlobal(80 * Math.Max(boxes.Length, 1));
            byte[] _boxesValue = new byte[80];
            for (int i = 0; i < boxes.Length; i++)
            {
                Marshal.Copy(boxes[i].Ptr, _boxesValue, 0, 80);
                Marshal.Copy(_boxesValue, 0, IntPtr.Add(_boxes, i * 80), 80);
            }

            GCHandle _ids = GCHandle.Alloc(ids, GCHandleType.Pinned);
            try
            {
                return Meos.SptreeLoadStbox(this.Ptr, _boxes, _ids.AddrOfPinnedObject(), ids.Length);
            }
            finally
            {
                Marshal.FreeHGlobal(_boxes);
                _ids.Free();
            }
        }

        public bool LoadTbox(TBox[] boxes, long[] ids)
        {
            using var _held = MEOSHold.Of([this, .. boxes]);

            if (ids.Length != boxes.Length)
            {
                throw new ArgumentException(
                    "ids and boxes are read in step, so they hold the same number of elements.");
            }

            MEOSConvert.RefuseNull(boxes);

            IntPtr _boxes = Marshal.AllocHGlobal(56 * Math.Max(boxes.Length, 1));
            byte[] _boxesValue = new byte[56];
            for (int i = 0; i < boxes.Length; i++)
            {
                Marshal.Copy(boxes[i].Ptr, _boxesValue, 0, 56);
                Marshal.Copy(_boxesValue, 0, IntPtr.Add(_boxes, i * 56), 56);
            }

            GCHandle _ids = GCHandle.Alloc(ids, GCHandleType.Pinned);
            try
            {
                return Meos.SptreeLoadTbox(this.Ptr, _boxes, _ids.AddrOfPinnedObject(), ids.Length);
            }
            finally
            {
                Marshal.FreeHGlobal(_boxes);
                _ids.Free();
            }
        }

        public bool LoadTpcbox(TPCBox[] boxes, long[] ids)
        {
            using var _held = MEOSHold.Of([this, .. boxes]);

            if (ids.Length != boxes.Length)
            {
                throw new ArgumentException(
                    "ids and boxes are read in step, so they hold the same number of elements.");
            }

            MEOSConvert.RefuseNull(boxes);

            IntPtr _boxes = Marshal.AllocHGlobal(88 * Math.Max(boxes.Length, 1));
            byte[] _boxesValue = new byte[88];
            for (int i = 0; i < boxes.Length; i++)
            {
                Marshal.Copy(boxes[i].Ptr, _boxesValue, 0, 88);
                Marshal.Copy(_boxesValue, 0, IntPtr.Add(_boxes, i * 88), 88);
            }

            GCHandle _ids = GCHandle.Alloc(ids, GCHandleType.Pinned);
            try
            {
                return Meos.SptreeLoadTpcbox(this.Ptr, _boxes, _ids.AddrOfPinnedObject(), ids.Length);
            }
            finally
            {
                Marshal.FreeHGlobal(_boxes);
                _ids.Free();
            }
        }

        public long MemSize()
        {
            using var _held = MEOSHold.Of(this);

            return Meos.SptreeMemSize(this.Ptr);
        }

        public int NumEntries()
        {
            using var _held = MEOSHold.Of(this);

            return Meos.SptreeNumEntries(this.Ptr);
        }

        public int SearchSpan(string op, Span query, MeosArray result)
        {
            using var _held = MEOSHold.Of(this, query, result);

            return Meos.SptreeSearchSpan(this.Ptr, Meos.IndexsearchopFromString(op), query?.Ptr ?? IntPtr.Zero, result?.Ptr ?? IntPtr.Zero);
        }

        public int SearchStbox(string op, STBox query, MeosArray result)
        {
            using var _held = MEOSHold.Of(this, query, result);

            return Meos.SptreeSearchStbox(this.Ptr, Meos.IndexsearchopFromString(op), query?.Ptr ?? IntPtr.Zero, result?.Ptr ?? IntPtr.Zero);
        }

        public int SearchTbox(string op, TBox query, MeosArray result)
        {
            using var _held = MEOSHold.Of(this, query, result);

            return Meos.SptreeSearchTbox(this.Ptr, Meos.IndexsearchopFromString(op), query?.Ptr ?? IntPtr.Zero, result?.Ptr ?? IntPtr.Zero);
        }

        public int SearchTemporal(string op, Temporal temp, MeosArray result)
        {
            using var _held = MEOSHold.Of(this, temp, result);

            return Meos.SptreeSearchTemporal(this.Ptr, Meos.IndexsearchopFromString(op), temp?.Ptr ?? IntPtr.Zero, result?.Ptr ?? IntPtr.Zero);
        }

        public int SearchTemporalDedup(string op, Temporal temp, int maxboxes, MeosArray result)
        {
            using var _held = MEOSHold.Of(this, temp, result);

            return Meos.SptreeSearchTemporalDedup(this.Ptr, Meos.IndexsearchopFromString(op), temp?.Ptr ?? IntPtr.Zero, maxboxes, result?.Ptr ?? IntPtr.Zero);
        }

        public int SearchTpcbox(string op, TPCBox query, MeosArray result)
        {
            using var _held = MEOSHold.Of(this, query, result);

            return Meos.SptreeSearchTpcbox(this.Ptr, Meos.IndexsearchopFromString(op), query?.Ptr ?? IntPtr.Zero, result?.Ptr ?? IntPtr.Zero);
        }

        public static SPTree? CreateBigintspan(string kind)
            => MEOSFactory.WrapSPTree(Meos.SptreeCreateBigintspan(Meos.SptreekindFromString(kind)));

        public static SPTree? CreateDatespan(string kind)
            => MEOSFactory.WrapSPTree(Meos.SptreeCreateDatespan(Meos.SptreekindFromString(kind)));

        public static SPTree? CreateFloatspan(string kind)
            => MEOSFactory.WrapSPTree(Meos.SptreeCreateFloatspan(Meos.SptreekindFromString(kind)));

        public static SPTree? CreateIntspan(string kind)
            => MEOSFactory.WrapSPTree(Meos.SptreeCreateIntspan(Meos.SptreekindFromString(kind)));

        public static SPTree? CreateStbox(string kind)
            => MEOSFactory.WrapSPTree(Meos.SptreeCreateStbox(Meos.SptreekindFromString(kind)));

        public static SPTree? CreateTbox(string kind)
            => MEOSFactory.WrapSPTree(Meos.SptreeCreateTbox(Meos.SptreekindFromString(kind)));

        public static SPTree? CreateTpcbox(string kind)
            => MEOSFactory.WrapSPTree(Meos.SptreeCreateTpcbox(Meos.SptreekindFromString(kind)));

        public static SPTree? CreateTstzspan(string kind)
            => MEOSFactory.WrapSPTree(Meos.SptreeCreateTstzspan(Meos.SptreekindFromString(kind)));

    }
}
