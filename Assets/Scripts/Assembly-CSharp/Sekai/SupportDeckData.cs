using System;
using System.Collections.Generic;
using System.Linq;
using CP;
using Sekai.ApiData;

namespace Sekai
{
	public class SupportDeckData
	{
		public const byte MEMBER_NUM = 25;

		public int DeckIndex { get; }

		public int CharacterID { get; set; }

		public int EventID { get; }

		public CardDeckCutOutViewDataBase[] MemberDatas { get; }

		public SupportDeckData(int deckIndex, int characterID, int eventId, global::Sekai.ApiData.UserWorldBloomSupportDeck userWorldBloomSupportDeck)
		{
			DeckIndex = deckIndex;
			CharacterID = characterID;
			EventID = eventId;
			MemberDatas = new CardDeckCutOutViewDataBase[25];
			CardDeckCutOutViewDataBase[] array3;
			if (userWorldBloomSupportDeck != null)
			{
				int[] array = userWorldBloomSupportDeck.CollectMemberCardIds();
				if (array.Length >= 1)
				{
					long num = 0L;
					int num2 = 0;
					while (true)
					{
						int num3 = array[(nint)num];
						CardDeckCutOutViewDataBase[] array2 = MemberDatas;
						CardDeckCutOutViewDataBase cardDeckCutOutViewDataBase;
						if (num3 != 0)
						{
							cardDeckCutOutViewDataBase = new CardDeckCutOutViewDataBase(num3, deckIndex, num2);
							if (array2 == null)
							{
								throw new global::System.NullReferenceException();
							}
						}
						else
						{
							cardDeckCutOutViewDataBase = CardDeckCutOutViewDataBase.CreateEmptyCardData(deckIndex, num2);
							if (array2 == null)
							{
								throw new global::System.NullReferenceException();
							}
						}
						if (cardDeckCutOutViewDataBase != null)
						{
							object obj = cardDeckCutOutViewDataBase;
							if (((!array2.GetType().GetElementType().IsInstanceOfType(obj)) ? null : obj) == null)
							{
								break;
							}
						}
						array2[(nint)num] = cardDeckCutOutViewDataBase;
						if (num + 1L >= array.Length)
						{
							array3 = MemberDatas;
							goto IL_0386;
						}
						num++;
						num2++;
					}
					throw new global::System.ArrayTypeMismatchException();
				}
				array3 = MemberDatas;
			}
			else
			{
				array3 = MemberDatas;
				long num4 = 0L;
				CardDeckCutOutViewDataBase cardDeckCutOutViewDataBase2;
				for (int num5 = 0; num4 < array3.Length; array3[(nint)num4] = cardDeckCutOutViewDataBase2, array3 = MemberDatas, num4++, num5++)
				{
					cardDeckCutOutViewDataBase2 = CardDeckCutOutViewDataBase.CreateEmptyCardData(deckIndex, num5);
					if (cardDeckCutOutViewDataBase2 == null)
					{
						continue;
					}
					object obj2 = cardDeckCutOutViewDataBase2;
					if (((!array3.GetType().GetElementType().IsInstanceOfType(obj2)) ? null : obj2) != null)
					{
						continue;
					}
					throw new global::System.ArrayTypeMismatchException();
				}
			}
			IL_0386:
			MasterCard[] deckInfo = array3.Select((CardDeckCutOutViewDataBase x) => x.MasterCard).ToArray();
			CardDeckCutOutViewDataBase[] array4 = MemberDatas;
			if (array4.Length < 1)
			{
				return;
			}
			long num6 = 0L;
			int num7 = 0;
			while (true)
			{
				array4[(nint)num6].DeckInfo = deckInfo;
				if (num7 + 1 >= array4.Length)
				{
					break;
				}
				num6 = (uint)(num7 + 1);
				num7++;
			}
			return;
		}

		public SupportDeckData(SupportDeckData data)
		{
			int num = data.DeckIndex;
			int num2 = data.CharacterID;
			DeckIndex = num;
			CharacterID = num2;
			EventID = data.EventID;
			MemberDatas = new CardDeckCutOutViewDataBase[25];
			CardDeckCutOutViewDataBase[] array = MemberDatas;
			long num3 = 4L;
			while (num3 + -4L < array.Length)
			{
				CardDeckCutOutViewDataBase cardDeckCutOutViewDataBase = new CardDeckCutOutViewDataBase(data.MemberDatas[(nint)(num3 + -4L)]);
				if (cardDeckCutOutViewDataBase != null)
				{
					object obj = cardDeckCutOutViewDataBase;
					if (((!array.GetType().GetElementType().IsInstanceOfType(obj)) ? null : obj) == null)
					{
						throw new global::System.ArrayTypeMismatchException();
					}
				}
				array[(nint)(num3 + -4L)] = cardDeckCutOutViewDataBase;
				array = MemberDatas;
				num3++;
			}
			MasterCard[] deckInfo = array.Select((CardDeckCutOutViewDataBase x) => x.MasterCard).ToArray();
			CardDeckCutOutViewDataBase[] array2 = MemberDatas;
			if (array2.Length < 1)
			{
				return;
			}
			long num4 = 0L;
			int num5 = 0;
			while (true)
			{
				array2[(nint)num4].DeckInfo = deckInfo;
				if (num5 + 1 >= array2.Length)
				{
					break;
				}
				num4 = (uint)(num5 + 1);
				num5++;
			}
		}

		public CardDeckCutOutViewDataBase GetMemberData(int index)
		{
			return MemberDatas[index];
		}

		public void SetMember(CardDeckCutOutViewDataBase cardDeckData)
		{
			CardDeckCutOutViewDataBase cardDeckCutOutViewDataBase = cardDeckData;
			CardDeckCutOutViewDataBase[] array = MemberDatas;
			if (array[cardDeckCutOutViewDataBase.MemberIndex].CardId == cardDeckCutOutViewDataBase.CardId)
			{
				return;
			}
			CardDeckCutOutViewDataBase cardDeckCutOutViewDataBase2 = array.FirstOrDefault((CardDeckCutOutViewDataBase x) =>
			{
				CardDeckCutOutViewDataBase cardDeckCutOutViewDataBase4 = cardDeckData;
				return x.CardId == cardDeckCutOutViewDataBase4.CardId;
			});
			if (cardDeckCutOutViewDataBase2 != null)
			{
				SwapMember(cardDeckCutOutViewDataBase2.MemberIndex, cardDeckData.MemberIndex);
				return;
			}
			CardDeckCutOutViewDataBase cardDeckCutOutViewDataBase3 = cardDeckData;
			CardDeckCutOutViewDataBase[] array2 = MemberDatas;
			if (array2 == null)
			{
				throw new global::System.NullReferenceException();
			}
			int memberIndex = cardDeckCutOutViewDataBase3.MemberIndex;
			object obj = cardDeckCutOutViewDataBase3;
			if (((!array2.GetType().GetElementType().IsInstanceOfType(obj)) ? null : obj) != null)
			{
				array2[memberIndex] = cardDeckCutOutViewDataBase3;
				return;
			}
			throw new global::System.ArrayTypeMismatchException();
		}

		public void SetMember(UserCard[] userCards)
		{
			CardDeckCutOutViewDataBase[] array = MemberDatas;
			int num = 4;
			long num2 = 4L;
			while (true)
			{
				int num3 = array.Length;
				if (num + -4 >= num3)
				{
					return;
				}
				int num4 = userCards.Length;
				if (num + -4 >= num4)
				{
					return;
				}
				if ((uint)(num + -4) >= (uint)num4)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				if ((uint)(num + -4) >= (uint)num3)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				CardDeckCutOutViewDataBase cardDeckCutOutViewDataBase = array[(nint)(num2 + -4L)];
				if (cardDeckCutOutViewDataBase == null)
				{
					break;
				}
				UserCard userCard = userCards[(nint)(num2 + -4L)];
				if (userCard != null)
				{
					cardDeckCutOutViewDataBase.UpdateUserCard(userCard);
				}
				else
				{
					ResetDeckData(cardDeckCutOutViewDataBase.MemberIndex);
				}
				array = MemberDatas;
				num++;
				num2++;
			}
			throw new global::System.NullReferenceException();
		}

		private void SwapMember(int sourceIndex, int targetIndex)
		{
			CardDeckCutOutViewDataBase[] array = MemberDatas;
			CardDeckCutOutViewDataBase cardDeckCutOutViewDataBase = array[targetIndex];
			CardDeckCutOutViewDataBase cardDeckCutOutViewDataBase2 = array[sourceIndex];
			if (cardDeckCutOutViewDataBase != null)
			{
				object obj = cardDeckCutOutViewDataBase;
				if (((!array.GetType().GetElementType().IsInstanceOfType(obj)) ? null : obj) == null)
				{
					throw new global::System.ArrayTypeMismatchException();
				}
			}
			array[sourceIndex] = cardDeckCutOutViewDataBase;
			if (cardDeckCutOutViewDataBase2 != null)
			{
				object obj2 = cardDeckCutOutViewDataBase2;
				if (((!array.GetType().GetElementType().IsInstanceOfType(obj2)) ? null : obj2) == null)
				{
					throw new global::System.ArrayTypeMismatchException();
				}
			}
			array[targetIndex] = cardDeckCutOutViewDataBase2;
			CardDeckCutOutViewDataBase[] array2 = MemberDatas;
			if ((uint)sourceIndex >= (uint)array2.Length)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			CardDeckCutOutViewDataBase cardDeckCutOutViewDataBase3 = array2[targetIndex];
			if (cardDeckCutOutViewDataBase3 == null)
			{
				throw new global::System.NullReferenceException();
			}
			CardDeckCutOutViewDataBase cardDeckCutOutViewDataBase4 = array2[sourceIndex];
			int memberIndex = cardDeckCutOutViewDataBase3.MemberIndex;
			int memberIndex2 = cardDeckCutOutViewDataBase4.MemberIndex;
			cardDeckCutOutViewDataBase4.MemberIndex = memberIndex;
			cardDeckCutOutViewDataBase3.MemberIndex = memberIndex2;
		}

		public void RemoveCardIfContains(int cardId)
		{
			if (ContainsCard(cardId))
			{
				RemoveCard(cardId);
			}
		}

		public void RemoveCard(int cardId)
		{
			CardDeckCutOutViewDataBase[] array = MemberDatas;
			int num = array.Length;
			if (num < 1)
			{
				return;
			}
			long num2 = 0L;
			int num3 = 0;
			while (array[(nint)num2].CardId != cardId)
			{
				if (num3 + 1 >= num)
				{
					return;
				}
				num2 = (uint)(num3 + 1);
				num3++;
			}
			ResetDeckData(num3);
		}

		public void ResetDeckData(int memberIndex)
		{
			CardDeckCutOutViewDataBase[] array = MemberDatas;
			CardDeckCutOutViewDataBase cardDeckCutOutViewDataBase = CardDeckCutOutViewDataBase.CreateEmptyCardData(DeckIndex, memberIndex);
			if (array == null)
			{
				throw new global::System.NullReferenceException();
			}
			if (cardDeckCutOutViewDataBase != null)
			{
				object obj = cardDeckCutOutViewDataBase;
				if (((!array.GetType().GetElementType().IsInstanceOfType(obj)) ? null : obj) == null)
				{
					throw new global::System.ArrayTypeMismatchException();
				}
				array[memberIndex] = cardDeckCutOutViewDataBase;
			}
			else
			{
				array[memberIndex] = cardDeckCutOutViewDataBase;
			}
		}

		public void ResetDeckDataAll()
		{
			CardDeckCutOutViewDataBase[] array = MemberDatas;
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				if (num >= array.Length)
				{
					return;
				}
				CardDeckCutOutViewDataBase cardDeckCutOutViewDataBase = CardDeckCutOutViewDataBase.CreateEmptyCardData(DeckIndex, num2);
				if (cardDeckCutOutViewDataBase != null)
				{
					object obj = cardDeckCutOutViewDataBase;
					if (((!array.GetType().GetElementType().IsInstanceOfType(obj)) ? null : obj) == null)
					{
						break;
					}
				}
				array[(nint)num] = cardDeckCutOutViewDataBase;
				array = MemberDatas;
				num++;
				num2++;
			}
			throw new global::System.ArrayTypeMismatchException();
		}

		public int GetExistCardCount()
		{
			return MemberDatas.Count((CardDeckCutOutViewDataBase x) => x.ExistsCard());
		}

		public bool IsEmptyDeck()
		{
			CardDeckCutOutViewDataBase[] array = MemberDatas;
			if (array.Length == 25)
			{
				return array.All((CardDeckCutOutViewDataBase x) => !x.ExistsCard());
			}
			object[] array2 = new object[2]
			{
				(byte)25,
				null
			};
			object obj = MemberDatas.Length;
			if (obj != null)
			{
				array2[1] = obj;
				global::CP.LogUtility.LogError("メンバー数が想定と違う。 想定.{0} 実際.{1}", array2);
				return false;
			}
			array2[1] = obj;
			global::CP.LogUtility.LogError("メンバー数が想定と違う。 想定.{0} 実際.{1}", array2);
			return false;
		}

		public (decimal, decimal) GetSupportDeckBonus()
		{
			decimal item;
			decimal item2;
			using (global::System.Collections.Generic.IEnumerator<global::Sekai.CardDeckCutOutViewDataBase> enumerator = MemberDatas.Where((CardDeckCutOutViewDataBase x) => x.ExistsCard()).GetEnumerator())
			{
				item = 0m;
				item2 = 0m;
				item2 = 0m;
				item = 0m;
				while (enumerator.MoveNext())
				{
					
					
					
				}
			}
			(decimal, decimal) tuple2 = default;
			return (item, item2);
		}

		public bool ContainsCard(int cardId)
		{
			return MemberDatas.Any((CardDeckCutOutViewDataBase x) => x.CardId == cardId);
		}

		public bool IsSameUserWorldBloomSupportDeck(global::Sekai.ApiData.UserWorldBloomSupportDeck source)
		{
			if (source != null)
			{
				global::Sekai.ApiData.UserWorldBloomSupportDeck convertedUserWorldBloomSupportDeck = GetConvertedUserWorldBloomSupportDeck();
				if (convertedUserWorldBloomSupportDeck != null)
				{
					if (convertedUserWorldBloomSupportDeck.gameCharacterId == source.gameCharacterId && convertedUserWorldBloomSupportDeck.eventId == source.eventId && convertedUserWorldBloomSupportDeck.member1 == source.member1 && convertedUserWorldBloomSupportDeck.member2 == source.member2 && convertedUserWorldBloomSupportDeck.member3 == source.member3 && convertedUserWorldBloomSupportDeck.member4 == source.member4 && convertedUserWorldBloomSupportDeck.member5 == source.member5 && convertedUserWorldBloomSupportDeck.member6 == source.member6 && convertedUserWorldBloomSupportDeck.member7 == source.member7 && convertedUserWorldBloomSupportDeck.member8 == source.member8 && convertedUserWorldBloomSupportDeck.member9 == source.member9 && convertedUserWorldBloomSupportDeck.member10 == source.member10 && convertedUserWorldBloomSupportDeck.member11 == source.member11 && convertedUserWorldBloomSupportDeck.member12 == source.member12 && convertedUserWorldBloomSupportDeck.member13 == source.member13 && convertedUserWorldBloomSupportDeck.member14 == source.member14 && convertedUserWorldBloomSupportDeck.member15 == source.member15 && convertedUserWorldBloomSupportDeck.member16 == source.member16 && convertedUserWorldBloomSupportDeck.member17 == source.member17 && convertedUserWorldBloomSupportDeck.member18 == source.member18 && convertedUserWorldBloomSupportDeck.member19 == source.member19 && convertedUserWorldBloomSupportDeck.member20 == source.member20 && convertedUserWorldBloomSupportDeck.member21 == source.member21 && convertedUserWorldBloomSupportDeck.member22 == source.member22 && convertedUserWorldBloomSupportDeck.member23 == source.member23 && convertedUserWorldBloomSupportDeck.member24 == source.member24)
					{
						return convertedUserWorldBloomSupportDeck.member25 == source.member25;
					}
				}
				else
				{
					global::CP.LogUtility.LogError("Failed Convert UserWorldBloomSupportDeck");
				}
			}
			else
			{
				global::CP.LogUtility.LogError("Not Found userWorldBloomSupportDeck");
			}
			return false;
		}

		public global::Sekai.ApiData.UserWorldBloomSupportDeck GetConvertedUserWorldBloomSupportDeck()
		{
			CardDeckCutOutViewDataBase[] array = MemberDatas;
			global::Sekai.ApiData.UserWorldBloomSupportDeck userWorldBloomSupportDeck;
			if (array != null)
			{
				if (array.Length != 25)
				{
					userWorldBloomSupportDeck = null;
				}
				else
				{
					userWorldBloomSupportDeck = new global::Sekai.ApiData.UserWorldBloomSupportDeck();
					int gameCharacterId = CharacterID;
					int eventId = EventID;
					userWorldBloomSupportDeck.gameCharacterId = gameCharacterId;
					userWorldBloomSupportDeck.eventId = eventId;
					CardDeckCutOutViewDataBase[] array2 = MemberDatas;
					userWorldBloomSupportDeck.member1 = array2[0].CardId;
					userWorldBloomSupportDeck.member2 = array2[1].CardId;
					userWorldBloomSupportDeck.member3 = array2[2].CardId;
					userWorldBloomSupportDeck.member4 = array2[3].CardId;
					userWorldBloomSupportDeck.member5 = array2[4].CardId;
					userWorldBloomSupportDeck.member6 = array2[5].CardId;
					userWorldBloomSupportDeck.member7 = array2[6].CardId;
					userWorldBloomSupportDeck.member8 = array2[7].CardId;
					userWorldBloomSupportDeck.member9 = array2[8].CardId;
					userWorldBloomSupportDeck.member10 = array2[9].CardId;
					userWorldBloomSupportDeck.member11 = array2[10].CardId;
					userWorldBloomSupportDeck.member12 = array2[11].CardId;
					userWorldBloomSupportDeck.member13 = array2[12].CardId;
					userWorldBloomSupportDeck.member14 = array2[13].CardId;
					userWorldBloomSupportDeck.member15 = array2[14].CardId;
					userWorldBloomSupportDeck.member16 = array2[15].CardId;
					userWorldBloomSupportDeck.member17 = array2[16].CardId;
					userWorldBloomSupportDeck.member18 = array2[17].CardId;
					userWorldBloomSupportDeck.member19 = array2[18].CardId;
					userWorldBloomSupportDeck.member20 = array2[19].CardId;
					userWorldBloomSupportDeck.member21 = array2[20].CardId;
					userWorldBloomSupportDeck.member22 = array2[21].CardId;
					userWorldBloomSupportDeck.member23 = array2[22].CardId;
					userWorldBloomSupportDeck.member24 = array2[23].CardId;
					userWorldBloomSupportDeck.member25 = array2[24].CardId;
				}
			}
			else
			{
				userWorldBloomSupportDeck = null;
			}
			return userWorldBloomSupportDeck;
		}

		public void UpdateMembers()
		{
			CardDeckCutOutViewDataBase[] array = MemberDatas;
			if (array.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				array[(nint)num].SetupUserCardData();
				if (num2 + 1 >= array.Length)
				{
					break;
				}
				num = (uint)(num2 + 1);
				num2++;
			}
		}
	}
}
