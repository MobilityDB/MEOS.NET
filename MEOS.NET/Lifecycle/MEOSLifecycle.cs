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

using System.Runtime.InteropServices;

using MEOS.NET.Errors;
using MEOS.NET.Functions;

namespace MEOS.NET.Lifecycle
{
    public static class MEOSLifecycle
    {
        // Hold a managed reference to the error-handler delegate for the lifetime
        // of the process so the GC does not free it while MEOS holds the
        // function pointer.  MEOS 1.3 `meos_initialize_error_handler` takes a
        // raw `error_handler_fn` (function pointer / nint) rather than a P/Invoke
        // delegate, so the call site marshals the delegate explicitly.
        private static Meos.ErrorHandlingMethod? errorHandlerDelegate;

        public static void Initialize(string timeZone)
        {
            Meos.MeosInitialize();
            Meos.MeosInitializeTimezone(timeZone);
            errorHandlerDelegate = MEOSErrorHandling.InternalErrorHandler;
            var fnPtr = Marshal.GetFunctionPointerForDelegate(errorHandlerDelegate);
            Meos.MeosInitializeErrorHandler(fnPtr);
        }

        public static void Terminate()
            => Meos.MeosFinalize();
    }
}
