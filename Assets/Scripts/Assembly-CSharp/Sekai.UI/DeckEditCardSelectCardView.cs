using System;
using UnityEngine;

namespace Sekai.UI
{
	public class DeckEditCardSelectCardView : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private DeckEditCardSelectCardListCell card;

		public void Setup(global::Sekai.CardThumbnailViewDataBase data, global::System.Action<global::Sekai.CardThumbnailViewDataBase> onClick, global::System.Action<global::Sekai.CardThumbnailViewDataBase> onLongPress)
		{
			card.SetActive(data != null);
			if (data != null)
			{
				card.Setup(data, onClick, onLongPress);
			}
		}
	}
}
