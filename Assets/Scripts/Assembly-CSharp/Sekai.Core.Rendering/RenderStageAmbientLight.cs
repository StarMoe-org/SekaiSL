using System;
using UnityEngine;
using UnityEngine.Rendering;

namespace Sekai.Core.Rendering
{
	[global::UnityEngine.ExecuteAlways]
	public class RenderStageAmbientLight : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Color ambientColor = new global::UnityEngine.Color
		{
			a = 1f
		};

		[global::UnityEngine.SerializeField]
		[global::UnityEngine.RangeAttribute(0f, 1f)]
		private float intensity;

		private global::UnityEngine.Color startAmbientColor;

		private float startIntensity;

		private global::UnityEngine.Color switchPreAmbientColor;

		private float switchPreIntensity;

		public float SwitchRate;

		public global::UnityEngine.Color AmbientColor
		{
			get
			{
				return ambientColor;
			}
			set
			{
				ambientColor = value;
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

		private void Update()
		{
			global::UnityEngine.Rendering.RenderPipeline currentPipeline = global::UnityEngine.Rendering.RenderPipelineManager.currentPipeline;
			if (currentPipeline != null && currentPipeline is SekaiRenderPipelineInstance)
			{
				SekaiRenderPipelineInstance sekaiRenderPipelineInstance = currentPipeline as SekaiRenderPipelineInstance;
				if (!sekaiRenderPipelineInstance.disposed)
				{
					sekaiRenderPipelineInstance.LightingParameter.AmbientLightColor = ambientColor;
					sekaiRenderPipelineInstance.LightingParameter.AmbientLightIntensity = intensity;
				}
			}
		}

		public void Awake()
		{
			global::UnityEngine.Color color = ambientColor;
			float num = intensity;
			startAmbientColor = color;
			startIntensity = num;
		}

		public void Reset()
		{
			global::UnityEngine.Color color = startAmbientColor;
			float num = startIntensity;
			SwitchRate = 0f;
			ambientColor = color;
			intensity = num;
		}

		public void ResetRate(float rate)
		{
			global::UnityEngine.Color color = ambientColor;
			global::UnityEngine.Color color2 = startAmbientColor;
			float num = intensity;
			float num2 = startIntensity;
			global::UnityEngine.Color color3 = default;
			float r = color.r;
			float num3 = color2.r - color.r;
			float num7;
			if (!(rate < 0f))
			{
				float num4 = 1f;
				uint num5 = (uint)global::System.BitConverter.SingleToInt32Bits(rate);
				uint num6 = (uint)global::System.BitConverter.SingleToInt32Bits(num4);
				num7 = ((rate == num4) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | num6)) : (((num5 & 0x7FFFFFFF) > 2139095040 && (num5 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : (((num6 & 0x7FFFFFFF) > 2139095040 && (num6 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : (((num5 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : (((num6 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : ((!(rate < num4)) ? num4 : rate))))));
			}
			else
			{
				num7 = 0f;
			}
			color3.r = r + num3 * num7;
			float g = color.g;
			float num8 = color2.g - color.g;
			float num12;
			if (!(rate < 0f))
			{
				float num9 = 1f;
				uint num10 = (uint)global::System.BitConverter.SingleToInt32Bits(rate);
				uint num11 = (uint)global::System.BitConverter.SingleToInt32Bits(num9);
				num12 = ((rate == num9) ? global::System.BitConverter.Int32BitsToSingle((int)(num10 | num11)) : (((num10 & 0x7FFFFFFF) > 2139095040 && (num10 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num10 | 0x400000)) : (((num11 & 0x7FFFFFFF) > 2139095040 && (num11 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num11 | 0x400000)) : (((num10 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num10 | 0x400000)) : (((num11 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num11 | 0x400000)) : ((!(rate < num9)) ? num9 : rate))))));
			}
			else
			{
				num12 = 0f;
			}
			color3.g = g + num8 * num12;
			float b = color.b;
			float num13 = color2.b - color.b;
			float num17;
			if (!(rate < 0f))
			{
				float num14 = 1f;
				uint num15 = (uint)global::System.BitConverter.SingleToInt32Bits(rate);
				uint num16 = (uint)global::System.BitConverter.SingleToInt32Bits(num14);
				num17 = ((rate == num14) ? global::System.BitConverter.Int32BitsToSingle((int)(num15 | num16)) : (((num15 & 0x7FFFFFFF) > 2139095040 && (num15 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num15 | 0x400000)) : (((num16 & 0x7FFFFFFF) > 2139095040 && (num16 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num16 | 0x400000)) : (((num15 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num15 | 0x400000)) : (((num16 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num16 | 0x400000)) : ((!(rate < num14)) ? num14 : rate))))));
			}
			else
			{
				num17 = 0f;
			}
			color3.b = b + num13 * num17;
			float a = color.a;
			float num18 = color2.a - color.a;
			float num22;
			if (!(rate < 0f))
			{
				float num19 = 1f;
				uint num20 = (uint)global::System.BitConverter.SingleToInt32Bits(rate);
				uint num21 = (uint)global::System.BitConverter.SingleToInt32Bits(num19);
				num22 = ((rate == num19) ? global::System.BitConverter.Int32BitsToSingle((int)(num20 | num21)) : (((num20 & 0x7FFFFFFF) > 2139095040 && (num20 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num20 | 0x400000)) : (((num21 & 0x7FFFFFFF) > 2139095040 && (num21 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num21 | 0x400000)) : (((num20 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num20 | 0x400000)) : (((num21 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num21 | 0x400000)) : ((!(rate < num19)) ? num19 : rate))))));
			}
			else
			{
				num22 = 0f;
			}
			color3.a = a + num18 * num22;
			ambientColor = color3;
			float num26;
			if (!(rate < 0f))
			{
				float num23 = 1f;
				uint num24 = (uint)global::System.BitConverter.SingleToInt32Bits(rate);
				uint num25 = (uint)global::System.BitConverter.SingleToInt32Bits(num23);
				num26 = ((rate == num23) ? global::System.BitConverter.Int32BitsToSingle((int)(num24 | num25)) : (((num24 & 0x7FFFFFFF) > 2139095040 && (num24 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num24 | 0x400000)) : (((num25 & 0x7FFFFFFF) > 2139095040 && (num25 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num25 | 0x400000)) : (((num24 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num24 | 0x400000)) : (((num25 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num25 | 0x400000)) : ((!(rate < num23)) ? num23 : rate))))));
			}
			else
			{
				num26 = 0f;
			}
			intensity = num + num26 * (num2 - num);
			SwitchRate = 0f;
		}

		public void SetSwitchPreParameter()
		{
			global::UnityEngine.Color color = ambientColor;
			float num = intensity;
			SwitchRate = 1f;
			switchPreAmbientColor = color;
			switchPreIntensity = num;
		}

		private void LateUpdate()
		{
			float switchRate = SwitchRate;
			if (!(switchRate <= 0f))
			{
				global::UnityEngine.Color color = ambientColor;
				global::UnityEngine.Color color2 = switchPreAmbientColor;
				float num = intensity;
				float num2 = switchPreIntensity;
				global::UnityEngine.Color color3 = default;
				float r = color.r;
				float num3 = color2.r - color.r;
				float num8;
				if (!(switchRate < 0f))
				{
					float num4 = 1f;
					float num5 = switchRate;
					uint num6 = (uint)global::System.BitConverter.SingleToInt32Bits(num5);
					uint num7 = (uint)global::System.BitConverter.SingleToInt32Bits(num4);
					num8 = ((num5 == num4) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | num7)) : (((num6 & 0x7FFFFFFF) > 2139095040 && (num6 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : (((num7 & 0x7FFFFFFF) > 2139095040 && (num7 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num7 | 0x400000)) : (((num6 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : (((num7 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num7 | 0x400000)) : ((!(num5 < num4)) ? num4 : num5))))));
				}
				else
				{
					num8 = 0f;
				}
				color3.r = r + num3 * num8;
				float g = color.g;
				float num9 = color2.g - color.g;
				float num14;
				if (!(switchRate < 0f))
				{
					float num10 = 1f;
					float num11 = switchRate;
					uint num12 = (uint)global::System.BitConverter.SingleToInt32Bits(num11);
					uint num13 = (uint)global::System.BitConverter.SingleToInt32Bits(num10);
					num14 = ((num11 == num10) ? global::System.BitConverter.Int32BitsToSingle((int)(num12 | num13)) : (((num12 & 0x7FFFFFFF) > 2139095040 && (num12 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num12 | 0x400000)) : (((num13 & 0x7FFFFFFF) > 2139095040 && (num13 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num13 | 0x400000)) : (((num12 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num12 | 0x400000)) : (((num13 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num13 | 0x400000)) : ((!(num11 < num10)) ? num10 : num11))))));
				}
				else
				{
					num14 = 0f;
				}
				color3.g = g + num9 * num14;
				float b = color.b;
				float num15 = color2.b - color.b;
				float num20;
				if (!(switchRate < 0f))
				{
					float num16 = 1f;
					float num17 = switchRate;
					uint num18 = (uint)global::System.BitConverter.SingleToInt32Bits(num17);
					uint num19 = (uint)global::System.BitConverter.SingleToInt32Bits(num16);
					num20 = ((num17 == num16) ? global::System.BitConverter.Int32BitsToSingle((int)(num18 | num19)) : (((num18 & 0x7FFFFFFF) > 2139095040 && (num18 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num18 | 0x400000)) : (((num19 & 0x7FFFFFFF) > 2139095040 && (num19 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num19 | 0x400000)) : (((num18 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num18 | 0x400000)) : (((num19 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num19 | 0x400000)) : ((!(num17 < num16)) ? num16 : num17))))));
				}
				else
				{
					num20 = 0f;
				}
				color3.b = b + num15 * num20;
				float a = color.a;
				float num21 = color2.a - color.a;
				float num26;
				if (!(switchRate < 0f))
				{
					float num22 = 1f;
					float num23 = switchRate;
					uint num24 = (uint)global::System.BitConverter.SingleToInt32Bits(num23);
					uint num25 = (uint)global::System.BitConverter.SingleToInt32Bits(num22);
					num26 = ((num23 == num22) ? global::System.BitConverter.Int32BitsToSingle((int)(num24 | num25)) : (((num24 & 0x7FFFFFFF) > 2139095040 && (num24 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num24 | 0x400000)) : (((num25 & 0x7FFFFFFF) > 2139095040 && (num25 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num25 | 0x400000)) : (((num24 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num24 | 0x400000)) : (((num25 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num25 | 0x400000)) : ((!(num23 < num22)) ? num22 : num23))))));
				}
				else
				{
					num26 = 0f;
				}
				color3.a = a + num21 * num26;
				ambientColor = color3;
				float num31;
				if (!(switchRate < 0f))
				{
					float num27 = 1f;
					float num28 = switchRate;
					uint num29 = (uint)global::System.BitConverter.SingleToInt32Bits(num28);
					uint num30 = (uint)global::System.BitConverter.SingleToInt32Bits(num27);
					num31 = ((num28 == num27) ? global::System.BitConverter.Int32BitsToSingle((int)(num29 | num30)) : (((num29 & 0x7FFFFFFF) > 2139095040 && (num29 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num29 | 0x400000)) : (((num30 & 0x7FFFFFFF) > 2139095040 && (num30 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num30 | 0x400000)) : (((num29 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num29 | 0x400000)) : (((num30 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num30 | 0x400000)) : ((!(num28 < num27)) ? num27 : num28))))));
				}
				else
				{
					num31 = 0f;
				}
				intensity = num + num31 * (num2 - num);
			}
		}
	}
}
