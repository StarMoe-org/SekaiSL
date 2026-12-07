using System;
using UnityEngine.Serialization;

namespace UnityEngine.Rendering
{
	[global::System.SerializableAttribute]
	public sealed class LensFlareDataElementSRP
	{
		public bool visible;

		public float position;

		public global::UnityEngine.Vector2 positionOffset;

		public float angularOffset;

		public global::UnityEngine.Vector2 translationScale;

		[global::UnityEngine.SerializeField]
		[global::UnityEngine.MinAttribute(0f)]
		[global::UnityEngine.Serialization.FormerlySerializedAsAttribute("localIntensity")]
		private float m_LocalIntensity;

		public global::UnityEngine.Texture lensFlareTexture;

		public float uniformScale;

		public global::UnityEngine.Vector2 sizeXY;

		public bool allowMultipleElement;

		[global::UnityEngine.SerializeField]
		[global::UnityEngine.Serialization.FormerlySerializedAsAttribute("count")]
		[global::UnityEngine.MinAttribute(1f)]
		private int m_Count;

		public bool preserveAspectRatio;

		public float rotation;

		public global::UnityEngine.Color tint;

		public SRPLensFlareBlendMode blendMode;

		public bool autoRotate;

		public SRPLensFlareType flareType;

		public bool modulateByLightColor;

		[global::UnityEngine.SerializeField]
		private bool isFoldOpened;

		public SRPLensFlareDistribution distribution;

		public float lengthSpread;

		public global::UnityEngine.AnimationCurve positionCurve;

		public global::UnityEngine.AnimationCurve scaleCurve;

		public int seed;

		public global::UnityEngine.Gradient colorGradient;

		[global::UnityEngine.RangeAttribute(0f, 1f)]
		[global::UnityEngine.SerializeField]
		[global::UnityEngine.Serialization.FormerlySerializedAsAttribute("intensityVariation")]
		private float m_IntensityVariation;

		public global::UnityEngine.Vector2 positionVariation;

		public float scaleVariation;

		public float rotationVariation;

		public bool enableRadialDistortion;

		public global::UnityEngine.Vector2 targetSizeDistortion;

		public global::UnityEngine.AnimationCurve distortionCurve;

		public bool distortionRelativeToCenter;

		[global::UnityEngine.Serialization.FormerlySerializedAsAttribute("fallOff")]
		[global::UnityEngine.RangeAttribute(0f, 1f)]
		[global::UnityEngine.SerializeField]
		private float m_FallOff;

		[global::UnityEngine.RangeAttribute(0f, 1f)]
		[global::UnityEngine.SerializeField]
		[global::UnityEngine.Serialization.FormerlySerializedAsAttribute("edgeOffset")]
		private float m_EdgeOffset;

		[global::UnityEngine.Serialization.FormerlySerializedAsAttribute("sideCount")]
		[global::UnityEngine.MinAttribute(3f)]
		[global::UnityEngine.SerializeField]
		private int m_SideCount;

		[global::UnityEngine.Serialization.FormerlySerializedAsAttribute("sdfRoundness")]
		[global::UnityEngine.RangeAttribute(0f, 1f)]
		[global::UnityEngine.SerializeField]
		private float m_SdfRoundness;

		public bool inverseSDF;

		public float uniformAngle;

		public global::UnityEngine.AnimationCurve uniformAngleCurve;

		public float localIntensity
		{
			get
			{
				return m_LocalIntensity;
			}
			set
			{
				float num = 0f;
				uint num2 = (uint)global::System.BitConverter.SingleToInt32Bits(value);
				uint num3 = (uint)global::System.BitConverter.SingleToInt32Bits(num);
				m_LocalIntensity = ((value == num) ? global::System.BitConverter.Int32BitsToSingle((int)(num2 & num3)) : (((num2 & 0x7FFFFFFF) > 2139095040 && (num2 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num2 | 0x400000)) : (((num3 & 0x7FFFFFFF) > 2139095040 && (num3 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num3 | 0x400000)) : (((num2 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num2 | 0x400000)) : (((num3 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num3 | 0x400000)) : ((!(value > num)) ? num : value))))));
			}
		}

		public int count
		{
			get
			{
				return m_Count;
			}
			set
			{
				m_Count = ((value <= 1) ? 1 : value);
			}
		}

		public float intensityVariation
		{
			get
			{
				return m_IntensityVariation;
			}
			set
			{
				float num = 0f;
				uint num2 = (uint)global::System.BitConverter.SingleToInt32Bits(value);
				uint num3 = (uint)global::System.BitConverter.SingleToInt32Bits(num);
				m_IntensityVariation = ((value == num) ? global::System.BitConverter.Int32BitsToSingle((int)(num2 & num3)) : (((num2 & 0x7FFFFFFF) > 2139095040 && (num2 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num2 | 0x400000)) : (((num3 & 0x7FFFFFFF) > 2139095040 && (num3 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num3 | 0x400000)) : (((num2 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num2 | 0x400000)) : (((num3 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num3 | 0x400000)) : ((!(value > num)) ? num : value))))));
			}
		}

		public float fallOff
		{
			get
			{
				return m_FallOff;
			}
			set
			{
				float num4;
				if (!(value < 0f))
				{
					float num = 1f;
					uint num2 = (uint)global::System.BitConverter.SingleToInt32Bits(value);
					uint num3 = (uint)global::System.BitConverter.SingleToInt32Bits(num);
					num4 = ((value == num) ? global::System.BitConverter.Int32BitsToSingle((int)(num2 | num3)) : (((num2 & 0x7FFFFFFF) > 2139095040 && (num2 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num2 | 0x400000)) : (((num3 & 0x7FFFFFFF) > 2139095040 && (num3 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num3 | 0x400000)) : (((num2 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num2 | 0x400000)) : (((num3 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num3 | 0x400000)) : ((!(value < num)) ? num : value))))));
				}
				else
				{
					num4 = 0f;
				}
				m_FallOff = num4;
			}
		}

		public float edgeOffset
		{
			get
			{
				return m_EdgeOffset;
			}
			set
			{
				float num4;
				if (!(value < 0f))
				{
					float num = 1f;
					uint num2 = (uint)global::System.BitConverter.SingleToInt32Bits(value);
					uint num3 = (uint)global::System.BitConverter.SingleToInt32Bits(num);
					num4 = ((value == num) ? global::System.BitConverter.Int32BitsToSingle((int)(num2 | num3)) : (((num2 & 0x7FFFFFFF) > 2139095040 && (num2 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num2 | 0x400000)) : (((num3 & 0x7FFFFFFF) > 2139095040 && (num3 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num3 | 0x400000)) : (((num2 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num2 | 0x400000)) : (((num3 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num3 | 0x400000)) : ((!(value < num)) ? num : value))))));
				}
				else
				{
					num4 = 0f;
				}
				m_EdgeOffset = num4;
			}
		}

		public int sideCount
		{
			get
			{
				return m_SideCount;
			}
			set
			{
				m_SideCount = ((value <= 3) ? 3 : value);
			}
		}

		public float sdfRoundness
		{
			get
			{
				return m_SdfRoundness;
			}
			set
			{
				float num4;
				if (!(value < 0f))
				{
					float num = 1f;
					uint num2 = (uint)global::System.BitConverter.SingleToInt32Bits(value);
					uint num3 = (uint)global::System.BitConverter.SingleToInt32Bits(num);
					num4 = ((value == num) ? global::System.BitConverter.Int32BitsToSingle((int)(num2 | num3)) : (((num2 & 0x7FFFFFFF) > 2139095040 && (num2 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num2 | 0x400000)) : (((num3 & 0x7FFFFFFF) > 2139095040 && (num3 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num3 | 0x400000)) : (((num2 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num2 | 0x400000)) : (((num3 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num3 | 0x400000)) : ((!(value < num)) ? num : value))))));
				}
				else
				{
					num4 = 0f;
				}
				m_SdfRoundness = num4;
			}
		}

		public LensFlareDataElementSRP()
		{
			lensFlareTexture = null;
			visible = true;
			m_LocalIntensity = 1f;
			positionOffset.y = 0f;
			angularOffset = 0f;
			position = 0f;
			positionOffset.x = 0f;
			translationScale = new global::UnityEngine.Vector2
			{
				x = 1f,
				y = 1f
			};
			uniformScale = 1f;
			global::UnityEngine.Vector2 one = global::UnityEngine.Vector2.one;
			m_Count = 5;
			tint.a = 0.5f;
			blendMode = SRPLensFlareBlendMode.Additive;
			rotation = 0f;
			tint.r = 1f;
			tint.g = 1f;
			tint.b = 1f;
			allowMultipleElement = false;
			autoRotate = false;
			isFoldOpened = true;
			flareType = SRPLensFlareType.Circle;
			sizeXY = one;
			distribution = SRPLensFlareDistribution.Uniform;
			lengthSpread = 1f;
			colorGradient = new global::UnityEngine.Gradient();
			global::UnityEngine.Gradient gradient = colorGradient;
			global::UnityEngine.GradientColorKey[] array = new global::UnityEngine.GradientColorKey[2];
			global::UnityEngine.GradientColorKey gradientColorKey = default;
			gradientColorKey = new global::UnityEngine.GradientColorKey(new global::UnityEngine.Color
			{
				r = 1f,
				g = 1f,
				b = 1f,
				a = 1f
			}, 0f);
			array[0] = gradientColorKey;
			global::UnityEngine.GradientColorKey gradientColorKey2 = default;
			gradientColorKey2 = new global::UnityEngine.GradientColorKey(new global::UnityEngine.Color
			{
				r = 1f,
				g = 1f,
				b = 1f,
				a = 1f
			}, 1f);
			array[1] = gradientColorKey2;
			global::UnityEngine.GradientAlphaKey[] array2 = new global::UnityEngine.GradientAlphaKey[2];
			global::UnityEngine.GradientAlphaKey gradientAlphaKey = default;
			array2[0] = new global::UnityEngine.GradientAlphaKey(1f, 0f);
			global::UnityEngine.GradientAlphaKey gradientAlphaKey2 = default;
			array2[1] = new global::UnityEngine.GradientAlphaKey(1f, 1f);
			gradient.SetKeys(array, array2);
			global::UnityEngine.Keyframe[] array3 = new global::UnityEngine.Keyframe[2];
			global::UnityEngine.Keyframe keyframe = default;
			array3[0] = new global::UnityEngine.Keyframe(0f, 0f, 1f, 1f);
			global::UnityEngine.Keyframe keyframe2 = default;
			keyframe2 = new global::UnityEngine.Keyframe(1f, 1f, 1f, -1f);
			int num = array3.Length;
			array3[1] = keyframe2;
			positionCurve = new global::UnityEngine.AnimationCurve(array3);
			global::UnityEngine.Keyframe[] array4 = new global::UnityEngine.Keyframe[2];
			global::UnityEngine.Keyframe keyframe3 = default;
			array4[0] = new global::UnityEngine.Keyframe(0f, 1f);
			global::UnityEngine.Keyframe keyframe4 = default;
			keyframe4 = new global::UnityEngine.Keyframe(1f, 1f);
			int num2 = array4.Length;
			array4[1] = keyframe4;
			scaleCurve = new global::UnityEngine.AnimationCurve(array4);
			global::UnityEngine.Keyframe[] array5 = new global::UnityEngine.Keyframe[2];
			global::UnityEngine.Keyframe keyframe5 = default;
			array5[0] = new global::UnityEngine.Keyframe(0f, 0f);
			global::UnityEngine.Keyframe keyframe6 = default;
			keyframe6 = new global::UnityEngine.Keyframe(1f, 0f);
			int num3 = array5.Length;
			array5[1] = keyframe6;
			uniformAngleCurve = new global::UnityEngine.AnimationCurve(array5);
			seed = 0;
			m_IntensityVariation = 0.75f;
			positionVariation = new global::UnityEngine.Vector2
			{
				x = 1f
			};
			scaleVariation = 1f;
			rotationVariation = 180f;
			enableRadialDistortion = false;
			targetSizeDistortion = global::UnityEngine.Vector2.one;
			global::UnityEngine.Keyframe[] array6 = new global::UnityEngine.Keyframe[2];
			global::UnityEngine.Keyframe keyframe7 = default;
			array6[0] = new global::UnityEngine.Keyframe(0f, 0f, 1f, 1f);
			global::UnityEngine.Keyframe keyframe8 = default;
			keyframe8 = new global::UnityEngine.Keyframe(1f, 1f, 1f, -1f);
			int num4 = array6.Length;
			array6[1] = keyframe8;
			distortionCurve = new global::UnityEngine.AnimationCurve(array6);
			distortionRelativeToCenter = false;
			m_SideCount = 6;
			m_SdfRoundness = 0f;
			m_FallOff = 1f;
			m_EdgeOffset = 0.1f;
			inverseSDF = false;
		}
	}
}
