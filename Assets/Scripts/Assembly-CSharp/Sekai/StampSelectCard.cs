using CP;
using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	public class StampSelectCard : global::Sekai.UI.PageChangerCell
	{
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Transform contentNode;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton selectButton;

		[global::UnityEngine.SerializeField]
		private StampSelectCardContent contentPrefab;

		private StampCardData contentData;

		private StampSelectCardContent content;

		public void Setup(StampCardData data, AssetBundleLoader assetBundleLoader)
		{
			if (!global::CP.GameObjectUtility.IsNull(content))
			{
				global::UnityEngine.Object.Destroy(content.gameObject);
				content = null;
			}
			selectButton.onClick.RemoveAllListeners();
			selectButton.enabled = false;
			contentData = data;
			content = global::CP.GameObjectUtility.Instantiate<StampSelectCardContent>(contentPrefab.gameObject, contentNode);
			content.Setup(contentData, assetBundleLoader);
		}
	}
}
