using System;
using CP;
using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	public sealed class AreaReleasedWithThumbnailDialog : SubWindowDialog, global::System.IDisposable
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.UITextureLoader _thumbnailLoader;

		public static void Show(int areaId)
		{
			AreaReleasedWithThumbnailDialog areaReleasedWithThumbnailDialog = ScreenManager.Instance.ShowSubWindowDialog<AreaReleasedWithThumbnailDialog>(null, null, allowCloseExternal: true, DialogType.AreaReleasedWithThumbnailDialog);
			if (areaReleasedWithThumbnailDialog == null)
			{
				global::CP.LogUtility.LogError("AreaReleasedWithThumbnailDialog is not found.");
			}
			else
			{
				areaReleasedWithThumbnailDialog.Setup(areaId);
			}
		}

		private void Setup(int areaId)
		{
			_thumbnailLoader.Load(AssetBundleNames.GetAreaReleasedThumbnailName(areaId), $"area{areaId}");
		}

		protected override void OnClosed()
		{
			_thumbnailLoader.Unload();
			base.OnClosed();
		}

		public void Dispose()
		{
			_thumbnailLoader.Unload();
		}
	}
}
