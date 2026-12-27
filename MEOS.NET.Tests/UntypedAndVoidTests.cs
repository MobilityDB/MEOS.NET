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

using System.Runtime.InteropServices;
using MEOS.NET.Functions;
using MEOS.NET.Types;

namespace MEOS.NET.Tests
{
    /// <summary>
    /// A function MEOS states nothing about the pointee of stays in the flat
    /// layer, taking the pointer of the value the caller means; a function that
    /// answers nothing is a method, called for what it does.
    /// </summary>
    [TestClass]
    public class UntypedAndVoidTests : MeosTest
    {
        [TestMethod]
        public void AnArrayTakesTheValuesItIsGivenAsPointers()
        {
            // `meos_array_add` states nothing about the pointee: an array of
            // fixed-size elements copies its element size from the pointer.
            MeosArray? array = MeosArray.Create(sizeof(long));

            Assert.IsNotNull(array);

            IntPtr value = Marshal.AllocHGlobal(sizeof(long));
            try
            {
                Marshal.WriteInt64(value, 42);
                Meos.MeosArrayAdd(array!.Ptr, value);
            }
            finally
            {
                Marshal.FreeHGlobal(value);
            }

            Assert.AreEqual(1, array.Count());
            Assert.AreEqual(42L, Marshal.ReadInt64(Meos.MeosArrayGet(array.Ptr, 0)));
        }

        [TestMethod]
        public void ClearingTheSchemaCacheIsAMethodThatAnswersNothing()
        {
            // `meos_pc_schema_clear()` answers nothing and is called for what
            // it does; a cleared cache holds no schema, and MEOS says so by
            // raising rather than by answering null. MEOS keeps the schema it
            // answers, so the flat layer answers it.
            PCSchema.Clear();

            Assert.ThrowsException<MEOS.NET.Exceptions.MeosInternalErrorException>(
                () => Meos.MeosPcSchema(1));
        }
    }
}
