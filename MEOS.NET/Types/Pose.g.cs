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
    /// <summary>The Pose class of the MEOS object model.</summary>
    [System.CodeDom.Compiler.GeneratedCode("MEOS.NET.ObjectGen", "0.1.0")]
    public class Pose : Value
    {
        /// <summary>The value at <paramref name="ptr"/>, owned by
        /// <paramref name="owner"/>, or by a new owner releasing it with
        /// <c>meos_free</c> where none is given.</summary>
        internal Pose(IntPtr ptr, MEOSHandle? owner = null)
            : base(ptr, owner ?? new MEOSHandle(ptr, static p => Meos.MeosFree(p))) { }

        /// <summary>The text MEOS writes this value as.</summary>
        public override string ToString()
            => this.AsText(15);

        public int? AEqual(TPose temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AlwaysEqPoseTpose(this.Ptr, temp?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? ANotEqual(TPose temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AlwaysNePoseTpose(this.Ptr, temp?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? AlwaysEqual(TPose temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AlwaysEqPoseTpose(this.Ptr, temp?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? AlwaysNotEqual(TPose temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.AlwaysNePoseTpose(this.Ptr, temp?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public double AngularDistance(Pose pose2)
        {
            using var _held = MEOSHold.Of(this, pose2);

            return Meos.PoseAngularDistance(this.Ptr, pose2?.Ptr ?? IntPtr.Zero);
        }

        public Geo? ApplyGeo(Geo body)
        {
            using var _held = MEOSHold.Of(this, body);

            return MEOSFactory.WrapGeo(Meos.PoseApplyGeo(this.Ptr, body?.Ptr ?? IntPtr.Zero));
        }

        public byte[]? AsBinary(byte variant)
        {
            using var _held = MEOSHold.Of(this);

            IntPtr _size_out = Marshal.AllocHGlobal(sizeof(long));
            try
            {
                IntPtr _bytes = Meos.PoseAsWkb(this.Ptr, variant, _size_out);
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

        public byte[]? AsEWKB(byte variant)
        {
            using var _held = MEOSHold.Of(this);

            IntPtr _size_out = Marshal.AllocHGlobal(sizeof(long));
            try
            {
                IntPtr _bytes = Meos.PoseAsEwkb(this.Ptr, variant, _size_out);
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

        public string AsEWKT(int maxdd)
        {
            using var _held = MEOSHold.Of(this);

            return Meos.PoseAsEwkt(this.Ptr, maxdd);
        }

        public string AsGeoPose(int conformance, int maxdd)
        {
            using var _held = MEOSHold.Of(this);

            return Meos.PoseAsGeopose(this.Ptr, conformance, maxdd);
        }

        public string AsHexEWKB(byte variant)
        {
            using var _held = MEOSHold.Of(this);

            return Meos.PoseAsHexewkb(this.Ptr, variant);
        }

        public string AsHexWKB(byte variant)
        {
            using var _held = MEOSHold.Of(this);

            return Meos.PoseAsHexwkb(this.Ptr, variant);
        }

        public string AsText(int maxdd)
        {
            using var _held = MEOSHold.Of(this);

            return Meos.PoseAsText(this.Ptr, maxdd);
        }

        public int Cmp(Pose pose2)
        {
            using var _held = MEOSHold.Of(this, pose2);

            return Meos.PoseCmp(this.Ptr, pose2?.Ptr ?? IntPtr.Zero);
        }

        public Pose? Compose(Pose frame)
        {
            using var _held = MEOSHold.Of(this, frame);

            return MEOSFactory.WrapPose(Meos.PoseCompose(this.Ptr, frame?.Ptr ?? IntPtr.Zero));
        }

        public Temporal? ComposeTpose(Temporal frame)
        {
            using var _held = MEOSHold.Of(this, frame);

            return MEOSFactory.WrapTemporal(Meos.PoseComposeTpose(this.Ptr, frame?.Ptr ?? IntPtr.Zero));
        }

        public bool Contained(PoseSet s)
        {
            using var _held = MEOSHold.Of(this, s);

            return Meos.ContainedPoseSet(this.Ptr, s?.Ptr ?? IntPtr.Zero);
        }

        public Pose? Copy()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapPose(Meos.PoseCopy(this.Ptr));
        }

        public double? Distance(Geo gs)
        {
            using var _held = MEOSHold.Of(this, gs);

            return Meos.DistancePoseGeo(this.Ptr, gs?.Ptr ?? IntPtr.Zero) switch { < 0 => (double?) null, var _answered => _answered };
        }

        public double? Distance(Pose pose2)
        {
            using var _held = MEOSHold.Of(this, pose2);

            return Meos.DistancePosePose(this.Ptr, pose2?.Ptr ?? IntPtr.Zero) switch { < 0 => (double?) null, var _answered => _answered };
        }

        public double? Distance(STBox bbox)
        {
            using var _held = MEOSHold.Of(this, bbox);

            return Meos.DistancePoseStbox(this.Ptr, bbox?.Ptr ?? IntPtr.Zero) switch { < 0 => (double?) null, var _answered => _answered };
        }

        public double? Distance(Geography gs)
        {
            using var _held = MEOSHold.Of(this, gs);

            return Meos.DistancePoseGeo(this.Ptr, gs?.Ptr ?? IntPtr.Zero) switch { < 0 => (double?) null, var _answered => _answered };
        }

        public double? Distance(Geometry gs)
        {
            using var _held = MEOSHold.Of(this, gs);

            return Meos.DistancePoseGeo(this.Ptr, gs?.Ptr ?? IntPtr.Zero) switch { < 0 => (double?) null, var _answered => _answered };
        }

        public int? EEqual(TPose temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.EverEqPoseTpose(this.Ptr, temp?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? ENotEqual(TPose temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.EverNePoseTpose(this.Ptr, temp?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public bool Eq(Pose pose2)
        {
            using var _held = MEOSHold.Of(this, pose2);

            return Meos.PoseEq(this.Ptr, pose2?.Ptr ?? IntPtr.Zero);
        }

        public int? EverEqual(TPose temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.EverEqPoseTpose(this.Ptr, temp?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public int? EverNotEqual(TPose temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return Meos.EverNePoseTpose(this.Ptr, temp?.Ptr ?? IntPtr.Zero) switch { < 0 => (int?) null, var _answered => _answered };
        }

        public bool Ge(Pose pose2)
        {
            using var _held = MEOSHold.Of(this, pose2);

            return Meos.PoseGe(this.Ptr, pose2?.Ptr ?? IntPtr.Zero);
        }

        public bool Gt(Pose pose2)
        {
            using var _held = MEOSHold.Of(this, pose2);

            return Meos.PoseGt(this.Ptr, pose2?.Ptr ?? IntPtr.Zero);
        }

        public uint Hash()
        {
            using var _held = MEOSHold.Of(this);

            return Meos.PoseHash(this.Ptr);
        }

        public ulong HashExtended(ulong seed)
        {
            using var _held = MEOSHold.Of(this);

            return Meos.PoseHashExtended(this.Ptr, seed);
        }

        public Set? Intersection(PoseSet s)
        {
            using var _held = MEOSHold.Of(this, s);

            return MEOSFactory.WrapSet(Meos.IntersectionPoseSet(this.Ptr, s?.Ptr ?? IntPtr.Zero));
        }

        public Pose? Inverse()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapPose(Meos.PoseInverse(this.Ptr));
        }

        public bool Le(Pose pose2)
        {
            using var _held = MEOSHold.Of(this, pose2);

            return Meos.PoseLe(this.Ptr, pose2?.Ptr ?? IntPtr.Zero);
        }

        public bool Lt(Pose pose2)
        {
            using var _held = MEOSHold.Of(this, pose2);

            return Meos.PoseLt(this.Ptr, pose2?.Ptr ?? IntPtr.Zero);
        }

        public int MemSize()
        {
            using var _held = MEOSHold.Of(this);

            return Meos.PoseMemSize(this.Ptr);
        }

        public Set? Minus(PoseSet s)
        {
            using var _held = MEOSHold.Of(this, s);

            return MEOSFactory.WrapSet(Meos.MinusPoseSet(this.Ptr, s?.Ptr ?? IntPtr.Zero));
        }

        public bool Ne(Pose pose2)
        {
            using var _held = MEOSHold.Of(this, pose2);

            return Meos.PoseNe(this.Ptr, pose2?.Ptr ?? IntPtr.Zero);
        }

        public Pose? Normalize()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapPose(Meos.PoseNormalize(this.Ptr));
        }

        public double Pitch()
        {
            using var _held = MEOSHold.Of(this);

            return Meos.PosePitch(this.Ptr);
        }

        public Quaternion Quaternion()
        {
            using var _held = MEOSHold.Of(this);

            var _answered = Meos.PoseQuaternion(this.Ptr);

            var _p0 = _answered;
            return new Quaternion(_p0[0], _p0[1], _p0[2], _p0[3]);
        }

        public double Roll()
        {
            using var _held = MEOSHold.Of(this);

            return Meos.PoseRoll(this.Ptr);
        }

        public Pose? Round(int maxdd)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapPose(Meos.PoseRound(this.Ptr, maxdd));
        }

        public int SRID()
        {
            using var _held = MEOSHold.Of(this);

            return Meos.PoseSrid(this.Ptr);
        }

        public Pose? SetSRID(int srid)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapPose(Meos.PoseSetSrid(this.Ptr, srid));
        }

        public Temporal? TEqual(TPose temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return MEOSFactory.WrapTemporal(Meos.TeqPoseTpose(this.Ptr, temp?.Ptr ?? IntPtr.Zero));
        }

        public Temporal? TNotEqual(TPose temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return MEOSFactory.WrapTemporal(Meos.TnePoseTpose(this.Ptr, temp?.Ptr ?? IntPtr.Zero));
        }

        public Temporal? TemporalEqual(TPose temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return MEOSFactory.WrapTemporal(Meos.TeqPoseTpose(this.Ptr, temp?.Ptr ?? IntPtr.Zero));
        }

        public Temporal? TemporalNotEqual(TPose temp)
        {
            using var _held = MEOSHold.Of(this, temp);

            return MEOSFactory.WrapTemporal(Meos.TnePoseTpose(this.Ptr, temp?.Ptr ?? IntPtr.Zero));
        }

        public Geo? ToGeog()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapGeo(Meos.PoseToGeog(this.Ptr));
        }

        public Geo? ToPoint()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapGeo(Meos.PoseToPoint(this.Ptr));
        }

        public PoseChain? ToPosechain()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapPoseChain(Meos.PoseToPosechain(this.Ptr));
        }

        public Set? ToSet()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapSet(Meos.PoseToSet(this.Ptr));
        }

        public STBox? ToStbox()
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapSTBox(Meos.PoseToStbox(this.Ptr));
        }

        public Pose? Transform(int srid)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapPose(Meos.PoseTransform(this.Ptr, srid));
        }

        public Pose? TransformPipeline(string pipelinestr, int srid, bool is_forward)
        {
            using var _held = MEOSHold.Of(this);

            return MEOSFactory.WrapPose(Meos.PoseTransformPipeline(this.Ptr, pipelinestr, srid, is_forward));
        }

        public Set? Union(PoseSet s)
        {
            using var _held = MEOSHold.Of(this, s);

            return MEOSFactory.WrapSet(Meos.UnionPoseSet(this.Ptr, s?.Ptr ?? IntPtr.Zero));
        }

        public double Yaw()
        {
            using var _held = MEOSHold.Of(this);

            return Meos.PoseYaw(this.Ptr);
        }

        public Ypr Ypr()
        {
            using var _held = MEOSHold.Of(this);

            var _answered = Meos.PoseYpr(this.Ptr);

            var _p0 = _answered;
            return new Ypr(_p0[0], _p0[1], _p0[2]);
        }

        public static string[] AsEWKTArray(Pose[] posearr, int maxdd)
        {
            using var _held = MEOSHold.Of([.. posearr]);

            MEOSConvert.RefuseNull(posearr);

            IntPtr[] _posearrValues = new IntPtr[posearr.Length];
            for (int i = 0; i < posearr.Length; i++)
            {
                _posearrValues[i] = posearr[i].Ptr;
            }

            GCHandle _posearr = GCHandle.Alloc(_posearrValues, GCHandleType.Pinned);
            try
            {
                return Meos.PosearrAsEwkt(_posearr.AddrOfPinnedObject(), posearr.Length, maxdd);
            }
            finally
            {
                _posearr.Free();
            }
        }

        public static string[] AsTextArray(Pose[] posearr, int maxdd)
        {
            using var _held = MEOSHold.Of([.. posearr]);

            MEOSConvert.RefuseNull(posearr);

            IntPtr[] _posearrValues = new IntPtr[posearr.Length];
            for (int i = 0; i < posearr.Length; i++)
            {
                _posearrValues[i] = posearr[i].Ptr;
            }

            GCHandle _posearr = GCHandle.Alloc(_posearrValues, GCHandleType.Pinned);
            try
            {
                return Meos.PosearrAsText(_posearr.AddrOfPinnedObject(), posearr.Length, maxdd);
            }
            finally
            {
                _posearr.Free();
            }
        }

        public static Pose? FromBinary(byte[] wkb)
        {
            GCHandle _wkb = GCHandle.Alloc(wkb, GCHandleType.Pinned);
            try
            {
                return MEOSFactory.WrapPose(Meos.PoseFromWkb(_wkb.AddrOfPinnedObject(), (ulong) wkb.Length));
            }
            finally
            {
                _wkb.Free();
            }
        }

        public static Pose? FromEWKB(byte[] wkb)
            => Pose.FromBinary(wkb);

        public static Pose? FromEWKT(string str)
            => Pose.FromText(str);

        public static Pose? FromGeoPose(string json)
            => MEOSFactory.WrapPose(Meos.PoseFromGeopose(json));

        public static Pose? FromHexEWKB(string hexwkb)
            => Pose.FromHexWKB(hexwkb);

        public static Pose? FromHexWKB(string hexwkb)
            => MEOSFactory.WrapPose(Meos.PoseFromHexwkb(hexwkb));

        public static Pose? FromText(string str)
            => MEOSFactory.WrapPose(Meos.PoseFromText(str));

        public static Pose? Make2d(double x, double y, double theta, bool geodetic, int srid)
            => MEOSFactory.WrapPose(Meos.PoseMake2d(x, y, theta, geodetic, srid));

        public static Pose? Make3d(double x, double y, double z, double W, double X, double Y, double Z, bool geodetic, int srid)
            => MEOSFactory.WrapPose(Meos.PoseMake3d(x, y, z, W, X, Y, Z, geodetic, srid));

        public static Pose? MakePoint2d(Geo gs, double theta)
        {
            using var _held = MEOSHold.Of(gs);

            return MEOSFactory.WrapPose(Meos.PoseMakePoint2d(gs?.Ptr ?? IntPtr.Zero, theta));
        }

        public static Pose? MakePoint3d(Geo gs, double W, double X, double Y, double Z)
        {
            using var _held = MEOSHold.Of(gs);

            return MEOSFactory.WrapPose(Meos.PoseMakePoint3d(gs?.Ptr ?? IntPtr.Zero, W, X, Y, Z));
        }

        public static Pose? MakePoint3dYpr(Geo gs, double yaw, double pitch, double roll)
        {
            using var _held = MEOSHold.Of(gs);

            return MEOSFactory.WrapPose(Meos.PoseMakePoint3dYpr(gs?.Ptr ?? IntPtr.Zero, yaw, pitch, roll));
        }

        public static Set? SetUnionAgg(Pose[] values)
        {
            using var _held = MEOSHold.Of([.. values]);

            IntPtr _state = IntPtr.Zero;
            foreach (var _v in values)
            {
                if (_v is null)
                {
                    continue;
                }

                _state = Meos.PoseUnionTransfn(_state, _v?.Ptr ?? IntPtr.Zero);
            }

            return MEOSFactory.WrapSet(Meos.SetUnionFinalfn(_state));
        }

    }
}
