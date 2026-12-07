using System;

namespace UnityEngine.Rendering
{
	[global::System.SerializableAttribute]
	[global::System.ObsoleteAttribute("BatchRendererGroupGlobals and associated cbuffer are now set automatically by Unity. Setting it manually is no longer necessary or supported.")]
	public struct BatchRendererGroupGlobals : global::System.IEquatable<global::UnityEngine.Rendering.BatchRendererGroupGlobals>
	{
		public const string kGlobalsPropertyName = "unity_DOTSInstanceGlobalValues";

		public static readonly int kGlobalsPropertyId = global::UnityEngine.Shader.PropertyToID("unity_DOTSInstanceGlobalValues");

		public global::UnityEngine.Vector4 ProbesOcclusion;

		public global::UnityEngine.Vector4 SpecCube0_HDR;

		public global::UnityEngine.Vector4 SpecCube1_HDR;

		public SHCoefficients SHCoefficients;

		public static BatchRendererGroupGlobals Default
		{
			get
			{
				global::UnityEngine.Vector4 one = global::UnityEngine.Vector4.one;
				global::UnityEngine.Vector4 defaultTextureHDRDecodeValues = global::UnityEngine.ReflectionProbe.defaultTextureHDRDecodeValues;
				SphericalHarmonicsL2 ambientProbe = global::UnityEngine.RenderSettings.ambientProbe;
				SHCoefficients sHCoefficients = default;
				sHCoefficients = new SHCoefficients(ambientProbe);
				return new BatchRendererGroupGlobals
				{
					ProbesOcclusion = one,
					SpecCube0_HDR = defaultTextureHDRDecodeValues,
					SpecCube1_HDR = defaultTextureHDRDecodeValues,
					SHCoefficients = sHCoefficients
				};
			}
		}

		public bool Equals(BatchRendererGroupGlobals other)
		{
			if (ProbesOcclusion.x == other.ProbesOcclusion.x && ProbesOcclusion.y == other.ProbesOcclusion.y && ProbesOcclusion.z == other.ProbesOcclusion.z && ProbesOcclusion.w == other.ProbesOcclusion.w && SpecCube0_HDR.x == other.SpecCube0_HDR.x && SpecCube0_HDR.y == other.SpecCube0_HDR.y && SpecCube0_HDR.z == other.SpecCube0_HDR.z && SpecCube0_HDR.w == other.SpecCube0_HDR.w && SpecCube1_HDR.x == other.SpecCube1_HDR.x && SpecCube1_HDR.y == other.SpecCube1_HDR.y && SpecCube1_HDR.z == other.SpecCube1_HDR.z && SpecCube1_HDR.w == other.SpecCube1_HDR.w)
			{
				return SHCoefficients.Equals(other.SHCoefficients);
			}
			return false;
		}

		public override bool Equals(object obj)
		{
			if (obj != null && obj is BatchRendererGroupGlobals)
			{
				return Equals((BatchRendererGroupGlobals)obj);
			}
			return false;
		}

		public override int GetHashCode()
		{
			return global::System.HashCode.Combine(ProbesOcclusion, SpecCube0_HDR, SpecCube1_HDR, SHCoefficients);
		}

		public static bool operator ==(BatchRendererGroupGlobals left, BatchRendererGroupGlobals right)
		{
			return ((BatchRendererGroupGlobals)left).Equals(right);
		}

		public static bool operator !=(BatchRendererGroupGlobals left, BatchRendererGroupGlobals right)
		{
			return !((BatchRendererGroupGlobals)left).Equals(right);
		}
	}
}
