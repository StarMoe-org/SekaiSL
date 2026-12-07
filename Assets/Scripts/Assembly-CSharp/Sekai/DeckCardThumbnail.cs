using System;
using System.Text;
using UnityEngine;

namespace Sekai
{
	public class DeckCardThumbnail : DeckCardViewBase
	{
		[global::UnityEngine.SerializeField]
		private UIPartsCardThumbnail cardThumbnail;

		protected override void Awake()
		{
			base.Awake();
			cardThumbnail.Interactable = false;
		}

		public override void Setup(CardDeckCutOutViewDataBase data, global::System.Action<global::Sekai.CardDeckCutOutViewDataBase> onClick = null, global::System.Action<global::Sekai.CardDeckCutOutViewDataBase> onLongPress = null)
		{
			base.Setup(data, onClick, onLongPress);
			bool flag = data.ExistsCard();
			cardThumbnail.gameObject.SetActive(flag);
			if (flag)
			{
				CardThumbnailViewDataBase data2 = new CardThumbnailViewDataBase(data.UserCard);
				cardThumbnail.Setup(data2, null);
			}
		}

		public void UpdateLvDisplay()
		{
			if (viewData != null)
			{
				global::System.Text.StringBuilder stringBuilder = new global::System.Text.StringBuilder();
				int lv = viewData.Lv;
				global::System.Text.StringBuilder stringBuilder2 = stringBuilder.Append(WordingManager.Get("WORD_LV"));
				if (lv <= 9)
				{
					global::System.Text.StringBuilder stringBuilder3 = stringBuilder.Append("  ");
				}
				global::System.Text.StringBuilder stringBuilder4 = stringBuilder.Append(lv);
				cardThumbnail.RefreshParamText(stringBuilder.ToString());
				cardThumbnail.SetActiveParamText(active: true);
			}
		}
	}
}
