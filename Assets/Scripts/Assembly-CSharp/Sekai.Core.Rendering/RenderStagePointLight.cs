using System;
using UnityEngine;
using UnityEngine.Rendering;

namespace Sekai.Core.Rendering
{
	[global::UnityEngine.ExecuteAlways]
	public class RenderStagePointLight : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.RangeAttribute(0f, 2f)]
		[global::UnityEngine.SerializeField]
		private int lightId;

		[global::UnityEngine.SerializeField]
		internal global::UnityEngine.Color lightColor;

		[global::UnityEngine.SerializeField]
		[global::UnityEngine.RangeAttribute(0f, 1f)]
		private float intensity = 1f;

		[global::UnityEngine.SerializeField]
		private float near;

		[global::UnityEngine.SerializeField]
		private float far;

		private global::UnityEngine.Color startLightColor;

		private float startIntensity;

		private float startNear;

		private float startFar;

		private global::UnityEngine.Vector3 startPosition;

		private global::UnityEngine.Color switchPreLightColor;

		private float switchPreIntensity;

		private float switchPreNear;

		private float switchPreFar;

		private global::UnityEngine.Vector3 switchPrePosition;

		public float SwitchRate;

		public int LightId
		{
			get
			{
				return lightId;
			}
			set
			{
				lightId = value;
			}
		}

		public global::UnityEngine.Color LightColor
		{
			get
			{
				return lightColor;
			}
			set
			{
				lightColor = value;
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

		public float Near
		{
			get
			{
				return near;
			}
			set
			{
				near = value;
			}
		}

		public float Far
		{
			get
			{
				return far;
			}
			set
			{
				far = value;
			}
		}

		public global::UnityEngine.Vector3 Position
		{
			get
			{
				return transform.position;
			}
			set
			{
				transform.position = value;
			}
		}

		private void Update()
		{
			global::UnityEngine.Rendering.RenderPipeline currentPipeline = global::UnityEngine.Rendering.RenderPipelineManager.currentPipeline;
			if (currentPipeline == null || !(currentPipeline is SekaiRenderPipelineInstance))
			{
				return;
			}
			SekaiRenderPipelineInstance sekaiRenderPipelineInstance = currentPipeline as SekaiRenderPipelineInstance;
			if (!sekaiRenderPipelineInstance.disposed)
			{
				global::UnityEngine.Vector4[] stagePointLightColorArray = sekaiRenderPipelineInstance.LightingParameter.StagePointLightColorArray;
				int num = lightId;
				global::UnityEngine.Color color = lightColor;
				float num2 = intensity;
				stagePointLightColorArray[num] = new global::UnityEngine.Vector4
				{
					x = color.r * num2,
					y = color.g * num2,
					z = color.b * num2,
					w = color.a * num2
				};
				global::UnityEngine.Vector4[] stagePointLightPositionArray = sekaiRenderPipelineInstance.LightingParameter.StagePointLightPositionArray;
				int num3 = lightId;
				global::UnityEngine.Vector3 position = transform.position;
				stagePointLightPositionArray[num3] = new global::UnityEngine.Vector4
				{
					x = position.x,
					y = position.y,
					z = position.z
				};
				global::UnityEngine.Vector4[] stagePointLightNearFarArray = sekaiRenderPipelineInstance.LightingParameter.StagePointLightNearFarArray;
				int num4 = lightId;
				if ((uint)num4 >= (uint)stagePointLightNearFarArray.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				float x = near;
				float y = far;
				stagePointLightNearFarArray[num4] = new global::UnityEngine.Vector4
				{
					x = x,
					y = y
				};
			}
		}

		public void Awake()
		{
			global::UnityEngine.Color color = lightColor;
			float num = intensity;
			float num2 = near;
			float num3 = far;
			startLightColor = color;
			startIntensity = num;
			startNear = num2;
			startFar = num3;
			startPosition = Position;
		}

		public void Reset()
		{
			global::UnityEngine.Color color = startLightColor;
			float num = startIntensity;
			float num2 = startNear;
			float num3 = startFar;
			global::UnityEngine.Vector3 position = startPosition;
			lightColor = color;
			intensity = num;
			near = num2;
			far = num3;
			Position = position;
			SwitchRate = 0f;
		}

		public void ResetRate(float rate)
		{
			global::UnityEngine.Color color = lightColor;
			global::UnityEngine.Color color2 = startLightColor;
			float num = intensity;
			float num2 = near;
			float num3 = startIntensity;
			float num4 = startNear;
			float num5 = far;
			float num6 = startFar;
			global::UnityEngine.Color color3 = default;
			float r = color.r;
			float num7 = color2.r - color.r;
			float num11;
			if (!(rate < 0f))
			{
				float num8 = 1f;
				uint num9 = (uint)global::System.BitConverter.SingleToInt32Bits(rate);
				uint num10 = (uint)global::System.BitConverter.SingleToInt32Bits(num8);
				num11 = ((rate == num8) ? global::System.BitConverter.Int32BitsToSingle((int)(num9 | num10)) : (((num9 & 0x7FFFFFFF) > 2139095040 && (num9 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num9 | 0x400000)) : (((num10 & 0x7FFFFFFF) > 2139095040 && (num10 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num10 | 0x400000)) : (((num9 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num9 | 0x400000)) : (((num10 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num10 | 0x400000)) : ((!(rate < num8)) ? num8 : rate))))));
			}
			else
			{
				num11 = 0f;
			}
			color3.r = r + num7 * num11;
			float g = color.g;
			float num12 = color2.g - color.g;
			float num16;
			if (!(rate < 0f))
			{
				float num13 = 1f;
				uint num14 = (uint)global::System.BitConverter.SingleToInt32Bits(rate);
				uint num15 = (uint)global::System.BitConverter.SingleToInt32Bits(num13);
				num16 = ((rate == num13) ? global::System.BitConverter.Int32BitsToSingle((int)(num14 | num15)) : (((num14 & 0x7FFFFFFF) > 2139095040 && (num14 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num14 | 0x400000)) : (((num15 & 0x7FFFFFFF) > 2139095040 && (num15 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num15 | 0x400000)) : (((num14 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num14 | 0x400000)) : (((num15 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num15 | 0x400000)) : ((!(rate < num13)) ? num13 : rate))))));
			}
			else
			{
				num16 = 0f;
			}
			color3.g = g + num12 * num16;
			float b = color.b;
			float num17 = color2.b - color.b;
			float num21;
			if (!(rate < 0f))
			{
				float num18 = 1f;
				uint num19 = (uint)global::System.BitConverter.SingleToInt32Bits(rate);
				uint num20 = (uint)global::System.BitConverter.SingleToInt32Bits(num18);
				num21 = ((rate == num18) ? global::System.BitConverter.Int32BitsToSingle((int)(num19 | num20)) : (((num19 & 0x7FFFFFFF) > 2139095040 && (num19 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num19 | 0x400000)) : (((num20 & 0x7FFFFFFF) > 2139095040 && (num20 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num20 | 0x400000)) : (((num19 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num19 | 0x400000)) : (((num20 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num20 | 0x400000)) : ((!(rate < num18)) ? num18 : rate))))));
			}
			else
			{
				num21 = 0f;
			}
			color3.b = b + num17 * num21;
			float a = color.a;
			float num22 = color2.a - color.a;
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
			color3.a = a + num22 * num26;
			lightColor = color3;
			float num27 = num3 - num;
			float num31;
			if (!(rate < 0f))
			{
				float num28 = 1f;
				uint num29 = (uint)global::System.BitConverter.SingleToInt32Bits(rate);
				uint num30 = (uint)global::System.BitConverter.SingleToInt32Bits(num28);
				num31 = ((rate == num28) ? global::System.BitConverter.Int32BitsToSingle((int)(num29 | num30)) : (((num29 & 0x7FFFFFFF) > 2139095040 && (num29 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num29 | 0x400000)) : (((num30 & 0x7FFFFFFF) > 2139095040 && (num30 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num30 | 0x400000)) : (((num29 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num29 | 0x400000)) : (((num30 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num30 | 0x400000)) : ((!(rate < num28)) ? num28 : rate))))));
			}
			else
			{
				num31 = 0f;
			}
			intensity = num + num27 * num31;
			float num32 = num4 - num2;
			float num36;
			if (!(rate < 0f))
			{
				float num33 = 1f;
				uint num34 = (uint)global::System.BitConverter.SingleToInt32Bits(rate);
				uint num35 = (uint)global::System.BitConverter.SingleToInt32Bits(num33);
				num36 = ((rate == num33) ? global::System.BitConverter.Int32BitsToSingle((int)(num34 | num35)) : (((num34 & 0x7FFFFFFF) > 2139095040 && (num34 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num34 | 0x400000)) : (((num35 & 0x7FFFFFFF) > 2139095040 && (num35 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num35 | 0x400000)) : (((num34 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num34 | 0x400000)) : (((num35 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num35 | 0x400000)) : ((!(rate < num33)) ? num33 : rate))))));
			}
			else
			{
				num36 = 0f;
			}
			near = num2 + num32 * num36;
			float num40;
			if (!(rate < 0f))
			{
				float num37 = 1f;
				uint num38 = (uint)global::System.BitConverter.SingleToInt32Bits(rate);
				uint num39 = (uint)global::System.BitConverter.SingleToInt32Bits(num37);
				num40 = ((rate == num37) ? global::System.BitConverter.Int32BitsToSingle((int)(num38 | num39)) : (((num38 & 0x7FFFFFFF) > 2139095040 && (num38 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num38 | 0x400000)) : (((num39 & 0x7FFFFFFF) > 2139095040 && (num39 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num39 | 0x400000)) : (((num38 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num38 | 0x400000)) : (((num39 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num39 | 0x400000)) : ((!(rate < num37)) ? num37 : rate))))));
			}
			else
			{
				num40 = 0f;
			}
			far = num5 + num40 * (num6 - num5);
			global::UnityEngine.Vector3 position = Position;
			float x = startPosition.x;
			float y = startPosition.y;
			float z = startPosition.z;
			global::UnityEngine.Vector3 position2 = default;
			float x2 = position.x;
			float num44;
			if (!(rate < 0f))
			{
				float num41 = 1f;
				uint num42 = (uint)global::System.BitConverter.SingleToInt32Bits(rate);
				uint num43 = (uint)global::System.BitConverter.SingleToInt32Bits(num41);
				num44 = ((rate == num41) ? global::System.BitConverter.Int32BitsToSingle((int)(num42 | num43)) : (((num42 & 0x7FFFFFFF) > 2139095040 && (num42 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num42 | 0x400000)) : (((num43 & 0x7FFFFFFF) > 2139095040 && (num43 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num43 | 0x400000)) : (((num42 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num42 | 0x400000)) : (((num43 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num43 | 0x400000)) : ((!(rate < num41)) ? num41 : rate))))));
			}
			else
			{
				num44 = 0f;
			}
			position2.x = x2 + num44 * (x - position.x);
			float y2 = position.y;
			float num48;
			if (!(rate < 0f))
			{
				float num45 = 1f;
				uint num46 = (uint)global::System.BitConverter.SingleToInt32Bits(rate);
				uint num47 = (uint)global::System.BitConverter.SingleToInt32Bits(num45);
				num48 = ((rate == num45) ? global::System.BitConverter.Int32BitsToSingle((int)(num46 | num47)) : (((num46 & 0x7FFFFFFF) > 2139095040 && (num46 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num46 | 0x400000)) : (((num47 & 0x7FFFFFFF) > 2139095040 && (num47 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num47 | 0x400000)) : (((num46 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num46 | 0x400000)) : (((num47 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num47 | 0x400000)) : ((!(rate < num45)) ? num45 : rate))))));
			}
			else
			{
				num48 = 0f;
			}
			position2.y = y2 + num48 * (y - position.y);
			float z2 = position.z;
			float num52;
			if (!(rate < 0f))
			{
				float num49 = 1f;
				uint num50 = (uint)global::System.BitConverter.SingleToInt32Bits(rate);
				uint num51 = (uint)global::System.BitConverter.SingleToInt32Bits(num49);
				num52 = ((rate == num49) ? global::System.BitConverter.Int32BitsToSingle((int)(num50 | num51)) : (((num50 & 0x7FFFFFFF) > 2139095040 && (num50 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num50 | 0x400000)) : (((num51 & 0x7FFFFFFF) > 2139095040 && (num51 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num51 | 0x400000)) : (((num50 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num50 | 0x400000)) : (((num51 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num51 | 0x400000)) : ((!(rate < num49)) ? num49 : rate))))));
			}
			else
			{
				num52 = 0f;
			}
			position2.z = z2 + num52 * (z - position.z);
			Position = position2;
			SwitchRate = 0f;
		}

		public void SetSwitchPreParameter()
		{
			global::UnityEngine.Color color = lightColor;
			float num = intensity;
			float num2 = near;
			float num3 = far;
			SwitchRate = 1f;
			switchPreLightColor = color;
			switchPreIntensity = num;
			switchPreNear = num2;
			switchPreFar = num3;
			switchPrePosition = Position;
		}

		private void LateUpdate()
		{
			float switchRate = SwitchRate;
			if (!(switchRate <= 0f))
			{
				global::UnityEngine.Color color = lightColor;
				global::UnityEngine.Color color2 = switchPreLightColor;
				float num = intensity;
				float num2 = near;
				float num3 = switchPreIntensity;
				float num4 = switchPreNear;
				float num5 = far;
				float num6 = switchPreFar;
				global::UnityEngine.Color color3 = default;
				float r = color.r;
				float num7 = color2.r - color.r;
				float num12;
				if (!(switchRate < 0f))
				{
					float num8 = 1f;
					float num9 = switchRate;
					uint num10 = (uint)global::System.BitConverter.SingleToInt32Bits(num9);
					uint num11 = (uint)global::System.BitConverter.SingleToInt32Bits(num8);
					num12 = ((num9 == num8) ? global::System.BitConverter.Int32BitsToSingle((int)(num10 | num11)) : (((num10 & 0x7FFFFFFF) > 2139095040 && (num10 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num10 | 0x400000)) : (((num11 & 0x7FFFFFFF) > 2139095040 && (num11 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num11 | 0x400000)) : (((num10 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num10 | 0x400000)) : (((num11 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num11 | 0x400000)) : ((!(num9 < num8)) ? num8 : num9))))));
				}
				else
				{
					num12 = 0f;
				}
				color3.r = r + num7 * num12;
				float g = color.g;
				float num13 = color2.g - color.g;
				float num18;
				if (!(switchRate < 0f))
				{
					float num14 = 1f;
					float num15 = switchRate;
					uint num16 = (uint)global::System.BitConverter.SingleToInt32Bits(num15);
					uint num17 = (uint)global::System.BitConverter.SingleToInt32Bits(num14);
					num18 = ((num15 == num14) ? global::System.BitConverter.Int32BitsToSingle((int)(num16 | num17)) : (((num16 & 0x7FFFFFFF) > 2139095040 && (num16 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num16 | 0x400000)) : (((num17 & 0x7FFFFFFF) > 2139095040 && (num17 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num17 | 0x400000)) : (((num16 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num16 | 0x400000)) : (((num17 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num17 | 0x400000)) : ((!(num15 < num14)) ? num14 : num15))))));
				}
				else
				{
					num18 = 0f;
				}
				color3.g = g + num13 * num18;
				float b = color.b;
				float num19 = color2.b - color.b;
				float num24;
				if (!(switchRate < 0f))
				{
					float num20 = 1f;
					float num21 = switchRate;
					uint num22 = (uint)global::System.BitConverter.SingleToInt32Bits(num21);
					uint num23 = (uint)global::System.BitConverter.SingleToInt32Bits(num20);
					num24 = ((num21 == num20) ? global::System.BitConverter.Int32BitsToSingle((int)(num22 | num23)) : (((num22 & 0x7FFFFFFF) > 2139095040 && (num22 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num22 | 0x400000)) : (((num23 & 0x7FFFFFFF) > 2139095040 && (num23 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num23 | 0x400000)) : (((num22 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num22 | 0x400000)) : (((num23 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num23 | 0x400000)) : ((!(num21 < num20)) ? num20 : num21))))));
				}
				else
				{
					num24 = 0f;
				}
				color3.b = b + num19 * num24;
				float a = color.a;
				float num25 = color2.a - color.a;
				float num30;
				if (!(switchRate < 0f))
				{
					float num26 = 1f;
					float num27 = switchRate;
					uint num28 = (uint)global::System.BitConverter.SingleToInt32Bits(num27);
					uint num29 = (uint)global::System.BitConverter.SingleToInt32Bits(num26);
					num30 = ((num27 == num26) ? global::System.BitConverter.Int32BitsToSingle((int)(num28 | num29)) : (((num28 & 0x7FFFFFFF) > 2139095040 && (num28 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num28 | 0x400000)) : (((num29 & 0x7FFFFFFF) > 2139095040 && (num29 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num29 | 0x400000)) : (((num28 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num28 | 0x400000)) : (((num29 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num29 | 0x400000)) : ((!(num27 < num26)) ? num26 : num27))))));
				}
				else
				{
					num30 = 0f;
				}
				color3.a = a + num25 * num30;
				lightColor = color3;
				float num31 = num3 - num;
				float num36;
				if (!(switchRate < 0f))
				{
					float num32 = 1f;
					float num33 = switchRate;
					uint num34 = (uint)global::System.BitConverter.SingleToInt32Bits(num33);
					uint num35 = (uint)global::System.BitConverter.SingleToInt32Bits(num32);
					num36 = ((num33 == num32) ? global::System.BitConverter.Int32BitsToSingle((int)(num34 | num35)) : (((num34 & 0x7FFFFFFF) > 2139095040 && (num34 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num34 | 0x400000)) : (((num35 & 0x7FFFFFFF) > 2139095040 && (num35 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num35 | 0x400000)) : (((num34 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num34 | 0x400000)) : (((num35 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num35 | 0x400000)) : ((!(num33 < num32)) ? num32 : num33))))));
				}
				else
				{
					num36 = 0f;
				}
				intensity = num + num31 * num36;
				float num37 = num4 - num2;
				float num42;
				if (!(switchRate < 0f))
				{
					float num38 = 1f;
					float num39 = switchRate;
					uint num40 = (uint)global::System.BitConverter.SingleToInt32Bits(num39);
					uint num41 = (uint)global::System.BitConverter.SingleToInt32Bits(num38);
					num42 = ((num39 == num38) ? global::System.BitConverter.Int32BitsToSingle((int)(num40 | num41)) : (((num40 & 0x7FFFFFFF) > 2139095040 && (num40 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num40 | 0x400000)) : (((num41 & 0x7FFFFFFF) > 2139095040 && (num41 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num41 | 0x400000)) : (((num40 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num40 | 0x400000)) : (((num41 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num41 | 0x400000)) : ((!(num39 < num38)) ? num38 : num39))))));
				}
				else
				{
					num42 = 0f;
				}
				near = num2 + num37 * num42;
				float num47;
				if (!(switchRate < 0f))
				{
					float num43 = 1f;
					float num44 = switchRate;
					uint num45 = (uint)global::System.BitConverter.SingleToInt32Bits(num44);
					uint num46 = (uint)global::System.BitConverter.SingleToInt32Bits(num43);
					num47 = ((num44 == num43) ? global::System.BitConverter.Int32BitsToSingle((int)(num45 | num46)) : (((num45 & 0x7FFFFFFF) > 2139095040 && (num45 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num45 | 0x400000)) : (((num46 & 0x7FFFFFFF) > 2139095040 && (num46 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num46 | 0x400000)) : (((num45 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num45 | 0x400000)) : (((num46 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num46 | 0x400000)) : ((!(num44 < num43)) ? num43 : num44))))));
				}
				else
				{
					num47 = 0f;
				}
				far = num5 + num47 * (num6 - num5);
				global::UnityEngine.Vector3 position = Position;
				float z = switchPrePosition.z;
				float switchRate2 = SwitchRate;
				float x = switchPrePosition.x;
				float y = switchPrePosition.y;
				global::UnityEngine.Vector3 position2 = default;
				float x2 = position.x;
				float num48 = x - position.x;
				float num53;
				if (!(switchRate2 < 0f))
				{
					float num49 = 1f;
					float num50 = switchRate2;
					uint num51 = (uint)global::System.BitConverter.SingleToInt32Bits(num50);
					uint num52 = (uint)global::System.BitConverter.SingleToInt32Bits(num49);
					num53 = ((num50 == num49) ? global::System.BitConverter.Int32BitsToSingle((int)(num51 | num52)) : (((num51 & 0x7FFFFFFF) > 2139095040 && (num51 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num51 | 0x400000)) : (((num52 & 0x7FFFFFFF) > 2139095040 && (num52 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num52 | 0x400000)) : (((num51 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num51 | 0x400000)) : (((num52 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num52 | 0x400000)) : ((!(num50 < num49)) ? num49 : num50))))));
				}
				else
				{
					num53 = 0f;
				}
				position2.x = x2 + num48 * num53;
				float y2 = position.y;
				float num54 = y - position.y;
				float num59;
				if (!(switchRate2 < 0f))
				{
					float num55 = 1f;
					float num56 = switchRate2;
					uint num57 = (uint)global::System.BitConverter.SingleToInt32Bits(num56);
					uint num58 = (uint)global::System.BitConverter.SingleToInt32Bits(num55);
					num59 = ((num56 == num55) ? global::System.BitConverter.Int32BitsToSingle((int)(num57 | num58)) : (((num57 & 0x7FFFFFFF) > 2139095040 && (num57 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num57 | 0x400000)) : (((num58 & 0x7FFFFFFF) > 2139095040 && (num58 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num58 | 0x400000)) : (((num57 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num57 | 0x400000)) : (((num58 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num58 | 0x400000)) : ((!(num56 < num55)) ? num55 : num56))))));
				}
				else
				{
					num59 = 0f;
				}
				position2.y = y2 + num54 * num59;
				float z2 = position.z;
				float num60 = z - position.z;
				float num65;
				if (!(switchRate2 < 0f))
				{
					float num61 = 1f;
					float num62 = switchRate2;
					uint num63 = (uint)global::System.BitConverter.SingleToInt32Bits(num62);
					uint num64 = (uint)global::System.BitConverter.SingleToInt32Bits(num61);
					num65 = ((num62 == num61) ? global::System.BitConverter.Int32BitsToSingle((int)(num63 | num64)) : (((num63 & 0x7FFFFFFF) > 2139095040 && (num63 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num63 | 0x400000)) : (((num64 & 0x7FFFFFFF) > 2139095040 && (num64 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num64 | 0x400000)) : (((num63 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num63 | 0x400000)) : (((num64 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num64 | 0x400000)) : ((!(num62 < num61)) ? num61 : num62))))));
				}
				else
				{
					num65 = 0f;
				}
				position2.z = z2 + num60 * num65;
				Position = position2;
			}
		}
	}
}
