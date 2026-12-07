using System;
using UnityEngine;
using UnityEngine.Rendering;

namespace Sekai.Core.Rendering
{
	[global::UnityEngine.ExecuteAlways]
	public class RenderFlareLight : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Color color = new global::UnityEngine.Color
		{
			a = 1f
		};

		[global::UnityEngine.SerializeField]
		[global::UnityEngine.RangeAttribute(0f, 2f)]
		private float intensity;

		[global::UnityEngine.SerializeField]
		[global::UnityEngine.RangeAttribute(0f, 10f)]
		private float size = 3f;

		private global::UnityEngine.Color startColor;

		private float startIntensity;

		private float startSize;

		private global::UnityEngine.Color switchPreColor;

		private float switchPreIntensity;

		private float switchPreSize;

		public float SwitchRate;

		public global::UnityEngine.Color Color
		{
			get
			{
				return color;
			}
			set
			{
				color = value;
			}
		}

		public float Intensity
		{
			get
			{
				return intensity;
			}
			set
			{
				intensity = value;
			}
		}

		public float Size
		{
			get
			{
				return size;
			}
			set
			{
				size = value;
			}
		}

		public global::UnityEngine.AnimationCurve IntensityFactorCurve { get; set; }

		public float IntensityFactorByCamera { get; set; }

		private void Awake()
		{
			global::UnityEngine.Color color = this.color;
			float num = intensity;
			float num2 = size;
			startColor = color;
			startIntensity = num;
			startSize = num2;
		}

		private void Update()
		{
			global::UnityEngine.Rendering.RenderPipeline currentPipeline = global::UnityEngine.Rendering.RenderPipelineManager.currentPipeline;
			if (currentPipeline != null && currentPipeline is SekaiRenderPipelineInstance)
			{
				SekaiRenderPipelineInstance sekaiRenderPipelineInstance = currentPipeline as SekaiRenderPipelineInstance;
				if (!sekaiRenderPipelineInstance.disposed)
				{
					float num = IntensityFactorCurve?.Evaluate(IntensityFactorByCamera) ?? 1f;
					sekaiRenderPipelineInstance.LightingParameter.FlareLightPosition = transform.position;
					RenderLightingParameter lightingParameter = sekaiRenderPipelineInstance.LightingParameter;
					float num2 = intensity;
					global::UnityEngine.Color color = this.color;
					lightingParameter.FlareLightColor = new global::UnityEngine.Color
					{
						r = color.r * (num * num2),
						g = color.g * (num * num2),
						b = color.b * (num * num2),
						a = color.a * (num * num2)
					};
					sekaiRenderPipelineInstance.LightingParameter.FlareLightSize = size;
				}
			}
		}

		public void Reset()
		{
			global::UnityEngine.Color color = startColor;
			float num = startIntensity;
			float num2 = startSize;
			SwitchRate = 0f;
			this.color = color;
			intensity = num;
			size = num2;
		}

		public void ResetRate(float rate)
		{
			global::UnityEngine.Color color = this.color;
			global::UnityEngine.Color color2 = startColor;
			float num = intensity;
			float num2 = size;
			float num3 = startIntensity;
			float num4 = startSize;
			global::UnityEngine.Color color3 = default;
			float r = color.r;
			float num5 = color2.r - color.r;
			float num9;
			if (!(rate < 0f))
			{
				float num6 = 1f;
				uint num7 = (uint)global::System.BitConverter.SingleToInt32Bits(rate);
				uint num8 = (uint)global::System.BitConverter.SingleToInt32Bits(num6);
				num9 = ((rate == num6) ? global::System.BitConverter.Int32BitsToSingle((int)(num7 | num8)) : (((num7 & 0x7FFFFFFF) > 2139095040 && (num7 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num7 | 0x400000)) : (((num8 & 0x7FFFFFFF) > 2139095040 && (num8 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num8 | 0x400000)) : (((num7 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num7 | 0x400000)) : (((num8 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num8 | 0x400000)) : ((!(rate < num6)) ? num6 : rate))))));
			}
			else
			{
				num9 = 0f;
			}
			color3.r = r + num5 * num9;
			float g = color.g;
			float num10 = color2.g - color.g;
			float num14;
			if (!(rate < 0f))
			{
				float num11 = 1f;
				uint num12 = (uint)global::System.BitConverter.SingleToInt32Bits(rate);
				uint num13 = (uint)global::System.BitConverter.SingleToInt32Bits(num11);
				num14 = ((rate == num11) ? global::System.BitConverter.Int32BitsToSingle((int)(num12 | num13)) : (((num12 & 0x7FFFFFFF) > 2139095040 && (num12 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num12 | 0x400000)) : (((num13 & 0x7FFFFFFF) > 2139095040 && (num13 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num13 | 0x400000)) : (((num12 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num12 | 0x400000)) : (((num13 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num13 | 0x400000)) : ((!(rate < num11)) ? num11 : rate))))));
			}
			else
			{
				num14 = 0f;
			}
			color3.g = g + num10 * num14;
			float b = color.b;
			float num15 = color2.b - color.b;
			float num19;
			if (!(rate < 0f))
			{
				float num16 = 1f;
				uint num17 = (uint)global::System.BitConverter.SingleToInt32Bits(rate);
				uint num18 = (uint)global::System.BitConverter.SingleToInt32Bits(num16);
				num19 = ((rate == num16) ? global::System.BitConverter.Int32BitsToSingle((int)(num17 | num18)) : (((num17 & 0x7FFFFFFF) > 2139095040 && (num17 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num17 | 0x400000)) : (((num18 & 0x7FFFFFFF) > 2139095040 && (num18 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num18 | 0x400000)) : (((num17 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num17 | 0x400000)) : (((num18 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num18 | 0x400000)) : ((!(rate < num16)) ? num16 : rate))))));
			}
			else
			{
				num19 = 0f;
			}
			color3.b = b + num15 * num19;
			float a = color.a;
			float num20 = color2.a - color.a;
			float num24;
			if (!(rate < 0f))
			{
				float num21 = 1f;
				uint num22 = (uint)global::System.BitConverter.SingleToInt32Bits(rate);
				uint num23 = (uint)global::System.BitConverter.SingleToInt32Bits(num21);
				num24 = ((rate == num21) ? global::System.BitConverter.Int32BitsToSingle((int)(num22 | num23)) : (((num22 & 0x7FFFFFFF) > 2139095040 && (num22 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num22 | 0x400000)) : (((num23 & 0x7FFFFFFF) > 2139095040 && (num23 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num23 | 0x400000)) : (((num22 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num22 | 0x400000)) : (((num23 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num23 | 0x400000)) : ((!(rate < num21)) ? num21 : rate))))));
			}
			else
			{
				num24 = 0f;
			}
			color3.a = a + num20 * num24;
			this.color = color3;
			float num25 = num3 - num;
			float num29;
			if (!(rate < 0f))
			{
				float num26 = 1f;
				uint num27 = (uint)global::System.BitConverter.SingleToInt32Bits(rate);
				uint num28 = (uint)global::System.BitConverter.SingleToInt32Bits(num26);
				num29 = ((rate == num26) ? global::System.BitConverter.Int32BitsToSingle((int)(num27 | num28)) : (((num27 & 0x7FFFFFFF) > 2139095040 && (num27 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num27 | 0x400000)) : (((num28 & 0x7FFFFFFF) > 2139095040 && (num28 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num28 | 0x400000)) : (((num27 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num27 | 0x400000)) : (((num28 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num28 | 0x400000)) : ((!(rate < num26)) ? num26 : rate))))));
			}
			else
			{
				num29 = 0f;
			}
			intensity = num + num25 * num29;
			float num30 = num4 - num2;
			float num34;
			if (!(rate < 0f))
			{
				float num31 = 1f;
				uint num32 = (uint)global::System.BitConverter.SingleToInt32Bits(rate);
				uint num33 = (uint)global::System.BitConverter.SingleToInt32Bits(num31);
				num34 = ((rate == num31) ? global::System.BitConverter.Int32BitsToSingle((int)(num32 | num33)) : (((num32 & 0x7FFFFFFF) > 2139095040 && (num32 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num32 | 0x400000)) : (((num33 & 0x7FFFFFFF) > 2139095040 && (num33 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num33 | 0x400000)) : (((num32 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num32 | 0x400000)) : (((num33 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num33 | 0x400000)) : ((!(rate < num31)) ? num31 : rate))))));
			}
			else
			{
				num34 = 0f;
			}
			size = num2 + num30 * num34;
			SwitchRate = 0f;
		}

		public void SetSwitchPreParameter()
		{
			global::UnityEngine.Color color = this.color;
			float num = intensity;
			float num2 = size;
			SwitchRate = 1f;
			switchPreColor = color;
			switchPreIntensity = num;
			switchPreSize = num2;
		}

		private void LateUpdate()
		{
			float switchRate = SwitchRate;
			if (!(switchRate <= 0f))
			{
				global::UnityEngine.Color color = this.color;
				global::UnityEngine.Color color2 = switchPreColor;
				float num = intensity;
				float num2 = size;
				float num3 = switchPreIntensity;
				float num4 = switchPreSize;
				global::UnityEngine.Color color3 = default;
				float r = color.r;
				float num5 = color2.r - color.r;
				float num10;
				if (!(switchRate < 0f))
				{
					float num6 = 1f;
					float num7 = switchRate;
					uint num8 = (uint)global::System.BitConverter.SingleToInt32Bits(num7);
					uint num9 = (uint)global::System.BitConverter.SingleToInt32Bits(num6);
					num10 = ((num7 == num6) ? global::System.BitConverter.Int32BitsToSingle((int)(num8 | num9)) : (((num8 & 0x7FFFFFFF) > 2139095040 && (num8 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num8 | 0x400000)) : (((num9 & 0x7FFFFFFF) > 2139095040 && (num9 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num9 | 0x400000)) : (((num8 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num8 | 0x400000)) : (((num9 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num9 | 0x400000)) : ((!(num7 < num6)) ? num6 : num7))))));
				}
				else
				{
					num10 = 0f;
				}
				color3.r = r + num5 * num10;
				float g = color.g;
				float num11 = color2.g - color.g;
				float num16;
				if (!(switchRate < 0f))
				{
					float num12 = 1f;
					float num13 = switchRate;
					uint num14 = (uint)global::System.BitConverter.SingleToInt32Bits(num13);
					uint num15 = (uint)global::System.BitConverter.SingleToInt32Bits(num12);
					num16 = ((num13 == num12) ? global::System.BitConverter.Int32BitsToSingle((int)(num14 | num15)) : (((num14 & 0x7FFFFFFF) > 2139095040 && (num14 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num14 | 0x400000)) : (((num15 & 0x7FFFFFFF) > 2139095040 && (num15 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num15 | 0x400000)) : (((num14 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num14 | 0x400000)) : (((num15 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num15 | 0x400000)) : ((!(num13 < num12)) ? num12 : num13))))));
				}
				else
				{
					num16 = 0f;
				}
				color3.g = g + num11 * num16;
				float b = color.b;
				float num17 = color2.b - color.b;
				float num22;
				if (!(switchRate < 0f))
				{
					float num18 = 1f;
					float num19 = switchRate;
					uint num20 = (uint)global::System.BitConverter.SingleToInt32Bits(num19);
					uint num21 = (uint)global::System.BitConverter.SingleToInt32Bits(num18);
					num22 = ((num19 == num18) ? global::System.BitConverter.Int32BitsToSingle((int)(num20 | num21)) : (((num20 & 0x7FFFFFFF) > 2139095040 && (num20 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num20 | 0x400000)) : (((num21 & 0x7FFFFFFF) > 2139095040 && (num21 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num21 | 0x400000)) : (((num20 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num20 | 0x400000)) : (((num21 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num21 | 0x400000)) : ((!(num19 < num18)) ? num18 : num19))))));
				}
				else
				{
					num22 = 0f;
				}
				color3.b = b + num17 * num22;
				float a = color.a;
				float num23 = color2.a - color.a;
				float num28;
				if (!(switchRate < 0f))
				{
					float num24 = 1f;
					float num25 = switchRate;
					uint num26 = (uint)global::System.BitConverter.SingleToInt32Bits(num25);
					uint num27 = (uint)global::System.BitConverter.SingleToInt32Bits(num24);
					num28 = ((num25 == num24) ? global::System.BitConverter.Int32BitsToSingle((int)(num26 | num27)) : (((num26 & 0x7FFFFFFF) > 2139095040 && (num26 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num26 | 0x400000)) : (((num27 & 0x7FFFFFFF) > 2139095040 && (num27 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num27 | 0x400000)) : (((num26 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num26 | 0x400000)) : (((num27 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num27 | 0x400000)) : ((!(num25 < num24)) ? num24 : num25))))));
				}
				else
				{
					num28 = 0f;
				}
				color3.a = a + num23 * num28;
				this.color = color3;
				float num29 = num3 - num;
				float num34;
				if (!(switchRate < 0f))
				{
					float num30 = 1f;
					float num31 = switchRate;
					uint num32 = (uint)global::System.BitConverter.SingleToInt32Bits(num31);
					uint num33 = (uint)global::System.BitConverter.SingleToInt32Bits(num30);
					num34 = ((num31 == num30) ? global::System.BitConverter.Int32BitsToSingle((int)(num32 | num33)) : (((num32 & 0x7FFFFFFF) > 2139095040 && (num32 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num32 | 0x400000)) : (((num33 & 0x7FFFFFFF) > 2139095040 && (num33 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num33 | 0x400000)) : (((num32 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num32 | 0x400000)) : (((num33 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num33 | 0x400000)) : ((!(num31 < num30)) ? num30 : num31))))));
				}
				else
				{
					num34 = 0f;
				}
				intensity = num + num29 * num34;
				float num35 = num4 - num2;
				float num40;
				if (!(switchRate < 0f))
				{
					float num36 = 1f;
					float num37 = switchRate;
					uint num38 = (uint)global::System.BitConverter.SingleToInt32Bits(num37);
					uint num39 = (uint)global::System.BitConverter.SingleToInt32Bits(num36);
					num40 = ((num37 == num36) ? global::System.BitConverter.Int32BitsToSingle((int)(num38 | num39)) : (((num38 & 0x7FFFFFFF) > 2139095040 && (num38 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num38 | 0x400000)) : (((num39 & 0x7FFFFFFF) > 2139095040 && (num39 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num39 | 0x400000)) : (((num38 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num38 | 0x400000)) : (((num39 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num39 | 0x400000)) : ((!(num37 < num36)) ? num36 : num37))))));
				}
				else
				{
					num40 = 0f;
				}
				size = num2 + num35 * num40;
			}
		}
	}
}
