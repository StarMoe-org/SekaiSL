using System;
using System.Collections.Generic;
using CP;
using Sekai.ApiData;




namespace Sekai
{
	public class CardViewDataBase
	{
		public enum CardUnitType
		{
			OriginalCharacter,
			SekaiVirtualSinger,
			OriginalVirtualSinger
		}

		private float _eventBonus;

		private float _eventBonusLimit;

		private float _eventBonusLimitLeader;

		private float _eventBonusLeader;

		private float _eventHonorBonus;

		public int CardId { get; set; }

		public UserCard UserCard { get; set; }

		public UserCharacter UserCharacter { get; set; }

		public MasterCard MasterCard { get; set; }

		public MasterSkill MasterSkill { get; set; }

		public MasterSkill SpecialTrainingMasterSkill { get; set; }

		public MasterGameCharacter MasterCharacter { get; set; }

		public MasterCardRarity MasterCardRarity { get; set; }

		public global::System.Collections.Generic.IEnumerable<global::Sekai.MasterAnother3dmvCutIn> MasterAnother3dmvCutIns { get; private set; }

		public bool IsCreatedCanvas { get; }

		public bool IsTraining { get; set; }

		public byte Attribute { get; set; }

		public int MasterLv { get; set; }

		public int Lv { get; set; }

		public int SkillLv { get; set; }

		public int TotalPower { get; set; }

		public int TotalPowerBuff { get; set; }

		public int TotalPowerIncludeBuff { get; set; }

		public int AreaItemPower { get; protected set; }

		public int CharacterRankBonusPower { get; private set; }

		public int GateBonusPower { get; private set; }

		public int FixtureBonusPower { get; private set; }

		public bool IsIllustNormal { get; set; }

		public bool IsCheck { get; set; }

		public bool AllowGrowthOnDetail { get; set; }

		public MasterCard[] DeckInfo { get; set; }

		public CardUtility.MultiUnitBonusEvaluation MultiUnitEval { get; set; }

		public float EventBonus { get; private set; }

		public decimal EventSupportBonus { get; private set; }

		public bool ExistsMasterCard => MasterCard != null;

		public bool IsShowDoubleSkill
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

		public MasterSkill CurrentMasterSkill => (!IsShowDoubleSkill) ? MasterSkill : SpecialTrainingMasterSkill;

		public bool IsOnlyAfterTraining => MasterCard.IsOnlyAfterTraining;

		public bool CanSwitchIllust
		{
			get
			{
				bool flag = IsTraining;
				if (flag)
				{
					flag = !MasterCard.IsOnlyAfterTraining;
				}
				return flag;
			}
		}

		public CardTrainingType CardTrainingType
		{
			get
			{
				if (!IsTraining)
				{
					if (MasterCard.IsOnlyAfterTraining)
					{
						return CardTrainingType.AfterTraining;
					}
					return CardTrainingType.Normal;
				}
				return CardTrainingType.AfterTraining;
			}
		}

		public bool ShouldShowAfterTrainingView
		{
			get
			{
				if (IsIllustNormal)
				{
					return MasterCard.IsOnlyAfterTraining;
				}
				return true;
			}
		}

		public string FileSuffixName
		{
			get
			{
				if (MasterCard.IsOnlyAfterTraining)
				{
					return "_after_training";
				}
				UserCard userCard = UserCard;
				if (userCard != null)
				{
					return (!(userCard.defaultImage == "special_training")) ? "_normal" : "_after_training";
				}
				return IsIllustNormal ? "_normal" : "_after_training";
			}
		}

		public CardViewDataBase()
		{
		}

		public CardViewDataBase(CardViewDataBase src)
		{
			CardId = src.CardId;
			UserCard = src.UserCard;
			UserCharacter = src.UserCharacter;
			MasterCard = src.MasterCard;
			MasterSkill = src.MasterSkill;
			SpecialTrainingMasterSkill = src.SpecialTrainingMasterSkill;
			MasterCharacter = src.MasterCharacter;
			MasterCardRarity = src.MasterCardRarity;
			MasterAnother3dmvCutIns = src.MasterAnother3dmvCutIns;
			IsTraining = src.IsTraining;
			Attribute = src.Attribute;
			int num = src.MasterLv;
			int num2 = src.Lv;
			int num3 = src.SkillLv;
			int num4 = src.TotalPower;
			MasterLv = num;
			Lv = num2;
			SkillLv = num3;
			TotalPower = num4;
			int num5 = src.TotalPowerBuff;
			int num6 = src.TotalPowerIncludeBuff;
			int num7 = src.AreaItemPower;
			int num8 = src.CharacterRankBonusPower;
			TotalPowerBuff = num5;
			TotalPowerIncludeBuff = num6;
			AreaItemPower = num7;
			CharacterRankBonusPower = num8;
			IsIllustNormal = src.IsIllustNormal;
			IsCheck = src.IsCheck;
			AllowGrowthOnDetail = src.AllowGrowthOnDetail;
			DeckInfo = src.DeckInfo;
			MultiUnitEval = src.MultiUnitEval;
			_eventHonorBonus = src._eventHonorBonus;
			float eventBonus = src._eventBonus;
			float eventBonusLimit = src._eventBonusLimit;
			float eventBonusLimitLeader = src._eventBonusLimitLeader;
			float eventBonusLeader = src._eventBonusLeader;
			_eventBonus = eventBonus;
			_eventBonusLimit = eventBonusLimit;
			_eventBonusLimitLeader = eventBonusLimitLeader;
			_eventBonusLeader = eventBonusLeader;
			IsCreatedCanvas = src.IsCreatedCanvas;
		}

		public CardViewDataBase(UserCard userCard, MasterCard[] deckInfo = null, CardUtility.MultiUnitBonusEvaluation multiUnitEval = CardUtility.MultiUnitBonusEvaluation.ByDeck)
		{
			CardViewDataBase cardViewDataBase = this;
			UserCard = userCard;
			if (UserCard != null)
			{
				CardId = userCard.cardId;
				DeckInfo = deckInfo;
				MultiUnitEval = multiUnitEval;
				SetupCardIdData();
				UserCharacter = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.GetCharacter(MasterCharacter.id);
				SetupUserCardData(updatedUserCard: false);
				AllowGrowthOnDetail = true;
				IsCreatedCanvas = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.UserMysekaiCanvases?.Any((global::Sekai.ApiData.UserMysekaiCanvas x) =>
				{
					UserCard userCard2 = userCard;
					if (x.cardId == userCard2.cardId)
					{
						CardViewDataBase cardViewDataBase2 = cardViewDataBase;
						return x.isSpecialTraining != cardViewDataBase2.IsIllustNormal;
					}
					return false;
				}) ?? false;
			}
			else
			{
				global::CP.LogUtility.LogError("Not found User Card");
			}
		}

		public void UpdateUserCard(UserCard userCard)
		{
			UserCard = userCard;
			if (UserCard != null)
			{
				CardId = userCard.cardId;
				SetupCardIdData();
				UserCharacter = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.GetCharacter(MasterCharacter.id);
				SetupUserCardData(updatedUserCard: false);
				AllowGrowthOnDetail = true;
			}
			else
			{
				global::CP.LogUtility.LogError("Not found User Card");
			}
		}

		public CardViewDataBase(UserCard userCard, bool isIllustNormal, MasterCard[] deckInfo = null, CardUtility.MultiUnitBonusEvaluation multiUnitEval = CardUtility.MultiUnitBonusEvaluation.ByDeck)
		{
			CardViewDataBase cardViewDataBase = this;
			UserCard = userCard;
			if (UserCard != null)
			{
				CardId = userCard.cardId;
				DeckInfo = deckInfo;
				MultiUnitEval = multiUnitEval;
				SetupCardIdData();
				UserCharacter = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.GetCharacter(MasterCharacter.id);
				SetupUserCardData(updatedUserCard: false);
				IsIllustNormal = isIllustNormal;
				AllowGrowthOnDetail = true;
				IsCreatedCanvas = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.UserMysekaiCanvases?.Any((global::Sekai.ApiData.UserMysekaiCanvas x) =>
				{
					UserCard userCard2 = userCard;
					if (x.cardId == userCard2.cardId)
					{
						CardViewDataBase cardViewDataBase2 = cardViewDataBase;
						return x.isSpecialTraining != cardViewDataBase2.IsIllustNormal;
					}
					return false;
				}) ?? false;
			}
			else
			{
				global::CP.LogUtility.LogError("Not found User Card");
			}
		}

		public CardViewDataBase(UserResource resource)
		{
			CardId = resource.resourceId;
			int resourceLevel = resource.resourceLevel;
			Lv = ((resourceLevel <= 1) ? 1 : resourceLevel);
			SetupCardIdData();
			SetupUserCardData(updatedUserCard: false);
			AllowGrowthOnDetail = false;
			IsCreatedCanvas = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.UserMysekaiCanvases?.Any((global::Sekai.ApiData.UserMysekaiCanvas x) => x.cardId == CardId && x.isSpecialTraining != IsIllustNormal) ?? false;
		}

		public CardViewDataBase(UserResource resource, bool isIllustNormal)
		{
			CardId = resource.resourceId;
			int resourceLevel = resource.resourceLevel;
			Lv = ((resourceLevel <= 1) ? 1 : resourceLevel);
			SetupCardIdData();
			SetupUserCardData(updatedUserCard: false);
			IsIllustNormal = isIllustNormal;
			AllowGrowthOnDetail = false;
			IsCreatedCanvas = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.UserMysekaiCanvases?.Any((global::Sekai.ApiData.UserMysekaiCanvas x) => x.cardId == CardId && x.isSpecialTraining != IsIllustNormal) ?? false;
		}

		

		public CardViewDataBase(int cardId)
		{
			CardId = cardId;
			SetupCardIdData();
			AllowGrowthOnDetail = false;
			IsCreatedCanvas = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.UserMysekaiCanvases?.Any((global::Sekai.ApiData.UserMysekaiCanvas x) => x.cardId == CardId && x.isSpecialTraining != IsIllustNormal) ?? false;
		}

		

		public bool ExistsCard()
		{
			return CardId != 0;
		}

		private void SetupCardIdData()
		{
			MasterCard = CardUtility.GetMasterCard(CardId);
			MasterCard masterCard = MasterCard;
			object[] array;
			string formatMessage;
			if (masterCard != null)
			{
				MasterCharacter = CharacterUtility.GetMasterGameCharacter(masterCard.characterId);
				if (MasterCharacter != null)
				{
					MasterCardRarity = CardUtility.GetRarityInfo(MasterCard);
					if (MasterCardRarity != null)
					{
						byte b = CardUtility.ConvertAttributeByte(MasterCard.attr);
						if (b != 0)
						{
							MasterSkill = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterSkill(MasterCard.skillId);
							if (MasterSkill != null)
							{
								if (MasterCard.HasSpecialTrainingSkill)
								{
									SpecialTrainingMasterSkill = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterSkill(MasterCard.specialTrainingSkillId.Value);
									if (SpecialTrainingMasterSkill == null)
									{
										array = new object[1];
										object obj = MasterCard.specialTrainingSkillId.Value;
										if (obj != null)
										{
											if (!(obj is object))
											{
												throw new global::System.ArrayTypeMismatchException();
											}
											array[0] = obj;
											formatMessage = "Not found SpecialTrainingMasterSkill. skillId.{0}";
										}
										else
										{
											array[0] = obj;
											formatMessage = "Not found SpecialTrainingMasterSkill. skillId.{0}";
										}
										goto IL_078a;
									}
								}
								Attribute = b;
								MasterAnother3dmvCutIns = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetAnother3DMVCutInsByCardId(CardId);
								SetupCardIdDataExtensions();
								return;
							}
							array = new object[1];
							object obj3 = MasterCard.skillId;
							if (obj3 != null)
							{
								if (!(obj3 is object))
								{
									throw new global::System.ArrayTypeMismatchException();
								}
								array[0] = obj3;
								formatMessage = "Not found MasterSkill. skillId.{0}";
							}
							else
							{
								array[0] = obj3;
								formatMessage = "Not found MasterSkill. skillId.{0}";
							}
						}
						else
						{
							array = new object[2];
							object obj5 = CardId;
							if (obj5 != null && !(obj5 is object))
							{
								throw new global::System.ArrayTypeMismatchException();
							}
							array[0] = obj5;
							string attr = MasterCard.attr;
							if (attr != null)
							{
								if (!(attr is object))
								{
									throw new global::System.ArrayTypeMismatchException();
								}
								array[1] = attr;
								formatMessage = "Unknown Master Card attr. cardId.{0},attr.{1}";
							}
							else
							{
								array[1] = attr;
								formatMessage = "Unknown Master Card attr. cardId.{0},attr.{1}";
							}
						}
					}
					else
					{
						array = new object[1];
						object obj7 = CardId;
						if (obj7 != null)
						{
							if (!(obj7 is object))
							{
								throw new global::System.ArrayTypeMismatchException();
							}
							array[0] = obj7;
							formatMessage = "Not found MasterCardRarity. cardId.{0}";
						}
						else
						{
							array[0] = obj7;
							formatMessage = "Not found MasterCardRarity. cardId.{0}";
						}
					}
				}
				else
				{
					array = new object[2];
					object obj9 = MasterCard.id;
					if (obj9 != null && !(obj9 is object))
					{
						throw new global::System.ArrayTypeMismatchException();
					}
					array[0] = obj9;
					object obj10 = MasterCard.characterId;
					if (obj10 != null)
					{
						if (!(obj10 is object))
						{
							throw new global::System.ArrayTypeMismatchException();
						}
						array[1] = obj10;
						formatMessage = "Not found Master Game Characeter. cardId.{0},characeterId.{1}";
					}
					else
					{
						array[1] = obj10;
						formatMessage = "Not found Master Game Characeter. cardId.{0},characeterId.{1}";
					}
				}
			}
			else
			{
				array = new object[1];
				object obj12 = CardId;
				if (obj12 != null)
				{
					if (!(obj12 is object))
					{
						throw new global::System.ArrayTypeMismatchException();
					}
					array[0] = obj12;
					formatMessage = "Not found Master Card. cardId.{0}";
				}
				else
				{
					array[0] = obj12;
					formatMessage = "Not found Master Card. cardId.{0}";
				}
			}
			IL_078a:
			global::CP.LogUtility.LogError(formatMessage, array);
		}

		protected virtual void SetupCardIdDataExtensions()
		{
		}

		public void SetupUserCardData(bool updatedUserCard = true)
		{
			UserCard userCard = UserCard;
			if (userCard != null)
			{
				if (updatedUserCard)
				{
					UserCard = global::System.Array.Find(global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.CardList.userCards, (UserCard t) => t.cardId == CardId);
					if (UserCard == null)
					{
						global::CP.LogUtility.LogError("Not found User Card");
						return;
					}
					UserCharacter = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.GetCharacter(MasterCharacter.id);
					if (UserCharacter == null)
					{
						global::CP.LogUtility.LogError("Not found User Character");
						return;
					}
					userCard = UserCard;
				}
				bool flag = userCard.specialTrainingStatus == "done";
				UserCard userCard2 = UserCard;
				IsTraining = flag;
				MasterLv = userCard2.masterRank;
				Lv = userCard2.level;
				SkillLv = userCard2.skillLevel;
				int totalPower = CardUtility.GetTotalPower(MasterCard, userCard2);
				MasterCard masterCard = MasterCard;
				UserCard userCard3 = UserCard;
				MasterCard[] deckInfo = DeckInfo;
				CardUtility.MultiUnitBonusEvaluation multiUnitEval = MultiUnitEval;
				TotalPower = totalPower;
				int areaItemPower = CardUtility.GetAreaItemPower(masterCard, userCard3, deckInfo, multiUnitEval);
				MasterCard masterCard2 = MasterCard;
				UserCard userCard4 = UserCard;
				AreaItemPower = areaItemPower;
				int characterRankBonusPower = CardUtility.GetCharacterRankBonusPower(masterCard2, userCard4);
				MasterCard masterCard3 = MasterCard;
				UserCard userCard5 = UserCard;
				CharacterRankBonusPower = characterRankBonusPower;
				int gateBonus = CardUtility.GetGateBonus(masterCard3, userCard5);
				MasterCard masterCard4 = MasterCard;
				UserCard userCard6 = UserCard;
				GateBonusPower = gateBonus;
				int fixtureBonus = CardUtility.GetFixtureBonus(masterCard4, userCard6);
				int num = AreaItemPower + fixtureBonus + CharacterRankBonusPower + GateBonusPower;
				int num2 = TotalPower;
				UserCard userCard7 = UserCard;
				FixtureBonusPower = fixtureBonus;
				TotalPowerBuff = num;
				TotalPowerIncludeBuff = num + num2;
				IsIllustNormal = userCard7.defaultImage == "original";
				MasterEvent currentOnlyComponentDisplayEventCache = EventUtility.GetCurrentOnlyComponentDisplayEventCache();
				if (currentOnlyComponentDisplayEventCache != null)
				{
					int id = currentOnlyComponentDisplayEventCache.id;
					UserCard card = UserCard;
					MasterCard masterCard5 = MasterCard;
					
					
					
					
					
					MasterCard masterCard6 = MasterCard;
					
					
					
					
					
					
					SetupUserCardDataExtensions(updatedUserCard);
				}
				else
				{
					SetupUserCardDataExtensions(updatedUserCard);
				}
			}
			else
			{
				bool flag6 = MasterCard?.IsOnlyAfterTraining ?? false;
				MasterCard masterCard7 = MasterCard;
				MasterLv = 0;
				IsTraining = flag6;
				SkillLv = 1;
				TotalPowerIncludeBuff = 0;
				AreaItemPower = 0;
				CharacterRankBonusPower = 0;
				GateBonusPower = 0;
				TotalPower = 0;
				TotalPowerBuff = 0;
				FixtureBonusPower = 0;
				bool flag7 = masterCard7 == null || !masterCard7.IsOnlyAfterTraining;
				_eventBonus = 0f;
				_eventBonusLimit = 0f;
				EventBonus = 0f;
				_eventHonorBonus = 0f;
				IsIllustNormal = flag7;
				SetupUserCardDataExtensions(updatedUserCard);
			}
		}

		public CardUnitType GetCardUnitType()
		{
			MasterGameCharacter masterGameCharacter = MasterCharacter;
			MasterCard masterCard = MasterCard;
			UnitType unitType = masterGameCharacter.UnitType;
			return (masterCard.SupportUnitType != UnitType.none) ? CardUnitType.SekaiVirtualSinger : ((CardUnitType)((((unitType == UnitType.piapro) ? 1 : 0) & 1) << 1));
		}

		public UnitType GetUnitType()
		{
			switch (GetCardUnitType())
			{
			default:
				throw new global::System.InvalidOperationException();
			case CardUnitType.OriginalVirtualSinger:
				return UnitType.piapro;
			case CardUnitType.OriginalCharacter:
			case CardUnitType.SekaiVirtualSinger:
				return MasterCard.SupportUnitType;
			}
		}

		public UnitType GetUnit()
		{
			CardUnitType cardUnitType = GetCardUnitType();
			switch (cardUnitType)
			{
			case CardUnitType.SekaiVirtualSinger:
				return MasterCard.SupportUnitType;
			default:
				global::CP.LogUtility.LogError($"想定外のCardUnitType: {cardUnitType}");
				return UnitType.none;
			case CardUnitType.OriginalVirtualSinger:
				return UnitType.piapro;
			case CardUnitType.OriginalCharacter:
				return MasterCharacter.UnitType;
			}
		}

		protected virtual void SetupUserCardDataExtensions(bool updatedUserCard = true)
		{
		}

		

		

		

		

		public void SetEventSupportBonus(int gameCharacterId)
		{
			
		}

		public void SetEventBonus(bool isLeaderCard, bool eventCardBonusLimit)
		{
			EventBonus = (eventCardBonusLimit ? ((!isLeaderCard) ? _eventBonusLimit : (_eventBonusLimitLeader + _eventHonorBonus)) : ((!isLeaderCard) ? _eventBonus : (_eventBonusLeader + _eventHonorBonus)));
		}
	}
}
