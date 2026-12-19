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
    /// <summary>The MEOS <c>MeosType</c> enum, from <c>meos_catalog.h</c>.</summary>
    [System.CodeDom.Compiler.GeneratedCode("MEOS.NET.ObjectGen", "0.1.0")]
    public enum MeosType
    {
        /// <summary><c>T_UNKNOWN</c></summary>
        T_UNKNOWN = 0,

        /// <summary><c>T_BOOL</c></summary>
        T_BOOL = 1,

        /// <summary><c>T_DATE</c></summary>
        T_DATE = 2,

        /// <summary><c>T_DATEMULTIRANGE</c></summary>
        T_DATEMULTIRANGE = 3,

        /// <summary><c>T_DATERANGE</c></summary>
        T_DATERANGE = 4,

        /// <summary><c>T_DATESET</c></summary>
        T_DATESET = 5,

        /// <summary><c>T_DATESPAN</c></summary>
        T_DATESPAN = 6,

        /// <summary><c>T_DATESPANSET</c></summary>
        T_DATESPANSET = 7,

        /// <summary><c>T_DOUBLE2</c></summary>
        T_DOUBLE2 = 8,

        /// <summary><c>T_DOUBLE3</c></summary>
        T_DOUBLE3 = 9,

        /// <summary><c>T_DOUBLE4</c></summary>
        T_DOUBLE4 = 10,

        /// <summary><c>T_FLOAT8</c></summary>
        T_FLOAT8 = 11,

        /// <summary><c>T_FLOATSET</c></summary>
        T_FLOATSET = 12,

        /// <summary><c>T_FLOATSPAN</c></summary>
        T_FLOATSPAN = 13,

        /// <summary><c>T_FLOATSPANSET</c></summary>
        T_FLOATSPANSET = 14,

        /// <summary><c>T_INT4</c></summary>
        T_INT4 = 15,

        /// <summary><c>T_INT4MULTIRANGE</c></summary>
        T_INT4MULTIRANGE = 16,

        /// <summary><c>T_INT4RANGE</c></summary>
        T_INT4RANGE = 17,

        /// <summary><c>T_INTSET</c></summary>
        T_INTSET = 18,

        /// <summary><c>T_INTSPAN</c></summary>
        T_INTSPAN = 19,

        /// <summary><c>T_INTSPANSET</c></summary>
        T_INTSPANSET = 20,

        /// <summary><c>T_INT8</c></summary>
        T_INT8 = 21,

        /// <summary><c>T_INT8MULTIRANGE</c></summary>
        T_INT8MULTIRANGE = 52,

        /// <summary><c>T_INT8RANGE</c></summary>
        T_INT8RANGE = 53,

        /// <summary><c>T_BIGINTSET</c></summary>
        T_BIGINTSET = 22,

        /// <summary><c>T_BIGINTSPAN</c></summary>
        T_BIGINTSPAN = 23,

        /// <summary><c>T_BIGINTSPANSET</c></summary>
        T_BIGINTSPANSET = 24,

        /// <summary><c>T_STBOX</c></summary>
        T_STBOX = 25,

        /// <summary><c>T_TBOOL</c></summary>
        T_TBOOL = 26,

        /// <summary><c>T_TBOX</c></summary>
        T_TBOX = 27,

        /// <summary><c>T_TDOUBLE2</c></summary>
        T_TDOUBLE2 = 28,

        /// <summary><c>T_TDOUBLE3</c></summary>
        T_TDOUBLE3 = 29,

        /// <summary><c>T_TDOUBLE4</c></summary>
        T_TDOUBLE4 = 30,

        /// <summary><c>T_TEXT</c></summary>
        T_TEXT = 31,

        /// <summary><c>T_TEXTSET</c></summary>
        T_TEXTSET = 32,

        /// <summary><c>T_TFLOAT</c></summary>
        T_TFLOAT = 33,

        /// <summary><c>T_TIMESTAMPTZ</c></summary>
        T_TIMESTAMPTZ = 34,

        /// <summary><c>T_TINT</c></summary>
        T_TINT = 35,

        /// <summary><c>T_TSTZMULTIRANGE</c></summary>
        T_TSTZMULTIRANGE = 36,

        /// <summary><c>T_TSTZRANGE</c></summary>
        T_TSTZRANGE = 37,

        /// <summary><c>T_TSTZSET</c></summary>
        T_TSTZSET = 38,

        /// <summary><c>T_TSTZSPAN</c></summary>
        T_TSTZSPAN = 39,

        /// <summary><c>T_TSTZSPANSET</c></summary>
        T_TSTZSPANSET = 40,

        /// <summary><c>T_TTEXT</c></summary>
        T_TTEXT = 41,

        /// <summary><c>T_GEOMETRY</c></summary>
        T_GEOMETRY = 42,

        /// <summary><c>T_GEOMSET</c></summary>
        T_GEOMSET = 43,

        /// <summary><c>T_GEOGRAPHY</c></summary>
        T_GEOGRAPHY = 44,

        /// <summary><c>T_GEOGSET</c></summary>
        T_GEOGSET = 45,

        /// <summary><c>T_TGEOMPOINT</c></summary>
        T_TGEOMPOINT = 46,

        /// <summary><c>T_TGEOGPOINT</c></summary>
        T_TGEOGPOINT = 47,

        /// <summary><c>T_NPOINT</c></summary>
        T_NPOINT = 48,

        /// <summary><c>T_NPOINTSET</c></summary>
        T_NPOINTSET = 49,

        /// <summary><c>T_NSEGMENT</c></summary>
        T_NSEGMENT = 50,

        /// <summary><c>T_TNPOINT</c></summary>
        T_TNPOINT = 51,

        /// <summary><c>T_POSE</c></summary>
        T_POSE = 54,

        /// <summary><c>T_POSESET</c></summary>
        T_POSESET = 55,

        /// <summary><c>T_TPOSE</c></summary>
        T_TPOSE = 56,

        /// <summary><c>T_CBUFFER</c></summary>
        T_CBUFFER = 57,

        /// <summary><c>T_CBUFFERSET</c></summary>
        T_CBUFFERSET = 58,

        /// <summary><c>T_TCBUFFER</c></summary>
        T_TCBUFFER = 59,

        /// <summary><c>T_TGEOMETRY</c></summary>
        T_TGEOMETRY = 60,

        /// <summary><c>T_TGEOGRAPHY</c></summary>
        T_TGEOGRAPHY = 61,

        /// <summary><c>T_TRGEOMETRY</c></summary>
        T_TRGEOMETRY = 62,

        /// <summary><c>T_JSONB</c></summary>
        T_JSONB = 63,

        /// <summary><c>T_JSONPATH</c></summary>
        T_JSONPATH = 64,

        /// <summary><c>T_JSONBSET</c></summary>
        T_JSONBSET = 65,

        /// <summary><c>T_TJSONB</c></summary>
        T_TJSONB = 66,

        /// <summary><c>T_TBIGINT</c></summary>
        T_TBIGINT = 67,

        /// <summary><c>T_H3INDEX</c></summary>
        T_H3INDEX = 68,

        /// <summary><c>T_H3INDEXSET</c></summary>
        T_H3INDEXSET = 69,

        /// <summary><c>T_TH3INDEX</c></summary>
        T_TH3INDEX = 70,

        /// <summary><c>T_QUADBIN</c></summary>
        T_QUADBIN = 71,

        /// <summary><c>T_QUADBINSET</c></summary>
        T_QUADBINSET = 72,

        /// <summary><c>T_TQUADBIN</c></summary>
        T_TQUADBIN = 73,

        /// <summary><c>T_PCPOINT</c></summary>
        T_PCPOINT = 74,

        /// <summary><c>T_PCPOINTSET</c></summary>
        T_PCPOINTSET = 75,

        /// <summary><c>T_TPCPOINT</c></summary>
        T_TPCPOINT = 76,

        /// <summary><c>T_PCPATCH</c></summary>
        T_PCPATCH = 77,

        /// <summary><c>T_PCPATCHSET</c></summary>
        T_PCPATCHSET = 78,

        /// <summary><c>T_TPCPATCH</c></summary>
        T_TPCPATCH = 79,

        /// <summary><c>T_TPCBOX</c></summary>
        T_TPCBOX = 80,

        /// <summary><c>T_RAQUET</c></summary>
        T_RAQUET = 81,

        /// <summary><c>T_POSECHAIN</c></summary>
        T_POSECHAIN = 82,

        /// <summary><c>T_POSECHAINSET</c></summary>
        T_POSECHAINSET = 83,

        /// <summary><c>T_TPOSECHAIN</c></summary>
        T_TPOSECHAIN = 84,

        /// <summary><c>T_S2CELL</c></summary>
        T_S2CELL = 85,

        /// <summary><c>T_S2CELLSET</c></summary>
        T_S2CELLSET = 86,

        /// <summary><c>T_TS2CELL</c></summary>
        T_TS2CELL = 87,

        /// <summary><c>T_RASTER</c></summary>
        T_RASTER = 88,

        /// <summary><c>NUM_MEOS_TYPES</c></summary>
        NUM_MEOS_TYPES = 89,

    }
}
