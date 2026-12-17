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
    /// <summary>The MEOS functions <c>pg_bool.h</c> declares.</summary>
    public static partial class Meos
    {
        public static bool BoolEq(bool arg1, bool arg2)
            => SafeExecution<bool>(() => Native.BoolEq(arg1, arg2));

        public static bool BoolGe(bool arg1, bool arg2)
            => SafeExecution<bool>(() => Native.BoolGe(arg1, arg2));

        public static bool BoolGt(bool arg1, bool arg2)
            => SafeExecution<bool>(() => Native.BoolGt(arg1, arg2));

        public static uint BoolHash(bool arg)
            => SafeExecution<uint>(() => Native.BoolHash(arg));

        public static ulong BoolHashExtended(bool arg, long seed)
            => SafeExecution<ulong>(() => Native.BoolHashExtended(arg, seed));

        public static bool BoolLe(bool arg1, bool arg2)
            => SafeExecution<bool>(() => Native.BoolLe(arg1, arg2));

        public static bool BoolLt(bool arg1, bool arg2)
            => SafeExecution<bool>(() => Native.BoolLt(arg1, arg2));

        public static bool BoolNe(bool arg1, bool arg2)
            => SafeExecution<bool>(() => Native.BoolNe(arg1, arg2));

        public static IntPtr BoolToText(bool b)
            => SafeExecution<IntPtr>(() => Native.BoolToText(b));

    }
}
