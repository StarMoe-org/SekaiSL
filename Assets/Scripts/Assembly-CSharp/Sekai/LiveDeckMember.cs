namespace Sekai
{
	public class LiveDeckMember : CardViewDataBase
	{
		public bool IsLeader { get; set; }

		public bool IsSubLeader { get; set; }

		public int FormationIndex { get; set; }

		public bool UseDoubleSkill
		{
			get
			{
				if (MasterCard.HasSpecialTrainingSkill)
				{
					return !IsIllustNormal;
				}
				return false;
			}
		}

		public LiveDeckMember(UserCard userCard, MasterCard[] deckInfo = null, CardUtility.MultiUnitBonusEvaluation multiUnitEval = CardUtility.MultiUnitBonusEvaluation.ByDeck)
			: base(userCard, deckInfo, multiUnitEval)
		{
			TotalPowerIncludeBuff = TotalPower;
		}

		public LiveDeckMember(int cardId)
			: base(cardId)
		{
			TotalPowerIncludeBuff = TotalPower;
		}

		public string GetMemberCutOutAssetBundleName()
		{
			return AssetBundleNames.GetMemberCutOutName(MasterCard.assetbundleName);
		}
	}
}
