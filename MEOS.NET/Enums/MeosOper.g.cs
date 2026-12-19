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
    /// <summary>The MEOS <c>MeosOper</c> enum, from <c>meos_catalog.h</c>.</summary>
    [System.CodeDom.Compiler.GeneratedCode("MEOS.NET.ObjectGen", "0.1.0")]
    public enum MeosOper
    {
        /// <summary><c>UNKNOWN_OP</c></summary>
        UNKNOWN_OP = 0,

        /// <summary><c>EQ_OP</c></summary>
        EQ_OP = 1,

        /// <summary><c>NE_OP</c></summary>
        NE_OP = 2,

        /// <summary><c>LT_OP</c></summary>
        LT_OP = 3,

        /// <summary><c>LE_OP</c></summary>
        LE_OP = 4,

        /// <summary><c>GT_OP</c></summary>
        GT_OP = 5,

        /// <summary><c>GE_OP</c></summary>
        GE_OP = 6,

        /// <summary><c>ADJACENT_OP</c></summary>
        ADJACENT_OP = 7,

        /// <summary><c>UNION_OP</c></summary>
        UNION_OP = 8,

        /// <summary><c>MINUS_OP</c></summary>
        MINUS_OP = 9,

        /// <summary><c>INTERSECT_OP</c></summary>
        INTERSECT_OP = 10,

        /// <summary><c>OVERLAPS_OP</c></summary>
        OVERLAPS_OP = 11,

        /// <summary><c>CONTAINS_OP</c></summary>
        CONTAINS_OP = 12,

        /// <summary><c>CONTAINED_OP</c></summary>
        CONTAINED_OP = 13,

        /// <summary><c>SAME_OP</c></summary>
        SAME_OP = 14,

        /// <summary><c>LEFT_OP</c></summary>
        LEFT_OP = 15,

        /// <summary><c>OVERLEFT_OP</c></summary>
        OVERLEFT_OP = 16,

        /// <summary><c>RIGHT_OP</c></summary>
        RIGHT_OP = 17,

        /// <summary><c>OVERRIGHT_OP</c></summary>
        OVERRIGHT_OP = 18,

        /// <summary><c>BELOW_OP</c></summary>
        BELOW_OP = 19,

        /// <summary><c>OVERBELOW_OP</c></summary>
        OVERBELOW_OP = 20,

        /// <summary><c>ABOVE_OP</c></summary>
        ABOVE_OP = 21,

        /// <summary><c>OVERABOVE_OP</c></summary>
        OVERABOVE_OP = 22,

        /// <summary><c>FRONT_OP</c></summary>
        FRONT_OP = 23,

        /// <summary><c>OVERFRONT_OP</c></summary>
        OVERFRONT_OP = 24,

        /// <summary><c>BACK_OP</c></summary>
        BACK_OP = 25,

        /// <summary><c>OVERBACK_OP</c></summary>
        OVERBACK_OP = 26,

        /// <summary><c>BEFORE_OP</c></summary>
        BEFORE_OP = 27,

        /// <summary><c>OVERBEFORE_OP</c></summary>
        OVERBEFORE_OP = 28,

        /// <summary><c>AFTER_OP</c></summary>
        AFTER_OP = 29,

        /// <summary><c>OVERAFTER_OP</c></summary>
        OVERAFTER_OP = 30,

        /// <summary><c>EVEREQ_OP</c></summary>
        EVEREQ_OP = 31,

        /// <summary><c>EVERNE_OP</c></summary>
        EVERNE_OP = 32,

        /// <summary><c>EVERLT_OP</c></summary>
        EVERLT_OP = 33,

        /// <summary><c>EVERLE_OP</c></summary>
        EVERLE_OP = 34,

        /// <summary><c>EVERGT_OP</c></summary>
        EVERGT_OP = 35,

        /// <summary><c>EVERGE_OP</c></summary>
        EVERGE_OP = 36,

        /// <summary><c>ALWAYSEQ_OP</c></summary>
        ALWAYSEQ_OP = 37,

        /// <summary><c>ALWAYSNE_OP</c></summary>
        ALWAYSNE_OP = 38,

        /// <summary><c>ALWAYSLT_OP</c></summary>
        ALWAYSLT_OP = 39,

        /// <summary><c>ALWAYSLE_OP</c></summary>
        ALWAYSLE_OP = 40,

        /// <summary><c>ALWAYSGT_OP</c></summary>
        ALWAYSGT_OP = 41,

        /// <summary><c>ALWAYSGE_OP</c></summary>
        ALWAYSGE_OP = 42,

        /// <summary><c>TEMPCONTAINS_OP</c></summary>
        TEMPCONTAINS_OP = 43,

        /// <summary><c>TEMPCONTAINED_OP</c></summary>
        TEMPCONTAINED_OP = 44,

        /// <summary><c>EVEROVERLAPS_OP</c></summary>
        EVEROVERLAPS_OP = 45,

        /// <summary><c>ALWAYSOVERLAPS_OP</c></summary>
        ALWAYSOVERLAPS_OP = 46,

    }
}
