using CP;
using Sekai.Core.Rendering;
using UnityEngine;

namespace Sekai.Core
{
	public class GraphicsUtility
	{
		public static readonly string PVPath = "Core/Common/";

		public static readonly string GlobalSettingsPath = "SekaiGlobalSettings";

		public static readonly string DirectionalLightPath = "Light/SekaiDirectionalLight";

		public static readonly string AmbientLightPath = "Light/SekaiAmbientLight";

		public static readonly string CharacterAmbientLightPath = "Light/SekaiCharacterAmbientLight";

		public static readonly string GlobalCharacterShadowLight = "Light/SekaiGlobalCharacterShadowLight";

		public static readonly string GlobalSpotLightPath = "Light/SekaiGlobalSpotLight";

		public static readonly string RimLightPath = "Light/SekaiCharacterRimLight";

		public static readonly string FlareLightPath = "Light/SekaiFlareLight";

		public static readonly string StagePointLightPath = "Light/StagePointLight";

		public static SekaiGlobalSettings CreateGlobalSettings(global::UnityEngine.Transform parent)
		{
			return LoadObject(PVPath + GlobalSettingsPath, parent).GetComponent<SekaiGlobalSettings>();
		}

		public static global::Sekai.SekaiAmbientLight CreateAmbientLight(global::UnityEngine.Transform parent)
		{
			return LoadObject(PVPath + AmbientLightPath, parent).GetComponent<global::Sekai.SekaiAmbientLight>();
		}

		

		public static global::Sekai.SekaiDirectionalLight CreateDirectionalLight(global::UnityEngine.Transform parent)
		{
			return LoadObject(PVPath + DirectionalLightPath, parent).GetComponent<global::Sekai.SekaiDirectionalLight>();
		}

		

		public static global::Sekai.SekaiGlobalSpotLight CreateGlobalSpotLight(global::UnityEngine.Transform parent)
		{
			return LoadObject(PVPath + GlobalSpotLightPath, parent).GetComponent<global::Sekai.SekaiGlobalSpotLight>();
		}

		public static global::Sekai.Core.Rendering.RenderStagePointLight CreateStagePointLight(global::UnityEngine.Transform parent)
		{
			return LoadObject(PVPath + StagePointLightPath, parent).GetComponent<global::Sekai.Core.Rendering.RenderStagePointLight>();
		}

		

		

		private static global::UnityEngine.GameObject LoadObject(string path, global::UnityEngine.Transform parent)
		{
			global::UnityEngine.GameObject gameObject = global::UnityEngine.Resources.Load<global::UnityEngine.GameObject>(path);
			if (gameObject == null)
			{
				global::CP.LogUtility.LogError("ライトモデルが存在しません。 path=" + path);
			}
			return global::CP.GameObjectUtility.Instantiate(gameObject, parent);
		}
	}
}
