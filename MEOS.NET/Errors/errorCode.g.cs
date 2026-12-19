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

namespace MEOS.NET.Errors
{
    /// <summary>Every code MEOS raises with, and what each one means.</summary>
    [System.CodeDom.Compiler.GeneratedCode("MEOS.NET.ObjectGen", "0.1.0")]
    public enum errorCode
    {
        /// <summary>Successful operation (<c>MEOS_SUCCESS</c>).</summary>
        MEOS_SUCCESS = 0,

        /// <summary>Unspecified internal error (<c>MEOS_ERR_INTERNAL_ERROR</c>).</summary>
        MEOS_ERR_INTERNAL_ERROR = 1,

        /// <summary>Internal type error (<c>MEOS_ERR_INTERNAL_TYPE_ERROR</c>).</summary>
        MEOS_ERR_INTERNAL_TYPE_ERROR = 2,

        /// <summary>Numeric value out of range (<c>MEOS_ERR_VALUE_OUT_OF_RANGE</c>).</summary>
        MEOS_ERR_VALUE_OUT_OF_RANGE = 3,

        /// <summary>Internal division by zero error (<c>MEOS_ERR_DIVISION_BY_ZERO</c>).</summary>
        MEOS_ERR_DIVISION_BY_ZERO = 4,

        /// <summary>Internal malloc error (<c>MEOS_ERR_MEMORY_ALLOC_ERROR</c>).</summary>
        MEOS_ERR_MEMORY_ALLOC_ERROR = 5,

        /// <summary>Internal aggregation error (<c>MEOS_ERR_AGGREGATION_ERROR</c>).</summary>
        MEOS_ERR_AGGREGATION_ERROR = 6,

        /// <summary>Internal directory error (<c>MEOS_ERR_DIRECTORY_ERROR</c>).</summary>
        MEOS_ERR_DIRECTORY_ERROR = 7,

        /// <summary>Internal file error (<c>MEOS_ERR_FILE_ERROR</c>).</summary>
        MEOS_ERR_FILE_ERROR = 8,

        /// <summary>Out of memory error (<c>MEOS_ERR_OUT_OF_MEMORY</c>).</summary>
        MEOS_ERR_OUT_OF_MEMORY = 9,

        /// <summary>Invalid argument (<c>MEOS_ERR_INVALID_ARG</c>).</summary>
        MEOS_ERR_INVALID_ARG = 10,

        /// <summary>Invalid argument type (<c>MEOS_ERR_INVALID_ARG_TYPE</c>).</summary>
        MEOS_ERR_INVALID_ARG_TYPE = 11,

        /// <summary>Invalid argument value (<c>MEOS_ERR_INVALID_ARG_VALUE</c>).</summary>
        MEOS_ERR_INVALID_ARG_VALUE = 12,

        /// <summary>Feature not currently supported (<c>MEOS_ERR_FEATURE_NOT_SUPPORTED</c>).</summary>
        MEOS_ERR_FEATURE_NOT_SUPPORTED = 13,

        /// <summary>Indeterminate collation (<c>MEOS_ERR_INDETERMINATE_COLLATION</c>).</summary>
        MEOS_ERR_INDETERMINATE_COLLATION = 14,

        /// <summary>Syntax error (<c>MEOS_ERR_SYNTAX_ERROR</c>).</summary>
        MEOS_ERR_SYNTAX_ERROR = 15,

        /// <summary>Operation returned null (<c>MEOS_ERR_NULL_RESULT</c>).</summary>
        MEOS_ERR_NULL_RESULT = 16,

        /// <summary>MFJSON input error (<c>MEOS_ERR_MFJSON_INPUT</c>).</summary>
        MEOS_ERR_MFJSON_INPUT = 20,

        /// <summary>MFJSON output error (<c>MEOS_ERR_MFJSON_OUTPUT</c>).</summary>
        MEOS_ERR_MFJSON_OUTPUT = 21,

        /// <summary>Text input error (<c>MEOS_ERR_TEXT_INPUT</c>).</summary>
        MEOS_ERR_TEXT_INPUT = 22,

        /// <summary>Text output error (<c>MEOS_ERR_TEXT_OUTPUT</c>).</summary>
        MEOS_ERR_TEXT_OUTPUT = 23,

        /// <summary>WKB input error (<c>MEOS_ERR_WKB_INPUT</c>).</summary>
        MEOS_ERR_WKB_INPUT = 24,

        /// <summary>WKB output error (<c>MEOS_ERR_WKB_OUTPUT</c>).</summary>
        MEOS_ERR_WKB_OUTPUT = 25,

        /// <summary>GEOJSON input error (<c>MEOS_ERR_GEOJSON_INPUT</c>).</summary>
        MEOS_ERR_GEOJSON_INPUT = 26,

        /// <summary>GEOJSON output error (<c>MEOS_ERR_GEOJSON_OUTPUT</c>).</summary>
        MEOS_ERR_GEOJSON_OUTPUT = 27,

        /// <summary>Regular expression error (<c>MEOS_ERR_INVALID_REGULAR_EXPRESSION</c>).</summary>
        MEOS_ERR_INVALID_REGULAR_EXPRESSION = 29,

        /// <summary>Date or time value out of range (<c>MEOS_ERR_DATETIME_OUT_OF_RANGE</c>).</summary>
        MEOS_ERR_DATETIME_OUT_OF_RANGE = 30,

        /// <summary>Non-numeric SQL/JSON item (<c>MEOS_ERR_NON_NUMERIC_SQL_JSON_ITEM</c>).</summary>
        MEOS_ERR_NON_NUMERIC_SQL_JSON_ITEM = 31,

        /// <summary>Invalid argument for an SQL/JSON datetime function (<c>MEOS_ERR_INVALID_ARGUMENT_FOR_SQL_JSON_DATETIME_FUNCTION</c>).</summary>
        MEOS_ERR_INVALID_ARGUMENT_FOR_SQL_JSON_DATETIME_FUNCTION = 32,

        /// <summary>More than one SQL/JSON item (<c>MEOS_ERR_MORE_THAN_ONE_SQL_JSON_ITEM</c>).</summary>
        MEOS_ERR_MORE_THAN_ONE_SQL_JSON_ITEM = 33,

        /// <summary>Singleton SQL/JSON item required (<c>MEOS_ERR_SINGLETON_SQL_JSON_ITEM_REQUIRED</c>).</summary>
        MEOS_ERR_SINGLETON_SQL_JSON_ITEM_REQUIRED = 34,

        /// <summary>SQL/JSON array not found (<c>MEOS_ERR_SQL_JSON_ARRAY_NOT_FOUND</c>).</summary>
        MEOS_ERR_SQL_JSON_ARRAY_NOT_FOUND = 35,

        /// <summary>Invalid SQL/JSON subscript (<c>MEOS_ERR_INVALID_SQL_JSON_SUBSCRIPT</c>).</summary>
        MEOS_ERR_INVALID_SQL_JSON_SUBSCRIPT = 36,

        /// <summary>SQL/JSON object not found (<c>MEOS_ERR_SQL_JSON_OBJECT_NOT_FOUND</c>).</summary>
        MEOS_ERR_SQL_JSON_OBJECT_NOT_FOUND = 37,

        /// <summary>SQL/JSON member not found (<c>MEOS_ERR_SQL_JSON_MEMBER_NOT_FOUND</c>).</summary>
        MEOS_ERR_SQL_JSON_MEMBER_NOT_FOUND = 38,

        /// <summary>SQL/JSON number not found (<c>MEOS_ERR_SQL_JSON_NUMBER_NOT_FOUND</c>).</summary>
        MEOS_ERR_SQL_JSON_NUMBER_NOT_FOUND = 39,

        /// <summary>Duplicate JSON object key value (<c>MEOS_ERR_DUPLICATE_JSON_OBJECT_KEY_VALUE</c>).</summary>
        MEOS_ERR_DUPLICATE_JSON_OBJECT_KEY_VALUE = 40,

        /// <summary>Undefined object (<c>MEOS_ERR_UNDEFINED_OBJECT</c>).</summary>
        MEOS_ERR_UNDEFINED_OBJECT = 41,

    }
}
