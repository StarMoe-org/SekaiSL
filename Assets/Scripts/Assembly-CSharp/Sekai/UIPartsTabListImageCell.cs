using System;
using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	public class UIPartsTabListImageCell : UIPartsTabListCellBase
	{
		public class ImageViewData : ViewData
		{
			public string AssetBundleName { get; set; }

			public string AssetBundleFileName { get; set; }

			public ImageViewData(int id, string assetBundleName, string assetBundleFileName, ViewData[] subTabListViewData = null)
				: base(id, subTabListViewData)
			{
				AssetBundleName = assetBundleName;
				AssetBundleFileName = assetBundleFileName;
			}
		}

		[global::UnityEngine.SerializeField]
		private UIPartsThumbnail thumbnail;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage image;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject pattern;

		public UIPartsThumbnail Thumbnail => thumbnail;

		public override void Setup(ViewData data, global::System.Action<global::Sekai.UIPartsTabListCellBase.ViewData> onSelect)
		{
			base.Setup(data, onSelect);
			ImageViewData imageViewData = (ImageViewData)viewData;
			thumbnail.Load(imageViewData.AssetBundleName, imageViewData.AssetBundleFileName);
		}

		public override void ChangeSelectDisplay()
		{
			image.SpriteName = "tab_selected_yw";
			if (!pattern.activeSelf)
			{
				pattern.SetActive(value: true);
			}
		}

		public override void ChangeNotSelectedDisplay()
		{
			image.SpriteName = "tab_nomal_lgn";
			if (pattern.activeSelf)
			{
				pattern.SetActive(value: false);
			}
		}
	}
}
