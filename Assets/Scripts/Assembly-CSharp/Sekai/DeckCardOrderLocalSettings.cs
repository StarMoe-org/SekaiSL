using System;
using System.Collections.Generic;
using System.Linq;
using Beebyte.Obfuscator;
using CP;
using MessagePack;

namespace Sekai
{
	[global::Beebyte.Obfuscator.SkipAttribute]
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class DeckCardOrderLocalSettings
	{
		private static DeckCardOrderLocalSettings cache;

		private const int SET_ORDER_ROTATION_THRESHOLD = 1000000;

		private const int NON_BONUS_SET_ORDER_OFFSET = 2;

		[global::MessagePack.KeyAttribute("DeckCardOrders")]
		public global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<int>> DeckCardOrders { get; set; }

		[global::MessagePack.KeyAttribute("LastEditedDeckId")]
		public int LastEditedDeckId { get; set; }

		[global::MessagePack.KeyAttribute("EnhancedDeckCardOrders")]
		public global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.DeckCardOrderEntry>> EnhancedDeckCardOrders { get; set; }

		public DeckCardOrderLocalSettings()
		{
			DeckCardOrders = new global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<int>>();
			EnhancedDeckCardOrders = new global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.DeckCardOrderEntry>>();
			LastEditedDeckId = 0;
		}

		public void Initialize()
		{
			if (DeckCardOrders == null)
			{
				DeckCardOrders = new global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<int>>();
			}
			if (EnhancedDeckCardOrders == null)
			{
				EnhancedDeckCardOrders = new global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.DeckCardOrderEntry>>();
			}
		}

		public void SetDeckCardOrder(int deckId, global::System.Collections.Generic.List<int> cardIds)
		{
			global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<int>> dictionary = DeckCardOrders;
			if (dictionary == null)
			{
				DeckCardOrders = new global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<int>>();
				dictionary = DeckCardOrders;
			}
			dictionary[deckId] = new global::System.Collections.Generic.List<int>(cardIds);
			LastEditedDeckId = deckId;
		}

		public global::System.Collections.Generic.List<int> GetDeckCardOrder(int deckId)
		{
			global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<int>> dictionary = DeckCardOrders;
			if (dictionary != null)
			{
				if (!dictionary.TryGetValue(deckId, out var value))
				{
					return new global::System.Collections.Generic.List<int>();
				}
				return new global::System.Collections.Generic.List<int>(value);
			}
			return new global::System.Collections.Generic.List<int>();
		}

		public void RemoveDeckCardOrder(int deckId)
		{
			DeckCardOrders?.Remove(deckId);
		}

		public void SetEnhancedDeckCardOrder(int deckId, global::System.Collections.Generic.List<global::Sekai.DeckCardOrderEntry> cardEntries)
		{
			global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.DeckCardOrderEntry>> dictionary = EnhancedDeckCardOrders;
			if (dictionary == null)
			{
				EnhancedDeckCardOrders = new global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.DeckCardOrderEntry>>();
				dictionary = EnhancedDeckCardOrders;
			}
			dictionary[deckId] = new global::System.Collections.Generic.List<global::Sekai.DeckCardOrderEntry>(cardEntries);
			global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<int>> dictionary2 = DeckCardOrders;
			LastEditedDeckId = deckId;
			if (dictionary2 == null)
			{
				DeckCardOrders = new global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<int>>();
				dictionary2 = DeckCardOrders;
			}
			dictionary2[deckId] = cardEntries.Select((DeckCardOrderEntry entry) => entry.CardId).ToList();
		}

		public global::System.Collections.Generic.List<global::Sekai.DeckCardOrderEntry> GetEnhancedDeckCardOrder(int deckId)
		{
			global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.DeckCardOrderEntry>> dictionary = EnhancedDeckCardOrders;
			if (dictionary != null)
			{
				if (!dictionary.TryGetValue(deckId, out var value))
				{
					return new global::System.Collections.Generic.List<global::Sekai.DeckCardOrderEntry>();
				}
				return new global::System.Collections.Generic.List<global::Sekai.DeckCardOrderEntry>(value);
			}
			return new global::System.Collections.Generic.List<global::Sekai.DeckCardOrderEntry>();
		}

		public int GetSetOrderByCardIndex(int deckId, int cardIndex)
		{
			DeckCardOrderEntry deckCardOrderEntry = GetEnhancedDeckCardOrder(deckId).FirstOrDefault((DeckCardOrderEntry e) => cardIndex == e.DeckIndex);
			return (deckCardOrderEntry.CardId <= 0) ? int.MaxValue : deckCardOrderEntry.SetOrder;
		}

		public global::System.Collections.Generic.Dictionary<int, int> GetSetOrderMapByCardIndices(int deckId, global::System.Collections.Generic.IEnumerable<int> cardIndices)
		{
			global::System.Collections.Generic.List<global::Sekai.DeckCardOrderEntry> enhancedDeckCardOrder = GetEnhancedDeckCardOrder(deckId);
			global::System.Collections.Generic.Dictionary<int, int> dictionary = new global::System.Collections.Generic.Dictionary<int, int>();
			foreach (int cardIndex in cardIndices)
			{
				DeckCardOrderEntry deckCardOrderEntry = enhancedDeckCardOrder.FirstOrDefault((DeckCardOrderEntry e) => cardIndex == e.DeckIndex);
				if (deckCardOrderEntry.CardId >= 1)
				{
					dictionary[cardIndex] = deckCardOrderEntry.SetOrder;
				}
			}
			return dictionary;
		}

		public void SetDeckCardOrderFromMemberData(int deckId, CardDeckCutOutViewDataBase[] memberData, int eventId)
		{
			if (deckId < 1 || memberData == null)
			{
				return;
			}
			global::System.Collections.Generic.List<global::Sekai.DeckCardOrderEntry> list = new global::System.Collections.Generic.List<global::Sekai.DeckCardOrderEntry>();
			global::System.Collections.Generic.List<global::Sekai.DeckCardOrderEntry> enhancedDeckCardOrder = GetEnhancedDeckCardOrder(deckId);
			if (enhancedDeckCardOrder.Count >= 1 && enhancedDeckCardOrder.Max((DeckCardOrderEntry e) => e.SetOrder) >= 2146483648)
			{
				RotateSetOrderValues(deckId, enhancedDeckCardOrder);
				enhancedDeckCardOrder = GetEnhancedDeckCardOrder(deckId);
			}
			global::System.Collections.Generic.Dictionary<int, int> dictionary = enhancedDeckCardOrder.ToDictionary((DeckCardOrderEntry e) => e.CardId, (DeckCardOrderEntry e) => e.SetOrder);
			int num = ((enhancedDeckCardOrder.Count < 1) ? (-1) : enhancedDeckCardOrder.Max((DeckCardOrderEntry e) => e.SetOrder));
			if (memberData.Length >= 1)
			{
				long num2 = 0L;
				int num3 = 0;
				while (true)
				{
					CardDeckCutOutViewDataBase cardDeckCutOutViewDataBase = memberData[(nint)num2];
					if (cardDeckCutOutViewDataBase != null)
					{
						int cardId = cardDeckCutOutViewDataBase.CardId;
						if (cardId >= 1)
						{
							bool flag = dictionary.TryGetValue(cardId, out var value);
							float eventBonusRate = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetEventBonusRate(eventId, memberData[(nint)num2].CardId);
							CardDeckCutOutViewDataBase cardDeckCutOutViewDataBase2 = memberData[(nint)num2];
							if (list == null)
							{
								throw new global::System.NullReferenceException();
							}
							int cardId2 = cardDeckCutOutViewDataBase2.CardId;
							list.Add(new DeckCardOrderEntry
							{
								CardId = cardId2,
								SetOrder = ((0f == eventBonusRate) ? (((!flag) ? (num + 1) : num) + 2) : ((!flag) ? (num + 1) : value)),
								DeckIndex = num3
							});
							num = ((!flag) ? (num + 1) : num);
						}
					}
					if (num2 + 1L >= memberData.Length)
					{
						break;
					}
					num2++;
					num3++;
				}
				SetEnhancedDeckCardOrder(deckId, list);
			}
			else
			{
				SetEnhancedDeckCardOrder(deckId, list);
			}
		}

		private void RotateSetOrderValues(int deckId, global::System.Collections.Generic.List<global::Sekai.DeckCardOrderEntry> existingEntries)
		{
			global::System.Collections.Generic.List<global::Sekai.DeckCardOrderEntry> list = existingEntries.OrderBy((DeckCardOrderEntry e) => e.SetOrder).ToList();
			if (list.Count >= 1)
			{
				int num = 0;
				long num2 = 0L;
				while (true)
				{
					DeckCardOrderEntry value = list[num];
					value.SetOrder = num;
					list[num] = value;
					if (num2 + 1L >= list.Count)
					{
						break;
					}
					num++;
					num2++;
				}
				SetEnhancedDeckCardOrder(deckId, list);
			}
			else
			{
				SetEnhancedDeckCardOrder(deckId, list);
			}
		}

		public void ClearAllDeckCardOrders()
		{
			DeckCardOrders?.Clear();
			LastEditedDeckId = 0;
		}

		public static DeckCardOrderLocalSettings LoadFromStorage()
		{
			DeckCardOrderLocalSettings deckCardOrderLocalSettings = cache;
			if (deckCardOrderLocalSettings == null)
			{
				DeckCardOrderLocalSettings deckCardOrderLocalSettings2 = PersistentDataUtility.Load<DeckCardOrderLocalSettings>();
				if (deckCardOrderLocalSettings2 == null)
				{
					deckCardOrderLocalSettings2 = new DeckCardOrderLocalSettings();
				}
				cache = deckCardOrderLocalSettings2;
				deckCardOrderLocalSettings = cache;
			}
			deckCardOrderLocalSettings.Initialize();
			return cache;
		}

		public static void SaveToStorage(DeckCardOrderLocalSettings data)
		{
			PersistentDataUtility.Save(data);
		}

		public static void DeleteCache()
		{
			cache = null;
		}
	}
}
