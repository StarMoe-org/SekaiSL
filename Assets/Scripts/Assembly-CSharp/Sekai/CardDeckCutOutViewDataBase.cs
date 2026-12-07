using CP;



namespace Sekai
{
	public class CardDeckCutOutViewDataBase : CardViewDataBase
	{
		public int DeckIndex { get; set; }

		public int MemberIndex { get; set; }

		public bool IsSelected { get; set; }

		public bool IsNot6thMember => MemberIndex < 5;

		protected internal CardDeckCutOutViewDataBase()
		{
		}

		public CardDeckCutOutViewDataBase(int cardId, int deckIndex, int memberIndex)
			: base(global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.GetCard(cardId))
		{
			DeckIndex = deckIndex;
			MemberIndex = memberIndex;
		}

		public CardDeckCutOutViewDataBase(UserCard userCard, bool isSpecialTraining)
			: base(userCard)
		{
			DeckIndex = 0;
			MemberIndex = 0;
			IsIllustNormal = !isSpecialTraining;
		}

		public CardDeckCutOutViewDataBase(UserCard userCard, int deckIndex, int memberIndex, MasterCard[] deckInfo = null, CardUtility.MultiUnitBonusEvaluation multiUnitEval = CardUtility.MultiUnitBonusEvaluation.ByDeck)
			: base(userCard, deckInfo, multiUnitEval)
		{
			DeckIndex = deckIndex;
			MemberIndex = memberIndex;
		}

		public CardDeckCutOutViewDataBase(AnotherUserCard userCard, int deckIndex, int memberIndex, MasterCard[] deckInfo = null)
			: base(new UserCard(userCard), deckInfo)
		{
			DeckIndex = deckIndex;
			MemberIndex = memberIndex;
		}

		

		

		public static CardDeckCutOutViewDataBase CreateEmptyCardData(int deckIndex, int memberIndex)
		{
			CardDeckCutOutViewDataBase cardDeckCutOutViewDataBase = new CardDeckCutOutViewDataBase();
			cardDeckCutOutViewDataBase.CardId = 0;
			cardDeckCutOutViewDataBase.DeckIndex = deckIndex;
			cardDeckCutOutViewDataBase.MemberIndex = memberIndex;
			cardDeckCutOutViewDataBase.TotalPower = 0;
			cardDeckCutOutViewDataBase.TotalPowerIncludeBuff = 0;
			cardDeckCutOutViewDataBase.AreaItemPower = 0;
			return cardDeckCutOutViewDataBase;
		}

		public CardDeckCutOutViewDataBase(CardDeckCutOutViewDataBase data)
			: base(data)
		{
			int num = data.DeckIndex;
			int num2 = data.MemberIndex;
			DeckIndex = num;
			MemberIndex = num2;
		}

		public void DisposeAssetBundle()
		{
			if (MasterCard != null)
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.Dispose(AssetBundleNames.GetMemberCutOutName(MasterCard.assetbundleName));
			}
		}
	}
}
