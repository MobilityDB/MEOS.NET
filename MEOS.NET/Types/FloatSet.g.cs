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
    /// <summary>The FloatSet class of the MEOS object model.</summary>
    [System.CodeDom.Compiler.GeneratedCode("MEOS.NET.ObjectGen", "0.1.0")]
    public class FloatSet : Set
    {
        /// <summary>The value at <paramref name="ptr"/>, owned by
        /// <paramref name="owner"/>, or by a new owner releasing it with
        /// <c>meos_free</c> where none is given.</summary>
        internal FloatSet(IntPtr ptr, MEOSHandle? owner = null)
            : base(ptr, owner ?? new MEOSHandle(ptr, static p => Meos.MeosFree(p))) { }

        /// <summary>The text MEOS writes this value as.</summary>
        public override string ToString()
            => this.AsText(15);

        public Set? Ceil()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapSet(Meos.FloatsetCeil(this.Ptr));
        }

        public bool Contained(FloatSet s2)
        {
            using var _held = MEOSHold.Of(this, s2);

            return Meos.ContainedSetSet(this.Ptr, s2?.Ptr ?? IntPtr.Zero);
        }

        public bool Contains(double d)
        {
            using var _held = MEOSHold.Of(this);

            return Meos.ContainsSetFloat(this.Ptr, d);
        }

        public bool Contains(FloatSet s2)
        {
            using var _held = MEOSHold.Of(this, s2);

            return Meos.ContainsSetSet(this.Ptr, s2?.Ptr ?? IntPtr.Zero);
        }

        public Set? Degrees(bool normalize)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapSet(Meos.FloatsetDegrees(this.Ptr, normalize));
        }

        public double Distance(FloatSet s2)
        {
            using var _held = MEOSHold.Of(this, s2);

            return Meos.DistanceFloatsetFloatset(this.Ptr, s2?.Ptr ?? IntPtr.Zero);
        }

        public double Distance(FloatSpan s)
        {
            using var _held = MEOSHold.Of(this, s);

            return Meos.DistanceFloatsetFloatspan(this.Ptr, s?.Ptr ?? IntPtr.Zero);
        }

        public double Distance(FloatSpanSet ss)
        {
            using var _held = MEOSHold.Of(this, ss);

            return Meos.DistanceFloatsetFloatspanset(this.Ptr, ss?.Ptr ?? IntPtr.Zero);
        }

        public double Distance(double d)
        {
            using var _held = MEOSHold.Of(this);

            return Meos.DistanceSetFloat(this.Ptr, d);
        }

        public double EndValue()
        {
            using var _held = MEOSHold.Of(this);

            return Meos.FloatsetEndValue(this.Ptr);
        }

        public Set? Floor()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapSet(Meos.FloatsetFloor(this.Ptr));
        }

        public Set? Intersection(double d)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapSet(Meos.IntersectionSetFloat(this.Ptr, d));
        }

        public Set? Intersection(FloatSet s2)
        {
            using var _held = MEOSHold.Of(this, s2);

            return MEOSFactory.WrapSet(Meos.IntersectionSetSet(this.Ptr, s2?.Ptr ?? IntPtr.Zero));
        }

        public SpanSet? Intersection(FloatSpan s)
        {
            using var _held = MEOSHold.Of(this, s);

            return MEOSFactory.WrapSpanSet(Meos.IntersectionSetSpan(this.Ptr, s?.Ptr ?? IntPtr.Zero));
        }

        public SpanSet? Intersection(FloatSpanSet ss)
        {
            using var _held = MEOSHold.Of(this, ss);

            return MEOSFactory.WrapSpanSet(Meos.IntersectionSetSpanset(this.Ptr, ss?.Ptr ?? IntPtr.Zero));
        }

        public bool Left(double d)
        {
            using var _held = MEOSHold.Of(this);

            return Meos.LeftSetFloat(this.Ptr, d);
        }

        public bool Left(FloatSet s2)
        {
            using var _held = MEOSHold.Of(this, s2);

            return Meos.LeftSetSet(this.Ptr, s2?.Ptr ?? IntPtr.Zero);
        }

        public Set? Minus(double d)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapSet(Meos.MinusSetFloat(this.Ptr, d));
        }

        public Set? Minus(FloatSet s2)
        {
            using var _held = MEOSHold.Of(this, s2);

            return MEOSFactory.WrapSet(Meos.MinusSetSet(this.Ptr, s2?.Ptr ?? IntPtr.Zero));
        }

        public SpanSet? Minus(FloatSpan s)
        {
            using var _held = MEOSHold.Of(this, s);

            return MEOSFactory.WrapSpanSet(Meos.MinusSetSpan(this.Ptr, s?.Ptr ?? IntPtr.Zero));
        }

        public SpanSet? Minus(FloatSpanSet ss)
        {
            using var _held = MEOSHold.Of(this, ss);

            return MEOSFactory.WrapSpanSet(Meos.MinusSetSpanset(this.Ptr, ss?.Ptr ?? IntPtr.Zero));
        }

        public bool Overlaps(FloatSet s2)
        {
            using var _held = MEOSHold.Of(this, s2);

            return Meos.OverlapsSetSet(this.Ptr, s2?.Ptr ?? IntPtr.Zero);
        }

        public bool Overleft(double d)
        {
            using var _held = MEOSHold.Of(this);

            return Meos.OverleftSetFloat(this.Ptr, d);
        }

        public bool Overleft(FloatSet s2)
        {
            using var _held = MEOSHold.Of(this, s2);

            return Meos.OverleftSetSet(this.Ptr, s2?.Ptr ?? IntPtr.Zero);
        }

        public bool Overright(double d)
        {
            using var _held = MEOSHold.Of(this);

            return Meos.OverrightSetFloat(this.Ptr, d);
        }

        public bool Overright(FloatSet s2)
        {
            using var _held = MEOSHold.Of(this, s2);

            return Meos.OverrightSetSet(this.Ptr, s2?.Ptr ?? IntPtr.Zero);
        }

        public Set? Radians()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapSet(Meos.FloatsetRadians(this.Ptr));
        }

        public bool Right(double d)
        {
            using var _held = MEOSHold.Of(this);

            return Meos.RightSetFloat(this.Ptr, d);
        }

        public bool Right(FloatSet s2)
        {
            using var _held = MEOSHold.Of(this, s2);

            return Meos.RightSetSet(this.Ptr, s2?.Ptr ?? IntPtr.Zero);
        }

        public Set? Scale(double width)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapSet(Meos.FloatsetScale(this.Ptr, width));
        }

        public Set? Shift(double shift)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapSet(Meos.FloatsetShift(this.Ptr, shift));
        }

        public Set? ShiftScale(double shift, double width)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapSet(Meos.FloatsetShiftScale(this.Ptr, shift, width));
        }

        public double StartValue()
        {
            using var _held = MEOSHold.Of(this);

            return Meos.FloatsetStartValue(this.Ptr);
        }

        public Set? ToIntset()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapSet(Meos.FloatsetToIntset(this.Ptr));
        }

        public Set? Union(double d)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapSet(Meos.UnionSetFloat(this.Ptr, d));
        }

        public Set? Union(FloatSet s2)
        {
            using var _held = MEOSHold.Of(this, s2);

            return MEOSFactory.WrapSet(Meos.UnionSetSet(this.Ptr, s2?.Ptr ?? IntPtr.Zero));
        }

        public SpanSet? Union(FloatSpan s)
        {
            using var _held = MEOSHold.Of(this, s);

            return MEOSFactory.WrapSpanSet(Meos.UnionSetSpan(this.Ptr, s?.Ptr ?? IntPtr.Zero));
        }

        public SpanSet? Union(FloatSpanSet ss)
        {
            using var _held = MEOSHold.Of(this, ss);

            return MEOSFactory.WrapSpanSet(Meos.UnionSetSpanset(this.Ptr, ss?.Ptr ?? IntPtr.Zero));
        }

        public double? ValueN(int n)
        {
            using var _held = MEOSHold.Of(this);

            IntPtr _result = Marshal.AllocHGlobal(8);
            try
            {
                if (!Meos.FloatsetValueN(this.Ptr, n, _result))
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

        public double[] Values()
        {
            using var _held = MEOSHold.Of(this);

            return Meos.FloatsetValues(this.Ptr);
        }

        public static FloatSet? FromFloat(double d)
            => (FloatSet?) MEOSFactory.WrapSet(Meos.FloatToSet(d));

        public static FloatSet? FromText(string str)
            => (FloatSet?) MEOSFactory.WrapSet(Meos.FloatsetIn(str));

        public static FloatSet? Make(double[] values)
        {
            GCHandle _values = GCHandle.Alloc(values, GCHandleType.Pinned);
            try
            {
                return (FloatSet?) MEOSFactory.WrapSet(Meos.FloatsetMake(_values.AddrOfPinnedObject(), values.Length));
            }
            finally
            {
                _values.Free();
            }
        }

        public static FloatSet? Minus(double d, Set s)
        {
            using var _held = MEOSHold.Of(s);

            return (FloatSet?) MEOSFactory.WrapSet(Meos.MinusFloatSet(d, s?.Ptr ?? IntPtr.Zero));
        }

        public static bool Overleft(double d, Set s)
        {
            using var _held = MEOSHold.Of(s);

            return Meos.OverleftFloatSet(d, s?.Ptr ?? IntPtr.Zero);
        }

        public static bool Overright(double d, Set s)
        {
            using var _held = MEOSHold.Of(s);

            return Meos.OverrightFloatSet(d, s?.Ptr ?? IntPtr.Zero);
        }

    }
}
