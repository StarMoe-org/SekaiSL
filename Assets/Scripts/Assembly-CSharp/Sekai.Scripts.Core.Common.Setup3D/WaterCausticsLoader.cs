using UnityEngine;

namespace Sekai.Scripts.Core.Common.Setup3D
{
	public class WaterCausticsLoader
	{
		public static global::UnityEngine.GameObject LoadCausticsProjectorPrefab()
		{
			return LoadProjectorFromAssetBundle();
		}

		internal static global::UnityEngine.GameObject LoadProjectorFromAssetBundle()
		{
			string waterCausticsProjectorBundleName = global::Sekai.AssetBundleNames.GetWaterCausticsProjectorBundleName();
			global::UnityEngine.GameObject gameObject = global::Sekai.AssetBundleUtility.LoadAsset<global::UnityEngine.GameObject>(waterCausticsProjectorBundleName, "WaterCausticsProjector");
			if (gameObject == null)
			{
				global::UnityEngine.Debug.LogError("コースティクスのABロードに失敗しました。 bundleName=" + waterCausticsProjectorBundleName + ", resourceName=" + "WaterCausticsProjector");
			}
			return gameObject;
		}
	}
}
