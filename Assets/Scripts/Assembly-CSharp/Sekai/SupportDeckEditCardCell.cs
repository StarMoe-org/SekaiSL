using System;
using Sekai.Extensions;
using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	public class SupportDeckEditCardCell : global::Sekai.UI.ListViewItem
	{
		[global::UnityEngine.SerializeField]
		private DeckCardThumbnail _deckCardThumbnail;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.UITextureLoader _eventPointIconLoader;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _eventPointBonusText;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.UITextureLoader _chapterBadgeIconLoader;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _chapterBadgeBonusText;

		public void Setup(MasterEvent masterEvent, int gameCharacterId, CardDeckCutOutViewDataBase data, global::System.Action<global::Sekai.CardDeckCutOutViewDataBase> onClick = null, global::System.Action<global::Sekai.CardDeckCutOutViewDataBase> onLongPress = null)
		{
			_deckCardThumbnail.Setup(data, onClick, onLongPress);
			global::Sekai.UI.UITextureLoader eventPointIconLoader = _eventPointIconLoader;
			int? num = null;
			EventUtility.GetIconTextureLoader(masterEvent, eventPointIconLoader, EventUtility.EventIconType.Point, EventUtility.EventIconSize.S, gameCharacterId);
			global::Sekai.UI.UITextureLoader chapterBadgeIconLoader = _chapterBadgeIconLoader;
			int? num2 = null;
			EventUtility.GetIconTextureLoader(masterEvent, chapterBadgeIconLoader, EventUtility.EventIconType.Badge, EventUtility.EventIconSize.S, gameCharacterId);
			if (data.ExistsCard())
			{
				
				string format = WordingManager.Get("WORD_PERCENT_VALUE");
				
				
			}
			else
			{
				string text = WordingManager.Get("WORD_EMPTY_SUPPORT_DECK_MEMBER");
				_eventPointBonusText.text = text;
				_chapterBadgeBonusText.text = text;
			}
		}
	}
}
