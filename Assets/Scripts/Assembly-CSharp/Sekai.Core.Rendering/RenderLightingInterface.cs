using CP;

using UnityEngine;

namespace Sekai.Core.Rendering
{
	public class RenderLightingInterface : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private RenderGlobalSettings globalSettings;

		[global::UnityEngine.SerializeField]
		private RenderStageAmbientLight stageAmbientLight;

		[global::UnityEngine.SerializeField]
		private RenderStagePointLight[] stagePointLights;

		[global::UnityEngine.SerializeField]
		private RenderCharacterAmbientLight[] characterAmbientLights;

		[global::UnityEngine.SerializeField]
		private RenderCharacterRimLight characterRimLight;

		[global::UnityEngine.SerializeField]
		private RenderFlareLight flareLight;

		[global::UnityEngine.SerializeField]
		private RenderColorLUT colorLUT;

		

		private global::UnityEngine.Vector3 flareLightBasePosition;

		public RenderGlobalSettings GlobalSettings
		{
			get
			{
				return globalSettings;
			}
			set
			{
				globalSettings = value;
			}
		}

		public RenderStageAmbientLight StageAmbientLight
		{
			get
			{
				return stageAmbientLight;
			}
			set
			{
				stageAmbientLight = value;
			}
		}

		public RenderStagePointLight[] StagePointLights
		{
			get
			{
				return stagePointLights;
			}
			set
			{
				stagePointLights = value;
			}
		}

		public RenderCharacterAmbientLight[] CharacterAmbientLights
		{
			get
			{
				return characterAmbientLights;
			}
			set
			{
				characterAmbientLights = value;
			}
		}

		public RenderCharacterRimLight CharacterRimLight
		{
			get
			{
				return characterRimLight;
			}
			set
			{
				characterRimLight = value;
			}
		}

		public RenderFlareLight FlareLight
		{
			get
			{
				return flareLight;
			}
			set
			{
				flareLight = value;
			}
		}

		public RenderColorLUT ColorLUT
		{
			get
			{
				return colorLUT;
			}
			set
			{
				colorLUT = value;
			}
		}

		

		public static RenderLightingInterface Create(global::UnityEngine.Transform parent = null)
		{
			RenderLightingInterface renderLightingInterface = global::CP.GameObjectUtility.Instantiate<RenderLightingInterface>(global::UnityEngine.Resources.Load<global::UnityEngine.GameObject>("Core/Rendering/LightingInterface"), parent);
			global::UnityEngine.Vector3 position = renderLightingInterface.flareLight.transform.position;
			
			renderLightingInterface.flareLightBasePosition = position;
			
			return renderLightingInterface;
		}

		public void Reset()
		{
			globalSettings.Reset();
			stageAmbientLight.Reset();
			characterRimLight.Reset();
			RenderStagePointLight[] array = stagePointLights;
			int num = 0;
			long num2 = 0L;
			while (num < array.Length)
			{
				array[(nint)num2].Reset();
				array = stagePointLights;
				num++;
				num2++;
			}
			RenderCharacterAmbientLight[] array2 = characterAmbientLights;
			int num3 = 0;
			long num4 = 0L;
			while (num3 < array2.Length)
			{
				array2[(nint)num4].Reset();
				array2 = characterAmbientLights;
				num3++;
				num4++;
			}
			flareLight.Reset();
			RenderColorLUT renderColorLUT = colorLUT;
			renderColorLUT.Lut3DTexture = null;
			renderColorLUT.LutPoint = default;
			renderColorLUT.NonLutPoint = default;
			renderColorLUT.LutBlend = 0f;
			
		}

		public void ResetRate(float rate)
		{
			globalSettings.ResetRate(rate);
			stageAmbientLight.ResetRate(rate);
			characterRimLight.ResetRate(rate);
			RenderStagePointLight[] array = stagePointLights;
			int num = 0;
			long num2 = 0L;
			while (num < array.Length)
			{
				array[(nint)num2].ResetRate(rate);
				array = stagePointLights;
				num++;
				num2++;
			}
			RenderCharacterAmbientLight[] array2 = characterAmbientLights;
			int num3 = 0;
			long num4 = 0L;
			while (num3 < array2.Length)
			{
				array2[(nint)num4].ResetRate(rate);
				array2 = characterAmbientLights;
				num3++;
				num4++;
			}
			flareLight.ResetRate(rate);
		}

		public void SetSwitchPreParameter()
		{
			RenderGlobalSettings renderGlobalSettings = globalSettings;
			float globalScreenFade = renderGlobalSettings.GlobalScreenFade;
			global::UnityEngine.Color globalScreenFadeColor = renderGlobalSettings.GlobalScreenFadeColor;
			renderGlobalSettings.SetSwitchPreParameter();
			stageAmbientLight.SetSwitchPreParameter();
			RenderCharacterRimLight renderCharacterRimLight = characterRimLight;
			global::UnityEngine.Color color = renderCharacterRimLight.Color;
			float intensity = renderCharacterRimLight.Intensity;
			float brightness = renderCharacterRimLight.Brightness;
			renderCharacterRimLight.SetSwitchPreParameter();
			RenderStagePointLight[] array = stagePointLights;
			int num = 0;
			long num2 = 0L;
			while (num < array.Length)
			{
				array[(nint)num2].SetSwitchPreParameter();
				array = stagePointLights;
				num++;
				num2++;
			}
			RenderCharacterAmbientLight[] array2 = characterAmbientLights;
			int num3 = 0;
			long num4 = 0L;
			while (num3 < array2.Length)
			{
				RenderCharacterAmbientLight renderCharacterAmbientLight = array2[(nint)num4];
				global::UnityEngine.Color color2 = renderCharacterAmbientLight.Color;
				float intensity2 = renderCharacterAmbientLight.Intensity;
				float brightness2 = renderCharacterAmbientLight.Brightness;
				renderCharacterAmbientLight.SetSwitchPreParameter();
				array2 = characterAmbientLights;
				num3++;
				num4++;
			}
			RenderFlareLight renderFlareLight = flareLight;
			global::UnityEngine.Color color3 = renderFlareLight.Color;
			float intensity3 = renderFlareLight.Intensity;
			float size = renderFlareLight.Size;
			renderFlareLight.SetSwitchPreParameter();
		}

		public void SetSwitchRate(float rate)
		{
			globalSettings.SwitchRate = rate;
			stageAmbientLight.SwitchRate = rate;
			characterRimLight.SwitchRate = rate;
			RenderStagePointLight[] array = stagePointLights;
			int num = array.Length;
			if (num >= 1)
			{
				long num2 = 0L;
				int num3 = 0;
				while (true)
				{
					array[(nint)num2].SwitchRate = rate;
					if (num3 + 1 >= num)
					{
						break;
					}
					num2 = (uint)(num3 + 1);
					num3++;
				}
			}
			RenderCharacterAmbientLight[] array2 = characterAmbientLights;
			int num4 = array2.Length;
			if (num4 >= 1)
			{
				long num5 = 0L;
				int num6 = 0;
				while (true)
				{
					array2[(nint)num5].SwitchRate = rate;
					if (num6 + 1 >= num4)
					{
						break;
					}
					num5 = (uint)(num6 + 1);
					num6++;
				}
				flareLight.SwitchRate = rate;
			}
			else
			{
				flareLight.SwitchRate = rate;
			}
		}

		public void SetFlareLightPosition(global::UnityEngine.Vector3 position)
		{
			global::UnityEngine.Transform transform = flareLight.transform;
			float y = flareLightBasePosition.y;
			float z = flareLightBasePosition.z;
			float x = flareLightBasePosition.x;
			transform.position = new global::UnityEngine.Vector3
			{
				x = position.x + x,
				y = position.y + y,
				z = position.z + z
			};
		}
	}
}
