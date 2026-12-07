using System;
using Beebyte.Obfuscator;
using CP;
using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	public class HomeBannerCell : global::Sekai.UI.PageChangerCell
	{
		[global::UnityEngine.SerializeField]
		protected global::Sekai.UI.UITextureLoader loader;

		public global::System.Action<global::Sekai.UserHomeBanner> OnClick;

		private UserHomeBanner data;

		public void Setup(UserHomeBanner data)
		{
			this.data = data;
			loader.Load(AssetBundleNames.GetHomeBannerName(data.assetbundleName), data.assetbundleName);
		}

		[global::Beebyte.Obfuscator.SkipAttribute]
		public void OnClickCell()
		{
			global::CP.SystemUtility.SafeCallback(OnClick, data);
		}
	}
}
