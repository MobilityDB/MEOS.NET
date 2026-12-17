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

namespace MEOS.NET.Functions
{
    /// <summary>
    /// The version of MEOS.NET, under its own name, beside the version of the MEOS
    /// it links (<c>MeosVersion</c>, <c>MeosFullVersion</c>, generated from the
    /// catalog), as every binding of MEOS answers both: PyMEOS
    /// <c>pymeos_version</c>, JMEOS <c>jmeos_version</c>, GoMEOS
    /// <c>GomeosVersion</c>.
    /// </summary>
    /// <remarks>
    /// The version is the one the assembly states, its informational version,
    /// without the build metadata after a <c>+</c> (the commit the SDK appends):
    /// the <c>Version</c> MEOS.NET.csproj states, the MEOS line this binding
    /// implements. The file
    /// sits beside <c>MeosSafeExecution.cs</c>, the other hand-written part of
    /// this class, which the generator leaves in place.
    /// </remarks>
    public static partial class Meos
    {
        /// <summary>
        /// The version of MEOS.NET, "MEOS.NET &lt;package version&gt;".
        /// </summary>
        public static string MeosNetVersion()
        {
            var assembly = typeof(Meos).Assembly;
            var version = assembly.GetCustomAttribute<AssemblyInformationalVersionAttribute>()?.InformationalVersion
                ?? assembly.GetName().Version?.ToString()
                ?? "(unknown)";
            var plus = version.IndexOf('+');
            return "MEOS.NET " + (plus < 0 ? version : version[..plus]);
        }

        /// <summary>
        /// The version of MEOS.NET followed by the full version of the MEOS it
        /// links, as <c>MeosFullVersion</c> states it.
        /// </summary>
        public static string MeosNetFullVersion()
            => MeosNetVersion() + ", " + MeosFullVersion();
    }
}
