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
    /// <summary>A georeferenced raster of one or more bands, the value every raster accessor, clip, warp and polygonization takes. MEOS registers it in no enum, so it names no temptype.</summary>
    [System.CodeDom.Compiler.GeneratedCode("MEOS.NET.ObjectGen", "0.1.0")]
    public class Raster : Value
    {
        /// <summary>The value at <paramref name="ptr"/>, owned by
        /// <paramref name="owner"/>, or by a new owner releasing it with
        /// <c>meos_free</c> where none is given.</summary>
        internal Raster(IntPtr ptr, MEOSHandle? owner = null)
            : base(ptr, owner ?? new MEOSHandle(ptr, static p => Meos.MeosFree(p))) { }

        public Raster? Add(double d)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapRaster(Meos.AddRasterFloat(this.Ptr, d));
        }

        public Raster? Add(Raster rast2)
        {
            using var _held = MEOSHold.Of(this, rast2);

            return MEOSFactory.WrapRaster(Meos.AddRasterRaster(this.Ptr, rast2?.Ptr ?? IntPtr.Zero));
        }

        public Raster? AddBand(int index, string pixeltype, double initialvalue, double nodataval, bool has_nodata)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapRaster(Meos.RasterAddBand(this.Ptr, index, pixeltype, initialvalue, nodataval, has_nodata));
        }

        public Raster? AddBandRaster(Raster fromrast, int fromband, int toindex)
        {
            using var _held = MEOSHold.Of(this, fromrast);

            return MEOSFactory.WrapRaster(Meos.RasterAddBandRaster(this.Ptr, fromrast?.Ptr ?? IntPtr.Zero, fromband, toindex));
        }

        public byte[]? AsBinary(byte variant)
        {
            using var _held = MEOSHold.Of(this);

            IntPtr _size_out = Marshal.AllocHGlobal(sizeof(long));
            try
            {
                IntPtr _bytes = Meos.RasterAsWkb(this.Ptr, variant, _size_out);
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

        public string AsCoverageJSON()
        {
            using var _held = MEOSHold.Of(this);

            return Meos.RasterAsCoveragejson(this.Ptr);
        }

        public byte[]? AsGdal(string format, Text?[]? options, int srid)
        {
            using var _held = MEOSHold.Of([this, .. options ?? []]);

            IntPtr[]? _optionsValues = options is null ? null : new IntPtr[options.Length];
            for (int i = 0; i < (options?.Length ?? 0); i++)
            {
                _optionsValues![i] = options![i]?.Ptr ?? IntPtr.Zero;
            }

            GCHandle _options = GCHandle.Alloc(_optionsValues, GCHandleType.Pinned);
            IntPtr _size_out = Marshal.AllocHGlobal(sizeof(long));
            try
            {
                IntPtr _bytes = Meos.RasterAsGdal(this.Ptr, format, _options.AddrOfPinnedObject(), (options?.Length ?? 0), srid, _size_out);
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
                _options.Free();
                Marshal.FreeHGlobal(_size_out);
            }
        }

        public string AsHexWKB(byte variant)
        {
            using var _held = MEOSHold.Of(this);

            return Meos.RasterAsHexwkb(this.Ptr, variant);
        }

        public byte[]? AsJPEG(Text?[]? options)
        {
            using var _held = MEOSHold.Of([this, .. options ?? []]);

            IntPtr[]? _optionsValues = options is null ? null : new IntPtr[options.Length];
            for (int i = 0; i < (options?.Length ?? 0); i++)
            {
                _optionsValues![i] = options![i]?.Ptr ?? IntPtr.Zero;
            }

            GCHandle _options = GCHandle.Alloc(_optionsValues, GCHandleType.Pinned);
            IntPtr _size_out = Marshal.AllocHGlobal(sizeof(long));
            try
            {
                IntPtr _bytes = Meos.RasterAsJpeg(this.Ptr, _options.AddrOfPinnedObject(), (options?.Length ?? 0), _size_out);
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
                _options.Free();
                Marshal.FreeHGlobal(_size_out);
            }
        }

        public byte[]? AsPNG(Text?[]? options)
        {
            using var _held = MEOSHold.Of([this, .. options ?? []]);

            IntPtr[]? _optionsValues = options is null ? null : new IntPtr[options.Length];
            for (int i = 0; i < (options?.Length ?? 0); i++)
            {
                _optionsValues![i] = options![i]?.Ptr ?? IntPtr.Zero;
            }

            GCHandle _options = GCHandle.Alloc(_optionsValues, GCHandleType.Pinned);
            IntPtr _size_out = Marshal.AllocHGlobal(sizeof(long));
            try
            {
                IntPtr _bytes = Meos.RasterAsPng(this.Ptr, _options.AddrOfPinnedObject(), (options?.Length ?? 0), _size_out);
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
                _options.Free();
                Marshal.FreeHGlobal(_size_out);
            }
        }

        public byte[]? AsTIFF(Text?[]? options, int srid)
        {
            using var _held = MEOSHold.Of([this, .. options ?? []]);

            IntPtr[]? _optionsValues = options is null ? null : new IntPtr[options.Length];
            for (int i = 0; i < (options?.Length ?? 0); i++)
            {
                _optionsValues![i] = options![i]?.Ptr ?? IntPtr.Zero;
            }

            GCHandle _options = GCHandle.Alloc(_optionsValues, GCHandleType.Pinned);
            IntPtr _size_out = Marshal.AllocHGlobal(sizeof(long));
            try
            {
                IntPtr _bytes = Meos.RasterAsTiff(this.Ptr, _options.AddrOfPinnedObject(), (options?.Length ?? 0), srid, _size_out);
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
                _options.Free();
                Marshal.FreeHGlobal(_size_out);
            }
        }

        public bool BandHasNoDataValue(int band)
        {
            using var _held = MEOSHold.Of(this);

            return Meos.RasterBandHasNodataValue(this.Ptr, band);
        }

        public double? BandNoDataValue(int band)
        {
            using var _held = MEOSHold.Of(this);

            IntPtr _result = Marshal.AllocHGlobal(8);
            try
            {
                if (!Meos.RasterBandNodataValue(this.Ptr, band, _result))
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

        public string BandPixelType(int band)
        {
            using var _held = MEOSHold.Of(this);

            return Meos.RasterBandPixelType(this.Ptr, band);
        }

        public byte[]? BandPixels(int band)
        {
            using var _held = MEOSHold.Of(this);

            IntPtr _size_out = Marshal.AllocHGlobal(sizeof(long));
            try
            {
                IntPtr _bytes = Meos.RasterBandPixels(this.Ptr, band, _size_out);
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

        public Raster? Clip(int[]? bands, Geo gs, double[]? nodata, bool crop, bool touched)
        {
            using var _held = MEOSHold.Of(this, gs);

            GCHandle _bands = GCHandle.Alloc(bands, GCHandleType.Pinned);
            GCHandle _nodata = GCHandle.Alloc(nodata, GCHandleType.Pinned);
            try
            {
                return MEOSFactory.WrapRaster(Meos.RasterClip(this.Ptr, _bands.AddrOfPinnedObject(), (bands?.Length ?? 0), gs?.Ptr ?? IntPtr.Zero, _nodata.AddrOfPinnedObject(), (nodata?.Length ?? 0), crop, touched));
            }
            finally
            {
                _bands.Free();
                _nodata.Free();
            }
        }

        public Raster? Copy()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapRaster(Meos.RasterCopy(this.Ptr));
        }

        public Raster? Div(double d)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapRaster(Meos.DivRasterFloat(this.Ptr, d));
        }

        public Raster? Div(Raster rast2)
        {
            using var _held = MEOSHold.Of(this, rast2);

            return MEOSFactory.WrapRaster(Meos.DivRasterRaster(this.Ptr, rast2?.Ptr ?? IntPtr.Zero));
        }

        public List<GeomVal> DumpAsPolygons(int band, bool exclude_nodata)
        {
            using var _held = MEOSHold.Of(this);

            var _answered = Meos.RasterDumpAsPolygons(this.Ptr, band, exclude_nodata);

            var _p0 = GeomVal.FromAnswer(_answered, (array, count) => Meos.GeomvalArrFree(array, count));
            var _rows = new List<GeomVal>(_p0.Length);
            for (int _i = 0; _i < _p0.Length; _i++)
            {
                _rows.Add(new GeomVal(_p0[_i].Geom, _p0[_i].Val));
            }

            return _rows;
        }

        public double?[] DumpValues(int band, bool exclude_nodata)
        {
            using var _held = MEOSHold.Of(this);

            var _answered = Meos.RasterDumpValues(this.Ptr, band, exclude_nodata);

            return _answered.Item1.Select((v, i) => i < _answered.Item2.Length && _answered.Item2[i] ? (double?) null : v).ToArray();
        }

        public uint Hash()
        {
            using var _held = MEOSHold.Of(this);

            return Meos.RasterHash(this.Ptr);
        }

        public ulong HashExtended(ulong seed)
        {
            using var _held = MEOSHold.Of(this);

            return Meos.RasterHashExtended(this.Ptr, seed);
        }

        public int Height()
        {
            using var _held = MEOSHold.Of(this);

            return Meos.RasterHeight(this.Ptr);
        }

        public Raster? MapAlgebra(int band, string stat, string pixeltype, string extenttype, Raster? customextent, int distancex, int distancey)
        {
            using var _held = MEOSHold.Of(this, customextent);

            return MEOSFactory.WrapRaster(Meos.RasterMapAlgebra(this.Ptr, band, stat, pixeltype, extenttype, customextent?.Ptr ?? IntPtr.Zero, distancex, distancey));
        }

        public int MemSize()
        {
            using var _held = MEOSHold.Of(this);

            return Meos.RasterMemSize(this.Ptr);
        }

        public Raster? Mul(double d)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapRaster(Meos.MulRasterFloat(this.Ptr, d));
        }

        public Raster? Mul(Raster rast2)
        {
            using var _held = MEOSHold.Of(this, rast2);

            return MEOSFactory.WrapRaster(Meos.MulRasterRaster(this.Ptr, rast2?.Ptr ?? IntPtr.Zero));
        }

        public string NotSameAlignmentReason(Raster rast2)
        {
            using var _held = MEOSHold.Of(this, rast2);

            return Meos.RasterNotSameAlignmentReason(this.Ptr, rast2?.Ptr ?? IntPtr.Zero);
        }

        public int NumBands()
        {
            using var _held = MEOSHold.Of(this);

            return Meos.RasterNumBands(this.Ptr);
        }

        public List<PixelAsPoints> PixelAsPoints(int band, bool exclude_nodata)
        {
            using var _held = MEOSHold.Of(this);

            var _answered = Meos.RasterPixelAsPoints(this.Ptr, band, exclude_nodata);

            var _p0 = Pixel.FromAnswer(_answered, (array, count) => Meos.PixelArrFree(array, count));
            var _rows = new List<PixelAsPoints>(_p0.Length);
            for (int _i = 0; _i < _p0.Length; _i++)
            {
                _rows.Add(new PixelAsPoints(_p0[_i].Geom, _p0[_i].Value, _p0[_i].X, _p0[_i].Y));
            }

            return _rows;
        }

        public Raster? Reclass(int band, string expr, string pixeltype, bool has_nodata, double nodataval)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapRaster(Meos.RasterReclass(this.Ptr, band, expr, pixeltype, has_nodata, nodataval));
        }

        public Raster? Rescale(double scale_x, double scale_y, string algorithm, double max_err)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapRaster(Meos.RasterRescale(this.Ptr, scale_x, scale_y, algorithm, max_err));
        }

        public int SRID()
        {
            using var _held = MEOSHold.Of(this);

            return Meos.RasterSrid(this.Ptr);
        }

        public bool SameAlignment(Raster rast2)
        {
            using var _held = MEOSHold.Of(this, rast2);

            return Meos.RasterSameAlignment(this.Ptr, rast2?.Ptr ?? IntPtr.Zero);
        }

        public double ScaleX()
        {
            using var _held = MEOSHold.Of(this);

            return Meos.RasterScaleX(this.Ptr);
        }

        public double ScaleY()
        {
            using var _held = MEOSHold.Of(this);

            return Meos.RasterScaleY(this.Ptr);
        }

        public Raster? SetValues(int band, int x, int y, double?[,] values, bool?[,]? noset, bool keepnodata)
        {
            using var _held = MEOSHold.Of(this);

            IntPtr _values = Marshal.AllocHGlobal(Math.Max(8 * values.Length, 1));
            IntPtr _nodata = Marshal.AllocHGlobal(Math.Max(values.Length, 1));
            int _valuesAt = 0;
            foreach (double? _x in values)
            {
                Marshal.WriteInt64(_values, _valuesAt * 8, BitConverter.DoubleToInt64Bits(_x ?? default));
                Marshal.WriteByte(_nodata, _valuesAt, (byte) (_x is null ? 1 : 0));
                _valuesAt++;
            }

            IntPtr _noset = noset is null ? IntPtr.Zero : Marshal.AllocHGlobal(Math.Max(1 * (noset?.Length ?? 0), 1));
            if (noset is not null)
            {
                int _nosetAt = 0;
                foreach (bool? _x in noset)
                {
                    Marshal.WriteByte(_noset, _nosetAt * 1, (byte) ((_x ?? false) ? 1 : 0));
                    _nosetAt++;
                }
            }

            try
            {
                return MEOSFactory.WrapRaster(Meos.RasterSetValues(this.Ptr, band, x, y, values.GetLength(1), values.GetLength(0), _values, _nodata, _noset, (noset?.GetLength(1) ?? 0), (noset?.GetLength(0) ?? 0), values.Length, keepnodata));
            }
            finally
            {
                Marshal.FreeHGlobal(_values);
                Marshal.FreeHGlobal(_nodata);
                Marshal.FreeHGlobal(_noset);
            }
        }

        public double SkewX()
        {
            using var _held = MEOSHold.Of(this);

            return Meos.RasterSkewX(this.Ptr);
        }

        public double SkewY()
        {
            using var _held = MEOSHold.Of(this);

            return Meos.RasterSkewY(this.Ptr);
        }

        public Raster? Slope(int band, Raster? customextent, string pixeltype, string units, double scale, bool interpolate_nodata)
        {
            using var _held = MEOSHold.Of(this, customextent);

            return MEOSFactory.WrapRaster(Meos.RasterSlope(this.Ptr, band, customextent?.Ptr ?? IntPtr.Zero, pixeltype, units, scale, interpolate_nodata));
        }

        public Raster? Sub(double d)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapRaster(Meos.SubRasterFloat(this.Ptr, d));
        }

        public Raster? Sub(Raster rast2)
        {
            using var _held = MEOSHold.Of(this, rast2);

            return MEOSFactory.WrapRaster(Meos.SubRasterRaster(this.Ptr, rast2?.Ptr ?? IntPtr.Zero));
        }

        public BandStats? SummaryStats(int band, bool exclude_nodata)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapBandStats(Meos.RasterSummaryStats(this.Ptr, band, exclude_nodata));
        }

        public STBox? ToStbox()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapSTBox(Meos.RasterToStbox(this.Ptr));
        }

        public Raster? Tpi(int band, Raster? customextent, string pixeltype, bool interpolate_nodata)
        {
            using var _held = MEOSHold.Of(this, customextent);

            return MEOSFactory.WrapRaster(Meos.RasterTpi(this.Ptr, band, customextent?.Ptr ?? IntPtr.Zero, pixeltype, interpolate_nodata));
        }

        public Raster? Transform(int srid, string algorithm, double max_err, double scale_x, double scale_y)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapRaster(Meos.RasterTransform(this.Ptr, srid, algorithm, max_err, scale_x, scale_y));
        }

        public Raster? TransformPipeline(string pipelinestr, int srid, bool is_forward, string algorithm, double max_err, double scale_x, double scale_y)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapRaster(Meos.RasterTransformPipeline(this.Ptr, pipelinestr, srid, is_forward, algorithm, max_err, scale_x, scale_y));
        }

        public Raster? TransformRaster(Raster alignto, string algorithm, double max_err)
        {
            using var _held = MEOSHold.Of(this, alignto);

            return MEOSFactory.WrapRaster(Meos.RasterTransformRaster(this.Ptr, alignto?.Ptr ?? IntPtr.Zero, algorithm, max_err));
        }

        public Raster? Tri(int band, Raster? customextent, string pixeltype, bool interpolate_nodata)
        {
            using var _held = MEOSHold.Of(this, customextent);

            return MEOSFactory.WrapRaster(Meos.RasterTri(this.Ptr, band, customextent?.Ptr ?? IntPtr.Zero, pixeltype, interpolate_nodata));
        }

        public double UpperLeftX()
        {
            using var _held = MEOSHold.Of(this);

            return Meos.RasterUpperLeftX(this.Ptr);
        }

        public double UpperLeftY()
        {
            using var _held = MEOSHold.Of(this);

            return Meos.RasterUpperLeftY(this.Ptr);
        }

        public List<ValueCount> ValueCount(int band, bool exclude_nodata, double[]? searchvalues, double roundto)
        {
            using var _held = MEOSHold.Of(this);

            GCHandle _searchvalues = GCHandle.Alloc(searchvalues, GCHandleType.Pinned);
            try
            {
                var _answered = Meos.RasterValueCount(this.Ptr, band, exclude_nodata, _searchvalues.AddrOfPinnedObject(), (searchvalues?.Length ?? 0), roundto);

                var _p0 = MEOSConvert.ToStructArray<MEOS.NET.Structures.ValueCount>(_answered, true);
                var _rows = new List<ValueCount>(_p0.Length);
                for (int _i = 0; _i < _p0.Length; _i++)
                {
                    _rows.Add(new ValueCount(_p0[_i].value, _p0[_i].count));
                }

                return _rows;
            }
            finally
            {
                _searchvalues.Free();
            }
        }

        public uint ValueCountValue(int band, bool exclude_nodata, double searchvalue, double roundto)
        {
            using var _held = MEOSHold.Of(this);

            return Meos.RasterValueCountValue(this.Ptr, band, exclude_nodata, searchvalue, roundto);
        }

        public double ValuePercentValue(int band, bool exclude_nodata, double searchvalue, double roundto)
        {
            using var _held = MEOSHold.Of(this);

            return Meos.RasterValuePercentValue(this.Ptr, band, exclude_nodata, searchvalue, roundto);
        }

        public int Width()
        {
            using var _held = MEOSHold.Of(this);

            return Meos.RasterWidth(this.Ptr);
        }

        public static int? ATileValue(Temporal traj, RaQuet rq, Span vspan)
        {
            using var _held = MEOSHold.Of(traj, rq, vspan);

            return Meos.ArasterTileValue(traj?.Ptr ?? IntPtr.Zero, rq?.Ptr ?? IntPtr.Zero, vspan?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public static int? ATileValueArray(Temporal traj, RaQuet[] rqarr, Span vspan)
        {
            using var _held = MEOSHold.Of([traj, .. rqarr, vspan]);

            MEOSConvert.RefuseNull(rqarr);

            IntPtr[] _rqarrValues = new IntPtr[rqarr.Length];
            for (int i = 0; i < rqarr.Length; i++)
            {
                _rqarrValues[i] = rqarr[i].Ptr;
            }

            GCHandle _rqarr = GCHandle.Alloc(_rqarrValues, GCHandleType.Pinned);
            try
            {
                return Meos.ArasterTileValueArray(traj?.Ptr ?? IntPtr.Zero, _rqarr.AddrOfPinnedObject(), rqarr.Length, vspan?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
            }
            finally
            {
                _rqarr.Free();
            }
        }

        public static int? ATileValueSeries(Temporal traj, RaQuet[] rqarr, Span[] spans, Span vspan)
        {
            using var _held = MEOSHold.Of([traj, .. rqarr, .. spans, vspan]);

            if (rqarr.Length != spans.Length)
            {
                throw new ArgumentException(
                    "rqarr and spans are read in step, so they hold the same number of elements.");
            }

            MEOSConvert.RefuseNull(spans);

            MEOSConvert.RefuseNull(rqarr);

            IntPtr _spans = Marshal.AllocHGlobal(24 * Math.Max(spans.Length, 1));
            byte[] _spansValue = new byte[24];
            for (int i = 0; i < spans.Length; i++)
            {
                Marshal.Copy(spans[i].Ptr, _spansValue, 0, 24);
                Marshal.Copy(_spansValue, 0, IntPtr.Add(_spans, i * 24), 24);
            }

            IntPtr[] _rqarrValues = new IntPtr[rqarr.Length];
            for (int i = 0; i < rqarr.Length; i++)
            {
                _rqarrValues[i] = rqarr[i].Ptr;
            }

            GCHandle _rqarr = GCHandle.Alloc(_rqarrValues, GCHandleType.Pinned);
            try
            {
                return Meos.ArasterTileValueSeries(traj?.Ptr ?? IntPtr.Zero, _rqarr.AddrOfPinnedObject(), _spans, rqarr.Length, vspan?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
            }
            finally
            {
                Marshal.FreeHGlobal(_spans);
                _rqarr.Free();
            }
        }

        public static int? AValue(Temporal traj, Raster rast, int band, Span vspan)
        {
            using var _held = MEOSHold.Of(traj, rast, vspan);

            return Meos.ArasterValue(traj?.Ptr ?? IntPtr.Zero, rast?.Ptr ?? IntPtr.Zero, band, vspan?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public static int? AValueGdal(Temporal traj, string path, int band, Span vspan)
        {
            using var _held = MEOSHold.Of(traj, vspan);

            return Meos.ArasterValueGdal(traj?.Ptr ?? IntPtr.Zero, path, band, vspan?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public static int? AValueSeries(Temporal traj, Raster[] rasts, Span[] spans, int band, Span vspan)
        {
            using var _held = MEOSHold.Of([traj, .. rasts, .. spans, vspan]);

            if (rasts.Length != spans.Length)
            {
                throw new ArgumentException(
                    "rasts and spans are read in step, so they hold the same number of elements.");
            }

            MEOSConvert.RefuseNull(spans);

            MEOSConvert.RefuseNull(rasts);

            IntPtr _spans = Marshal.AllocHGlobal(24 * Math.Max(spans.Length, 1));
            byte[] _spansValue = new byte[24];
            for (int i = 0; i < spans.Length; i++)
            {
                Marshal.Copy(spans[i].Ptr, _spansValue, 0, 24);
                Marshal.Copy(_spansValue, 0, IntPtr.Add(_spans, i * 24), 24);
            }

            IntPtr[] _rastsValues = new IntPtr[rasts.Length];
            for (int i = 0; i < rasts.Length; i++)
            {
                _rastsValues[i] = rasts[i].Ptr;
            }

            GCHandle _rasts = GCHandle.Alloc(_rastsValues, GCHandleType.Pinned);
            try
            {
                return Meos.ArasterValueSeries(traj?.Ptr ?? IntPtr.Zero, _rasts.AddrOfPinnedObject(), _spans, rasts.Length, band, vspan?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
            }
            finally
            {
                Marshal.FreeHGlobal(_spans);
                _rasts.Free();
            }
        }

        public static int? AlwaysTileValue(Temporal traj, RaQuet rq, Span vspan)
        {
            using var _held = MEOSHold.Of(traj, rq, vspan);

            return Meos.ArasterTileValue(traj?.Ptr ?? IntPtr.Zero, rq?.Ptr ?? IntPtr.Zero, vspan?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public static int? AlwaysTileValueArray(Temporal traj, RaQuet[] rqarr, Span vspan)
        {
            using var _held = MEOSHold.Of([traj, .. rqarr, vspan]);

            MEOSConvert.RefuseNull(rqarr);

            IntPtr[] _rqarrValues = new IntPtr[rqarr.Length];
            for (int i = 0; i < rqarr.Length; i++)
            {
                _rqarrValues[i] = rqarr[i].Ptr;
            }

            GCHandle _rqarr = GCHandle.Alloc(_rqarrValues, GCHandleType.Pinned);
            try
            {
                return Meos.ArasterTileValueArray(traj?.Ptr ?? IntPtr.Zero, _rqarr.AddrOfPinnedObject(), rqarr.Length, vspan?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
            }
            finally
            {
                _rqarr.Free();
            }
        }

        public static int? AlwaysTileValueSeries(Temporal traj, RaQuet[] rqarr, Span[] spans, Span vspan)
        {
            using var _held = MEOSHold.Of([traj, .. rqarr, .. spans, vspan]);

            if (rqarr.Length != spans.Length)
            {
                throw new ArgumentException(
                    "rqarr and spans are read in step, so they hold the same number of elements.");
            }

            MEOSConvert.RefuseNull(spans);

            MEOSConvert.RefuseNull(rqarr);

            IntPtr _spans = Marshal.AllocHGlobal(24 * Math.Max(spans.Length, 1));
            byte[] _spansValue = new byte[24];
            for (int i = 0; i < spans.Length; i++)
            {
                Marshal.Copy(spans[i].Ptr, _spansValue, 0, 24);
                Marshal.Copy(_spansValue, 0, IntPtr.Add(_spans, i * 24), 24);
            }

            IntPtr[] _rqarrValues = new IntPtr[rqarr.Length];
            for (int i = 0; i < rqarr.Length; i++)
            {
                _rqarrValues[i] = rqarr[i].Ptr;
            }

            GCHandle _rqarr = GCHandle.Alloc(_rqarrValues, GCHandleType.Pinned);
            try
            {
                return Meos.ArasterTileValueSeries(traj?.Ptr ?? IntPtr.Zero, _rqarr.AddrOfPinnedObject(), _spans, rqarr.Length, vspan?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
            }
            finally
            {
                Marshal.FreeHGlobal(_spans);
                _rqarr.Free();
            }
        }

        public static int? AlwaysValue(Temporal traj, Raster rast, int band, Span vspan)
        {
            using var _held = MEOSHold.Of(traj, rast, vspan);

            return Meos.ArasterValue(traj?.Ptr ?? IntPtr.Zero, rast?.Ptr ?? IntPtr.Zero, band, vspan?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public static int? AlwaysValueGdal(Temporal traj, string path, int band, Span vspan)
        {
            using var _held = MEOSHold.Of(traj, vspan);

            return Meos.ArasterValueGdal(traj?.Ptr ?? IntPtr.Zero, path, band, vspan?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public static int? AlwaysValueSeries(Temporal traj, Raster[] rasts, Span[] spans, int band, Span vspan)
        {
            using var _held = MEOSHold.Of([traj, .. rasts, .. spans, vspan]);

            if (rasts.Length != spans.Length)
            {
                throw new ArgumentException(
                    "rasts and spans are read in step, so they hold the same number of elements.");
            }

            MEOSConvert.RefuseNull(spans);

            MEOSConvert.RefuseNull(rasts);

            IntPtr _spans = Marshal.AllocHGlobal(24 * Math.Max(spans.Length, 1));
            byte[] _spansValue = new byte[24];
            for (int i = 0; i < spans.Length; i++)
            {
                Marshal.Copy(spans[i].Ptr, _spansValue, 0, 24);
                Marshal.Copy(_spansValue, 0, IntPtr.Add(_spans, i * 24), 24);
            }

            IntPtr[] _rastsValues = new IntPtr[rasts.Length];
            for (int i = 0; i < rasts.Length; i++)
            {
                _rastsValues[i] = rasts[i].Ptr;
            }

            GCHandle _rasts = GCHandle.Alloc(_rastsValues, GCHandleType.Pinned);
            try
            {
                return Meos.ArasterValueSeries(traj?.Ptr ?? IntPtr.Zero, _rasts.AddrOfPinnedObject(), _spans, rasts.Length, band, vspan?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
            }
            finally
            {
                Marshal.FreeHGlobal(_spans);
                _rasts.Free();
            }
        }

        public static Temporal? AtValue(Temporal traj, Raster rast, int band, Span vspan)
        {
            using var _held = MEOSHold.Of(traj, rast, vspan);

            return MEOSFactory.WrapTemporal(Meos.RasterAtValue(traj?.Ptr ?? IntPtr.Zero, rast?.Ptr ?? IntPtr.Zero, band, vspan?.Ptr ?? IntPtr.Zero));
        }

        public static Temporal? AtValueGdal(Temporal traj, string path, int band, Span vspan)
        {
            using var _held = MEOSHold.Of(traj, vspan);

            return MEOSFactory.WrapTemporal(Meos.RasterAtValueGdal(traj?.Ptr ?? IntPtr.Zero, path, band, vspan?.Ptr ?? IntPtr.Zero));
        }

        public static Temporal? AtValueSeries(Temporal traj, Raster[] rasts, Span[] spans, int band, Span vspan)
        {
            using var _held = MEOSHold.Of([traj, .. rasts, .. spans, vspan]);

            if (rasts.Length != spans.Length)
            {
                throw new ArgumentException(
                    "rasts and spans are read in step, so they hold the same number of elements.");
            }

            MEOSConvert.RefuseNull(spans);

            MEOSConvert.RefuseNull(rasts);

            IntPtr _spans = Marshal.AllocHGlobal(24 * Math.Max(spans.Length, 1));
            byte[] _spansValue = new byte[24];
            for (int i = 0; i < spans.Length; i++)
            {
                Marshal.Copy(spans[i].Ptr, _spansValue, 0, 24);
                Marshal.Copy(_spansValue, 0, IntPtr.Add(_spans, i * 24), 24);
            }

            IntPtr[] _rastsValues = new IntPtr[rasts.Length];
            for (int i = 0; i < rasts.Length; i++)
            {
                _rastsValues[i] = rasts[i].Ptr;
            }

            GCHandle _rasts = GCHandle.Alloc(_rastsValues, GCHandleType.Pinned);
            try
            {
                return MEOSFactory.WrapTemporal(Meos.RasterAtValueSeries(traj?.Ptr ?? IntPtr.Zero, _rasts.AddrOfPinnedObject(), _spans, rasts.Length, band, vspan?.Ptr ?? IntPtr.Zero));
            }
            finally
            {
                Marshal.FreeHGlobal(_spans);
                _rasts.Free();
            }
        }

        public static Raster? Div(double d, Raster rast)
        {
            using var _held = MEOSHold.Of(rast);

            return MEOSFactory.WrapRaster(Meos.DivFloatRaster(d, rast?.Ptr ?? IntPtr.Zero));
        }

        public static int? ETileValue(Temporal traj, RaQuet rq, Span vspan)
        {
            using var _held = MEOSHold.Of(traj, rq, vspan);

            return Meos.ErasterTileValue(traj?.Ptr ?? IntPtr.Zero, rq?.Ptr ?? IntPtr.Zero, vspan?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public static int? ETileValueArray(Temporal traj, RaQuet[] rqarr, Span vspan)
        {
            using var _held = MEOSHold.Of([traj, .. rqarr, vspan]);

            MEOSConvert.RefuseNull(rqarr);

            IntPtr[] _rqarrValues = new IntPtr[rqarr.Length];
            for (int i = 0; i < rqarr.Length; i++)
            {
                _rqarrValues[i] = rqarr[i].Ptr;
            }

            GCHandle _rqarr = GCHandle.Alloc(_rqarrValues, GCHandleType.Pinned);
            try
            {
                return Meos.ErasterTileValueArray(traj?.Ptr ?? IntPtr.Zero, _rqarr.AddrOfPinnedObject(), rqarr.Length, vspan?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
            }
            finally
            {
                _rqarr.Free();
            }
        }

        public static int? ETileValueSeries(Temporal traj, RaQuet[] rqarr, Span[] spans, Span vspan)
        {
            using var _held = MEOSHold.Of([traj, .. rqarr, .. spans, vspan]);

            if (rqarr.Length != spans.Length)
            {
                throw new ArgumentException(
                    "rqarr and spans are read in step, so they hold the same number of elements.");
            }

            MEOSConvert.RefuseNull(spans);

            MEOSConvert.RefuseNull(rqarr);

            IntPtr _spans = Marshal.AllocHGlobal(24 * Math.Max(spans.Length, 1));
            byte[] _spansValue = new byte[24];
            for (int i = 0; i < spans.Length; i++)
            {
                Marshal.Copy(spans[i].Ptr, _spansValue, 0, 24);
                Marshal.Copy(_spansValue, 0, IntPtr.Add(_spans, i * 24), 24);
            }

            IntPtr[] _rqarrValues = new IntPtr[rqarr.Length];
            for (int i = 0; i < rqarr.Length; i++)
            {
                _rqarrValues[i] = rqarr[i].Ptr;
            }

            GCHandle _rqarr = GCHandle.Alloc(_rqarrValues, GCHandleType.Pinned);
            try
            {
                return Meos.ErasterTileValueSeries(traj?.Ptr ?? IntPtr.Zero, _rqarr.AddrOfPinnedObject(), _spans, rqarr.Length, vspan?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
            }
            finally
            {
                Marshal.FreeHGlobal(_spans);
                _rqarr.Free();
            }
        }

        public static int? EValue(Temporal traj, Raster rast, int band, Span vspan)
        {
            using var _held = MEOSHold.Of(traj, rast, vspan);

            return Meos.ErasterValue(traj?.Ptr ?? IntPtr.Zero, rast?.Ptr ?? IntPtr.Zero, band, vspan?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public static int? EValueGdal(Temporal traj, string path, int band, Span vspan)
        {
            using var _held = MEOSHold.Of(traj, vspan);

            return Meos.ErasterValueGdal(traj?.Ptr ?? IntPtr.Zero, path, band, vspan?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public static int? EValueSeries(Temporal traj, Raster[] rasts, Span[] spans, int band, Span vspan)
        {
            using var _held = MEOSHold.Of([traj, .. rasts, .. spans, vspan]);

            if (rasts.Length != spans.Length)
            {
                throw new ArgumentException(
                    "rasts and spans are read in step, so they hold the same number of elements.");
            }

            MEOSConvert.RefuseNull(spans);

            MEOSConvert.RefuseNull(rasts);

            IntPtr _spans = Marshal.AllocHGlobal(24 * Math.Max(spans.Length, 1));
            byte[] _spansValue = new byte[24];
            for (int i = 0; i < spans.Length; i++)
            {
                Marshal.Copy(spans[i].Ptr, _spansValue, 0, 24);
                Marshal.Copy(_spansValue, 0, IntPtr.Add(_spans, i * 24), 24);
            }

            IntPtr[] _rastsValues = new IntPtr[rasts.Length];
            for (int i = 0; i < rasts.Length; i++)
            {
                _rastsValues[i] = rasts[i].Ptr;
            }

            GCHandle _rasts = GCHandle.Alloc(_rastsValues, GCHandleType.Pinned);
            try
            {
                return Meos.ErasterValueSeries(traj?.Ptr ?? IntPtr.Zero, _rasts.AddrOfPinnedObject(), _spans, rasts.Length, band, vspan?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
            }
            finally
            {
                Marshal.FreeHGlobal(_spans);
                _rasts.Free();
            }
        }

        public static int? EverTileValue(Temporal traj, RaQuet rq, Span vspan)
        {
            using var _held = MEOSHold.Of(traj, rq, vspan);

            return Meos.ErasterTileValue(traj?.Ptr ?? IntPtr.Zero, rq?.Ptr ?? IntPtr.Zero, vspan?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public static int? EverTileValueArray(Temporal traj, RaQuet[] rqarr, Span vspan)
        {
            using var _held = MEOSHold.Of([traj, .. rqarr, vspan]);

            MEOSConvert.RefuseNull(rqarr);

            IntPtr[] _rqarrValues = new IntPtr[rqarr.Length];
            for (int i = 0; i < rqarr.Length; i++)
            {
                _rqarrValues[i] = rqarr[i].Ptr;
            }

            GCHandle _rqarr = GCHandle.Alloc(_rqarrValues, GCHandleType.Pinned);
            try
            {
                return Meos.ErasterTileValueArray(traj?.Ptr ?? IntPtr.Zero, _rqarr.AddrOfPinnedObject(), rqarr.Length, vspan?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
            }
            finally
            {
                _rqarr.Free();
            }
        }

        public static int? EverTileValueSeries(Temporal traj, RaQuet[] rqarr, Span[] spans, Span vspan)
        {
            using var _held = MEOSHold.Of([traj, .. rqarr, .. spans, vspan]);

            if (rqarr.Length != spans.Length)
            {
                throw new ArgumentException(
                    "rqarr and spans are read in step, so they hold the same number of elements.");
            }

            MEOSConvert.RefuseNull(spans);

            MEOSConvert.RefuseNull(rqarr);

            IntPtr _spans = Marshal.AllocHGlobal(24 * Math.Max(spans.Length, 1));
            byte[] _spansValue = new byte[24];
            for (int i = 0; i < spans.Length; i++)
            {
                Marshal.Copy(spans[i].Ptr, _spansValue, 0, 24);
                Marshal.Copy(_spansValue, 0, IntPtr.Add(_spans, i * 24), 24);
            }

            IntPtr[] _rqarrValues = new IntPtr[rqarr.Length];
            for (int i = 0; i < rqarr.Length; i++)
            {
                _rqarrValues[i] = rqarr[i].Ptr;
            }

            GCHandle _rqarr = GCHandle.Alloc(_rqarrValues, GCHandleType.Pinned);
            try
            {
                return Meos.ErasterTileValueSeries(traj?.Ptr ?? IntPtr.Zero, _rqarr.AddrOfPinnedObject(), _spans, rqarr.Length, vspan?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
            }
            finally
            {
                Marshal.FreeHGlobal(_spans);
                _rqarr.Free();
            }
        }

        public static int? EverValue(Temporal traj, Raster rast, int band, Span vspan)
        {
            using var _held = MEOSHold.Of(traj, rast, vspan);

            return Meos.ErasterValue(traj?.Ptr ?? IntPtr.Zero, rast?.Ptr ?? IntPtr.Zero, band, vspan?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public static int? EverValueGdal(Temporal traj, string path, int band, Span vspan)
        {
            using var _held = MEOSHold.Of(traj, vspan);

            return Meos.ErasterValueGdal(traj?.Ptr ?? IntPtr.Zero, path, band, vspan?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public static int? EverValueSeries(Temporal traj, Raster[] rasts, Span[] spans, int band, Span vspan)
        {
            using var _held = MEOSHold.Of([traj, .. rasts, .. spans, vspan]);

            if (rasts.Length != spans.Length)
            {
                throw new ArgumentException(
                    "rasts and spans are read in step, so they hold the same number of elements.");
            }

            MEOSConvert.RefuseNull(spans);

            MEOSConvert.RefuseNull(rasts);

            IntPtr _spans = Marshal.AllocHGlobal(24 * Math.Max(spans.Length, 1));
            byte[] _spansValue = new byte[24];
            for (int i = 0; i < spans.Length; i++)
            {
                Marshal.Copy(spans[i].Ptr, _spansValue, 0, 24);
                Marshal.Copy(_spansValue, 0, IntPtr.Add(_spans, i * 24), 24);
            }

            IntPtr[] _rastsValues = new IntPtr[rasts.Length];
            for (int i = 0; i < rasts.Length; i++)
            {
                _rastsValues[i] = rasts[i].Ptr;
            }

            GCHandle _rasts = GCHandle.Alloc(_rastsValues, GCHandleType.Pinned);
            try
            {
                return Meos.ErasterValueSeries(traj?.Ptr ?? IntPtr.Zero, _rasts.AddrOfPinnedObject(), _spans, rasts.Length, band, vspan?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
            }
            finally
            {
                Marshal.FreeHGlobal(_spans);
                _rasts.Free();
            }
        }

        public static Raster? FromBinary(byte[] wkb)
        {
            GCHandle _wkb = GCHandle.Alloc(wkb, GCHandleType.Pinned);
            try
            {
                return MEOSFactory.WrapRaster(Meos.RasterFromWkb(_wkb.AddrOfPinnedObject(), (ulong) wkb.Length));
            }
            finally
            {
                _wkb.Free();
            }
        }

        public static Raster? FromGdal(byte[] data, int srid)
        {
            GCHandle _data = GCHandle.Alloc(data, GCHandleType.Pinned);
            try
            {
                return MEOSFactory.WrapRaster(Meos.RasterFromGdal(_data.AddrOfPinnedObject(), (ulong) data.Length, srid));
            }
            finally
            {
                _data.Free();
            }
        }

        public static Raster? FromHexWKB(string hexwkb)
            => MEOSFactory.WrapRaster(Meos.RasterFromHexwkb(hexwkb));

        public static Raster? Make(int width, int height, double upperleftx, double upperlefty, double scalex, double scaley, double skewx, double skewy, int srid, string pixeltype, double nodataval, bool has_nodata, byte[] pixels)
        {
            GCHandle _pixels = GCHandle.Alloc(pixels, GCHandleType.Pinned);
            try
            {
                return MEOSFactory.WrapRaster(Meos.RasterMake(width, height, upperleftx, upperlefty, scalex, scaley, skewx, skewy, srid, pixeltype, nodataval, has_nodata, _pixels.AddrOfPinnedObject(), (ulong) pixels.Length));
            }
            finally
            {
                _pixels.Free();
            }
        }

        public static Raster? MakeEmpty(int width, int height, double upperleftx, double upperlefty, double scalex, double scaley, double skewx, double skewy, int srid)
            => MEOSFactory.WrapRaster(Meos.RasterMakeEmpty(width, height, upperleftx, upperlefty, scalex, scaley, skewx, skewy, srid));

        public static Temporal? MinusValue(Temporal traj, Raster rast, int band, Span vspan)
        {
            using var _held = MEOSHold.Of(traj, rast, vspan);

            return MEOSFactory.WrapTemporal(Meos.RasterMinusValue(traj?.Ptr ?? IntPtr.Zero, rast?.Ptr ?? IntPtr.Zero, band, vspan?.Ptr ?? IntPtr.Zero));
        }

        public static Temporal? MinusValueGdal(Temporal traj, string path, int band, Span vspan)
        {
            using var _held = MEOSHold.Of(traj, vspan);

            return MEOSFactory.WrapTemporal(Meos.RasterMinusValueGdal(traj?.Ptr ?? IntPtr.Zero, path, band, vspan?.Ptr ?? IntPtr.Zero));
        }

        public static Temporal? MinusValueSeries(Temporal traj, Raster[] rasts, Span[] spans, int band, Span vspan)
        {
            using var _held = MEOSHold.Of([traj, .. rasts, .. spans, vspan]);

            if (rasts.Length != spans.Length)
            {
                throw new ArgumentException(
                    "rasts and spans are read in step, so they hold the same number of elements.");
            }

            MEOSConvert.RefuseNull(spans);

            MEOSConvert.RefuseNull(rasts);

            IntPtr _spans = Marshal.AllocHGlobal(24 * Math.Max(spans.Length, 1));
            byte[] _spansValue = new byte[24];
            for (int i = 0; i < spans.Length; i++)
            {
                Marshal.Copy(spans[i].Ptr, _spansValue, 0, 24);
                Marshal.Copy(_spansValue, 0, IntPtr.Add(_spans, i * 24), 24);
            }

            IntPtr[] _rastsValues = new IntPtr[rasts.Length];
            for (int i = 0; i < rasts.Length; i++)
            {
                _rastsValues[i] = rasts[i].Ptr;
            }

            GCHandle _rasts = GCHandle.Alloc(_rastsValues, GCHandleType.Pinned);
            try
            {
                return MEOSFactory.WrapTemporal(Meos.RasterMinusValueSeries(traj?.Ptr ?? IntPtr.Zero, _rasts.AddrOfPinnedObject(), _spans, rasts.Length, band, vspan?.Ptr ?? IntPtr.Zero));
            }
            finally
            {
                Marshal.FreeHGlobal(_spans);
                _rasts.Free();
            }
        }

        public static Raster? RasterUnion(Raster[] values, int band, string uniontype)
        {
            using var _held = MEOSHold.Of([.. values]);

            IntPtr _state = IntPtr.Zero;
            foreach (var _v in values)
            {
                if (_v is null)
                {
                    continue;
                }

                _state = Meos.RasterUnionTransfn(_state, _v?.Ptr ?? IntPtr.Zero, band, uniontype);
            }

            return MEOSFactory.WrapRaster(Meos.RasterUnionFinalfn(_state));
        }

        public static bool SameAlignmentAgg(Raster[] values)
        {
            using var _held = MEOSHold.Of([.. values]);

            IntPtr _state = IntPtr.Zero;
            foreach (var _v in values)
            {
                if (_v is null)
                {
                    continue;
                }

                _state = Meos.RasterSameAlignmentTransfn(_state, _v?.Ptr ?? IntPtr.Zero);
            }

            return Meos.RasterSameAlignmentFinalfn(_state);
        }

        public static Raster? Sub(double d, Raster rast)
        {
            using var _held = MEOSHold.Of(rast);

            return MEOSFactory.WrapRaster(Meos.SubFloatRaster(d, rast?.Ptr ?? IntPtr.Zero));
        }

        public static BandStats? SummaryStatsAgg(Raster[] values, int band, bool exclude_nodata)
        {
            using var _held = MEOSHold.Of([.. values]);

            IntPtr _state = IntPtr.Zero;
            foreach (var _v in values)
            {
                if (_v is null)
                {
                    continue;
                }

                _state = Meos.RasterSummaryStatsTransfn(_state, _v?.Ptr ?? IntPtr.Zero, band, exclude_nodata);
            }

            return MEOSFactory.WrapBandStats(Meos.RasterSummaryStatsFinalfn(_state));
        }

        public static Temporal? TileAtValue(Temporal traj, RaQuet rq, Span vspan)
        {
            using var _held = MEOSHold.Of(traj, rq, vspan);

            return MEOSFactory.WrapTemporal(Meos.RasterTileAtValue(traj?.Ptr ?? IntPtr.Zero, rq?.Ptr ?? IntPtr.Zero, vspan?.Ptr ?? IntPtr.Zero));
        }

        public static Temporal? TileAtValueArray(Temporal traj, RaQuet[] rqarr, Span vspan)
        {
            using var _held = MEOSHold.Of([traj, .. rqarr, vspan]);

            MEOSConvert.RefuseNull(rqarr);

            IntPtr[] _rqarrValues = new IntPtr[rqarr.Length];
            for (int i = 0; i < rqarr.Length; i++)
            {
                _rqarrValues[i] = rqarr[i].Ptr;
            }

            GCHandle _rqarr = GCHandle.Alloc(_rqarrValues, GCHandleType.Pinned);
            try
            {
                return MEOSFactory.WrapTemporal(Meos.RasterTileAtValueArray(traj?.Ptr ?? IntPtr.Zero, _rqarr.AddrOfPinnedObject(), rqarr.Length, vspan?.Ptr ?? IntPtr.Zero));
            }
            finally
            {
                _rqarr.Free();
            }
        }

        public static Temporal? TileAtValueSeries(Temporal traj, RaQuet[] rqarr, Span[] spans, Span vspan)
        {
            using var _held = MEOSHold.Of([traj, .. rqarr, .. spans, vspan]);

            if (rqarr.Length != spans.Length)
            {
                throw new ArgumentException(
                    "rqarr and spans are read in step, so they hold the same number of elements.");
            }

            MEOSConvert.RefuseNull(spans);

            MEOSConvert.RefuseNull(rqarr);

            IntPtr _spans = Marshal.AllocHGlobal(24 * Math.Max(spans.Length, 1));
            byte[] _spansValue = new byte[24];
            for (int i = 0; i < spans.Length; i++)
            {
                Marshal.Copy(spans[i].Ptr, _spansValue, 0, 24);
                Marshal.Copy(_spansValue, 0, IntPtr.Add(_spans, i * 24), 24);
            }

            IntPtr[] _rqarrValues = new IntPtr[rqarr.Length];
            for (int i = 0; i < rqarr.Length; i++)
            {
                _rqarrValues[i] = rqarr[i].Ptr;
            }

            GCHandle _rqarr = GCHandle.Alloc(_rqarrValues, GCHandleType.Pinned);
            try
            {
                return MEOSFactory.WrapTemporal(Meos.RasterTileAtValueSeries(traj?.Ptr ?? IntPtr.Zero, _rqarr.AddrOfPinnedObject(), _spans, rqarr.Length, vspan?.Ptr ?? IntPtr.Zero));
            }
            finally
            {
                Marshal.FreeHGlobal(_spans);
                _rqarr.Free();
            }
        }

        public static Temporal? TileMinusValue(Temporal traj, RaQuet rq, Span vspan)
        {
            using var _held = MEOSHold.Of(traj, rq, vspan);

            return MEOSFactory.WrapTemporal(Meos.RasterTileMinusValue(traj?.Ptr ?? IntPtr.Zero, rq?.Ptr ?? IntPtr.Zero, vspan?.Ptr ?? IntPtr.Zero));
        }

        public static Temporal? TileMinusValueArray(Temporal traj, RaQuet[] rqarr, Span vspan)
        {
            using var _held = MEOSHold.Of([traj, .. rqarr, vspan]);

            MEOSConvert.RefuseNull(rqarr);

            IntPtr[] _rqarrValues = new IntPtr[rqarr.Length];
            for (int i = 0; i < rqarr.Length; i++)
            {
                _rqarrValues[i] = rqarr[i].Ptr;
            }

            GCHandle _rqarr = GCHandle.Alloc(_rqarrValues, GCHandleType.Pinned);
            try
            {
                return MEOSFactory.WrapTemporal(Meos.RasterTileMinusValueArray(traj?.Ptr ?? IntPtr.Zero, _rqarr.AddrOfPinnedObject(), rqarr.Length, vspan?.Ptr ?? IntPtr.Zero));
            }
            finally
            {
                _rqarr.Free();
            }
        }

        public static Temporal? TileMinusValueSeries(Temporal traj, RaQuet[] rqarr, Span[] spans, Span vspan)
        {
            using var _held = MEOSHold.Of([traj, .. rqarr, .. spans, vspan]);

            if (rqarr.Length != spans.Length)
            {
                throw new ArgumentException(
                    "rqarr and spans are read in step, so they hold the same number of elements.");
            }

            MEOSConvert.RefuseNull(spans);

            MEOSConvert.RefuseNull(rqarr);

            IntPtr _spans = Marshal.AllocHGlobal(24 * Math.Max(spans.Length, 1));
            byte[] _spansValue = new byte[24];
            for (int i = 0; i < spans.Length; i++)
            {
                Marshal.Copy(spans[i].Ptr, _spansValue, 0, 24);
                Marshal.Copy(_spansValue, 0, IntPtr.Add(_spans, i * 24), 24);
            }

            IntPtr[] _rqarrValues = new IntPtr[rqarr.Length];
            for (int i = 0; i < rqarr.Length; i++)
            {
                _rqarrValues[i] = rqarr[i].Ptr;
            }

            GCHandle _rqarr = GCHandle.Alloc(_rqarrValues, GCHandleType.Pinned);
            try
            {
                return MEOSFactory.WrapTemporal(Meos.RasterTileMinusValueSeries(traj?.Ptr ?? IntPtr.Zero, _rqarr.AddrOfPinnedObject(), _spans, rqarr.Length, vspan?.Ptr ?? IntPtr.Zero));
            }
            finally
            {
                Marshal.FreeHGlobal(_spans);
                _rqarr.Free();
            }
        }

        public static Temporal? TileValue(Temporal traj, RaQuet rq)
        {
            using var _held = MEOSHold.Of(traj, rq);

            return MEOSFactory.WrapTemporal(Meos.RasterTileValue(traj?.Ptr ?? IntPtr.Zero, rq?.Ptr ?? IntPtr.Zero));
        }

        public static Temporal? TileValueArray(Temporal traj, RaQuet[] rqarr)
        {
            using var _held = MEOSHold.Of([traj, .. rqarr]);

            MEOSConvert.RefuseNull(rqarr);

            IntPtr[] _rqarrValues = new IntPtr[rqarr.Length];
            for (int i = 0; i < rqarr.Length; i++)
            {
                _rqarrValues[i] = rqarr[i].Ptr;
            }

            GCHandle _rqarr = GCHandle.Alloc(_rqarrValues, GCHandleType.Pinned);
            try
            {
                return MEOSFactory.WrapTemporal(Meos.RasterTileValueArray(traj?.Ptr ?? IntPtr.Zero, _rqarr.AddrOfPinnedObject(), rqarr.Length));
            }
            finally
            {
                _rqarr.Free();
            }
        }

        public static Temporal? TileValueQuadbin(Temporal traj, byte[] pixels, int width, int height, Quadbin quadbin, string pixtype, double nodata, bool has_nodata)
        {
            using var _held = MEOSHold.Of(traj);

            GCHandle _pixels = GCHandle.Alloc(pixels, GCHandleType.Pinned);
            try
            {
                return MEOSFactory.WrapTemporal(Meos.RasterTileValueQuadbin(traj?.Ptr ?? IntPtr.Zero, _pixels.AddrOfPinnedObject(), (ulong) pixels.Length, width, height, quadbin.value, Meos.MeospixtypeFromString(pixtype), nodata, has_nodata));
            }
            finally
            {
                _pixels.Free();
            }
        }

        public static Temporal? TileValueSeries(Temporal traj, RaQuet[] rqarr, Span[] spans)
        {
            using var _held = MEOSHold.Of([traj, .. rqarr, .. spans]);

            if (rqarr.Length != spans.Length)
            {
                throw new ArgumentException(
                    "rqarr and spans are read in step, so they hold the same number of elements.");
            }

            MEOSConvert.RefuseNull(spans);

            MEOSConvert.RefuseNull(rqarr);

            IntPtr _spans = Marshal.AllocHGlobal(24 * Math.Max(spans.Length, 1));
            byte[] _spansValue = new byte[24];
            for (int i = 0; i < spans.Length; i++)
            {
                Marshal.Copy(spans[i].Ptr, _spansValue, 0, 24);
                Marshal.Copy(_spansValue, 0, IntPtr.Add(_spans, i * 24), 24);
            }

            IntPtr[] _rqarrValues = new IntPtr[rqarr.Length];
            for (int i = 0; i < rqarr.Length; i++)
            {
                _rqarrValues[i] = rqarr[i].Ptr;
            }

            GCHandle _rqarr = GCHandle.Alloc(_rqarrValues, GCHandleType.Pinned);
            try
            {
                return MEOSFactory.WrapTemporal(Meos.RasterTileValueSeries(traj?.Ptr ?? IntPtr.Zero, _rqarr.AddrOfPinnedObject(), _spans, rqarr.Length));
            }
            finally
            {
                Marshal.FreeHGlobal(_spans);
                _rqarr.Free();
            }
        }

        public static Temporal? Value(Temporal traj, Raster rast, int band, bool exclude_nodata, string resample)
        {
            using var _held = MEOSHold.Of(traj, rast);

            return MEOSFactory.WrapTemporal(Meos.RasterValue(traj?.Ptr ?? IntPtr.Zero, rast?.Ptr ?? IntPtr.Zero, band, exclude_nodata, resample));
        }

        public static Temporal? ValueGdal(Temporal traj, string path, int band)
        {
            using var _held = MEOSHold.Of(traj);

            return MEOSFactory.WrapTemporal(Meos.RasterValueGdal(traj?.Ptr ?? IntPtr.Zero, path, band));
        }

        public static Temporal? ValueSeries(Temporal traj, Raster[] rasts, Span[] spans, int band)
        {
            using var _held = MEOSHold.Of([traj, .. rasts, .. spans]);

            if (rasts.Length != spans.Length)
            {
                throw new ArgumentException(
                    "rasts and spans are read in step, so they hold the same number of elements.");
            }

            MEOSConvert.RefuseNull(spans);

            MEOSConvert.RefuseNull(rasts);

            IntPtr _spans = Marshal.AllocHGlobal(24 * Math.Max(spans.Length, 1));
            byte[] _spansValue = new byte[24];
            for (int i = 0; i < spans.Length; i++)
            {
                Marshal.Copy(spans[i].Ptr, _spansValue, 0, 24);
                Marshal.Copy(_spansValue, 0, IntPtr.Add(_spans, i * 24), 24);
            }

            IntPtr[] _rastsValues = new IntPtr[rasts.Length];
            for (int i = 0; i < rasts.Length; i++)
            {
                _rastsValues[i] = rasts[i].Ptr;
            }

            GCHandle _rasts = GCHandle.Alloc(_rastsValues, GCHandleType.Pinned);
            try
            {
                return MEOSFactory.WrapTemporal(Meos.RasterValueSeries(traj?.Ptr ?? IntPtr.Zero, _rasts.AddrOfPinnedObject(), _spans, rasts.Length, band));
            }
            finally
            {
                Marshal.FreeHGlobal(_spans);
                _rasts.Free();
            }
        }

    }
}
