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

// Port of meos/examples/geo_inout.c, whose #main it mirrors: writes a point,
// a linestring and a polygon in WKT, GeoJSON and HexEWKB, reads each back and
// checks it is the same geometry.

using MEOS.NET.Functions;
using MEOS.NET.Lifecycle;

namespace MEOS.NET.Examples
{
    public static class GeoInout
    {
        private record Geo(string Name, string Wkt, IntPtr Gs, string Text, string Geojson, string Hexwkb);

        public static int Run()
        {
            // The zone of the process, as meos_initialize takes it
            MEOSLifecycle.Initialize(string.Empty);

            var geos = new List<Geo>();
            foreach ((string name, string wkt) in new[]
            {
                ("Point", "POINT(1 1)"),
                ("Linestring", "Linestring(1 1,2 2,1 1)"),
                ("Polygon", "Polygon((1 1,1 2,2 2,2 1,1 1))"),
            })
            {
                IntPtr gs = Meos.GeoFromText(wkt, 4326);
                geos.Add(new Geo(name, wkt, gs, Meos.GeoAsText(gs, 6), Meos.GeoAsGeojson(gs, 1, 6, null!),
                    Meos.GeoAsHexewkb(gs, Meos.WKB_XDR)));
            }

            // Read the WKT back in the SRID WKT does not state
            foreach (Geo g in geos)
            {
                if (!Meos.GeoSame(g.Gs, Meos.GeoFromText(g.Text, 4326)))
                {
                    Console.Write($"ERROR: Distinct input and output geometries in WKT\n{g.Wkt}\n{g.Text}\n");
                }
            }
            foreach (Geo g in geos)
            {
                if (!Meos.GeoSame(g.Gs, Meos.GeoFromGeojson(g.Geojson)))
                {
                    Console.Write($"ERROR: Distinct input and output geometries in GeoJSON\n{g.Wkt}\n{g.Geojson}\n");
                }
            }
            foreach (Geo g in geos)
            {
                if (!Meos.GeoSame(g.Gs, Meos.GeomFromHexewkb(g.Hexwkb)))
                {
                    Console.Write($"ERROR: Distinct input and output geometries in HexEWKB\n{g.Wkt}\n{g.Hexwkb}\n");
                }
            }

            foreach (Geo g in geos)
            {
                // The rule of the C program, one dash shorter than its title
                string rule = new('-', g.Name.Length + 3);
                Console.Write($"\n{rule}\n| {g.Name} |\n{rule}\n\n" +
                    $"WKT:\n----\n{g.Wkt}\n\n" +
                    $"Text:\n-----\n{g.Text}\n\n" +
                    $"GeoJSON:\n--------\n{g.Geojson}\n" +
                    $"HexWKB:\n-------\n{g.Hexwkb}\n");
            }

            MEOSLifecycle.Terminate();
            return 0;
        }
    }
}
