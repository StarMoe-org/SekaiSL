using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	public sealed class UIPartsBlueprintIcon : global::UnityEngine.MonoBehaviour
	{
		private const string ICON_ASSETBUNDLE_FILE_NAME = "icon_blueprint";

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.UITextureLoader _iconLoader;

		public void Setup()
		{
			string mysekaiCategoryIconName = AssetBundleNames.GetMysekaiCategoryIconName("icon_blueprint");
			_iconLoader.Load(mysekaiCategoryIconName, "icon_blueprint");
		}

		public void Show()
		{
			gameObject.SetActive(value: true);
		}

		public void Hide()
		{
			gameObject.SetActive(value: false);
		}
	}
}
