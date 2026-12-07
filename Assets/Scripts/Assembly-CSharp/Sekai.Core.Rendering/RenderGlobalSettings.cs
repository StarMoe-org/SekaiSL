using System;
using UnityEngine;
using UnityEngine.Rendering;

namespace Sekai.Core.Rendering
{
	[global::UnityEngine.ExecuteAlways]
	public class RenderGlobalSettings : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private float globalScreenFade;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Color globalScreenFadeColor = new global::UnityEngine.Color
		{
			a = 1f
		};

		[global::UnityEngine.SerializeField]
		[global::UnityEngine.RangeAttribute(0f, 1f)]
		private float globalIntensity;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Color fogColor;

		[global::UnityEngine.SerializeField]
		private float fogStart;

		[global::UnityEngine.SerializeField]
		private float fogEnd;

		[global::UnityEngine.SerializeField]
		internal global::UnityEngine.Color heightFogColor;

		[global::UnityEngine.SerializeField]
		private float heightFogNear;

		[global::UnityEngine.SerializeField]
		private float heightFogFar;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Vector3 directionalLightVector;

		[global::UnityEngine.SerializeField]
		private bool useCharacterHsvc;

		[global::UnityEngine.RangeAttribute(0f, 1f)]
		[global::UnityEngine.SerializeField]
		private float characterHue;

		[global::UnityEngine.RangeAttribute(0f, 1f)]
		[global::UnityEngine.SerializeField]
		private float characterSaturation;

		[global::UnityEngine.SerializeField]
		[global::UnityEngine.RangeAttribute(0f, 1f)]
		private float characterValue;

		[global::UnityEngine.SerializeField]
		[global::UnityEngine.RangeAttribute(0f, 1f)]
		private float characterContrast;

		[global::UnityEngine.SerializeField]
		private bool useStageHsvc;

		[global::UnityEngine.SerializeField]
		[global::UnityEngine.RangeAttribute(0f, 1f)]
		private float stageHue;

		[global::UnityEngine.SerializeField]
		[global::UnityEngine.RangeAttribute(0f, 1f)]
		private float stageSaturation;

		[global::UnityEngine.SerializeField]
		[global::UnityEngine.RangeAttribute(0f, 1f)]
		private float stageValue;

		[global::UnityEngine.SerializeField]
		[global::UnityEngine.RangeAttribute(0f, 1f)]
		private float stageContrast;

		private float startGlobalScreenFade;

		private global::UnityEngine.Color startGlobalScreenFadeColor;

		private float startGlobalIntensity;

		private global::UnityEngine.Color startFogColor;

		private float startFogStart;

		private float startFogEnd;

		private global::UnityEngine.Color startHeightFogColor;

		private float startHeightFogNear;

		private float startHeightFogFar;

		private global::UnityEngine.Vector3 startDirectionalLightVector;

		private bool startUseCharacterHsvc;

		private float startCharacterHue;

		private float startCharacterSaturation;

		private float startCharacterValue;

		private float startCharacterContrast;

		private bool startUseStageHsvc;

		private float startStageHue;

		private float startStageSaturation;

		private float startStageValue;

		private float startStageContrast;

		private float switchPreGlobalScreenFade;

		private global::UnityEngine.Color switchPreGlobalScreenFadeColor;

		private float switchPreGlobalIntensity;

		private global::UnityEngine.Color switchPreFogColor;

		private float switchPreFogStart;

		private float switchPreFogEnd;

		private global::UnityEngine.Color switchPreHeightFogColor;

		private float switchPreHeightFogNear;

		private float switchPreHeightFogFar;

		private global::UnityEngine.Vector3 switchPreDirectionalLightVector;

		public float SwitchRate;

		public float GlobalScreenFade
		{
			get
			{
				return globalScreenFade;
			}
			set
			{
				globalScreenFade = value;
			}
		}

		public global::UnityEngine.Color GlobalScreenFadeColor
		{
			get
			{
				return globalScreenFadeColor;
			}
			set
			{
				globalScreenFadeColor = value;
			}
		}

		public float GlobalIntensity
		{
			get
			{
				return globalIntensity;
			}
			set
			{
				globalIntensity = value;
			}
		}

		public global::UnityEngine.Color FogColor
		{
			get
			{
				return fogColor;
			}
			set
			{
				fogColor = value;
			}
		}

		public float FogStart
		{
			get
			{
				return fogStart;
			}
			set
			{
				fogStart = value;
			}
		}

		public float FogEnd
		{
			get
			{
				return fogEnd;
			}
			set
			{
				fogEnd = value;
			}
		}

		public global::UnityEngine.Color HeightFogColor
		{
			get
			{
				return heightFogColor;
			}
			set
			{
				heightFogColor = value;
			}
		}

		public float HeightFogNear
		{
			get
			{
				return heightFogNear;
			}
			set
			{
				heightFogNear = value;
			}
		}

		public float HeightFogFar
		{
			get
			{
				return heightFogFar;
			}
			set
			{
				heightFogFar = value;
			}
		}

		public global::UnityEngine.Vector3 DirectionalLightVector
		{
			get
			{
				return directionalLightVector;
			}
			set
			{
				directionalLightVector = value;
			}
		}

		public bool UseCharacterHsvc
		{
			get
			{
				return useCharacterHsvc;
			}
			set
			{
				useCharacterHsvc = value;
			}
		}

		public float CharacterHue
		{
			get
			{
				return characterHue;
			}
			set
			{
				characterHue = value;
			}
		}

		public float CharacterSaturation
		{
			get
			{
				return characterSaturation;
			}
			set
			{
				characterSaturation = value;
			}
		}

		public float CharacterValue
		{
			get
			{
				return characterValue;
			}
			set
			{
				characterValue = value;
			}
		}

		public float CharacterContrast
		{
			get
			{
				return characterContrast;
			}
			set
			{
				characterContrast = value;
			}
		}

		public bool UseStageHsvc
		{
			get
			{
				return useStageHsvc;
			}
			set
			{
				useStageHsvc = value;
			}
		}

		public float StageHue
		{
			get
			{
				return stageHue;
			}
			set
			{
				stageHue = value;
			}
		}

		public float StageSaturation
		{
			get
			{
				return stageSaturation;
			}
			set
			{
				stageSaturation = value;
			}
		}

		public float StageValue
		{
			get
			{
				return stageValue;
			}
			set
			{
				stageValue = value;
			}
		}

		public float StageContrast
		{
			get
			{
				return stageContrast;
			}
			set
			{
				stageContrast = value;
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
					RenderLightingParameter lightingParameter = sekaiRenderPipelineInstance.LightingParameter;
					lightingParameter.GlobalScreenFade = globalScreenFade;
					lightingParameter.GlobalScreenFadeColor = globalScreenFadeColor;
					RenderLightingParameter lightingParameter2 = sekaiRenderPipelineInstance.LightingParameter;
					lightingParameter2.GlobalIntensity = globalIntensity;
					float num = fogStart;
					float num2 = fogEnd;
					lightingParameter2.FogFactor = new global::UnityEngine.Vector2
					{
						x = num2 / (num2 - num),
						y = 1f / (num2 - num)
					};
					sekaiRenderPipelineInstance.LightingParameter.FogColor = fogColor;
					sekaiRenderPipelineInstance.LightingParameter.HeightFogColor = heightFogColor;
					RenderLightingParameter lightingParameter3 = sekaiRenderPipelineInstance.LightingParameter;
					float num3 = heightFogNear;
					float num4 = heightFogFar;
					lightingParameter3.HeightFogFactor = new global::UnityEngine.Vector2
					{
						x = num3,
						y = 1f / (num4 - num3)
					};
					float x = directionalLightVector.x;
					float y = directionalLightVector.y;
					float z = directionalLightVector.z;
					sekaiRenderPipelineInstance.LightingParameter.DirectionalLightVector = global::UnityEngine.Quaternion.Euler(x, y, z) * global::UnityEngine.Vector3.forward;
					RenderLightingParameter lightingParameter4 = sekaiRenderPipelineInstance.LightingParameter;
					lightingParameter4.UseCharacterHsvc = useCharacterHsvc;
					float num5 = characterHue;
					float num6 = characterSaturation;
					float num7 = characterValue;
					float num8 = characterContrast;
					lightingParameter4.CharacterHue = num5;
					lightingParameter4.CharacterSaturation = num6;
					lightingParameter4.CharacterValue = num7;
					lightingParameter4.CharacterContrast = num8;
					lightingParameter4.UseStageHsvc = useStageHsvc;
					float num9 = stageHue;
					float num10 = stageSaturation;
					float num11 = stageValue;
					float num12 = stageContrast;
					lightingParameter4.StageHue = num9;
					lightingParameter4.StageSaturation = num10;
					lightingParameter4.StageValue = num11;
					lightingParameter4.StageContrast = num12;
				}
			}
		}

		public void Awake()
		{
			float num = globalScreenFade;
			float z = directionalLightVector.z;
			global::UnityEngine.Color color = globalScreenFadeColor;
			float num2 = globalIntensity;
			startGlobalScreenFade = num;
			global::UnityEngine.Color color2 = fogColor;
			float x = directionalLightVector.x;
			float y = directionalLightVector.y;
			startDirectionalLightVector.z = z;
			bool flag = useCharacterHsvc;
			startFogColor = color2;
			float num3 = heightFogNear;
			float num4 = heightFogFar;
			startGlobalScreenFadeColor = color;
			float num5 = fogStart;
			float num6 = fogEnd;
			startGlobalIntensity = num2;
			startHeightFogNear = num3;
			startHeightFogFar = num4;
			float num7 = characterHue;
			float num8 = characterSaturation;
			float num9 = characterValue;
			float num10 = characterContrast;
			global::UnityEngine.Color color3 = heightFogColor;
			startDirectionalLightVector.x = x;
			startDirectionalLightVector.y = y;
			bool flag2 = useStageHsvc;
			startCharacterHue = num7;
			startCharacterSaturation = num8;
			startCharacterValue = num9;
			startCharacterContrast = num10;
			float num11 = stageHue;
			float num12 = stageSaturation;
			float num13 = stageValue;
			float num14 = stageContrast;
			startUseCharacterHsvc = flag;
			startFogStart = num5;
			startFogEnd = num6;
			startHeightFogColor = color3;
			startUseStageHsvc = flag2;
			startStageHue = num11;
			startStageSaturation = num12;
			startStageValue = num13;
			startStageContrast = num14;
		}

		public void Reset()
		{
			float num = startGlobalScreenFade;
			global::UnityEngine.Color color = startGlobalScreenFadeColor;
			float z = startDirectionalLightVector.z;
			float x = startDirectionalLightVector.x;
			float y = startDirectionalLightVector.y;
			globalScreenFade = num;
			global::UnityEngine.Color color2 = startFogColor;
			float num2 = startGlobalIntensity;
			globalScreenFadeColor = color;
			float num3 = startFogStart;
			float num4 = startFogEnd;
			fogColor = color2;
			global::UnityEngine.Color color3 = startHeightFogColor;
			directionalLightVector.z = z;
			bool flag = startUseCharacterHsvc;
			directionalLightVector.x = x;
			directionalLightVector.y = y;
			heightFogColor = color3;
			float num5 = startHeightFogNear;
			float num6 = startHeightFogFar;
			bool flag2 = startUseStageHsvc;
			globalIntensity = num2;
			fogStart = num3;
			fogEnd = num4;
			heightFogNear = num5;
			heightFogFar = num6;
			float num7 = startCharacterHue;
			float num8 = startCharacterSaturation;
			float num9 = startCharacterValue;
			float num10 = startCharacterContrast;
			useCharacterHsvc = flag;
			useStageHsvc = flag2;
			characterHue = num7;
			characterSaturation = num8;
			characterValue = num9;
			characterContrast = num10;
			float num11 = startStageHue;
			float num12 = startStageSaturation;
			float num13 = startStageValue;
			float num14 = startStageContrast;
			SwitchRate = 0f;
			stageHue = num11;
			stageSaturation = num12;
			stageValue = num13;
			stageContrast = num14;
		}

		public void ResetRate(float rate)
		{
			global::UnityEngine.Color color = fogColor;
			global::UnityEngine.Color color2 = startFogColor;
			float num = fogStart;
			float num2 = fogEnd;
			float r = heightFogColor.r;
			float g = heightFogColor.g;
			float num3 = startFogStart;
			float num4 = startFogEnd;
			float r2 = startHeightFogColor.r;
			float g2 = startHeightFogColor.g;
			float b = heightFogColor.b;
			float a = heightFogColor.a;
			float num5 = heightFogNear;
			float num6 = heightFogFar;
			float b2 = startHeightFogColor.b;
			float a2 = startHeightFogColor.a;
			float num7 = startHeightFogNear;
			float num8 = startHeightFogFar;
			float x = directionalLightVector.x;
			float y = directionalLightVector.y;
			float z = directionalLightVector.z;
			float x2 = startDirectionalLightVector.x;
			float y2 = startDirectionalLightVector.y;
			float z2 = startDirectionalLightVector.z;
			global::UnityEngine.Color color3 = default;
			float r3 = color.r;
			float num9 = color2.r - color.r;
			float num13;
			if (!(rate < 0f))
			{
				float num10 = 1f;
				uint num11 = (uint)global::System.BitConverter.SingleToInt32Bits(rate);
				uint num12 = (uint)global::System.BitConverter.SingleToInt32Bits(num10);
				num13 = ((rate == num10) ? global::System.BitConverter.Int32BitsToSingle((int)(num11 | num12)) : (((num11 & 0x7FFFFFFF) > 2139095040 && (num11 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num11 | 0x400000)) : (((num12 & 0x7FFFFFFF) > 2139095040 && (num12 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num12 | 0x400000)) : (((num11 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num11 | 0x400000)) : (((num12 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num12 | 0x400000)) : ((!(rate < num10)) ? num10 : rate))))));
			}
			else
			{
				num13 = 0f;
			}
			color3.r = r3 + num9 * num13;
			float g3 = color.g;
			float num14 = color2.g - color.g;
			float num18;
			if (!(rate < 0f))
			{
				float num15 = 1f;
				uint num16 = (uint)global::System.BitConverter.SingleToInt32Bits(rate);
				uint num17 = (uint)global::System.BitConverter.SingleToInt32Bits(num15);
				num18 = ((rate == num15) ? global::System.BitConverter.Int32BitsToSingle((int)(num16 | num17)) : (((num16 & 0x7FFFFFFF) > 2139095040 && (num16 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num16 | 0x400000)) : (((num17 & 0x7FFFFFFF) > 2139095040 && (num17 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num17 | 0x400000)) : (((num16 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num16 | 0x400000)) : (((num17 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num17 | 0x400000)) : ((!(rate < num15)) ? num15 : rate))))));
			}
			else
			{
				num18 = 0f;
			}
			color3.g = g3 + num14 * num18;
			float b3 = color.b;
			float num19 = color2.b - color.b;
			float num23;
			if (!(rate < 0f))
			{
				float num20 = 1f;
				uint num21 = (uint)global::System.BitConverter.SingleToInt32Bits(rate);
				uint num22 = (uint)global::System.BitConverter.SingleToInt32Bits(num20);
				num23 = ((rate == num20) ? global::System.BitConverter.Int32BitsToSingle((int)(num21 | num22)) : (((num21 & 0x7FFFFFFF) > 2139095040 && (num21 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num21 | 0x400000)) : (((num22 & 0x7FFFFFFF) > 2139095040 && (num22 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num22 | 0x400000)) : (((num21 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num21 | 0x400000)) : (((num22 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num22 | 0x400000)) : ((!(rate < num20)) ? num20 : rate))))));
			}
			else
			{
				num23 = 0f;
			}
			color3.b = b3 + num19 * num23;
			float a3 = color.a;
			float num24 = color2.a - color.a;
			float num28;
			if (!(rate < 0f))
			{
				float num25 = 1f;
				uint num26 = (uint)global::System.BitConverter.SingleToInt32Bits(rate);
				uint num27 = (uint)global::System.BitConverter.SingleToInt32Bits(num25);
				num28 = ((rate == num25) ? global::System.BitConverter.Int32BitsToSingle((int)(num26 | num27)) : (((num26 & 0x7FFFFFFF) > 2139095040 && (num26 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num26 | 0x400000)) : (((num27 & 0x7FFFFFFF) > 2139095040 && (num27 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num27 | 0x400000)) : (((num26 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num26 | 0x400000)) : (((num27 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num27 | 0x400000)) : ((!(rate < num25)) ? num25 : rate))))));
			}
			else
			{
				num28 = 0f;
			}
			color3.a = a3 + num24 * num28;
			fogColor = color3;
			float num29 = num3 - num;
			float num33;
			if (!(rate < 0f))
			{
				float num30 = 1f;
				uint num31 = (uint)global::System.BitConverter.SingleToInt32Bits(rate);
				uint num32 = (uint)global::System.BitConverter.SingleToInt32Bits(num30);
				num33 = ((rate == num30) ? global::System.BitConverter.Int32BitsToSingle((int)(num31 | num32)) : (((num31 & 0x7FFFFFFF) > 2139095040 && (num31 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num31 | 0x400000)) : (((num32 & 0x7FFFFFFF) > 2139095040 && (num32 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num32 | 0x400000)) : (((num31 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num31 | 0x400000)) : (((num32 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num32 | 0x400000)) : ((!(rate < num30)) ? num30 : rate))))));
			}
			else
			{
				num33 = 0f;
			}
			fogStart = num + num29 * num33;
			float num34 = num4 - num2;
			float num38;
			if (!(rate < 0f))
			{
				float num35 = 1f;
				uint num36 = (uint)global::System.BitConverter.SingleToInt32Bits(rate);
				uint num37 = (uint)global::System.BitConverter.SingleToInt32Bits(num35);
				num38 = ((rate == num35) ? global::System.BitConverter.Int32BitsToSingle((int)(num36 | num37)) : (((num36 & 0x7FFFFFFF) > 2139095040 && (num36 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num36 | 0x400000)) : (((num37 & 0x7FFFFFFF) > 2139095040 && (num37 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num37 | 0x400000)) : (((num36 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num36 | 0x400000)) : (((num37 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num37 | 0x400000)) : ((!(rate < num35)) ? num35 : rate))))));
			}
			else
			{
				num38 = 0f;
			}
			fogEnd = num2 + num34 * num38;
			ref global::UnityEngine.Color reference = ref heightFogColor;
			float num39 = r2 - r;
			float num43;
			if (!(rate < 0f))
			{
				float num40 = 1f;
				uint num41 = (uint)global::System.BitConverter.SingleToInt32Bits(rate);
				uint num42 = (uint)global::System.BitConverter.SingleToInt32Bits(num40);
				num43 = ((rate == num40) ? global::System.BitConverter.Int32BitsToSingle((int)(num41 | num42)) : (((num41 & 0x7FFFFFFF) > 2139095040 && (num41 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num41 | 0x400000)) : (((num42 & 0x7FFFFFFF) > 2139095040 && (num42 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num42 | 0x400000)) : (((num41 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num41 | 0x400000)) : (((num42 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num42 | 0x400000)) : ((!(rate < num40)) ? num40 : rate))))));
			}
			else
			{
				num43 = 0f;
			}
			reference.r = r + num39 * num43;
			ref global::UnityEngine.Color reference2 = ref heightFogColor;
			float num44 = g2 - g;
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
			reference2.g = g + num44 * num48;
			ref global::UnityEngine.Color reference3 = ref heightFogColor;
			float num49 = b2 - b;
			float num53;
			if (!(rate < 0f))
			{
				float num50 = 1f;
				uint num51 = (uint)global::System.BitConverter.SingleToInt32Bits(rate);
				uint num52 = (uint)global::System.BitConverter.SingleToInt32Bits(num50);
				num53 = ((rate == num50) ? global::System.BitConverter.Int32BitsToSingle((int)(num51 | num52)) : (((num51 & 0x7FFFFFFF) > 2139095040 && (num51 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num51 | 0x400000)) : (((num52 & 0x7FFFFFFF) > 2139095040 && (num52 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num52 | 0x400000)) : (((num51 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num51 | 0x400000)) : (((num52 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num52 | 0x400000)) : ((!(rate < num50)) ? num50 : rate))))));
			}
			else
			{
				num53 = 0f;
			}
			reference3.b = b + num49 * num53;
			ref global::UnityEngine.Color reference4 = ref heightFogColor;
			float num54 = a2 - a;
			float num58;
			if (!(rate < 0f))
			{
				float num55 = 1f;
				uint num56 = (uint)global::System.BitConverter.SingleToInt32Bits(rate);
				uint num57 = (uint)global::System.BitConverter.SingleToInt32Bits(num55);
				num58 = ((rate == num55) ? global::System.BitConverter.Int32BitsToSingle((int)(num56 | num57)) : (((num56 & 0x7FFFFFFF) > 2139095040 && (num56 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num56 | 0x400000)) : (((num57 & 0x7FFFFFFF) > 2139095040 && (num57 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num57 | 0x400000)) : (((num56 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num56 | 0x400000)) : (((num57 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num57 | 0x400000)) : ((!(rate < num55)) ? num55 : rate))))));
			}
			else
			{
				num58 = 0f;
			}
			reference4.a = a + num54 * num58;
			float num59 = num7 - num5;
			float num63;
			if (!(rate < 0f))
			{
				float num60 = 1f;
				uint num61 = (uint)global::System.BitConverter.SingleToInt32Bits(rate);
				uint num62 = (uint)global::System.BitConverter.SingleToInt32Bits(num60);
				num63 = ((rate == num60) ? global::System.BitConverter.Int32BitsToSingle((int)(num61 | num62)) : (((num61 & 0x7FFFFFFF) > 2139095040 && (num61 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num61 | 0x400000)) : (((num62 & 0x7FFFFFFF) > 2139095040 && (num62 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num62 | 0x400000)) : (((num61 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num61 | 0x400000)) : (((num62 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num62 | 0x400000)) : ((!(rate < num60)) ? num60 : rate))))));
			}
			else
			{
				num63 = 0f;
			}
			heightFogNear = num5 + num59 * num63;
			float num64 = num8 - num6;
			float num68;
			if (!(rate < 0f))
			{
				float num65 = 1f;
				uint num66 = (uint)global::System.BitConverter.SingleToInt32Bits(rate);
				uint num67 = (uint)global::System.BitConverter.SingleToInt32Bits(num65);
				num68 = ((rate == num65) ? global::System.BitConverter.Int32BitsToSingle((int)(num66 | num67)) : (((num66 & 0x7FFFFFFF) > 2139095040 && (num66 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num66 | 0x400000)) : (((num67 & 0x7FFFFFFF) > 2139095040 && (num67 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num67 | 0x400000)) : (((num66 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num66 | 0x400000)) : (((num67 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num67 | 0x400000)) : ((!(rate < num65)) ? num65 : rate))))));
			}
			else
			{
				num68 = 0f;
			}
			heightFogFar = num6 + num64 * num68;
			global::UnityEngine.Vector3 vector = default;
			float num69 = x2 - x;
			float num73;
			if (!(rate < 0f))
			{
				float num70 = 1f;
				uint num71 = (uint)global::System.BitConverter.SingleToInt32Bits(rate);
				uint num72 = (uint)global::System.BitConverter.SingleToInt32Bits(num70);
				num73 = ((rate == num70) ? global::System.BitConverter.Int32BitsToSingle((int)(num71 | num72)) : (((num71 & 0x7FFFFFFF) > 2139095040 && (num71 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num71 | 0x400000)) : (((num72 & 0x7FFFFFFF) > 2139095040 && (num72 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num72 | 0x400000)) : (((num71 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num71 | 0x400000)) : (((num72 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num72 | 0x400000)) : ((!(rate < num70)) ? num70 : rate))))));
			}
			else
			{
				num73 = 0f;
			}
			vector.x = x + num69 * num73;
			float num74 = y2 - y;
			float num78;
			if (!(rate < 0f))
			{
				float num75 = 1f;
				uint num76 = (uint)global::System.BitConverter.SingleToInt32Bits(rate);
				uint num77 = (uint)global::System.BitConverter.SingleToInt32Bits(num75);
				num78 = ((rate == num75) ? global::System.BitConverter.Int32BitsToSingle((int)(num76 | num77)) : (((num76 & 0x7FFFFFFF) > 2139095040 && (num76 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num76 | 0x400000)) : (((num77 & 0x7FFFFFFF) > 2139095040 && (num77 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num77 | 0x400000)) : (((num76 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num76 | 0x400000)) : (((num77 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num77 | 0x400000)) : ((!(rate < num75)) ? num75 : rate))))));
			}
			else
			{
				num78 = 0f;
			}
			vector.y = y + num74 * num78;
			float num82;
			if (!(rate < 0f))
			{
				float num79 = 1f;
				uint num80 = (uint)global::System.BitConverter.SingleToInt32Bits(rate);
				uint num81 = (uint)global::System.BitConverter.SingleToInt32Bits(num79);
				num82 = ((rate == num79) ? global::System.BitConverter.Int32BitsToSingle((int)(num80 | num81)) : (((num80 & 0x7FFFFFFF) > 2139095040 && (num80 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num80 | 0x400000)) : (((num81 & 0x7FFFFFFF) > 2139095040 && (num81 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num81 | 0x400000)) : (((num80 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num80 | 0x400000)) : (((num81 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num81 | 0x400000)) : ((!(rate < num79)) ? num79 : rate))))));
			}
			else
			{
				num82 = 0f;
			}
			vector.z = z + num82 * (z2 - z);
			directionalLightVector = vector;
			SwitchRate = 0f;
		}

		public void SetSwitchPreParameter()
		{
			float num = globalScreenFade;
			global::UnityEngine.Color color = globalScreenFadeColor;
			SwitchRate = 1f;
			switchPreGlobalScreenFade = num;
			switchPreGlobalScreenFadeColor = color;
			float num2 = globalIntensity;
			global::UnityEngine.Color color2 = fogColor;
			float num3 = fogStart;
			float num4 = fogEnd;
			switchPreGlobalIntensity = num2;
			global::UnityEngine.Color color3 = heightFogColor;
			switchPreFogColor = color2;
			switchPreFogStart = num3;
			switchPreFogEnd = num4;
			switchPreHeightFogColor = color3;
			float z = directionalLightVector.z;
			float num5 = heightFogNear;
			float num6 = heightFogFar;
			float x = directionalLightVector.x;
			float y = directionalLightVector.y;
			switchPreDirectionalLightVector.z = z;
			switchPreHeightFogNear = num5;
			switchPreHeightFogFar = num6;
			switchPreDirectionalLightVector.x = x;
			switchPreDirectionalLightVector.y = y;
		}

		private void LateUpdate()
		{
			float switchRate = SwitchRate;
			if (!(switchRate <= 0f))
			{
				float num = switchPreGlobalScreenFade;
				float r = switchPreGlobalScreenFadeColor.r;
				float g = switchPreGlobalScreenFadeColor.g;
				float b = switchPreGlobalScreenFadeColor.b;
				float num2 = globalScreenFade;
				float r2 = globalScreenFadeColor.r;
				float g2 = globalScreenFadeColor.g;
				float b2 = globalScreenFadeColor.b;
				float a = globalScreenFadeColor.a;
				float num3 = globalIntensity;
				float r3 = fogColor.r;
				float g3 = fogColor.g;
				float a2 = switchPreGlobalScreenFadeColor.a;
				float num4 = switchPreGlobalIntensity;
				float r4 = switchPreFogColor.r;
				float g4 = switchPreFogColor.g;
				float z = switchPreDirectionalLightVector.z;
				float num5 = num - num2;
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
				globalScreenFade = num2 + num5 * num10;
				ref global::UnityEngine.Color reference = ref globalScreenFadeColor;
				float num11 = r - r2;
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
				reference.r = r2 + num11 * num16;
				ref global::UnityEngine.Color reference2 = ref globalScreenFadeColor;
				float num17 = g - g2;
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
				reference2.g = g2 + num17 * num22;
				ref global::UnityEngine.Color reference3 = ref globalScreenFadeColor;
				float num23 = b - b2;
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
				reference3.b = b2 + num23 * num28;
				ref global::UnityEngine.Color reference4 = ref globalScreenFadeColor;
				float num29 = a2 - a;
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
				reference4.a = a + num29 * num34;
				float num35 = num4 - num3;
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
				globalIntensity = num3 + num35 * num40;
				ref global::UnityEngine.Color reference5 = ref fogColor;
				float num41 = r4 - r3;
				float num46;
				if (!(switchRate < 0f))
				{
					float num42 = 1f;
					float num43 = switchRate;
					uint num44 = (uint)global::System.BitConverter.SingleToInt32Bits(num43);
					uint num45 = (uint)global::System.BitConverter.SingleToInt32Bits(num42);
					num46 = ((num43 == num42) ? global::System.BitConverter.Int32BitsToSingle((int)(num44 | num45)) : (((num44 & 0x7FFFFFFF) > 2139095040 && (num44 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num44 | 0x400000)) : (((num45 & 0x7FFFFFFF) > 2139095040 && (num45 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num45 | 0x400000)) : (((num44 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num44 | 0x400000)) : (((num45 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num45 | 0x400000)) : ((!(num43 < num42)) ? num42 : num43))))));
				}
				else
				{
					num46 = 0f;
				}
				reference5.r = r3 + num41 * num46;
				ref global::UnityEngine.Color reference6 = ref fogColor;
				float num47 = g4 - g3;
				float num52;
				if (!(switchRate < 0f))
				{
					float num48 = 1f;
					float num49 = switchRate;
					uint num50 = (uint)global::System.BitConverter.SingleToInt32Bits(num49);
					uint num51 = (uint)global::System.BitConverter.SingleToInt32Bits(num48);
					num52 = ((num49 == num48) ? global::System.BitConverter.Int32BitsToSingle((int)(num50 | num51)) : (((num50 & 0x7FFFFFFF) > 2139095040 && (num50 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num50 | 0x400000)) : (((num51 & 0x7FFFFFFF) > 2139095040 && (num51 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num51 | 0x400000)) : (((num50 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num50 | 0x400000)) : (((num51 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num51 | 0x400000)) : ((!(num49 < num48)) ? num48 : num49))))));
				}
				else
				{
					num52 = 0f;
				}
				reference6.g = g3 + num47 * num52;
				float b3 = switchPreFogColor.b;
				float a3 = switchPreFogColor.a;
				float num53 = switchPreFogStart;
				float num54 = switchPreFogEnd;
				float b4 = fogColor.b;
				float a4 = fogColor.a;
				float num55 = fogStart;
				float num56 = fogEnd;
				global::UnityEngine.Color color = heightFogColor;
				global::UnityEngine.Color color2 = switchPreHeightFogColor;
				float z2 = directionalLightVector.z;
				ref global::UnityEngine.Color reference7 = ref fogColor;
				float num57 = b3 - b4;
				float num62;
				if (!(switchRate < 0f))
				{
					float num58 = 1f;
					float num59 = switchRate;
					uint num60 = (uint)global::System.BitConverter.SingleToInt32Bits(num59);
					uint num61 = (uint)global::System.BitConverter.SingleToInt32Bits(num58);
					num62 = ((num59 == num58) ? global::System.BitConverter.Int32BitsToSingle((int)(num60 | num61)) : (((num60 & 0x7FFFFFFF) > 2139095040 && (num60 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num60 | 0x400000)) : (((num61 & 0x7FFFFFFF) > 2139095040 && (num61 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num61 | 0x400000)) : (((num60 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num60 | 0x400000)) : (((num61 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num61 | 0x400000)) : ((!(num59 < num58)) ? num58 : num59))))));
				}
				else
				{
					num62 = 0f;
				}
				reference7.b = b4 + num57 * num62;
				ref global::UnityEngine.Color reference8 = ref fogColor;
				float num63 = a3 - a4;
				float num68;
				if (!(switchRate < 0f))
				{
					float num64 = 1f;
					float num65 = switchRate;
					uint num66 = (uint)global::System.BitConverter.SingleToInt32Bits(num65);
					uint num67 = (uint)global::System.BitConverter.SingleToInt32Bits(num64);
					num68 = ((num65 == num64) ? global::System.BitConverter.Int32BitsToSingle((int)(num66 | num67)) : (((num66 & 0x7FFFFFFF) > 2139095040 && (num66 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num66 | 0x400000)) : (((num67 & 0x7FFFFFFF) > 2139095040 && (num67 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num67 | 0x400000)) : (((num66 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num66 | 0x400000)) : (((num67 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num67 | 0x400000)) : ((!(num65 < num64)) ? num64 : num65))))));
				}
				else
				{
					num68 = 0f;
				}
				reference8.a = a4 + num63 * num68;
				float num69 = num53 - num55;
				float num74;
				if (!(switchRate < 0f))
				{
					float num70 = 1f;
					float num71 = switchRate;
					uint num72 = (uint)global::System.BitConverter.SingleToInt32Bits(num71);
					uint num73 = (uint)global::System.BitConverter.SingleToInt32Bits(num70);
					num74 = ((num71 == num70) ? global::System.BitConverter.Int32BitsToSingle((int)(num72 | num73)) : (((num72 & 0x7FFFFFFF) > 2139095040 && (num72 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num72 | 0x400000)) : (((num73 & 0x7FFFFFFF) > 2139095040 && (num73 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num73 | 0x400000)) : (((num72 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num72 | 0x400000)) : (((num73 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num73 | 0x400000)) : ((!(num71 < num70)) ? num70 : num71))))));
				}
				else
				{
					num74 = 0f;
				}
				fogStart = num55 + num69 * num74;
				float num75 = num54 - num56;
				float num80;
				if (!(switchRate < 0f))
				{
					float num76 = 1f;
					float num77 = switchRate;
					uint num78 = (uint)global::System.BitConverter.SingleToInt32Bits(num77);
					uint num79 = (uint)global::System.BitConverter.SingleToInt32Bits(num76);
					num80 = ((num77 == num76) ? global::System.BitConverter.Int32BitsToSingle((int)(num78 | num79)) : (((num78 & 0x7FFFFFFF) > 2139095040 && (num78 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num78 | 0x400000)) : (((num79 & 0x7FFFFFFF) > 2139095040 && (num79 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num79 | 0x400000)) : (((num78 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num78 | 0x400000)) : (((num79 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num79 | 0x400000)) : ((!(num77 < num76)) ? num76 : num77))))));
				}
				else
				{
					num80 = 0f;
				}
				fogEnd = num56 + num75 * num80;
				global::UnityEngine.Color color3 = default;
				float r5 = color.r;
				float num81 = color2.r - color.r;
				float num86;
				if (!(switchRate < 0f))
				{
					float num82 = 1f;
					float num83 = switchRate;
					uint num84 = (uint)global::System.BitConverter.SingleToInt32Bits(num83);
					uint num85 = (uint)global::System.BitConverter.SingleToInt32Bits(num82);
					num86 = ((num83 == num82) ? global::System.BitConverter.Int32BitsToSingle((int)(num84 | num85)) : (((num84 & 0x7FFFFFFF) > 2139095040 && (num84 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num84 | 0x400000)) : (((num85 & 0x7FFFFFFF) > 2139095040 && (num85 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num85 | 0x400000)) : (((num84 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num84 | 0x400000)) : (((num85 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num85 | 0x400000)) : ((!(num83 < num82)) ? num82 : num83))))));
				}
				else
				{
					num86 = 0f;
				}
				color3.r = r5 + num81 * num86;
				float g5 = color.g;
				float num87 = color2.g - color.g;
				float num92;
				if (!(switchRate < 0f))
				{
					float num88 = 1f;
					float num89 = switchRate;
					uint num90 = (uint)global::System.BitConverter.SingleToInt32Bits(num89);
					uint num91 = (uint)global::System.BitConverter.SingleToInt32Bits(num88);
					num92 = ((num89 == num88) ? global::System.BitConverter.Int32BitsToSingle((int)(num90 | num91)) : (((num90 & 0x7FFFFFFF) > 2139095040 && (num90 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num90 | 0x400000)) : (((num91 & 0x7FFFFFFF) > 2139095040 && (num91 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num91 | 0x400000)) : (((num90 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num90 | 0x400000)) : (((num91 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num91 | 0x400000)) : ((!(num89 < num88)) ? num88 : num89))))));
				}
				else
				{
					num92 = 0f;
				}
				color3.g = g5 + num87 * num92;
				float b5 = color.b;
				float num93 = color2.b - color.b;
				float num98;
				if (!(switchRate < 0f))
				{
					float num94 = 1f;
					float num95 = switchRate;
					uint num96 = (uint)global::System.BitConverter.SingleToInt32Bits(num95);
					uint num97 = (uint)global::System.BitConverter.SingleToInt32Bits(num94);
					num98 = ((num95 == num94) ? global::System.BitConverter.Int32BitsToSingle((int)(num96 | num97)) : (((num96 & 0x7FFFFFFF) > 2139095040 && (num96 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num96 | 0x400000)) : (((num97 & 0x7FFFFFFF) > 2139095040 && (num97 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num97 | 0x400000)) : (((num96 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num96 | 0x400000)) : (((num97 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num97 | 0x400000)) : ((!(num95 < num94)) ? num94 : num95))))));
				}
				else
				{
					num98 = 0f;
				}
				color3.b = b5 + num93 * num98;
				float a5 = color.a;
				float num99 = color2.a - color.a;
				float num104;
				if (!(switchRate < 0f))
				{
					float num100 = 1f;
					float num101 = switchRate;
					uint num102 = (uint)global::System.BitConverter.SingleToInt32Bits(num101);
					uint num103 = (uint)global::System.BitConverter.SingleToInt32Bits(num100);
					num104 = ((num101 == num100) ? global::System.BitConverter.Int32BitsToSingle((int)(num102 | num103)) : (((num102 & 0x7FFFFFFF) > 2139095040 && (num102 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num102 | 0x400000)) : (((num103 & 0x7FFFFFFF) > 2139095040 && (num103 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num103 | 0x400000)) : (((num102 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num102 | 0x400000)) : (((num103 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num103 | 0x400000)) : ((!(num101 < num100)) ? num100 : num101))))));
				}
				else
				{
					num104 = 0f;
				}
				color3.a = a5 + num99 * num104;
				heightFogColor = color3;
				float num105 = heightFogNear;
				float num106 = heightFogFar;
				float x = directionalLightVector.x;
				float y = directionalLightVector.y;
				float num107 = switchPreHeightFogNear;
				float num108 = switchPreHeightFogFar;
				float x2 = switchPreDirectionalLightVector.x;
				float y2 = switchPreDirectionalLightVector.y;
				float num109 = num107 - num105;
				float num114;
				if (!(switchRate < 0f))
				{
					float num110 = 1f;
					float num111 = switchRate;
					uint num112 = (uint)global::System.BitConverter.SingleToInt32Bits(num111);
					uint num113 = (uint)global::System.BitConverter.SingleToInt32Bits(num110);
					num114 = ((num111 == num110) ? global::System.BitConverter.Int32BitsToSingle((int)(num112 | num113)) : (((num112 & 0x7FFFFFFF) > 2139095040 && (num112 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num112 | 0x400000)) : (((num113 & 0x7FFFFFFF) > 2139095040 && (num113 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num113 | 0x400000)) : (((num112 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num112 | 0x400000)) : (((num113 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num113 | 0x400000)) : ((!(num111 < num110)) ? num110 : num111))))));
				}
				else
				{
					num114 = 0f;
				}
				heightFogNear = num105 + num109 * num114;
				float num115 = num108 - num106;
				float num120;
				if (!(switchRate < 0f))
				{
					float num116 = 1f;
					float num117 = switchRate;
					uint num118 = (uint)global::System.BitConverter.SingleToInt32Bits(num117);
					uint num119 = (uint)global::System.BitConverter.SingleToInt32Bits(num116);
					num120 = ((num117 == num116) ? global::System.BitConverter.Int32BitsToSingle((int)(num118 | num119)) : (((num118 & 0x7FFFFFFF) > 2139095040 && (num118 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num118 | 0x400000)) : (((num119 & 0x7FFFFFFF) > 2139095040 && (num119 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num119 | 0x400000)) : (((num118 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num118 | 0x400000)) : (((num119 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num119 | 0x400000)) : ((!(num117 < num116)) ? num116 : num117))))));
				}
				else
				{
					num120 = 0f;
				}
				heightFogFar = num106 + num115 * num120;
				ref global::UnityEngine.Vector3 reference9 = ref directionalLightVector;
				float num121 = x2 - x;
				float num126;
				if (!(switchRate < 0f))
				{
					float num122 = 1f;
					float num123 = switchRate;
					uint num124 = (uint)global::System.BitConverter.SingleToInt32Bits(num123);
					uint num125 = (uint)global::System.BitConverter.SingleToInt32Bits(num122);
					num126 = ((num123 == num122) ? global::System.BitConverter.Int32BitsToSingle((int)(num124 | num125)) : (((num124 & 0x7FFFFFFF) > 2139095040 && (num124 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num124 | 0x400000)) : (((num125 & 0x7FFFFFFF) > 2139095040 && (num125 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num125 | 0x400000)) : (((num124 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num124 | 0x400000)) : (((num125 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num125 | 0x400000)) : ((!(num123 < num122)) ? num122 : num123))))));
				}
				else
				{
					num126 = 0f;
				}
				reference9.x = x + num121 * num126;
				ref global::UnityEngine.Vector3 reference10 = ref directionalLightVector;
				float num127 = y2 - y;
				float num132;
				if (!(switchRate < 0f))
				{
					float num128 = 1f;
					float num129 = switchRate;
					uint num130 = (uint)global::System.BitConverter.SingleToInt32Bits(num129);
					uint num131 = (uint)global::System.BitConverter.SingleToInt32Bits(num128);
					num132 = ((num129 == num128) ? global::System.BitConverter.Int32BitsToSingle((int)(num130 | num131)) : (((num130 & 0x7FFFFFFF) > 2139095040 && (num130 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num130 | 0x400000)) : (((num131 & 0x7FFFFFFF) > 2139095040 && (num131 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num131 | 0x400000)) : (((num130 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num130 | 0x400000)) : (((num131 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num131 | 0x400000)) : ((!(num129 < num128)) ? num128 : num129))))));
				}
				else
				{
					num132 = 0f;
				}
				reference10.y = y + num127 * num132;
				ref global::UnityEngine.Vector3 reference11 = ref directionalLightVector;
				float num137;
				if (!(switchRate < 0f))
				{
					float num133 = 1f;
					float num134 = switchRate;
					uint num135 = (uint)global::System.BitConverter.SingleToInt32Bits(num134);
					uint num136 = (uint)global::System.BitConverter.SingleToInt32Bits(num133);
					num137 = ((num134 == num133) ? global::System.BitConverter.Int32BitsToSingle((int)(num135 | num136)) : (((num135 & 0x7FFFFFFF) > 2139095040 && (num135 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num135 | 0x400000)) : (((num136 & 0x7FFFFFFF) > 2139095040 && (num136 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num136 | 0x400000)) : (((num135 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num135 | 0x400000)) : (((num136 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num136 | 0x400000)) : ((!(num134 < num133)) ? num133 : num134))))));
				}
				else
				{
					num137 = 0f;
				}
				reference11.z = z2 + num137 * (z - z2);
			}
		}

		private void OnDrawGizmos()
		{
			global::UnityEngine.Color color = global::UnityEngine.Gizmos.color;
			global::UnityEngine.Gizmos.color = new global::UnityEngine.Color
			{
				r = 1f,
				g = 235f / 255f,
				b = 4f / 255f,
				a = 1f
			};
			global::UnityEngine.Vector3 position = transform.position;
			float x = global::UnityEngine.Vector3.one.x;
			float y = global::UnityEngine.Vector3.one.y;
			float z = global::UnityEngine.Vector3.one.z;
			global::UnityEngine.Gizmos.DrawCube(position, new global::UnityEngine.Vector3
			{
				x = x * 0.2f,
				y = y * 0.2f,
				z = z * 0.2f
			});
			float x2 = directionalLightVector.x;
			float y2 = directionalLightVector.y;
			float z2 = directionalLightVector.z;
			global::UnityEngine.Vector3 vector = global::UnityEngine.Quaternion.Euler(x2, y2, z2) * global::UnityEngine.Vector3.forward;
			global::UnityEngine.Vector3 position2 = transform.position;
			global::UnityEngine.Gizmos.DrawRay(new global::UnityEngine.Vector3
			{
				x = position2.x - vector.x * 0.1f,
				y = position2.y - vector.y * 0.1f,
				z = position2.z - vector.z * 0.1f
			}, new global::UnityEngine.Vector3
			{
				x = vector.x + vector.x,
				y = vector.y + vector.y,
				z = vector.z + vector.z
			});
			global::UnityEngine.Vector3 position3 = transform.position;
			global::UnityEngine.Vector3 up = transform.up;
			global::UnityEngine.Vector3 right = transform.right;
			global::UnityEngine.Gizmos.DrawRay(new global::UnityEngine.Vector3
			{
				x = position3.x + (up.x + right.x - vector.x) * 0.1f,
				y = position3.y + (up.y + right.y - vector.y) * 0.1f,
				z = position3.z + (up.z + right.z - vector.z) * 0.1f
			}, new global::UnityEngine.Vector3
			{
				x = vector.x + vector.x,
				y = vector.y + vector.y,
				z = vector.z + vector.z
			});
			global::UnityEngine.Vector3 position4 = transform.position;
			global::UnityEngine.Vector3 up2 = transform.up;
			global::UnityEngine.Vector3 right2 = transform.right;
			global::UnityEngine.Gizmos.DrawRay(new global::UnityEngine.Vector3
			{
				x = position4.x + (up2.x - right2.x - vector.x) * 0.1f,
				y = position4.y + (up2.y - right2.y - vector.y) * 0.1f,
				z = position4.z + (up2.z - right2.z - vector.z) * 0.1f
			}, new global::UnityEngine.Vector3
			{
				x = vector.x + vector.x,
				y = vector.y + vector.y,
				z = vector.z + vector.z
			});
			global::UnityEngine.Vector3 position5 = transform.position;
			global::UnityEngine.Vector3 up3 = transform.up;
			global::UnityEngine.Vector3 right3 = transform.right;
			global::UnityEngine.Gizmos.DrawRay(new global::UnityEngine.Vector3
			{
				x = position5.x + (right3.x - up3.x - vector.x) * 0.1f,
				y = position5.y + (right3.y - up3.y - vector.y) * 0.1f,
				z = position5.z + (right3.z - up3.z - vector.z) * 0.1f
			}, new global::UnityEngine.Vector3
			{
				x = vector.x + vector.x,
				y = vector.y + vector.y,
				z = vector.z + vector.z
			});
			global::UnityEngine.Vector3 position6 = transform.position;
			global::UnityEngine.Vector3 up4 = transform.up;
			global::UnityEngine.Vector3 right4 = transform.right;
			global::UnityEngine.Gizmos.DrawRay(new global::UnityEngine.Vector3
			{
				x = position6.x + (-up4.x - right4.x - vector.x) * 0.1f,
				y = position6.y + (-up4.y - right4.y - vector.y) * 0.1f,
				z = position6.z + (-up4.z - right4.z - vector.z) * 0.1f
			}, new global::UnityEngine.Vector3
			{
				x = vector.x + vector.x,
				y = vector.y + vector.y,
				z = vector.z + vector.z
			});
			global::UnityEngine.Gizmos.color = color;
		}

		public RenderGlobalSettings()
		{
			fogColor.a = 1f;
			fogEnd = 300f;
			heightFogColor.r = 0f;
			heightFogColor.g = 0f;
			heightFogColor.b = 0f;
			heightFogFar = 30f;
			characterSaturation = 0.5f;
			characterValue = 0.5f;
			stageSaturation = 0.5f;
			stageValue = 0.5f;
			globalIntensity = 1f;
			fogColor.r = 0f;
			fogColor.g = 0f;
			fogColor.b = 0f;
			characterContrast = 0.5f;
			heightFogColor.a = 1f;
			heightFogNear = 3f;
			stageContrast = 0.5f;
		}
	}
}
