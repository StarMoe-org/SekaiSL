namespace Sekai
{
	public abstract class DataShipBase
	{
		public CardDeckCutOutViewDataBase CardViewData { get; }

		public int BeforeTotalParam { get; protected set; }

		public int AfterTotalParam { get; }

		public int CardId => CardViewData.CardId;

		public MasterCard MasterCard => CardViewData.MasterCard;

		public MasterGameCharacter MasterCharacter => CardViewData.MasterCharacter;

		public UserCard UserCard => CardViewData.UserCard;

		protected DataShipBase(int cardId)
		{
			CardViewData = new CardDeckCutOutViewDataBase(cardId, 0, 0);
			CardDeckCutOutViewDataBase cardDeckCutOutViewDataBase = CardViewData;
			AfterTotalParam = CardUtility.GetTotalPower(cardDeckCutOutViewDataBase.MasterCard, cardDeckCutOutViewDataBase.UserCard);
		}
	}
}
