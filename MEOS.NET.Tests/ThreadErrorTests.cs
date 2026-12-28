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

using MEOS.NET.Exceptions;
using MEOS.NET.Functions;

namespace MEOS.NET.Tests
{
    /// <summary>
    /// An error MEOS raises reaches the thread whose call raised it, and no other:
    /// of two threads calling at once, the one passing valid text raises nothing and
    /// the one passing invalid text raises at each call.
    /// </summary>
    [TestClass]
    public class ThreadErrorTests : MeosTest
    {
        private const int Calls = 200_000;

        private static int CountRaised(string text)
        {
            int raised = 0;
            for (int i = 0; i < Calls; i++)
            {
                try
                {
                    Meos.MeosFree(Meos.FloatspanIn(text));
                }
                catch (MeosException)
                {
                    raised++;
                }
            }

            return raised;
        }

        [TestMethod]
        public void AnErrorReachesTheThreadWhoseCallRaisedIt()
        {
            int valid = -1, invalid = -1;
            var passing = new Thread(() => valid = CountRaised("[1, 2]"));
            var failing = new Thread(() => invalid = CountRaised("nonsense"));

            passing.Start();
            failing.Start();
            passing.Join();
            failing.Join();

            Assert.AreEqual(0, valid);
            Assert.AreEqual(Calls, invalid);
        }
    }
}
