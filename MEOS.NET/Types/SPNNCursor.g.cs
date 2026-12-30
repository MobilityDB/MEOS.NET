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
    /// <summary>The SP-tree's nearest-neighbour walk, the R-tree cursor's sibling. MEOS registers it in no enum, so it names no temptype.</summary>
    [System.CodeDom.Compiler.GeneratedCode("MEOS.NET.ObjectGen", "0.1.0")]
    public class SPNNCursor : Value
    {
        /// <summary>The value at <paramref name="ptr"/>, owned by
        /// <paramref name="owner"/>, or by a new owner releasing it with
        /// <c>sptree_nn_cursor_close</c> where none is given.</summary>
        internal SPNNCursor(IntPtr ptr, MEOSHandle? owner = null)
            : base(ptr, owner ?? new MEOSHandle(ptr, static p => Meos.SptreeNnCursorClose(p))) { }

        public void Close()
        {
            this.Dispose();
        }

        public IndexNeighbor? Next()
        {
            using var _held = MEOSHold.Of(this);

            IntPtr _id_out = Marshal.AllocHGlobal(8);
            IntPtr _dist_out = Marshal.AllocHGlobal(8);
            try
            {
                if (!Meos.SptreeNnCursorNext(this.Ptr, _id_out, _dist_out))
                {
                    return null;
                }

                return new IndexNeighbor(Marshal.ReadInt64(_id_out), Marshal.PtrToStructure<double>(_dist_out));
            }
            finally
            {
                Marshal.FreeHGlobal(_id_out);
                Marshal.FreeHGlobal(_dist_out);
            }
        }

        public static SPNNCursor? OpenSpan(SPTree sptree, Span query)
        {
            using var _held = MEOSHold.Of(sptree, query);

            return MEOSObject.Keeping(MEOSFactory.WrapSPNNCursor(Meos.SptreeNnCursorOpenSpan(sptree?.Ptr ?? IntPtr.Zero, query?.Ptr ?? IntPtr.Zero)), [sptree]);
        }

        public static SPNNCursor? OpenStbox(SPTree sptree, STBox query)
        {
            using var _held = MEOSHold.Of(sptree, query);

            return MEOSObject.Keeping(MEOSFactory.WrapSPNNCursor(Meos.SptreeNnCursorOpenStbox(sptree?.Ptr ?? IntPtr.Zero, query?.Ptr ?? IntPtr.Zero)), [sptree]);
        }

        public static SPNNCursor? OpenTbox(SPTree sptree, TBox query)
        {
            using var _held = MEOSHold.Of(sptree, query);

            return MEOSObject.Keeping(MEOSFactory.WrapSPNNCursor(Meos.SptreeNnCursorOpenTbox(sptree?.Ptr ?? IntPtr.Zero, query?.Ptr ?? IntPtr.Zero)), [sptree]);
        }

        public static SPNNCursor? OpenTpcbox(SPTree sptree, TPCBox query)
        {
            using var _held = MEOSHold.Of(sptree, query);

            return MEOSObject.Keeping(MEOSFactory.WrapSPNNCursor(Meos.SptreeNnCursorOpenTpcbox(sptree?.Ptr ?? IntPtr.Zero, query?.Ptr ?? IntPtr.Zero)), [sptree]);
        }

    }
}
