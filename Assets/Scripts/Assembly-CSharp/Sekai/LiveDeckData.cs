using System;
using System.Collections.Generic;
using System.Linq;
using CP;



namespace Sekai
{
	public class LiveDeckData
	{
		public class UserData
		{
			public int DeckId { get; set; }

			public string DeckName { get; set; }

			public int Leader { get; set; }

			public int SubLeader { get; set; }

			public int Member1 { get; set; }

			public int Member2 { get; set; }

			public int Member3 { get; set; }

			public int Member4 { get; set; }

			public int Member5 { get; set; }

			public int CharacterId { get; set; }

			public UserData(UserDeck userDeck)
			{
				DeckId = userDeck.deckId;
				DeckName = userDeck.name;
				int leader = userDeck.leader;
				int subLeader = userDeck.subLeader;
				int member = userDeck.member1;
				int member2 = userDeck.member2;
				Leader = leader;
				SubLeader = subLeader;
				Member1 = member;
				Member2 = member2;
				int member3 = userDeck.member3;
				int member4 = userDeck.member4;
				Member3 = member3;
				Member4 = member4;
				Member5 = userDeck.member5;
			}

			public UserData(UserChallengeLiveSoloDeck userChallengeLiveSoloDeck)
			{
				CharacterId = userChallengeLiveSoloDeck.characterId;
				Leader = (((int?)userChallengeLiveSoloDeck.leader).HasValue ? userChallengeLiveSoloDeck.leader.Value : 0);
				Member1 = (((int?)userChallengeLiveSoloDeck.leader).HasValue ? userChallengeLiveSoloDeck.leader.Value : 0);
				Member2 = (((int?)userChallengeLiveSoloDeck.support1).HasValue ? userChallengeLiveSoloDeck.support1.Value : 0);
				Member3 = (((int?)userChallengeLiveSoloDeck.support2).HasValue ? userChallengeLiveSoloDeck.support2.Value : 0);
				Member4 = (((int?)userChallengeLiveSoloDeck.support3).HasValue ? userChallengeLiveSoloDeck.support3.Value : 0);
				Member4 = (((int?)userChallengeLiveSoloDeck.support4).HasValue ? userChallengeLiveSoloDeck.support4.Value : 0);
			}
		}

		public UserData UserInfo { get; set; }

		public LiveDeckMember[] Members { get; }

		public LiveDeckMember[] FormationMembers { get; set; }

		public int TotalPowerIncludeBuff { get; set; }

		public LiveDeckData()
		{
			UserInfo = null;
		}

		public LiveDeckData(int deckId, bool is6MemberMv = false)
		{
			int totalPower2;
			try
			{
				UserInfo = new UserData(global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.DeckList.userDecks.FirstOrDefault((UserDeck x) => x.deckId == deckId));
				Members = new LiveDeckMember[5];
				global::System.Collections.Generic.List<int> list = new global::System.Collections.Generic.List<int>();
				UserData userData = UserInfo;
				if (list == null)
				{
					throw new global::System.NullReferenceException();
				}
				list.Add(userData.Member1);
				UserData userData2 = UserInfo;
				if (list == null)
				{
					throw new global::System.NullReferenceException();
				}
				list.Add(userData2.Member2);
				UserData userData3 = UserInfo;
				if (list == null)
				{
					throw new global::System.NullReferenceException();
				}
				list.Add(userData3.Member3);
				UserData userData4 = UserInfo;
				if (list == null)
				{
					throw new global::System.NullReferenceException();
				}
				list.Add(userData4.Member4);
				UserData userData5 = UserInfo;
				if (list == null)
				{
					throw new global::System.NullReferenceException();
				}
				list.Add(userData5.Member5);
				global::System.Collections.Generic.List<int> cardIds = list;
				if (is6MemberMv && deckId != 0)
				{
					UserMvDeckData userMvDeckData = UserMvDeckData.LoadFromStorage();
					if (userMvDeckData != null)
					{
						UserMvDeck userMvDeck = userMvDeckData.UserMvDecks.FirstOrDefault((UserMvDeck deck) => deck.DeckId == deckId);
						if (userMvDeck != null)
						{
							int member = userMvDeck.Member6;
							int? num = null;
							num = member;
							if (num.GetValueOrDefault() != 0 && !cardIds.Contains(num.GetValueOrDefault()))
							{
								Members = new LiveDeckMember[6];
								cardIds.Add(num.GetValueOrDefault());
							}
						}
					}
				}
				global::System.Collections.Generic.List<int> list2 = cardIds;
				int i = 0;
				int num2 = 0;
				global::System.Func<global::Sekai.UserCard, bool> func2 = default;
				while (num2 < list2.Count)
				{
					if (list2[num2] != 0)
					{
						UserCardList cardList = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.CardList;
						global::System.Func<global::Sekai.UserCard, bool> func = func2;
						UserCard[] userCards = cardList.userCards;
						if (func == null)
						{
							func = (func2 = (UserCard x) =>
							{
								global::System.Collections.Generic.List<int> list5 = cardIds;
								int index = i;
								return x.cardId == list5[index];
							});
						}
						UserCard userCard = userCards.FirstOrDefault(func);
						LiveDeckMember[] array = Members;
						int num3 = i;
						LiveDeckMember liveDeckMember = new LiveDeckMember(userCard);
						object obj = liveDeckMember;
						if (((!array.GetType().GetElementType().IsInstanceOfType(obj)) ? null : obj) == null)
						{
							throw new global::System.ArrayTypeMismatchException();
						}
						array[num3] = liveDeckMember;
						LiveDeckMember[] array2 = Members;
						int num4 = i;
						LiveDeckMember liveDeckMember2 = array2[num4];
						int totalPower = liveDeckMember2.TotalPower;
						liveDeckMember2.TotalPowerIncludeBuff = liveDeckMember2.AreaItemPower + totalPower;
						UserData userData6 = UserInfo;
						global::System.Collections.Generic.List<int> list3 = cardIds;
						liveDeckMember2.IsLeader = userData6.Leader == list3[num4];
						LiveDeckMember[] array3 = Members;
						int num5 = i;
						if ((uint)num5 >= (uint)array3.Length)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						UserData userData7 = UserInfo;
						global::System.Collections.Generic.List<int> list4 = cardIds;
						if (list4 == null)
						{
							throw new global::System.NullReferenceException();
						}
						int subLeader = userData7.SubLeader;
						array3[num5].IsSubLeader = subLeader == list4[num5];
					}
					int num6 = i;
					list2 = cardIds;
					i = num6 + 1;
					num2 = num6 + 1;
				}
				int totalPowerByDeckId = DeckUtility.GetTotalPowerByDeckId(deckId);
				TotalPowerDataModel totalPowerDataModel = EventUtility.CreateCurrentEventTotalPowerDataModel();
				totalPowerDataModel.UpdateTotalPower(totalPowerByDeckId);
				totalPower2 = totalPowerDataModel.TotalPower;
			}
			catch (global::System.Exception exception)
			{
				global::CP.LogUtility.LogException(exception);
				return;
			}
			TotalPowerIncludeBuff = totalPower2;
		}

		public LiveDeckData(int[] deckCardIds, CardUtility.MultiUnitBonusEvaluation multiUnitEval = CardUtility.MultiUnitBonusEvaluation.ByDeck)
		{
			int totalPower;
			try
			{
				int[] array = new int[deckCardIds.Length];
				int num = array.Length;
				if ((long)((ulong)(uint)num << 32) >= 1L)
				{
					int num2 = deckCardIds.Length;
					long num3 = 0L;
					while (true)
					{
						if ((uint)num3 >= (uint)num2)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						if ((uint)num3 >= (uint)num)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						array[(nint)num3] = deckCardIds[(nint)num3];
						if (num == num3 + 1L)
						{
							break;
						}
						num3++;
					}
				}
				UserInfo = new UserData(new UserDeck(global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.Information.userGamedata.userId, 0, "tmp", array));
				Members = new LiveDeckMember[array.Length];
				TotalPowerIncludeBuff = 0;
				MasterCard[] deckInfo = deckCardIds.Select((int cardId) => global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterCard(cardId)).ToArray();
				int num4 = array.Length;
				if (num4 >= 1)
				{
					long num5 = 0L;
					uint num6 = (uint)num4;
					while (true)
					{
						if (array[(nint)num5] != 0)
						{
							UserDataManager instance = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance;
							if ((uint)num5 >= (uint)array.Length)
							{
								throw new global::System.IndexOutOfRangeException();
							}
							if (instance is null)
							{
								throw new global::System.NullReferenceException();
							}
							UserCard card = instance.GetCard(array[(nint)num5]);
							LiveDeckMember[] array2 = Members;
							LiveDeckMember liveDeckMember = new LiveDeckMember(card, deckInfo, multiUnitEval);
							object obj = liveDeckMember;
							if (((!array2.GetType().GetElementType().IsInstanceOfType(obj)) ? null : obj) == null)
							{
								throw new global::System.ArrayTypeMismatchException();
							}
							array2[(nint)num5] = liveDeckMember;
							Members[(nint)num5].SetupUserCardData();
							LiveDeckMember liveDeckMember2 = Members[(nint)num5];
							liveDeckMember2.IsLeader = num5 == 0L;
							liveDeckMember2.IsSubLeader = num5 == 1L;
							int num7 = TotalPowerIncludeBuff;
							TotalPowerIncludeBuff = liveDeckMember2.TotalPowerIncludeBuff + num7;
							num6 = (uint)array.Length;
						}
						if (num5 + 1L >= (int)num6)
						{
							break;
						}
						num5++;
					}
				}
				int num8 = TotalPowerIncludeBuff;
				
				TotalPowerDataModel totalPowerDataModel = EventUtility.CreateCurrentEventTotalPowerDataModel();
				totalPowerDataModel.UpdateTotalPower(TotalPowerIncludeBuff);
				totalPower = totalPowerDataModel.TotalPower;
			}
			catch (global::System.Exception exception)
			{
				global::CP.LogUtility.LogException(exception);
				return;
			}
			TotalPowerIncludeBuff = totalPower;
		}

		

		public void AttachFormationInfo(int[] formationIndexes)
		{
			LiveDeckMember[] array = Members;
			int num = formationIndexes.Length;
			int num2 = array.Length;
			if (num == num2)
			{
				if (num2 >= 1)
				{
					int num3 = 0;
					long num4 = 0L;
					while (true)
					{
						if (num == num3)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						LiveDeckMember liveDeckMember = array[(nint)num4];
						if (liveDeckMember == null)
						{
							throw new global::System.NullReferenceException();
						}
						liveDeckMember.FormationIndex = formationIndexes[(nint)num4];
						if (num == num3 + 1)
						{
							break;
						}
						num4 = (uint)(num3 + 1);
						num3++;
					}
				}
			}
			else if (num2 >= 1)
			{
				long num5 = 0L;
				int num6 = 0;
				while (true)
				{
					array[(nint)num5].FormationIndex = num6;
					if (num2 == num6 + 1)
					{
						break;
					}
					num5 = (uint)(num6 + 1);
					num6++;
				}
			}
			FormationMembers = array.OrderBy((LiveDeckMember x) => x.FormationIndex).ToArray();
		}
	}
}
