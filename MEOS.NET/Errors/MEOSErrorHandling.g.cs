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
        internal static void InternalErrorHandler(int level, int errorCode, string message)
            => pending = errorCode switch
            {
                0 => null,  // MEOS_SUCCESS
                1 => new MeosInternalErrorException(level, MEOSErrorCodes.InternalError, message),
                2 => new MeosInternalTypeErrorException(level, MEOSErrorCodes.InternalTypeError, message),
                3 => new MeosValueOutOfRangeException(level, MEOSErrorCodes.ValueOutOfRange, message),
                4 => new MeosDivisionByZeroException(level, MEOSErrorCodes.DivisionByZero, message),
                5 => new MeosMemoryAllocErrorException(level, MEOSErrorCodes.MemoryAllocError, message),
                6 => new MeosAggregationErrorException(level, MEOSErrorCodes.AggregationError, message),
                7 => new MeosDirectoryErrorException(level, MEOSErrorCodes.DirectoryError, message),
                8 => new MeosFileErrorException(level, MEOSErrorCodes.FileError, message),
                9 => new MeosOutOfMemoryException(level, MEOSErrorCodes.OutOfMemory, message),
                10 => new MeosInvalidArgException(level, MEOSErrorCodes.InvalidArg, message),
                11 => new MeosInvalidArgTypeException(level, MEOSErrorCodes.InvalidArgType, message),
                12 => new MeosInvalidArgValueException(level, MEOSErrorCodes.InvalidArgValue, message),
                13 => new MeosFeatureNotSupportedException(level, MEOSErrorCodes.FeatureNotSupported, message),
                14 => new MeosIndeterminateCollationException(level, MEOSErrorCodes.IndeterminateCollation, message),
                15 => new MeosSyntaxErrorException(level, MEOSErrorCodes.SyntaxError, message),
                16 => new MeosNullResultException(level, MEOSErrorCodes.NullResult, message),
                20 => new MeosMFJSONInputException(level, MEOSErrorCodes.MFJSONInput, message),
                21 => new MeosMFJSONOutputException(level, MEOSErrorCodes.MFJSONOutput, message),
                22 => new MeosTextInputException(level, MEOSErrorCodes.TextInput, message),
                23 => new MeosTextOutputException(level, MEOSErrorCodes.TextOutput, message),
                24 => new MeosWKBInputException(level, MEOSErrorCodes.WKBInput, message),
                25 => new MeosWKBOutputException(level, MEOSErrorCodes.WKBOutput, message),
                26 => new MeosGeoJSONInputException(level, MEOSErrorCodes.GEOJSONInput, message),
                27 => new MeosGeoJSONOutputException(level, MEOSErrorCodes.GEOJSONOutput, message),
                29 => new MeosInvalidRegularExpressionException(level, MEOSErrorCodes.InvalidRegularExpression, message),
                30 => new MeosDatetimeOutOfRangeException(level, MEOSErrorCodes.DatetimeOutOfRange, message),
                31 => new MeosNonNumericSQLJSONItemException(level, MEOSErrorCodes.NonNumericSQLJSONItem, message),
                32 => new MeosInvalidArgumentForSQLJSONDatetimeFunctionException(level, MEOSErrorCodes.InvalidArgumentForSQLJSONDatetimeFunction, message),
                33 => new MeosMoreThanOneSQLJSONItemException(level, MEOSErrorCodes.MoreThanOneSQLJSONItem, message),
                34 => new MeosSingletonSQLJSONItemRequiredException(level, MEOSErrorCodes.SingletonSQLJSONItemRequired, message),
                35 => new MeosSQLJSONArrayNotFoundException(level, MEOSErrorCodes.SQLJSONArrayNotFound, message),
                36 => new MeosInvalidSQLJSONSubscriptException(level, MEOSErrorCodes.InvalidSQLJSONSubscript, message),
                37 => new MeosSQLJSONObjectNotFoundException(level, MEOSErrorCodes.SQLJSONObjectNotFound, message),
                38 => new MeosSQLJSONMemberNotFoundException(level, MEOSErrorCodes.SQLJSONMemberNotFound, message),
                39 => new MeosSQLJSONNumberNotFoundException(level, MEOSErrorCodes.SQLJSONNumberNotFound, message),
                40 => new MeosDuplicateJSONObjectKeyValueException(level, MEOSErrorCodes.DuplicateJSONObjectKeyValue, message),
                41 => new MeosUndefinedObjectException(level, MEOSErrorCodes.UndefinedObject, message),
                // A code this binding does not name is still an error MEOS
                // raised, so it reaches the caller rather than being dropped.
                _ => new MeosInternalErrorException(
                    level, MEOSErrorCodes.InternalError, message),
            };
    }
}
