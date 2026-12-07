using System;
using System.Collections.Generic;
using System.Linq;
using Beebyte.Obfuscator;
using CP;
using Sekai.Extensions;
using UnityEngine;

namespace Sekai
{
	public class ChallengeLiveFinalConfirmDeckView : global::UnityEngine.MonoBehaviour
	{
		public struct DeckData
		{
			public int CharacterId;

			public int?[] CardIds;

			public DeckData(UserChallengeLiveSoloDeck deck)
			{
				CharacterId = deck.characterId;
				int?[] array = new int?[5];
				int num = array.Length;
				array[0] = deck.leader;
				if (num == 1)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				array[1] = deck.support1;
				array[2] = deck.support2;
				if (num == 3)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				array[3] = deck.support3;
				array[4] = deck.support4;
				CardIds = array;
			}

			public DeckData(int characterId, DeckView.DeckData deck)
			{
				CharacterId = characterId;
				CardIds = new int?[deck.MemberDatas.Length];
				int?[] cardIds = CardIds;
				if (cardIds.Length < 1)
				{
					return;
				}
				long num = 4L;
				int num2 = 4;
				while (true)
				{
					CardDeckCutOutViewDataBase cardDeckCutOutViewDataBase = deck.MemberDatas[(nint)(num + -4L)];
					int?[] cardIds2 = CardIds;
					int? num3;
					if (!cardDeckCutOutViewDataBase.ExistsCard())
					{
						num3 = null;
					}
					else
					{
						int cardId = deck.MemberDatas[(nint)(num + -4L)].CardId;
						num3 = null;
						num3 = cardId;
					}
					cardIds2[(nint)(num + -4L)] = num3;
					if (num2 + -3 >= cardIds.Length)
					{
						break;
					}
					num++;
					num2++;
				}
			}

			public DeckView.DeckData ToDeckViewData()
			{
				DeckView.DeckData deckData = new DeckView.DeckData();
				global::System.Collections.Generic.List<global::Sekai.CardDeckCutOutViewDataBase> list = new global::System.Collections.Generic.List<global::Sekai.CardDeckCutOutViewDataBase>();
				MasterCard[] deckInfo = (from cardId in CardIds
					where cardId.HasValue
					select global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterCard(((int?)cardId).Value)).ToArray();
				int?[] cardIds = CardIds;
				if (cardIds.Length >= 1)
				{
					long num = 0L;
					int num2 = 0;
					while (true)
					{
						int? num3 = cardIds[(nint)num];
						list.Add((!num3.HasValue) ? CardDeckCutOutViewDataBase.CreateEmptyCardData(0, num2) : new CardDeckCutOutViewDataBase(global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.GetCard(num3.Value), 0, num2, deckInfo, CardUtility.MultiUnitBonusEvaluation.ForceOff));
						if (num + 1L >= cardIds.Length)
						{
							break;
						}
						num++;
						num2++;
					}
					deckData.MemberDatas = list.ToArray();
					return deckData;
				}
				deckData.MemberDatas = list.ToArray();
				return deckData;
			}

			public UserChallengeLiveSoloDeck GetConvertedUserDeck()
			{
				UserChallengeLiveSoloDeck userChallengeLiveSoloDeck = new UserChallengeLiveSoloDeck();
				userChallengeLiveSoloDeck.characterId = CharacterId;
				userChallengeLiveSoloDeck.leader = CardIds[0];
				userChallengeLiveSoloDeck.support1 = CardIds[1];
				userChallengeLiveSoloDeck.support2 = CardIds[2];
				userChallengeLiveSoloDeck.support3 = CardIds[3];
				userChallengeLiveSoloDeck.support4 = CardIds[4];
				return userChallengeLiveSoloDeck;
			}

			public bool IsLeaderEdit()
			{
				return ((int?)CardIds[0]).HasValue;
			}

			public bool IsSameUserDeck(UserChallengeLiveSoloDeck userDeck)
			{
				if (userDeck != null)
				{
					UserChallengeLiveSoloDeck convertedUserDeck = GetConvertedUserDeck();
					if (convertedUserDeck != null)
					{
						if (convertedUserDeck.characterId != userDeck.characterId)
						{
							return false;
						}
						bool hasValue = ((int?)convertedUserDeck.leader).HasValue;
						int valueOrDefault = ((int?)convertedUserDeck.leader).GetValueOrDefault();
						bool hasValue2 = ((int?)userDeck.leader).HasValue;
						if (valueOrDefault != ((int?)userDeck.leader).GetValueOrDefault())
						{
							return false;
						}
						if (!(!hasValue ^ hasValue2))
						{
							return false;
						}
						bool hasValue3 = ((int?)convertedUserDeck.support1).HasValue;
						int valueOrDefault2 = ((int?)convertedUserDeck.support1).GetValueOrDefault();
						bool hasValue4 = ((int?)userDeck.support1).HasValue;
						if (valueOrDefault2 != ((int?)userDeck.support1).GetValueOrDefault())
						{
							return false;
						}
						if (!(!hasValue3 ^ hasValue4))
						{
							return false;
						}
						bool hasValue5 = ((int?)convertedUserDeck.support2).HasValue;
						int valueOrDefault3 = ((int?)convertedUserDeck.support2).GetValueOrDefault();
						bool hasValue6 = ((int?)userDeck.support2).HasValue;
						if (valueOrDefault3 != ((int?)userDeck.support2).GetValueOrDefault())
						{
							return false;
						}
						if (!(!hasValue5 ^ hasValue6))
						{
							return false;
						}
						bool hasValue7 = ((int?)convertedUserDeck.support3).HasValue;
						int valueOrDefault4 = ((int?)convertedUserDeck.support3).GetValueOrDefault();
						bool hasValue8 = ((int?)userDeck.support3).HasValue;
						if (valueOrDefault4 != ((int?)userDeck.support3).GetValueOrDefault())
						{
							return false;
						}
						if (!(!hasValue7 ^ hasValue8))
						{
							return false;
						}
						bool hasValue9 = ((int?)convertedUserDeck.support4).HasValue;
						int valueOrDefault5 = ((int?)convertedUserDeck.support4).GetValueOrDefault();
						bool hasValue10 = ((int?)userDeck.support4).HasValue;
						return valueOrDefault5 == ((int?)userDeck.support4).GetValueOrDefault() && !hasValue9 != hasValue10;
					}
					global::CP.LogUtility.LogError("Failed Convert UserDeck");
					return false;
				}
				global::CP.LogUtility.LogError("Not Found userDeck");
				return false;
			}
		}

		[global::UnityEngine.SerializeField]
		private DeckCardView leaderCard;

		[global::UnityEngine.SerializeField]
		private ChallengeLiveDeckCardThumbnail[] subCards;

		[global::UnityEngine.SerializeField]
		private DeckTotalPowerView _totalPowerView;

		private UserChallengeLiveSoloDeck userChallengeLiveDeck;

		private DeckData deckData;

		private TotalPowerDataModel _totalPowerData;

		private TotalPowerDataModel _detailDialogTotalPowerData;

		public global::System.Action<global::Sekai.CardDeckCutOutViewDataBase> OnClickCard;

		public global::System.Action<global::Sekai.CardDeckCutOutViewDataBase> OnLongPressCard;

		public void Setup(DeckData deckData, TotalPowerDataModel totalPowerData)
		{
			this.deckData = deckData;
			try
			{
				_totalPowerData = totalPowerData;
				_detailDialogTotalPowerData = EventUtility.CreateCurrentEventTotalPowerDataModel(EventUtility.TotalPowerLimitApplyStartType.StandbyScreenDisplayStart);
				int totalPowerWithoutLimit;
				if (!global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.CardList.userCards.IsNullOrEmpty())
				{
					UserCard[] array = global::System.Array.FindAll(global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.CardList.userCards, (UserCard card) => global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterCard(card.cardId).characterId == deckData.CharacterId);
					if (!array.IsNullOrEmpty())
					{
						global::System.Collections.Generic.List<global::Sekai.CardDeckCutOutViewDataBase> list = new global::System.Collections.Generic.List<global::Sekai.CardDeckCutOutViewDataBase>();
						list.AddRange(array.Select((UserCard card) => new CardDeckCutOutViewDataBase(card, 0, 0)));
						int?[] cardIds;
						if (deckData.ToDeckViewData().IsEmptyDeck(5))
						{
							int[] array2 = (from x in list
								orderby x.TotalPowerIncludeBuff descending
								select x.CardId).Take(deckData.CardIds.Length).ToArray();
							cardIds = deckData.CardIds;
							for (long num = 0L; num < cardIds.Length; num++)
							{
								int? num2;
								if (num < array2.Length)
								{
									int value = array2[(nint)num];
									num2 = null;
									num2 = value;
									int num3 = cardIds.Length;
								}
								else
								{
									num2 = null;
								}
								cardIds[(nint)num] = num2;
								cardIds = deckData.CardIds;
							}
						}
						else
						{
							cardIds = deckData.CardIds;
						}
						if (((int?)cardIds[0]).HasValue)
						{
							int cardId = deckData.CardIds[0].Value;
							CardDeckCutOutViewDataBase cardDeckCutOutViewDataBase = list.Find((CardDeckCutOutViewDataBase x) => x.CardId == cardId);
							cardDeckCutOutViewDataBase.MemberIndex = 0;
							leaderCard.Setup(cardDeckCutOutViewDataBase, OnClickCard, OnLongPressCard);
						}
						else
						{
							CardDeckCutOutViewDataBase data = CardDeckCutOutViewDataBase.CreateEmptyCardData(0, 0);
							leaderCard.Setup(data, OnClickCard, OnLongPressCard);
						}
						leaderCard.VisibleLock = false;
						ChallengeLiveDeckCardThumbnail[] array3 = subCards;
						long num4 = 0L;
						int num5 = 0;
						while (num4 < array3.Length)
						{
							global::System.Collections.Generic.List<global::Sekai.MasterChallengeLiveDeck> masterChallengeLiveDecks = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterChallengeLiveDecks(deckData.CharacterId);
							if (global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterReleaseCondition(masterChallengeLiveDecks[num5].releaseConditionId).releaseConditionTypeLevel > global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.GetCharacter(deckData.CharacterId).characterRank)
							{
								CardDeckCutOutViewDataBase data2 = CardDeckCutOutViewDataBase.CreateEmptyCardData(0, num5 + 1);
								subCards[(nint)num4].Setup(data2, OnClickCard, OnLongPressCard);
								subCards[(nint)num4].VisibleLock = true;
								int?[] cardIds2 = deckData.CardIds;
								if ((uint)(num4 + 1L) >= (uint)cardIds2.Length)
								{
									throw new global::System.IndexOutOfRangeException();
								}
								cardIds2[num5 + 1] = null;
							}
							else
							{
								int?[] cardIds3 = deckData.CardIds;
								if ((uint)(num4 + 1L) >= (uint)cardIds3.Length)
								{
									throw new global::System.IndexOutOfRangeException();
								}
								if (((int?)cardIds3[num5 + 1]).HasValue)
								{
									int?[] cardIds4 = deckData.CardIds;
									if ((uint)(num4 + 1L) >= (uint)cardIds4.Length)
									{
										throw new global::System.IndexOutOfRangeException();
									}
									int cardId2 = cardIds4[num5 + 1].Value;
									CardDeckCutOutViewDataBase cardDeckCutOutViewDataBase2 = list.Find((CardDeckCutOutViewDataBase x) => x.CardId == cardId2);
									cardDeckCutOutViewDataBase2.MemberIndex = num5 + 1;
									subCards[(nint)num4].Setup(cardDeckCutOutViewDataBase2, OnClickCard, OnLongPressCard);
								}
								else
								{
									CardDeckCutOutViewDataBase data3 = CardDeckCutOutViewDataBase.CreateEmptyCardData(0, num5 + 1);
									subCards[(nint)num4].Setup(data3, OnClickCard, OnLongPressCard);
								}
								subCards[(nint)num4].VisibleLock = false;
							}
							array3 = subCards;
							num4++;
							num5++;
						}
						MasterCard[] array4 = (from num10 in deckData.CardIds
							where num10.HasValue
							select global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterCard(((int?)num10).Value)).ToArray();
						int num7;
						if (array4.Length >= 1)
						{
							long num6 = 0L;
							num7 = 0;
							while (true)
							{
								MasterCard masterCard = array4[(nint)num6];
								if (masterCard != null)
								{
									num7 = CardUtility.GetTotalPowerIncludeBuff(masterCard, global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.GetCard(masterCard.id), array4, CardUtility.MultiUnitBonusEvaluation.ForceOff) + num7;
								}
								if (num6 + 1L >= array4.Length)
								{
									break;
								}
								num6++;
							}
						}
						else
						{
							num7 = 0;
						}
						
						
					}
				}
				CardDeckCutOutViewDataBase data4 = CardDeckCutOutViewDataBase.CreateEmptyCardData(0, 0);
				leaderCard.Setup(data4, OnClickCard, OnLongPressCard);
				leaderCard.VisibleLock = false;
				ChallengeLiveDeckCardThumbnail[] array5 = subCards;
				long num8 = 0L;
				int num9 = 0;
				while (num8 < array5.Length)
				{
					CardDeckCutOutViewDataBase data5 = CardDeckCutOutViewDataBase.CreateEmptyCardData(0, num9 + 1);
					subCards[(nint)num8].Setup(data5, OnClickCard, OnLongPressCard);
					global::System.Collections.Generic.List<global::Sekai.MasterChallengeLiveDeck> masterChallengeLiveDecks2 = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterChallengeLiveDecks(deckData.CharacterId);
					int releaseConditionTypeLevel = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterReleaseCondition(masterChallengeLiveDecks2[num9].releaseConditionId).releaseConditionTypeLevel;
					int characterRank = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.GetCharacter(deckData.CharacterId).characterRank;
					ChallengeLiveDeckCardThumbnail[] array6 = subCards;
					if (releaseConditionTypeLevel > characterRank)
					{
						array6[(nint)num8].VisibleLock = true;
					}
					else
					{
						array6[(nint)num8].VisibleLock = false;
					}
					array5 = subCards;
					num8++;
					num9++;
				}
				totalPowerWithoutLimit = 0;
				
				TotalPowerDataModel totalPowerData2 = _totalPowerData;
				_totalPowerView.Setup(totalPowerData2.CreateTotalPowerViewData());
			}
			catch (global::System.Exception exception)
			{
				global::CP.LogUtility.LogException(exception);
			}
		}

		[global::Beebyte.Obfuscator.SkipAttribute]
		public void OnClickLockedCharacterThumbnail(int index)
		{
			global::System.Collections.Generic.List<global::Sekai.MasterChallengeLiveDeck> masterChallengeLiveDecks = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterChallengeLiveDecks(deckData.CharacterId);
			MasterReleaseCondition masterReleaseCondition = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterReleaseCondition(masterChallengeLiveDecks[index].releaseConditionId);
			ChallengeLiveDeckCardThumbnail[] array = subCards;
			int num = array.Length;
			array[index].ShowReleaseConditionsBalloon(masterReleaseCondition.sentence);
		}

		[global::Beebyte.Obfuscator.SkipAttribute]
		public void OnClickTotalPowerInfo()
		{
			try
			{
				DeckView.DeckData deckData = this.deckData.ToDeckViewData();
				int totalPower = deckData.GetTotalPower();
				int areaItemPower = deckData.GetAreaItemPower();
				int characterRankBonusPower = deckData.GetCharacterRankBonusPower();
				
				int gateBonusPower = deckData.GetGateBonusPower();
				int fixtureBonusPower = deckData.GetFixtureBonusPower();
				
				
				
			}
			catch (global::System.Exception exception)
			{
				global::CP.LogUtility.LogException(exception);
			}
		}
	}
}
