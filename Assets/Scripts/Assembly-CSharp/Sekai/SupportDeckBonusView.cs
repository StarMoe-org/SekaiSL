using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	public class SupportDeckBonusView : global::UnityEngine.MonoBehaviour
	{
		public class ViewData
		{
			private readonly global::UnityEngine.Color _ChapterBadgeBonusTextColor;

			public MasterEvent MasterEvent { get; }

			public int GameCharacterId { get; }

			public (decimal, decimal)? SupportDeckBonus { get; }

			public global::UnityEngine.Color EventPointBonusTextColor { get; }

			public global::UnityEngine.Color ChapterBadgeBonusTextColor => _ChapterBadgeBonusTextColor;

			public ViewData(MasterEvent masterEvent, int gameCharacterId, (decimal, decimal)? supportDeckBonus, global::UnityEngine.Color eventPointBonusTextColor, global::UnityEngine.Color chapterBadgeBonusTextColor)
			{
				MasterEvent = masterEvent;
				GameCharacterId = gameCharacterId;
				EventPointBonusTextColor = eventPointBonusTextColor;
				_ChapterBadgeBonusTextColor.r = chapterBadgeBonusTextColor.r;
				_ChapterBadgeBonusTextColor.g = chapterBadgeBonusTextColor.g;
				SupportDeckBonus = supportDeckBonus;
				_ChapterBadgeBonusTextColor.b = chapterBadgeBonusTextColor.b;
				_ChapterBadgeBonusTextColor.a = chapterBadgeBonusTextColor.a;
			}
		}

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.UITextureLoader _eventPointIconLoader;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _eventPointBonusText;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.UITextureLoader _chapterBadgeIconLoader;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _chapterBadgeBonusText;

		public void Setup(ViewData viewData)
		{
			int gameCharacterId = viewData.GameCharacterId;
			MasterEvent masterEvent = viewData.MasterEvent;
			global::Sekai.UI.UITextureLoader eventPointIconLoader = _eventPointIconLoader;
			int? num = null;
			EventUtility.GetIconTextureLoader(masterEvent, eventPointIconLoader, EventUtility.EventIconType.Point, EventUtility.EventIconSize.L, gameCharacterId);
			int gameCharacterId2 = viewData.GameCharacterId;
			MasterEvent masterEvent2 = viewData.MasterEvent;
			global::Sekai.UI.UITextureLoader chapterBadgeIconLoader = _chapterBadgeIconLoader;
			int? num2 = null;
			EventUtility.GetIconTextureLoader(masterEvent2, chapterBadgeIconLoader, EventUtility.EventIconType.Badge, EventUtility.EventIconSize.L, gameCharacterId2);
			bool hasValue = viewData.SupportDeckBonus.HasValue;
			decimal num3 = decimal.Negate(viewData.SupportDeckBonus.GetValueOrDefault().Item1);
			decimal item = viewData.SupportDeckBonus.GetValueOrDefault().Item1;
			if (!hasValue)
			{
				string text = WordingManager.Get("WORD_EMPTY_SUPPORT_DECK_MEMBER");
				_eventPointBonusText.text = text;
				_chapterBadgeBonusText.text = text;
				_eventPointBonusText.color = viewData.EventPointBonusTextColor;
				_chapterBadgeBonusText.color = viewData.ChapterBadgeBonusTextColor;
			}
			else
			{
				string format = WordingManager.Get("WORD_PERCENT_VALUE");
				(decimal, decimal)? supportDeckBonus = viewData.SupportDeckBonus;
				_eventPointBonusText.text = string.Format(format, (int)decimal.Truncate(supportDeckBonus.Value.Item1));
				(decimal, decimal)? supportDeckBonus2 = viewData.SupportDeckBonus;
				_chapterBadgeBonusText.text = string.Format(format, (int)decimal.Truncate(supportDeckBonus2.Value.Item2));
				_eventPointBonusText.color = viewData.EventPointBonusTextColor;
				_chapterBadgeBonusText.color = viewData.ChapterBadgeBonusTextColor;
			}
		}
	}
}
