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

namespace MEOS.NET.Enums
{
    /// <summary>The MEOS <c>IndexSearchOp</c> enum, from <c>meos.h</c>.</summary>
    [System.CodeDom.Compiler.GeneratedCode("MEOS.NET.ObjectGen", "0.1.0")]
    public enum IndexSearchOp
    {
        /// <summary><c>INDEX_OVERLAPS</c></summary>
        INDEX_OVERLAPS = 0,

        /// <summary><c>INDEX_CONTAINS</c></summary>
        INDEX_CONTAINS = 1,

        /// <summary><c>INDEX_CONTAINED_BY</c></summary>
        INDEX_CONTAINED_BY = 2,

        /// <summary><c>INDEX_LEFT</c></summary>
        INDEX_LEFT = 3,

        /// <summary><c>INDEX_OVERLEFT</c></summary>
        INDEX_OVERLEFT = 4,

        /// <summary><c>INDEX_RIGHT</c></summary>
        INDEX_RIGHT = 5,

        /// <summary><c>INDEX_OVERRIGHT</c></summary>
        INDEX_OVERRIGHT = 6,

        /// <summary><c>INDEX_BELOW</c></summary>
        INDEX_BELOW = 7,

        /// <summary><c>INDEX_OVERBELOW</c></summary>
        INDEX_OVERBELOW = 8,

        /// <summary><c>INDEX_ABOVE</c></summary>
        INDEX_ABOVE = 9,

        /// <summary><c>INDEX_OVERABOVE</c></summary>
        INDEX_OVERABOVE = 10,

        /// <summary><c>INDEX_FRONT</c></summary>
        INDEX_FRONT = 11,

        /// <summary><c>INDEX_OVERFRONT</c></summary>
        INDEX_OVERFRONT = 12,

        /// <summary><c>INDEX_BACK</c></summary>
        INDEX_BACK = 13,

        /// <summary><c>INDEX_OVERBACK</c></summary>
        INDEX_OVERBACK = 14,

        /// <summary><c>INDEX_BEFORE</c></summary>
        INDEX_BEFORE = 15,

        /// <summary><c>INDEX_OVERBEFORE</c></summary>
        INDEX_OVERBEFORE = 16,

        /// <summary><c>INDEX_AFTER</c></summary>
        INDEX_AFTER = 17,

        /// <summary><c>INDEX_OVERAFTER</c></summary>
        INDEX_OVERAFTER = 18,

        /// <summary><c>INDEX_SAME</c></summary>
        INDEX_SAME = 19,

        /// <summary><c>INDEX_ADJACENT</c></summary>
        INDEX_ADJACENT = 20,

    }
}
