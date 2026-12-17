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
        IndexOverlaps = 0,

        /// <summary><c>INDEX_CONTAINS</c></summary>
        IndexContains = 1,

        /// <summary><c>INDEX_CONTAINED_BY</c></summary>
        IndexContainedBy = 2,

        /// <summary><c>INDEX_LEFT</c></summary>
        IndexLeft = 3,

        /// <summary><c>INDEX_OVERLEFT</c></summary>
        IndexOverleft = 4,

        /// <summary><c>INDEX_RIGHT</c></summary>
        IndexRight = 5,

        /// <summary><c>INDEX_OVERRIGHT</c></summary>
        IndexOverright = 6,

        /// <summary><c>INDEX_BELOW</c></summary>
        IndexBelow = 7,

        /// <summary><c>INDEX_OVERBELOW</c></summary>
        IndexOverbelow = 8,

        /// <summary><c>INDEX_ABOVE</c></summary>
        IndexAbove = 9,

        /// <summary><c>INDEX_OVERABOVE</c></summary>
        IndexOverabove = 10,

        /// <summary><c>INDEX_FRONT</c></summary>
        IndexFront = 11,

        /// <summary><c>INDEX_OVERFRONT</c></summary>
        IndexOverfront = 12,

        /// <summary><c>INDEX_BACK</c></summary>
        IndexBack = 13,

        /// <summary><c>INDEX_OVERBACK</c></summary>
        IndexOverback = 14,

        /// <summary><c>INDEX_BEFORE</c></summary>
        IndexBefore = 15,

        /// <summary><c>INDEX_OVERBEFORE</c></summary>
        IndexOverbefore = 16,

        /// <summary><c>INDEX_AFTER</c></summary>
        IndexAfter = 17,

        /// <summary><c>INDEX_OVERAFTER</c></summary>
        IndexOverafter = 18,

        /// <summary><c>INDEX_SAME</c></summary>
        IndexSame = 19,

        /// <summary><c>INDEX_ADJACENT</c></summary>
        IndexAdjacent = 20,

    }
}
