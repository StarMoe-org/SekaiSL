using System;
using System.Collections.Generic;
using System.Linq;
using CP;
using CP.Extensions;
using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MasterCard : global::MessagePack.IMessagePackSerializationCallbackReceiver
	{
		public const int InvalidCardId = -1;

		public const string CARD_ATTR_1 = "cute";

		public const string CARD_ATTR_2 = "cool";

		public const string CARD_ATTR_3 = "pure";

		public const string CARD_ATTR_4 = "happy";

		public const string CARD_ATTR_5 = "mysterious";

		[global::MessagePack.KeyAttribute("id")]
		public int id;

		[global::MessagePack.KeyAttribute("seq")]
		public int seq;

		[global::MessagePack.KeyAttribute("characterId")]
		public int characterId;

		[global::MessagePack.KeyAttribute("cardRarityType")]
		public string cardRarityType;

		[global::MessagePack.KeyAttribute("maxPower")]
		public int maxPower;

		[global::MessagePack.KeyAttribute("specialTrainingPower1BonusFixed")]
		public int specialTrainingPower1BonusFixed;

		[global::MessagePack.KeyAttribute("specialTrainingPower2BonusFixed")]
		public int specialTrainingPower2BonusFixed;

		[global::MessagePack.KeyAttribute("specialTrainingPower3BonusFixed")]
		public int specialTrainingPower3BonusFixed;

		[global::MessagePack.KeyAttribute("attr")]
		public string attr;

		[global::MessagePack.KeyAttribute("supportUnit")]
		public string supportUnit;

		[global::MessagePack.KeyAttribute("skillId")]
		public int skillId;

		[global::MessagePack.KeyAttribute("cardSkillName")]
		public string cardSkillName;

		[global::MessagePack.KeyAttribute("specialTrainingSkillId")]
		public int? specialTrainingSkillId;

		[global::MessagePack.KeyAttribute("specialTrainingSkillName")]
		public string specialTrainingSkillName;

		[global::MessagePack.KeyAttribute("prefix")]
		public string prefix;

		[global::MessagePack.KeyAttribute("assetbundleName")]
		public string assetbundleName;

		[global::MessagePack.KeyAttribute("gachaPhrase")]
		public string gachaPhrase;

		[global::MessagePack.KeyAttribute("flavorText")]
		public string flavorText;

		[global::MessagePack.KeyAttribute("releaseAt")]
		public long releaseAt;

		[global::MessagePack.KeyAttribute("cardParameters")]
		public MasterCardParameter[] cardParameters;

		[global::MessagePack.KeyAttribute("specialTrainingCosts")]
		public MasterSpecialTrainingCost[] specialTrainingCosts;

		[global::MessagePack.KeyAttribute("masterLessonAchieveResources")]
		public MasterMasterLessonAchieveResource[] masterLessonAchieveResources;

		[global::MessagePack.KeyAttribute("masterCardExchangeResources")]
		public MasterCardExchangeResource[] masterCardExchangeResources;

		[global::MessagePack.KeyAttribute("archivePublishedAt")]
		public long archivePublishedAt;

		[global::MessagePack.KeyAttribute("archiveDisplayType")]
		public string archiveDisplayType;

		[global::MessagePack.KeyAttribute("cardSupplyId")]
		public int cardSupplyId;

		[global::MessagePack.KeyAttribute("specialTrainingRewardResourceBoxId")]
		public int specialTrainingRewardResourceBoxId;

		[global::MessagePack.KeyAttribute("initialSpecialTrainingStatus")]
		public string initialSpecialTrainingStatus;

		[global::MessagePack.IgnoreMemberAttribute]
		private global::System.Collections.Generic.Dictionary<global::Sekai.CardParameterType, global::Sekai.MasterCardParameter[]> masterCardParametersMap;

		[global::MessagePack.IgnoreMemberAttribute]
		public ArchiveDisplayType ArchiveDisplayType
		{
			get
			{
				if (string.IsNullOrEmpty(archiveDisplayType))
				{
					return ArchiveDisplayType.normal;
				}
				return global::CP.TextUtility.StringToEnum(archiveDisplayType, ArchiveDisplayType.normal);
			}
		}

		[global::MessagePack.IgnoreMemberAttribute]
		public bool IsOnlyAfterTraining => initialSpecialTrainingStatus == "done";

		[global::MessagePack.IgnoreMemberAttribute]
		public UnitType SupportUnitType { get; private set; }

		[global::MessagePack.IgnoreMemberAttribute]
		public bool HasSpecialTrainingSkill => ((int?)specialTrainingSkillId).HasValue;

		[global::MessagePack.IgnoreMemberAttribute]
		public CardRarityType RarityType { get; private set; }

		[global::MessagePack.IgnoreMemberAttribute]
		public CardRarityFilterType RarityFilterType { get; private set; }

		[global::MessagePack.IgnoreMemberAttribute]
		public CardAttributeType AttributeType { get; private set; }

		[global::MessagePack.IgnoreMemberAttribute]
		public global::System.Collections.Generic.IReadOnlyDictionary<global::Sekai.CardParameterType, global::Sekai.MasterCardParameter[]> MasterCardParametersMap => masterCardParametersMap;

		[global::MessagePack.IgnoreMemberAttribute]
		public global::System.DateTime ReleaseAtTime => TimeUtility.TimestampToDateTime(releaseAt);

		void global::MessagePack.IMessagePackSerializationCallbackReceiver.OnBeforeSerialize()
		{
		}

		void global::MessagePack.IMessagePackSerializationCallbackReceiver.OnAfterDeserialize()
		{
			global::CP.TextUtility.Intern(ref this.cardRarityType);
			global::CP.TextUtility.Intern(ref supportUnit);
			global::CP.TextUtility.Intern(ref attr);
			RarityType = this.cardRarityType.TryGetEnum<CardRarityType>();
			SupportUnitType = supportUnit.TryGetEnum<UnitType>();
			CardAttributeType cardAttributeType = attr.TryGetEnum<CardAttributeType>();
			CardRarityType cardRarityType = RarityType;
			AttributeType = cardAttributeType;
			if ((uint)(cardRarityType + -1) <= 4u)
			{
				switch (cardRarityType + -1)
				{
				case CardRarityType.rarity_4:
					RarityFilterType = CardRarityFilterType.Anniversary;
					break;
				case CardRarityType.rarity_3:
					RarityFilterType = CardRarityFilterType.Rarity4;
					break;
				case CardRarityType.rarity_2:
					RarityFilterType = CardRarityFilterType.Rarity3;
					break;
				case CardRarityType.rarity_1:
					RarityFilterType = CardRarityFilterType.Rarity2;
					break;
				default:
					RarityFilterType = CardRarityFilterType.Rarity1;
					break;
				}
			}
			else
			{
				global::CP.LogUtility.LogError($"Undefined RarityType: {cardRarityType}");
			}
			global::System.Collections.Generic.Dictionary<global::Sekai.CardParameterType, global::Sekai.MasterCardParameter[]> dictionary = new global::System.Collections.Generic.Dictionary<global::Sekai.CardParameterType, global::Sekai.MasterCardParameter[]>(3);
			dictionary[CardParameterType.param1] = null;
			dictionary[CardParameterType.param2] = null;
			dictionary[CardParameterType.param3] = null;
			masterCardParametersMap = dictionary;
			global::System.Collections.Generic.List<global::Sekai.MasterCardParameter> list = new global::System.Collections.Generic.List<global::Sekai.MasterCardParameter>(30);
			global::System.Collections.Generic.List<global::Sekai.MasterCardParameter> list2 = new global::System.Collections.Generic.List<global::Sekai.MasterCardParameter>(30);
			global::System.Collections.Generic.List<global::Sekai.MasterCardParameter> list3 = new global::System.Collections.Generic.List<global::Sekai.MasterCardParameter>(30);
			MasterCardParameter[] array = cardParameters;
			if (array.Length >= 1)
			{
				long num = 0L;
				int num2 = 0;
				while (true)
				{
					MasterCardParameter masterCardParameter = array[(nint)num];
					if (masterCardParameter.CardParameterType != CardParameterType.param1)
					{
						if (masterCardParameter.CardParameterType == CardParameterType.param2)
						{
							list2.Add(masterCardParameter);
						}
						else if (masterCardParameter.CardParameterType == CardParameterType.param3)
						{
							list3.Add(masterCardParameter);
						}
					}
					else
					{
						list.Add(masterCardParameter);
					}
					if (num2 + 1 >= array.Length)
					{
						break;
					}
					num = (uint)(num2 + 1);
					num2++;
				}
			}
			masterCardParametersMap[CardParameterType.param1] = list.OrderBy((MasterCardParameter param) => param.cardLevel).ToArray();
			masterCardParametersMap[CardParameterType.param2] = list2.OrderBy((MasterCardParameter param) => param.cardLevel).ToArray();
			masterCardParametersMap[CardParameterType.param3] = list3.OrderBy((MasterCardParameter param) => param.cardLevel).ToArray();
		}
	}
}
