using System;
using UnityEngine;

namespace Sekai.UI
{
	public class CardListCell : ListViewItem
	{
		public class ViewData : global::Sekai.CardThumbnailViewDataBase
		{
			public enum EditType
			{
				Nothing,
				NoLeaderMember,
				Leader,
				SubLeader,
				SettingMainDeck,
				SettingMainLeader,
				SettingMainSubLeader,
				SettingSupportDeck,
				MV6thMember
			}

			public EditType Type { get; set; }

			public bool IsSelect { get; set; }

			public ViewData(global::Sekai.UserCard userCard, EditType type, bool isSelect)
				: base(userCard)
			{
				Type = type;
				IsSelect = isSelect;
			}

			public ViewData(global::Sekai.CardThumbnailViewDataBase data, EditType type, bool isSelect)
				: base(data)
			{
				Type = type;
				IsSelect = isSelect;
			}
		}

		[global::UnityEngine.SerializeField]
		protected global::Sekai.UIPartsCardThumbnail cardThumbnail;

		[global::UnityEngine.SerializeField]
		private UIPartsIconInfoView iconInfoView;

		[global::UnityEngine.SerializeField]
		private CustomImage deckInfoImage;

		[global::UnityEngine.SerializeField]
		protected global::UnityEngine.Sprite deckInfoLeaderSpite;

		[global::UnityEngine.SerializeField]
		protected global::UnityEngine.Sprite deckInfoSubLeaderSpite;

		[global::UnityEngine.SerializeField]
		protected global::UnityEngine.Sprite deckInfoEditSprite;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Sprite deckInfoSupportDeckSprite;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Sprite deckInfoMvDeckSprite;

		[global::UnityEngine.SerializeField]
		private CustomImage alreadyCreatedCanvasIcon;

		private bool shouldShowCanvasIcon;

		public global::Sekai.UIPartsCardThumbnail CardThumbnail => cardThumbnail;

		public virtual void Initialize()
		{
		}

		public void SetReferenceTween(global::Sekai.UIPartsMasterLevel master)
		{
			cardThumbnail.SetReferenceTween(master);
		}

		public void SetCover(bool showCover)
		{
			cardThumbnail.Enabled = showCover;
		}

		public virtual void Setup(global::Sekai.CardThumbnailViewDataBase data, global::System.Action<global::Sekai.CardThumbnailViewDataBase> onClick, global::System.Action<global::Sekai.CardThumbnailViewDataBase> onLongPress)
		{
			if (data != null && data is ViewData)
			{
				ViewData viewData = data as ViewData;
				SetCard(viewData.Type, viewData.IsNotShowLeaderLabel);
			}
			cardThumbnail.Setup(data, onClick, onLongPress);
			iconInfoView.Hide();
			if (alreadyCreatedCanvasIcon != null)
			{
				alreadyCreatedCanvasIcon.SetActive(active: false);
			}
		}

		public virtual void SetupSpecialTraining(global::Sekai.CardThumbnailViewDataBase data, global::System.Action<global::Sekai.CardThumbnailViewDataBase> onClick, global::System.Action<global::Sekai.CardThumbnailViewDataBase> onLongPress, string maxLevelTextKey, bool showsMaxLevelText)
		{
			if (data != null && data is ViewData)
			{
				SetCard((data as ViewData).Type);
			}
			cardThumbnail.Setup(data, (!showsMaxLevelText) ? onClick : null, onLongPress);
			UIPartsIconInfoView.ViewData viewData = new UIPartsIconInfoView.ViewData();
			viewData.InfoTextKey = maxLevelTextKey;
			iconInfoView.Setup(viewData);
			SetActiveInfoView(showsMaxLevelText);
			if (alreadyCreatedCanvasIcon != null)
			{
				alreadyCreatedCanvasIcon.SetActive(active: false);
			}
		}

		public virtual void SetupWaitingRoom(global::Sekai.CardThumbnailViewDataBase data, global::System.Action<global::Sekai.CardThumbnailViewDataBase> onClick, global::System.Action<global::Sekai.CardThumbnailViewDataBase> onLongPress)
		{
			if (data != null && data is ViewData)
			{
				ViewData viewData = data as ViewData;
				ViewData.EditType type = viewData.Type;
				viewData.AllowGrowthOnDetail = false;
				SetCard(type);
			}
			iconInfoView.Hide();
			cardThumbnail.SetWaitingRoomResourceDisplay(data, onClick, onLongPress);
			if (alreadyCreatedCanvasIcon != null)
			{
				alreadyCreatedCanvasIcon.SetActive(active: false);
			}
		}

		public void SetActiveCanvasBonusIcon(bool active)
		{
			if (alreadyCreatedCanvasIcon != null)
			{
				alreadyCreatedCanvasIcon.SetActive(active);
			}
		}

		protected void SetCard(ViewData.EditType type, bool isNotShowLeaderLabel = false)
		{
			SetupInteractable(type);
			if (type != ViewData.EditType.Nothing != deckInfoImage.gameObject.activeSelf)
			{
				deckInfoImage.gameObject.SetActive(type != ViewData.EditType.Nothing);
			}
			if (type != ViewData.EditType.Nothing)
			{
				CustomImage customImage = deckInfoImage;
				if (customImage is null)
				{
					throw new global::System.NullReferenceException();
				}
				customImage.sprite = GetDeckInfoImageSprite(type, isNotShowLeaderLabel);
				if ((uint)(type + -4) <= 2u)
				{
					SetupInfoView();
				}
			}
		}

		private global::UnityEngine.Sprite GetDeckInfoImageSprite(ViewData.EditType editType, bool isNotShowLeaderLabel = false)
		{
			if ((uint)(editType + -1) <= 7u)
			{
				switch (editType + -1)
				{
				case ViewData.EditType.SettingSupportDeck:
					return deckInfoMvDeckSprite;
				case ViewData.EditType.SettingMainSubLeader:
					return deckInfoSupportDeckSprite;
				case ViewData.EditType.SettingMainLeader:
					return deckInfoSubLeaderSpite;
				case ViewData.EditType.SettingMainDeck:
					return deckInfoLeaderSpite;
				case ViewData.EditType.Leader:
				{
					global::UnityEngine.Sprite sprite = deckInfoSubLeaderSpite;
					return (!isNotShowLeaderLabel) ? sprite : deckInfoEditSprite;
				}
				case ViewData.EditType.NoLeaderMember:
				{
					global::UnityEngine.Sprite sprite = deckInfoLeaderSpite;
					return (!isNotShowLeaderLabel) ? sprite : deckInfoEditSprite;
				}
				default:
					return deckInfoEditSprite;
				}
			}
			return null;
		}

		private bool IsInfoViewRequired(ViewData.EditType type)
		{
			return (uint)(type + -4) < 3u;
		}

		private void SetupInfoView()
		{
			UIPartsIconInfoView.ViewData viewData = new UIPartsIconInfoView.ViewData();
			viewData.InfoTextKey = "WORD_MAIN_DECK_SETTING";
			iconInfoView.Setup(viewData);
			iconInfoView.Show();
		}

		private void SetupInteractable(ViewData.EditType editType)
		{
			cardThumbnail.Interactable = (uint)(editType + -4) > 2u;
		}

		private void SetActiveInfoView(bool isActive)
		{
			UIPartsIconInfoView uIPartsIconInfoView = iconInfoView;
			if (isActive)
			{
				uIPartsIconInfoView.Show();
			}
			else
			{
				uIPartsIconInfoView.Hide();
			}
		}

		public void SetCheck(bool flag)
		{
			cardThumbnail.IsCheck = flag;
		}

		public void SetEnableLongPress(bool isEnable)
		{
			cardThumbnail.SetEnableLongPress(isEnable);
		}
	}
}
