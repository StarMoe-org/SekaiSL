using System;
using CP;
using UnityEngine;

namespace Sekai.UI
{
	public class MusicShopCell : ListViewItem
	{
		[global::UnityEngine.SerializeField]
		private MusicShopCellView cellView;

		private MusicShopCellViewData data;

		public MusicShopCellViewData Data => data;

		public global::UnityEngine.Texture2D ImageTexture => cellView.ImageTexture;

		public global::System.Action<global::Sekai.UI.MusicShopCell> OnPurchase { get; set; }

		private void Awake()
		{
			cellView.Button.onClick.AddListener(OnClickCell);
		}

		public void Setup(MusicShopCellViewData viewData, global::Sekai.TweenRotation masterBadgeTween)
		{
			data = viewData;
			(string, string) jacketResourceInfo = global::Sekai.MusicUtility.GetJacketResourceInfo(viewData.MusicAll);
			MusicShopCellView.ViewData viewData2 = new MusicShopCellView.ViewData();
			viewData2.AssetBundleName = jacketResourceInfo.Item1;
			viewData2.FileName = jacketResourceInfo.Item2;
			viewData2.MusicAll = data.MusicAll;
			viewData2.OnSale = viewData.UserData.status == "sale";
			viewData2.SoldOut = viewData.UserData.status == "sold_out";
			bool isNew = viewData.IsNew;
			viewData2.MasterBadgeTween = masterBadgeTween;
			viewData2.IsNew = isNew;
			viewData2.MusicDifficulty = data.MasterMusicDifficulty;
			cellView.Setup(viewData2);
		}

		private void OnClickCell()
		{
			
		}

		private void OnClickDetailOK()
		{
			global::CP.SystemUtility.SafeCallback(OnPurchase, this);
		}
	}
}
