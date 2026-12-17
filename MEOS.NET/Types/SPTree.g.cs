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

        public bool Insert(IntPtr bbox, long id)
        {
            using var _held = MEOSHold.Of(this);

            return Meos.SptreeInsert(this.Ptr, bbox, id);
        }

        public bool InsertTemporal(Temporal temp, long id)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.SptreeInsertTemporal(this.Ptr, temp.Ptr, id);
        }

        public bool InsertTemporalSplit(Temporal temp, long id, int maxboxes)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.SptreeInsertTemporalSplit(this.Ptr, temp.Ptr, id, maxboxes);
        }

        public int Join(SPTree sptree2, string op, MeosArray result)
        {
            using var _held = MEOSHold.Of(this, sptree2, result);

            return Meos.SptreeJoin(this.Ptr, sptree2.Ptr, Meos.IndexsearchopFromString(op), result.Ptr);
        }

        public bool Load(IntPtr boxes, long[] ids)
        {
            using var _held = MEOSHold.Of(this);

            GCHandle _ids = GCHandle.Alloc(ids, GCHandleType.Pinned);
            try
            {
                return Meos.SptreeLoad(this.Ptr, boxes, _ids.AddrOfPinnedObject(), ids.Length);
            }
            finally
            {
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

        public int Search(string op, IntPtr query, MeosArray result)
        {
            using var _held = MEOSHold.Of(this, result);

            return Meos.SptreeSearch(this.Ptr, Meos.IndexsearchopFromString(op), query, result.Ptr);
        }

        public int SearchTemporal(string op, Temporal temp, MeosArray result)
        {
            using var _held = MEOSHold.Of(this, temp, result);

            return Meos.SptreeSearchTemporal(this.Ptr, Meos.IndexsearchopFromString(op), temp.Ptr, result.Ptr);
        }

        public int SearchTemporalDedup(string op, Temporal temp, int maxboxes, MeosArray result)
        {
            using var _held = MEOSHold.Of(this, temp, result);

            return Meos.SptreeSearchTemporalDedup(this.Ptr, Meos.IndexsearchopFromString(op), temp.Ptr, maxboxes, result.Ptr);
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
