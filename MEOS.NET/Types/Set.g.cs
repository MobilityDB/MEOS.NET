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
    /// <summary>Unordered set of base values.</summary>
    [System.CodeDom.Compiler.GeneratedCode("MEOS.NET.ObjectGen", "0.1.0")]
    public class Set : Collection
    {
        /// <summary>The value at <paramref name="ptr"/>, owned by
        /// <paramref name="owner"/>, or by a new owner releasing it with
        /// <c>meos_free</c> where none is given.</summary>
        internal Set(IntPtr ptr, MEOSHandle? owner = null)
            : base(ptr, owner ?? new MEOSHandle(ptr, static p => Meos.MeosFree(p))) { }

        public byte[]? AsBinary(byte variant)
        {
            using var _held = MEOSHold.Of(this);

            IntPtr _size_out = Marshal.AllocHGlobal(sizeof(long));
            try
            {
                IntPtr _bytes = Meos.SetAsWkb(this.Ptr, variant, _size_out);
                if (_bytes == IntPtr.Zero)
                {
                    return null;
                }

                try
                {
                    byte[] _wkb = new byte[Marshal.ReadInt64(_size_out)];
                    Marshal.Copy(_bytes, _wkb, 0, _wkb.Length);
                    return _wkb;
                }
                finally
                {
                    MEOSHandle.FreeWithMeos(_bytes);
                }
            }
            finally
            {
                Marshal.FreeHGlobal(_size_out);
            }
        }

        public string AsHexWKB(byte variant)
        {
            using var _held = MEOSHold.Of(this);

            return Meos.SetAsHexwkb(this.Ptr, variant);
        }

        public string AsText(int maxdd)
        {
            using var _held = MEOSHold.Of(this);

            return Meos.SetOut(this.Ptr, maxdd);
        }

        public int Cmp(Set s2)
        {
            using var _held = MEOSHold.Of(this, s2);

            return Meos.SetCmp(this.Ptr, s2?.Ptr ?? IntPtr.Zero);
        }

        public bool Contained(Set s2)
        {
            using var _held = MEOSHold.Of(this, s2);

            return Meos.ContainedSetSet(this.Ptr, s2?.Ptr ?? IntPtr.Zero);
        }

        public bool Contains(Set s2)
        {
            using var _held = MEOSHold.Of(this, s2);

            return Meos.ContainsSetSet(this.Ptr, s2?.Ptr ?? IntPtr.Zero);
        }

        public Set? Copy()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapSet(Meos.SetCopy(this.Ptr));
        }

        public bool Eq(Set s2)
        {
            using var _held = MEOSHold.Of(this, s2);

            return Meos.SetEq(this.Ptr, s2?.Ptr ?? IntPtr.Zero);
        }

        public bool Ge(Set s2)
        {
            using var _held = MEOSHold.Of(this, s2);

            return Meos.SetGe(this.Ptr, s2?.Ptr ?? IntPtr.Zero);
        }

        public bool Gt(Set s2)
        {
            using var _held = MEOSHold.Of(this, s2);

            return Meos.SetGt(this.Ptr, s2?.Ptr ?? IntPtr.Zero);
        }

        public uint Hash()
        {
            using var _held = MEOSHold.Of(this);

            return Meos.SetHash(this.Ptr);
        }

        public ulong HashExtended(ulong seed)
        {
            using var _held = MEOSHold.Of(this);

            return Meos.SetHashExtended(this.Ptr, seed);
        }

        public Set? Intersection(Set s2)
        {
            using var _held = MEOSHold.Of(this, s2);

            return MEOSFactory.WrapSet(Meos.IntersectionSetSet(this.Ptr, s2?.Ptr ?? IntPtr.Zero));
        }

        public SpanSet? Intersection(Span s)
        {
            using var _held = MEOSHold.Of(this, s);

            return MEOSFactory.WrapSpanSet(Meos.IntersectionSetSpan(this.Ptr, s?.Ptr ?? IntPtr.Zero));
        }

        public SpanSet? Intersection(SpanSet ss)
        {
            using var _held = MEOSHold.Of(this, ss);

            return MEOSFactory.WrapSpanSet(Meos.IntersectionSetSpanset(this.Ptr, ss?.Ptr ?? IntPtr.Zero));
        }

        public bool Le(Set s2)
        {
            using var _held = MEOSHold.Of(this, s2);

            return Meos.SetLe(this.Ptr, s2?.Ptr ?? IntPtr.Zero);
        }

        public bool Left(Set s2)
        {
            using var _held = MEOSHold.Of(this, s2);

            return Meos.LeftSetSet(this.Ptr, s2?.Ptr ?? IntPtr.Zero);
        }

        public bool Lt(Set s2)
        {
            using var _held = MEOSHold.Of(this, s2);

            return Meos.SetLt(this.Ptr, s2?.Ptr ?? IntPtr.Zero);
        }

        public int MemSize()
        {
            using var _held = MEOSHold.Of(this);

            return Meos.SetMemSize(this.Ptr);
        }

        public Span?[] MergeEachNSpans(int elems_per_span)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapSpanBlock(Meos.SetMergeEachNSpans(this.Ptr, elems_per_span));
        }

        public Span?[] MergeNSpans(int span_count)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapSpanBlock(Meos.SetMergeNSpans(this.Ptr, span_count));
        }

        public Span?[] MergeQuerySpans(Span query)
        {
            using var _held = MEOSHold.Of(this, query);

            return MEOSFactory.WrapSpanBlock(Meos.SetMergeQuerySpans(this.Ptr, query?.Ptr ?? IntPtr.Zero));
        }

        public Set? Minus(Set s2)
        {
            using var _held = MEOSHold.Of(this, s2);

            return MEOSFactory.WrapSet(Meos.MinusSetSet(this.Ptr, s2?.Ptr ?? IntPtr.Zero));
        }

        public SpanSet? Minus(Span s)
        {
            using var _held = MEOSHold.Of(this, s);

            return MEOSFactory.WrapSpanSet(Meos.MinusSetSpan(this.Ptr, s?.Ptr ?? IntPtr.Zero));
        }

        public SpanSet? Minus(SpanSet ss)
        {
            using var _held = MEOSHold.Of(this, ss);

            return MEOSFactory.WrapSpanSet(Meos.MinusSetSpanset(this.Ptr, ss?.Ptr ?? IntPtr.Zero));
        }

        public bool Ne(Set s2)
        {
            using var _held = MEOSHold.Of(this, s2);

            return Meos.SetNe(this.Ptr, s2?.Ptr ?? IntPtr.Zero);
        }

        public int NumValues()
        {
            using var _held = MEOSHold.Of(this);

            return Meos.SetNumValues(this.Ptr);
        }

        public bool Overlaps(Set s2)
        {
            using var _held = MEOSHold.Of(this, s2);

            return Meos.OverlapsSetSet(this.Ptr, s2?.Ptr ?? IntPtr.Zero);
        }

        public bool Overleft(Set s2)
        {
            using var _held = MEOSHold.Of(this, s2);

            return Meos.OverleftSetSet(this.Ptr, s2?.Ptr ?? IntPtr.Zero);
        }

        public bool Overright(Set s2)
        {
            using var _held = MEOSHold.Of(this, s2);

            return Meos.OverrightSetSet(this.Ptr, s2?.Ptr ?? IntPtr.Zero);
        }

        public bool Right(Set s2)
        {
            using var _held = MEOSHold.Of(this, s2);

            return Meos.RightSetSet(this.Ptr, s2?.Ptr ?? IntPtr.Zero);
        }

        public Set? Round(int maxdd)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapSet(Meos.SetRound(this.Ptr, maxdd));
        }

        public byte[]? Sortkey()
        {
            using var _held = MEOSHold.Of(this);

            IntPtr _size = Marshal.AllocHGlobal(sizeof(long));
            try
            {
                IntPtr _bytes = Meos.SetSortkey(this.Ptr, _size);
                if (_bytes == IntPtr.Zero)
                {
                    return null;
                }

                try
                {
                    byte[] _wkb = new byte[Marshal.ReadInt64(_size)];
                    Marshal.Copy(_bytes, _wkb, 0, _wkb.Length);
                    return _wkb;
                }
                finally
                {
                    MEOSHandle.FreeWithMeos(_bytes);
                }
            }
            finally
            {
                Marshal.FreeHGlobal(_size);
            }
        }

        public Span?[] Spans()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapSpanBlock(Meos.SetSpans(this.Ptr));
        }

        public Span?[] SplitEachNSpans(int elems_per_span)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapSpanBlock(Meos.SetSplitEachNSpans(this.Ptr, elems_per_span));
        }

        public Span?[] SplitNSpans(int span_count)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapSpanBlock(Meos.SetSplitNSpans(this.Ptr, span_count));
        }

        public Span? ToSpan()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapSpan(Meos.SetToSpan(this.Ptr));
        }

        public SpanSet? ToSpanset()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapSpanSet(Meos.SetToSpanset(this.Ptr));
        }

        public TBox? ToTbox()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTBox(Meos.SetToTbox(this.Ptr));
        }

        public Set? Union(Set s2)
        {
            using var _held = MEOSHold.Of(this, s2);

            return MEOSFactory.WrapSet(Meos.UnionSetSet(this.Ptr, s2?.Ptr ?? IntPtr.Zero));
        }

        public SpanSet? Union(Span s)
        {
            using var _held = MEOSHold.Of(this, s);

            return MEOSFactory.WrapSpanSet(Meos.UnionSetSpan(this.Ptr, s?.Ptr ?? IntPtr.Zero));
        }

        public SpanSet? Union(SpanSet ss)
        {
            using var _held = MEOSHold.Of(this, ss);

            return MEOSFactory.WrapSpanSet(Meos.UnionSetSpanset(this.Ptr, ss?.Ptr ?? IntPtr.Zero));
        }

        public static Span? Extent(Set[] values)
        {
            using var _held = MEOSHold.Of([.. values]);

            IntPtr _state = IntPtr.Zero;
            foreach (var _v in values)
            {
                if (_v is null)
                {
                    continue;
                }

                _state = Meos.SetExtentTransfn(_state, _v?.Ptr ?? IntPtr.Zero);
            }

            return MEOSFactory.WrapSpan(_state);
        }

        public static Set? FromBinary(byte[] wkb)
        {
            GCHandle _wkb = GCHandle.Alloc(wkb, GCHandleType.Pinned);
            try
            {
                return MEOSFactory.WrapSet(Meos.SetFromWkb(_wkb.AddrOfPinnedObject(), (ulong) wkb.Length));
            }
            finally
            {
                _wkb.Free();
            }
        }

        public static Set? FromHexWKB(string hexwkb)
            => MEOSFactory.WrapSet(Meos.SetFromHexwkb(hexwkb));

        public static Set? SetUnionAgg(Set[] values)
        {
            using var _held = MEOSHold.Of([.. values]);

            IntPtr _state = IntPtr.Zero;
            foreach (var _v in values)
            {
                if (_v is null)
                {
                    continue;
                }

                _state = Meos.SetUnionTransfn(_state, _v?.Ptr ?? IntPtr.Zero);
            }

            return MEOSFactory.WrapSet(Meos.SetUnionFinalfn(_state));
        }

        public static Temporal? TCount(Set[] values)
        {
            using var _held = MEOSHold.Of([.. values]);

            IntPtr _state = IntPtr.Zero;
            foreach (var _v in values)
            {
                if (_v is null)
                {
                    continue;
                }

                _state = Meos.TstzsetTcountTransfn(_state, _v?.Ptr ?? IntPtr.Zero);
            }

            return MEOSFactory.WrapTemporal(Meos.TemporalTaggFinalfn(_state));
        }

    }
}
