using UnityEngine;

namespace Sekai
{
	public class StampCardBoard : global::UnityEngine.MonoBehaviour
	{
		public void Setup(AssetBundleLoader loader, string assetBundleName)
		{
			global::UnityEngine.GameObject gameObject = loader.LoadResource<global::UnityEngine.GameObject>(loader.GetFullAssetName(AssetBundleNames.GetStampMissionSheet(assetBundleName)));
			if (!(gameObject == null))
			{
				global::UnityEngine.Object.Instantiate(gameObject, transform);
			}
		}
	}
}
