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

using MEOS.NET.Functions;

namespace MEOS.NET.Types
{
    /// <summary>The MEOS <c>GeomVal</c>, each MEOS value it holds a copy
    /// that outlives the array MEOS answered it in.</summary>
    [System.CodeDom.Compiler.GeneratedCode("MEOS.NET.ObjectGen", "0.1.0")]
    public readonly record struct GeomVal(Geo? Geom, double Val)
    {
        /// <summary>The elements of an array MEOS answered, one address each,
        /// read and the array then released with the function made for it.</summary>
        internal static GeomVal[] FromAnswer(IntPtr[] items, Action<IntPtr, int> release)
        {
            var result = new GeomVal[items.Length];
            for (int i = 0; i < items.Length; i++)
            {
                IntPtr item = items[i];
                result[i] = new GeomVal(
                    Marshal.ReadIntPtr(item, 0) is var _geom && _geom != IntPtr.Zero ? MEOSFactory.WrapGeo(Meos.GeoCopy(_geom)) : null,
                    Marshal.PtrToStructure<double>(IntPtr.Add(item, 8)));
            }

            release(items.Length > 0 ? items[0] : IntPtr.Zero, items.Length);
            return result;
        }
    }
}
