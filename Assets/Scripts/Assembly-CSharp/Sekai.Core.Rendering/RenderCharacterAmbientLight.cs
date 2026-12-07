using System;
using UnityEngine;
using UnityEngine.Rendering;

namespace Sekai.Core.Rendering
{
	[global::UnityEngine.ExecuteAlways]
	public class RenderCharacterAmbientLight : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Color color = new global::UnityEngine.Color
		{
			r = 1f,
			g = 1f,
			b = 1f,
			a = 1f
		};

		[global::UnityEngine.RangeAttribute(0f, 1f)]
		[global::UnityEngine.SerializeField]
		private float intensity;

		[global::UnityEngine.RangeAttribute(0f, 1f)]
		[global::UnityEngine.SerializeField]
		private float brightness = 0.2f;

		[global::UnityEngine.RangeAttribute(0f, 9f)]
		[global::UnityEngine.SerializeField]
		private int formationId;

		private global::UnityEngine.Color startColor;

		private float startIntensity;

		private float startBrightness;

		private global::UnityEngine.Color switchPreColor;

		private float switchPreIntensity;

		private float switchPreBrightness;

		private readonly global::UnityEngine.Color spotColor = new global::UnityEngine.Color
		{
			r = 0.5f,
			g = 0.5f,
			b = 0.5f,
			a = 1f
		};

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

		public float Brightness
		{
			get
			{
				return brightness;
			}
			set
			{
				brightness = value;
			}
		}

		public int FormationId
		{
			get
			{
				return formationId;
			}
			set
			{
				formationId = value;
			}
		}

		public bool IsSpotlightTarget { get; set; }

		public float SpotlightIntensity { get; set; }

		private void Update()
		{
			global::UnityEngine.Rendering.RenderPipeline currentPipeline = global::UnityEngine.Rendering.RenderPipelineManager.currentPipeline;
			if (currentPipeline == null || !(currentPipeline is SekaiRenderPipelineInstance))
			{
				return;
			}
			SekaiRenderPipelineInstance sekaiRenderPipelineInstance = currentPipeline as SekaiRenderPipelineInstance;
			if (sekaiRenderPipelineInstance.disposed)
			{
				return;
			}
			int num = formationId;
			if (num < 10)
			{
				bool flag = IsSpotlightTarget;
				RenderLightingParameter lightingParameter = sekaiRenderPipelineInstance.LightingParameter;
				float num2 = SpotlightIntensity;
				global::UnityEngine.Vector4[] characterAmbientLightColorArray = lightingParameter.CharacterAmbientLightColorArray;
				global::UnityEngine.Color color = this.color;
				global::UnityEngine.Color color2 = spotColor;
				global::UnityEngine.Vector4 vector = default;
				float r = color.r;
				float num3 = color2.r - color.r;
				float num8;
				if (!(num2 < 0f))
				{
					float num4 = 1f;
					float num5 = num2;
					uint num6 = (uint)global::System.BitConverter.SingleToInt32Bits(num5);
					uint num7 = (uint)global::System.BitConverter.SingleToInt32Bits(num4);
					num8 = ((num5 == num4) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | num7)) : (((num6 & 0x7FFFFFFF) > 2139095040 && (num6 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : (((num7 & 0x7FFFFFFF) > 2139095040 && (num7 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num7 | 0x400000)) : (((num6 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : (((num7 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num7 | 0x400000)) : ((!(num5 < num4)) ? num4 : num5))))));
				}
				else
				{
					num8 = 0f;
				}
				vector.x = r + num3 * num8;
				float g = color.g;
				float num9 = color2.g - color.g;
				float num14;
				if (!(num2 < 0f))
				{
					float num10 = 1f;
					float num11 = num2;
					uint num12 = (uint)global::System.BitConverter.SingleToInt32Bits(num11);
					uint num13 = (uint)global::System.BitConverter.SingleToInt32Bits(num10);
					num14 = ((num11 == num10) ? global::System.BitConverter.Int32BitsToSingle((int)(num12 | num13)) : (((num12 & 0x7FFFFFFF) > 2139095040 && (num12 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num12 | 0x400000)) : (((num13 & 0x7FFFFFFF) > 2139095040 && (num13 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num13 | 0x400000)) : (((num12 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num12 | 0x400000)) : (((num13 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num13 | 0x400000)) : ((!(num11 < num10)) ? num10 : num11))))));
				}
				else
				{
					num14 = 0f;
				}
				vector.y = g + num9 * num14;
				float b = color.b;
				float num15 = color2.b - color.b;
				float num20;
				if (!(num2 < 0f))
				{
					float num16 = 1f;
					float num17 = num2;
					uint num18 = (uint)global::System.BitConverter.SingleToInt32Bits(num17);
					uint num19 = (uint)global::System.BitConverter.SingleToInt32Bits(num16);
					num20 = ((num17 == num16) ? global::System.BitConverter.Int32BitsToSingle((int)(num18 | num19)) : (((num18 & 0x7FFFFFFF) > 2139095040 && (num18 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num18 | 0x400000)) : (((num19 & 0x7FFFFFFF) > 2139095040 && (num19 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num19 | 0x400000)) : (((num18 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num18 | 0x400000)) : (((num19 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num19 | 0x400000)) : ((!(num17 < num16)) ? num16 : num17))))));
				}
				else
				{
					num20 = 0f;
				}
				vector.z = b + num15 * num20;
				float a = color.a;
				float num21 = color2.a - color.a;
				float num26;
				if (!(num2 < 0f))
				{
					float num22 = 1f;
					float num23 = num2;
					uint num24 = (uint)global::System.BitConverter.SingleToInt32Bits(num23);
					uint num25 = (uint)global::System.BitConverter.SingleToInt32Bits(num22);
					num26 = ((num23 == num22) ? global::System.BitConverter.Int32BitsToSingle((int)(num24 | num25)) : (((num24 & 0x7FFFFFFF) > 2139095040 && (num24 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num24 | 0x400000)) : (((num25 & 0x7FFFFFFF) > 2139095040 && (num25 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num25 | 0x400000)) : (((num24 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num24 | 0x400000)) : (((num25 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num25 | 0x400000)) : ((!(num23 < num22)) ? num22 : num23))))));
				}
				else
				{
					num26 = 0f;
				}
				vector.w = a + num21 * num26;
				characterAmbientLightColorArray[num] = vector;
				RenderLightingParameter lightingParameter2 = sekaiRenderPipelineInstance.LightingParameter;
				float num27 = SpotlightIntensity;
				float[] characterAmbientLightIntensityArray = lightingParameter2.CharacterAmbientLightIntensityArray;
				int num28 = formationId;
				float num29 = intensity;
				float num30 = (flag ? 1f : 0.3f) - num29;
				float num35;
				if (!(num27 < 0f))
				{
					float num31 = 1f;
					float num32 = num27;
					uint num33 = (uint)global::System.BitConverter.SingleToInt32Bits(num32);
					uint num34 = (uint)global::System.BitConverter.SingleToInt32Bits(num31);
					num35 = ((num32 == num31) ? global::System.BitConverter.Int32BitsToSingle((int)(num33 | num34)) : (((num33 & 0x7FFFFFFF) > 2139095040 && (num33 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num33 | 0x400000)) : (((num34 & 0x7FFFFFFF) > 2139095040 && (num34 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num34 | 0x400000)) : (((num33 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num33 | 0x400000)) : (((num34 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num34 | 0x400000)) : ((!(num32 < num31)) ? num31 : num32))))));
				}
				else
				{
					num35 = 0f;
				}
				characterAmbientLightIntensityArray[num28] = num29 + num30 * num35;
				float num36 = SpotlightIntensity;
				float[] characterAmbientLightBrightnessArray = lightingParameter2.CharacterAmbientLightBrightnessArray;
				float num37 = brightness;
				float num38 = ((!flag) ? 0.02f : 0.1f) - num37;
				float num43;
				if (!(num36 < 0f))
				{
					float num39 = 1f;
					float num40 = num36;
					uint num41 = (uint)global::System.BitConverter.SingleToInt32Bits(num40);
					uint num42 = (uint)global::System.BitConverter.SingleToInt32Bits(num39);
					num43 = ((num40 == num39) ? global::System.BitConverter.Int32BitsToSingle((int)(num41 | num42)) : (((num41 & 0x7FFFFFFF) > 2139095040 && (num41 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num41 | 0x400000)) : (((num42 & 0x7FFFFFFF) > 2139095040 && (num42 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num42 | 0x400000)) : (((num41 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num41 | 0x400000)) : (((num42 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num42 | 0x400000)) : ((!(num40 < num39)) ? num39 : num40))))));
				}
				else
				{
					num43 = 0f;
				}
				characterAmbientLightBrightnessArray[num28] = num37 + num38 * num43;
			}
			else
			{
				global::UnityEngine.Debug.LogError("最大キャラ数を超えたFormationIdの指定");
			}
		}

		public void Awake()
		{
			global::UnityEngine.Color color = this.color;
			float num = intensity;
			float num2 = brightness;
			startColor = color;
			startIntensity = num;
			startBrightness = num2;
		}

		public void Reset()
		{
			global::UnityEngine.Color color = startColor;
			float num = startIntensity;
			float num2 = startBrightness;
			IsSpotlightTarget = false;
			SpotlightIntensity = 0f;
			SwitchRate = 0f;
			this.color = color;
			intensity = num;
			brightness = num2;
		}

		public void ResetRate(float rate)
		{
			global::UnityEngine.Color color = this.color;
			global::UnityEngine.Color color2 = startColor;
			float num = intensity;
			float num2 = brightness;
			float num3 = startIntensity;
			float num4 = startBrightness;
			float num5 = SpotlightIntensity;
			global::UnityEngine.Color color3 = default;
			float r = color.r;
			float num6 = color2.r - color.r;
			float num10;
			if (!(rate < 0f))
			{
				float num7 = 1f;
				uint num8 = (uint)global::System.BitConverter.SingleToInt32Bits(rate);
				uint num9 = (uint)global::System.BitConverter.SingleToInt32Bits(num7);
				num10 = ((rate == num7) ? global::System.BitConverter.Int32BitsToSingle((int)(num8 | num9)) : (((num8 & 0x7FFFFFFF) > 2139095040 && (num8 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num8 | 0x400000)) : (((num9 & 0x7FFFFFFF) > 2139095040 && (num9 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num9 | 0x400000)) : (((num8 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num8 | 0x400000)) : (((num9 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num9 | 0x400000)) : ((!(rate < num7)) ? num7 : rate))))));
			}
			else
			{
				num10 = 0f;
			}
			color3.r = r + num6 * num10;
			float g = color.g;
			float num11 = color2.g - color.g;
			float num15;
			if (!(rate < 0f))
			{
				float num12 = 1f;
				uint num13 = (uint)global::System.BitConverter.SingleToInt32Bits(rate);
				uint num14 = (uint)global::System.BitConverter.SingleToInt32Bits(num12);
				num15 = ((rate == num12) ? global::System.BitConverter.Int32BitsToSingle((int)(num13 | num14)) : (((num13 & 0x7FFFFFFF) > 2139095040 && (num13 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num13 | 0x400000)) : (((num14 & 0x7FFFFFFF) > 2139095040 && (num14 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num14 | 0x400000)) : (((num13 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num13 | 0x400000)) : (((num14 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num14 | 0x400000)) : ((!(rate < num12)) ? num12 : rate))))));
			}
			else
			{
				num15 = 0f;
			}
			color3.g = g + num11 * num15;
			float b = color.b;
			float num16 = color2.b - color.b;
			float num20;
			if (!(rate < 0f))
			{
				float num17 = 1f;
				uint num18 = (uint)global::System.BitConverter.SingleToInt32Bits(rate);
				uint num19 = (uint)global::System.BitConverter.SingleToInt32Bits(num17);
				num20 = ((rate == num17) ? global::System.BitConverter.Int32BitsToSingle((int)(num18 | num19)) : (((num18 & 0x7FFFFFFF) > 2139095040 && (num18 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num18 | 0x400000)) : (((num19 & 0x7FFFFFFF) > 2139095040 && (num19 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num19 | 0x400000)) : (((num18 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num18 | 0x400000)) : (((num19 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num19 | 0x400000)) : ((!(rate < num17)) ? num17 : rate))))));
			}
			else
			{
				num20 = 0f;
			}
			color3.b = b + num16 * num20;
			float a = color.a;
			float num21 = color2.a - color.a;
			float num25;
			if (!(rate < 0f))
			{
				float num22 = 1f;
				uint num23 = (uint)global::System.BitConverter.SingleToInt32Bits(rate);
				uint num24 = (uint)global::System.BitConverter.SingleToInt32Bits(num22);
				num25 = ((rate == num22) ? global::System.BitConverter.Int32BitsToSingle((int)(num23 | num24)) : (((num23 & 0x7FFFFFFF) > 2139095040 && (num23 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num23 | 0x400000)) : (((num24 & 0x7FFFFFFF) > 2139095040 && (num24 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num24 | 0x400000)) : (((num23 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num23 | 0x400000)) : (((num24 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num24 | 0x400000)) : ((!(rate < num22)) ? num22 : rate))))));
			}
			else
			{
				num25 = 0f;
			}
			color3.a = a + num21 * num25;
			this.color = color3;
			float num26 = num3 - num;
			float num30;
			if (!(rate < 0f))
			{
				float num27 = 1f;
				uint num28 = (uint)global::System.BitConverter.SingleToInt32Bits(rate);
				uint num29 = (uint)global::System.BitConverter.SingleToInt32Bits(num27);
				num30 = ((rate == num27) ? global::System.BitConverter.Int32BitsToSingle((int)(num28 | num29)) : (((num28 & 0x7FFFFFFF) > 2139095040 && (num28 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num28 | 0x400000)) : (((num29 & 0x7FFFFFFF) > 2139095040 && (num29 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num29 | 0x400000)) : (((num28 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num28 | 0x400000)) : (((num29 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num29 | 0x400000)) : ((!(rate < num27)) ? num27 : rate))))));
			}
			else
			{
				num30 = 0f;
			}
			intensity = num + num26 * num30;
			float num31 = num4 - num2;
			float num35;
			if (!(rate < 0f))
			{
				float num32 = 1f;
				uint num33 = (uint)global::System.BitConverter.SingleToInt32Bits(rate);
				uint num34 = (uint)global::System.BitConverter.SingleToInt32Bits(num32);
				num35 = ((rate == num32) ? global::System.BitConverter.Int32BitsToSingle((int)(num33 | num34)) : (((num33 & 0x7FFFFFFF) > 2139095040 && (num33 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num33 | 0x400000)) : (((num34 & 0x7FFFFFFF) > 2139095040 && (num34 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num34 | 0x400000)) : (((num33 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num33 | 0x400000)) : (((num34 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num34 | 0x400000)) : ((!(rate < num32)) ? num32 : rate))))));
			}
			else
			{
				num35 = 0f;
			}
			brightness = num2 + num31 * num35;
			float num39;
			if (!(rate < 0f))
			{
				float num36 = 1f;
				uint num37 = (uint)global::System.BitConverter.SingleToInt32Bits(rate);
				uint num38 = (uint)global::System.BitConverter.SingleToInt32Bits(num36);
				num39 = ((rate == num36) ? global::System.BitConverter.Int32BitsToSingle((int)(num37 | num38)) : (((num37 & 0x7FFFFFFF) > 2139095040 && (num37 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num37 | 0x400000)) : (((num38 & 0x7FFFFFFF) > 2139095040 && (num38 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num38 | 0x400000)) : (((num37 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num37 | 0x400000)) : (((num38 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num38 | 0x400000)) : ((!(rate < num36)) ? num36 : rate))))));
			}
			else
			{
				num39 = 0f;
			}
			SpotlightIntensity = num5 + num39 * (0f - num5);
			if (rate <= 0f)
			{
				IsSpotlightTarget = false;
			}
			SwitchRate = 0f;
		}

		public void SetSwitchPreParameter()
		{
			global::UnityEngine.Color color = this.color;
			float num = intensity;
			float num2 = brightness;
			SwitchRate = 1f;
			switchPreColor = color;
			switchPreIntensity = num;
			switchPreBrightness = num2;
		}

		private void LateUpdate()
		{
			float switchRate = SwitchRate;
			if (!(switchRate <= 0f))
			{
				global::UnityEngine.Color color = this.color;
				global::UnityEngine.Color color2 = switchPreColor;
				float num = intensity;
				float num2 = brightness;
				float num3 = switchPreIntensity;
				float num4 = switchPreBrightness;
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
				brightness = num2 + num35 * num40;
			}
		}
	}
}
