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
    /// <summary>The IntSet class of the MEOS object model.</summary>
    [System.CodeDom.Compiler.GeneratedCode("MEOS.NET.ObjectGen", "0.1.0")]
    public class IntSet : Set
    {
        /// <summary>The value at <paramref name="ptr"/>, owned by
        /// <paramref name="owner"/>, or by a new owner releasing it with
        /// <c>meos_free</c> where none is given.</summary>
        internal IntSet(IntPtr ptr, MEOSHandle? owner = null)
            : base(ptr, owner ?? new MEOSHandle(ptr, static p => Meos.MeosFree(p))) { }

        /// <summary>The text MEOS writes this value as.</summary>
        public override string ToString()
            => this.AsText(15);

        public bool Contained(IntSet s2)
        {
            using var _held = MEOSHold.Of(this, s2);

            return Meos.ContainedSetSet(this.Ptr, s2?.Ptr ?? IntPtr.Zero);
        }

        public bool Contains(int i)
        {
            using var _held = MEOSHold.Of(this);

            return Meos.ContainsSetInt(this.Ptr, i);
        }

        public bool Contains(IntSet s2)
        {
            using var _held = MEOSHold.Of(this, s2);

            return Meos.ContainsSetSet(this.Ptr, s2?.Ptr ?? IntPtr.Zero);
        }

        public int Distance(IntSet s2)
        {
            using var _held = MEOSHold.Of(this, s2);

            return Meos.DistanceIntsetIntset(this.Ptr, s2?.Ptr ?? IntPtr.Zero);
        }

        public int Distance(IntSpan s)
        {
            using var _held = MEOSHold.Of(this, s);

            return Meos.DistanceIntsetIntspan(this.Ptr, s?.Ptr ?? IntPtr.Zero);
        }

        public int Distance(IntSpanSet ss)
        {
            using var _held = MEOSHold.Of(this, ss);

            return Meos.DistanceIntsetIntspanset(this.Ptr, ss?.Ptr ?? IntPtr.Zero);
        }

        public int Distance(int i)
        {
            using var _held = MEOSHold.Of(this);

            return Meos.DistanceSetInt(this.Ptr, i);
        }

        public int EndValue()
        {
            using var _held = MEOSHold.Of(this);

            return Meos.IntsetEndValue(this.Ptr);
        }

        public Set? Intersection(int i)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapSet(Meos.IntersectionSetInt(this.Ptr, i));
        }

        public Set? Intersection(IntSet s2)
        {
            using var _held = MEOSHold.Of(this, s2);

            return MEOSFactory.WrapSet(Meos.IntersectionSetSet(this.Ptr, s2?.Ptr ?? IntPtr.Zero));
        }

        public SpanSet? Intersection(IntSpan s)
        {
            using var _held = MEOSHold.Of(this, s);

            return MEOSFactory.WrapSpanSet(Meos.IntersectionSetSpan(this.Ptr, s?.Ptr ?? IntPtr.Zero));
        }

        public SpanSet? Intersection(IntSpanSet ss)
        {
            using var _held = MEOSHold.Of(this, ss);

            return MEOSFactory.WrapSpanSet(Meos.IntersectionSetSpanset(this.Ptr, ss?.Ptr ?? IntPtr.Zero));
        }

        public bool Left(int i)
        {
            using var _held = MEOSHold.Of(this);

            return Meos.LeftSetInt(this.Ptr, i);
        }

        public bool Left(IntSet s2)
        {
            using var _held = MEOSHold.Of(this, s2);

            return Meos.LeftSetSet(this.Ptr, s2?.Ptr ?? IntPtr.Zero);
        }

        public Set? Minus(int i)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapSet(Meos.MinusSetInt(this.Ptr, i));
        }

        public Set? Minus(IntSet s2)
        {
            using var _held = MEOSHold.Of(this, s2);

            return MEOSFactory.WrapSet(Meos.MinusSetSet(this.Ptr, s2?.Ptr ?? IntPtr.Zero));
        }

        public SpanSet? Minus(IntSpan s)
        {
            using var _held = MEOSHold.Of(this, s);

            return MEOSFactory.WrapSpanSet(Meos.MinusSetSpan(this.Ptr, s?.Ptr ?? IntPtr.Zero));
        }

        public SpanSet? Minus(IntSpanSet ss)
        {
            using var _held = MEOSHold.Of(this, ss);

            return MEOSFactory.WrapSpanSet(Meos.MinusSetSpanset(this.Ptr, ss?.Ptr ?? IntPtr.Zero));
        }

        public bool Overlaps(IntSet s2)
        {
            using var _held = MEOSHold.Of(this, s2);

            return Meos.OverlapsSetSet(this.Ptr, s2?.Ptr ?? IntPtr.Zero);
        }

        public bool Overleft(int i)
        {
            using var _held = MEOSHold.Of(this);

            return Meos.OverleftSetInt(this.Ptr, i);
        }

        public bool Overleft(IntSet s2)
        {
            using var _held = MEOSHold.Of(this, s2);

            return Meos.OverleftSetSet(this.Ptr, s2?.Ptr ?? IntPtr.Zero);
        }

        public bool Overright(int i)
        {
            using var _held = MEOSHold.Of(this);

            return Meos.OverrightSetInt(this.Ptr, i);
        }

        public bool Overright(IntSet s2)
        {
            using var _held = MEOSHold.Of(this, s2);

            return Meos.OverrightSetSet(this.Ptr, s2?.Ptr ?? IntPtr.Zero);
        }

        public bool Right(int i)
        {
            using var _held = MEOSHold.Of(this);

            return Meos.RightSetInt(this.Ptr, i);
        }

        public bool Right(IntSet s2)
        {
            using var _held = MEOSHold.Of(this, s2);

            return Meos.RightSetSet(this.Ptr, s2?.Ptr ?? IntPtr.Zero);
        }

        public Set? Scale(int width)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapSet(Meos.IntsetScale(this.Ptr, width));
        }

        public Set? Shift(int shift)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapSet(Meos.IntsetShift(this.Ptr, shift));
        }

        public Set? ShiftScale(int shift, int width)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapSet(Meos.IntsetShiftScale(this.Ptr, shift, width));
        }

        public int StartValue()
        {
            using var _held = MEOSHold.Of(this);

            return Meos.IntsetStartValue(this.Ptr);
        }

        public Set? ToFloatset()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapSet(Meos.IntsetToFloatset(this.Ptr));
        }

        public Set? Union(int i)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapSet(Meos.UnionSetInt(this.Ptr, i));
        }

        public Set? Union(IntSet s2)
        {
            using var _held = MEOSHold.Of(this, s2);

            return MEOSFactory.WrapSet(Meos.UnionSetSet(this.Ptr, s2?.Ptr ?? IntPtr.Zero));
        }

        public SpanSet? Union(IntSpan s)
        {
            using var _held = MEOSHold.Of(this, s);

            return MEOSFactory.WrapSpanSet(Meos.UnionSetSpan(this.Ptr, s?.Ptr ?? IntPtr.Zero));
        }

        public SpanSet? Union(IntSpanSet ss)
        {
            using var _held = MEOSHold.Of(this, ss);

            return MEOSFactory.WrapSpanSet(Meos.UnionSetSpanset(this.Ptr, ss?.Ptr ?? IntPtr.Zero));
        }

        public int? ValueN(int n)
        {
            using var _held = MEOSHold.Of(this);

            IntPtr _result = Marshal.AllocHGlobal(4);
            try
            {
                if (!Meos.IntsetValueN(this.Ptr, n, _result))
                {
                    return null;
                }

                return Marshal.ReadInt32(_result);
            }
            finally
            {
                Marshal.FreeHGlobal(_result);
            }
        }

        public int[] Values()
        {
            using var _held = MEOSHold.Of(this);

            return Meos.IntsetValues(this.Ptr);
        }

        public static IntSet? FromInt(int i)
            => (IntSet?) MEOSFactory.WrapSet(Meos.IntToSet(i));

        public static IntSet? FromText(string str)
            => (IntSet?) MEOSFactory.WrapSet(Meos.IntsetIn(str));

        public static IntSet? Make(int[] values)
        {
            GCHandle _values = GCHandle.Alloc(values, GCHandleType.Pinned);
            try
            {
                return (IntSet?) MEOSFactory.WrapSet(Meos.IntsetMake(_values.AddrOfPinnedObject(), values.Length));
            }
            finally
            {
                _values.Free();
            }
        }

        public static IntSet? Minus(int i, Set s)
        {
            using var _held = MEOSHold.Of(s);

            return (IntSet?) MEOSFactory.WrapSet(Meos.MinusIntSet(i, s?.Ptr ?? IntPtr.Zero));
        }

        public static bool Overleft(int i, Set s)
        {
            using var _held = MEOSHold.Of(s);

            return Meos.OverleftIntSet(i, s?.Ptr ?? IntPtr.Zero);
        }

        public static bool Overright(int i, Set s)
        {
            using var _held = MEOSHold.Of(s);

            return Meos.OverrightIntSet(i, s?.Ptr ?? IntPtr.Zero);
        }

    }
}
