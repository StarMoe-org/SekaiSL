using CP;

namespace Sekai.Core.Live
{
	public class SkillEnhance
	{
		public float FixedValue { get; private set; }

		public float FactorValue { get; private set; }

		public SkillEnhance(global::Sekai.MasterSkillEnhance masterSkillEnhance, int cardId, global::Sekai.LiveDeckData deck)
		{
			if (masterSkillEnhance != null && masterSkillEnhance.SkillEnhanceType == global::Sekai.SkillEnhanceType.sub_unit_score_up)
			{
				SetupSubUnitScoreUp(masterSkillEnhance, cardId, deck);
			}
		}

		private void SetupSubUnitScoreUp(global::Sekai.MasterSkillEnhance masterSkillEnhance, int cardId, global::Sekai.LiveDeckData deck)
		{
			global::Sekai.MasterCard masterCard = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterCard(cardId);
			global::Sekai.LiveDeckMember[] members = deck.Members;
			int num3;
			if (members.Length >= 1)
			{
				long num = 0L;
				int num2 = 0;
				num3 = 0;
				while (true)
				{
					global::Sekai.LiveDeckMember liveDeckMember = members[(nint)num];
					if (liveDeckMember.CardId != masterCard.id)
					{
						global::Sekai.MasterGameCharacter masterCharacter = liveDeckMember.MasterCharacter;
						global::Sekai.MasterSkillEnhanceCondition skillEnhanceCondition = masterSkillEnhance.skillEnhanceCondition;
						if (masterCharacter.UnitType != skillEnhanceCondition.UnitType)
						{
							global::Sekai.MasterCard masterCard2 = liveDeckMember.MasterCard;
							global::Sekai.MasterSkillEnhanceCondition skillEnhanceCondition2 = masterSkillEnhance.skillEnhanceCondition;
							if (masterCard2.SupportUnitType != skillEnhanceCondition2.UnitType)
							{
								goto IL_0171;
							}
						}
						num3++;
					}
					IL_0171:
					if (num2 + 1 >= members.Length)
					{
						break;
					}
					num = (uint)(num2 + 1);
					num2++;
				}
			}
			else
			{
				num3 = 0;
			}
			switch (masterSkillEnhance.ActivateEffectValueType)
			{
			case global::Sekai.ActivateEffectValueType.@fixed:
				FixedValue = masterSkillEnhance.activateEffectValue * ((num3 > 3) ? (num3 + 1) : num3);
				break;
			case global::Sekai.ActivateEffectValueType.rate:
				FactorValue = (float)masterSkillEnhance.activateEffectValue * 0.01f * (float)((num3 > 3) ? (num3 + 1) : num3);
				break;
			}
		}

		public static int GetMaxEnhanceValue(global::Sekai.MasterSkillEnhance masterSkillEnhance)
		{
			if (masterSkillEnhance == null)
			{
				return 0;
			}
			if (masterSkillEnhance.SkillEnhanceType == global::Sekai.SkillEnhanceType.sub_unit_score_up)
			{
				return masterSkillEnhance.activateEffectValue * 5;
			}
			return 0;
		}
	}
}
