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
        internal Raster(IntPtr ptr) : base(ptr) { }

        public Raster? Add(double d)
            => MEOSFactory.WrapRaster(Meos.AddRasterFloat(this.Ptr, d));

        public Raster? Add(Raster rast2)
            => MEOSFactory.WrapRaster(Meos.AddRasterRaster(this.Ptr, rast2.Ptr));

        public Raster? AddBand(int index, string pixeltype, double initialvalue, double nodataval, bool has_nodata)
            => MEOSFactory.WrapRaster(Meos.RasterAddBand(this.Ptr, index, pixeltype, initialvalue, nodataval, has_nodata));

        public Raster? AddBandRaster(Raster fromrast, int fromband, int toindex)
            => MEOSFactory.WrapRaster(Meos.RasterAddBandRaster(this.Ptr, fromrast.Ptr, fromband, toindex));

        public string AsCoverageJSON()
            => Meos.RasterAsCoveragejson(this.Ptr);

        public byte[]? AsGdal(string format, Text[] options, int srid)
        {
            IntPtr[] _optionsValues = new IntPtr[options.Length];
            for (int i = 0; i < options.Length; i++)
            {
                _optionsValues[i] = options[i].Ptr;
            }

            GCHandle _options = GCHandle.Alloc(_optionsValues, GCHandleType.Pinned);
            IntPtr _size_out = Marshal.AllocHGlobal(sizeof(long));
            try
            {
                IntPtr _bytes = Meos.RasterAsGdal(this.Ptr, format, _options.AddrOfPinnedObject(), options.Length, srid, _size_out);
                if (_bytes == IntPtr.Zero)
                {
                    return null;
                }

                byte[] _wkb = new byte[Marshal.ReadInt64(_size_out)];
                Marshal.Copy(_bytes, _wkb, 0, _wkb.Length);
                return _wkb;
            }
            finally
            {
                _options.Free();
                Marshal.FreeHGlobal(_size_out);
            }
        }

        public string AsHexWKB(byte variant)
            => Meos.RasterAsHexwkb(this.Ptr, variant);

        public byte[]? AsJPEG(Text[] options)
        {
            IntPtr[] _optionsValues = new IntPtr[options.Length];
            for (int i = 0; i < options.Length; i++)
            {
                _optionsValues[i] = options[i].Ptr;
            }

            GCHandle _options = GCHandle.Alloc(_optionsValues, GCHandleType.Pinned);
            IntPtr _size_out = Marshal.AllocHGlobal(sizeof(long));
            try
            {
                IntPtr _bytes = Meos.RasterAsJpeg(this.Ptr, _options.AddrOfPinnedObject(), options.Length, _size_out);
                if (_bytes == IntPtr.Zero)
                {
                    return null;
                }

                byte[] _wkb = new byte[Marshal.ReadInt64(_size_out)];
                Marshal.Copy(_bytes, _wkb, 0, _wkb.Length);
                return _wkb;
            }
            finally
            {
                _options.Free();
                Marshal.FreeHGlobal(_size_out);
            }
        }

        public byte[]? AsPNG(Text[] options)
        {
            IntPtr[] _optionsValues = new IntPtr[options.Length];
            for (int i = 0; i < options.Length; i++)
            {
                _optionsValues[i] = options[i].Ptr;
            }

            GCHandle _options = GCHandle.Alloc(_optionsValues, GCHandleType.Pinned);
            IntPtr _size_out = Marshal.AllocHGlobal(sizeof(long));
            try
            {
                IntPtr _bytes = Meos.RasterAsPng(this.Ptr, _options.AddrOfPinnedObject(), options.Length, _size_out);
                if (_bytes == IntPtr.Zero)
                {
                    return null;
                }

                byte[] _wkb = new byte[Marshal.ReadInt64(_size_out)];
                Marshal.Copy(_bytes, _wkb, 0, _wkb.Length);
                return _wkb;
            }
            finally
            {
                _options.Free();
                Marshal.FreeHGlobal(_size_out);
            }
        }

        public byte[]? AsTIFF(Text[] options, int srid)
        {
            IntPtr[] _optionsValues = new IntPtr[options.Length];
            for (int i = 0; i < options.Length; i++)
            {
                _optionsValues[i] = options[i].Ptr;
            }

            GCHandle _options = GCHandle.Alloc(_optionsValues, GCHandleType.Pinned);
            IntPtr _size_out = Marshal.AllocHGlobal(sizeof(long));
            try
            {
                IntPtr _bytes = Meos.RasterAsTiff(this.Ptr, _options.AddrOfPinnedObject(), options.Length, srid, _size_out);
                if (_bytes == IntPtr.Zero)
                {
                    return null;
                }

                byte[] _wkb = new byte[Marshal.ReadInt64(_size_out)];
                Marshal.Copy(_bytes, _wkb, 0, _wkb.Length);
                return _wkb;
            }
            finally
            {
                _options.Free();
                Marshal.FreeHGlobal(_size_out);
            }
        }

        public byte[]? AsWKB(byte variant)
        {
            IntPtr _size_out = Marshal.AllocHGlobal(sizeof(long));
            try
            {
                IntPtr _bytes = Meos.RasterAsWkb(this.Ptr, variant, _size_out);
                if (_bytes == IntPtr.Zero)
                {
                    return null;
                }

                byte[] _wkb = new byte[Marshal.ReadInt64(_size_out)];
                Marshal.Copy(_bytes, _wkb, 0, _wkb.Length);
                return _wkb;
            }
            finally
            {
                Marshal.FreeHGlobal(_size_out);
            }
        }

        public bool BandHasNoDataValue(int band)
            => Meos.RasterBandHasNodataValue(this.Ptr, band);

        public double? BandNoDataValue(int band)
        {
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
            => Meos.RasterBandPixelType(this.Ptr, band);

        public byte[]? BandPixels(int band)
        {
            IntPtr _size_out = Marshal.AllocHGlobal(sizeof(long));
            try
            {
                IntPtr _bytes = Meos.RasterBandPixels(this.Ptr, band, _size_out);
                if (_bytes == IntPtr.Zero)
                {
                    return null;
                }

                byte[] _wkb = new byte[Marshal.ReadInt64(_size_out)];
                Marshal.Copy(_bytes, _wkb, 0, _wkb.Length);
                return _wkb;
            }
            finally
            {
                Marshal.FreeHGlobal(_size_out);
            }
        }

        public Raster? Clip(int[] bands, Geo gs, double[] nodata, bool crop, bool touched)
        {
            GCHandle _bands = GCHandle.Alloc(bands, GCHandleType.Pinned);
            GCHandle _nodata = GCHandle.Alloc(nodata, GCHandleType.Pinned);
            try
            {
                return MEOSFactory.WrapRaster(Meos.RasterClip(this.Ptr, _bands.AddrOfPinnedObject(), bands.Length, gs.Ptr, _nodata.AddrOfPinnedObject(), nodata.Length, crop, touched));
            }
            finally
            {
                _bands.Free();
                _nodata.Free();
            }
        }

        public Raster? Copy()
            => MEOSFactory.WrapRaster(Meos.RasterCopy(this.Ptr));

        public Raster? Div(double d)
            => MEOSFactory.WrapRaster(Meos.DivRasterFloat(this.Ptr, d));

        public Raster? Div(Raster rast2)
            => MEOSFactory.WrapRaster(Meos.DivRasterRaster(this.Ptr, rast2.Ptr));

        public GeomVal[] DumpAsPolygons(int band, bool exclude_nodata)
            => GeomVal.FromAnswer(Meos.RasterDumpAsPolygons(this.Ptr, band, exclude_nodata), (array, count) => Meos.GeomvalArrFree(array, count));

        public (double[], bool[]) DumpValues(int band, bool exclude_nodata)
        {
            var _answered = Meos.RasterDumpValues(this.Ptr, band, exclude_nodata);

            return (_answered.Item1, _answered.Item2);
        }

        public uint Hash()
            => Meos.RasterHash(this.Ptr);

        public ulong HashExtended(ulong seed)
            => Meos.RasterHashExtended(this.Ptr, seed);

        public int Height()
            => Meos.RasterHeight(this.Ptr);

        public Raster? MapAlgebra(int band, string stat, string pixeltype, string extenttype, Raster? customextent, int distancex, int distancey)
            => MEOSFactory.WrapRaster(Meos.RasterMapAlgebra(this.Ptr, band, stat, pixeltype, extenttype, customextent?.Ptr ?? IntPtr.Zero, distancex, distancey));

        public int MemSize()
            => Meos.RasterMemSize(this.Ptr);

        public Raster? Mul(double d)
            => MEOSFactory.WrapRaster(Meos.MulRasterFloat(this.Ptr, d));

        public Raster? Mul(Raster rast2)
            => MEOSFactory.WrapRaster(Meos.MulRasterRaster(this.Ptr, rast2.Ptr));

        public string NotSameAlignmentReason(Raster rast2)
            => Meos.RasterNotSameAlignmentReason(this.Ptr, rast2.Ptr);

        public int NumBands()
            => Meos.RasterNumBands(this.Ptr);

        public Pixel[] PixelAsPoints(int band, bool exclude_nodata)
            => Pixel.FromAnswer(Meos.RasterPixelAsPoints(this.Ptr, band, exclude_nodata), (array, count) => Meos.PixelArrFree(array, count));

        public Raster? RAdd(double d)
            => MEOSFactory.WrapRaster(Meos.AddFloatRaster(d, this.Ptr));

        public Raster? RDiv(double d)
            => MEOSFactory.WrapRaster(Meos.DivFloatRaster(d, this.Ptr));

        public Raster? RMul(double d)
            => MEOSFactory.WrapRaster(Meos.MulFloatRaster(d, this.Ptr));

        public Raster? RSub(double d)
            => MEOSFactory.WrapRaster(Meos.SubFloatRaster(d, this.Ptr));

        public Raster? Reclass(int band, string expr, string pixeltype, bool has_nodata, double nodataval)
            => MEOSFactory.WrapRaster(Meos.RasterReclass(this.Ptr, band, expr, pixeltype, has_nodata, nodataval));

        public Raster? Rescale(double scale_x, double scale_y, string algorithm, double max_err)
            => MEOSFactory.WrapRaster(Meos.RasterRescale(this.Ptr, scale_x, scale_y, algorithm, max_err));

        public int SRID()
            => Meos.RasterSrid(this.Ptr);

        public bool SameAlignment(Raster rast2)
            => Meos.RasterSameAlignment(this.Ptr, rast2.Ptr);

        public double ScaleX()
            => Meos.RasterScaleX(this.Ptr);

        public double ScaleY()
            => Meos.RasterScaleY(this.Ptr);

        public double SkewX()
            => Meos.RasterSkewX(this.Ptr);

        public double SkewY()
            => Meos.RasterSkewY(this.Ptr);

        public Raster? Slope(int band, Raster? customextent, string pixeltype, string units, double scale, bool interpolate_nodata)
            => MEOSFactory.WrapRaster(Meos.RasterSlope(this.Ptr, band, customextent?.Ptr ?? IntPtr.Zero, pixeltype, units, scale, interpolate_nodata));

        public Raster? Sub(double d)
            => MEOSFactory.WrapRaster(Meos.SubRasterFloat(this.Ptr, d));

        public Raster? Sub(Raster rast2)
            => MEOSFactory.WrapRaster(Meos.SubRasterRaster(this.Ptr, rast2.Ptr));

        public BandStats? SummaryStats(int band, bool exclude_nodata)
            => MEOSFactory.WrapBandStats(Meos.RasterSummaryStats(this.Ptr, band, exclude_nodata));

        public STBox? ToStbox()
            => MEOSFactory.WrapSTBox(Meos.RasterToStbox(this.Ptr));

        public Raster? Tpi(int band, Raster? customextent, string pixeltype, bool interpolate_nodata)
            => MEOSFactory.WrapRaster(Meos.RasterTpi(this.Ptr, band, customextent?.Ptr ?? IntPtr.Zero, pixeltype, interpolate_nodata));

        public Raster? Transform(int srid, string algorithm, double max_err, double scale_x, double scale_y)
            => MEOSFactory.WrapRaster(Meos.RasterTransform(this.Ptr, srid, algorithm, max_err, scale_x, scale_y));

        public Raster? TransformPipeline(string pipelinestr, int srid, bool is_forward, string algorithm, double max_err, double scale_x, double scale_y)
            => MEOSFactory.WrapRaster(Meos.RasterTransformPipeline(this.Ptr, pipelinestr, srid, is_forward, algorithm, max_err, scale_x, scale_y));

        public Raster? TransformRaster(Raster alignto, string algorithm, double max_err)
            => MEOSFactory.WrapRaster(Meos.RasterTransformRaster(this.Ptr, alignto.Ptr, algorithm, max_err));

        public Raster? Tri(int band, Raster? customextent, string pixeltype, bool interpolate_nodata)
            => MEOSFactory.WrapRaster(Meos.RasterTri(this.Ptr, band, customextent?.Ptr ?? IntPtr.Zero, pixeltype, interpolate_nodata));

        public double UpperLeftX()
            => Meos.RasterUpperLeftX(this.Ptr);

        public double UpperLeftY()
            => Meos.RasterUpperLeftY(this.Ptr);

        public ValueCount[] ValueCount(int band, bool exclude_nodata, double[] searchvalues, double roundto)
        {
            GCHandle _searchvalues = GCHandle.Alloc(searchvalues, GCHandleType.Pinned);
            try
            {
                return MEOSConvert.ToStructArray<ValueCount>(Meos.RasterValueCount(this.Ptr, band, exclude_nodata, _searchvalues.AddrOfPinnedObject(), searchvalues.Length, roundto));
            }
            finally
            {
                _searchvalues.Free();
            }
        }

        public int Width()
            => Meos.RasterWidth(this.Ptr);

        public static int ATileValue(Temporal traj, RaQuet rq, Span vspan)
            => Meos.ArasterTileValue(traj.Ptr, rq.Ptr, vspan.Ptr);

        public static int ATileValueArray(Temporal traj, RaQuet[] rqarr, Span vspan)
        {
            IntPtr[] _rqarrValues = new IntPtr[rqarr.Length];
            for (int i = 0; i < rqarr.Length; i++)
            {
                _rqarrValues[i] = rqarr[i].Ptr;
            }

            GCHandle _rqarr = GCHandle.Alloc(_rqarrValues, GCHandleType.Pinned);
            try
            {
                return Meos.ArasterTileValueArray(traj.Ptr, _rqarr.AddrOfPinnedObject(), rqarr.Length, vspan.Ptr);
            }
            finally
            {
                _rqarr.Free();
            }
        }

        public static int ATileValueSeries(Temporal traj, RaQuet[] rqarr, Span[] spans, Span vspan)
        {
            if (rqarr.Length != spans.Length)
            {
                throw new ArgumentException(
                    "rqarr and spans are read in step, so they hold the same number of elements.");
            }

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
                return Meos.ArasterTileValueSeries(traj.Ptr, _rqarr.AddrOfPinnedObject(), _spans, rqarr.Length, vspan.Ptr);
            }
            finally
            {
                Marshal.FreeHGlobal(_spans);
                _rqarr.Free();
            }
        }

        public static int AValue(Temporal traj, Raster rast, int band, Span vspan)
            => Meos.ArasterValue(traj.Ptr, rast.Ptr, band, vspan.Ptr);

        public static int AValueGdal(Temporal traj, string path, int band, Span vspan)
            => Meos.ArasterValueGdal(traj.Ptr, path, band, vspan.Ptr);

        public static int AValueSeries(Temporal traj, Raster[] rasts, Span[] spans, int band, Span vspan)
        {
            if (rasts.Length != spans.Length)
            {
                throw new ArgumentException(
                    "rasts and spans are read in step, so they hold the same number of elements.");
            }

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
                return Meos.ArasterValueSeries(traj.Ptr, _rasts.AddrOfPinnedObject(), _spans, rasts.Length, band, vspan.Ptr);
            }
            finally
            {
                Marshal.FreeHGlobal(_spans);
                _rasts.Free();
            }
        }

        public static Temporal? AtValue(Temporal traj, Raster rast, int band, Span vspan)
            => MEOSFactory.WrapTemporal(Meos.RasterAtValue(traj.Ptr, rast.Ptr, band, vspan.Ptr));

        public static Temporal? AtValueGdal(Temporal traj, string path, int band, Span vspan)
            => MEOSFactory.WrapTemporal(Meos.RasterAtValueGdal(traj.Ptr, path, band, vspan.Ptr));

        public static Temporal? AtValueSeries(Temporal traj, Raster[] rasts, Span[] spans, int band, Span vspan)
        {
            if (rasts.Length != spans.Length)
            {
                throw new ArgumentException(
                    "rasts and spans are read in step, so they hold the same number of elements.");
            }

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
                return MEOSFactory.WrapTemporal(Meos.RasterAtValueSeries(traj.Ptr, _rasts.AddrOfPinnedObject(), _spans, rasts.Length, band, vspan.Ptr));
            }
            finally
            {
                Marshal.FreeHGlobal(_spans);
                _rasts.Free();
            }
        }

        public static Raster? Div(double d, Raster rast)
            => MEOSFactory.WrapRaster(Meos.DivFloatRaster(d, rast.Ptr));

        public static int ETileValue(Temporal traj, RaQuet rq, Span vspan)
            => Meos.ErasterTileValue(traj.Ptr, rq.Ptr, vspan.Ptr);

        public static int ETileValueArray(Temporal traj, RaQuet[] rqarr, Span vspan)
        {
            IntPtr[] _rqarrValues = new IntPtr[rqarr.Length];
            for (int i = 0; i < rqarr.Length; i++)
            {
                _rqarrValues[i] = rqarr[i].Ptr;
            }

            GCHandle _rqarr = GCHandle.Alloc(_rqarrValues, GCHandleType.Pinned);
            try
            {
                return Meos.ErasterTileValueArray(traj.Ptr, _rqarr.AddrOfPinnedObject(), rqarr.Length, vspan.Ptr);
            }
            finally
            {
                _rqarr.Free();
            }
        }

        public static int ETileValueSeries(Temporal traj, RaQuet[] rqarr, Span[] spans, Span vspan)
        {
            if (rqarr.Length != spans.Length)
            {
                throw new ArgumentException(
                    "rqarr and spans are read in step, so they hold the same number of elements.");
            }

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
                return Meos.ErasterTileValueSeries(traj.Ptr, _rqarr.AddrOfPinnedObject(), _spans, rqarr.Length, vspan.Ptr);
            }
            finally
            {
                Marshal.FreeHGlobal(_spans);
                _rqarr.Free();
            }
        }

        public static int EValue(Temporal traj, Raster rast, int band, Span vspan)
            => Meos.ErasterValue(traj.Ptr, rast.Ptr, band, vspan.Ptr);

        public static int EValueGdal(Temporal traj, string path, int band, Span vspan)
            => Meos.ErasterValueGdal(traj.Ptr, path, band, vspan.Ptr);

        public static int EValueSeries(Temporal traj, Raster[] rasts, Span[] spans, int band, Span vspan)
        {
            if (rasts.Length != spans.Length)
            {
                throw new ArgumentException(
                    "rasts and spans are read in step, so they hold the same number of elements.");
            }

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
                return Meos.ErasterValueSeries(traj.Ptr, _rasts.AddrOfPinnedObject(), _spans, rasts.Length, band, vspan.Ptr);
            }
            finally
            {
                Marshal.FreeHGlobal(_spans);
                _rasts.Free();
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

        public static Raster? FromWKB(byte[] wkb)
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
            => MEOSFactory.WrapTemporal(Meos.RasterMinusValue(traj.Ptr, rast.Ptr, band, vspan.Ptr));

        public static Temporal? MinusValueGdal(Temporal traj, string path, int band, Span vspan)
            => MEOSFactory.WrapTemporal(Meos.RasterMinusValueGdal(traj.Ptr, path, band, vspan.Ptr));

        public static Temporal? MinusValueSeries(Temporal traj, Raster[] rasts, Span[] spans, int band, Span vspan)
        {
            if (rasts.Length != spans.Length)
            {
                throw new ArgumentException(
                    "rasts and spans are read in step, so they hold the same number of elements.");
            }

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
                return MEOSFactory.WrapTemporal(Meos.RasterMinusValueSeries(traj.Ptr, _rasts.AddrOfPinnedObject(), _spans, rasts.Length, band, vspan.Ptr));
            }
            finally
            {
                Marshal.FreeHGlobal(_spans);
                _rasts.Free();
            }
        }

        public static Raster? RasterUnion(Raster[] values, int band, string uniontype)
        {
            IntPtr _state = IntPtr.Zero;
            foreach (var _v in values)
            {
                _state = Meos.RasterUnionTransfn(_state, _v.Ptr, band, uniontype);
            }

            return MEOSFactory.WrapRaster(Meos.RasterUnionFinalfn(_state));
        }

        public static bool SameAlignmentAgg(Raster[] values)
        {
            IntPtr _state = IntPtr.Zero;
            foreach (var _v in values)
            {
                _state = Meos.RasterSameAlignmentTransfn(_state, _v.Ptr);
            }

            return Meos.RasterSameAlignmentFinalfn(_state);
        }

        public static Raster? Sub(double d, Raster rast)
            => MEOSFactory.WrapRaster(Meos.SubFloatRaster(d, rast.Ptr));

        public static BandStats? SummaryStatsAgg(Raster[] values, int band, bool exclude_nodata)
        {
            IntPtr _state = IntPtr.Zero;
            foreach (var _v in values)
            {
                _state = Meos.RasterSummaryStatsTransfn(_state, _v.Ptr, band, exclude_nodata);
            }

            return MEOSFactory.WrapBandStats(Meos.RasterSummaryStatsFinalfn(_state));
        }

        public static Temporal? TileAtValue(Temporal traj, RaQuet rq, Span vspan)
            => MEOSFactory.WrapTemporal(Meos.RasterTileAtValue(traj.Ptr, rq.Ptr, vspan.Ptr));

        public static Temporal? TileAtValueArray(Temporal traj, RaQuet[] rqarr, Span vspan)
        {
            IntPtr[] _rqarrValues = new IntPtr[rqarr.Length];
            for (int i = 0; i < rqarr.Length; i++)
            {
                _rqarrValues[i] = rqarr[i].Ptr;
            }

            GCHandle _rqarr = GCHandle.Alloc(_rqarrValues, GCHandleType.Pinned);
            try
            {
                return MEOSFactory.WrapTemporal(Meos.RasterTileAtValueArray(traj.Ptr, _rqarr.AddrOfPinnedObject(), rqarr.Length, vspan.Ptr));
            }
            finally
            {
                _rqarr.Free();
            }
        }

        public static Temporal? TileAtValueSeries(Temporal traj, RaQuet[] rqarr, Span[] spans, Span vspan)
        {
            if (rqarr.Length != spans.Length)
            {
                throw new ArgumentException(
                    "rqarr and spans are read in step, so they hold the same number of elements.");
            }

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
                return MEOSFactory.WrapTemporal(Meos.RasterTileAtValueSeries(traj.Ptr, _rqarr.AddrOfPinnedObject(), _spans, rqarr.Length, vspan.Ptr));
            }
            finally
            {
                Marshal.FreeHGlobal(_spans);
                _rqarr.Free();
            }
        }

        public static Temporal? TileMinusValue(Temporal traj, RaQuet rq, Span vspan)
            => MEOSFactory.WrapTemporal(Meos.RasterTileMinusValue(traj.Ptr, rq.Ptr, vspan.Ptr));

        public static Temporal? TileMinusValueArray(Temporal traj, RaQuet[] rqarr, Span vspan)
        {
            IntPtr[] _rqarrValues = new IntPtr[rqarr.Length];
            for (int i = 0; i < rqarr.Length; i++)
            {
                _rqarrValues[i] = rqarr[i].Ptr;
            }

            GCHandle _rqarr = GCHandle.Alloc(_rqarrValues, GCHandleType.Pinned);
            try
            {
                return MEOSFactory.WrapTemporal(Meos.RasterTileMinusValueArray(traj.Ptr, _rqarr.AddrOfPinnedObject(), rqarr.Length, vspan.Ptr));
            }
            finally
            {
                _rqarr.Free();
            }
        }

        public static Temporal? TileMinusValueSeries(Temporal traj, RaQuet[] rqarr, Span[] spans, Span vspan)
        {
            if (rqarr.Length != spans.Length)
            {
                throw new ArgumentException(
                    "rqarr and spans are read in step, so they hold the same number of elements.");
            }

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
                return MEOSFactory.WrapTemporal(Meos.RasterTileMinusValueSeries(traj.Ptr, _rqarr.AddrOfPinnedObject(), _spans, rqarr.Length, vspan.Ptr));
            }
            finally
            {
                Marshal.FreeHGlobal(_spans);
                _rqarr.Free();
            }
        }

        public static Temporal? TileValue(Temporal traj, RaQuet rq)
            => MEOSFactory.WrapTemporal(Meos.RasterTileValue(traj.Ptr, rq.Ptr));

        public static Temporal? TileValueArray(Temporal traj, RaQuet[] rqarr)
        {
            IntPtr[] _rqarrValues = new IntPtr[rqarr.Length];
            for (int i = 0; i < rqarr.Length; i++)
            {
                _rqarrValues[i] = rqarr[i].Ptr;
            }

            GCHandle _rqarr = GCHandle.Alloc(_rqarrValues, GCHandleType.Pinned);
            try
            {
                return MEOSFactory.WrapTemporal(Meos.RasterTileValueArray(traj.Ptr, _rqarr.AddrOfPinnedObject(), rqarr.Length));
            }
            finally
            {
                _rqarr.Free();
            }
        }

        public static Temporal? TileValueQuadbin(Temporal traj, byte[] pixels, int width, int height, Quadbin quadbin, string pixtype, double nodata, bool has_nodata)
        {
            GCHandle _pixels = GCHandle.Alloc(pixels, GCHandleType.Pinned);
            try
            {
                return MEOSFactory.WrapTemporal(Meos.RasterTileValueQuadbin(traj.Ptr, _pixels.AddrOfPinnedObject(), (ulong) pixels.Length, width, height, quadbin.value, Meos.MeospixtypeFromString(pixtype), nodata, has_nodata));
            }
            finally
            {
                _pixels.Free();
            }
        }

        public static Temporal? TileValueSeries(Temporal traj, RaQuet[] rqarr, Span[] spans)
        {
            if (rqarr.Length != spans.Length)
            {
                throw new ArgumentException(
                    "rqarr and spans are read in step, so they hold the same number of elements.");
            }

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
                return MEOSFactory.WrapTemporal(Meos.RasterTileValueSeries(traj.Ptr, _rqarr.AddrOfPinnedObject(), _spans, rqarr.Length));
            }
            finally
            {
                Marshal.FreeHGlobal(_spans);
                _rqarr.Free();
            }
        }

        public static Temporal? Value(Temporal traj, Raster rast, int band, bool exclude_nodata, string resample)
            => MEOSFactory.WrapTemporal(Meos.RasterValue(traj.Ptr, rast.Ptr, band, exclude_nodata, resample));

        public static Temporal? ValueGdal(Temporal traj, string path, int band)
            => MEOSFactory.WrapTemporal(Meos.RasterValueGdal(traj.Ptr, path, band));

        public static Temporal? ValueSeries(Temporal traj, Raster[] rasts, Span[] spans, int band)
        {
            if (rasts.Length != spans.Length)
            {
                throw new ArgumentException(
                    "rasts and spans are read in step, so they hold the same number of elements.");
            }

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
                return MEOSFactory.WrapTemporal(Meos.RasterValueSeries(traj.Ptr, _rasts.AddrOfPinnedObject(), _spans, rasts.Length, band));
            }
            finally
            {
                Marshal.FreeHGlobal(_spans);
                _rasts.Free();
            }
        }

    }
}
