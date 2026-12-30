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
    /// <summary>PostgreSQL text, the base type of TText and TextSet.</summary>
    [System.CodeDom.Compiler.GeneratedCode("MEOS.NET.ObjectGen", "0.1.0")]
    public class Text : Value
    {
        /// <summary>The value at <paramref name="ptr"/>, owned by
        /// <paramref name="owner"/>, or by a new owner releasing it with
        /// <c>meos_free</c> where none is given.</summary>
        internal Text(IntPtr ptr, MEOSHandle? owner = null)
            : base(ptr, owner ?? new MEOSHandle(ptr, static p => Meos.MeosFree(p))) { }

        /// <summary>The text MEOS writes this value as.</summary>
        public override string ToString()
            => Meos.TextOut(this.Ptr);

        public int AEqual(TText temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AlwaysEqTextTtext(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public int AGreaterEqual(TText temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AlwaysGeTextTtext(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public int AGreaterThan(TText temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AlwaysGtTextTtext(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public int ALessEqual(TText temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AlwaysLeTextTtext(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public int ALessThan(TText temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AlwaysLtTextTtext(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public int ANotEqual(TText temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AlwaysNeTextTtext(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public int AlwaysEqual(TText temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AlwaysEqTextTtext(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public int AlwaysGreaterEqual(TText temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AlwaysGeTextTtext(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public int AlwaysGreaterThan(TText temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AlwaysGtTextTtext(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public int AlwaysLessEqual(TText temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AlwaysLeTextTtext(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public int AlwaysLessThan(TText temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AlwaysLtTextTtext(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public int AlwaysNotEqual(TText temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AlwaysNeTextTtext(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public Set? Concat(TextSet s)
        {
            using var _held = MEOSHold.Of(this, s);

            return MEOSFactory.WrapSet(Meos.TextcatTextTextset(this.Ptr, s?.Ptr ?? IntPtr.Zero));
        }

        public bool Contained(TextSet s)
        {
            using var _held = MEOSHold.Of(this, s);

            return Meos.ContainedTextSet(this.Ptr, s?.Ptr ?? IntPtr.Zero);
        }

        public int EEqual(TText temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.EverEqTextTtext(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public int EGreaterEqual(TText temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.EverGeTextTtext(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public int EGreaterThan(TText temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.EverGtTextTtext(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public int ELessEqual(TText temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.EverLeTextTtext(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public int ELessThan(TText temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.EverLtTextTtext(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public int ENotEqual(TText temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.EverNeTextTtext(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public int EverEqual(TText temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.EverEqTextTtext(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public int EverGreaterEqual(TText temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.EverGeTextTtext(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public int EverGreaterThan(TText temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.EverGtTextTtext(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public int EverLessEqual(TText temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.EverLeTextTtext(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public int EverLessThan(TText temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.EverLtTextTtext(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public int EverNotEqual(TText temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.EverNeTextTtext(this.Ptr, temp?.Ptr ?? IntPtr.Zero);
        }

        public uint Hash(uint collid)
        {
            using var _held = MEOSHold.Of(this);

            return Meos.TextHash(this.Ptr, collid);
        }

        public ulong HashExtended(ulong seed, uint collid)
        {
            using var _held = MEOSHold.Of(this);

            return Meos.TextHashExtended(this.Ptr, seed, collid);
        }

        public Text? Initcap()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapText(Meos.TextInitcap(this.Ptr));
        }

        public Set? Intersection(TextSet s)
        {
            using var _held = MEOSHold.Of(this, s);

            return MEOSFactory.WrapSet(Meos.IntersectionTextSet(this.Ptr, s?.Ptr ?? IntPtr.Zero));
        }

        public bool Left(TextSet s)
        {
            using var _held = MEOSHold.Of(this, s);

            return Meos.LeftTextSet(this.Ptr, s?.Ptr ?? IntPtr.Zero);
        }

        public Text? Lower()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapText(Meos.TextLower(this.Ptr));
        }

        public Set? Minus(TextSet s)
        {
            using var _held = MEOSHold.Of(this, s);

            return MEOSFactory.WrapSet(Meos.MinusTextSet(this.Ptr, s?.Ptr ?? IntPtr.Zero));
        }

        public bool Overleft(TextSet s)
        {
            using var _held = MEOSHold.Of(this, s);

            return Meos.OverleftTextSet(this.Ptr, s?.Ptr ?? IntPtr.Zero);
        }

        public bool Overright(TextSet s)
        {
            using var _held = MEOSHold.Of(this, s);

            return Meos.OverrightTextSet(this.Ptr, s?.Ptr ?? IntPtr.Zero);
        }

        public bool Right(TextSet s)
        {
            using var _held = MEOSHold.Of(this, s);

            return Meos.RightTextSet(this.Ptr, s?.Ptr ?? IntPtr.Zero);
        }

        public Temporal? TConcat(TText temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return MEOSFactory.WrapTemporal(Meos.TextcatTextTtext(this.Ptr, temp?.Ptr ?? IntPtr.Zero));
        }

        public Temporal? TEqual(TText temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return MEOSFactory.WrapTemporal(Meos.TeqTextTtext(this.Ptr, temp?.Ptr ?? IntPtr.Zero));
        }

        public Temporal? TGreaterEqual(TText temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return MEOSFactory.WrapTemporal(Meos.TgeTextTtext(this.Ptr, temp?.Ptr ?? IntPtr.Zero));
        }

        public Temporal? TGreaterThan(TText temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return MEOSFactory.WrapTemporal(Meos.TgtTextTtext(this.Ptr, temp?.Ptr ?? IntPtr.Zero));
        }

        public Temporal? TLessEqual(TText temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return MEOSFactory.WrapTemporal(Meos.TleTextTtext(this.Ptr, temp?.Ptr ?? IntPtr.Zero));
        }

        public Temporal? TLessThan(TText temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return MEOSFactory.WrapTemporal(Meos.TltTextTtext(this.Ptr, temp?.Ptr ?? IntPtr.Zero));
        }

        public Temporal? TNotEqual(TText temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return MEOSFactory.WrapTemporal(Meos.TneTextTtext(this.Ptr, temp?.Ptr ?? IntPtr.Zero));
        }

        public Temporal? TemporalEqual(TText temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return MEOSFactory.WrapTemporal(Meos.TeqTextTtext(this.Ptr, temp?.Ptr ?? IntPtr.Zero));
        }

        public Temporal? TemporalGreaterEqual(TText temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return MEOSFactory.WrapTemporal(Meos.TgeTextTtext(this.Ptr, temp?.Ptr ?? IntPtr.Zero));
        }

        public Temporal? TemporalGreaterThan(TText temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return MEOSFactory.WrapTemporal(Meos.TgtTextTtext(this.Ptr, temp?.Ptr ?? IntPtr.Zero));
        }

        public Temporal? TemporalLessEqual(TText temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return MEOSFactory.WrapTemporal(Meos.TleTextTtext(this.Ptr, temp?.Ptr ?? IntPtr.Zero));
        }

        public Temporal? TemporalLessThan(TText temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return MEOSFactory.WrapTemporal(Meos.TltTextTtext(this.Ptr, temp?.Ptr ?? IntPtr.Zero));
        }

        public Temporal? TemporalNotEqual(TText temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return MEOSFactory.WrapTemporal(Meos.TneTextTtext(this.Ptr, temp?.Ptr ?? IntPtr.Zero));
        }

        public Text? Textcat(Text txt2)
        {
            using var _held = MEOSHold.Of(this, txt2);

            return MEOSFactory.WrapText(Meos.TextcatTextText(this.Ptr, txt2?.Ptr ?? IntPtr.Zero));
        }

        public Set? ToSet()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapSet(Meos.TextToSet(this.Ptr));
        }

        public Set? Union(TextSet s)
        {
            using var _held = MEOSHold.Of(this, s);

            return MEOSFactory.WrapSet(Meos.UnionTextSet(this.Ptr, s?.Ptr ?? IntPtr.Zero));
        }

        public Text? Upper()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapText(Meos.TextUpper(this.Ptr));
        }

        public static Text? FromBool(bool b)
            => MEOSFactory.WrapText(Meos.BoolToText(b));

        public static Text? FromCstring(string str)
            => MEOSFactory.WrapText(Meos.CstringToText(str));

        public static Set? SetUnionAgg(Text[] values)
        {
            using var _held = MEOSHold.Of([.. values]);

            IntPtr _state = IntPtr.Zero;
            foreach (var _v in values)
            {
                if (_v is null)
                {
                    continue;
                }

                _state = Meos.TextUnionTransfn(_state, _v?.Ptr ?? IntPtr.Zero);
            }

            return MEOSFactory.WrapSet(Meos.SetUnionFinalfn(_state));
        }

    }
}
