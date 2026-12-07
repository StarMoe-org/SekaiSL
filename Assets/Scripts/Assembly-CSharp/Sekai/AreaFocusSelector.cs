using System;
using System.Collections.Generic;
using System.Linq;
using CP;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace Sekai
{
	public class AreaFocusSelector
	{
		public async global::Cysharp.Threading.Tasks.UniTask<int> GetBootArea(global::System.Collections.Generic.Dictionary<int, global::Sekai.UserArea> userAreaMap, AreaTimeType areaTimeType)
		{
			int result;
			MasterShop masterShop;
			try
			{
				int bootAreaId = 1;
				{
					UserDeckModel userDeckModel = new UserDeckModel(global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.Information.userGamedata.deck);
					global::System.Collections.Generic.HashSet<int> mainDeckUnreadAreaIds = new global::System.Collections.Generic.HashSet<int>();
					global::System.Collections.Generic.HashSet<int> mainDeckAlreadyReadIds = new global::System.Collections.Generic.HashSet<int>();
					global::System.Collections.Generic.HashSet<int> unreadAreaIds = new global::System.Collections.Generic.HashSet<int>();
					global::System.Collections.Generic.HashSet<int> alreadyReadAreaIds = new global::System.Collections.Generic.HashSet<int>();
					global::System.Collections.Generic.HashSet<int> hashSet = new global::System.Collections.Generic.HashSet<int>();
					foreach (UserArea value in userAreaMap.Values)
					{
						if (value.actionSets == null)
						{
							continue;
						}
						MasterArea masterArea = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterArea(value.areaId);
						if (masterArea == null || value.userAreaStatus.status == "unreleased" || (AreaUtility.IsLimitedArea(masterArea.id) && !TimeUtility.IsWithinCurrentTime(masterArea.startAt, masterArea.endAt)))
						{
							continue;
						}
						UserActionSet[] actionSets = value.actionSets;
						if (actionSets.Length < 1)
						{
							continue;
						}
						long num = 0L;
						int num2 = 0;
						while (true)
						{
							UserActionSet userActionSet = actionSets[(nint)num];
							MasterActionSet masterActionSet = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterActionSet(userActionSet.id);
							if (masterActionSet != null && !string.IsNullOrEmpty(masterActionSet.scenarioId) && AreaUtility.IsMatchAreaTimeType(masterActionSet, areaTimeType))
							{
								if (userActionSet.status == "unread")
								{
									if (masterActionSet.actionSetType == "limited")
									{
										hashSet.Add(value.areaId);
									}
									unreadAreaIds.Add(value.areaId);
									int[] characterIds = masterActionSet.characterIds;
									if (characterIds.Length >= 1)
									{
										long num3 = 0L;
										while (true)
										{
											int id = characterIds[(nint)num3];
											if (!userDeckModel.IsContainsCharacter(global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterCharacter2D(id)))
											{
												if (num3 + 1L >= characterIds.Length)
												{
													break;
												}
												num3++;
												continue;
											}
											mainDeckUnreadAreaIds.Add(value.areaId);
											break;
										}
									}
								}
								else
								{
									if (!alreadyReadAreaIds.Contains(value.areaId))
									{
										alreadyReadAreaIds.Add(value.areaId);
									}
									int[] characterIds2 = masterActionSet.characterIds;
									if (characterIds2.Length >= 1)
									{
										long num4 = 0L;
										while (true)
										{
											int id2 = characterIds2[(nint)num4];
											if (!userDeckModel.IsContainsCharacter(global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterCharacter2D(id2)))
											{
												if (num4 + 1L >= characterIds2.Length)
												{
													break;
												}
												num4++;
												continue;
											}
											mainDeckAlreadyReadIds.Add(value.areaId);
											break;
										}
									}
								}
							}
							if (num2 + 1 >= actionSets.Length)
							{
								break;
							}
							num = (uint)(num2 + 1);
							num2++;
						}
					}
					MasterSpecialStory masterSpecialStoryByCurrentTime = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterSpecialStoryByCurrentTime();
					if (masterSpecialStoryByCurrentTime != null)
					{
						MasterSpecialStoryEpisode masterSpecialStoryEpisodeBySpecialStory = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterSpecialStoryEpisodeBySpecialStory(masterSpecialStoryByCurrentTime.id);
						
					}
					if (unreadAreaIds.Where(AreaUtility.IsLimitedArea).Any())
					{
						global::System.Collections.Generic.List<int> list = unreadAreaIds.Where(AreaUtility.IsLimitedArea).ToList();
						result = list[UnityEngine.Random.Range(0, list.Count)];
						return result;
					}
					if (hashSet.Count >= 1)
					{
						global::System.Collections.Generic.List<int> list2 = hashSet.ToList();
						result = list2[UnityEngine.Random.Range(0, list2.Count)];
						return result;
					}
					
				}
			}
			catch (global::System.Exception exception)
			{
				global::CP.LogUtility.LogException(exception);
			}
			result = 1;
			return result;
			IL_0f4a:
			result = masterShop.areaId;
			return result;
		}

		public global::System.Collections.Generic.List<global::UnityEngine.Transform> GetForcusCandidate(ActionSetController actionSetController, AreaTimeType areaTimeType)
		{
			global::System.Collections.Generic.List<global::UnityEngine.Transform> list;
			global::System.Collections.Generic.List<global::UnityEngine.Transform> list4;
			try
			{
				global::System.Collections.Generic.List<int> mainDeckCharacterIds = DeckUtility.GetMainDeckCharacterIds();
				list = new global::System.Collections.Generic.List<global::UnityEngine.Transform>();
				global::System.Collections.Generic.List<global::UnityEngine.Transform> list2 = new global::System.Collections.Generic.List<global::UnityEngine.Transform>();
				global::System.Collections.Generic.List<global::UnityEngine.Transform> list3 = new global::System.Collections.Generic.List<global::UnityEngine.Transform>();
				list4 = new global::System.Collections.Generic.List<global::UnityEngine.Transform>();
				foreach (ActionSetPlayer value in actionSetController.CurrentPlayers.Values)
				{
					MasterActionSet masterActionSet = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterActionSet(value.Data.ActionSetId);
					if (string.IsNullOrEmpty(masterActionSet.scenarioId))
					{
						continue;
					}
					if (AreaUtility.IsMatchAreaTimeType(masterActionSet, areaTimeType))
					{
						if (value.UserActionSet.status == "unread")
						{
							foreach (ActionSetDetailPlayer detailPlayer in value.DetailPlayers)
							{
								if (mainDeckCharacterIds.Contains(detailPlayer.Chara.CharacterId))
								{
									list.Add(detailPlayer.Chara.transform);
								}
								list3.Add(detailPlayer.Chara.transform);
							}
							continue;
						}
						foreach (ActionSetDetailPlayer detailPlayer2 in value.DetailPlayers)
						{
							if (mainDeckCharacterIds.Contains(detailPlayer2.Chara.CharacterId))
							{
								list2.Add(detailPlayer2.Chara.transform);
							}
							list4.Add(detailPlayer2.Chara.transform);
						}
					}
					else
					{
						global::UnityEngine.Debug.LogError($"not match time type. MasterActionSet.id: {masterActionSet.id} areaTimeType: {areaTimeType}");
					}
				}
				if (list.Count < 1)
				{
					if (list3.Count >= 1)
					{
						list = list3;
					}
					else
					{
						if (list2.Count < 1)
						{
							goto IL_04a9;
						}
						list = list2;
					}
				}
			}
			catch (global::System.Exception exception)
			{
				global::CP.LogUtility.LogException(exception);
				list = null;
				return list;
			}
			return list;
			IL_04a9:
			if (list4.Count <= 0)
			{
				list = null;
				return list;
			}
			list = list4;
			return list;
		}

		public global::UnityEngine.Transform GetForcusShop(ActionSetController actionSetController, int shopId)
		{
			bool flag;
			global::UnityEngine.Transform result;
			int num2;
			try
			{
				int num = shopId;
				string text = num.ToString();
				if (num != 0)
				{
					using (global::System.Collections.Generic.Dictionary<int, global::Sekai.ActionSetPlayer>.ValueCollection.Enumerator enumerator = actionSetController.CurrentPlayers.Values.GetEnumerator())
					{
						while (true)
						{
							if (!enumerator.MoveNext())
							{
								flag = false;
								result = null;
								break;
							}
							ActionSetPlayer current = enumerator.Current;
							if (current.Data.Details[0].Reaction == ActionSetDetail.ReactionType.Shop && current.Data.Details[0].ReactionTypeBelongId == text)
							{
								global::System.Collections.Generic.List<global::Sekai.ActionSetDetailPlayer> detailPlayers = current.DetailPlayers;
								if (detailPlayers != null)
								{
									result = detailPlayers[0].Chara.transform;
									flag = true;
									break;
								}
							}
						}
					}
					goto IL_036e;
				}
				global::System.Collections.Generic.Dictionary<int, global::Sekai.ActionSetPlayer>.ValueCollection.Enumerator enumerator2 = actionSetController.CurrentPlayers.Values.GetEnumerator();
				global::System.Exception ex2;
				while (true)
				{
					try
					{
						if (enumerator2.MoveNext())
						{
							if (enumerator2.Current.Data.Details[0].Reaction != ActionSetDetail.ReactionType.Shop)
							{
								continue;
							}
							global::System.Collections.Generic.List<global::Sekai.ActionSetDetailPlayer> detailPlayers2 = enumerator2.Current.DetailPlayers;
							if (detailPlayers2 == null)
							{
								continue;
							}
							result = detailPlayers2[0].Chara.transform;
							goto IL_0304;
						}
					}
					catch (global::System.Exception ex)
					{
						ex2 = ex;
						num2 = 0;
						result = null;
						break;
					}
					ex2 = null;
					num2 = 6;
					result = null;
					break;
					IL_0304:
					ex2 = null;
					num2 = 5;
					break;
				}
				enumerator2.Dispose();
				if (ex2 != null)
				{
					throw ex2;
				}
			}
			catch (global::System.Exception exception)
			{
				global::CP.LogUtility.LogException(exception);
				result = null;
				return result;
			}
			if (num2 != 5)
			{
				result = null;
				return result;
			}
			return result;
			IL_036e:
			if (flag)
			{
				return result;
			}
			result = null;
			return result;
		}

		public bool ExitsActionSet(global::System.Collections.Generic.Dictionary<int, global::Sekai.UserArea> userAreaMap, int areaId, bool existsScenarioOnly)
		{
			if (userAreaMap != null)
			{
				if (!userAreaMap.ContainsKey(areaId))
				{
					return false;
				}
				return ExitsActionSet(userAreaMap[areaId], existsScenarioOnly);
			}
			return false;
		}

		public bool ExitsActionSet(UserArea userArea, bool existsScenarioOnly)
		{
			if (userArea != null)
			{
				UserActionSet[] actionSets = userArea.actionSets;
				if (actionSets == null)
				{
					return false;
				}
				int num = actionSets.Length;
				if (existsScenarioOnly)
				{
					if (num < 1)
					{
						return false;
					}
					long num2 = 0L;
					int num3 = 0;
					while (true)
					{
						UserActionSet userActionSet = actionSets[(nint)num2];
						MasterActionSet masterActionSet = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterActionSet(userActionSet.id);
						if (masterActionSet != null && masterActionSet.ExistsScenario)
						{
							return true;
						}
						if (num3 + 1 >= actionSets.Length)
						{
							break;
						}
						num2++;
						num3++;
					}
					return false;
				}
				return num != 0;
			}
			return false;
		}

		public int ChooseActionSetAreaRandom(global::System.Collections.Generic.Dictionary<int, global::Sekai.UserArea> userAreaMap, bool existsScenarioOnly = true)
		{
			global::System.Collections.Generic.List<int> list = new global::System.Collections.Generic.List<int>();
			foreach (UserArea value in userAreaMap.Values)
			{
				if (ExitsActionSet(value, existsScenarioOnly))
				{
					list.Add(value.areaId);
				}
			}
			int count = list.Count;
			if (count > 0)
			{
				return list[UnityEngine.Random.Range(0, count)];
			}
			return 1;
		}
	}
}
