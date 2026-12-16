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
    /// <summary>The MEOS functions <c>pgsql_compat.h</c> declares.</summary>
    public static partial class Meos
    {
        public static bool MeosPcPointEnsureFinite(IntPtr pcpt)
            => SafeExecution<bool>(() => Native.MeosPcPointEnsureFinite(pcpt));

        public static IntPtr MeosPcPointSerialize(IntPtr pcpt)
            => SafeExecution<IntPtr>(() => Native.MeosPcPointSerialize(pcpt));

        public static IntPtr MeosPcPointDeserialize(IntPtr serpt, IntPtr schema)
            => SafeExecution<IntPtr>(() => Native.MeosPcPointDeserialize(serpt, schema));

        public static ulong MeosPcPatchSerializedSize(IntPtr patch)
            => SafeExecution<ulong>(() => Native.MeosPcPatchSerializedSize(patch));

        public static IntPtr MeosPcPatchSerialize(IntPtr patch_in, IntPtr userdata)
            => SafeExecution<IntPtr>(() => Native.MeosPcPatchSerialize(patch_in, userdata));

        public static IntPtr MeosPcPatchSerializeToUncompressed(IntPtr patch_in)
            => SafeExecution<IntPtr>(() => Native.MeosPcPatchSerializeToUncompressed(patch_in));

        public static IntPtr MeosPcPatchDeserialize(IntPtr serpatch, IntPtr schema)
            => SafeExecution<IntPtr>(() => Native.MeosPcPatchDeserialize(serpatch, schema));

    }
}
