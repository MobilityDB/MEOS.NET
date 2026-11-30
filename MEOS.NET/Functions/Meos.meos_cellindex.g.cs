#nullable enable

using System.Runtime.InteropServices;

using MEOS.NET.Structures;

namespace MEOS.NET.Functions
{
    /// <summary>The MEOS functions <c>meos_cellindex.h</c> declares.</summary>
    public static partial class Meos
    {
        public static IntPtr TcellindexGetResolution(IntPtr temp)
            => SafeExecution<IntPtr>(() => Native.TcellindexGetResolution(temp));

        public static IntPtr TcellindexIsValidCell(IntPtr temp)
            => SafeExecution<IntPtr>(() => Native.TcellindexIsValidCell(temp));

        public static IntPtr TcellindexCellToParent(IntPtr temp, int resolution)
            => SafeExecution<IntPtr>(() => Native.TcellindexCellToParent(temp, resolution));

        public static IntPtr TcellindexCellToPoint(IntPtr temp)
            => SafeExecution<IntPtr>(() => Native.TcellindexCellToPoint(temp));

        public static IntPtr TcellindexCellToBoundary(IntPtr temp)
            => SafeExecution<IntPtr>(() => Native.TcellindexCellToBoundary(temp));

        public static IntPtr TcellindexCellArea(IntPtr temp)
            => SafeExecution<IntPtr>(() => Native.TcellindexCellArea(temp));

        public static IntPtr TcellindexAtStbox(IntPtr temp, IntPtr bbox, bool border_inc)
            => SafeExecution<IntPtr>(() => Native.TcellindexAtStbox(temp, bbox, border_inc));

        public static IntPtr TcellindexMinusStbox(IntPtr temp, IntPtr bbox, bool border_inc)
            => SafeExecution<IntPtr>(() => Native.TcellindexMinusStbox(temp, bbox, border_inc));

        public static int EverOverlapsTcellindexStbox(IntPtr temp, IntPtr bbox)
            => SafeExecution<int>(() => Native.EverOverlapsTcellindexStbox(temp, bbox));

        public static int AlwaysOverlapsTcellindexStbox(IntPtr temp, IntPtr bbox)
            => SafeExecution<int>(() => Native.AlwaysOverlapsTcellindexStbox(temp, bbox));

        public static int EverOverlapsStboxTcellindex(IntPtr bbox, IntPtr temp)
            => SafeExecution<int>(() => Native.EverOverlapsStboxTcellindex(bbox, temp));

        public static int AlwaysOverlapsStboxTcellindex(IntPtr bbox, IntPtr temp)
            => SafeExecution<int>(() => Native.AlwaysOverlapsStboxTcellindex(bbox, temp));

    }
}
