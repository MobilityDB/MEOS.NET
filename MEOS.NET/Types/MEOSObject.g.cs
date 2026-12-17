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

namespace MEOS.NET.Types
{
    /// <summary>
    /// A MEOS value: the pointer every generated method forwards to the C API,
    /// and the owner releasing the memory behind it (<see cref="MEOSHandle"/>).
    /// </summary>
    /// <remarks>
    /// MEOS allocates every value it answers with the C allocator, which the .NET
    /// collector cannot see. The owner releases the value when <see cref="Dispose"/>
    /// is called or, failing that, once no object holds the owner any more. A value
    /// read as another class is the same object, by a C# cast, and values MEOS
    /// answers in one block share the owner of the block, so a value is released
    /// once however many objects stand for it.
    /// </remarks>
    [System.CodeDom.Compiler.GeneratedCode("MEOS.NET.ObjectGen", "0.1.0")]
    public abstract class MEOSObject : IDisposable
    {
        /// <summary>The MEOS value this object holds, for the functions on
        /// <see cref="MEOS.NET.Functions.Meos"/> that take it. It is valid while
        /// this object is reachable and not disposed; a caller handing it to MEOS
        /// keeps the object alive across the call (<see cref="GC.KeepAlive"/>).</summary>
        public IntPtr Ptr { get; }

        /// <summary>The owner of the value, which every object standing for it
        /// shares.</summary>
        internal MEOSHandle Handle { get; }

        /// <summary>The value at <paramref name="ptr"/>, owned by
        /// <paramref name="owner"/>, or by a new owner releasing it with the C
        /// allocator's free (<see cref="MEOSHandle.FreeWithC"/>) where none is
        /// given: a class stating its own release passes the owner it makes.</summary>
        internal MEOSObject(IntPtr ptr, MEOSHandle? owner)
        {
            this.Ptr = ptr;
            this.Handle = owner ?? new MEOSHandle(ptr, MEOSHandle.FreeWithC);
        }

        /// <summary>Releases the MEOS value now rather than once no object holds
        /// it; every object sharing its owner is unusable afterwards. A call
        /// MEOS is still making on the value keeps it until the call returns,
        /// and a second Dispose does nothing.</summary>
        public void Dispose() => this.Handle.Dispose();

        /// <summary><paramref name="value"/>, its owner holding the owners of
        /// <paramref name="kept"/> until it is released: a cursor reads the tree
        /// it was opened on until it is closed.</summary>
        internal static T? Keeping<T>(T? value, MEOSObject?[] kept) where T : MEOSObject
        {
            if (value is not null)
            {
                foreach (MEOSObject? other in kept)
                {
                    if (other is not null)
                    {
                        value.Handle.Keep(other.Handle);
                    }
                }
            }

            return value;
        }

        /// <summary>Gives up the values a MEOS call took: the call freed them
        /// (a parameter the catalog states <c>freed</c>) or its answer replaces
        /// them (<c>replaced</c>), so their owners no longer release them, and
        /// every object sharing such an owner is unusable afterwards.</summary>
        internal static void Relinquish(params MEOSObject?[] taken)
        {
            foreach (MEOSObject? value in taken)
            {
                value?.Handle.Relinquish();
            }
        }
    }
}
