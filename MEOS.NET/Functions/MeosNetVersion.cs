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
