using System;
using System.Collections.Generic;
using CP;
using CP.Extensions;
using Cysharp.Threading.Tasks;

using Sekai.Extensions;
using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	public class RecommendedDeckOrganizationDialog : Common2ButtonDialog
	{
		public enum RecommendUnitType
		{
			recommend,
			piapro,
			light_sound,
			idol,
			street,
			theme_park,
			school_refusal,
			event_type
		}

		public enum RecommendAttributeType
		{
			recommend,
			cute,
			cool,
			pure,
			happy,
			mysterious
		}

		public class RecommendData
		{
			public int CardId { get; set; }

			public int CharacterId { get; set; }

			public int GameCharacterUnitId { get; set; }

			public RecommendUnitType Unit { get; set; }

			public RecommendAttributeType Attribute { get; set; }

			public UnitType SupportUnit { get; set; }

			public CardAttributeType EventBonusAttribute { get; set; }

			public int TotalPower { get; set; }

			public float EventBonusRate { get; set; }
		}

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomIndexToggleGroup unitGroup;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomIndexToggleGroup attributeGroup;

		[global::UnityEngine.SerializeField]
		private UIPartsCheckBox leaderCheckBox;

		public global::System.Action<global::System.Collections.Generic.HashSet<int>> OnCardChangeAction;

		private int leaderCardId;

		private int leaderCharacterId;

		private RecommendUnitType currentRecommendUnitType;

		private RecommendAttributeType currentRecommendAttributeType;

		private bool IsDisplayableEvent => EventUtility.ExistsDisplayableEvent;

		protected override void Awake()
		{
			base.Awake();
			Initialize();
			unitGroup.OnSelectedIndexChanged = OnUnitSelectedIndexChanged;
			attributeGroup.OnSelectedIndexChanged = OnAttributeSelectedIndexChanged;
		}

		private void Initialize()
		{
			if (EventUtility.ExistsDisplayableEvent)
			{
				unitGroup.EnableToggle(7);
			}
		}

		protected override async void OnClickOK()
		{
			int num = default;
			ScreenManager.Instance.ShowNetworkIndicatorScreen(this);
			ScreenManager.Instance.DisableTapScreen(this);
			global::System.Collections.Generic.List<global::Sekai.RecommendedDeckOrganizationDialog.RecommendData> recommendEntries = await CreateRecommendData();
			global::System.Collections.Generic.HashSet<int> ignoreCharacterSet = new global::System.Collections.Generic.HashSet<int>();
			global::System.Collections.Generic.HashSet<int> bestCardIdSet = new global::System.Collections.Generic.HashSet<int>();
			if (leaderCheckBox.Toggle.isOn)
			{
				ignoreCharacterSet.Add(leaderCharacterId);
				bestCardIdSet.Add(leaderCardId);
			}
			global::System.Collections.Generic.List<global::Sekai.RecommendedDeckOrganizationDialog.RecommendData> list = await GetBestMembersAsync(recommendEntries, currentRecommendUnitType, currentRecommendAttributeType, ignoreCharacterSet);
			if (currentRecommendUnitType == RecommendUnitType.event_type)
			{
				list.Sort((RecommendData a, RecommendData b) =>
				{
					float eventBonusRate = b.EventBonusRate;
					float eventBonusRate2 = a.EventBonusRate;
					double num10;
					if (!((eventBonusRate - eventBonusRate2) * 100f >= 0f))
					{
						if ((((double)((eventBonusRate - eventBonusRate2) * 100f) != global::System.Math.Truncate((eventBonusRate - eventBonusRate2) * 100f)) ? ((double)((eventBonusRate - eventBonusRate2) * 100f) - global::System.Math.Truncate((eventBonusRate - eventBonusRate2) * 100f)) : (((double)((eventBonusRate - eventBonusRate2) * 100f) == 0.0) ? ((double)((eventBonusRate - eventBonusRate2) * 100f)) : ((!((double)((eventBonusRate - eventBonusRate2) * 100f) < 0.0)) ? 0.0 : -0.0))) == -0.5)
						{
							double num8 = -1.0;
							double num9 = global::System.Math.Truncate((eventBonusRate - eventBonusRate2) * 100f);
							num10 = (((((num9 != num9) ? 0L : ((!(num9 < 9.223372036854776E+18)) ? long.MaxValue : ((num9 > -9.223372036854776E+18) ? ((long)num9) : long.MinValue))) & 1L) != 0L) ? (global::System.Math.Truncate((eventBonusRate - eventBonusRate2) * 100f) + num8) : global::System.Math.Truncate((eventBonusRate - eventBonusRate2) * 100f));
						}
						else
						{
							num10 = global::System.Math.Ceiling((double)((eventBonusRate - eventBonusRate2) * 100f) + -0.5);
						}
					}
					else if ((((double)((eventBonusRate - eventBonusRate2) * 100f) != global::System.Math.Truncate((eventBonusRate - eventBonusRate2) * 100f)) ? ((double)((eventBonusRate - eventBonusRate2) * 100f) - global::System.Math.Truncate((eventBonusRate - eventBonusRate2) * 100f)) : (((double)((eventBonusRate - eventBonusRate2) * 100f) == 0.0) ? ((double)((eventBonusRate - eventBonusRate2) * 100f)) : ((!((double)((eventBonusRate - eventBonusRate2) * 100f) < 0.0)) ? 0.0 : -0.0))) == 0.5)
					{
						double num8 = 1.0;
						double num11 = global::System.Math.Truncate((eventBonusRate - eventBonusRate2) * 100f);
						num10 = (((((num11 != num11) ? 0L : ((!(num11 < 9.223372036854776E+18)) ? long.MaxValue : ((num11 > -9.223372036854776E+18) ? ((long)num11) : long.MinValue))) & 1L) != 0L) ? (global::System.Math.Truncate((eventBonusRate - eventBonusRate2) * 100f) + num8) : global::System.Math.Truncate((eventBonusRate - eventBonusRate2) * 100f));
					}
					else
					{
						num10 = global::System.Math.Floor((double)((eventBonusRate - eventBonusRate2) * 100f) + 0.5);
					}
					int result;
					if (num10 == double.PositiveInfinity)
					{
						result = int.MinValue;
					}
					else
					{
						double num12 = num10;
						result = ((num12 == num12) ? ((!(num12 < 2147483648.0)) ? int.MaxValue : ((num12 > -2147483648.0) ? ((int)num12) : int.MinValue)) : 0);
					}
					return result;
				});
			}
			else
			{
				list.Sort((RecommendData a, RecommendData b) => b.TotalPower - a.TotalPower);
			}
			global::System.Collections.Generic.List<global::Sekai.RecommendedDeckOrganizationDialog.RecommendData> list2 = new global::System.Collections.Generic.List<global::Sekai.RecommendedDeckOrganizationDialog.RecommendData>(list);
			if (currentRecommendAttributeType != RecommendAttributeType.recommend)
			{
				list2 = list2.FindAll((RecommendData x) => x.Attribute == currentRecommendAttributeType);
			}
			RecommendUnitType recommendUnitType = currentRecommendUnitType;
			UnitType selectedUnitType;
			if ((uint)(recommendUnitType + -1) <= 5u)
			{
				selectedUnitType = ((recommendUnitType + -1 == RecommendUnitType.recommend) ? UnitType.piapro : ((recommendUnitType + -1 == RecommendUnitType.piapro) ? UnitType.light_sound : ((recommendUnitType + -1 == RecommendUnitType.light_sound) ? UnitType.idol : ((recommendUnitType + -1 == RecommendUnitType.idol) ? UnitType.street : ((recommendUnitType + -1 != RecommendUnitType.street) ? UnitType.school_refusal : UnitType.theme_park)))));
			}
			else
			{
				selectedUnitType = UnitType.none;
				if (recommendUnitType == RecommendUnitType.recommend || recommendUnitType == RecommendUnitType.event_type)
				{
					goto IL_064e;
				}
			}
			list2 = list2.FindAll((RecommendData x) =>
			{
				RecommendedDeckOrganizationDialog recommendedDeckOrganizationDialog = this;
				return x.Unit == recommendedDeckOrganizationDialog.currentRecommendUnitType || x.SupportUnit == selectedUnitType;
			});
			goto IL_064e;
			IL_0ad5:
			if (num != 0)
			{
				throw new global::System.NullReferenceException();
			}
			goto IL_0af5;
			IL_064e:
			global::System.Collections.Generic.List<global::System.Collections.Generic.List<global::Sekai.RecommendedDeckOrganizationDialog.RecommendData>> list3 = new global::System.Collections.Generic.List<global::System.Collections.Generic.List<global::Sekai.RecommendedDeckOrganizationDialog.RecommendData>>();
			if (list2.Count >= 1)
			{
				do
				{
					RecommendData entry = list2[0];
					global::System.Collections.Generic.List<global::Sekai.RecommendedDeckOrganizationDialog.RecommendData> list4;
					if (currentRecommendUnitType == RecommendUnitType.event_type)
					{
						list4 = list2.FindAll((RecommendData x) => entry.EventBonusRate <= x.EventBonusRate);
						list.Sort((RecommendData a, RecommendData b) =>
						{
							float eventBonusRate = b.EventBonusRate;
							float eventBonusRate2 = a.EventBonusRate;
							double num10;
							if (!((eventBonusRate - eventBonusRate2) * 100f >= 0f))
							{
								if ((((double)((eventBonusRate - eventBonusRate2) * 100f) != global::System.Math.Truncate((eventBonusRate - eventBonusRate2) * 100f)) ? ((double)((eventBonusRate - eventBonusRate2) * 100f) - global::System.Math.Truncate((eventBonusRate - eventBonusRate2) * 100f)) : (((double)((eventBonusRate - eventBonusRate2) * 100f) == 0.0) ? ((double)((eventBonusRate - eventBonusRate2) * 100f)) : ((!((double)((eventBonusRate - eventBonusRate2) * 100f) < 0.0)) ? 0.0 : -0.0))) == -0.5)
								{
									double num8 = -1.0;
									double num9 = global::System.Math.Truncate((eventBonusRate - eventBonusRate2) * 100f);
									num10 = (((((num9 != num9) ? 0L : ((!(num9 < 9.223372036854776E+18)) ? long.MaxValue : ((num9 > -9.223372036854776E+18) ? ((long)num9) : long.MinValue))) & 1L) != 0L) ? (global::System.Math.Truncate((eventBonusRate - eventBonusRate2) * 100f) + num8) : global::System.Math.Truncate((eventBonusRate - eventBonusRate2) * 100f));
								}
								else
								{
									num10 = global::System.Math.Ceiling((double)((eventBonusRate - eventBonusRate2) * 100f) + -0.5);
								}
							}
							else if ((((double)((eventBonusRate - eventBonusRate2) * 100f) != global::System.Math.Truncate((eventBonusRate - eventBonusRate2) * 100f)) ? ((double)((eventBonusRate - eventBonusRate2) * 100f) - global::System.Math.Truncate((eventBonusRate - eventBonusRate2) * 100f)) : (((double)((eventBonusRate - eventBonusRate2) * 100f) == 0.0) ? ((double)((eventBonusRate - eventBonusRate2) * 100f)) : ((!((double)((eventBonusRate - eventBonusRate2) * 100f) < 0.0)) ? 0.0 : -0.0))) == 0.5)
							{
								double num8 = 1.0;
								double num11 = global::System.Math.Truncate((eventBonusRate - eventBonusRate2) * 100f);
								num10 = (((((num11 != num11) ? 0L : ((!(num11 < 9.223372036854776E+18)) ? long.MaxValue : ((num11 > -9.223372036854776E+18) ? ((long)num11) : long.MinValue))) & 1L) != 0L) ? (global::System.Math.Truncate((eventBonusRate - eventBonusRate2) * 100f) + num8) : global::System.Math.Truncate((eventBonusRate - eventBonusRate2) * 100f));
							}
							else
							{
								num10 = global::System.Math.Floor((double)((eventBonusRate - eventBonusRate2) * 100f) + 0.5);
							}
							int result;
							if (num10 == double.PositiveInfinity)
							{
								result = int.MinValue;
							}
							else
							{
								double num12 = num10;
								result = ((num12 == num12) ? ((!(num12 < 2147483648.0)) ? int.MaxValue : ((num12 > -2147483648.0) ? ((int)num12) : int.MinValue)) : 0);
							}
							return result;
						});
					}
					else
					{
						list4 = list2.FindAll((RecommendData x) => entry.TotalPower <= x.TotalPower);
					}
					list4.Sort((RecommendData a, RecommendData b) => b.TotalPower - a.TotalPower);
					if (list4.Count >= 1)
					{
						int num2 = 0;
						while (true)
						{
							list2.Remove(list4[num2]);
							if (num2 + 1 >= list4.Count)
							{
								break;
							}
							num2++;
						}
					}
					list3.Add(list4);
				}
				while (list2.Count > 0);
			}
			global::System.Collections.Generic.HashSet<int> hashSet = bestCardIdSet;
			if (list3.Count < 1)
			{
				num = ((hashSet == null) ? 1 : 0) & 1;
				goto IL_0ad5;
			}
			bool flag = hashSet == null;
			int num3 = 0;
			bool flag2 = flag;
			while (true)
			{
				if (flag2)
				{
					throw new global::System.NullReferenceException();
				}
				if (hashSet.Count > 4)
				{
					break;
				}
				for (int num4 = 0; num4 < list3[num3].Count; num4++)
				{
					global::System.Collections.Generic.HashSet<int> hashSet2 = bestCardIdSet;
					if (hashSet2.Count >= 5)
					{
						break;
					}
					hashSet2.Add(list3[num3][num4].CardId);
					ignoreCharacterSet.Add(list3[num3][num4].CharacterId);
				}
				hashSet = bestCardIdSet;
				if (num3 + 1 < list3.Count)
				{
					bool flag3 = hashSet == null;
					num3++;
					flag2 = flag3;
					continue;
				}
				num = ((hashSet == null) ? 1 : 0) & 1;
				goto IL_0ad5;
			}
			IL_0af5:
			if (hashSet.Count <= 4)
			{
				RecommendUnitType recommendUnitType2 = currentRecommendUnitType;
				if (recommendUnitType2 != RecommendUnitType.recommend && currentRecommendAttributeType != RecommendAttributeType.recommend)
				{
					global::System.Collections.Generic.List<global::Sekai.RecommendedDeckOrganizationDialog.RecommendData> list5 = await GetBestMembersAsync(recommendEntries, recommendUnitType2, RecommendAttributeType.recommend, ignoreCharacterSet);
					list5.Sort((RecommendData a, RecommendData b) => b.TotalPower - a.TotalPower);
					if (list5.Count >= 1)
					{
						int num5 = 0;
						while (true)
						{
							global::System.Collections.Generic.HashSet<int> hashSet3 = bestCardIdSet;
							if (hashSet3.Count >= 5)
							{
								break;
							}
							hashSet3.Add(list5[num5].CardId);
							ignoreCharacterSet.Add(list5[num5].CharacterId);
							if (num5 + 1 >= list5.Count)
							{
								break;
							}
							num5++;
						}
					}
					global::System.Collections.Generic.List<global::Sekai.RecommendedDeckOrganizationDialog.RecommendData> list6 = await GetBestMembersAsync(recommendEntries, RecommendUnitType.recommend, currentRecommendAttributeType, ignoreCharacterSet);
					list6.Sort((RecommendData a, RecommendData b) => b.TotalPower - a.TotalPower);
					if (list6.Count >= 1)
					{
						int num6 = 0;
						while (true)
						{
							global::System.Collections.Generic.HashSet<int> hashSet4 = bestCardIdSet;
							if (hashSet4.Count >= 5)
							{
								break;
							}
							hashSet4.Add(list6[num6].CardId);
							ignoreCharacterSet.Add(list6[num6].CharacterId);
							if (num6 + 1 >= list6.Count)
							{
								break;
							}
							num6++;
						}
					}
				}
			}
			if (bestCardIdSet.Count <= 4)
			{
				global::System.Collections.Generic.List<global::Sekai.RecommendedDeckOrganizationDialog.RecommendData> list7 = await GetBestMembersAsync(recommendEntries, RecommendUnitType.recommend, RecommendAttributeType.recommend, ignoreCharacterSet);
				list7.Sort((RecommendData a, RecommendData b) => b.TotalPower - a.TotalPower);
				if (list7.Count >= 1)
				{
					int num7 = 0;
					while (true)
					{
						global::System.Collections.Generic.HashSet<int> hashSet5 = bestCardIdSet;
						if (hashSet5.Count >= 5)
						{
							break;
						}
						hashSet5.Add(list7[num7].CardId);
						ignoreCharacterSet.Add(list7[num7].CharacterId);
						if (num7 + 1 >= list7.Count)
						{
							break;
						}
						num7++;
					}
				}
			}
			OnCardChangeAction?.Invoke(bestCardIdSet);
			ScreenManager.Instance.EnableTapScreen(this);
			ScreenManager.Instance.ReleaseNetworkIndicatorScreen(this);
			base.Close();
			return;
		}

		public void Setup(int cardId, global::System.Action<global::System.Collections.Generic.HashSet<int>> onCardChangeAction)
		{
			if (cardId >= 1)
			{
				leaderCardId = cardId;
				leaderCharacterId = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterCard(leaderCardId).characterId;
			}
			else
			{
				leaderCheckBox.SetEnableToggle(enabled: false);
			}
			OnCardChangeAction = onCardChangeAction;
			unitGroup.SelectedIndex = (int)currentRecommendUnitType;
			attributeGroup.SelectedIndex = (int)currentRecommendAttributeType;
		}

		private async global::Cysharp.Threading.Tasks.UniTask<global::System.Collections.Generic.List<global::Sekai.RecommendedDeckOrganizationDialog.RecommendData>> CreateRecommendData()
		{
			MasterEvent masterEvent = EventUtility.GetDisplayableMasterEvent();
			RecommendUnitType recommendUnitType = currentRecommendUnitType;
			CardUtility.MultiUnitBonusEvaluation multiUnitEval = ((recommendUnitType == RecommendUnitType.event_type || recommendUnitType == RecommendUnitType.recommend) ? CardUtility.MultiUnitBonusEvaluation.ForceOn : CardUtility.MultiUnitBonusEvaluation.ForceOff);
			float fixtureBonusLimitRate = CardUtility.GetFixtureBonusLimitRate();
			UserCard[] userCards = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.CardList.userCards;
			global::System.Collections.Generic.List<global::Sekai.RecommendedDeckOrganizationDialog.RecommendData> recommendDatas = new global::System.Collections.Generic.List<global::Sekai.RecommendedDeckOrganizationDialog.RecommendData>(userCards.Length);
			await global::Cysharp.Threading.Tasks.UniTask.SwitchToThreadPool();
			MasterEvent masterEvent2 = masterEvent;
			
			UserCard[] array = userCards;
			int num = 0;
			long num2 = 0L;
			while (num < array.Length)
			{
				RecommendData recommendData = new RecommendData();
				MasterCard masterCard = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterCard(userCards[(nint)num2].cardId);
				MasterGameCharacter masterGameCharacter = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterGameCharacter(masterCard.characterId);
				if (!leaderCheckBox.Toggle.isOn || masterCard.characterId != leaderCharacterId)
				{
					recommendData.CardId = userCards[(nint)num2].cardId;
					recommendData.CharacterId = masterCard.characterId;
					recommendData.Unit = masterGameCharacter.unit.TryGetEnum<RecommendUnitType>();
					recommendData.Attribute = masterCard.attr.TryGetEnum<RecommendAttributeType>();
					recommendData.EventBonusAttribute = masterCard.attr.TryGetEnum<CardAttributeType>();
					recommendData.SupportUnit = masterCard.supportUnit.TryGetEnum<UnitType>();
					int totalPower = CardUtility.GetTotalPower(masterCard, userCards[(nint)num2], includedBuff: true, multiUnitEval, fixtureBonusLimitRate);
					UnitType unitType = recommendData.SupportUnit;
					recommendData.TotalPower = totalPower;
					if (unitType == UnitType.none)
					{
						unitType = masterGameCharacter.UnitType;
					}
					recommendData.GameCharacterUnitId = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterGameCharacterUnit(recommendData.CharacterId, unitType).id;
					UserCard userCard = CardUtility.GetUserCard(masterCard);
					
					recommendDatas.Add(recommendData);
				}
				array = userCards;
				num2 = (uint)(num + 1);
				num++;
			}
			await global::Cysharp.Threading.Tasks.UniTask.Yield();
			return recommendDatas;
		}

		private CardUtility.MultiUnitBonusEvaluation GetMultiUnitBonusEvaluation()
		{
			RecommendUnitType recommendUnitType = currentRecommendUnitType;
			if (recommendUnitType != RecommendUnitType.event_type && recommendUnitType != RecommendUnitType.recommend)
			{
				return CardUtility.MultiUnitBonusEvaluation.ForceOff;
			}
			return CardUtility.MultiUnitBonusEvaluation.ForceOn;
		}

		private async global::Cysharp.Threading.Tasks.UniTask<global::System.Collections.Generic.List<global::Sekai.RecommendedDeckOrganizationDialog.RecommendData>> GetBestMembersAsync(global::System.Collections.Generic.List<global::Sekai.RecommendedDeckOrganizationDialog.RecommendData> entries, RecommendUnitType recommendUnitType, RecommendAttributeType recommendAttributeType, global::System.Collections.Generic.HashSet<int> ignoreCharacterId)
		{
			global::System.Collections.Generic.List<global::Sekai.RecommendedDeckOrganizationDialog.RecommendData> bestMembers = new global::System.Collections.Generic.List<global::Sekai.RecommendedDeckOrganizationDialog.RecommendData>(entries.Count);
			global::System.Collections.Generic.List<global::Sekai.RecommendedDeckOrganizationDialog.RecommendData> sourceEntries = new global::System.Collections.Generic.List<global::Sekai.RecommendedDeckOrganizationDialog.RecommendData>(entries);
			await global::Cysharp.Threading.Tasks.UniTask.SwitchToThreadPool();
			sourceEntries.RemoveAll((RecommendData x) => ignoreCharacterId.Contains(x.CharacterId));
			if (recommendAttributeType != RecommendAttributeType.recommend)
			{
				sourceEntries.RemoveAll((RecommendData x) => x.Attribute != recommendAttributeType);
			}
			RecommendUnitType recommendUnitType2 = recommendUnitType;
			if (recommendUnitType2 != RecommendUnitType.recommend && recommendUnitType2 != RecommendUnitType.event_type)
			{
				RecommendUnitType recommendUnitType3 = recommendUnitType;
				UnitType selectedUnitType = (((uint)(recommendUnitType3 + -1) <= 5u) ? ((recommendUnitType3 + -1 == RecommendUnitType.recommend) ? UnitType.piapro : ((recommendUnitType3 + -1 == RecommendUnitType.piapro) ? UnitType.light_sound : ((recommendUnitType3 + -1 == RecommendUnitType.light_sound) ? UnitType.idol : ((recommendUnitType3 + -1 == RecommendUnitType.idol) ? UnitType.street : ((recommendUnitType3 + -1 != RecommendUnitType.street) ? UnitType.school_refusal : UnitType.theme_park))))) : UnitType.none);
				sourceEntries.RemoveAll((RecommendData x) => x.Unit != recommendUnitType && x.SupportUnit != selectedUnitType);
			}
			global::System.Collections.Generic.List<global::Sekai.RecommendedDeckOrganizationDialog.RecommendData> list = sourceEntries;
			while (list.Count > 0)
			{
				RecommendData headEntry = sourceEntries[0];
				global::System.Collections.Generic.List<global::Sekai.RecommendedDeckOrganizationDialog.RecommendData> list2 = sourceEntries.FindAll((RecommendData x) =>
				{
					RecommendData recommendData = headEntry;
					return x.CharacterId == recommendData.CharacterId;
				});
				if (list2.Count >= 1)
				{
					int num = 0;
					while (true)
					{
						sourceEntries.Remove(list2[num]);
						if (num + 1 >= list2.Count)
						{
							break;
						}
						num++;
					}
				}
				global::System.Collections.Generic.List<global::Sekai.RecommendedDeckOrganizationDialog.RecommendData> list3;
				if (recommendUnitType == RecommendUnitType.event_type)
				{
					list2.Sort((RecommendData a, RecommendData b) =>
					{
						float eventBonusRate = b.EventBonusRate;
						float eventBonusRate2 = a.EventBonusRate;
						double num4;
						if (!((eventBonusRate - eventBonusRate2) * 100f >= 0f))
						{
							if ((((double)((eventBonusRate - eventBonusRate2) * 100f) != global::System.Math.Truncate((eventBonusRate - eventBonusRate2) * 100f)) ? ((double)((eventBonusRate - eventBonusRate2) * 100f) - global::System.Math.Truncate((eventBonusRate - eventBonusRate2) * 100f)) : (((double)((eventBonusRate - eventBonusRate2) * 100f) == 0.0) ? ((double)((eventBonusRate - eventBonusRate2) * 100f)) : ((!((double)((eventBonusRate - eventBonusRate2) * 100f) < 0.0)) ? 0.0 : -0.0))) == -0.5)
							{
								double num2 = -1.0;
								double num3 = global::System.Math.Truncate((eventBonusRate - eventBonusRate2) * 100f);
								num4 = (((((num3 != num3) ? 0L : ((!(num3 < 9.223372036854776E+18)) ? long.MaxValue : ((num3 > -9.223372036854776E+18) ? ((long)num3) : long.MinValue))) & 1L) != 0L) ? (global::System.Math.Truncate((eventBonusRate - eventBonusRate2) * 100f) + num2) : global::System.Math.Truncate((eventBonusRate - eventBonusRate2) * 100f));
							}
							else
							{
								num4 = global::System.Math.Ceiling((double)((eventBonusRate - eventBonusRate2) * 100f) + -0.5);
							}
						}
						else if ((((double)((eventBonusRate - eventBonusRate2) * 100f) != global::System.Math.Truncate((eventBonusRate - eventBonusRate2) * 100f)) ? ((double)((eventBonusRate - eventBonusRate2) * 100f) - global::System.Math.Truncate((eventBonusRate - eventBonusRate2) * 100f)) : (((double)((eventBonusRate - eventBonusRate2) * 100f) == 0.0) ? ((double)((eventBonusRate - eventBonusRate2) * 100f)) : ((!((double)((eventBonusRate - eventBonusRate2) * 100f) < 0.0)) ? 0.0 : -0.0))) == 0.5)
						{
							double num2 = 1.0;
							double num5 = global::System.Math.Truncate((eventBonusRate - eventBonusRate2) * 100f);
							num4 = (((((num5 != num5) ? 0L : ((!(num5 < 9.223372036854776E+18)) ? long.MaxValue : ((num5 > -9.223372036854776E+18) ? ((long)num5) : long.MinValue))) & 1L) != 0L) ? (global::System.Math.Truncate((eventBonusRate - eventBonusRate2) * 100f) + num2) : global::System.Math.Truncate((eventBonusRate - eventBonusRate2) * 100f));
						}
						else
						{
							num4 = global::System.Math.Floor((double)((eventBonusRate - eventBonusRate2) * 100f) + 0.5);
						}
						int result;
						if (num4 == double.PositiveInfinity)
						{
							result = int.MinValue;
						}
						else
						{
							double num6 = num4;
							result = ((num6 == num6) ? ((!(num6 < 2147483648.0)) ? int.MaxValue : ((num6 > -2147483648.0) ? ((int)num6) : int.MinValue)) : 0);
						}
						return result;
					});
					RecommendData mostHighCharacter = list2[0];
					list3 = list2.FindAll((RecommendData x) =>
					{
						RecommendData recommendData = mostHighCharacter;
						return x.EventBonusRate >= recommendData.EventBonusRate;
					});
				}
				else
				{
					list2.Sort((RecommendData a, RecommendData b) => b.TotalPower - a.TotalPower);
					RecommendData mostHighCharacter2 = list2[0];
					list3 = list2.FindAll((RecommendData x) =>
					{
						RecommendData recommendData = mostHighCharacter2;
						return x.TotalPower >= recommendData.TotalPower;
					});
				}
				list3.Sort((RecommendData a, RecommendData b) => b.TotalPower - a.TotalPower);
				bestMembers.Add(list3[0]);
				list = sourceEntries;
			}
			await global::Cysharp.Threading.Tasks.UniTask.Yield();
			return bestMembers;
		}

		private static UnitType ConvertUnitType(RecommendUnitType source)
		{
			if ((uint)(source + -1) <= 5u)
			{
				return (source + -1 == RecommendUnitType.recommend) ? UnitType.piapro : ((source + -1 == RecommendUnitType.piapro) ? UnitType.light_sound : ((source + -1 == RecommendUnitType.light_sound) ? UnitType.idol : ((source + -1 == RecommendUnitType.idol) ? UnitType.street : ((source + -1 != RecommendUnitType.street) ? UnitType.school_refusal : UnitType.theme_park))));
			}
			return UnitType.none;
		}

		private void OnUnitSelectedIndexChanged(int index)
		{
			RecommendUnitType recommendUnitType = index.TryGetEnum<RecommendUnitType>();
			if (recommendUnitType != currentRecommendUnitType)
			{
				currentRecommendUnitType = recommendUnitType;
			}
		}

		private void OnAttributeSelectedIndexChanged(int index)
		{
			RecommendAttributeType recommendAttributeType = index.TryGetEnum<RecommendAttributeType>();
			if (recommendAttributeType != currentRecommendAttributeType)
			{
				currentRecommendAttributeType = recommendAttributeType;
			}
		}
	}
}
