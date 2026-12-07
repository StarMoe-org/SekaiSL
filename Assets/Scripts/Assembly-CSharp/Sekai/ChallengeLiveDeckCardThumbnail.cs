using System;
using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	public class ChallengeLiveDeckCardThumbnail : DeckCardViewBase
	{
		[global::UnityEngine.SerializeField]
		private UIPartsCardThumbnail cardThumbnail;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.UIPartsReleaseConditionsBalloon balloon;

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
			balloon.Initialize();
			if (flag)
			{
				CardThumbnailViewDataBase data2 = new CardThumbnailViewDataBase(data.UserCard);
				cardThumbnail.Setup(data2, null);
			}
		}

		public void ShowReleaseConditionsBalloon(string sentence)
		{
			balloon.Setup(sentence);
		}
	}
}
