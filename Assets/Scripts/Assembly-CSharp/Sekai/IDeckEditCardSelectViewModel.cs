using System;
using Sekai.UI;

namespace Sekai
{
	public interface IDeckEditCardSelectViewModel
	{
		CardDeckCutOutViewDataBase Data { get; }

		DeckView.DeckData Deck { get; }

		CardDeckCutOutViewDataBase[] MemberDataArray { get; }

		global::System.Action<global::Sekai.CardDeckCutOutViewDataBase> OnClickCell { get; set; }

		global::System.Action<global::Sekai.CardDeckCutOutViewDataBase> OnClickDecide { get; set; }

		global::System.Action<global::Sekai.CardDeckCutOutViewDataBase> OnResetCallback { get; set; }

		bool EnabledResetButton { get; }

		bool IsChallengeLive { get; }

		int ChallengeLiveCharacterId { get; }

		bool IsMusicVideo { get; set; }

		bool IsActiveMvDeck { get; set; }

		bool IsMusicVideoOnlyDeck { get; set; }

		SortFilterConfigBase SortFilterConfig { get; }

		SortFilterSettingData SettingDataConfig { get; }

		CardListFilterDialog.ViewData FilterDialogViewData { get; }

		bool ExistsCard { get; }

		void Reset();

		global::Sekai.UI.CardListCell.ViewData.EditType GetEditType(int cardId);
	}
}
