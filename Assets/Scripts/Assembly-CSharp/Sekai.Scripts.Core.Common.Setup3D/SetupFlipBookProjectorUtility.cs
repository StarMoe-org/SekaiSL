using System.Collections.Generic;
using Sekai.Core;
using UnityEngine;

namespace Sekai.Scripts.Core.Common.Setup3D
{
	public class SetupFlipBookProjectorUtility
	{
		public static class GameObjectNameDefine
		{
			public const string WaterCausticsProjector = "WaterCausticsProjector";
		}

		private static bool enableShaderKeyword;

		public static bool EnableShaderKeyword
		{
			get
			{
				return enableShaderKeyword;
			}
			private set
			{
				enableShaderKeyword = value;
			}
		}

		public static void SetupFlipBook(global::System.Collections.Generic.Dictionary<string, global::UnityEngine.Object> timelineBindingObj, global::UnityEngine.Transform root, bool enableFlipBookProjector)
		{
			if (enableFlipBookProjector)
			{
				timelineBindingObj["WaterCausticsProjector"] = LoadWaterCausticsProjector(root, out var success).gameObject;
				global::Sekai.Core.SekaiGlobalFlipBookProjector.SetFlipBookActive(success);
				enableShaderKeyword = success;
			}
			else if (!enableShaderKeyword)
			{
				global::Sekai.Core.SekaiGlobalFlipBookProjector.SetFlipBookActive(active: false);
			}
		}

		private static global::Sekai.Core.SekaiGlobalFlipBookProjector LoadWaterCausticsProjector(global::UnityEngine.Transform root, out bool success)
		{
			global::UnityEngine.GameObject gameObject = WaterCausticsLoader.LoadProjectorFromAssetBundle();
			global::Sekai.Core.SekaiGlobalFlipBookProjector sekaiGlobalFlipBookProjector;
			if (!(gameObject != null))
			{
				sekaiGlobalFlipBookProjector = null;
			}
			else
			{
				sekaiGlobalFlipBookProjector = global::UnityEngine.Object.Instantiate(gameObject, root, worldPositionStays: true).GetComponent<global::Sekai.Core.SekaiGlobalFlipBookProjector>();
				if (sekaiGlobalFlipBookProjector != null)
				{
					sekaiGlobalFlipBookProjector.name = "WaterCausticsProjector";
					sekaiGlobalFlipBookProjector.Setup();
				}
				else
				{
					global::UnityEngine.Debug.LogError("SekaiGlobalFlipBookProjectorコンポーネントがアタッチされていません.\u3000prefab.name=" + gameObject.name);
				}
			}
			success = sekaiGlobalFlipBookProjector != null;
			return sekaiGlobalFlipBookProjector;
		}

		public static void ResetFlipBookProjector()
		{
			enableShaderKeyword = false;
			global::Sekai.Core.SekaiGlobalFlipBookProjector.SetFlipBookActive(active: false);
		}
	}
}
