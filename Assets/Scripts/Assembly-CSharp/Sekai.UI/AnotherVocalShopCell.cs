using System;
using System.Collections.Generic;
using CP;
using Sekai.Extensions;
using UnityEngine;

namespace Sekai.UI
{
	public class AnotherVocalShopCell : ListViewItem
	{
		[global::UnityEngine.SerializeField]
		private MusicShopCellView cellView;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.RectTransform charaIconRoot;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject charaIconPrefab;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject plusIcon;

		[global::UnityEngine.SerializeField]
		private CustomButton lockButton;

		[global::UnityEngine.SerializeField]
		private UIPartsReleaseConditionsBalloon transitionBalloon;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UIPartsMVIconGroup mvIconGroup;

		private AnotherVocalShopCellViewData data;

		private bool isBalloonHidden;

		public AnotherVocalShopCellViewData Data => data;

		public global::UnityEngine.Texture2D ImageTexture => cellView.ImageTexture;

		public global::System.Action<global::Sekai.UI.AnotherVocalShopCell> OnPurchase { get; set; }

		private void Awake()
		{
			cellView.Button.RemoveAllAndAddListener(OnClickCell);
			CustomButton button = cellView.Button;
			button.EnableLongPress = true;
			button.OnLongPressEvent = null;
			CustomButton button2 = cellView.Button;
			global::System.Delegate obj = global::System.Delegate.Combine(button2.OnLongPressEvent, new global::System.Action(OnLongClickCell));
			if (obj is not null)
			{
				if (!(obj is global::System.Action))
				{
					throw new global::System.InvalidCastException();
				}
				button2.OnLongPressEvent = obj as global::System.Action;
				if (!(obj is global::System.Action))
				{
					throw new global::System.InvalidCastException();
				}
			}
			else
			{
				button2.OnLongPressEvent = null;
			}
			lockButton.RemoveAllAndAddListener(OnClickLock);
		}

		public void Setup(AnotherVocalShopCellViewData viewData, global::Sekai.TweenRotation masterBadgeTween)
		{
			data = viewData;
			AnotherVocalShopCellViewData anotherVocalShopCellViewData = data;
			global::Sekai.MasterMusicAllModel musicAll = anotherVocalShopCellViewData.MusicAll;
			(string, string) tuple = global::Sekai.MusicUtility.GetJacketVariableResourceInfo(musicAll.MasterMusicAll, anotherVocalShopCellViewData.MusicVocal.Id);
			MusicShopCellView.ViewData viewData2 = new MusicShopCellView.ViewData();
			viewData2.AssetBundleName = tuple.Item1;
			viewData2.FileName = tuple.Item2;
			viewData2.MusicAll = data.MusicAll;
			viewData2.OnSale = viewData.UserData.status == "sale";
			viewData2.SoldOut = viewData.UserData.status == "sold_out";
			viewData2.IsLocked = data.IsLock;
			bool isNew = viewData.IsNew;
			viewData2.MasterBadgeTween = masterBadgeTween;
			viewData2.IsNew = isNew;
			viewData2.MusicDifficulty = data.MasterMusicDifficulty;
			cellView.Setup(viewData2);
			MusicShopCellView musicShopCellView = cellView;
			bool isLock = data.IsLock;
			musicShopCellView.Button.enabled = !isLock && viewData2.OnSale;
			global::CP.GameObjectUtility.DestroyInTransform(charaIconRoot);
			plusIcon.SetActive(value: false);
			global::System.Collections.Generic.List<global::Sekai.MasterMusicVocalCharacterModel>.Enumerator enumerator = viewData.MusicVocal.Characters.GetEnumerator();
			int num = 5;
			try
			{
				while (enumerator.MoveNext())
				{
					global::Sekai.MasterMusicVocalCharacterModel current = enumerator.Current;
					global::CP.GameObjectUtility.Instantiate<global::Sekai.UIPartsCharacterIcon>(charaIconPrefab, charaIconRoot).Setup(current.CharacterId, global::Sekai.UIPartsCharacterIcon.Size.Manual);
					if (num != 1)
					{
						num += -1;
						continue;
					}
					plusIcon.SetActive(value: true);
					break;
				}
			}
			finally
			{
				enumerator.Dispose();
			}
			if (mvIconGroup != null)
			{
				AnotherVocalShopCellViewData anotherVocalShopCellViewData2 = data;
				global::Sekai.MasterMusicVocalModel musicVocal = anotherVocalShopCellViewData2.MusicVocal;
				mvIconGroup.Setup(anotherVocalShopCellViewData2.MusicAll, musicVocal.Id);
			}
			transitionBalloon.Initialize();
		}

		private void OnClickCell()
		{
			global::Sekai.ScreenManager.Instance.Show2ButtonDialog<global::Sekai.AnotherVocalPurchaseConfirmDialog>(global::Sekai.DialogType.AnotherVocalPurchaseConfirmDialog, null, null, null, null, OnClickDetailOK, null).Setup(data);
		}

		private void OnLongClickCell()
		{
			global::Sekai.ScreenManager.Instance.Show2ButtonDialog<global::Sekai.AnotherVocalPurchaseConfirmDialog>(global::Sekai.DialogType.AnotherVocalPurchaseConfirmDialog, null, null, null, null, OnClickDetailOK, null).Setup(data, isLongTap: true);
		}

		private void OnClickLock()
		{
			UIPartsReleaseConditionsBalloon.ViewData viewData = new UIPartsReleaseConditionsBalloon.ViewData(data.MusicAll.Music.ReleaseConditionId);
			transitionBalloon.Setup(viewData);
		}

		private void OnClickDetailOK()
		{
			global::CP.SystemUtility.SafeCallback(OnPurchase, this);
		}

		private void Update()
		{
			UIPartsReleaseConditionsBalloon uIPartsReleaseConditionsBalloon = transitionBalloon;
			lockButton.enabled = uIPartsReleaseConditionsBalloon.transform.position.y < 0.6f && transitionBalloon.transform.position.y > -0.8f;
			if (lockButton.enabled)
			{
				isBalloonHidden = false;
			}
			else if (!isBalloonHidden)
			{
				UIPartsReleaseConditionsBalloon uIPartsReleaseConditionsBalloon2 = transitionBalloon;
				isBalloonHidden = true;
				uIPartsReleaseConditionsBalloon2.Hide();
			}
		}
	}
}
