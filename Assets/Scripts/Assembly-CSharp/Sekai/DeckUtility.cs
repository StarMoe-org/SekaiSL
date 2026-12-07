using System;
using System.Collections.Generic;
using System.Linq;
using CP;
using Sekai.AnotherCutIn;
using Sekai.Core;

using Sekai.Extensions;

namespace Sekai
{
	public class DeckUtility
	{
		private static readonly int PIAPRO_MIKU_ID = 21;

		private static readonly int LIGHT_SOUND_MIKU_ID = 27;

		private static readonly int IDOL_MIKU_ID = 28;

		private static readonly int STREET_MIKU_ID = 29;

		private static readonly int THEME_PARK_MIKU_ID = 30;

		private static readonly int SCHOOL_REFUSAL_MIKU_ID = 31;

		public static void ShowAttentionContainsSupportDeckDialog(global::System.Action onClickOK, global::System.Action onClickCancel)
		{
			Common2ButtonDialog common2ButtonDialog = ScreenManager.Instance.Show2ButtonDialog<Common2ButtonDialog>(DialogType.Common2ButtonMediumDialog, "MSG_ATTENTION_CONTAINS_SUPPORT_DECK", "WORD_OK", "WORD_CANCEL", onClickOK, onClickCancel);
		}

		public static void ShowConfirmRemoveSupportDeckMemberDialog(global::System.Action onClickOK, global::System.Action onClickCancel)
		{
			Common2ButtonDialog common2ButtonDialog = ScreenManager.Instance.Show2ButtonDialog<Common2ButtonDialog>(DialogType.Common2ButtonDialog, "MSG_CONFIRM_REMOVE_SUPPORT_DECK_ON_SELECT_MEMBER", "WORD_OK", "WORD_CANCEL", onClickOK, onClickCancel);
		}

		public static void ShowConfirmChangeLeaderDialog(global::System.Action onClickOK, global::System.Action onClickCancel)
		{
			Common2ButtonDialog common2ButtonDialog = ScreenManager.Instance.Show2ButtonDialog<Common2ButtonDialog>(DialogType.Common2ButtonDialog, "MSG_WORLD_BLOOM_LEADER_CHANGE", "WORD_OK", "WORD_CANCEL", onClickOK, onClickCancel);
		}

		public static global::System.Collections.Generic.List<global::Sekai.MasterAreaItemLevel> GetAreaItemBuffList()
		{
			UserAreaList areaList = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.AreaList;
			global::System.Collections.Generic.List<global::Sekai.MasterAreaItemLevel> list = new global::System.Collections.Generic.List<global::Sekai.MasterAreaItemLevel>();
			if (areaList != null)
			{
				UserArea[] userAreas = areaList.userAreas;
				if (userAreas == null)
				{
					return list;
				}
				int num = userAreas.Length;
				if (num < 1)
				{
					return list;
				}
				long num2 = 0L;
				int num3 = 0;
				while (true)
				{
					UserAreaItem[] areaItems = userAreas[(nint)num2].areaItems;
					if (areaItems != null && areaItems.Length >= 1)
					{
						long num4 = 0L;
						int num5 = 0;
						while (true)
						{
							UserAreaItem userAreaItem = areaItems[(nint)num4];
							MasterAreaItemLevel[] masterAreaItemLevel = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterAreaItemLevel(userAreaItem.areaItemId);
							if (masterAreaItemLevel != null && masterAreaItemLevel.Length >= 1)
							{
								long num6 = 0L;
								int num7 = 0;
								while (true)
								{
									MasterAreaItemLevel masterAreaItemLevel2 = masterAreaItemLevel[(nint)num6];
									if (masterAreaItemLevel2.level == userAreaItem.level)
									{
										list.Add(masterAreaItemLevel2);
									}
									if (num7 + 1 >= masterAreaItemLevel.Length)
									{
										break;
									}
									num6++;
									num7++;
								}
							}
							if (num5 + 1 >= areaItems.Length)
							{
								break;
							}
							num4 = (uint)(num5 + 1);
							num5++;
						}
						num = userAreas.Length;
					}
					if (num3 + 1 >= num)
					{
						break;
					}
					num2 = (uint)(num3 + 1);
					num3++;
				}
				return list;
			}
			return list;
		}

		public static int GetMainDeckId()
		{
			return global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.Information.userGamedata.deck;
		}

		public static UserDeck GetMainDeck()
		{
			return global::System.Array.Find(global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.DeckList.userDecks, (UserDeck t) => t.deckId == global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.Information.userGamedata.deck);
		}

		public static global::System.Collections.Generic.List<int> GetMainDeckCharacterIds()
		{
			global::System.Collections.Generic.List<int> list = new global::System.Collections.Generic.List<int>();
			UserDeck userDeck = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.DeckList.userDecks.FirstOrDefault((UserDeck x) => x.deckId == global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.Information.userGamedata.deck);
			MasterCard masterCard = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterCard(userDeck.member1);
			if (masterCard != null)
			{
				list.Add(masterCard.characterId);
			}
			MasterCard masterCard2 = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterCard(userDeck.member2);
			if (masterCard2 != null)
			{
				list.Add(masterCard2.characterId);
			}
			MasterCard masterCard3 = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterCard(userDeck.member3);
			if (masterCard3 != null)
			{
				list.Add(masterCard3.characterId);
			}
			MasterCard masterCard4 = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterCard(userDeck.member4);
			if (masterCard4 != null)
			{
				list.Add(masterCard4.characterId);
			}
			MasterCard masterCard5 = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterCard(userDeck.member5);
			if (masterCard5 != null)
			{
				list.Add(masterCard5.characterId);
			}
			return list;
		}

		public static UserDeck GetMainUserDeck()
		{
			return global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.DeckList.userDecks.FirstOrDefault((UserDeck x) => x.deckId == global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.Information.userGamedata.deck);
		}

		public static global::System.Collections.Generic.List<global::Sekai.MasterCard> GetMainDeckCards()
		{
			global::System.Collections.Generic.List<global::Sekai.MasterCard> list = new global::System.Collections.Generic.List<global::Sekai.MasterCard>();
			UserDeck userDeck = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.DeckList.userDecks.FirstOrDefault((UserDeck x) => x.deckId == global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.Information.userGamedata.deck);
			MasterCard masterCard = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterCard(userDeck.member1);
			if (masterCard != null)
			{
				list.Add(masterCard);
			}
			MasterCard masterCard2 = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterCard(userDeck.member2);
			if (masterCard2 != null)
			{
				list.Add(masterCard2);
			}
			MasterCard masterCard3 = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterCard(userDeck.member3);
			if (masterCard3 != null)
			{
				list.Add(masterCard3);
			}
			MasterCard masterCard4 = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterCard(userDeck.member4);
			if (masterCard4 != null)
			{
				list.Add(masterCard4);
			}
			MasterCard masterCard5 = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterCard(userDeck.member5);
			if (masterCard5 != null)
			{
				list.Add(masterCard5);
			}
			return list;
		}

		public static global::System.Collections.Generic.List<global::Sekai.MasterCard> GetMasterCardsFromUserDeck(UserDeck userDeck)
		{
			global::System.Collections.Generic.List<global::Sekai.MasterCard> list = new global::System.Collections.Generic.List<global::Sekai.MasterCard>();
			if (userDeck != null)
			{
				MasterCard masterCard = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterCard(userDeck.member1);
				if (masterCard != null)
				{
					list.Add(masterCard);
				}
				MasterCard masterCard2 = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterCard(userDeck.member2);
				if (masterCard2 != null)
				{
					list.Add(masterCard2);
				}
				MasterCard masterCard3 = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterCard(userDeck.member3);
				if (masterCard3 != null)
				{
					list.Add(masterCard3);
				}
				MasterCard masterCard4 = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterCard(userDeck.member4);
				if (masterCard4 != null)
				{
					list.Add(masterCard4);
				}
				MasterCard masterCard5 = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterCard(userDeck.member5);
				if (masterCard5 == null)
				{
					return list;
				}
				list.Add(masterCard5);
			}
			return list;
		}

		public static global::System.Collections.Generic.List<global::Sekai.MasterCard> GetMasterCardsFromUserDeckAllowNull(UserDeck userDeck)
		{
			global::System.Collections.Generic.List<global::Sekai.MasterCard> list = new global::System.Collections.Generic.List<global::Sekai.MasterCard>();
			if (userDeck != null)
			{
				list.Add(global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterCard(userDeck.member1));
				list.Add(global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterCard(userDeck.member2));
				list.Add(global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterCard(userDeck.member3));
				list.Add(global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterCard(userDeck.member4));
				list.Add(global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterCard(userDeck.member5));
			}
			else
			{
				int num = 5;
				while (true)
				{
					list.Add(null);
					if (num == 1)
					{
						break;
					}
					num += -1;
				}
			}
			return list;
		}

		public static int GetMainDeckTotalPower(bool includeBuff = true)
		{
			DeckListView.DeckListData deckListData = new DeckListView.DeckListData();
			DeckView.DeckData deckData = deckListData.DeckDatas[deckListData.MainDeckIndex];
			if (includeBuff)
			{
				return deckData.GetTotalPowerIncludeBuff();
			}
			return deckData.GetTotalPower();
		}

		public static int GetTotalPowerByDeckId(int deckId, bool includeBuff = true)
		{
			DeckView.DeckData deckData = new DeckListView.DeckListData().DeckDatas.FirstOrDefault((DeckView.DeckData x) =>
			{
				UserDeck userDeck = x.UserDeck;
				return userDeck != null && userDeck.deckId == deckId;
			});
			if (includeBuff)
			{
				return deckData.GetTotalPowerIncludeBuff();
			}
			return deckData.GetTotalPower();
		}

		public static int GetCardIdByGameCharacter(int deckId, int characterId)
		{
			MasterCard masterCard;
			try
			{
				UserDeck userDeck = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.DeckList.userDecks.FirstOrDefault((UserDeck x) => x.deckId == deckId);
				if (userDeck != null)
				{
					masterCard = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterCard(userDeck.member1);
					while (true)
					{
						if (masterCard != null)
						{
							if (masterCard.characterId != characterId)
							{
								masterCard = null;
								continue;
							}
							break;
						}
						masterCard = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterCard(userDeck.member2);
						while (true)
						{
							if (masterCard != null)
							{
								if (masterCard.characterId != characterId)
								{
									masterCard = null;
									continue;
								}
								break;
							}
							masterCard = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterCard(userDeck.member3);
							while (true)
							{
								if (masterCard != null)
								{
									if (masterCard.characterId != characterId)
									{
										masterCard = null;
										continue;
									}
									break;
								}
								masterCard = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterCard(userDeck.member4);
								while (true)
								{
									if (masterCard != null)
									{
										if (masterCard.characterId != characterId)
										{
											masterCard = null;
											continue;
										}
										break;
									}
									masterCard = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterCard(userDeck.member5);
									goto IL_0283;
								}
								break;
							}
							break;
						}
						break;
					}
					goto IL_02c6;
				}
			}
			catch (global::System.Exception exception)
			{
				global::CP.LogUtility.LogException(exception);
			}
			return 1;
			IL_0283:
			if (masterCard != null && masterCard.characterId == characterId)
			{
				return masterCard.id;
			}
			return 1;
			IL_02c6:
			return masterCard.id;
		}

		public static bool CheckAllMemberUnitMatch(string unit, MasterCard[] deckMembers)
		{
			if (deckMembers != null)
			{
				int num = deckMembers.Length;
				if (num < 5)
				{
					return false;
				}
				if ((long)(uint)num == 0L)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				long num2 = 0L;
				while (true)
				{
					if (deckMembers[(nint)num2] == null)
					{
						return false;
					}
					if (global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterGameCharacter(deckMembers[(nint)num2].characterId).unit != unit && deckMembers[(nint)num2].supportUnit != unit)
					{
						return false;
					}
					if (num2 == 4L)
					{
						break;
					}
					if ((uint)(num2 + 1L) >= (uint)deckMembers.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					num2++;
				}
				return true;
			}
			return false;
		}

		public static bool IsMultiUnitDeck(MasterCard[] deckMembers)
		{
			if (deckMembers != null)
			{
				global::System.Collections.Generic.HashSet<string> hashSet = new global::System.Collections.Generic.HashSet<string>();
				global::System.Collections.Generic.List<string> list = new global::System.Collections.Generic.List<string>();
				global::System.Collections.Generic.List<string>.Enumerator enumerator;
				bool flag2;
				if (deckMembers.Length >= 1)
				{
					long num = 0L;
					while (true)
					{
						MasterCard masterCard = deckMembers[(nint)num];
						if (masterCard != null)
						{
							MasterGameCharacter masterGameCharacter = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterGameCharacter(masterCard.characterId);
							if (masterGameCharacter != null)
							{
								if (masterGameCharacter.unit == "piapro")
								{
									list.Add(masterCard.supportUnit);
								}
								else
								{
									bool flag = hashSet.Add(masterGameCharacter.unit);
								}
							}
						}
						if (num + 1L >= deckMembers.Length)
						{
							break;
						}
						num++;
					}
					enumerator = list.GetEnumerator();
					flag2 = false;
				}
				else
				{
					enumerator = list.GetEnumerator();
					flag2 = false;
				}
				try
				{
					while (enumerator.MoveNext())
					{
						string current = enumerator.Current;
						if (!string.IsNullOrEmpty(current) && current != "none" && !hashSet.Contains(current))
						{
							bool flag3 = hashSet.Add(current);
						}
						else
						{
							flag2 = true;
						}
					}
				}
				finally
				{
					enumerator.Dispose();
				}
				if (flag2)
				{
					bool flag4 = hashSet.Add("piapro");
				}
				return hashSet.Count > 1;
			}
			return false;
		}

		public static bool CheckAllMemberAttributeMatch(string attr, MasterCard[] deckMembers)
		{
			if (deckMembers != null)
			{
				int num = deckMembers.Length;
				if (num < 5)
				{
					return false;
				}
				if ((long)(uint)num == 0L)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				long num2 = 0L;
				while (true)
				{
					MasterCard masterCard = deckMembers[(nint)num2];
					if (masterCard == null)
					{
						return false;
					}
					if (masterCard.attr != attr)
					{
						return false;
					}
					if (num2 == 4L)
					{
						break;
					}
					if ((uint)(num2 + 1L) >= (uint)deckMembers.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					num2++;
				}
				return true;
			}
			return false;
		}

		public static void ShowNotSavedDeckDialog(global::System.Action onClickOk, global::System.Action onClickCancel)
		{
			Common2ButtonDialog common2ButtonDialog = ScreenManager.Instance.Show2ButtonDialog<Common2ButtonDialog>(DialogType.Common2ButtonDialog, "WORD_CONFIRM", "MSG_DECK_NOT_SAVE", "WORD_OK", "WORD_CANCEL", onClickOk, onClickCancel);
		}

		public static bool[] CollectValidAnotherCutInSettingsDeck(LiveDeckData deck, int musicId, global::Sekai.Core.PlayMode playMode)
		{
			bool[] array = new bool[10];
			global::Sekai.Core.MusicVideoData[] cutInMusicVideoDataArray = LoadCutInMusicVideoDataArray(musicId, out var success);
			if (success)
			{
				if (deck != null)
				{
					global::Sekai.AnotherCutIn.AnotherCutInCollectResult anotherCutInCollectResult = CollectCutInSinglePlay(musicId, deck.Members, cutInMusicVideoDataArray);
					bool[] isUnlock = anotherCutInCollectResult.IsUnlock;
					long num = 0L;
					int num2 = 0;
					int num3 = -32;
					while (num < isUnlock.Length)
					{
						int num4 = array.Length;
						if (num < num4)
						{
							bool flag = anotherCutInCollectResult.IsUnlockCutIn(num2);
							if ((uint)num >= (uint)array.Length)
							{
								throw new global::System.IndexOutOfRangeException();
							}
							array[(nint)(num3 + 32L)] = flag;
							isUnlock = anotherCutInCollectResult.IsUnlock;
							num++;
							num2++;
							num3++;
							continue;
						}
						global::CP.LogUtility.LogError($"アナザーカット成立判定の結果が設定配列の長さを超えています : settings.Length = {num4}, result Length = {anotherCutInCollectResult.IsUnlock.Length}");
						break;
					}
					OverrideCutInFlag(playMode, array);
				}
				else
				{
					global::CP.LogUtility.LogError("デッキが存在しません.");
				}
			}
			return array;
		}

		private static global::Sekai.Core.MusicVideoData[] LoadCutInMusicVideoDataArray(int musicId, out bool success)
		{
			global::Sekai.Core.MusicVideoData musicVideoData = AssetBundleUtility.LoadAsset<global::Sekai.Core.MusicVideoData>(AssetBundleNames.GetMusicVideoDataBundleName(musicId), "data", disposeAssetBundle: true);
			global::Sekai.Core.MusicVideoData[] array;
			if (musicVideoData == null)
			{
				success = false;
				array = global::System.Array.Empty<global::Sekai.Core.MusicVideoData>();
			}
			else
			{
				int[] childIds = musicVideoData.CutinInfo.ChildIds;
				bool flag;
				if (childIds != null)
				{
					int num = childIds.Length;
					array = new global::Sekai.Core.MusicVideoData[num];
					if (num < 1)
					{
						flag = true;
					}
					else
					{
						long num2 = 8L;
						long num3 = 0L;
						flag = true;
						while (true)
						{
							int[] childIds2 = musicVideoData.CutinInfo.ChildIds;
							if (childIds2 != null)
							{
								int num4 = childIds2[(nint)(num2 + -8L)];
								global::Sekai.Core.MusicVideoData musicVideoData2 = AssetBundleUtility.LoadAsset<global::Sekai.Core.MusicVideoData>(AssetBundleNames.GetMusicVideoDataBundleName(num4), "data");
								if (array == null)
								{
									throw new global::System.NullReferenceException();
								}
								if (musicVideoData2 is not null && !(musicVideoData2 is global::Sekai.Core.MusicVideoData))
								{
									throw new global::System.ArrayTypeMismatchException();
								}
								if ((uint)(num2 + -8L) >= (uint)array.Length)
								{
									throw new global::System.IndexOutOfRangeException();
								}
								array[(nint)num3] = musicVideoData2;
								if ((uint)(num2 + -8L) >= (uint)array.Length)
								{
									throw new global::System.IndexOutOfRangeException();
								}
								if (array[(nint)num3] == null)
								{
									global::CP.LogUtility.LogError(string.Format("アナザーカットのMusicVideoDataのロードに失敗しました {0}={1}", "cutInId", num4));
									flag = false;
								}
							}
							if (0L - (long)(uint)num + (num2 + 1L) == 8L)
							{
								break;
							}
							num2++;
							num3++;
						}
					}
				}
				else
				{
					array = new global::Sekai.Core.MusicVideoData[0];
					flag = true;
				}
				success = flag;
			}
			return array;
		}

		private static global::Sekai.AnotherCutIn.AnotherCutInCollectResult CollectCutInSinglePlay(int musicId, LiveDeckMember[] members, global::Sekai.Core.MusicVideoData[] cutInMusicVideoDataArray)
		{
			global::Sekai.AnotherCutIn.SoloLiveAnotherCutInCardData[] array = new global::Sekai.AnotherCutIn.SoloLiveAnotherCutInCardData[members.Length];
			if (members.Length >= 1)
			{
				long num = 0L;
				int num2 = 0;
				while (true)
				{
					LiveDeckMember liveDeckMember = members[(nint)num];
					int id = liveDeckMember.MasterCharacter.id;
					int cardId = liveDeckMember.CardId;
					global::Sekai.AnotherCutIn.SoloLiveAnotherCutInCardData soloLiveAnotherCutInCardData = new global::Sekai.AnotherCutIn.SoloLiveAnotherCutInCardData(masterRank: GetCardMasterRank(cardId), cutInSlotIndex: GetCutInSlotIndex(cardId, musicId, id, cutInMusicVideoDataArray));
					if (array == null)
					{
						throw new global::System.NullReferenceException();
					}
					if (soloLiveAnotherCutInCardData != null && !(soloLiveAnotherCutInCardData is global::Sekai.AnotherCutIn.SoloLiveAnotherCutInCardData))
					{
						throw new global::System.ArrayTypeMismatchException();
					}
					array[(nint)num] = soloLiveAnotherCutInCardData;
					if (num2 + 1 >= members.Length)
					{
						break;
					}
					num++;
					num2++;
				}
			}
			global::Sekai.AnotherCutIn.SoloLiveFormationData formation = new global::Sekai.AnotherCutIn.SoloLiveFormationData(array);
			global::Sekai.AnotherCutIn.AnotherCutInCollectResult anotherCutInCollectResult = new global::Sekai.AnotherCutIn.AnotherCutInCollector(ClientConfig.Live.AnotherCutInUnlockMasterRank).CollectSinglePlay(formation);
			int num3 = anotherCutInCollectResult.IsUnlock.Length;
			int num4 = -1;
			while (num4 + 1 < num3)
			{
				num4++;
			}
			return anotherCutInCollectResult;
		}

		public static bool[] CollectValidAnotherCutInSettingsMulti(int musicId, MultiLiveFormationData[] multiLiveFormationDatas, LiveDeckData deck, global::Sekai.Core.PlayMode playMode)
		{
			bool[] array = new bool[10];
			global::Sekai.Core.MusicVideoData[] cutInMusicVideoDataArray = LoadCutInMusicVideoDataArray(musicId, out var success);
			if (success)
			{
				if (multiLiveFormationDatas.IsNullOrEmpty())
				{
					global::CP.LogUtility.LogError("編成情報が空です");
				}
				else
				{
					global::Sekai.AnotherCutIn.AnotherCutInCollector anotherCutInCollector = new global::Sekai.AnotherCutIn.AnotherCutInCollector(ClientConfig.Live.AnotherCutInUnlockMasterRank);
					Sekai.AnotherCutIn.MultiLiveFormationData[] array2 = new Sekai.AnotherCutIn.MultiLiveFormationData[multiLiveFormationDatas.Length];
					global::Sekai.AnotherCutIn.MultiLiveAnotherCutInSlot[] slots = CreateSlots(musicId, multiLiveFormationDatas, cutInMusicVideoDataArray);
					if (array2.Length >= 1)
					{
						long num = 0L;
						int num2 = 0;
						while (true)
						{
							MultiLiveFormationData multiLiveFormationData = multiLiveFormationDatas[(nint)num];
							
							
							
							
							
							
							if (num2 + 1 >= array2.Length)
							{
								break;
							}
							num = (uint)(num2 + 1);
							num2++;
						}
					}
					global::Sekai.AnotherCutIn.MultiLiveAnotherCutInCollectResultCollection multiLiveAnotherCutInCollectResultCollection = anotherCutInCollector.CollectMultiPlay(array2);
					if (multiLiveFormationDatas.Length >= 1)
					{
						long num3 = 0L;
						int num4 = 0;
						while (true)
						{
							MultiLiveFormationData multiLiveFormationData3 = multiLiveFormationDatas[(nint)num3];
							
							
							if (num4 + 1 >= multiLiveFormationDatas.Length)
							{
								break;
							}
							num3++;
							num4++;
						}
						OverrideCutInFlag(playMode, array);
					}
					else
					{
						OverrideCutInFlag(playMode, array);
					}
				}
			}
			return array;
		}

		private static global::Sekai.AnotherCutIn.MultiLiveAnotherCutInSlot[] CreateSlots(int musicId, MultiLiveFormationData[] formations, global::Sekai.Core.MusicVideoData[] cutInMusicVideoDataArray)
		{
			global::Sekai.AnotherCutIn.MultiLiveAnotherCutInSlot[] array = new global::Sekai.AnotherCutIn.MultiLiveAnotherCutInSlot[cutInMusicVideoDataArray.Length];
			if (formations.Length >= 1)
			{
				long num = 0L;
				int num2 = 0;
				while (true)
				{
					MultiLiveFormationData multiLiveFormationData = formations[(nint)num];
					
					
					if (num2 + 1 >= formations.Length)
					{
						break;
					}
					num = (uint)(num2 + 1);
					num2++;
				}
			}
			if (array.Length >= 1)
			{
				long num3 = 0L;
				while (true)
				{
					if (array[(nint)num3] == null)
					{
						global::Sekai.AnotherCutIn.MultiLiveAnotherCutInSlot multiLiveAnotherCutInSlot2 = new global::Sekai.AnotherCutIn.MultiLiveAnotherCutInSlot(isAnotherCutIn: false, -1);
						if (multiLiveAnotherCutInSlot2 != null && !(multiLiveAnotherCutInSlot2 is global::Sekai.AnotherCutIn.MultiLiveAnotherCutInSlot))
						{
							throw new global::System.ArrayTypeMismatchException();
						}
						array[(nint)num3] = multiLiveAnotherCutInSlot2;
					}
					if (num3 + 1L >= array.Length)
					{
						break;
					}
					num3++;
				}
				return array;
			}
			return array;
		}

		public static int GetCutInSlotIndex(int cardId, int musicId, int characterId, global::Sekai.Core.MusicVideoData[] cutInMusicVideoDataArray)
		{
			int result;
			if (global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetAnother3DMVCutInByCardIdAndMusicId(cardId, musicId) != null)
			{
				if (cutInMusicVideoDataArray.Length < 1)
				{
					result = -1;
				}
				else
				{
					long num = 0L;
					result = -1;
					int num2 = 0;
					while (true)
					{
						global::Sekai.Core.MusicVideoData musicVideoData = cutInMusicVideoDataArray[(nint)num];
						if (!(musicVideoData == null) && !musicVideoData.CharacterInfos.IsNullOrEmpty())
						{
							int id = ((global::Sekai.Core.CharacterInfo)cutInMusicVideoDataArray[(nint)num].CharacterInfos[0]).Id;
							if (id == characterId || (IsMikuCharacterId(id) && IsMikuCharacterId(characterId)))
							{
								result = num2;
							}
						}
						if (num + 1L >= cutInMusicVideoDataArray.Length)
						{
							break;
						}
						num++;
						num2++;
					}
				}
			}
			else
			{
				result = -1;
			}
			return result;
		}

		private static bool IsMikuCharacterId(int characterId)
		{
			int[] array = new int[6];
			int num = array.Length;
			array[0] = PIAPRO_MIKU_ID;
			if (num == 1)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			array[1] = LIGHT_SOUND_MIKU_ID;
			array[2] = IDOL_MIKU_ID;
			if (num == 3)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			array[3] = STREET_MIKU_ID;
			array[4] = THEME_PARK_MIKU_ID;
			if (num == 5)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			array[5] = SCHOOL_REFUSAL_MIKU_ID;
			return array.Contains(characterId);
		}

		private static int GetCardMasterRank(int cardId)
		{
			UserCard card = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.GetCard(cardId);
			if (card != null)
			{
				return card.masterRank;
			}
			global::CP.LogUtility.LogError($"カードが見つかりませんでした cardId = {cardId}");
			return 0;
		}

		public static bool IsMatchCutInCostumeSelect(AnotherCutInCharacterData data)
		{
			return global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetAnother3DMVCutInByCardIdAndMusicId(data.CardId, data.MusicId) != null;
		}

		private static void OverrideCutInFlag(global::Sekai.Core.PlayMode playMode, bool[] flags)
		{
			if (flags.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = -32;
			while (true)
			{
				int num3 = flags.Length;
				if ((uint)num >= (uint)num3)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				if ((uint)playMode <= 9u && (((((uint)(1 << (int)playMode) >> 1) & 1) << 1) | ((((uint)(1 << (int)playMode) >> 5) & 7) << 5) | ((((uint)(1 << (int)playMode) >> 9) & 1) << 9)) != 0)
				{
					flags[(nint)(num2 + 32L)] = false;
				}
				if (num + 1L >= num3)
				{
					break;
				}
				num++;
				num2++;
			}
		}

		public static float GetDeckEventBonus(MasterEvent masterEvent, DeckView.DeckData deckData)
		{
			int memberCountLimit = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterEventCardBonusLimit(masterEvent.id)?.memberCountLimit ?? deckData.MemberDatas.Length;
			int id = masterEvent.id;
			
			
			
			CardDeckCutOutViewDataBase[] source = deckData.MemberDatas.Where((CardDeckCutOutViewDataBase x) => x.IsNot6thMember && x.ExistsCard()).ToArray();
			global::System.Collections.Generic.List<int> eventBonusCardIds = EventUtility.GetEventBonusCardIds(masterEvent.id, source.Select((CardDeckCutOutViewDataBase x) => x.MasterCard).ToList(), memberCountLimit, deckData.DeckIndex + 1);
			
			if (!masterEvent.IsWorldBloomEvent())
			{
				
			}
			
			global::System.Collections.Generic.IEnumerable<global::Sekai.MasterCard> masterCards = source.Select((CardDeckCutOutViewDataBase x) => x.MasterCard);
			
		 return default; }
	}
}
