using UnityEngine;

namespace Sekai.UI
{
	public class UIPartsLeftTabListThumbnailCell : UIPartsLeftTabListCellBase
	{
		public class ThumbnailViewData : ViewData
		{
			public string AssetBundleName { get; }

			public string AssetBundleFileName { get; }

			public ThumbnailViewData(string assetBundleName, string assetBundleFileName, ViewData[] subTabData = null, bool isSub = false)
				: base(subTabData, isSub)
			{
				AssetBundleName = assetBundleName;
				AssetBundleFileName = assetBundleFileName;
			}
		}

		[global::UnityEngine.SerializeField]
		private global::Sekai.UIPartsThumbnail thumbnail;

		public global::Sekai.UIPartsThumbnail Thumbnail => thumbnail;

		private new ThumbnailViewData ViewData
		{
			get
			{
				ViewData viewData = base.viewData;
				if (viewData != null)
				{
					if (!(viewData is ThumbnailViewData))
					{
						return null;
					}
					return viewData as ThumbnailViewData;
				}
				return null;
			}
		}

		protected override void SetView()
		{
			base.SetView();
			thumbnail.Load(ViewData.AssetBundleName, ViewData.AssetBundleFileName);
		}
	}
}
