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

using System.Runtime.InteropServices;

using MEOS.NET.Enums;
using MEOS.NET.Functions;
using MEOS.NET.Structures;

namespace MEOS.NET.Types
{
    /// <summary>The TsTzSpanSet class of the MEOS object model.</summary>
    [System.CodeDom.Compiler.GeneratedCode("MEOS.NET.ObjectGen", "0.1.0")]
    public class TsTzSpanSet : SpanSet
    {
        /// <summary>The value at <paramref name="ptr"/>, owned by
        /// <paramref name="owner"/>, or by a new owner releasing it with
        /// <c>meos_free</c> where none is given.</summary>
        internal TsTzSpanSet(IntPtr ptr, MEOSHandle? owner = null)
            : base(ptr, owner ?? new MEOSHandle(ptr, static p => Meos.MeosFree(p))) { }

        public int? AOverlaps(TAlpha temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AlwaysOverlapsTstzspansetTemporal(this.Ptr, temp?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? AOverlaps(TBool temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AlwaysOverlapsTstzspansetTemporal(this.Ptr, temp?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? AOverlaps(TJsonb temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AlwaysOverlapsTstzspansetTemporal(this.Ptr, temp?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? AOverlaps(TText temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AlwaysOverlapsTstzspansetTemporal(this.Ptr, temp?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public bool Adjacent(DateTime t)
        {
            using var _held = MEOSHold.Of(this);

            return Meos.AdjacentSpansetTimestamptz(this.Ptr, MEOSConvert.ToTimestampTz(t));
        }

        public bool Adjacent(TBox bbox)
        {
            using var _held = MEOSHold.Of(this, bbox);

            return Meos.AdjacentTstzspansetTbox(this.Ptr, bbox?.Ptr ?? IntPtr.Zero);
        }

        public bool Adjacent(Temporal temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AdjacentTstzspansetTemporal(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Adjacent(STBox bbox)
        {
            using var _held = MEOSHold.Of(this, bbox);

            return Meos.AdjacentTstzspansetStbox(this.Ptr, bbox?.Ptr ?? IntPtr.Zero);
        }

        public bool Adjacent(TsTzSpan s)
        {
            using var _held = MEOSHold.Of(this, s);

            return Meos.AdjacentSpansetSpan(this.Ptr, s?.Ptr ?? IntPtr.Zero);
        }

        public bool Adjacent(TsTzSpanSet ss2)
        {
            using var _held = MEOSHold.Of(this, ss2);

            return Meos.AdjacentSpansetSpanset(this.Ptr, ss2?.Ptr ?? IntPtr.Zero);
        }

        public bool Adjacent(TBigInt temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AdjacentTstzspansetTemporal(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Adjacent(TBool temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AdjacentTstzspansetTemporal(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Adjacent(TCBuffer temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AdjacentTstzspansetTemporal(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Adjacent(TFloat temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AdjacentTstzspansetTemporal(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Adjacent(TGeogPoint temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AdjacentTstzspansetTemporal(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Adjacent(TGeography temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AdjacentTstzspansetTemporal(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Adjacent(TGeomPoint temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AdjacentTstzspansetTemporal(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Adjacent(TGeometry temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AdjacentTstzspansetTemporal(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Adjacent(TH3Index temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AdjacentTstzspansetTemporal(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Adjacent(TInt temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AdjacentTstzspansetTemporal(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Adjacent(TJsonb temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AdjacentTstzspansetTemporal(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Adjacent(TNPoint temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AdjacentTstzspansetTemporal(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Adjacent(TPCPatch temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AdjacentTstzspansetTemporal(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Adjacent(TPCPoint temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AdjacentTstzspansetTemporal(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Adjacent(TPose temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AdjacentTstzspansetTemporal(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Adjacent(TPoseChain temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AdjacentTstzspansetTemporal(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Adjacent(TQuadbin temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AdjacentTstzspansetTemporal(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Adjacent(TRGeometry temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AdjacentTstzspansetTemporal(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Adjacent(TS2Cell temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AdjacentTstzspansetTemporal(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Adjacent(TText temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AdjacentTstzspansetTemporal(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool After(DateTime t)
        {
            using var _held = MEOSHold.Of(this);

            return Meos.AfterSpansetTimestamptz(this.Ptr, MEOSConvert.ToTimestampTz(t));
        }

        public bool After(TBox bbox)
        {
            using var _held = MEOSHold.Of(this, bbox);

            return Meos.AfterTstzspansetTbox(this.Ptr, bbox?.Ptr ?? IntPtr.Zero);
        }

        public bool After(Temporal temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AfterTstzspansetTemporal(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool After(STBox bbox)
        {
            using var _held = MEOSHold.Of(this, bbox);

            return Meos.AfterTstzspansetStbox(this.Ptr, bbox?.Ptr ?? IntPtr.Zero);
        }

        public bool After(TsTzSpan s)
        {
            using var _held = MEOSHold.Of(this, s);

            return Meos.RightSpansetSpan(this.Ptr, s?.Ptr ?? IntPtr.Zero);
        }

        public bool After(TsTzSpanSet ss2)
        {
            using var _held = MEOSHold.Of(this, ss2);

            return Meos.RightSpansetSpanset(this.Ptr, ss2?.Ptr ?? IntPtr.Zero);
        }

        public bool After(TBigInt temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AfterTstzspansetTemporal(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool After(TBool temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AfterTstzspansetTemporal(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool After(TCBuffer temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AfterTstzspansetTemporal(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool After(TFloat temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AfterTstzspansetTemporal(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool After(TGeogPoint temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AfterTstzspansetTemporal(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool After(TGeography temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AfterTstzspansetTemporal(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool After(TGeomPoint temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AfterTstzspansetTemporal(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool After(TGeometry temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AfterTstzspansetTemporal(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool After(TH3Index temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AfterTstzspansetTemporal(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool After(TInt temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AfterTstzspansetTemporal(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool After(TJsonb temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AfterTstzspansetTemporal(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool After(TNPoint temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AfterTstzspansetTemporal(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool After(TPCPatch temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AfterTstzspansetTemporal(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool After(TPCPoint temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AfterTstzspansetTemporal(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool After(TPose temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AfterTstzspansetTemporal(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool After(TPoseChain temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AfterTstzspansetTemporal(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool After(TQuadbin temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AfterTstzspansetTemporal(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool After(TRGeometry temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AfterTstzspansetTemporal(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool After(TS2Cell temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AfterTstzspansetTemporal(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool After(TText temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AfterTstzspansetTemporal(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public int? AlwaysOverlaps(TAlpha temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AlwaysOverlapsTstzspansetTemporal(this.Ptr, temp?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? AlwaysOverlaps(TBool temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AlwaysOverlapsTstzspansetTemporal(this.Ptr, temp?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? AlwaysOverlaps(TJsonb temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AlwaysOverlapsTstzspansetTemporal(this.Ptr, temp?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? AlwaysOverlaps(TText temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AlwaysOverlapsTstzspansetTemporal(this.Ptr, temp?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public bool Before(DateTime t)
        {
            using var _held = MEOSHold.Of(this);

            return Meos.BeforeSpansetTimestamptz(this.Ptr, MEOSConvert.ToTimestampTz(t));
        }

        public bool Before(TBox bbox)
        {
            using var _held = MEOSHold.Of(this, bbox);

            return Meos.BeforeTstzspansetTbox(this.Ptr, bbox?.Ptr ?? IntPtr.Zero);
        }

        public bool Before(Temporal temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.BeforeTstzspansetTemporal(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Before(STBox bbox)
        {
            using var _held = MEOSHold.Of(this, bbox);

            return Meos.BeforeTstzspansetStbox(this.Ptr, bbox?.Ptr ?? IntPtr.Zero);
        }

        public bool Before(TsTzSpan s)
        {
            using var _held = MEOSHold.Of(this, s);

            return Meos.LeftSpansetSpan(this.Ptr, s?.Ptr ?? IntPtr.Zero);
        }

        public bool Before(TsTzSpanSet ss2)
        {
            using var _held = MEOSHold.Of(this, ss2);

            return Meos.LeftSpansetSpanset(this.Ptr, ss2?.Ptr ?? IntPtr.Zero);
        }

        public bool Before(TBigInt temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.BeforeTstzspansetTemporal(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Before(TBool temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.BeforeTstzspansetTemporal(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Before(TCBuffer temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.BeforeTstzspansetTemporal(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Before(TFloat temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.BeforeTstzspansetTemporal(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Before(TGeogPoint temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.BeforeTstzspansetTemporal(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Before(TGeography temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.BeforeTstzspansetTemporal(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Before(TGeomPoint temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.BeforeTstzspansetTemporal(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Before(TGeometry temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.BeforeTstzspansetTemporal(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Before(TH3Index temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.BeforeTstzspansetTemporal(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Before(TInt temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.BeforeTstzspansetTemporal(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Before(TJsonb temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.BeforeTstzspansetTemporal(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Before(TNPoint temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.BeforeTstzspansetTemporal(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Before(TPCPatch temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.BeforeTstzspansetTemporal(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Before(TPCPoint temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.BeforeTstzspansetTemporal(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Before(TPose temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.BeforeTstzspansetTemporal(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Before(TPoseChain temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.BeforeTstzspansetTemporal(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Before(TQuadbin temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.BeforeTstzspansetTemporal(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Before(TRGeometry temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.BeforeTstzspansetTemporal(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Before(TS2Cell temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.BeforeTstzspansetTemporal(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Before(TText temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.BeforeTstzspansetTemporal(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public Span?[] Bins(Interval duration, DateTime torigin, bool border_inc, Text zone)
        {
            using var _held = MEOSHold.Of(this, zone);

            IntPtr _duration = Marshal.AllocHGlobal(Marshal.SizeOf<Interval>());
            try
            {
                Marshal.StructureToPtr(duration, _duration, false);
                return MEOSFactory.WrapSpanBlock(Meos.TstzspansetBins(this.Ptr, _duration, MEOSConvert.ToTimestampTz(torigin), border_inc, zone?.Ptr ?? IntPtr.Zero));
            }
            finally
            {
                Marshal.FreeHGlobal(_duration);
            }
        }

        public bool Contained(TBox bbox)
        {
            using var _held = MEOSHold.Of(this, bbox);

            return Meos.ContainedTstzspansetTbox(this.Ptr, bbox?.Ptr ?? IntPtr.Zero);
        }

        public bool Contained(Temporal temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.ContainedTstzspansetTemporal(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Contained(STBox bbox)
        {
            using var _held = MEOSHold.Of(this, bbox);

            return Meos.ContainedTstzspansetStbox(this.Ptr, bbox?.Ptr ?? IntPtr.Zero);
        }

        public bool Contained(TsTzSpan s)
        {
            using var _held = MEOSHold.Of(this, s);

            return Meos.ContainedSpansetSpan(this.Ptr, s?.Ptr ?? IntPtr.Zero);
        }

        public bool Contained(TsTzSpanSet ss2)
        {
            using var _held = MEOSHold.Of(this, ss2);

            return Meos.ContainedSpansetSpanset(this.Ptr, ss2?.Ptr ?? IntPtr.Zero);
        }

        public bool Contained(TBigInt temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.ContainedTstzspansetTemporal(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Contained(TBool temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.ContainedTstzspansetTemporal(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Contained(TCBuffer temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.ContainedTstzspansetTemporal(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Contained(TFloat temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.ContainedTstzspansetTemporal(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Contained(TGeogPoint temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.ContainedTstzspansetTemporal(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Contained(TGeography temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.ContainedTstzspansetTemporal(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Contained(TGeomPoint temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.ContainedTstzspansetTemporal(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Contained(TGeometry temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.ContainedTstzspansetTemporal(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Contained(TH3Index temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.ContainedTstzspansetTemporal(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Contained(TInt temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.ContainedTstzspansetTemporal(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Contained(TJsonb temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.ContainedTstzspansetTemporal(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Contained(TNPoint temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.ContainedTstzspansetTemporal(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Contained(TPCPatch temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.ContainedTstzspansetTemporal(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Contained(TPCPoint temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.ContainedTstzspansetTemporal(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Contained(TPose temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.ContainedTstzspansetTemporal(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Contained(TPoseChain temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.ContainedTstzspansetTemporal(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Contained(TQuadbin temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.ContainedTstzspansetTemporal(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Contained(TRGeometry temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.ContainedTstzspansetTemporal(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Contained(TS2Cell temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.ContainedTstzspansetTemporal(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Contained(TText temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.ContainedTstzspansetTemporal(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Contains(DateTime t)
        {
            using var _held = MEOSHold.Of(this);

            return Meos.ContainsSpansetTimestamptz(this.Ptr, MEOSConvert.ToTimestampTz(t));
        }

        public bool Contains(TBox bbox)
        {
            using var _held = MEOSHold.Of(this, bbox);

            return Meos.ContainsTstzspansetTbox(this.Ptr, bbox?.Ptr ?? IntPtr.Zero);
        }

        public bool Contains(Temporal temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.ContainsTstzspansetTemporal(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Contains(STBox bbox)
        {
            using var _held = MEOSHold.Of(this, bbox);

            return Meos.ContainsTstzspansetStbox(this.Ptr, bbox?.Ptr ?? IntPtr.Zero);
        }

        public bool Contains(TsTzSpan s)
        {
            using var _held = MEOSHold.Of(this, s);

            return Meos.ContainsSpansetSpan(this.Ptr, s?.Ptr ?? IntPtr.Zero);
        }

        public bool Contains(TsTzSpanSet ss2)
        {
            using var _held = MEOSHold.Of(this, ss2);

            return Meos.ContainsSpansetSpanset(this.Ptr, ss2?.Ptr ?? IntPtr.Zero);
        }

        public bool Contains(TBigInt temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.ContainsTstzspansetTemporal(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Contains(TBool temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.ContainsTstzspansetTemporal(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Contains(TCBuffer temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.ContainsTstzspansetTemporal(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Contains(TFloat temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.ContainsTstzspansetTemporal(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Contains(TGeogPoint temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.ContainsTstzspansetTemporal(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Contains(TGeography temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.ContainsTstzspansetTemporal(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Contains(TGeomPoint temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.ContainsTstzspansetTemporal(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Contains(TGeometry temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.ContainsTstzspansetTemporal(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Contains(TH3Index temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.ContainsTstzspansetTemporal(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Contains(TInt temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.ContainsTstzspansetTemporal(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Contains(TJsonb temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.ContainsTstzspansetTemporal(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Contains(TNPoint temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.ContainsTstzspansetTemporal(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Contains(TPCPatch temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.ContainsTstzspansetTemporal(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Contains(TPCPoint temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.ContainsTstzspansetTemporal(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Contains(TPose temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.ContainsTstzspansetTemporal(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Contains(TPoseChain temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.ContainsTstzspansetTemporal(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Contains(TQuadbin temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.ContainsTstzspansetTemporal(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Contains(TRGeometry temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.ContainsTstzspansetTemporal(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Contains(TS2Cell temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.ContainsTstzspansetTemporal(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Contains(TText temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.ContainsTstzspansetTemporal(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public Interval? Distance(DateTime t)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSConvert.ToStruct<Interval>(Meos.DistanceSpansetTimestamptz(this.Ptr, MEOSConvert.ToTimestampTz(t)));
        }

        public Interval? Distance(TsTzSpan s)
        {
            using var _held = MEOSHold.Of(this, s);

            return MEOSConvert.ToStruct<Interval>(Meos.DistanceTstzspansetTstzspan(this.Ptr, s?.Ptr ?? IntPtr.Zero));
        }

        public Interval? Distance(TsTzSpanSet ss2)
        {
            using var _held = MEOSHold.Of(this, ss2);

            return MEOSConvert.ToStruct<Interval>(Meos.DistanceTstzspansetTstzspanset(this.Ptr, ss2?.Ptr ?? IntPtr.Zero));
        }

        public Interval? Distance(Temporal temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return MEOSConvert.ToStruct<Interval>(Meos.DistanceTstzspansetTemporal(this.Ptr, temp?.Ptr ?? IntPtr.Zero));
        }

        public Interval? Distance(TBox bbox)
        {
            using var _held = MEOSHold.Of(this, bbox);

            return MEOSConvert.ToStruct<Interval>(Meos.DistanceTstzspansetTbox(this.Ptr, bbox?.Ptr ?? IntPtr.Zero));
        }

        public Interval? Distance(STBox bbox)
        {
            using var _held = MEOSHold.Of(this, bbox);

            return MEOSConvert.ToStruct<Interval>(Meos.DistanceTstzspansetStbox(this.Ptr, bbox?.Ptr ?? IntPtr.Zero));
        }

        public Interval? Distance(TBigInt temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return MEOSConvert.ToStruct<Interval>(Meos.DistanceTstzspansetTemporal(this.Ptr, temp?.Ptr ?? IntPtr.Zero));
        }

        public Interval? Distance(TBool temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return MEOSConvert.ToStruct<Interval>(Meos.DistanceTstzspansetTemporal(this.Ptr, temp?.Ptr ?? IntPtr.Zero));
        }

        public Interval? Distance(TCBuffer temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return MEOSConvert.ToStruct<Interval>(Meos.DistanceTstzspansetTemporal(this.Ptr, temp?.Ptr ?? IntPtr.Zero));
        }

        public Interval? Distance(TFloat temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return MEOSConvert.ToStruct<Interval>(Meos.DistanceTstzspansetTemporal(this.Ptr, temp?.Ptr ?? IntPtr.Zero));
        }

        public Interval? Distance(TGeogPoint temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return MEOSConvert.ToStruct<Interval>(Meos.DistanceTstzspansetTemporal(this.Ptr, temp?.Ptr ?? IntPtr.Zero));
        }

        public Interval? Distance(TGeography temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return MEOSConvert.ToStruct<Interval>(Meos.DistanceTstzspansetTemporal(this.Ptr, temp?.Ptr ?? IntPtr.Zero));
        }

        public Interval? Distance(TGeomPoint temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return MEOSConvert.ToStruct<Interval>(Meos.DistanceTstzspansetTemporal(this.Ptr, temp?.Ptr ?? IntPtr.Zero));
        }

        public Interval? Distance(TGeometry temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return MEOSConvert.ToStruct<Interval>(Meos.DistanceTstzspansetTemporal(this.Ptr, temp?.Ptr ?? IntPtr.Zero));
        }

        public Interval? Distance(TH3Index temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return MEOSConvert.ToStruct<Interval>(Meos.DistanceTstzspansetTemporal(this.Ptr, temp?.Ptr ?? IntPtr.Zero));
        }

        public Interval? Distance(TInt temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return MEOSConvert.ToStruct<Interval>(Meos.DistanceTstzspansetTemporal(this.Ptr, temp?.Ptr ?? IntPtr.Zero));
        }

        public Interval? Distance(TJsonb temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return MEOSConvert.ToStruct<Interval>(Meos.DistanceTstzspansetTemporal(this.Ptr, temp?.Ptr ?? IntPtr.Zero));
        }

        public Interval? Distance(TNPoint temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return MEOSConvert.ToStruct<Interval>(Meos.DistanceTstzspansetTemporal(this.Ptr, temp?.Ptr ?? IntPtr.Zero));
        }

        public Interval? Distance(TPCPatch temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return MEOSConvert.ToStruct<Interval>(Meos.DistanceTstzspansetTemporal(this.Ptr, temp?.Ptr ?? IntPtr.Zero));
        }

        public Interval? Distance(TPCPoint temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return MEOSConvert.ToStruct<Interval>(Meos.DistanceTstzspansetTemporal(this.Ptr, temp?.Ptr ?? IntPtr.Zero));
        }

        public Interval? Distance(TPose temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return MEOSConvert.ToStruct<Interval>(Meos.DistanceTstzspansetTemporal(this.Ptr, temp?.Ptr ?? IntPtr.Zero));
        }

        public Interval? Distance(TPoseChain temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return MEOSConvert.ToStruct<Interval>(Meos.DistanceTstzspansetTemporal(this.Ptr, temp?.Ptr ?? IntPtr.Zero));
        }

        public Interval? Distance(TQuadbin temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return MEOSConvert.ToStruct<Interval>(Meos.DistanceTstzspansetTemporal(this.Ptr, temp?.Ptr ?? IntPtr.Zero));
        }

        public Interval? Distance(TRGeometry temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return MEOSConvert.ToStruct<Interval>(Meos.DistanceTstzspansetTemporal(this.Ptr, temp?.Ptr ?? IntPtr.Zero));
        }

        public Interval? Distance(TS2Cell temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return MEOSConvert.ToStruct<Interval>(Meos.DistanceTstzspansetTemporal(this.Ptr, temp?.Ptr ?? IntPtr.Zero));
        }

        public Interval? Distance(TText temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return MEOSConvert.ToStruct<Interval>(Meos.DistanceTstzspansetTemporal(this.Ptr, temp?.Ptr ?? IntPtr.Zero));
        }

        public Interval? Duration(bool boundspan)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSConvert.ToStruct<Interval>(Meos.TstzspansetDuration(this.Ptr, boundspan));
        }

        public int? EOverlaps(TAlpha temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.EverOverlapsTstzspansetTemporal(this.Ptr, temp?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? EOverlaps(TBool temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.EverOverlapsTstzspansetTemporal(this.Ptr, temp?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? EOverlaps(TJsonb temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.EverOverlapsTstzspansetTemporal(this.Ptr, temp?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? EOverlaps(TText temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.EverOverlapsTstzspansetTemporal(this.Ptr, temp?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public DateTime EndTimestamptz()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSConvert.ToDateTime(Meos.TstzspansetEndTimestamptz(this.Ptr));
        }

        public int? EverOverlaps(TAlpha temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.EverOverlapsTstzspansetTemporal(this.Ptr, temp?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? EverOverlaps(TBool temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.EverOverlapsTstzspansetTemporal(this.Ptr, temp?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? EverOverlaps(TJsonb temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.EverOverlapsTstzspansetTemporal(this.Ptr, temp?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? EverOverlaps(TText temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.EverOverlapsTstzspansetTemporal(this.Ptr, temp?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public SpanSet? Intersection(DateTime t)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapSpanSet(Meos.IntersectionSpansetTimestamptz(this.Ptr, MEOSConvert.ToTimestampTz(t)));
        }

        public SpanSet? Intersection(TsTzSet set)
        {
            using var _held = MEOSHold.Of(this, set);

            return MEOSFactory.WrapSpanSet(Meos.IntersectionSpansetSet(this.Ptr, set?.Ptr ?? IntPtr.Zero));
        }

        public SpanSet? Intersection(TsTzSpan s)
        {
            using var _held = MEOSHold.Of(this, s);

            return MEOSFactory.WrapSpanSet(Meos.IntersectionSpansetSpan(this.Ptr, s?.Ptr ?? IntPtr.Zero));
        }

        public SpanSet? Intersection(TsTzSpanSet ss2)
        {
            using var _held = MEOSHold.Of(this, ss2);

            return MEOSFactory.WrapSpanSet(Meos.IntersectionSpansetSpanset(this.Ptr, ss2?.Ptr ?? IntPtr.Zero));
        }

        public bool Left(TsTzSpan s)
        {
            using var _held = MEOSHold.Of(this, s);

            return Meos.LeftSpansetSpan(this.Ptr, s?.Ptr ?? IntPtr.Zero);
        }

        public bool Left(TsTzSpanSet ss2)
        {
            using var _held = MEOSHold.Of(this, ss2);

            return Meos.LeftSpansetSpanset(this.Ptr, ss2?.Ptr ?? IntPtr.Zero);
        }

        public DateTime Lower()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSConvert.ToDateTime(Meos.TstzspansetLower(this.Ptr));
        }

        public SpanSet? Minus(DateTime t)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapSpanSet(Meos.MinusSpansetTimestamptz(this.Ptr, MEOSConvert.ToTimestampTz(t)));
        }

        public SpanSet? Minus(TsTzSet set)
        {
            using var _held = MEOSHold.Of(this, set);

            return MEOSFactory.WrapSpanSet(Meos.MinusSpansetSet(this.Ptr, set?.Ptr ?? IntPtr.Zero));
        }

        public SpanSet? Minus(TsTzSpan s)
        {
            using var _held = MEOSHold.Of(this, s);

            return MEOSFactory.WrapSpanSet(Meos.MinusSpansetSpan(this.Ptr, s?.Ptr ?? IntPtr.Zero));
        }

        public SpanSet? Minus(TsTzSpanSet ss2)
        {
            using var _held = MEOSHold.Of(this, ss2);

            return MEOSFactory.WrapSpanSet(Meos.MinusSpansetSpanset(this.Ptr, ss2?.Ptr ?? IntPtr.Zero));
        }

        public int NumTimestamps()
        {
            using var _held = MEOSHold.Of(this);

            return Meos.TstzspansetNumTimestamps(this.Ptr);
        }

        public bool Overafter(DateTime t)
        {
            using var _held = MEOSHold.Of(this);

            return Meos.OverafterSpansetTimestamptz(this.Ptr, MEOSConvert.ToTimestampTz(t));
        }

        public bool Overafter(TBox bbox)
        {
            using var _held = MEOSHold.Of(this, bbox);

            return Meos.OverafterTstzspansetTbox(this.Ptr, bbox?.Ptr ?? IntPtr.Zero);
        }

        public bool Overafter(Temporal temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.OverafterTstzspansetTemporal(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Overafter(STBox bbox)
        {
            using var _held = MEOSHold.Of(this, bbox);

            return Meos.OverafterTstzspansetStbox(this.Ptr, bbox?.Ptr ?? IntPtr.Zero);
        }

        public bool Overafter(TsTzSpan s)
        {
            using var _held = MEOSHold.Of(this, s);

            return Meos.OverrightSpansetSpan(this.Ptr, s?.Ptr ?? IntPtr.Zero);
        }

        public bool Overafter(TsTzSpanSet ss2)
        {
            using var _held = MEOSHold.Of(this, ss2);

            return Meos.OverrightSpansetSpanset(this.Ptr, ss2?.Ptr ?? IntPtr.Zero);
        }

        public bool Overafter(TBigInt temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.OverafterTstzspansetTemporal(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Overafter(TBool temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.OverafterTstzspansetTemporal(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Overafter(TCBuffer temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.OverafterTstzspansetTemporal(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Overafter(TFloat temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.OverafterTstzspansetTemporal(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Overafter(TGeogPoint temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.OverafterTstzspansetTemporal(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Overafter(TGeography temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.OverafterTstzspansetTemporal(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Overafter(TGeomPoint temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.OverafterTstzspansetTemporal(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Overafter(TGeometry temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.OverafterTstzspansetTemporal(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Overafter(TH3Index temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.OverafterTstzspansetTemporal(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Overafter(TInt temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.OverafterTstzspansetTemporal(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Overafter(TJsonb temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.OverafterTstzspansetTemporal(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Overafter(TNPoint temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.OverafterTstzspansetTemporal(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Overafter(TPCPatch temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.OverafterTstzspansetTemporal(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Overafter(TPCPoint temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.OverafterTstzspansetTemporal(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Overafter(TPose temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.OverafterTstzspansetTemporal(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Overafter(TPoseChain temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.OverafterTstzspansetTemporal(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Overafter(TQuadbin temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.OverafterTstzspansetTemporal(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Overafter(TRGeometry temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.OverafterTstzspansetTemporal(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Overafter(TS2Cell temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.OverafterTstzspansetTemporal(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Overafter(TText temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.OverafterTstzspansetTemporal(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Overbefore(DateTime t)
        {
            using var _held = MEOSHold.Of(this);

            return Meos.OverbeforeSpansetTimestamptz(this.Ptr, MEOSConvert.ToTimestampTz(t));
        }

        public bool Overbefore(TBox bbox)
        {
            using var _held = MEOSHold.Of(this, bbox);

            return Meos.OverbeforeTstzspansetTbox(this.Ptr, bbox?.Ptr ?? IntPtr.Zero);
        }

        public bool Overbefore(Temporal temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.OverbeforeTstzspansetTemporal(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Overbefore(STBox bbox)
        {
            using var _held = MEOSHold.Of(this, bbox);

            return Meos.OverbeforeTstzspansetStbox(this.Ptr, bbox?.Ptr ?? IntPtr.Zero);
        }

        public bool Overbefore(TsTzSpan s)
        {
            using var _held = MEOSHold.Of(this, s);

            return Meos.OverleftSpansetSpan(this.Ptr, s?.Ptr ?? IntPtr.Zero);
        }

        public bool Overbefore(TsTzSpanSet ss2)
        {
            using var _held = MEOSHold.Of(this, ss2);

            return Meos.OverleftSpansetSpanset(this.Ptr, ss2?.Ptr ?? IntPtr.Zero);
        }

        public bool Overbefore(TBigInt temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.OverbeforeTstzspansetTemporal(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Overbefore(TBool temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.OverbeforeTstzspansetTemporal(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Overbefore(TCBuffer temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.OverbeforeTstzspansetTemporal(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Overbefore(TFloat temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.OverbeforeTstzspansetTemporal(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Overbefore(TGeogPoint temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.OverbeforeTstzspansetTemporal(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Overbefore(TGeography temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.OverbeforeTstzspansetTemporal(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Overbefore(TGeomPoint temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.OverbeforeTstzspansetTemporal(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Overbefore(TGeometry temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.OverbeforeTstzspansetTemporal(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Overbefore(TH3Index temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.OverbeforeTstzspansetTemporal(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Overbefore(TInt temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.OverbeforeTstzspansetTemporal(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Overbefore(TJsonb temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.OverbeforeTstzspansetTemporal(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Overbefore(TNPoint temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.OverbeforeTstzspansetTemporal(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Overbefore(TPCPatch temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.OverbeforeTstzspansetTemporal(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Overbefore(TPCPoint temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.OverbeforeTstzspansetTemporal(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Overbefore(TPose temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.OverbeforeTstzspansetTemporal(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Overbefore(TPoseChain temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.OverbeforeTstzspansetTemporal(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Overbefore(TQuadbin temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.OverbeforeTstzspansetTemporal(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Overbefore(TRGeometry temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.OverbeforeTstzspansetTemporal(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Overbefore(TS2Cell temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.OverbeforeTstzspansetTemporal(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Overbefore(TText temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.OverbeforeTstzspansetTemporal(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Overlaps(TBox bbox)
        {
            using var _held = MEOSHold.Of(this, bbox);

            return Meos.OverlapsTstzspansetTbox(this.Ptr, bbox?.Ptr ?? IntPtr.Zero);
        }

        public bool Overlaps(Temporal temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.OverlapsTstzspansetTemporal(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Overlaps(STBox bbox)
        {
            using var _held = MEOSHold.Of(this, bbox);

            return Meos.OverlapsTstzspansetStbox(this.Ptr, bbox?.Ptr ?? IntPtr.Zero);
        }

        public bool Overlaps(TsTzSpan s)
        {
            using var _held = MEOSHold.Of(this, s);

            return Meos.OverlapsSpansetSpan(this.Ptr, s?.Ptr ?? IntPtr.Zero);
        }

        public bool Overlaps(TsTzSpanSet ss2)
        {
            using var _held = MEOSHold.Of(this, ss2);

            return Meos.OverlapsSpansetSpanset(this.Ptr, ss2?.Ptr ?? IntPtr.Zero);
        }

        public bool Overlaps(TBigInt temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.OverlapsTstzspansetTemporal(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Overlaps(TBool temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.OverlapsTstzspansetTemporal(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Overlaps(TCBuffer temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.OverlapsTstzspansetTemporal(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Overlaps(TFloat temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.OverlapsTstzspansetTemporal(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Overlaps(TGeogPoint temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.OverlapsTstzspansetTemporal(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Overlaps(TGeography temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.OverlapsTstzspansetTemporal(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Overlaps(TGeomPoint temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.OverlapsTstzspansetTemporal(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Overlaps(TGeometry temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.OverlapsTstzspansetTemporal(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Overlaps(TH3Index temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.OverlapsTstzspansetTemporal(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Overlaps(TInt temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.OverlapsTstzspansetTemporal(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Overlaps(TJsonb temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.OverlapsTstzspansetTemporal(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Overlaps(TNPoint temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.OverlapsTstzspansetTemporal(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Overlaps(TPCPatch temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.OverlapsTstzspansetTemporal(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Overlaps(TPCPoint temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.OverlapsTstzspansetTemporal(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Overlaps(TPose temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.OverlapsTstzspansetTemporal(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Overlaps(TPoseChain temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.OverlapsTstzspansetTemporal(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Overlaps(TQuadbin temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.OverlapsTstzspansetTemporal(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Overlaps(TRGeometry temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.OverlapsTstzspansetTemporal(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Overlaps(TS2Cell temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.OverlapsTstzspansetTemporal(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Overlaps(TText temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.OverlapsTstzspansetTemporal(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Overleft(TsTzSpan s)
        {
            using var _held = MEOSHold.Of(this, s);

            return Meos.OverleftSpansetSpan(this.Ptr, s?.Ptr ?? IntPtr.Zero);
        }

        public bool Overleft(TsTzSpanSet ss2)
        {
            using var _held = MEOSHold.Of(this, ss2);

            return Meos.OverleftSpansetSpanset(this.Ptr, ss2?.Ptr ?? IntPtr.Zero);
        }

        public bool Overright(TsTzSpan s)
        {
            using var _held = MEOSHold.Of(this, s);

            return Meos.OverrightSpansetSpan(this.Ptr, s?.Ptr ?? IntPtr.Zero);
        }

        public bool Overright(TsTzSpanSet ss2)
        {
            using var _held = MEOSHold.Of(this, ss2);

            return Meos.OverrightSpansetSpanset(this.Ptr, ss2?.Ptr ?? IntPtr.Zero);
        }

        public bool Right(TsTzSpan s)
        {
            using var _held = MEOSHold.Of(this, s);

            return Meos.RightSpansetSpan(this.Ptr, s?.Ptr ?? IntPtr.Zero);
        }

        public bool Right(TsTzSpanSet ss2)
        {
            using var _held = MEOSHold.Of(this, ss2);

            return Meos.RightSpansetSpanset(this.Ptr, ss2?.Ptr ?? IntPtr.Zero);
        }

        public bool Same(TBox bbox)
        {
            using var _held = MEOSHold.Of(this, bbox);

            return Meos.SameTstzspansetTbox(this.Ptr, bbox?.Ptr ?? IntPtr.Zero);
        }

        public bool Same(Temporal temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.SameTstzspansetTemporal(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Same(STBox bbox)
        {
            using var _held = MEOSHold.Of(this, bbox);

            return Meos.SameTstzspansetStbox(this.Ptr, bbox?.Ptr ?? IntPtr.Zero);
        }

        public bool Same(TBigInt temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.SameTstzspansetTemporal(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Same(TBool temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.SameTstzspansetTemporal(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Same(TCBuffer temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.SameTstzspansetTemporal(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Same(TFloat temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.SameTstzspansetTemporal(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Same(TGeogPoint temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.SameTstzspansetTemporal(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Same(TGeography temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.SameTstzspansetTemporal(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Same(TGeomPoint temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.SameTstzspansetTemporal(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Same(TGeometry temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.SameTstzspansetTemporal(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Same(TH3Index temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.SameTstzspansetTemporal(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Same(TInt temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.SameTstzspansetTemporal(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Same(TJsonb temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.SameTstzspansetTemporal(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Same(TNPoint temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.SameTstzspansetTemporal(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Same(TPCPatch temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.SameTstzspansetTemporal(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Same(TPCPoint temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.SameTstzspansetTemporal(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Same(TPose temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.SameTstzspansetTemporal(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Same(TPoseChain temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.SameTstzspansetTemporal(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Same(TQuadbin temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.SameTstzspansetTemporal(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Same(TRGeometry temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.SameTstzspansetTemporal(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Same(TS2Cell temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.SameTstzspansetTemporal(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Same(TText temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.SameTstzspansetTemporal(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public SpanSet? Scale(Interval duration)
        {
            using var _held = MEOSHold.Of(this);

            IntPtr _duration = Marshal.AllocHGlobal(Marshal.SizeOf<Interval>());
            try
            {
                Marshal.StructureToPtr(duration, _duration, false);
                return MEOSFactory.WrapSpanSet(Meos.TstzspansetScale(this.Ptr, _duration));
            }
            finally
            {
                Marshal.FreeHGlobal(_duration);
            }
        }

        public SpanSet? Shift(Interval shift)
        {
            using var _held = MEOSHold.Of(this);

            IntPtr _shift = Marshal.AllocHGlobal(Marshal.SizeOf<Interval>());
            try
            {
                Marshal.StructureToPtr(shift, _shift, false);
                return MEOSFactory.WrapSpanSet(Meos.TstzspansetShift(this.Ptr, _shift));
            }
            finally
            {
                Marshal.FreeHGlobal(_shift);
            }
        }

        public SpanSet? ShiftScale(Interval shift, Interval duration)
        {
            using var _held = MEOSHold.Of(this);

            IntPtr _shift = Marshal.AllocHGlobal(Marshal.SizeOf<Interval>());
            IntPtr _duration = Marshal.AllocHGlobal(Marshal.SizeOf<Interval>());
            try
            {
                Marshal.StructureToPtr(shift, _shift, false);
                Marshal.StructureToPtr(duration, _duration, false);
                return MEOSFactory.WrapSpanSet(Meos.TstzspansetShiftScale(this.Ptr, _shift, _duration));
            }
            finally
            {
                Marshal.FreeHGlobal(_shift);
                Marshal.FreeHGlobal(_duration);
            }
        }

        public DateTime StartTimestamptz()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSConvert.ToDateTime(Meos.TstzspansetStartTimestamptz(this.Ptr));
        }

        public Set? Timestamps()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapSet(Meos.TstzspansetTimestamps(this.Ptr));
        }

        public DateTime? TimestamptzN(int n)
        {
            using var _held = MEOSHold.Of(this);

            IntPtr _result = Marshal.AllocHGlobal(8);
            try
            {
                if (!Meos.TstzspansetTimestamptzN(this.Ptr, n, _result))
                {
                    return null;
                }

                return MEOSConvert.ToDateTime(Marshal.ReadInt64(_result));
            }
            finally
            {
                Marshal.FreeHGlobal(_result);
            }
        }

        public SpanSet? ToDatespanset()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapSpanSet(Meos.TstzspansetToDatespanset(this.Ptr));
        }

        public STBox? ToStbox()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapSTBox(Meos.TstzspansetToStbox(this.Ptr));
        }

        public SpanSet? Tprecision(Interval duration, DateTime torigin, Text zone)
        {
            using var _held = MEOSHold.Of(this, zone);

            IntPtr _duration = Marshal.AllocHGlobal(Marshal.SizeOf<Interval>());
            try
            {
                Marshal.StructureToPtr(duration, _duration, false);
                return MEOSFactory.WrapSpanSet(Meos.TstzspansetTprecision(this.Ptr, _duration, MEOSConvert.ToTimestampTz(torigin), zone?.Ptr ?? IntPtr.Zero));
            }
            finally
            {
                Marshal.FreeHGlobal(_duration);
            }
        }

        public SpanSet? Union(DateTime t)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapSpanSet(Meos.UnionSpansetTimestamptz(this.Ptr, MEOSConvert.ToTimestampTz(t)));
        }

        public SpanSet? Union(TsTzSet set)
        {
            using var _held = MEOSHold.Of(this, set);

            return MEOSFactory.WrapSpanSet(Meos.UnionSpansetSet(this.Ptr, set?.Ptr ?? IntPtr.Zero));
        }

        public SpanSet? Union(TsTzSpan s)
        {
            using var _held = MEOSHold.Of(this, s);

            return MEOSFactory.WrapSpanSet(Meos.UnionSpansetSpan(this.Ptr, s?.Ptr ?? IntPtr.Zero));
        }

        public SpanSet? Union(TsTzSpanSet ss2)
        {
            using var _held = MEOSHold.Of(this, ss2);

            return MEOSFactory.WrapSpanSet(Meos.UnionSpansetSpanset(this.Ptr, ss2?.Ptr ?? IntPtr.Zero));
        }

        public DateTime Upper()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSConvert.ToDateTime(Meos.TstzspansetUpper(this.Ptr));
        }

        public static TsTzSpanSet? FromText(string str)
            => (TsTzSpanSet?) MEOSFactory.WrapSpanSet(Meos.TstzspansetIn(str));

        public static TsTzSpanSet? FromTimestamptz(DateTime t)
            => (TsTzSpanSet?) MEOSFactory.WrapSpanSet(Meos.TimestamptzToSpanset(MEOSConvert.ToTimestampTz(t)));

        public static TsTzSpanSet? Minus(DateTime t, SpanSet ss)
        {
            using var _held = MEOSHold.Of(ss);

            return (TsTzSpanSet?) MEOSFactory.WrapSpanSet(Meos.MinusTimestamptzSpanset(MEOSConvert.ToTimestampTz(t), ss?.Ptr ?? IntPtr.Zero));
        }

        public static bool Overafter(DateTime t, SpanSet ss)
        {
            using var _held = MEOSHold.Of(ss);

            return Meos.OverafterTimestamptzSpanset(MEOSConvert.ToTimestampTz(t), ss?.Ptr ?? IntPtr.Zero);
        }

        public static bool Overbefore(DateTime t, SpanSet ss)
        {
            using var _held = MEOSHold.Of(ss);

            return Meos.OverbeforeTimestamptzSpanset(MEOSConvert.ToTimestampTz(t), ss?.Ptr ?? IntPtr.Zero);
        }

    }
}
