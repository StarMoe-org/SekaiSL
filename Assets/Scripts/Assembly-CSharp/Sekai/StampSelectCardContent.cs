using CP;
using UnityEngine;

namespace Sekai
{
	public class StampSelectCardContent : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private StampCardBoard cardBg;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Transform buttonRoot;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Transform animationRoot;

		

		

		

		private StampCardData cardData;

		public void Setup(StampCardData data, AssetBundleLoader loader)
		{
			cardData = data;
			
			cardBg.Setup(loader, data.CardAssetBundleName);
		}

		

		
	}
}
