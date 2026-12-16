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
        private static MEOSException? pending;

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
                1 => new MEOSInternalErrorException(level, MEOSErrorCodes.InternalError, message),
                2 => new MEOSInternalTypeErrorException(level, MEOSErrorCodes.InternalTypeError, message),
                3 => new MEOSValueOutOfRangeException(level, MEOSErrorCodes.ValueOutOfRange, message),
                4 => new MEOSDivisionByZeroException(level, MEOSErrorCodes.DivisionByZero, message),
                5 => new MEOSMemoryAllocErrorException(level, MEOSErrorCodes.MemoryAllocError, message),
                6 => new MEOSAggregationErrorException(level, MEOSErrorCodes.AggregationError, message),
                7 => new MEOSDirectoryErrorException(level, MEOSErrorCodes.DirectoryError, message),
                8 => new MEOSFileErrorException(level, MEOSErrorCodes.FileError, message),
                9 => new MEOSOutOfMemoryException(level, MEOSErrorCodes.OutOfMemory, message),
                10 => new MEOSInvalidArgException(level, MEOSErrorCodes.InvalidArg, message),
                11 => new MEOSInvalidArgTypeException(level, MEOSErrorCodes.InvalidArgType, message),
                12 => new MEOSInvalidArgValueException(level, MEOSErrorCodes.InvalidArgValue, message),
                13 => new MEOSFeatureNotSupportedException(level, MEOSErrorCodes.FeatureNotSupported, message),
                14 => new MEOSIndeterminateCollationException(level, MEOSErrorCodes.IndeterminateCollation, message),
                15 => new MEOSSyntaxErrorException(level, MEOSErrorCodes.SyntaxError, message),
                16 => new MEOSNullResultException(level, MEOSErrorCodes.NullResult, message),
                20 => new MEOSMFJSONInputException(level, MEOSErrorCodes.MFJSONInput, message),
                21 => new MEOSMFJSONOutputException(level, MEOSErrorCodes.MFJSONOutput, message),
                22 => new MEOSTextInputException(level, MEOSErrorCodes.TextInput, message),
                23 => new MEOSTextOutputException(level, MEOSErrorCodes.TextOutput, message),
                24 => new MEOSWKBInputException(level, MEOSErrorCodes.WKBInput, message),
                25 => new MEOSWKBOutputException(level, MEOSErrorCodes.WKBOutput, message),
                26 => new MEOSGEOJSONInputException(level, MEOSErrorCodes.GEOJSONInput, message),
                27 => new MEOSGEOJSONOutputException(level, MEOSErrorCodes.GEOJSONOutput, message),
                29 => new MEOSInvalidRegularExpressionException(level, MEOSErrorCodes.InvalidRegularExpression, message),
                30 => new MEOSDatetimeOutOfRangeException(level, MEOSErrorCodes.DatetimeOutOfRange, message),
                31 => new MEOSNonNumericSQLJSONItemException(level, MEOSErrorCodes.NonNumericSQLJSONItem, message),
                32 => new MEOSInvalidArgumentForSQLJSONDatetimeFunctionException(level, MEOSErrorCodes.InvalidArgumentForSQLJSONDatetimeFunction, message),
                33 => new MEOSMoreThanOneSQLJSONItemException(level, MEOSErrorCodes.MoreThanOneSQLJSONItem, message),
                34 => new MEOSSingletonSQLJSONItemRequiredException(level, MEOSErrorCodes.SingletonSQLJSONItemRequired, message),
                35 => new MEOSSQLJSONArrayNotFoundException(level, MEOSErrorCodes.SQLJSONArrayNotFound, message),
                36 => new MEOSInvalidSQLJSONSubscriptException(level, MEOSErrorCodes.InvalidSQLJSONSubscript, message),
                37 => new MEOSSQLJSONObjectNotFoundException(level, MEOSErrorCodes.SQLJSONObjectNotFound, message),
                38 => new MEOSSQLJSONMemberNotFoundException(level, MEOSErrorCodes.SQLJSONMemberNotFound, message),
                39 => new MEOSSQLJSONNumberNotFoundException(level, MEOSErrorCodes.SQLJSONNumberNotFound, message),
                40 => new MEOSDuplicateJSONObjectKeyValueException(level, MEOSErrorCodes.DuplicateJSONObjectKeyValue, message),
                41 => new MEOSUndefinedObjectException(level, MEOSErrorCodes.UndefinedObject, message),
                // A code this binding does not name is still an error MEOS
                // raised, so it reaches the caller rather than being dropped.
                _ => new MEOSInternalErrorException(
                    level, MEOSErrorCodes.InternalError, message),
            };
    }
}
