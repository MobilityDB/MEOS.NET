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

namespace MEOS.NET.Types
{
    /// <summary>
    /// The owner of one MEOS value, shared by every object standing for it
    /// (<see cref="MEOSObject"/>), which releases the value once: when one of
    /// them is disposed, or when the collector finalizes the owner. It releases
    /// it with the function the catalog states as its <c>release</c>
    /// (<c>rtree_free</c>, <c>skiplist_free</c>, <c>rtree_nn_cursor_close</c>),
    /// <c>meos_free</c> for a value MEOS answers in one block
    /// (<see cref="FreeWithMeos"/>); an owner of a value the catalog states no
    /// release of releases nothing (<see cref="Unreleased"/>).
    /// </summary>
    /// <remarks>
    /// A <see cref="SafeHandle"/> counts the calls holding it
    /// (<see cref="MEOSHold"/>) and releases the value once the last of them
    /// returns, so a value disposed or collected during a call MEOS is making
    /// on it outlives that call.
    /// </remarks>
    [System.CodeDom.Compiler.GeneratedCode("MEOS.NET.ObjectGen", "0.1.0")]
    internal sealed class MEOSHandle : SafeHandle
    {
        private static long released;

        private readonly Action<IntPtr> release;

        // Whether releasing the value counts in #Released: an owner that
        // releases nothing (#Unreleased) does not.
        private readonly bool counted;

        // The owners of the values this value reads until it is released
        // (#MEOSObject.Keeping).
        private List<MEOSHandle>? kept;

        /// <summary>The owner of the value at <paramref name="ptr"/>, releasing it
        /// with <paramref name="release"/>.</summary>
        internal MEOSHandle(IntPtr ptr, Action<IntPtr> release, bool counted = true)
            : base(IntPtr.Zero, ownsHandle: true)
        {
            this.release = release;
            this.counted = counted;
            this.SetHandle(ptr);
        }

        /// <summary>The number of values released, which the tests read.</summary>
        internal static long Released => Interlocked.Read(ref released);

        /// <inheritdoc/>
        public override bool IsInvalid => this.handle == IntPtr.Zero;

        /// <summary>Frees memory MEOS answers, with meos_free, which frees it
        /// through the allocator meos_initialize_allocator installs, as the
        /// wrapper of a string MEOS answers frees it.</summary>
        internal static void FreeWithMeos(IntPtr ptr) => MEOS.NET.Functions.Meos.MeosFree(ptr);

        /// <summary>An owner of the value at <paramref name="ptr"/> that
        /// releases nothing: the catalog states no release of the value, or
        /// MEOS keeps it (a result the catalog states <c>borrowed</c>).</summary>
        internal static MEOSHandle Unreleased(IntPtr ptr) => new MEOSHandle(ptr, static _ => { }, counted: false);

        /// <summary>Gives the value up without releasing it: a MEOS call took
        /// it (#MEOSObject.Relinquish). The owners it holds are let go.</summary>
        internal void Relinquish()
        {
            if (this.IsClosed)
            {
                return;
            }

            this.ReleaseKept();
            this.SetHandleAsInvalid();
        }

        /// <summary>Holds <paramref name="other"/> until this value is
        /// released.</summary>
        internal void Keep(MEOSHandle other)
        {
            bool added = false;
            other.DangerousAddRef(ref added);
            (this.kept ??= new List<MEOSHandle>()).Add(other);
        }

        /// <inheritdoc/>
        protected override bool ReleaseHandle()
        {
            this.release(this.handle);
            if (this.counted)
            {
                Interlocked.Increment(ref released);
            }

            this.ReleaseKept();
            return true;
        }

        private void ReleaseKept()
        {
            if (this.kept is not null)
            {
                foreach (MEOSHandle other in this.kept)
                {
                    other.DangerousRelease();
                }

                this.kept = null;
            }
        }
    }

    /// <summary>
    /// The owners of the values a call hands MEOS, held until the call returns
    /// (<see cref="SafeHandle.DangerousAddRef"/>): a value whose last use is
    /// reading its pointer may otherwise be collected, and its owner release
    /// it, while MEOS still reads it. Holding a disposed value raises
    /// <see cref="ObjectDisposedException"/> rather than handing MEOS freed
    /// memory.
    /// </summary>
    [System.CodeDom.Compiler.GeneratedCode("MEOS.NET.ObjectGen", "0.1.0")]
    internal readonly struct MEOSHold : IDisposable
    {
        private readonly MEOSHandle? first;
        private readonly MEOSHandle? second;
        private readonly MEOSHandle? third;
        private readonly MEOSHandle?[]? rest;

        private MEOSHold(MEOSHandle? first, MEOSHandle? second, MEOSHandle? third,
                         MEOSHandle?[]? rest)
        {
            this.first = first;
            this.second = second;
            this.third = third;
            this.rest = rest;
        }

        /// <summary>Holds the owner of one value.</summary>
        internal static MEOSHold Of(MEOSObject? a)
            => new MEOSHold(Add(a), null, null, null);

        /// <summary>Holds the owners of two values.</summary>
        internal static MEOSHold Of(MEOSObject? a, MEOSObject? b)
        {
            MEOSHandle? first = Add(a);
            try
            {
                return new MEOSHold(first, Add(b), null, null);
            }
            catch
            {
                first?.DangerousRelease();
                throw;
            }
        }

        /// <summary>Holds the owners of three values.</summary>
        internal static MEOSHold Of(MEOSObject? a, MEOSObject? b, MEOSObject? c)
        {
            MEOSHandle? first = Add(a);
            MEOSHandle? second = null;
            try
            {
                second = Add(b);
                return new MEOSHold(first, second, Add(c), null);
            }
            catch
            {
                second?.DangerousRelease();
                first?.DangerousRelease();
                throw;
            }
        }

        /// <summary>Holds the owners of every value given.</summary>
        internal static MEOSHold Of(MEOSObject?[] values)
        {
            var held = new MEOSHandle?[values.Length];
            int i = 0;
            try
            {
                for (; i < values.Length; i++)
                {
                    held[i] = Add(values[i]);
                }
            }
            catch
            {
                for (int j = 0; j < i; j++)
                {
                    held[j]?.DangerousRelease();
                }
                throw;
            }

            return new MEOSHold(null, null, null, held);
        }

        /// <summary>Lets go of every owner held.</summary>
        public void Dispose()
        {
            this.first?.DangerousRelease();
            this.second?.DangerousRelease();
            this.third?.DangerousRelease();
            if (this.rest is not null)
            {
                foreach (MEOSHandle? handle in this.rest)
                {
                    handle?.DangerousRelease();
                }
            }
        }

        private static MEOSHandle? Add(MEOSObject? value)
        {
            if (value is null)
            {
                return null;
            }

            bool added = false;
            value.Handle.DangerousAddRef(ref added);
            return value.Handle;
        }
    }
}
