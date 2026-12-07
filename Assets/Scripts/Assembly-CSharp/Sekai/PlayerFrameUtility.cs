using System;
using System.Collections.Generic;
using CP;
using Sekai.ApiData;
using Sekai.UI;

namespace Sekai
{
	public static class PlayerFrameUtility
	{
		public static PlayerFrameModel CreateDisplayModel(PlayerFrameModel model)
		{
			if (model.IsCombination)
			{
				if (model.IsColorSettingCompleted)
				{
					return model;
				}
				return new PlayerFrameModel(model.PlayerFrameId, model.AttachStatus, CreateMainUnitPartsLayout(model.PartsCount));
			}
			return model;
		}

		public static global::System.Collections.Generic.List<global::Sekai.ApiData.PlayerFramePartsLayoutItem> CreateMainUnitPartsLayout(int partsCount)
		{
			int[] mainUnitCharacterIds = GetMainUnitCharacterIds();
			global::System.Collections.Generic.List<global::Sekai.ApiData.PlayerFramePartsLayoutItem> list;
			if (mainUnitCharacterIds.Length != 0)
			{
				list = new global::System.Collections.Generic.List<global::Sekai.ApiData.PlayerFramePartsLayoutItem>(partsCount);
				if (partsCount >= 1)
				{
					int num = 0;
					while (true)
					{
						global::Sekai.ApiData.PlayerFramePartsLayoutItem playerFramePartsLayoutItem = new global::Sekai.ApiData.PlayerFramePartsLayoutItem();
						playerFramePartsLayoutItem.partPosition = ((PlayerFramePartPosition)num).ToString();
						playerFramePartsLayoutItem.gameCharacterId = GetMainUnitColorCharacterId(mainUnitCharacterIds, num, partsCount);
						list.Add(playerFramePartsLayoutItem);
						if (partsCount == num + 1)
						{
							break;
						}
						num++;
					}
				}
			}
			else
			{
				list = null;
			}
			return list;
		}

		public static int GetMainUnitColorCharacterId(int[] charIds, int partIndex, int partsCount)
		{
			int num = charIds.Length;
			uint num2 = ((partsCount + -1 != partIndex) ? ((uint)partIndex) : 0u);
			int num3 = ((partsCount + -1 != partIndex) ? partIndex : 0);
			int num4 = num;
			int num5 = num3;
			if ((uint)((int)num2 - num4 switch
			{
				0 => 0, 
				-1 => -num5, 
				_ => num5 / num4, 
			} * num) >= (uint)num)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			uint num6 = ((partsCount + -1 != partIndex) ? ((uint)partIndex) : 0u);
			int num7 = ((partsCount + -1 != partIndex) ? partIndex : 0);
			int num8 = num;
			int num9 = num7;
			return charIds[(int)num6 - num8 switch
			{
				0 => 0, 
				-1 => -num9, 
				_ => num9 / num8, 
			} * num];
		}

		public static int[] GetMainUnitCharacterIds()
		{
			UserDeck mainDeck = DeckUtility.GetMainDeck();
			if (mainDeck != null)
			{
				int[] array = new int[5];
				int num = array.Length;
				array[0] = mainDeck.leader;
				if (num == 1)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				array[1] = mainDeck.subLeader;
				array[2] = mainDeck.member3;
				if (num == 3)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				array[3] = mainDeck.member4;
				array[4] = mainDeck.member5;
				global::System.Collections.Generic.List<int> list = new global::System.Collections.Generic.List<int>();
				if (array.Length >= 1)
				{
					long num2 = 0L;
					while (true)
					{
						int num3 = array[(nint)num2];
						if (num3 >= 1)
						{
							UserCard card = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.GetCard(num3);
							if (card != null)
							{
								MasterCard masterCard = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterCard(card.cardId);
								if (masterCard != null)
								{
									list.Add(masterCard.characterId);
								}
							}
						}
						if (num2 + 1L >= array.Length)
						{
							break;
						}
						num2++;
					}
				}
				if (list.Count <= 0)
				{
					return global::System.Array.Empty<int>();
				}
				return list.ToArray();
			}
			global::CP.LogUtility.LogError("メインユニットの編成情報が取得できませんでした。");
			return global::System.Array.Empty<int>();
		}

		public static void RefreshImagesVisibility(global::System.Collections.Generic.IReadOnlyList<global::Sekai.UI.CustomImage> images)
		{
			if (images == null)
			{
				return;
			}
			for (int num = 0; num < images.Count; num++)
			{
				global::Sekai.UI.CustomImage customImage = images[num];
				if (!(customImage == null))
				{
					customImage.enabled = customImage.sprite != null;
				}
			}
		}

		public static void ClearImages(global::System.Collections.Generic.IReadOnlyList<global::Sekai.UI.CustomImage> images)
		{
			if (images == null)
			{
				return;
			}
			for (int num = 0; num < images.Count; num++)
			{
				global::Sekai.UI.CustomImage customImage = images[num];
				if (!(customImage == null))
				{
					customImage.sprite = null;
					customImage.enabled = false;
				}
			}
		}
	}
}
