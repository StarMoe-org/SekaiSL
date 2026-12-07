using Sekai.UI;

namespace Sekai
{
	public class ChallengeLiveDeckEditCardSelectViewModel : DeckEditCardSelectViewModelBase
	{
		public ChallengeLiveDeckEditCardSelectViewModel(CardDeckCutOutViewDataBase data, DeckView.DeckData deckData, int challengeLiveCharacterId)
		{
			Data = data;
			Deck = deckData;
			MemberDataArray = deckData.MemberDatas;
			IsChallengeLive = true;
			ChallengeLiveCharacterId = challengeLiveCharacterId;
			SortFilterConfig = new DeckEditCardSortFilterConfig();
			FilterDialogViewData = new CardListFilterDialog.ViewData(CharacterUtility.GetFilterUnit(ChallengeLiveCharacterId));
		}

		public override global::Sekai.UI.CardListCell.ViewData.EditType GetEditType(int cardId)
		{
			if (Deck.LeaderCardId == cardId)
			{
				return global::Sekai.UI.CardListCell.ViewData.EditType.Leader;
			}
			if (Deck.SubLeaderCardId == cardId)
			{
				return global::Sekai.UI.CardListCell.ViewData.EditType.SubLeader;
			}
			return Deck.ContainsCard(cardId) ? global::Sekai.UI.CardListCell.ViewData.EditType.NoLeaderMember : global::Sekai.UI.CardListCell.ViewData.EditType.Nothing;
		}
	}
}
