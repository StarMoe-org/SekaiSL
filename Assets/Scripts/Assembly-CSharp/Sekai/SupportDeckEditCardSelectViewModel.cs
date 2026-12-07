using Sekai.UI;

namespace Sekai
{
	public class SupportDeckEditCardSelectViewModel : DeckEditCardSelectViewModelBase
	{
		private DeckView.DeckData MainDeckData { get; }

		public SupportDeckData SupportDeckData { get; }

		public MasterEvent MasterEvent { get; }

		public SupportDeckEditCardSelectViewModel(MasterEvent masterEvent, CardDeckCutOutViewDataBase data, SupportDeckData supportDeckData, DeckView.DeckData mainDeckData)
		{
			MasterEvent = masterEvent;
			Data = data;
			SupportDeckData = supportDeckData;
			MemberDataArray = supportDeckData.MemberDatas;
			
			
			
			MainDeckData = mainDeckData;
		}

		public override global::Sekai.UI.CardListCell.ViewData.EditType GetEditType(int cardId)
		{
			if (MainDeckData.LeaderCardId == cardId)
			{
				return global::Sekai.UI.CardListCell.ViewData.EditType.SettingMainLeader;
			}
			if (MainDeckData.SubLeaderCardId == cardId)
			{
				return global::Sekai.UI.CardListCell.ViewData.EditType.SettingMainSubLeader;
			}
			if (MainDeckData.ContainsCardExcept6thMember(cardId))
			{
				return global::Sekai.UI.CardListCell.ViewData.EditType.SettingMainDeck;
			}
			return SupportDeckData.ContainsCard(cardId) ? global::Sekai.UI.CardListCell.ViewData.EditType.NoLeaderMember : global::Sekai.UI.CardListCell.ViewData.EditType.Nothing;
		}
	}
}
