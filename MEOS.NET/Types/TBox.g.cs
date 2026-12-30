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
    /// <summary>Numeric x time box (bbox of TNumber).</summary>
    [System.CodeDom.Compiler.GeneratedCode("MEOS.NET.ObjectGen", "0.1.0")]
    public class TBox : Box
    {
        /// <summary>The value at <paramref name="ptr"/>, owned by
        /// <paramref name="owner"/>, or by a new owner releasing it with
        /// <c>meos_free</c> where none is given.</summary>
        internal TBox(IntPtr ptr, MEOSHandle? owner = null)
            : base(ptr, owner ?? new MEOSHandle(ptr, static p => Meos.MeosFree(p))) { }

        /// <summary>The text MEOS writes this value as.</summary>
        public override string ToString()
            => this.AsText(15);

        public int? AOverlaps(TNumber temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AlwaysOverlapsTboxTnumber(this.Ptr, temp?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? AOverlaps(TBigInt temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AlwaysOverlapsTboxTnumber(this.Ptr, temp?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? AOverlaps(TFloat temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AlwaysOverlapsTboxTnumber(this.Ptr, temp?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? AOverlaps(TInt temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AlwaysOverlapsTboxTnumber(this.Ptr, temp?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public bool Adjacent(TBox box2)
        {
            using var _held = MEOSHold.Of(this, box2);

            return Meos.AdjacentTboxTbox(this.Ptr, box2?.Ptr ?? IntPtr.Zero);
        }

        public bool Adjacent(Span s)
        {
            using var _held = MEOSHold.Of(this, s);

            return Meos.AdjacentTboxNumspan(this.Ptr, s?.Ptr ?? IntPtr.Zero);
        }

        public bool Adjacent(TsTzSpan s)
        {
            using var _held = MEOSHold.Of(this, s);

            return Meos.AdjacentTboxTstzspan(this.Ptr, s?.Ptr ?? IntPtr.Zero);
        }

        public bool Adjacent(TsTzSpanSet ss)
        {
            using var _held = MEOSHold.Of(this, ss);

            return Meos.AdjacentTboxTstzspanset(this.Ptr, ss?.Ptr ?? IntPtr.Zero);
        }

        public bool Adjacent(TNumber temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AdjacentTboxTnumber(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Adjacent(BigIntSpan s)
        {
            using var _held = MEOSHold.Of(this, s);

            return Meos.AdjacentTboxNumspan(this.Ptr, s?.Ptr ?? IntPtr.Zero);
        }

        public bool Adjacent(FloatSpan s)
        {
            using var _held = MEOSHold.Of(this, s);

            return Meos.AdjacentTboxNumspan(this.Ptr, s?.Ptr ?? IntPtr.Zero);
        }

        public bool Adjacent(IntSpan s)
        {
            using var _held = MEOSHold.Of(this, s);

            return Meos.AdjacentTboxNumspan(this.Ptr, s?.Ptr ?? IntPtr.Zero);
        }

        public bool Adjacent(TBigInt temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AdjacentTboxTnumber(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Adjacent(TFloat temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AdjacentTboxTnumber(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Adjacent(TInt temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AdjacentTboxTnumber(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool After(TBox box2)
        {
            using var _held = MEOSHold.Of(this, box2);

            return Meos.AfterTboxTbox(this.Ptr, box2?.Ptr ?? IntPtr.Zero);
        }

        public bool After(TsTzSpan s)
        {
            using var _held = MEOSHold.Of(this, s);

            return Meos.AfterTboxTstzspan(this.Ptr, s?.Ptr ?? IntPtr.Zero);
        }

        public bool After(TsTzSpanSet ss)
        {
            using var _held = MEOSHold.Of(this, ss);

            return Meos.AfterTboxTstzspanset(this.Ptr, ss?.Ptr ?? IntPtr.Zero);
        }

        public bool After(TNumber temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AfterTboxTnumber(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool After(TBigInt temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AfterTboxTnumber(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool After(TFloat temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AfterTboxTnumber(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool After(TInt temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AfterTboxTnumber(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public int? AlwaysOverlaps(TNumber temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AlwaysOverlapsTboxTnumber(this.Ptr, temp?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? AlwaysOverlaps(TBigInt temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AlwaysOverlapsTboxTnumber(this.Ptr, temp?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? AlwaysOverlaps(TFloat temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AlwaysOverlapsTboxTnumber(this.Ptr, temp?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? AlwaysOverlaps(TInt temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AlwaysOverlapsTboxTnumber(this.Ptr, temp?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public byte[]? AsBinary(byte variant)
        {
            using var _held = MEOSHold.Of(this);

            IntPtr _size_out = Marshal.AllocHGlobal(sizeof(long));
            try
            {
                IntPtr _bytes = Meos.TboxAsWkb(this.Ptr, variant, _size_out);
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

            return Meos.TboxAsHexwkb(this.Ptr, variant);
        }

        public string AsText(int maxdd)
        {
            using var _held = MEOSHold.Of(this);

            return Meos.TboxOut(this.Ptr, maxdd);
        }

        public bool Before(TBox box2)
        {
            using var _held = MEOSHold.Of(this, box2);

            return Meos.BeforeTboxTbox(this.Ptr, box2?.Ptr ?? IntPtr.Zero);
        }

        public bool Before(TsTzSpan s)
        {
            using var _held = MEOSHold.Of(this, s);

            return Meos.BeforeTboxTstzspan(this.Ptr, s?.Ptr ?? IntPtr.Zero);
        }

        public bool Before(TsTzSpanSet ss)
        {
            using var _held = MEOSHold.Of(this, ss);

            return Meos.BeforeTboxTstzspanset(this.Ptr, ss?.Ptr ?? IntPtr.Zero);
        }

        public bool Before(TNumber temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.BeforeTboxTnumber(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Before(TBigInt temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.BeforeTboxTnumber(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Before(TFloat temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.BeforeTboxTnumber(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Before(TInt temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.BeforeTboxTnumber(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public int Cmp(TBox box2)
        {
            using var _held = MEOSHold.Of(this, box2);

            return Meos.TboxCmp(this.Ptr, box2?.Ptr ?? IntPtr.Zero);
        }

        public bool Contained(TBox box2)
        {
            using var _held = MEOSHold.Of(this, box2);

            return Meos.ContainedTboxTbox(this.Ptr, box2?.Ptr ?? IntPtr.Zero);
        }

        public bool Contained(Span s)
        {
            using var _held = MEOSHold.Of(this, s);

            return Meos.ContainedTboxNumspan(this.Ptr, s?.Ptr ?? IntPtr.Zero);
        }

        public bool Contained(TsTzSpan s)
        {
            using var _held = MEOSHold.Of(this, s);

            return Meos.ContainedTboxTstzspan(this.Ptr, s?.Ptr ?? IntPtr.Zero);
        }

        public bool Contained(TsTzSpanSet ss)
        {
            using var _held = MEOSHold.Of(this, ss);

            return Meos.ContainedTboxTstzspanset(this.Ptr, ss?.Ptr ?? IntPtr.Zero);
        }

        public bool Contained(TNumber temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.ContainedTboxTnumber(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Contained(BigIntSpan s)
        {
            using var _held = MEOSHold.Of(this, s);

            return Meos.ContainedTboxNumspan(this.Ptr, s?.Ptr ?? IntPtr.Zero);
        }

        public bool Contained(FloatSpan s)
        {
            using var _held = MEOSHold.Of(this, s);

            return Meos.ContainedTboxNumspan(this.Ptr, s?.Ptr ?? IntPtr.Zero);
        }

        public bool Contained(IntSpan s)
        {
            using var _held = MEOSHold.Of(this, s);

            return Meos.ContainedTboxNumspan(this.Ptr, s?.Ptr ?? IntPtr.Zero);
        }

        public bool Contained(TBigInt temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.ContainedTboxTnumber(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Contained(TFloat temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.ContainedTboxTnumber(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Contained(TInt temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.ContainedTboxTnumber(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Contains(TBox box2)
        {
            using var _held = MEOSHold.Of(this, box2);

            return Meos.ContainsTboxTbox(this.Ptr, box2?.Ptr ?? IntPtr.Zero);
        }

        public bool Contains(Span s)
        {
            using var _held = MEOSHold.Of(this, s);

            return Meos.ContainsTboxNumspan(this.Ptr, s?.Ptr ?? IntPtr.Zero);
        }

        public bool Contains(TsTzSpan s)
        {
            using var _held = MEOSHold.Of(this, s);

            return Meos.ContainsTboxTstzspan(this.Ptr, s?.Ptr ?? IntPtr.Zero);
        }

        public bool Contains(TsTzSpanSet ss)
        {
            using var _held = MEOSHold.Of(this, ss);

            return Meos.ContainsTboxTstzspanset(this.Ptr, ss?.Ptr ?? IntPtr.Zero);
        }

        public bool Contains(TNumber temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.ContainsTboxTnumber(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Contains(BigIntSpan s)
        {
            using var _held = MEOSHold.Of(this, s);

            return Meos.ContainsTboxNumspan(this.Ptr, s?.Ptr ?? IntPtr.Zero);
        }

        public bool Contains(FloatSpan s)
        {
            using var _held = MEOSHold.Of(this, s);

            return Meos.ContainsTboxNumspan(this.Ptr, s?.Ptr ?? IntPtr.Zero);
        }

        public bool Contains(IntSpan s)
        {
            using var _held = MEOSHold.Of(this, s);

            return Meos.ContainsTboxNumspan(this.Ptr, s?.Ptr ?? IntPtr.Zero);
        }

        public bool Contains(TBigInt temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.ContainsTboxTnumber(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Contains(TFloat temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.ContainsTboxTnumber(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Contains(TInt temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.ContainsTboxTnumber(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public TBox? Copy()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTBox(Meos.TboxCopy(this.Ptr));
        }

        public int? EOverlaps(TNumber temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.EverOverlapsTboxTnumber(this.Ptr, temp?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? EOverlaps(TBigInt temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.EverOverlapsTboxTnumber(this.Ptr, temp?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? EOverlaps(TFloat temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.EverOverlapsTboxTnumber(this.Ptr, temp?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? EOverlaps(TInt temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.EverOverlapsTboxTnumber(this.Ptr, temp?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public bool Eq(TBox box2)
        {
            using var _held = MEOSHold.Of(this, box2);

            return Meos.TboxEq(this.Ptr, box2?.Ptr ?? IntPtr.Zero);
        }

        public int? EverOverlaps(TNumber temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.EverOverlapsTboxTnumber(this.Ptr, temp?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? EverOverlaps(TBigInt temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.EverOverlapsTboxTnumber(this.Ptr, temp?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? EverOverlaps(TFloat temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.EverOverlapsTboxTnumber(this.Ptr, temp?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? EverOverlaps(TInt temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.EverOverlapsTboxTnumber(this.Ptr, temp?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public TBox? ExpandBigint(long i)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTBox(Meos.TbigintboxExpand(this.Ptr, i));
        }

        public TBox? ExpandFloat(double d)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTBox(Meos.TfloatboxExpand(this.Ptr, d));
        }

        public TBox? ExpandInt(int i)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTBox(Meos.TintboxExpand(this.Ptr, i));
        }

        public TBox? ExpandTime(Interval interv)
        {
            using var _held = MEOSHold.Of(this);

            IntPtr _interv = Marshal.AllocHGlobal(Marshal.SizeOf<Interval>());
            try
            {
                Marshal.StructureToPtr(interv, _interv, false);
                return MEOSFactory.WrapTBox(Meos.TboxExpandTime(this.Ptr, _interv));
            }
            finally
            {
                Marshal.FreeHGlobal(_interv);
            }
        }

        public bool Ge(TBox box2)
        {
            using var _held = MEOSHold.Of(this, box2);

            return Meos.TboxGe(this.Ptr, box2?.Ptr ?? IntPtr.Zero);
        }

        public bool Gt(TBox box2)
        {
            using var _held = MEOSHold.Of(this, box2);

            return Meos.TboxGt(this.Ptr, box2?.Ptr ?? IntPtr.Zero);
        }

        public bool HasT()
        {
            using var _held = MEOSHold.Of(this);

            return Meos.TboxHast(this.Ptr);
        }

        public bool HasX()
        {
            using var _held = MEOSHold.Of(this);

            return Meos.TboxHasx(this.Ptr);
        }

        public uint Hash()
        {
            using var _held = MEOSHold.Of(this);

            return Meos.TboxHash(this.Ptr);
        }

        public ulong HashExtended(ulong seed)
        {
            using var _held = MEOSHold.Of(this);

            return Meos.TboxHashExtended(this.Ptr, seed);
        }

        public TBox? Intersection(TBox box2)
        {
            using var _held = MEOSHold.Of(this, box2);

            return MEOSFactory.WrapTBox(Meos.IntersectionTboxTbox(this.Ptr, box2?.Ptr ?? IntPtr.Zero));
        }

        public bool Le(TBox box2)
        {
            using var _held = MEOSHold.Of(this, box2);

            return Meos.TboxLe(this.Ptr, box2?.Ptr ?? IntPtr.Zero);
        }

        public bool Left(TBox box2)
        {
            using var _held = MEOSHold.Of(this, box2);

            return Meos.LeftTboxTbox(this.Ptr, box2?.Ptr ?? IntPtr.Zero);
        }

        public bool Left(Span s)
        {
            using var _held = MEOSHold.Of(this, s);

            return Meos.LeftTboxNumspan(this.Ptr, s?.Ptr ?? IntPtr.Zero);
        }

        public bool Left(TNumber temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.LeftTboxTnumber(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Left(BigIntSpan s)
        {
            using var _held = MEOSHold.Of(this, s);

            return Meos.LeftTboxNumspan(this.Ptr, s?.Ptr ?? IntPtr.Zero);
        }

        public bool Left(FloatSpan s)
        {
            using var _held = MEOSHold.Of(this, s);

            return Meos.LeftTboxNumspan(this.Ptr, s?.Ptr ?? IntPtr.Zero);
        }

        public bool Left(IntSpan s)
        {
            using var _held = MEOSHold.Of(this, s);

            return Meos.LeftTboxNumspan(this.Ptr, s?.Ptr ?? IntPtr.Zero);
        }

        public bool Left(TBigInt temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.LeftTboxTnumber(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Left(TFloat temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.LeftTboxTnumber(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Left(TInt temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.LeftTboxTnumber(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Lt(TBox box2)
        {
            using var _held = MEOSHold.Of(this, box2);

            return Meos.TboxLt(this.Ptr, box2?.Ptr ?? IntPtr.Zero);
        }

        public double? Nad(TBox box2)
        {
            using var _held = MEOSHold.Of(this, box2);

            return Meos.NadTboxTbox(this.Ptr, box2?.Ptr ?? IntPtr.Zero) switch { < 0 => (double?) null, var _answered => _answered };
        }

        public bool Ne(TBox box2)
        {
            using var _held = MEOSHold.Of(this, box2);

            return Meos.TboxNe(this.Ptr, box2?.Ptr ?? IntPtr.Zero);
        }

        public bool Overafter(TBox box2)
        {
            using var _held = MEOSHold.Of(this, box2);

            return Meos.OverafterTboxTbox(this.Ptr, box2?.Ptr ?? IntPtr.Zero);
        }

        public bool Overafter(TsTzSpan s)
        {
            using var _held = MEOSHold.Of(this, s);

            return Meos.OverafterTboxTstzspan(this.Ptr, s?.Ptr ?? IntPtr.Zero);
        }

        public bool Overafter(TsTzSpanSet ss)
        {
            using var _held = MEOSHold.Of(this, ss);

            return Meos.OverafterTboxTstzspanset(this.Ptr, ss?.Ptr ?? IntPtr.Zero);
        }

        public bool Overafter(TNumber temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.OverafterTboxTnumber(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Overafter(TBigInt temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.OverafterTboxTnumber(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Overafter(TFloat temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.OverafterTboxTnumber(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Overafter(TInt temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.OverafterTboxTnumber(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Overbefore(TBox box2)
        {
            using var _held = MEOSHold.Of(this, box2);

            return Meos.OverbeforeTboxTbox(this.Ptr, box2?.Ptr ?? IntPtr.Zero);
        }

        public bool Overbefore(TsTzSpan s)
        {
            using var _held = MEOSHold.Of(this, s);

            return Meos.OverbeforeTboxTstzspan(this.Ptr, s?.Ptr ?? IntPtr.Zero);
        }

        public bool Overbefore(TsTzSpanSet ss)
        {
            using var _held = MEOSHold.Of(this, ss);

            return Meos.OverbeforeTboxTstzspanset(this.Ptr, ss?.Ptr ?? IntPtr.Zero);
        }

        public bool Overbefore(TNumber temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.OverbeforeTboxTnumber(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Overbefore(TBigInt temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.OverbeforeTboxTnumber(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Overbefore(TFloat temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.OverbeforeTboxTnumber(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Overbefore(TInt temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.OverbeforeTboxTnumber(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Overlaps(TBox box2)
        {
            using var _held = MEOSHold.Of(this, box2);

            return Meos.OverlapsTboxTbox(this.Ptr, box2?.Ptr ?? IntPtr.Zero);
        }

        public bool Overlaps(Span s)
        {
            using var _held = MEOSHold.Of(this, s);

            return Meos.OverlapsTboxNumspan(this.Ptr, s?.Ptr ?? IntPtr.Zero);
        }

        public bool Overlaps(TsTzSpan s)
        {
            using var _held = MEOSHold.Of(this, s);

            return Meos.OverlapsTboxTstzspan(this.Ptr, s?.Ptr ?? IntPtr.Zero);
        }

        public bool Overlaps(TsTzSpanSet ss)
        {
            using var _held = MEOSHold.Of(this, ss);

            return Meos.OverlapsTboxTstzspanset(this.Ptr, ss?.Ptr ?? IntPtr.Zero);
        }

        public bool Overlaps(TNumber temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.OverlapsTboxTnumber(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Overlaps(BigIntSpan s)
        {
            using var _held = MEOSHold.Of(this, s);

            return Meos.OverlapsTboxNumspan(this.Ptr, s?.Ptr ?? IntPtr.Zero);
        }

        public bool Overlaps(FloatSpan s)
        {
            using var _held = MEOSHold.Of(this, s);

            return Meos.OverlapsTboxNumspan(this.Ptr, s?.Ptr ?? IntPtr.Zero);
        }

        public bool Overlaps(IntSpan s)
        {
            using var _held = MEOSHold.Of(this, s);

            return Meos.OverlapsTboxNumspan(this.Ptr, s?.Ptr ?? IntPtr.Zero);
        }

        public bool Overlaps(TBigInt temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.OverlapsTboxTnumber(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Overlaps(TFloat temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.OverlapsTboxTnumber(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Overlaps(TInt temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.OverlapsTboxTnumber(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Overleft(TBox box2)
        {
            using var _held = MEOSHold.Of(this, box2);

            return Meos.OverleftTboxTbox(this.Ptr, box2?.Ptr ?? IntPtr.Zero);
        }

        public bool Overleft(Span s)
        {
            using var _held = MEOSHold.Of(this, s);

            return Meos.OverleftTboxNumspan(this.Ptr, s?.Ptr ?? IntPtr.Zero);
        }

        public bool Overleft(TNumber temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.OverleftTboxTnumber(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Overleft(BigIntSpan s)
        {
            using var _held = MEOSHold.Of(this, s);

            return Meos.OverleftTboxNumspan(this.Ptr, s?.Ptr ?? IntPtr.Zero);
        }

        public bool Overleft(FloatSpan s)
        {
            using var _held = MEOSHold.Of(this, s);

            return Meos.OverleftTboxNumspan(this.Ptr, s?.Ptr ?? IntPtr.Zero);
        }

        public bool Overleft(IntSpan s)
        {
            using var _held = MEOSHold.Of(this, s);

            return Meos.OverleftTboxNumspan(this.Ptr, s?.Ptr ?? IntPtr.Zero);
        }

        public bool Overleft(TBigInt temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.OverleftTboxTnumber(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Overleft(TFloat temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.OverleftTboxTnumber(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Overleft(TInt temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.OverleftTboxTnumber(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Overright(TBox box2)
        {
            using var _held = MEOSHold.Of(this, box2);

            return Meos.OverrightTboxTbox(this.Ptr, box2?.Ptr ?? IntPtr.Zero);
        }

        public bool Overright(Span s)
        {
            using var _held = MEOSHold.Of(this, s);

            return Meos.OverrightTboxNumspan(this.Ptr, s?.Ptr ?? IntPtr.Zero);
        }

        public bool Overright(TNumber temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.OverrightTboxTnumber(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Overright(BigIntSpan s)
        {
            using var _held = MEOSHold.Of(this, s);

            return Meos.OverrightTboxNumspan(this.Ptr, s?.Ptr ?? IntPtr.Zero);
        }

        public bool Overright(FloatSpan s)
        {
            using var _held = MEOSHold.Of(this, s);

            return Meos.OverrightTboxNumspan(this.Ptr, s?.Ptr ?? IntPtr.Zero);
        }

        public bool Overright(IntSpan s)
        {
            using var _held = MEOSHold.Of(this, s);

            return Meos.OverrightTboxNumspan(this.Ptr, s?.Ptr ?? IntPtr.Zero);
        }

        public bool Overright(TBigInt temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.OverrightTboxTnumber(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Overright(TFloat temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.OverrightTboxTnumber(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Overright(TInt temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.OverrightTboxTnumber(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Right(TBox box2)
        {
            using var _held = MEOSHold.Of(this, box2);

            return Meos.RightTboxTbox(this.Ptr, box2?.Ptr ?? IntPtr.Zero);
        }

        public bool Right(Span s)
        {
            using var _held = MEOSHold.Of(this, s);

            return Meos.RightTboxNumspan(this.Ptr, s?.Ptr ?? IntPtr.Zero);
        }

        public bool Right(TNumber temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.RightTboxTnumber(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Right(BigIntSpan s)
        {
            using var _held = MEOSHold.Of(this, s);

            return Meos.RightTboxNumspan(this.Ptr, s?.Ptr ?? IntPtr.Zero);
        }

        public bool Right(FloatSpan s)
        {
            using var _held = MEOSHold.Of(this, s);

            return Meos.RightTboxNumspan(this.Ptr, s?.Ptr ?? IntPtr.Zero);
        }

        public bool Right(IntSpan s)
        {
            using var _held = MEOSHold.Of(this, s);

            return Meos.RightTboxNumspan(this.Ptr, s?.Ptr ?? IntPtr.Zero);
        }

        public bool Right(TBigInt temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.RightTboxTnumber(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Right(TFloat temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.RightTboxTnumber(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Right(TInt temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.RightTboxTnumber(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public TBox? Round(int maxdd)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTBox(Meos.TboxRound(this.Ptr, maxdd));
        }

        public bool Same(TBox box2)
        {
            using var _held = MEOSHold.Of(this, box2);

            return Meos.SameTboxTbox(this.Ptr, box2?.Ptr ?? IntPtr.Zero);
        }

        public bool Same(Span s)
        {
            using var _held = MEOSHold.Of(this, s);

            return Meos.SameTboxNumspan(this.Ptr, s?.Ptr ?? IntPtr.Zero);
        }

        public bool Same(TsTzSpan s)
        {
            using var _held = MEOSHold.Of(this, s);

            return Meos.SameTboxTstzspan(this.Ptr, s?.Ptr ?? IntPtr.Zero);
        }

        public bool Same(TsTzSpanSet ss)
        {
            using var _held = MEOSHold.Of(this, ss);

            return Meos.SameTboxTstzspanset(this.Ptr, ss?.Ptr ?? IntPtr.Zero);
        }

        public bool Same(TNumber temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.SameTboxTnumber(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Same(BigIntSpan s)
        {
            using var _held = MEOSHold.Of(this, s);

            return Meos.SameTboxNumspan(this.Ptr, s?.Ptr ?? IntPtr.Zero);
        }

        public bool Same(FloatSpan s)
        {
            using var _held = MEOSHold.Of(this, s);

            return Meos.SameTboxNumspan(this.Ptr, s?.Ptr ?? IntPtr.Zero);
        }

        public bool Same(IntSpan s)
        {
            using var _held = MEOSHold.Of(this, s);

            return Meos.SameTboxNumspan(this.Ptr, s?.Ptr ?? IntPtr.Zero);
        }

        public bool Same(TBigInt temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.SameTboxTnumber(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Same(TFloat temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.SameTboxTnumber(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Same(TInt temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.SameTboxTnumber(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public TBox? ScaleTime(Interval duration)
        {
            using var _held = MEOSHold.Of(this);

            IntPtr _duration = Marshal.AllocHGlobal(Marshal.SizeOf<Interval>());
            try
            {
                Marshal.StructureToPtr(duration, _duration, false);
                return MEOSFactory.WrapTBox(Meos.TboxScaleTime(this.Ptr, _duration));
            }
            finally
            {
                Marshal.FreeHGlobal(_duration);
            }
        }

        public TBox? ScaleValueBigint(long width)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTBox(Meos.TbigintboxScaleValue(this.Ptr, width));
        }

        public TBox? ScaleValueFloat(double width)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTBox(Meos.TfloatboxScaleValue(this.Ptr, width));
        }

        public TBox? ScaleValueInt(int width)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTBox(Meos.TintboxScaleValue(this.Ptr, width));
        }

        public TBox? ShiftScaleTime(Interval shift, Interval duration)
        {
            using var _held = MEOSHold.Of(this);

            IntPtr _shift = Marshal.AllocHGlobal(Marshal.SizeOf<Interval>());
            IntPtr _duration = Marshal.AllocHGlobal(Marshal.SizeOf<Interval>());
            try
            {
                Marshal.StructureToPtr(shift, _shift, false);
                Marshal.StructureToPtr(duration, _duration, false);
                return MEOSFactory.WrapTBox(Meos.TboxShiftScaleTime(this.Ptr, _shift, _duration));
            }
            finally
            {
                Marshal.FreeHGlobal(_shift);
                Marshal.FreeHGlobal(_duration);
            }
        }

        public TBox? ShiftScaleValueBigint(long shift, long width)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTBox(Meos.TbigintboxShiftScaleValue(this.Ptr, shift, width));
        }

        public TBox? ShiftScaleValueFloat(double shift, double width)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTBox(Meos.TfloatboxShiftScaleValue(this.Ptr, shift, width));
        }

        public TBox? ShiftScaleValueInt(int shift, int width)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTBox(Meos.TintboxShiftScaleValue(this.Ptr, shift, width));
        }

        public TBox? ShiftTime(Interval shift)
        {
            using var _held = MEOSHold.Of(this);

            IntPtr _shift = Marshal.AllocHGlobal(Marshal.SizeOf<Interval>());
            try
            {
                Marshal.StructureToPtr(shift, _shift, false);
                return MEOSFactory.WrapTBox(Meos.TboxShiftTime(this.Ptr, _shift));
            }
            finally
            {
                Marshal.FreeHGlobal(_shift);
            }
        }

        public TBox? ShiftValueBigint(long shift)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTBox(Meos.TbigintboxShiftValue(this.Ptr, shift));
        }

        public TBox? ShiftValueFloat(double shift)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTBox(Meos.TfloatboxShiftValue(this.Ptr, shift));
        }

        public TBox? ShiftValueInt(int shift)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapTBox(Meos.TintboxShiftValue(this.Ptr, shift));
        }

        public byte[]? Sortkey()
        {
            using var _held = MEOSHold.Of(this);

            IntPtr _size = Marshal.AllocHGlobal(sizeof(long));
            try
            {
                IntPtr _bytes = Meos.TboxSortkey(this.Ptr, _size);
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

        public DateTime? TMax()
        {
            using var _held = MEOSHold.Of(this);

            IntPtr _result = Marshal.AllocHGlobal(8);
            try
            {
                if (!Meos.TboxTmax(this.Ptr, _result))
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

        public bool? TMaxInc()
        {
            using var _held = MEOSHold.Of(this);

            IntPtr _result = Marshal.AllocHGlobal(1);
            try
            {
                if (!Meos.TboxTmaxInc(this.Ptr, _result))
                {
                    return null;
                }

                return Marshal.ReadByte(_result) != 0;
            }
            finally
            {
                Marshal.FreeHGlobal(_result);
            }
        }

        public DateTime? TMin()
        {
            using var _held = MEOSHold.Of(this);

            IntPtr _result = Marshal.AllocHGlobal(8);
            try
            {
                if (!Meos.TboxTmin(this.Ptr, _result))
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

        public bool? TMinInc()
        {
            using var _held = MEOSHold.Of(this);

            IntPtr _result = Marshal.AllocHGlobal(1);
            try
            {
                if (!Meos.TboxTminInc(this.Ptr, _result))
                {
                    return null;
                }

                return Marshal.ReadByte(_result) != 0;
            }
            finally
            {
                Marshal.FreeHGlobal(_result);
            }
        }

        public List<IndexTBox> TimeTiles(Interval duration, DateTime torigin, bool border_inc, Text zone)
        {
            using var _held = MEOSHold.Of(this, zone);

            IntPtr _duration = Marshal.AllocHGlobal(Marshal.SizeOf<Interval>());
            try
            {
                Marshal.StructureToPtr(duration, _duration, false);
                var _answered = Meos.TboxTimeTiles(this.Ptr, _duration, MEOSConvert.ToTimestampTz(torigin), border_inc, zone?.Ptr ?? IntPtr.Zero);

                var _p0 = MEOSFactory.WrapTBoxBlock(_answered);
                var _rows = new List<IndexTBox>(_p0.Length);
                for (int _i = 0; _i < _p0.Length; _i++)
                {
                    _rows.Add(new IndexTBox(_i + 1, _p0[_i]));
                }

                return _rows;
            }
            finally
            {
                Marshal.FreeHGlobal(_duration);
            }
        }

        public TBox?[] TimeTilesBigint(Interval duration, DateTime torigin, bool border_inc, Text zone)
        {
            using var _held = MEOSHold.Of(this, zone);

            IntPtr _duration = Marshal.AllocHGlobal(Marshal.SizeOf<Interval>());
            try
            {
                Marshal.StructureToPtr(duration, _duration, false);
                return MEOSFactory.WrapTBoxBlock(Meos.TbigintboxTimeTiles(this.Ptr, _duration, MEOSConvert.ToTimestampTz(torigin), border_inc, zone?.Ptr ?? IntPtr.Zero));
            }
            finally
            {
                Marshal.FreeHGlobal(_duration);
            }
        }

        public TBox?[] TimeTilesFloat(Interval duration, DateTime torigin, bool border_inc, Text zone)
        {
            using var _held = MEOSHold.Of(this, zone);

            IntPtr _duration = Marshal.AllocHGlobal(Marshal.SizeOf<Interval>());
            try
            {
                Marshal.StructureToPtr(duration, _duration, false);
                return MEOSFactory.WrapTBoxBlock(Meos.TfloatboxTimeTiles(this.Ptr, _duration, MEOSConvert.ToTimestampTz(torigin), border_inc, zone?.Ptr ?? IntPtr.Zero));
            }
            finally
            {
                Marshal.FreeHGlobal(_duration);
            }
        }

        public TBox?[] TimeTilesInt(Interval duration, DateTime torigin, bool border_inc, Text zone)
        {
            using var _held = MEOSHold.Of(this, zone);

            IntPtr _duration = Marshal.AllocHGlobal(Marshal.SizeOf<Interval>());
            try
            {
                Marshal.StructureToPtr(duration, _duration, false);
                return MEOSFactory.WrapTBoxBlock(Meos.TintboxTimeTiles(this.Ptr, _duration, MEOSConvert.ToTimestampTz(torigin), border_inc, zone?.Ptr ?? IntPtr.Zero));
            }
            finally
            {
                Marshal.FreeHGlobal(_duration);
            }
        }

        public Span? ToBigintspan()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapSpan(Meos.TboxToBigintspan(this.Ptr));
        }

        public Span? ToFloatspan()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapSpan(Meos.TboxToFloatspan(this.Ptr));
        }

        public Span? ToIntspan()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapSpan(Meos.TboxToIntspan(this.Ptr));
        }

        public Span? ToSpan()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapSpan(Meos.TboxToSpan(this.Ptr));
        }

        public Span? ToTstzspan()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapSpan(Meos.TboxToTstzspan(this.Ptr));
        }

        public TBox? Union(TBox box2, bool strict)
        {
            using var _held = MEOSHold.Of(this, box2);

            return MEOSFactory.WrapTBox(Meos.UnionTboxTbox(this.Ptr, box2?.Ptr ?? IntPtr.Zero, strict));
        }

        public List<IndexTBox> ValueTilesBigint(long vsize, long vorigin, bool border_inc)
        {
            using var _held = MEOSHold.Of(this);

            var _answered = Meos.TbigintboxValueTiles(this.Ptr, vsize, vorigin, border_inc);

            var _p0 = MEOSFactory.WrapTBoxBlock(_answered);
            var _rows = new List<IndexTBox>(_p0.Length);
            for (int _i = 0; _i < _p0.Length; _i++)
            {
                _rows.Add(new IndexTBox(_i + 1, _p0[_i]));
            }

            return _rows;
        }

        public List<IndexTBox> ValueTilesFloat(double vsize, double vorigin, bool border_inc)
        {
            using var _held = MEOSHold.Of(this);

            var _answered = Meos.TfloatboxValueTiles(this.Ptr, vsize, vorigin, border_inc);

            var _p0 = MEOSFactory.WrapTBoxBlock(_answered);
            var _rows = new List<IndexTBox>(_p0.Length);
            for (int _i = 0; _i < _p0.Length; _i++)
            {
                _rows.Add(new IndexTBox(_i + 1, _p0[_i]));
            }

            return _rows;
        }

        public List<IndexTBox> ValueTilesInt(int vsize, int vorigin, bool border_inc)
        {
            using var _held = MEOSHold.Of(this);

            var _answered = Meos.TintboxValueTiles(this.Ptr, vsize, vorigin, border_inc);

            var _p0 = MEOSFactory.WrapTBoxBlock(_answered);
            var _rows = new List<IndexTBox>(_p0.Length);
            for (int _i = 0; _i < _p0.Length; _i++)
            {
                _rows.Add(new IndexTBox(_i + 1, _p0[_i]));
            }

            return _rows;
        }

        public List<IndexTBox> ValueTimeTilesBigint(long vsize, Interval duration, long vorigin, DateTime torigin, bool border_inc, Text zone)
        {
            using var _held = MEOSHold.Of(this, zone);

            IntPtr _duration = Marshal.AllocHGlobal(Marshal.SizeOf<Interval>());
            try
            {
                Marshal.StructureToPtr(duration, _duration, false);
                var _answered = Meos.TbigintboxValueTimeTiles(this.Ptr, vsize, _duration, vorigin, MEOSConvert.ToTimestampTz(torigin), border_inc, zone?.Ptr ?? IntPtr.Zero);

                var _p0 = MEOSFactory.WrapTBoxBlock(_answered);
                var _rows = new List<IndexTBox>(_p0.Length);
                for (int _i = 0; _i < _p0.Length; _i++)
                {
                    _rows.Add(new IndexTBox(_i + 1, _p0[_i]));
                }

                return _rows;
            }
            finally
            {
                Marshal.FreeHGlobal(_duration);
            }
        }

        public List<IndexTBox> ValueTimeTilesFloat(double vsize, Interval duration, double vorigin, DateTime torigin, bool border_inc, Text zone)
        {
            using var _held = MEOSHold.Of(this, zone);

            IntPtr _duration = Marshal.AllocHGlobal(Marshal.SizeOf<Interval>());
            try
            {
                Marshal.StructureToPtr(duration, _duration, false);
                var _answered = Meos.TfloatboxValueTimeTiles(this.Ptr, vsize, _duration, vorigin, MEOSConvert.ToTimestampTz(torigin), border_inc, zone?.Ptr ?? IntPtr.Zero);

                var _p0 = MEOSFactory.WrapTBoxBlock(_answered);
                var _rows = new List<IndexTBox>(_p0.Length);
                for (int _i = 0; _i < _p0.Length; _i++)
                {
                    _rows.Add(new IndexTBox(_i + 1, _p0[_i]));
                }

                return _rows;
            }
            finally
            {
                Marshal.FreeHGlobal(_duration);
            }
        }

        public List<IndexTBox> ValueTimeTilesInt(int vsize, Interval duration, int vorigin, DateTime torigin, bool border_inc, Text zone)
        {
            using var _held = MEOSHold.Of(this, zone);

            IntPtr _duration = Marshal.AllocHGlobal(Marshal.SizeOf<Interval>());
            try
            {
                Marshal.StructureToPtr(duration, _duration, false);
                var _answered = Meos.TintboxValueTimeTiles(this.Ptr, vsize, _duration, vorigin, MEOSConvert.ToTimestampTz(torigin), border_inc, zone?.Ptr ?? IntPtr.Zero);

                var _p0 = MEOSFactory.WrapTBoxBlock(_answered);
                var _rows = new List<IndexTBox>(_p0.Length);
                for (int _i = 0; _i < _p0.Length; _i++)
                {
                    _rows.Add(new IndexTBox(_i + 1, _p0[_i]));
                }

                return _rows;
            }
            finally
            {
                Marshal.FreeHGlobal(_duration);
            }
        }

        public double? XMax()
        {
            using var _held = MEOSHold.Of(this);

            IntPtr _result = Marshal.AllocHGlobal(8);
            try
            {
                if (!Meos.TboxXmax(this.Ptr, _result))
                {
                    return null;
                }

                return Marshal.PtrToStructure<double>(_result);
            }
            finally
            {
                Marshal.FreeHGlobal(_result);
            }
        }

        public bool? XMaxInc()
        {
            using var _held = MEOSHold.Of(this);

            IntPtr _result = Marshal.AllocHGlobal(1);
            try
            {
                if (!Meos.TboxXmaxInc(this.Ptr, _result))
                {
                    return null;
                }

                return Marshal.ReadByte(_result) != 0;
            }
            finally
            {
                Marshal.FreeHGlobal(_result);
            }
        }

        public double? XMin()
        {
            using var _held = MEOSHold.Of(this);

            IntPtr _result = Marshal.AllocHGlobal(8);
            try
            {
                if (!Meos.TboxXmin(this.Ptr, _result))
                {
                    return null;
                }

                return Marshal.PtrToStructure<double>(_result);
            }
            finally
            {
                Marshal.FreeHGlobal(_result);
            }
        }

        public bool? XMinInc()
        {
            using var _held = MEOSHold.Of(this);

            IntPtr _result = Marshal.AllocHGlobal(1);
            try
            {
                if (!Meos.TboxXminInc(this.Ptr, _result))
                {
                    return null;
                }

                return Marshal.ReadByte(_result) != 0;
            }
            finally
            {
                Marshal.FreeHGlobal(_result);
            }
        }

        public static TBox? Extent(TBox[] values)
        {
            using var _held = MEOSHold.Of([.. values]);

            IntPtr _state = IntPtr.Zero;
            foreach (var _v in values)
            {
                if (_v is null)
                {
                    continue;
                }

                _state = Meos.TboxExtentTransfn(_state, _v?.Ptr ?? IntPtr.Zero);
            }

            return MEOSFactory.WrapTBox(_state);
        }

        public static TBox? FromBigint(long i)
            => MEOSFactory.WrapTBox(Meos.BigintToTbox(i));

        public static TBox? FromBigintTimestamptz(long i, DateTime t)
            => MEOSFactory.WrapTBox(Meos.BigintTimestamptzToTbox(i, MEOSConvert.ToTimestampTz(t)));

        public static TBox? FromBigintTstzspan(long i, Span s)
        {
            using var _held = MEOSHold.Of(s);

            return MEOSFactory.WrapTBox(Meos.BigintTstzspanToTbox(i, s?.Ptr ?? IntPtr.Zero));
        }

        public static TBox? FromBinary(byte[] wkb)
        {
            GCHandle _wkb = GCHandle.Alloc(wkb, GCHandleType.Pinned);
            try
            {
                return MEOSFactory.WrapTBox(Meos.TboxFromWkb(_wkb.AddrOfPinnedObject(), (ulong) wkb.Length));
            }
            finally
            {
                _wkb.Free();
            }
        }

        public static TBox? FromFloat(double d)
            => MEOSFactory.WrapTBox(Meos.FloatToTbox(d));

        public static TBox? FromFloatTimestamptz(double d, DateTime t)
            => MEOSFactory.WrapTBox(Meos.FloatTimestamptzToTbox(d, MEOSConvert.ToTimestampTz(t)));

        public static TBox? FromFloatTstzspan(double d, Span s)
        {
            using var _held = MEOSHold.Of(s);

            return MEOSFactory.WrapTBox(Meos.FloatTstzspanToTbox(d, s?.Ptr ?? IntPtr.Zero));
        }

        public static TBox? FromHexWKB(string hexwkb)
            => MEOSFactory.WrapTBox(Meos.TboxFromHexwkb(hexwkb));

        public static TBox? FromInt(int i)
            => MEOSFactory.WrapTBox(Meos.IntToTbox(i));

        public static TBox? FromIntTimestamptz(int i, DateTime t)
            => MEOSFactory.WrapTBox(Meos.IntTimestamptzToTbox(i, MEOSConvert.ToTimestampTz(t)));

        public static TBox? FromIntTstzspan(int i, Span s)
        {
            using var _held = MEOSHold.Of(s);

            return MEOSFactory.WrapTBox(Meos.IntTstzspanToTbox(i, s?.Ptr ?? IntPtr.Zero));
        }

        public static TBox? FromNumspanTimestamptz(Span span, DateTime t)
        {
            using var _held = MEOSHold.Of(span);

            return MEOSFactory.WrapTBox(Meos.NumspanTimestamptzToTbox(span?.Ptr ?? IntPtr.Zero, MEOSConvert.ToTimestampTz(t)));
        }

        public static TBox? FromNumspanTstzspan(Span s, Span p)
        {
            using var _held = MEOSHold.Of(s, p);

            return MEOSFactory.WrapTBox(Meos.NumspanTstzspanToTbox(s?.Ptr ?? IntPtr.Zero, p?.Ptr ?? IntPtr.Zero));
        }

        public static TBox? FromText(string str)
            => MEOSFactory.WrapTBox(Meos.TboxIn(str));

        public static TBox? FromTimestamptz(DateTime t)
            => MEOSFactory.WrapTBox(Meos.TimestamptzToTbox(MEOSConvert.ToTimestampTz(t)));

        public static TBox? GetTimeTile(DateTime t, Interval duration, DateTime torigin, Text zone)
        {
            using var _held = MEOSHold.Of(zone);

            IntPtr _duration = Marshal.AllocHGlobal(Marshal.SizeOf<Interval>());
            try
            {
                Marshal.StructureToPtr(duration, _duration, false);
                return MEOSFactory.WrapTBox(Meos.TboxGetTimeTile(MEOSConvert.ToTimestampTz(t), _duration, MEOSConvert.ToTimestampTz(torigin), zone?.Ptr ?? IntPtr.Zero));
            }
            finally
            {
                Marshal.FreeHGlobal(_duration);
            }
        }

        public static TBox? GetValueTile(double value, double vsize, double vorigin)
            => MEOSFactory.WrapTBox(Meos.TboxGetValueTile(value, vsize, vorigin));

        public static TBox? GetValueTimeTile(double value, DateTime t, double vsize, Interval duration, double vorigin, DateTime torigin, Text zone)
        {
            using var _held = MEOSHold.Of(zone);

            IntPtr _duration = Marshal.AllocHGlobal(Marshal.SizeOf<Interval>());
            try
            {
                Marshal.StructureToPtr(duration, _duration, false);
                return MEOSFactory.WrapTBox(Meos.TboxGetValueTimeTile(value, MEOSConvert.ToTimestampTz(t), vsize, _duration, vorigin, MEOSConvert.ToTimestampTz(torigin), zone?.Ptr ?? IntPtr.Zero));
            }
            finally
            {
                Marshal.FreeHGlobal(_duration);
            }
        }

        public static TBox? Make(Span? s, Span? p)
        {
            using var _held = MEOSHold.Of(s, p);

            return MEOSFactory.WrapTBox(Meos.TboxMake(s?.Ptr ?? IntPtr.Zero, p?.Ptr ?? IntPtr.Zero));
        }

    }
}
