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
    /// <summary>The TPCPoint class of the MEOS object model.</summary>
    [System.CodeDom.Compiler.GeneratedCode("MEOS.NET.ObjectGen", "0.1.0")]
    public class TPCPoint : TSpatial
    {
        /// <summary>The value at <paramref name="ptr"/>, owned by
        /// <paramref name="owner"/>, or by a new owner releasing it with
        /// <c>meos_free</c> where none is given.</summary>
        internal TPCPoint(IntPtr ptr, MEOSHandle? owner = null)
            : base(ptr, owner ?? new MEOSHandle(ptr, static p => Meos.MeosFree(p))) { }

        /// <summary>The text MEOS writes this value as.</summary>
        public override string ToString()
            => this.AsText(15);

        public int? AEqual(PCPoint pt)
        {
            using var _held = MEOSHold.Of(this, pt);

            return Meos.AlwaysEqTpcpointPcpoint(this.Ptr, pt?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? AEqual(TPCPoint temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.AlwaysEqTpcpointTpcpoint(this.Ptr, temp2?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? ANotEqual(PCPoint pt)
        {
            using var _held = MEOSHold.Of(this, pt);

            return Meos.AlwaysNeTpcpointPcpoint(this.Ptr, pt?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? ANotEqual(TPCPoint temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.AlwaysNeTpcpointTpcpoint(this.Ptr, temp2?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? AOverlaps(TPCBox bbox)
        {
            using var _held = MEOSHold.Of(this, bbox);

            return Meos.AlwaysOverlapsTpcpointTpcbox(this.Ptr, bbox?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public bool Above(TPCBox bbox)
        {
            using var _held = MEOSHold.Of(this, bbox);

            return Meos.AboveTpointcloudTpcbox(this.Ptr, bbox?.Ptr ?? IntPtr.Zero);
        }

        public bool Above(TPCPoint temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.AboveTpointcloudTpointcloud(this.Ptr, temp2?.Ptr ?? IntPtr.Zero);
        }

        public bool Adjacent(TPCBox bbox)
        {
            using var _held = MEOSHold.Of(this, bbox);

            return Meos.AdjacentTpointcloudTpcbox(this.Ptr, bbox?.Ptr ?? IntPtr.Zero);
        }

        public bool Adjacent(TPCPoint temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.AdjacentTpointcloudTpointcloud(this.Ptr, temp2?.Ptr ?? IntPtr.Zero);
        }

        public bool After(TPCBox bbox)
        {
            using var _held = MEOSHold.Of(this, bbox);

            return Meos.AfterTpointcloudTpcbox(this.Ptr, bbox?.Ptr ?? IntPtr.Zero);
        }

        public bool After(TPCPoint temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.AfterTpointcloudTpointcloud(this.Ptr, temp2?.Ptr ?? IntPtr.Zero);
        }

        public int? AlwaysEqual(PCPoint pt)
        {
            using var _held = MEOSHold.Of(this, pt);

            return Meos.AlwaysEqTpcpointPcpoint(this.Ptr, pt?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? AlwaysEqual(TPCPoint temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.AlwaysEqTpcpointTpcpoint(this.Ptr, temp2?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? AlwaysNotEqual(PCPoint pt)
        {
            using var _held = MEOSHold.Of(this, pt);

            return Meos.AlwaysNeTpcpointPcpoint(this.Ptr, pt?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? AlwaysNotEqual(TPCPoint temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.AlwaysNeTpcpointTpcpoint(this.Ptr, temp2?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? AlwaysOverlaps(TPCBox bbox)
        {
            using var _held = MEOSHold.Of(this, bbox);

            return Meos.AlwaysOverlapsTpcpointTpcbox(this.Ptr, bbox?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public Temporal? AtTpcbox(TPCBox bbox, bool border_inc)
        {
            using var _held = MEOSHold.Of(this, bbox);

            return MEOSFactory.WrapTemporal(Meos.TpcpointAtTpcbox(this.Ptr, bbox?.Ptr ?? IntPtr.Zero, border_inc));
        }

        public Temporal? AtValue(PCPoint pt)
        {
            using var _held = MEOSHold.Of(this, pt);

            return MEOSFactory.WrapTemporal(Meos.TpcpointAtValue(this.Ptr, pt?.Ptr ?? IntPtr.Zero));
        }

        public bool Back(TPCBox bbox)
        {
            using var _held = MEOSHold.Of(this, bbox);

            return Meos.BackTpointcloudTpcbox(this.Ptr, bbox?.Ptr ?? IntPtr.Zero);
        }

        public bool Back(TPCPoint temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.BackTpointcloudTpointcloud(this.Ptr, temp2?.Ptr ?? IntPtr.Zero);
        }

        public bool Before(TPCBox bbox)
        {
            using var _held = MEOSHold.Of(this, bbox);

            return Meos.BeforeTpointcloudTpcbox(this.Ptr, bbox?.Ptr ?? IntPtr.Zero);
        }

        public bool Before(TPCPoint temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.BeforeTpointcloudTpointcloud(this.Ptr, temp2?.Ptr ?? IntPtr.Zero);
        }

        public bool Below(TPCBox bbox)
        {
            using var _held = MEOSHold.Of(this, bbox);

            return Meos.BelowTpointcloudTpcbox(this.Ptr, bbox?.Ptr ?? IntPtr.Zero);
        }

        public bool Below(TPCPoint temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.BelowTpointcloudTpointcloud(this.Ptr, temp2?.Ptr ?? IntPtr.Zero);
        }

        public bool Contained(TPCBox bbox)
        {
            using var _held = MEOSHold.Of(this, bbox);

            return Meos.ContainedTpointcloudTpcbox(this.Ptr, bbox?.Ptr ?? IntPtr.Zero);
        }

        public bool Contained(TPCPoint temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.ContainedTpointcloudTpointcloud(this.Ptr, temp2?.Ptr ?? IntPtr.Zero);
        }

        public bool Contains(TPCBox bbox)
        {
            using var _held = MEOSHold.Of(this, bbox);

            return Meos.ContainsTpointcloudTpcbox(this.Ptr, bbox?.Ptr ?? IntPtr.Zero);
        }

        public bool Contains(TPCPoint temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.ContainsTpointcloudTpointcloud(this.Ptr, temp2?.Ptr ?? IntPtr.Zero);
        }

        public int? EEqual(PCPoint pt)
        {
            using var _held = MEOSHold.Of(this, pt);

            return Meos.EverEqTpcpointPcpoint(this.Ptr, pt?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? EEqual(TPCPoint temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.EverEqTpcpointTpcpoint(this.Ptr, temp2?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public bool EIntersects(Geometry gs)
        {
            using var _held = MEOSHold.Of(this, gs);

            return Meos.EintersectsTpcpointGeo(this.Ptr, gs?.Ptr ?? IntPtr.Zero);
        }

        public int? ENotEqual(PCPoint pt)
        {
            using var _held = MEOSHold.Of(this, pt);

            return Meos.EverNeTpcpointPcpoint(this.Ptr, pt?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? ENotEqual(TPCPoint temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.EverNeTpcpointTpcpoint(this.Ptr, temp2?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? EOverlaps(TPCBox bbox)
        {
            using var _held = MEOSHold.Of(this, bbox);

            return Meos.EverOverlapsTpcpointTpcbox(this.Ptr, bbox?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public PCPoint? EndValue()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapPCPoint(Meos.TpcpointEndValue(this.Ptr));
        }

        public int? EverEqual(PCPoint pt)
        {
            using var _held = MEOSHold.Of(this, pt);

            return Meos.EverEqTpcpointPcpoint(this.Ptr, pt?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? EverEqual(TPCPoint temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.EverEqTpcpointTpcpoint(this.Ptr, temp2?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public bool EverIntersects(Geometry gs)
        {
            using var _held = MEOSHold.Of(this, gs);

            return Meos.EintersectsTpcpointGeo(this.Ptr, gs?.Ptr ?? IntPtr.Zero);
        }

        public int? EverNotEqual(PCPoint pt)
        {
            using var _held = MEOSHold.Of(this, pt);

            return Meos.EverNeTpcpointPcpoint(this.Ptr, pt?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? EverNotEqual(TPCPoint temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.EverNeTpcpointTpcpoint(this.Ptr, temp2?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? EverOverlaps(TPCBox bbox)
        {
            using var _held = MEOSHold.Of(this, bbox);

            return Meos.EverOverlapsTpcpointTpcbox(this.Ptr, bbox?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public bool Front(TPCBox bbox)
        {
            using var _held = MEOSHold.Of(this, bbox);

            return Meos.FrontTpointcloudTpcbox(this.Ptr, bbox?.Ptr ?? IntPtr.Zero);
        }

        public bool Front(TPCPoint temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.FrontTpointcloudTpointcloud(this.Ptr, temp2?.Ptr ?? IntPtr.Zero);
        }

        public Temporal? GetDim(string name)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.TpcpointGetDim(this.Ptr, name));
        }

        public Temporal? GetX()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.TpcpointGetX(this.Ptr));
        }

        public Temporal? GetY()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.TpcpointGetY(this.Ptr));
        }

        public Temporal? GetZ()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.TpcpointGetZ(this.Ptr));
        }

        public bool Left(TPCBox bbox)
        {
            using var _held = MEOSHold.Of(this, bbox);

            return Meos.LeftTpointcloudTpcbox(this.Ptr, bbox?.Ptr ?? IntPtr.Zero);
        }

        public bool Left(TPCPoint temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.LeftTpointcloudTpointcloud(this.Ptr, temp2?.Ptr ?? IntPtr.Zero);
        }

        public TPCBox?[] MergeEachNTpcboxes(int elem_count)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTPCBoxBlock(Meos.TpointcloudMergeEachNTpcboxes(this.Ptr, elem_count));
        }

        public TPCBox?[] MergeNTpcboxes(int box_count)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTPCBoxBlock(Meos.TpointcloudMergeNTpcboxes(this.Ptr, box_count));
        }

        public TPCBox?[] MergeQueryTpcboxes(TPCBox query)
        {
            using var _held = MEOSHold.Of(this, query);

            return MEOSFactory.WrapTPCBoxBlock(Meos.TpointcloudMergeQueryTpcboxes(this.Ptr, query?.Ptr ?? IntPtr.Zero));
        }

        public Temporal? MinusTpcbox(TPCBox bbox, bool border_inc)
        {
            using var _held = MEOSHold.Of(this, bbox);

            return MEOSFactory.WrapTemporal(Meos.TpcpointMinusTpcbox(this.Ptr, bbox?.Ptr ?? IntPtr.Zero, border_inc));
        }

        public Temporal? MinusValue(PCPoint pt)
        {
            using var _held = MEOSHold.Of(this, pt);

            return MEOSFactory.WrapTemporal(Meos.TpcpointMinusValue(this.Ptr, pt?.Ptr ?? IntPtr.Zero));
        }

        public double? Nad(Geometry gs)
        {
            using var _held = MEOSHold.Of(this, gs);

            return Meos.NadTpcpointGeo(this.Ptr, gs?.Ptr ?? IntPtr.Zero) switch { < 0 => (double?) null, var _answered => _answered };
        }

        public double? Nad(TPCBox bbox)
        {
            using var _held = MEOSHold.Of(this, bbox);

            return Meos.NadTpointcloudTpcbox(this.Ptr, bbox?.Ptr ?? IntPtr.Zero) switch { < 0 => (double?) null, var _answered => _answered };
        }

        public double? Nad(TPCPoint temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.NadTpointcloudTpointcloud(this.Ptr, temp2?.Ptr ?? IntPtr.Zero) switch { < 0 => (double?) null, var _answered => _answered };
        }

        public bool Overabove(TPCBox bbox)
        {
            using var _held = MEOSHold.Of(this, bbox);

            return Meos.OveraboveTpointcloudTpcbox(this.Ptr, bbox?.Ptr ?? IntPtr.Zero);
        }

        public bool Overabove(TPCPoint temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.OveraboveTpointcloudTpointcloud(this.Ptr, temp2?.Ptr ?? IntPtr.Zero);
        }

        public bool Overafter(TPCBox bbox)
        {
            using var _held = MEOSHold.Of(this, bbox);

            return Meos.OverafterTpointcloudTpcbox(this.Ptr, bbox?.Ptr ?? IntPtr.Zero);
        }

        public bool Overafter(TPCPoint temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.OverafterTpointcloudTpointcloud(this.Ptr, temp2?.Ptr ?? IntPtr.Zero);
        }

        public bool Overback(TPCBox bbox)
        {
            using var _held = MEOSHold.Of(this, bbox);

            return Meos.OverbackTpointcloudTpcbox(this.Ptr, bbox?.Ptr ?? IntPtr.Zero);
        }

        public bool Overback(TPCPoint temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.OverbackTpointcloudTpointcloud(this.Ptr, temp2?.Ptr ?? IntPtr.Zero);
        }

        public bool Overbefore(TPCBox bbox)
        {
            using var _held = MEOSHold.Of(this, bbox);

            return Meos.OverbeforeTpointcloudTpcbox(this.Ptr, bbox?.Ptr ?? IntPtr.Zero);
        }

        public bool Overbefore(TPCPoint temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.OverbeforeTpointcloudTpointcloud(this.Ptr, temp2?.Ptr ?? IntPtr.Zero);
        }

        public bool Overbelow(TPCBox bbox)
        {
            using var _held = MEOSHold.Of(this, bbox);

            return Meos.OverbelowTpointcloudTpcbox(this.Ptr, bbox?.Ptr ?? IntPtr.Zero);
        }

        public bool Overbelow(TPCPoint temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.OverbelowTpointcloudTpointcloud(this.Ptr, temp2?.Ptr ?? IntPtr.Zero);
        }

        public bool Overfront(TPCBox bbox)
        {
            using var _held = MEOSHold.Of(this, bbox);

            return Meos.OverfrontTpointcloudTpcbox(this.Ptr, bbox?.Ptr ?? IntPtr.Zero);
        }

        public bool Overfront(TPCPoint temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.OverfrontTpointcloudTpointcloud(this.Ptr, temp2?.Ptr ?? IntPtr.Zero);
        }

        public bool Overlaps(TPCBox bbox)
        {
            using var _held = MEOSHold.Of(this, bbox);

            return Meos.OverlapsTpointcloudTpcbox(this.Ptr, bbox?.Ptr ?? IntPtr.Zero);
        }

        public bool Overlaps(TPCPoint temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.OverlapsTpointcloudTpointcloud(this.Ptr, temp2?.Ptr ?? IntPtr.Zero);
        }

        public bool Overleft(TPCBox bbox)
        {
            using var _held = MEOSHold.Of(this, bbox);

            return Meos.OverleftTpointcloudTpcbox(this.Ptr, bbox?.Ptr ?? IntPtr.Zero);
        }

        public bool Overleft(TPCPoint temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.OverleftTpointcloudTpointcloud(this.Ptr, temp2?.Ptr ?? IntPtr.Zero);
        }

        public bool Overright(TPCBox bbox)
        {
            using var _held = MEOSHold.Of(this, bbox);

            return Meos.OverrightTpointcloudTpcbox(this.Ptr, bbox?.Ptr ?? IntPtr.Zero);
        }

        public bool Overright(TPCPoint temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.OverrightTpointcloudTpointcloud(this.Ptr, temp2?.Ptr ?? IntPtr.Zero);
        }

        public uint Pcid()
        {
            using var _held = MEOSHold.Of(this);

            return Meos.TpcpointPcid(this.Ptr);
        }

        public bool Right(TPCBox bbox)
        {
            using var _held = MEOSHold.Of(this, bbox);

            return Meos.RightTpointcloudTpcbox(this.Ptr, bbox?.Ptr ?? IntPtr.Zero);
        }

        public bool Right(TPCPoint temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.RightTpointcloudTpointcloud(this.Ptr, temp2?.Ptr ?? IntPtr.Zero);
        }

        public bool Same(TPCBox bbox)
        {
            using var _held = MEOSHold.Of(this, bbox);

            return Meos.SameTpointcloudTpcbox(this.Ptr, bbox?.Ptr ?? IntPtr.Zero);
        }

        public bool Same(TPCPoint temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return Meos.SameTpointcloudTpointcloud(this.Ptr, temp2?.Ptr ?? IntPtr.Zero);
        }

        public TPCBox?[] SplitEachNTpcboxes(int elem_count)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTPCBoxBlock(Meos.TpointcloudSplitEachNTpcboxes(this.Ptr, elem_count));
        }

        public TPCBox?[] SplitNTpcboxes(int box_count)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTPCBoxBlock(Meos.TpointcloudSplitNTpcboxes(this.Ptr, box_count));
        }

        public PCPoint? StartValue()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapPCPoint(Meos.TpcpointStartValue(this.Ptr));
        }

        public Temporal? TEqual(PCPoint pt)
        {
            using var _held = MEOSHold.Of(this, pt);

            return MEOSFactory.WrapTemporal(Meos.TeqTpcpointPcpoint(this.Ptr, pt?.Ptr ?? IntPtr.Zero));
        }

        public Temporal? TEqual(TPCPoint temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return MEOSFactory.WrapTemporal(Meos.TeqTemporalTemporal(this.Ptr, temp2?.Ptr ?? IntPtr.Zero));
        }

        public Temporal? TNotEqual(PCPoint pt)
        {
            using var _held = MEOSHold.Of(this, pt);

            return MEOSFactory.WrapTemporal(Meos.TneTpcpointPcpoint(this.Ptr, pt?.Ptr ?? IntPtr.Zero));
        }

        public Temporal? TNotEqual(TPCPoint temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return MEOSFactory.WrapTemporal(Meos.TneTemporalTemporal(this.Ptr, temp2?.Ptr ?? IntPtr.Zero));
        }

        public Temporal? TemporalEqual(PCPoint pt)
        {
            using var _held = MEOSHold.Of(this, pt);

            return MEOSFactory.WrapTemporal(Meos.TeqTpcpointPcpoint(this.Ptr, pt?.Ptr ?? IntPtr.Zero));
        }

        public Temporal? TemporalEqual(TPCPoint temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return MEOSFactory.WrapTemporal(Meos.TeqTemporalTemporal(this.Ptr, temp2?.Ptr ?? IntPtr.Zero));
        }

        public Temporal? TemporalNotEqual(PCPoint pt)
        {
            using var _held = MEOSHold.Of(this, pt);

            return MEOSFactory.WrapTemporal(Meos.TneTpcpointPcpoint(this.Ptr, pt?.Ptr ?? IntPtr.Zero));
        }

        public Temporal? TemporalNotEqual(TPCPoint temp2)
        {
            using var _held = MEOSHold.Of(this, temp2);

            return MEOSFactory.WrapTemporal(Meos.TneTemporalTemporal(this.Ptr, temp2?.Ptr ?? IntPtr.Zero));
        }

        public List<TimeTPCPoint> TimeSplit(Interval duration, DateTime torigin, bool border_inc, Text zone)
        {
            using var _held = MEOSHold.Of(this, zone);

            IntPtr _duration = Marshal.AllocHGlobal(Marshal.SizeOf<Interval>());
            try
            {
                Marshal.StructureToPtr(duration, _duration, false);
                var _answered = Meos.TemporalTimeSplit(this.Ptr, _duration, MEOSConvert.ToTimestampTz(torigin), border_inc, zone?.Ptr ?? IntPtr.Zero);

                var _p0 = MEOSFactory.WrapTemporalArray(_answered.Item1);
                var _p1 = MEOSConvert.ToDateTimeArray(_answered.Item2);
                var _rows = new List<TimeTPCPoint>(_p1.Length);
                for (int _i = 0; _i < _p1.Length; _i++)
                {
                    _rows.Add(new TimeTPCPoint(_p1[_i], (TPCPoint?) _p0[_i]));
                }

                return _rows;
            }
            finally
            {
                Marshal.FreeHGlobal(_duration);
            }
        }

        public Temporal? ToTgeogpoint()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.TpcpointToTgeogpoint(this.Ptr));
        }

        public Temporal? ToTgeompoint()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.TpcpointToTgeompoint(this.Ptr));
        }

        public TPCBox?[] Tpcboxes()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTPCBoxBlock(Meos.TpointcloudTpcboxes(this.Ptr));
        }

        public Temporal? Transform(uint pcid)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTemporal(Meos.TpointcloudTransform(this.Ptr, pcid));
        }

        public List<PCPointTsTzSpanSet> Unnest()
        {
            using var _held = MEOSHold.Of(this);

            var _answered = Meos.TpcpointUnnest(this.Ptr);

            var _p0 = MEOSFactory.WrapSpanSetArray(_answered.Item1);
            var _p1 = MEOSFactory.WrapPCPointArray(_answered.Item2);
            var _rows = new List<PCPointTsTzSpanSet>(_p1.Length);
            for (int _i = 0; _i < _p1.Length; _i++)
            {
                _rows.Add(new PCPointTsTzSpanSet(_p1[_i], (TsTzSpanSet?) _p0[_i]));
            }

            return _rows;
        }

        public PCPoint? Value()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapPCPoint(Meos.TpcpointValue(this.Ptr));
        }

        public PCPoint? ValueAtTimestamp(DateTime t, bool strict)
        {
            using var _held = MEOSHold.Of(this);

            IntPtr _value = Marshal.AllocHGlobal(8);
            try
            {
                if (!Meos.TpcpointValueAtTimestamptz(this.Ptr, MEOSConvert.ToTimestampTz(t), strict, _value))
                {
                    return null;
                }

                return MEOSFactory.WrapPCPoint(Marshal.ReadIntPtr(_value));
            }
            finally
            {
                Marshal.FreeHGlobal(_value);
            }
        }

        public PCPoint? ValueN(int n)
        {
            using var _held = MEOSHold.Of(this);

            IntPtr _result = Marshal.AllocHGlobal(8);
            try
            {
                if (!Meos.TpcpointValueN(this.Ptr, n, _result))
                {
                    return null;
                }

                return MEOSFactory.WrapPCPoint(Marshal.ReadIntPtr(_result));
            }
            finally
            {
                Marshal.FreeHGlobal(_result);
            }
        }

        public PCPoint?[] Values()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapPCPointArray(Meos.TpcpointValues(this.Ptr));
        }

        public static Temporal? AppendInstantAgg(TPCPoint[] values, string interp, double maxdist, Interval maxt)
        {
            using var _held = MEOSHold.Of([.. values]);

            IntPtr _maxt = Marshal.AllocHGlobal(Marshal.SizeOf<Interval>());
            try
            {
                Marshal.StructureToPtr(maxt, _maxt, false);
                IntPtr _state = IntPtr.Zero;
                foreach (var _v in values)
                {
                    if (_v is null)
                    {
                        continue;
                    }

                    _state = Meos.TemporalAppTinstTransfn(_state, _v?.Ptr ?? IntPtr.Zero, Meos.InterptypeFromString(interp), maxdist, _maxt);
                }

                return MEOSFactory.WrapTemporal(Meos.TemporalAppendFinalfn(_state));
            }
            finally
            {
                Marshal.FreeHGlobal(_maxt);
            }
        }

        public static Temporal? AppendSequenceAgg(TPCPoint[] values)
        {
            using var _held = MEOSHold.Of([.. values]);

            IntPtr _state = IntPtr.Zero;
            foreach (var _v in values)
            {
                if (_v is null)
                {
                    continue;
                }

                _state = Meos.TemporalAppTseqTransfn(_state, _v?.Ptr ?? IntPtr.Zero);
            }

            return MEOSFactory.WrapTemporal(Meos.TemporalAppendFinalfn(_state));
        }

        public static TPCBox? Extent(TPCPoint[] values)
        {
            using var _held = MEOSHold.Of([.. values]);

            IntPtr _state = IntPtr.Zero;
            foreach (var _v in values)
            {
                if (_v is null)
                {
                    continue;
                }

                _state = Meos.TpcExtentTransfn(_state, _v?.Ptr ?? IntPtr.Zero);
            }

            return MEOSFactory.WrapTPCBox(_state);
        }

        public static TPCPoint? FromBaseTemp(PCPoint pt, Temporal temp)
        {
            using var _held = MEOSHold.Of(pt, temp);

            return (TPCPoint?) MEOSFactory.WrapTemporal(Meos.TpcpointFromBaseTemp(pt?.Ptr ?? IntPtr.Zero, temp?.Ptr ?? IntPtr.Zero));
        }

        public static Temporal? FromEWKB(byte[] wkb)
            => Temporal.FromBinary(wkb);

        public static TPCPoint? FromEWKT(string str)
            => TPCPoint.FromText(str);

        public static Temporal? FromHexEWKB(string hexwkb)
            => Temporal.FromHexWKB(hexwkb);

        public static TPCPoint? FromMFJSON(string mfjson)
            => (TPCPoint?) MEOSFactory.WrapTemporal(Meos.TpcpointFromMfjson(mfjson));

        public static TPCPoint? FromText(string str)
            => (TPCPoint?) MEOSFactory.WrapTemporal(Meos.TpcpointIn(str));

        public static Temporal? MergeAgg(TPCPoint[] values)
        {
            using var _held = MEOSHold.Of([.. values]);

            IntPtr _state = IntPtr.Zero;
            foreach (var _v in values)
            {
                if (_v is null)
                {
                    continue;
                }

                _state = Meos.TemporalMergeTransfn(_state, _v?.Ptr ?? IntPtr.Zero);
            }

            return MEOSFactory.WrapTemporal(Meos.TemporalTaggFinalfn(_state));
        }

        public static Temporal? TCount(TPCPoint[] values)
        {
            using var _held = MEOSHold.Of([.. values]);

            IntPtr _state = IntPtr.Zero;
            foreach (var _v in values)
            {
                if (_v is null)
                {
                    continue;
                }

                _state = Meos.TemporalTcountTransfn(_state, _v?.Ptr ?? IntPtr.Zero);
            }

            return MEOSFactory.WrapTemporal(Meos.TemporalTaggFinalfn(_state));
        }

        public static TemporalStats? TemporalStats(TPCPoint[] values, int nbins)
        {
            using var _held = MEOSHold.Of([.. values]);

            IntPtr _state = IntPtr.Zero;
            foreach (var _v in values)
            {
                if (_v is null)
                {
                    continue;
                }

                _state = Meos.TemporalStatsTransfn(_state, _v?.Ptr ?? IntPtr.Zero, nbins);
            }

            return MEOSFactory.WrapTemporalStats(Meos.TemporalStatsFinalfn(_state));
        }

        public static NDStats? TspatialStats(TPCPoint[] values, int nbins)
        {
            using var _held = MEOSHold.Of([.. values]);

            IntPtr _state = IntPtr.Zero;
            foreach (var _v in values)
            {
                if (_v is null)
                {
                    continue;
                }

                _state = Meos.TspatialStatsTransfn(_state, _v?.Ptr ?? IntPtr.Zero, nbins);
            }

            return MEOSFactory.WrapNDStats(Meos.TspatialStatsFinalfn(_state));
        }

        public static Temporal? WCount(TPCPoint[] values, Interval interv)
        {
            using var _held = MEOSHold.Of([.. values]);

            IntPtr _interv = Marshal.AllocHGlobal(Marshal.SizeOf<Interval>());
            try
            {
                Marshal.StructureToPtr(interv, _interv, false);
                IntPtr _state = IntPtr.Zero;
                foreach (var _v in values)
                {
                    if (_v is null)
                    {
                        continue;
                    }

                    _state = Meos.TemporalWcountTransfn(_state, _v?.Ptr ?? IntPtr.Zero, _interv);
                }

                return MEOSFactory.WrapTemporal(Meos.TemporalTaggFinalfn(_state));
            }
            finally
            {
                Marshal.FreeHGlobal(_interv);
            }
        }

    }
}
