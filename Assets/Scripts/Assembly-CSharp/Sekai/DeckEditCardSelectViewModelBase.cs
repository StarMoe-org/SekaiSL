using System;
using Sekai.UI;

namespace Sekai
{
	public abstract class DeckEditCardSelectViewModelBase : IDeckEditCardSelectViewModel
	{
		public CardDeckCutOutViewDataBase Data { get; protected set; }

		public DeckView.DeckData Deck { get; protected set; }

		public CardDeckCutOutViewDataBase[] MemberDataArray { get; protected set; }

		public global::System.Action<global::Sekai.CardDeckCutOutViewDataBase> OnClickCell { get; set; }

		public global::System.Action<global::Sekai.CardDeckCutOutViewDataBase> OnClickDecide { get; set; }

		public global::System.Action<global::Sekai.CardDeckCutOutViewDataBase> OnResetCallback { get; set; }

		public bool EnabledResetButton { get; set; }

		public bool IsChallengeLive { get; protected set; }

		public int ChallengeLiveCharacterId { get; protected set; }

		public bool IsMusicVideo { get; set; }

		public bool IsActiveMvDeck { get; set; }

		public bool IsMusicVideoOnlyDeck { get; set; }

		public SortFilterConfigBase SortFilterConfig { get; protected set; }

		public SortFilterSettingData SettingDataConfig => SortFilterConfig.SettingDataConfig;

		public CardListFilterDialog.ViewData FilterDialogViewData { get; protected set; }

		public bool ExistsCard => Data.ExistsCard();

		public void Reset()
		{
			if (Data.ExistsCard())
			{
				OnResetCallback?.Invoke(Data);
			}
		}

		public abstract global::Sekai.UI.CardListCell.ViewData.EditType GetEditType(int cardId);
	}
}
