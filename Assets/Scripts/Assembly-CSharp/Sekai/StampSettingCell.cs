using System;
using CP;
using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	public class StampSettingCell : global::Sekai.UI.ListViewItem
	{
		public class ViewData
		{
			public int StampId { get; set; }

			public bool FavoriteFlg { get; set; }

			public ulong ObtainedAt { get; set; }
		}

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton button;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.UITextureLoader texLoader;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject stampBody;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomRawImage tex;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject settingObj;

		private MasterStamp masterStamp;

		public readonly global::UnityEngine.Vector2 StampSizeL;

		public readonly global::UnityEngine.Vector2 StampSizeM;

		public readonly global::UnityEngine.Vector2 StampSizeS;

		private ViewData data;

		public global::System.Action<global::Sekai.StampSettingCell.ViewData> OnClickCallback { get; set; }

		public ViewData Data => data;

		public global::System.Action<global::Sekai.StampSettingCell> OnClick { get; set; }

		private void OnLoadSuccess(AssetManager.BundleElement _)
		{
			stampBody.SetActive(value: true);
		}

		public void Initialize()
		{
		}

		public void Setup(ViewData viewData)
		{
			data = viewData;
			this.masterStamp = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterStamp(data.StampId);
			MasterStamp masterStamp = this.masterStamp;
			texLoader.Load(AssetBundleNames.GetStampBundleName(masterStamp.assetbundleName), this.masterStamp.assetbundleName, OnLoadSuccess);
			button.onClick.RemoveAllListeners();
			button.onClick.AddListener(OnClickButton);
			ViewData viewData2 = data;
			settingObj.SetActive(viewData2.FavoriteFlg);
		}

		private void OnClickButton()
		{
			data.FavoriteFlg = true;
			settingObj.SetActive(value: true);
			global::CP.SystemUtility.SafeCallback(OnClickCallback, data);
		}

		public void UpdateCell(ViewData viewData)
		{
			data = viewData;
			this.masterStamp = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterStamp(data.StampId);
			MasterStamp masterStamp = this.masterStamp;
			texLoader.Load(AssetBundleNames.GetStampBundleName(masterStamp.assetbundleName), this.masterStamp.assetbundleName, OnLoadSuccess);
		}

		public StampSettingCell()
		{
			StampSizeL.x = 296f;
			StampSizeL.y = 256f;
			StampSizeM.x = 220f;
			StampSizeM.y = 190f;
			StampSizeS = new global::UnityEngine.Vector2
			{
				x = 178f,
				y = 154f
			};
		}
	}
}
