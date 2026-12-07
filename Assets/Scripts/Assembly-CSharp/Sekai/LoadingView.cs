using CP;
using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	public class LoadingView : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh title;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh description;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.UITextureLoader imageLoader;

		private MasterTip masterTip;

		public void Setup(MasterTip tip)
		{
			masterTip = tip;
			switch (masterTip.GetViewType())
			{
			case MasterTip.ViewType.TYPE_COMIC:
				title.text = tip.title;
				imageLoader.LoadSync("comic/one_frame", tip.assetbundleName);
				break;
			case MasterTip.ViewType.TYPE_TEXT_TIPS:
				description.text = tip.description;
				break;
			}
		}

		public void SetDescription(string text)
		{
			description.text = text;
		}

		public void Unload()
		{
			MasterTip masterTip = this.masterTip;
			if (masterTip != null && masterTip.GetViewType() == MasterTip.ViewType.TYPE_COMIC)
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.Dispose("comic/one_frame");
			}
		}
	}
}
