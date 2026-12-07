using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	public class ThanksCommunityReportSubWindowDialog : SubWindowDialog
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.UITextureLoader texLoader;

		public void SetUp()
		{
			texLoader.Load(AssetBundleNames.GetStampBundleName("stamp0237"), "stamp0237");
		}
	}
}
