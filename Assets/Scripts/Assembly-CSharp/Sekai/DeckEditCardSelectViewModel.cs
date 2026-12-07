using Sekai.UI;

namespace Sekai
{
	public class DeckEditCardSelectViewModel : DeckEditCardSelectViewModelBase
	{
		private SupportDeckData[] SupportDeckDataArray { get; }

		public DeckEditCardSelectViewModel(CardDeckCutOutViewDataBase data, DeckView.DeckData deckData, SupportDeckData[] supportDeckDataArray = null)
		{
			Data = data;
			Deck = deckData;
			MemberDataArray = deckData.MemberDatas;
			SortFilterConfig = new DeckEditCardSortFilterConfig();
			FilterDialogViewData = new CardListFilterDialog.ViewData();
			SupportDeckDataArray = supportDeckDataArray;
		}

		public override global::Sekai.UI.CardListCell.ViewData.EditType GetEditType(int cardId)
		{
			int cardId2 = cardId;
			if (Deck.LeaderCardId == cardId)
			{
				return global::Sekai.UI.CardListCell.ViewData.EditType.Leader;
			}
			DeckView.DeckData deck = Deck;
			if (cardId2 == deck.SubLeaderCardId)
			{
				return global::Sekai.UI.CardListCell.ViewData.EditType.SubLeader;
			}
			DeckView.DeckData deck2 = Deck;
			if (cardId2 == deck2.Mv6thMemberCardId)
			{
				if (IsMusicVideo)
				{
					return (global::Sekai.UI.CardListCell.ViewData.EditType)((IsActiveMvDeck ? 1u : 0u) << 3);
				}
				return global::Sekai.UI.CardListCell.ViewData.EditType.Nothing;
			}
			if (Deck.ContainsCard(cardId2))
			{
				return global::Sekai.UI.CardListCell.ViewData.EditType.NoLeaderMember;
			}
			SupportDeckData[] array = SupportDeckDataArray;
			if (array == null)
			{
				return global::Sekai.UI.CardListCell.ViewData.EditType.Nothing;
			}
			if (!array.Any((SupportDeckData x) => x.ContainsCard(cardId2)))
			{
				return global::Sekai.UI.CardListCell.ViewData.EditType.Nothing;
			}
			return global::Sekai.UI.CardListCell.ViewData.EditType.SettingSupportDeck;
		}
	}
}
