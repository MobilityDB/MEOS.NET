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
    /// <summary>The BigIntSet class of the MEOS object model.</summary>
    [System.CodeDom.Compiler.GeneratedCode("MEOS.NET.ObjectGen", "0.1.0")]
    public class BigIntSet : Set
    {
        /// <summary>The value at <paramref name="ptr"/>, owned by
        /// <paramref name="owner"/>, or by a new owner releasing it with
        /// <c>meos_free</c> where none is given.</summary>
        internal BigIntSet(IntPtr ptr, MEOSHandle? owner = null)
            : base(ptr, owner ?? new MEOSHandle(ptr, static p => Meos.MeosFree(p))) { }

        /// <summary>The text MEOS writes this value as.</summary>
        public override string ToString()
            => this.AsText(15);

        public bool Contained(BigIntSet s2)
        {
            using var _held = MEOSHold.Of(this, s2);

            return Meos.ContainedSetSet(this.Ptr, s2?.Ptr ?? IntPtr.Zero);
        }

        public bool ContainedRid(TNPoint temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.ContainedRidBigintsetTnpoint(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Contains(long i)
        {
            using var _held = MEOSHold.Of(this);

            return Meos.ContainsSetBigint(this.Ptr, i);
        }

        public bool Contains(BigIntSet s2)
        {
            using var _held = MEOSHold.Of(this, s2);

            return Meos.ContainsSetSet(this.Ptr, s2?.Ptr ?? IntPtr.Zero);
        }

        public bool ContainsRid(TNPoint temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.ContainsRidBigintsetTnpoint(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public long Distance(BigIntSet s2)
        {
            using var _held = MEOSHold.Of(this, s2);

            return Meos.DistanceBigintsetBigintset(this.Ptr, s2?.Ptr ?? IntPtr.Zero);
        }

        public long Distance(BigIntSpan s)
        {
            using var _held = MEOSHold.Of(this, s);

            return Meos.DistanceBigintsetBigintspan(this.Ptr, s?.Ptr ?? IntPtr.Zero);
        }

        public long Distance(BigIntSpanSet ss)
        {
            using var _held = MEOSHold.Of(this, ss);

            return Meos.DistanceBigintsetBigintspanset(this.Ptr, ss?.Ptr ?? IntPtr.Zero);
        }

        public long Distance(long i)
        {
            using var _held = MEOSHold.Of(this);

            return Meos.DistanceSetBigint(this.Ptr, i);
        }

        public long EndValue()
        {
            using var _held = MEOSHold.Of(this);

            return Meos.BigintsetEndValue(this.Ptr);
        }

        public Set? Intersection(long i)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapSet(Meos.IntersectionSetBigint(this.Ptr, i));
        }

        public Set? Intersection(BigIntSet s2)
        {
            using var _held = MEOSHold.Of(this, s2);

            return MEOSFactory.WrapSet(Meos.IntersectionSetSet(this.Ptr, s2?.Ptr ?? IntPtr.Zero));
        }

        public SpanSet? Intersection(BigIntSpan s)
        {
            using var _held = MEOSHold.Of(this, s);

            return MEOSFactory.WrapSpanSet(Meos.IntersectionSetSpan(this.Ptr, s?.Ptr ?? IntPtr.Zero));
        }

        public SpanSet? Intersection(BigIntSpanSet ss)
        {
            using var _held = MEOSHold.Of(this, ss);

            return MEOSFactory.WrapSpanSet(Meos.IntersectionSetSpanset(this.Ptr, ss?.Ptr ?? IntPtr.Zero));
        }

        public bool Left(long i)
        {
            using var _held = MEOSHold.Of(this);

            return Meos.LeftSetBigint(this.Ptr, i);
        }

        public bool Left(BigIntSet s2)
        {
            using var _held = MEOSHold.Of(this, s2);

            return Meos.LeftSetSet(this.Ptr, s2?.Ptr ?? IntPtr.Zero);
        }

        public Set? Minus(long i)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapSet(Meos.MinusSetBigint(this.Ptr, i));
        }

        public Set? Minus(BigIntSet s2)
        {
            using var _held = MEOSHold.Of(this, s2);

            return MEOSFactory.WrapSet(Meos.MinusSetSet(this.Ptr, s2?.Ptr ?? IntPtr.Zero));
        }

        public SpanSet? Minus(BigIntSpan s)
        {
            using var _held = MEOSHold.Of(this, s);

            return MEOSFactory.WrapSpanSet(Meos.MinusSetSpan(this.Ptr, s?.Ptr ?? IntPtr.Zero));
        }

        public SpanSet? Minus(BigIntSpanSet ss)
        {
            using var _held = MEOSHold.Of(this, ss);

            return MEOSFactory.WrapSpanSet(Meos.MinusSetSpanset(this.Ptr, ss?.Ptr ?? IntPtr.Zero));
        }

        public bool Overlaps(BigIntSet s2)
        {
            using var _held = MEOSHold.Of(this, s2);

            return Meos.OverlapsSetSet(this.Ptr, s2?.Ptr ?? IntPtr.Zero);
        }

        public bool OverlapsRid(TNPoint temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.OverlapsRidBigintsetTnpoint(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public bool Overleft(long i)
        {
            using var _held = MEOSHold.Of(this);

            return Meos.OverleftSetBigint(this.Ptr, i);
        }

        public bool Overleft(BigIntSet s2)
        {
            using var _held = MEOSHold.Of(this, s2);

            return Meos.OverleftSetSet(this.Ptr, s2?.Ptr ?? IntPtr.Zero);
        }

        public bool Overright(long i)
        {
            using var _held = MEOSHold.Of(this);

            return Meos.OverrightSetBigint(this.Ptr, i);
        }

        public bool Overright(BigIntSet s2)
        {
            using var _held = MEOSHold.Of(this, s2);

            return Meos.OverrightSetSet(this.Ptr, s2?.Ptr ?? IntPtr.Zero);
        }

        public bool Right(long i)
        {
            using var _held = MEOSHold.Of(this);

            return Meos.RightSetBigint(this.Ptr, i);
        }

        public bool Right(BigIntSet s2)
        {
            using var _held = MEOSHold.Of(this, s2);

            return Meos.RightSetSet(this.Ptr, s2?.Ptr ?? IntPtr.Zero);
        }

        public bool SameRid(TNPoint temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.SameRidBigintsetTnpoint(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public Set? Scale(long width)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapSet(Meos.BigintsetScale(this.Ptr, width));
        }

        public Set? Shift(long shift)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapSet(Meos.BigintsetShift(this.Ptr, shift));
        }

        public Set? ShiftScale(long shift, long width)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapSet(Meos.BigintsetShiftScale(this.Ptr, shift, width));
        }

        public long StartValue()
        {
            using var _held = MEOSHold.Of(this);

            return Meos.BigintsetStartValue(this.Ptr);
        }

        public Set? Union(long i)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapSet(Meos.UnionSetBigint(this.Ptr, i));
        }

        public Set? Union(BigIntSet s2)
        {
            using var _held = MEOSHold.Of(this, s2);

            return MEOSFactory.WrapSet(Meos.UnionSetSet(this.Ptr, s2?.Ptr ?? IntPtr.Zero));
        }

        public SpanSet? Union(BigIntSpan s)
        {
            using var _held = MEOSHold.Of(this, s);

            return MEOSFactory.WrapSpanSet(Meos.UnionSetSpan(this.Ptr, s?.Ptr ?? IntPtr.Zero));
        }

        public SpanSet? Union(BigIntSpanSet ss)
        {
            using var _held = MEOSHold.Of(this, ss);

            return MEOSFactory.WrapSpanSet(Meos.UnionSetSpanset(this.Ptr, ss?.Ptr ?? IntPtr.Zero));
        }

        public long? ValueN(int n)
        {
            using var _held = MEOSHold.Of(this);

            IntPtr _result = Marshal.AllocHGlobal(8);
            try
            {
                if (!Meos.BigintsetValueN(this.Ptr, n, _result))
                {
                    return null;
                }

                return Marshal.ReadInt64(_result);
            }
            finally
            {
                Marshal.FreeHGlobal(_result);
            }
        }

        public long[] Values()
        {
            using var _held = MEOSHold.Of(this);

            return Meos.BigintsetValues(this.Ptr);
        }

        public static BigIntSet? FromBigint(long i)
            => (BigIntSet?) MEOSFactory.WrapSet(Meos.BigintToSet(i));

        public static BigIntSet? FromText(string str)
            => (BigIntSet?) MEOSFactory.WrapSet(Meos.BigintsetIn(str));

        public static BigIntSet? Make(long[] values)
        {
            GCHandle _values = GCHandle.Alloc(values, GCHandleType.Pinned);
            try
            {
                return (BigIntSet?) MEOSFactory.WrapSet(Meos.BigintsetMake(_values.AddrOfPinnedObject(), values.Length));
            }
            finally
            {
                _values.Free();
            }
        }

        public static BigIntSet? Minus(long i, Set s)
        {
            using var _held = MEOSHold.Of(s);

            return (BigIntSet?) MEOSFactory.WrapSet(Meos.MinusBigintSet(i, s?.Ptr ?? IntPtr.Zero));
        }

        public static bool Overleft(long i, Set s)
        {
            using var _held = MEOSHold.Of(s);

            return Meos.OverleftBigintSet(i, s?.Ptr ?? IntPtr.Zero);
        }

        public static bool Overright(long i, Set s)
        {
            using var _held = MEOSHold.Of(s);

            return Meos.OverrightBigintSet(i, s?.Ptr ?? IntPtr.Zero);
        }

    }
}
