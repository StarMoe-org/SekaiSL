using System;
using CP;

namespace Sekai.UI
{
	public class DeckEditCardSelectCardListCell : CardListCell
	{
		public override void Setup(global::Sekai.CardThumbnailViewDataBase data, global::System.Action<global::Sekai.CardThumbnailViewDataBase> onClick, global::System.Action<global::Sekai.CardThumbnailViewDataBase> onLongPress)
		{
			base.Setup(data, onClick, onLongPress);
			global::Sekai.UIPartsCardThumbnail uIPartsCardThumbnail;
			bool isCheck;
			if (data != null && data is ViewData)
			{
				ViewData viewData = data as ViewData;
				SetCard(viewData.Type, viewData.IsNotShowLeaderLabel);
				uIPartsCardThumbnail = cardThumbnail;
				isCheck = viewData.IsSelect;
			}
			else
			{
				global::CP.LogUtility.LogError("Not DeckEditCardSelectCardListCell.VeiwData");
				SetCard(ViewData.EditType.Nothing);
				uIPartsCardThumbnail = cardThumbnail;
				isCheck = false;
			}
			uIPartsCardThumbnail.IsCheck = isCheck;
		}

		private void SetSelect(bool isSelect)
		{
			cardThumbnail.IsCheck = isSelect;
		}

		public void SetActive(bool isActive)
		{
			gameObject.SetActive(isActive);
		}
	}
}
