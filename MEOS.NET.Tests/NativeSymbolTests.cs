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

using System.Reflection;
using System.Runtime.InteropServices;

using MEOS.NET.Functions;

namespace MEOS.NET.Tests
{
    /// <summary>
    /// Every function this binding declares must be a symbol the MEOS it loads
    /// exports.
    ///
    /// A P/Invoke binds by name at the first call, so a function MEOS renames or
    /// drops is invisible to the compiler and reaches a caller as an
    /// <see cref="EntryPointNotFoundException"/> at run time. Resolving every
    /// declared entry point against the loaded library turns that into one named
    /// failure here.
    /// </summary>
    [TestClass]
    public class NativeSymbolTests : MeosTest
    {
        [TestMethod]
        public void EveryDeclaredEntryPointResolvesInTheLoadedMeos()
        {
            string[] entryPoints = DeclaredEntryPoints();

            // A parity check that read no declaration would pass over anything.
            Assert.IsTrue(entryPoints.Length > 1000,
                $"only {entryPoints.Length} entry points were read from the binding");

            IntPtr meos = NativeLibrary.Load("meos", typeof(Meos).Assembly, null);
            List<string> missing = entryPoints
                .Where(name => !NativeLibrary.TryGetExport(meos, name, out _))
                .ToList();

            Assert.AreEqual(0, missing.Count,
                $"MEOS exports none of: {string.Join(", ", missing.Take(20))}");
        }

        [TestMethod]
        public void ASymbolMeosDoesNotExportIsSeenAsMissing()
        {
            IntPtr meos = NativeLibrary.Load("meos", typeof(Meos).Assembly, null);

            Assert.IsFalse(NativeLibrary.TryGetExport(meos, "meos_no_such_function", out _));
            Assert.IsTrue(NativeLibrary.TryGetExport(meos, "meos_initialize", out _));
        }

        /// <summary>The entry point of every native declaration the binding carries.</summary>
        private static string[] DeclaredEntryPoints()
        {
            Type native = typeof(Meos).GetNestedType("Native", BindingFlags.NonPublic)
                ?? throw new InvalidOperationException("the binding declares no Native class");

            return native
                .GetMethods(BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic
                    | BindingFlags.DeclaredOnly)
                .Select(method => method.GetCustomAttribute<LibraryImportAttribute>())
                .Where(attribute => attribute is not null)
                .Select(attribute => attribute!.EntryPoint!)
                .Distinct()
                .ToArray();
        }
    }
}
