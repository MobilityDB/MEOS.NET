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

using System.CodeDom.Compiler;
using System.Runtime.InteropServices;

using MEOS.NET.Functions;

namespace MEOS.NET.Structures
{
    /// <summary>The MEOS <c>BOX3D</c> struct, as MEOS returns it.</summary>
    [GeneratedCode("MEOS.NET.Codegen", "0.1.0")]
    [StructLayout(LayoutKind.Sequential)]
    public struct BOX3D
    {
        public double xmin;
        public double ymin;
        public double zmin;
        public double xmax;
        public double ymax;
        public double zmax;
        public int srid;

        /// <summary>The <c>BOX3D</c> MEOS reads from this text.</summary>
        public static BOX3D? In(string str)
        {
            IntPtr ptr = Meos.Box3dIn(str);
            return ptr == IntPtr.Zero ? null : Marshal.PtrToStructure<BOX3D>(ptr);
        }

        /// <summary>The text MEOS writes this value as.</summary>
        public override string ToString()
        {
            IntPtr ptr = Marshal.AllocHGlobal(Marshal.SizeOf<BOX3D>());
            try
            {
                Marshal.StructureToPtr(this, ptr, false);
                return Meos.Box3dOut(ptr, 15);
            }
            finally
            {
                Marshal.FreeHGlobal(ptr);
            }
        }
    }

    /// <summary>The MEOS <c>GBOX</c> struct, as MEOS returns it.</summary>
    [GeneratedCode("MEOS.NET.Codegen", "0.1.0")]
    [StructLayout(LayoutKind.Sequential)]
    public struct GBOX
    {
        public ushort flags;
        public double xmin;
        public double xmax;
        public double ymin;
        public double ymax;
        public double zmin;
        public double zmax;
        public double mmin;
        public double mmax;

        /// <summary>The <c>GBOX</c> MEOS reads from this text.</summary>
        public static GBOX? In(string str)
        {
            IntPtr ptr = Meos.GboxIn(str);
            return ptr == IntPtr.Zero ? null : Marshal.PtrToStructure<GBOX>(ptr);
        }

        /// <summary>The text MEOS writes this value as.</summary>
        public override string ToString()
        {
            IntPtr ptr = Marshal.AllocHGlobal(Marshal.SizeOf<GBOX>());
            try
            {
                Marshal.StructureToPtr(this, ptr, false);
                return Meos.GboxOut(ptr, 15);
            }
            finally
            {
                Marshal.FreeHGlobal(ptr);
            }
        }
    }

    /// <summary>The MEOS <c>Interval</c> struct, as MEOS returns it.</summary>
    [GeneratedCode("MEOS.NET.Codegen", "0.1.0")]
    [StructLayout(LayoutKind.Sequential)]
    public struct Interval
    {
        public long time;
        public int day;
        public int month;

        /// <summary>The <c>Interval</c> MEOS reads from this text.</summary>
        public static Interval? In(string str)
        {
            IntPtr ptr = Meos.IntervalIn(str, -1);
            return ptr == IntPtr.Zero ? null : Marshal.PtrToStructure<Interval>(ptr);
        }

        /// <summary>The text MEOS writes this value as.</summary>
        public override string ToString()
        {
            IntPtr ptr = Marshal.AllocHGlobal(Marshal.SizeOf<Interval>());
            try
            {
                Marshal.StructureToPtr(this, ptr, false);
                return Meos.IntervalOut(ptr);
            }
            finally
            {
                Marshal.FreeHGlobal(ptr);
            }
        }
    }

    /// <summary>The MEOS <c>Match</c> struct, as MEOS returns it.</summary>
    [GeneratedCode("MEOS.NET.Codegen", "0.1.0")]
    [StructLayout(LayoutKind.Sequential)]
    public struct Match
    {
        public int i;
        public int j;
    }

    /// <summary>The MEOS <c>RasterStatsState</c> struct, as MEOS returns it.</summary>
    [GeneratedCode("MEOS.NET.Codegen", "0.1.0")]
    [StructLayout(LayoutKind.Sequential)]
    public struct RasterStatsState
    {
        public int band;
        [MarshalAs(UnmanagedType.U1)]
        public bool exclude_nodata;
        public ulong count;
        public double sum;
        public double min;
        public double max;
        public double mean;
        public double q;
        public int scale;
    }

    /// <summary>The MEOS <c>TimeTzADT</c> struct, as MEOS returns it.</summary>
    [GeneratedCode("MEOS.NET.Codegen", "0.1.0")]
    [StructLayout(LayoutKind.Sequential)]
    public struct TimeTzADT
    {
        public long time;
        public int zone;

        /// <summary>The <c>TimeTzADT</c> MEOS reads from this text.</summary>
        public static TimeTzADT? In(string str)
        {
            IntPtr ptr = Meos.TimetzIn(str, -1);
            return ptr == IntPtr.Zero ? null : Marshal.PtrToStructure<TimeTzADT>(ptr);
        }

        /// <summary>The text MEOS writes this value as.</summary>
        public override string ToString()
        {
            IntPtr ptr = Marshal.AllocHGlobal(Marshal.SizeOf<TimeTzADT>());
            try
            {
                Marshal.StructureToPtr(this, ptr, false);
                return Meos.TimetzOut(ptr);
            }
            finally
            {
                Marshal.FreeHGlobal(ptr);
            }
        }
    }

    /// <summary>The MEOS <c>ValueCount</c> struct, as MEOS returns it.</summary>
    [GeneratedCode("MEOS.NET.Codegen", "0.1.0")]
    [StructLayout(LayoutKind.Sequential)]
    public struct ValueCount
    {
        public double value;
        public uint count;
        public double percent;
    }

    /// <summary>The MEOS <c>pg_prng_state</c> struct, as MEOS returns it.</summary>
    [GeneratedCode("MEOS.NET.Codegen", "0.1.0")]
    [StructLayout(LayoutKind.Sequential)]
    public struct pg_prng_state
    {
        public ulong s0;
        public ulong s1;
    }

}
