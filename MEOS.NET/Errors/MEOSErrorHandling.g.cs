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

using MEOS.NET.Exceptions;

namespace MEOS.NET.Errors
{
    /// <summary>Turns the error MEOS reports into the exception for its code.</summary>
    [System.CodeDom.Compiler.GeneratedCode("MEOS.NET.ObjectGen", "0.1.0")]
    internal static class MEOSErrorHandling
    {
        // MEOS calls the handler on the thread whose call raises, so each thread
        // keeps its own error.
        [ThreadStatic]
        private static MeosException? pending;

        /// <summary>Raise what MEOS reported since the last check, if anything.</summary>
        internal static void CheckError()
        {
            if (pending is null)
            {
                return;
            }

            var raised = pending;
            pending = null;
            throw raised;
        }

        /// <summary>The handler MEOS calls; it records, and CheckError raises.</summary>
        internal static void InternalErrorHandler(int level, int code, string message)
            => pending = code switch
            {
                0 => null,  // MEOS_SUCCESS
                1 => new MeosInternalErrorException(level, errorCode.MEOS_ERR_INTERNAL_ERROR, message),
                2 => new MeosInternalTypeErrorException(level, errorCode.MEOS_ERR_INTERNAL_TYPE_ERROR, message),
                3 => new MeosValueOutOfRangeException(level, errorCode.MEOS_ERR_VALUE_OUT_OF_RANGE, message),
                4 => new MeosDivisionByZeroException(level, errorCode.MEOS_ERR_DIVISION_BY_ZERO, message),
                5 => new MeosMemoryAllocErrorException(level, errorCode.MEOS_ERR_MEMORY_ALLOC_ERROR, message),
                6 => new MeosAggregationErrorException(level, errorCode.MEOS_ERR_AGGREGATION_ERROR, message),
                7 => new MeosDirectoryErrorException(level, errorCode.MEOS_ERR_DIRECTORY_ERROR, message),
                8 => new MeosFileErrorException(level, errorCode.MEOS_ERR_FILE_ERROR, message),
                9 => new MeosOutOfMemoryException(level, errorCode.MEOS_ERR_OUT_OF_MEMORY, message),
                10 => new MeosInvalidArgException(level, errorCode.MEOS_ERR_INVALID_ARG, message),
                11 => new MeosInvalidArgTypeException(level, errorCode.MEOS_ERR_INVALID_ARG_TYPE, message),
                12 => new MeosInvalidArgValueException(level, errorCode.MEOS_ERR_INVALID_ARG_VALUE, message),
                13 => new MeosFeatureNotSupportedException(level, errorCode.MEOS_ERR_FEATURE_NOT_SUPPORTED, message),
                14 => new MeosIndeterminateCollationException(level, errorCode.MEOS_ERR_INDETERMINATE_COLLATION, message),
                15 => new MeosSyntaxErrorException(level, errorCode.MEOS_ERR_SYNTAX_ERROR, message),
                16 => new MeosNullResultException(level, errorCode.MEOS_ERR_NULL_RESULT, message),
                20 => new MeosMFJSONInputException(level, errorCode.MEOS_ERR_MFJSON_INPUT, message),
                21 => new MeosMFJSONOutputException(level, errorCode.MEOS_ERR_MFJSON_OUTPUT, message),
                22 => new MeosTextInputException(level, errorCode.MEOS_ERR_TEXT_INPUT, message),
                23 => new MeosTextOutputException(level, errorCode.MEOS_ERR_TEXT_OUTPUT, message),
                24 => new MeosWKBInputException(level, errorCode.MEOS_ERR_WKB_INPUT, message),
                25 => new MeosWKBOutputException(level, errorCode.MEOS_ERR_WKB_OUTPUT, message),
                26 => new MeosGeoJSONInputException(level, errorCode.MEOS_ERR_GEOJSON_INPUT, message),
                27 => new MeosGeoJSONOutputException(level, errorCode.MEOS_ERR_GEOJSON_OUTPUT, message),
                29 => new MeosInvalidRegularExpressionException(level, errorCode.MEOS_ERR_INVALID_REGULAR_EXPRESSION, message),
                30 => new MeosDatetimeOutOfRangeException(level, errorCode.MEOS_ERR_DATETIME_OUT_OF_RANGE, message),
                31 => new MeosNonNumericSQLJSONItemException(level, errorCode.MEOS_ERR_NON_NUMERIC_SQL_JSON_ITEM, message),
                32 => new MeosInvalidArgumentForSQLJSONDatetimeFunctionException(level, errorCode.MEOS_ERR_INVALID_ARGUMENT_FOR_SQL_JSON_DATETIME_FUNCTION, message),
                33 => new MeosMoreThanOneSQLJSONItemException(level, errorCode.MEOS_ERR_MORE_THAN_ONE_SQL_JSON_ITEM, message),
                34 => new MeosSingletonSQLJSONItemRequiredException(level, errorCode.MEOS_ERR_SINGLETON_SQL_JSON_ITEM_REQUIRED, message),
                35 => new MeosSQLJSONArrayNotFoundException(level, errorCode.MEOS_ERR_SQL_JSON_ARRAY_NOT_FOUND, message),
                36 => new MeosInvalidSQLJSONSubscriptException(level, errorCode.MEOS_ERR_INVALID_SQL_JSON_SUBSCRIPT, message),
                37 => new MeosSQLJSONObjectNotFoundException(level, errorCode.MEOS_ERR_SQL_JSON_OBJECT_NOT_FOUND, message),
                38 => new MeosSQLJSONMemberNotFoundException(level, errorCode.MEOS_ERR_SQL_JSON_MEMBER_NOT_FOUND, message),
                39 => new MeosSQLJSONNumberNotFoundException(level, errorCode.MEOS_ERR_SQL_JSON_NUMBER_NOT_FOUND, message),
                40 => new MeosDuplicateJSONObjectKeyValueException(level, errorCode.MEOS_ERR_DUPLICATE_JSON_OBJECT_KEY_VALUE, message),
                41 => new MeosUndefinedObjectException(level, errorCode.MEOS_ERR_UNDEFINED_OBJECT, message),
                // A code this binding does not name is still an error MEOS
                // raised, so it reaches the caller rather than being dropped.
                _ => new MeosInternalErrorException(
                    level, errorCode.MEOS_ERR_INTERNAL_ERROR, message),
            };
    }
}
