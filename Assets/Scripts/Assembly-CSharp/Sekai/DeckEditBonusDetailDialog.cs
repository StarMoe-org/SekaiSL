using Sekai.Extensions;
using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	public class DeckEditBonusDetailDialog : Common1ButtonDialog
	{
		public class ViewData
		{
			public MasterEvent MasterEvent { get; }

			public DeckView.DeckData DeckData { get; }

			public SupportDeckData SupportDeckData { get; }

			public ViewData(MasterEvent masterEvent, DeckView.DeckData deckData, SupportDeckData supportDeckData)
			{
				MasterEvent = masterEvent;
				DeckData = deckData;
				SupportDeckData = supportDeckData;
			}
		}

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.UITextureLoader _eventPointIconLoader;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.UITextureLoader _chapterBadgeIconLoader;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage _eventPointIcon;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage _chapterBadgeIcon;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _totalEventPointBonusText;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _mainEventPointBonusText;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _supportEventPointBonusText;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _totalChapterBadgeBonusText;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _mainChapterBadgeBonusText;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _supportChapterBadgeBonusText;

		protected override void Awake()
		{
			AwakeProcess();
			_eventPointIcon.preserveAspect = true;
			_chapterBadgeIcon.preserveAspect = true;
		}

		public void Setup(ViewData data)
		{
			SetupIcon(data);
			SetupBonus(data);
		}

		private void SetupIcon(ViewData data)
		{
			int characterID = data.SupportDeckData.CharacterID;
			global::Sekai.UI.UITextureLoader eventPointIconLoader = _eventPointIconLoader;
			MasterEvent masterEvent = data.MasterEvent;
			int? num = null;
			EventUtility.GetIconTextureLoader(masterEvent, eventPointIconLoader, EventUtility.EventIconType.Point, EventUtility.EventIconSize.L, characterID);
			int characterID2 = data.SupportDeckData.CharacterID;
			global::Sekai.UI.UITextureLoader chapterBadgeIconLoader = _chapterBadgeIconLoader;
			MasterEvent masterEvent2 = data.MasterEvent;
			int? num2 = null;
			EventUtility.GetIconTextureLoader(masterEvent2, chapterBadgeIconLoader, EventUtility.EventIconType.Badge, EventUtility.EventIconSize.L, characterID2);
		}

		private void SetupBonus(ViewData data)
		{
			float deckEventBonus = DeckUtility.GetDeckEventBonus(data.MasterEvent, data.DeckData);
			(decimal, decimal) supportDeckBonus = data.SupportDeckData.GetSupportDeckBonus();
			_mainEventPointBonusText.SetWordingText("FORMAT_ADD_PARAM", deckEventBonus.TruncatedToDecimalPlaces(1));
			_mainChapterBadgeBonusText.SetWordingText("FORMAT_ADD_PARAM", deckEventBonus.TruncatedToDecimalPlaces(1));
			
			
			
			global::Sekai.UI.CustomTextMesh totalChapterBadgeBonusText = _totalChapterBadgeBonusText;
			object[] array = new object[1];
			
			{
				
				totalChapterBadgeBonusText.SetWordingText("FORMAT_ADD_PARAM", array);
			}
		}
	}
}
