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

using MEOS.NET.Structures;

namespace MEOS.NET.Functions
{
    /// <summary>The MEOS functions <c>meos_cellindex.h</c> declares.</summary>
    public static partial class Meos
    {
        public static IntPtr TcellindexGetResolution(IntPtr temp)
            => SafeExecution<IntPtr>(() => Native.TcellindexGetResolution(temp));

        public static IntPtr TcellindexIsValidCell(IntPtr temp)
            => SafeExecution<IntPtr>(() => Native.TcellindexIsValidCell(temp));

        public static IntPtr TcellindexCellToParent(IntPtr temp, int resolution)
            => SafeExecution<IntPtr>(() => Native.TcellindexCellToParent(temp, resolution));

        public static IntPtr TcellindexCellToPoint(IntPtr temp)
            => SafeExecution<IntPtr>(() => Native.TcellindexCellToPoint(temp));

        public static IntPtr TcellindexCellToBoundary(IntPtr temp)
            => SafeExecution<IntPtr>(() => Native.TcellindexCellToBoundary(temp));

        public static IntPtr TcellindexCellArea(IntPtr temp)
            => SafeExecution<IntPtr>(() => Native.TcellindexCellArea(temp));

        public static IntPtr TcellindexAtStbox(IntPtr temp, IntPtr bbox, bool border_inc)
            => SafeExecution<IntPtr>(() => Native.TcellindexAtStbox(temp, bbox, border_inc));

        public static IntPtr TcellindexMinusStbox(IntPtr temp, IntPtr bbox, bool border_inc)
            => SafeExecution<IntPtr>(() => Native.TcellindexMinusStbox(temp, bbox, border_inc));

        public static int EverOverlapsTcellindexStbox(IntPtr temp, IntPtr bbox)
            => SafeExecution<int>(() => Native.EverOverlapsTcellindexStbox(temp, bbox));

        public static int AlwaysOverlapsTcellindexStbox(IntPtr temp, IntPtr bbox)
            => SafeExecution<int>(() => Native.AlwaysOverlapsTcellindexStbox(temp, bbox));

        public static int EverOverlapsStboxTcellindex(IntPtr bbox, IntPtr temp)
            => SafeExecution<int>(() => Native.EverOverlapsStboxTcellindex(bbox, temp));

        public static int AlwaysOverlapsStboxTcellindex(IntPtr bbox, IntPtr temp)
            => SafeExecution<int>(() => Native.AlwaysOverlapsStboxTcellindex(bbox, temp));

    }
}
