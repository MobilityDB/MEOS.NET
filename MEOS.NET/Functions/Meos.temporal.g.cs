#nullable enable

using System.Runtime.InteropServices;

using MEOS.NET.Structures;

namespace MEOS.NET.Functions
{
    /// <summary>The MEOS functions and constants <c>temporal.h</c> declares.</summary>
    public static partial class Meos
    {
        /// <summary><c>GET_MAX</c></summary>
        public const bool GetMax = false;

        /// <summary><c>GET_MIN</c></summary>
        public const bool GetMin = true;

        /// <summary><c>NORMALIZE</c></summary>
        public const bool Normalize = true;

        /// <summary><c>REST_AT</c></summary>
        public const bool RestAt = true;

        /// <summary><c>REST_MINUS</c></summary>
        public const bool RestMinus = false;

    }
}
