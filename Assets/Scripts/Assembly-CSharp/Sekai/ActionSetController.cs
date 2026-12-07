using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using CP;
using Sekai.ApiData;
using UnityEngine;

namespace Sekai
{
	public class ActionSetController : global::UnityEngine.MonoBehaviour
	{
		public enum ActionSetPlanPlayMode
		{
			Reproduction,
			Blend
		}

		[global::System.Runtime.CompilerServices.CompilerGeneratedAttribute]
		internal sealed class _003C_003Ec__DisplayClass31_0
		{
			public bool isError;

			internal void _003CLoadActionSetAndCharactersAsync_003Eb__0()
			{
				isError = true;
			}

			internal void _003CLoadActionSetAndCharactersAsync_003Eb__1()
			{
				isError = true;
			}
		}

		[global::System.Runtime.CompilerServices.CompilerGeneratedAttribute]
		private sealed class _003CLoadActionSetAndCharacters_003Ed__30 : global::System.Collections.Generic.IEnumerator<object>, global::System.Collections.IEnumerator, global::System.IDisposable
		{
			internal int _003C_003E1__state;

			internal object _003C_003E2__current;

			public ActionSetController _003C_003E4__this;

			public global::System.Collections.Generic.HashSet<string> destroyMobNames;

			public global::System.Collections.Generic.Dictionary<string, global::Sekai.CharacterCacheData> characterCacheMap;

			internal global::System.Collections.Generic.Dictionary<string, bool> _003CcheckCharacterLoad_003E5__2;

			internal global::System.Collections.Generic.List<global::Sekai.UseActionSetPlanData>.Enumerator _003C_003E7__wrap2;

			internal UseActionSetPlanData _003Cplan_003E5__4;

			internal global::System.Collections.Generic.List<global::Sekai.ActionSetDetail>.Enumerator _003C_003E7__wrap4;

			internal string _003CassetBundleName_003E5__6;

			internal CharacterCacheData _003Cchara_003E5__7;

			object global::System.Collections.Generic.IEnumerator<object>.Current
			{
				[global::System.Diagnostics.DebuggerHiddenAttribute]
				get
				{
					return _003C_003E2__current;
				}
			}

			object global::System.Collections.IEnumerator.Current
			{
				[global::System.Diagnostics.DebuggerHiddenAttribute]
				get
				{
					return _003C_003E2__current;
				}
			}

			[global::System.Diagnostics.DebuggerHiddenAttribute]
			public _003CLoadActionSetAndCharacters_003Ed__30(int _003C_003E1__state)
			{
				this._003C_003E1__state = _003C_003E1__state;
			}

			[global::System.Diagnostics.DebuggerHiddenAttribute]
			void global::System.IDisposable.Dispose()
			{
				int num = _003C_003E1__state;
				if ((uint)(num + -1) >= 2u)
				{
					switch (num)
					{
					default:
						return;
					case -4:
						break;
					case -3:
						_003C_003Em__Finally1();
						return;
					}
				}
				try
				{
					_003C_003Em__Finally2();
				}
				finally
				{
					_003C_003Em__Finally1();
				}
			}

			public bool MoveNext()
			{
				try
				{
					int num = _003C_003E1__state;
					ActionSetController actionSetController = _003C_003E4__this;
					if (num != 2)
					{
						if (num != 1)
						{
							if (num != 0)
							{
								return false;
							}
							_003C_003E1__state = -1;
							_003CcheckCharacterLoad_003E5__2 = new global::System.Collections.Generic.Dictionary<string, bool>();
							global::System.Collections.Generic.Dictionary<string, bool> dictionary = new global::System.Collections.Generic.Dictionary<string, bool>();
							global::System.Collections.Generic.List<global::Sekai.UseActionSetPlanData> list = new global::System.Collections.Generic.List<global::Sekai.UseActionSetPlanData>();
							global::System.Collections.Generic.Queue<global::Sekai.UseActionSetPlanData> loadQueue = actionSetController.loadQueue;
							while (loadQueue.Count > 0)
							{
								UseActionSetPlanData useActionSetPlanData = loadQueue.Dequeue();
								MasterActionSet masterActionSet = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterActionSet(useActionSetPlanData.ActionSetId);
								string actionSetName = AssetBundleNames.GetActionSetName(useActionSetPlanData.ActionSetId);
								string scriptId = masterActionSet.scriptId;
								useActionSetPlanData.Data = global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.LoadAssetBundle(actionSetName).LoadResource<ActionSetData>(scriptId + ".asset");
								if (useActionSetPlanData.Data == null)
								{
									global::CP.LogUtility.LogErrorNoPrefix("[LoadActionSetAndCharacters]actionset load error:{0}", scriptId);
									actionSetController.RemovePlan(useActionSetPlanData.ActionSetId);
								}
								else
								{
									useActionSetPlanData.Data.ActionSetId = useActionSetPlanData.ActionSetId;
									if (!dictionary.ContainsKey(actionSetName))
									{
										dictionary.Add(actionSetName, value: true);
									}
									list.Add(useActionSetPlanData);
								}
								loadQueue = actionSetController.loadQueue;
							}
							foreach (string key in dictionary.Keys)
							{
								global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.DisposeImmediate(key);
							}
							dictionary.Clear();
							_003C_003E7__wrap2 = list.GetEnumerator();
							_003C_003E1__state = -3;
							goto IL_0cb1;
						}
						CharacterCacheData characterCacheData = _003Cchara_003E5__7;
						_003C_003E1__state = -4;
						if (characterCacheData.LoadResource())
						{
							_003C_003E2__current = null;
							_003C_003E1__state = 2;
							return true;
						}
						global::CP.LogUtility.LogErrorNoPrefix("[LoadActionSetAndCharacters]spine resource load error:{0}", _003CassetBundleName_003E5__6);
						actionSetController.RemovePlan(_003Cplan_003E5__4.ActionSetId);
						goto IL_0c7a;
					}
					global::System.Collections.Generic.Dictionary<string, bool> dictionary2 = _003CcheckCharacterLoad_003E5__2;
					_003C_003E1__state = -4;
					dictionary2.Add(_003CassetBundleName_003E5__6, value: true);
					_003Cchara_003E5__7 = null;
					_003CassetBundleName_003E5__6 = null;
					goto IL_073e;
					IL_0cb1:
					if (_003C_003E7__wrap2.MoveNext())
					{
						_003Cplan_003E5__4 = ((global::System.Collections.Generic.List<global::Sekai.UseActionSetPlanData>.Enumerator)_003C_003E7__wrap2).Current;
						_003C_003E7__wrap4 = _003Cplan_003E5__4.Data.Details.GetEnumerator();
						_003C_003E1__state = -4;
						goto IL_073e;
					}
					_003C_003Em__Finally1();
					global::System.Collections.Generic.Dictionary<string, bool> dictionary3 = _003CcheckCharacterLoad_003E5__2;
					_003C_003E7__wrap2 = default;
					dictionary3.Clear();
					_003CcheckCharacterLoad_003E5__2 = null;
					return false;
					IL_0c7a:
					_003C_003Em__Finally2();
					_003Cplan_003E5__4 = null;
					_003C_003E7__wrap4 = default;
					goto IL_0cb1;
					IL_073e:
					while (_003C_003E7__wrap4.MoveNext())
					{
						_003CassetBundleName_003E5__6 = string.Empty;
						ActionSetDetail current2 = ((global::System.Collections.Generic.List<global::Sekai.ActionSetDetail>.Enumerator)_003C_003E7__wrap4).Current;
						MasterCharacter2D masterCharacter2D = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterCharacter2D(current2.AreaCharacterId);
						if (masterCharacter2D != null)
						{
							Character2DModel character2D = new Character2DModel(masterCharacter2D);
							global::Sekai.ApiData.MasterCostume2d masterCostume2d = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterCostume2d(masterCharacter2D.id, current2.Costume2dGroupId, AreaController.AreaServerTime);
							if (masterCostume2d == null)
							{
								global::UnityEngine.Debug.Log("costume2Dが取得できません " + masterCharacter2D.id + " " + current2.Costume2dGroupId);
								continue;
							}
							_003CassetBundleName_003E5__6 = masterCostume2d.spineAssetbundleName;
							if (string.IsNullOrEmpty(_003CassetBundleName_003E5__6))
							{
								continue;
							}
							if (!CharacterUtility.IsEnabledFlipDisplay(character2D) && current2.InitDirection == AreaObjectCharacter.CharacterDirection.Right)
							{
								_003CassetBundleName_003E5__6 += "_r";
							}
						}
						if (destroyMobNames.Contains(_003CassetBundleName_003E5__6))
						{
							bool flag = destroyMobNames.Remove(_003CassetBundleName_003E5__6);
						}
						if (_003CcheckCharacterLoad_003E5__2.ContainsKey(_003CassetBundleName_003E5__6))
						{
							_003CassetBundleName_003E5__6 = null;
							goto IL_073e;
						}
						_003Cchara_003E5__7 = AreaController.GetResourceCache(characterCacheMap, _003CassetBundleName_003E5__6);
						if (_003Cchara_003E5__7.LoadBundle())
						{
							_003C_003E2__current = null;
							_003C_003E1__state = 1;
							return true;
						}
						global::CP.LogUtility.LogErrorNoPrefix("[LoadActionSetAndCharacters]spine resource load error:{0}", _003CassetBundleName_003E5__6);
						actionSetController.RemovePlan(_003Cplan_003E5__4.ActionSetId);
						goto IL_0c7a;
					}
					goto IL_0c7a;
				}
				catch
				{
					//try-fault
					((global::System.IDisposable)this).Dispose();
					throw;
				}
			}

			internal void _003C_003Em__Finally1()
			{
				_003C_003E1__state = -1;
				_003C_003E7__wrap2.Dispose();
			}

			internal void _003C_003Em__Finally2()
			{
				_003C_003E1__state = -3;
				_003C_003E7__wrap4.Dispose();
			}

			[global::System.Diagnostics.DebuggerHiddenAttribute]
			void global::System.Collections.IEnumerator.Reset()
			{
				throw new global::System.NotSupportedException();
			}
		}

		[global::System.Runtime.CompilerServices.CompilerGeneratedAttribute]
		private sealed class _003CLoadActionSetAndCharactersAsync_003Ed__31 : global::System.Collections.Generic.IEnumerator<object>, global::System.Collections.IEnumerator, global::System.IDisposable
		{
			internal int _003C_003E1__state;

			internal object _003C_003E2__current;

			public ActionSetController _003C_003E4__this;

			public global::System.Collections.Generic.HashSet<string> destroyMobNames;

			public global::System.Collections.Generic.Dictionary<string, global::Sekai.CharacterCacheData> characterCacheMap;

			internal _003C_003Ec__DisplayClass31_0 _003C_003E8__1;

			internal global::System.Collections.Generic.Dictionary<string, bool> _003CcheckCharacterLoad_003E5__2;

			internal global::System.Collections.Generic.List<global::Sekai.UseActionSetPlanData>.Enumerator _003C_003E7__wrap2;

			internal UseActionSetPlanData _003Cplan_003E5__4;

			internal global::System.Collections.Generic.List<global::Sekai.ActionSetDetail>.Enumerator _003C_003E7__wrap4;

			internal string _003CassetBundleName_003E5__6;

			internal CharacterCacheData _003Cchara_003E5__7;

			object global::System.Collections.Generic.IEnumerator<object>.Current
			{
				[global::System.Diagnostics.DebuggerHiddenAttribute]
				get
				{
					return _003C_003E2__current;
				}
			}

			object global::System.Collections.IEnumerator.Current
			{
				[global::System.Diagnostics.DebuggerHiddenAttribute]
				get
				{
					return _003C_003E2__current;
				}
			}

			[global::System.Diagnostics.DebuggerHiddenAttribute]
			public _003CLoadActionSetAndCharactersAsync_003Ed__31(int _003C_003E1__state)
			{
				this._003C_003E1__state = _003C_003E1__state;
			}

			[global::System.Diagnostics.DebuggerHiddenAttribute]
			void global::System.IDisposable.Dispose()
			{
				int num = _003C_003E1__state;
				if ((uint)(num + -1) >= 2u)
				{
					switch (num)
					{
					default:
						return;
					case -4:
						break;
					case -3:
						_003C_003Em__Finally1();
						return;
					}
				}
				try
				{
					_003C_003Em__Finally2();
				}
				finally
				{
					_003C_003Em__Finally1();
				}
			}

			public bool MoveNext()
			{
				try
				{
					int num = _003C_003E1__state;
					ActionSetController actionSetController = _003C_003E4__this;
					if (num != 2)
					{
						if (num != 1)
						{
							if (num != 0)
							{
								return false;
							}
							_003C_003E1__state = -1;
							_003CcheckCharacterLoad_003E5__2 = new global::System.Collections.Generic.Dictionary<string, bool>();
							global::System.Collections.Generic.Dictionary<string, bool> dictionary = new global::System.Collections.Generic.Dictionary<string, bool>();
							global::System.Collections.Generic.List<global::Sekai.UseActionSetPlanData> list = new global::System.Collections.Generic.List<global::Sekai.UseActionSetPlanData>();
							global::System.Collections.Generic.Queue<global::Sekai.UseActionSetPlanData> loadQueue = actionSetController.loadQueue;
							while (loadQueue.Count > 0)
							{
								UseActionSetPlanData useActionSetPlanData = loadQueue.Dequeue();
								MasterActionSet masterActionSet = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterActionSet(useActionSetPlanData.ActionSetId);
								string actionSetName = AssetBundleNames.GetActionSetName(useActionSetPlanData.ActionSetId);
								string scriptId = masterActionSet.scriptId;
								AssetBundleLoader assetBundleLoader = global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.LoadAssetBundle(actionSetName);
								ActionSetData data;
								if (assetBundleLoader.AssetBundleLoadState == AssetLoader.LoadState.Done)
								{
									useActionSetPlanData.Data = assetBundleLoader.LoadResource<ActionSetData>(scriptId);
									data = useActionSetPlanData.Data;
									data.ActionSetId = useActionSetPlanData.ActionSetId;
								}
								else
								{
									useActionSetPlanData.Data = null;
									data = useActionSetPlanData.Data;
								}
								if (data == null)
								{
									global::CP.LogUtility.LogErrorNoPrefix("[LoadActionSetAndCharacters]actionset load error:{0}", scriptId);
									actionSetController.RemovePlan(useActionSetPlanData.ActionSetId);
								}
								else
								{
									if (!dictionary.ContainsKey(actionSetName))
									{
										dictionary.Add(actionSetName, value: true);
									}
									list.Add(useActionSetPlanData);
								}
								loadQueue = actionSetController.loadQueue;
							}
							foreach (string key in dictionary.Keys)
							{
								global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.DisposeImmediate(key);
							}
							dictionary.Clear();
							_003C_003E7__wrap2 = list.GetEnumerator();
							_003C_003E1__state = -3;
							goto IL_0e28;
						}
						_003C_003Ec__DisplayClass31_0 CS_0024_003C_003E8__locals5 = _003C_003E8__1;
						_003C_003E1__state = -4;
						if (!CS_0024_003C_003E8__locals5.isError)
						{
							CS_0024_003C_003E8__locals5.isError = false;
							_003C_003E2__current = actionSetController.StartCoroutine(_003Cchara_003E5__7.LoadResourceAsync(actionSetController, () =>
							{
								CS_0024_003C_003E8__locals5.isError = true;
							}));
							_003C_003E1__state = 2;
							return true;
						}
						global::CP.LogUtility.LogErrorNoPrefix("[LoadActionSetAndCharacters]spine resource load error:{0}", _003CassetBundleName_003E5__6);
						actionSetController.RemovePlan(_003Cplan_003E5__4.ActionSetId);
					}
					else
					{
						_003C_003Ec__DisplayClass31_0 obj = _003C_003E8__1;
						_003C_003E1__state = -4;
						if (!obj.isError)
						{
							_003CcheckCharacterLoad_003E5__2.Add(_003CassetBundleName_003E5__6, value: true);
							_003C_003E8__1 = null;
							_003Cchara_003E5__7 = null;
							_003CassetBundleName_003E5__6 = null;
							goto IL_0930;
						}
						global::CP.LogUtility.LogErrorNoPrefix("[LoadActionSetAndCharacters]spine resource load error:{0}", _003CassetBundleName_003E5__6);
						actionSetController.RemovePlan(_003Cplan_003E5__4.ActionSetId);
					}
					goto IL_0df1;
					IL_0930:
					while (_003C_003E7__wrap4.MoveNext())
					{
						_003CassetBundleName_003E5__6 = string.Empty;
						ActionSetDetail current2 = ((global::System.Collections.Generic.List<global::Sekai.ActionSetDetail>.Enumerator)_003C_003E7__wrap4).Current;
						MasterCharacter2D masterCharacter2D = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterCharacter2D(current2.AreaCharacterId);
						if (masterCharacter2D != null)
						{
							Character2DModel character2D = new Character2DModel(masterCharacter2D);
							global::Sekai.ApiData.MasterCostume2d masterCostume2d = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterCostume2d(masterCharacter2D.id, current2.Costume2dGroupId, AreaController.AreaServerTime);
							if (masterCostume2d == null)
							{
								global::UnityEngine.Debug.Log("costume2Dが取得できません " + masterCharacter2D.id + " " + current2.Costume2dGroupId);
								continue;
							}
							_003CassetBundleName_003E5__6 = masterCostume2d.spineAssetbundleName;
							if (string.IsNullOrEmpty(_003CassetBundleName_003E5__6))
							{
								continue;
							}
							if (!CharacterUtility.IsEnabledFlipDisplay(character2D) && current2.InitDirection == AreaObjectCharacter.CharacterDirection.Right)
							{
								_003CassetBundleName_003E5__6 += "_r";
							}
						}
						if (destroyMobNames.Contains(_003CassetBundleName_003E5__6))
						{
							bool flag = destroyMobNames.Remove(_003CassetBundleName_003E5__6);
						}
						if (_003CcheckCharacterLoad_003E5__2.ContainsKey(_003CassetBundleName_003E5__6))
						{
							_003CassetBundleName_003E5__6 = null;
							goto IL_0930;
						}
						_003C_003E8__1 = new _003C_003Ec__DisplayClass31_0();
						_003Cchara_003E5__7 = AreaController.GetResourceCache(characterCacheMap, _003CassetBundleName_003E5__6);
						_003C_003Ec__DisplayClass31_0 CS_0024_003C_003E8__locals6 = _003C_003E8__1;
						CS_0024_003C_003E8__locals6.isError = false;
						_003C_003E2__current = actionSetController.StartCoroutine(_003Cchara_003E5__7.LoadBundleAsync(actionSetController, () =>
						{
							CS_0024_003C_003E8__locals6.isError = true;
						}));
						_003C_003E1__state = 1;
						return true;
					}
					IL_0df1:
					_003C_003Em__Finally2();
					_003Cplan_003E5__4 = null;
					_003C_003E7__wrap4 = default;
					IL_0e28:
					if (_003C_003E7__wrap2.MoveNext())
					{
						_003Cplan_003E5__4 = ((global::System.Collections.Generic.List<global::Sekai.UseActionSetPlanData>.Enumerator)_003C_003E7__wrap2).Current;
						_003C_003E7__wrap4 = _003Cplan_003E5__4.Data.Details.GetEnumerator();
						_003C_003E1__state = -4;
						goto IL_0930;
					}
					_003C_003Em__Finally1();
					global::System.Collections.Generic.Dictionary<string, bool> dictionary2 = _003CcheckCharacterLoad_003E5__2;
					_003C_003E7__wrap2 = default;
					dictionary2.Clear();
					_003CcheckCharacterLoad_003E5__2 = null;
					return false;
				}
				catch
				{
					//try-fault
					((global::System.IDisposable)this).Dispose();
					throw;
				}
			}

			internal void _003C_003Em__Finally1()
			{
				_003C_003E1__state = -1;
				_003C_003E7__wrap2.Dispose();
			}

			internal void _003C_003Em__Finally2()
			{
				_003C_003E1__state = -3;
				_003C_003E7__wrap4.Dispose();
			}

			[global::System.Diagnostics.DebuggerHiddenAttribute]
			void global::System.Collections.IEnumerator.Reset()
			{
				throw new global::System.NotSupportedException();
			}
		}

		private global::System.Collections.Generic.List<global::Sekai.UseActionSetPlanData> plans;

		private global::System.Collections.Generic.Dictionary<int, global::Sekai.AreaClock.ClockEventHandler> clockEvents;

		private global::System.Collections.Generic.Queue<global::Sekai.UseActionSetPlanData> loadQueue;

		private global::System.Collections.Generic.Dictionary<int, global::Sekai.ActionSetPlayer> currentPlayer;

		private AreaClock areaClock;

		private AreaController areaController;

		private AreaController.InstantiateCharacterMethod instantiaceCharacter;

		public AreaClock AreaClock => areaClock;

		public global::System.Collections.Generic.Dictionary<int, global::Sekai.ActionSetPlayer> CurrentPlayers => currentPlayer;

		public global::System.Collections.Generic.List<global::Sekai.UseActionSetPlanData> Plans => plans;

		public global::System.Collections.Generic.Queue<global::Sekai.UseActionSetPlanData> LoadQueue => loadQueue;

		public AreaController RefMapController => areaController;

		public static int ConvertTimeValue(int hourValue, int minuteValue)
		{
			return minuteValue + hourValue * 100;
		}

		public void CleanPlans()
		{
			foreach (UseActionSetPlanData plan in plans)
			{
				if (plan.Data != null)
				{
					global::UnityEngine.Resources.UnloadAsset(plan.Data);
				}
			}
			global::System.Collections.Generic.List<global::Sekai.UseActionSetPlanData> list = plans;
			int count = list.Count;
			list.Clear();
			clockEvents.Clear();
			loadQueue.Clear();
		}

		public void DestroyCurrentPlayer()
		{
			foreach (ActionSetPlayer value in currentPlayer.Values)
			{
				ActionSetPlayer player = value;
				if (player.Data != null && plans.All((UseActionSetPlanData plan) =>
				{
					ActionSetPlayer actionSetPlayer = player;
					return plan.Data != actionSetPlayer.Data;
				}))
				{
					global::UnityEngine.Resources.UnloadAsset(player.Data);
				}
			}
			currentPlayer.Clear();
		}

		public void UnloadAll()
		{
			CleanPlans();
			DestroyCurrentPlayer();
		}

		public void Init(AreaController areaController, AreaClock areaClock, AreaController.InstantiateCharacterMethod instantiaceCharacter)
		{
			plans = new global::System.Collections.Generic.List<global::Sekai.UseActionSetPlanData>();
			loadQueue = new global::System.Collections.Generic.Queue<global::Sekai.UseActionSetPlanData>();
			currentPlayer = new global::System.Collections.Generic.Dictionary<int, global::Sekai.ActionSetPlayer>();
			clockEvents = new global::System.Collections.Generic.Dictionary<int, global::Sekai.AreaClock.ClockEventHandler>();
			this.areaClock = areaClock;
			this.areaController = areaController;
			this.instantiaceCharacter = instantiaceCharacter;
		}

		public void AddPlans(UserActionSet[] actionSets, int areaId, AreaTimeType areaTimeType)
		{
			if (actionSets == null)
			{
				return;
			}
			int num = actionSets.Length;
			if (num == 0 || num < 1)
			{
				return;
			}
			long num2 = 0L;
			int num3 = 0;
			while (true)
			{
				UserActionSet userActionSet = actionSets[(nint)num2];
				MasterActionSet masterActionSet = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterActionSet(userActionSet.id);
				if (masterActionSet != null)
				{
					if (AreaUtility.IsMatchAreaTimeType(masterActionSet, areaTimeType) && !ExistsActionSetPlan(userActionSet.id))
					{
						UseActionSetPlanData useActionSetPlanData = new UseActionSetPlanData();
						useActionSetPlanData.ActionSetId = userActionSet.id;
						useActionSetPlanData.UserActionSet = userActionSet;
						useActionSetPlanData.AreaId = areaId;
						useActionSetPlanData.TimeFrom = new TimeHourMinute(0, 0);
						useActionSetPlanData.TimeTo = new TimeHourMinute(23, 59);
						plans.Add(useActionSetPlanData);
						TimeHourMinute timeFrom = useActionSetPlanData.TimeFrom;
						RegisterArraivalEvent(timeFrom.Hour, timeFrom.Minute);
						loadQueue.Enqueue(useActionSetPlanData);
					}
				}
				else
				{
					global::UnityEngine.Debug.LogError($"master action set is null {userActionSet.id}");
				}
				if (num3 + 1 >= actionSets.Length)
				{
					break;
				}
				num2++;
				num3++;
			}
		}

		private void RegisterArraivalEvent(int arrivaiHour, int arrivaiMinute)
		{
			if (!clockEvents.ContainsKey(arrivaiMinute + arrivaiHour * 100))
			{
				clockEvents.Add(arrivaiMinute + arrivaiHour * 100, ArrivalActionSetPlanTime);
				areaClock.AddTimeEvent(arrivaiHour, arrivaiMinute, ArrivalActionSetPlanTime);
			}
		}

		private void ArrivalActionSetPlanTime(int mapClockHour, int mapClockMinute)
		{
			if (clockEvents.ContainsKey(mapClockMinute + mapClockHour * 100))
			{
				bool flag = clockEvents.Remove(mapClockMinute + mapClockHour * 100);
				areaClock.RemoveTimeEvent(mapClockHour, mapClockMinute, ArrivalActionSetPlanTime);
			}
			if (!areaController.IsChangingArea)
			{
				PlayPlan(areaController.CurrentAreaId, mapClockHour, mapClockMinute, ActionSetPlanPlayMode.Reproduction);
			}
		}

		private bool ExistsActionSetPlan(int actionSetId)
		{
			bool flag;
			int num;
			using (global::System.Collections.Generic.List<global::Sekai.UseActionSetPlanData>.Enumerator enumerator = plans.GetEnumerator())
			{
				while (true)
				{
					flag = enumerator.MoveNext();
					if (!flag)
					{
						num = 5;
						break;
					}
					if (enumerator.Current.ActionSetId != actionSetId)
					{
						continue;
					}
					num = 4;
					break;
				}
			}
			return flag && num == 4;
		}

		private bool ExistsPlayingActionSet(int actionSetId)
		{
			return currentPlayer.ContainsKey(actionSetId);
		}

		public ActionSetPlayer GetPlayer(int actionSetId)
		{
			if (currentPlayer.ContainsKey(actionSetId))
			{
				return currentPlayer[actionSetId];
			}
			return null;
		}

		public void RemovePlan(int actionSetId)
		{
			UseActionSetPlanData useActionSetPlanData = plans.Where((UseActionSetPlanData x) => x.ActionSetId == actionSetId).FirstOrDefault();
			if (useActionSetPlanData != null)
			{
				plans.Remove(useActionSetPlanData);
			}
		}

		[global::System.Runtime.CompilerServices.IteratorStateMachineAttribute(typeof(_003CLoadActionSetAndCharacters_003Ed__30))]
		public global::System.Collections.IEnumerator LoadActionSetAndCharacters(global::System.Action onError, global::System.Collections.Generic.Dictionary<string, global::Sekai.CharacterCacheData> characterCacheMap, global::System.Collections.Generic.HashSet<string> destroyMobNames)
		{
			//yield-return decompiler failed: Unexpected instruction in Iterator.Dispose()
			_003CLoadActionSetAndCharacters_003Ed__30 obj = new _003CLoadActionSetAndCharacters_003Ed__30(0);
			obj._003C_003E4__this = this;
			obj.characterCacheMap = characterCacheMap;
			obj.destroyMobNames = destroyMobNames;
			return obj;
		}

		[global::System.Runtime.CompilerServices.IteratorStateMachineAttribute(typeof(_003CLoadActionSetAndCharactersAsync_003Ed__31))]
		public global::System.Collections.IEnumerator LoadActionSetAndCharactersAsync(global::System.Action onError, global::System.Collections.Generic.Dictionary<string, global::Sekai.CharacterCacheData> characterCacheMap, global::System.Collections.Generic.HashSet<string> destroyMobNames)
		{
			//yield-return decompiler failed: Unexpected instruction in Iterator.Dispose()
			_003CLoadActionSetAndCharactersAsync_003Ed__31 obj = new _003CLoadActionSetAndCharactersAsync_003Ed__31(0);
			obj._003C_003E4__this = this;
			obj.characterCacheMap = characterCacheMap;
			obj.destroyMobNames = destroyMobNames;
			return obj;
		}

		public void PlayPlan(int areaId, int mapStartHour, int mapStartMinute, ActionSetPlanPlayMode planPlayMode)
		{
			float clockTime = areaClock.ClockTime;
			global::System.Collections.Generic.List<global::Sekai.UseActionSetPlanData> list = new global::System.Collections.Generic.List<global::Sekai.UseActionSetPlanData>();
			global::System.Collections.Generic.List<global::Sekai.UseActionSetPlanData>.Enumerator enumerator = plans.GetEnumerator();
			bool flag = false;
			try
			{
				ActionSetDetailPlayer actionSetDetailPlayer = default;
				ActionSetDetailPlayer actionSetDetailPlayer3 = default;
				while (enumerator.MoveNext())
				{
					UseActionSetPlanData current = enumerator.Current;
					if (current.AreaId == areaId)
					{
						if (ExistsPlayingActionSet(current.ActionSetId))
						{
							list.Add(current);
							continue;
						}
						TimeHourMinute timeFrom = current.TimeFrom;
						int hour = timeFrom.Hour;
						if (mapStartMinute + mapStartHour * 100 < timeFrom.Minute + hour * 100)
						{
							continue;
						}
						if (list != null)
						{
							list.Add(current);
							if (current.Data == null)
							{
								global::CP.LogUtility.LogError("actionset plandata is null:{0}", current.ActionSetId);
							}
							global::System.Collections.Generic.List<global::Sekai.ActionSetDetail>.Enumerator enumerator2 = current.Data.Details.GetEnumerator();
							global::System.Exception ex2;
							bool flag3;
							while (true)
							{
								bool flag2;
								try
								{
									if (enumerator2.MoveNext())
									{
										if (areaController.SpawnCharacters.ContainsKey(enumerator2.Current.AreaCharacterId))
										{
											AreaObjectCharacter areaObjectCharacter = areaController.SpawnCharacters[enumerator2.Current.AreaCharacterId];
											continue;
										}
										AreaObjectCharacter areaObjectCharacter2 = instantiaceCharacter(enumerator2.Current.AreaCharacterId, enumerator2.Current.Costume2dGroupId, enumerator2.Current.InitDirection);
										flag = true;
										flag2 = areaObjectCharacter2 == null;
										goto IL_03c4;
									}
								}
								catch (global::System.Exception ex)
								{
									ex2 = ex;
									flag3 = false;
									break;
								}
								ex2 = null;
								flag3 = false;
								break;
								IL_03c4:
								if (!flag2)
								{
									flag = true;
									continue;
								}
								ex2 = null;
								flag3 = true;
								flag = true;
								break;
							}
							enumerator2.Dispose();
							if (ex2 == null)
							{
								if (flag3 || !CreatePlayer(current.Data, current.UserActionSet))
								{
									continue;
								}
								float num;
								if (planPlayMode != ActionSetPlanPlayMode.Reproduction)
								{
									num = 0f;
									actionSetDetailPlayer = null;
								}
								else
								{
									TimeHourMinute timeFrom2 = current.TimeFrom;
									global::System.Collections.Generic.Dictionary<int, global::Sekai.ActionSetPlayer> dictionary = currentPlayer;
									int hour2 = timeFrom2.Hour;
									int minute = timeFrom2.Minute;
									global::System.Collections.Generic.List<global::Sekai.ActionSetDetailPlayer>.Enumerator enumerator3 = dictionary[current.ActionSetId].DetailPlayers.GetEnumerator();
									num = 0f;
									ActionSetDetailPlayer actionSetDetailPlayer2 = null;
									float progressTime = 0f;
									global::System.Exception ex8;
									while (true)
									{
										try
										{
											actionSetDetailPlayer = actionSetDetailPlayer2;
											float num2;
											if (enumerator3.MoveNext())
											{
												actionSetDetailPlayer = actionSetDetailPlayer2;
												AreaObjectCharacter chara = enumerator3.Current.Chara;
												actionSetDetailPlayer = actionSetDetailPlayer2;
												if (chara.ActionSetState != AreaObjectCharacter.ActionSetPlayState.Ready)
												{
													continue;
												}
												ActionSetDetail detail = enumerator3.Current.Detail;
												actionSetDetailPlayer = actionSetDetailPlayer2;
												global::System.Collections.Generic.List<global::Sekai.ActionSetPath> actionPaths = detail.ActionPaths;
												if (actionPaths == null)
												{
													num2 = num;
												}
												else if (actionPaths.Count < 1)
												{
													num2 = num;
												}
												else
												{
													actionSetDetailPlayer = actionSetDetailPlayer2;
													ActionSetPath actionSetPath = actionPaths[0];
													actionSetDetailPlayer = actionSetDetailPlayer2;
													ActionSetDetail detail2 = enumerator3.Current.Detail;
													actionSetDetailPlayer = actionSetDetailPlayer2;
													global::System.Collections.Generic.List<global::Sekai.ActionSetPath> actionPaths2 = detail2.ActionPaths;
													actionSetDetailPlayer = actionSetDetailPlayer2;
													float x = actionSetPath.CellPosition.x;
													actionSetDetailPlayer = actionSetDetailPlayer2;
													ActionSetPath actionSetPath2 = actionPaths2[0];
													actionSetDetailPlayer = actionSetDetailPlayer2;
													float y = actionSetPath2.CellPosition.y;
													if (!(x + y >= num))
													{
														num2 = num;
													}
													else
													{
														ActionSetDetail detail3 = enumerator3.Current.Detail;
														actionSetDetailPlayer = actionSetDetailPlayer2;
														if (detail3.Reaction != ActionSetDetail.ReactionType.Scenario)
														{
															num2 = num;
														}
														else
														{
															if (x + y == num)
															{
																global::System.Collections.Generic.List<global::Sekai.ActionSetPath> actionPaths3 = detail3.ActionPaths;
																actionSetDetailPlayer = actionSetDetailPlayer2;
																actionSetDetailPlayer = actionSetDetailPlayer2;
																ActionSetPath actionSetPath3 = actionPaths3[0];
																actionSetDetailPlayer = actionSetDetailPlayer2;
																if (actionSetPath3 == null)
																{
																	throw new global::System.NullReferenceException();
																}
																actionSetDetailPlayer = null;
																ActionSetDetail detail4 = actionSetDetailPlayer2.Detail;
																actionSetDetailPlayer = actionSetDetailPlayer2;
																global::System.Collections.Generic.List<global::Sekai.ActionSetPath> actionPaths4 = detail4.ActionPaths;
																actionSetDetailPlayer = actionSetDetailPlayer2;
																float x2 = actionSetPath3.CellPosition.x;
																actionSetDetailPlayer = actionSetDetailPlayer2;
																ActionSetPath actionSetPath4 = actionPaths4[0];
																actionSetDetailPlayer = actionSetDetailPlayer2;
																if (!(x2 > actionSetPath4.CellPosition.x))
																{
																	num2 = num;
																	goto IL_0893;
																}
															}
															float num3 = x + y;
															actionSetDetailPlayer2 = enumerator3.Current;
															num2 = num3;
														}
													}
												}
											}
											else
											{
												goto end_IL_0555;
											}
											IL_0893:
											ActionSetDetail detail5 = enumerator3.Current.Detail;
											enumerator3.Current.CurrentPathIndex = 0;
											actionSetDetailPlayer = actionSetDetailPlayer2;
											num = num2;
											float num4;
											if (detail5.PlayType != ActionSetDetail.ActionPlayType.Once)
											{
												if (detail5.PlayType != ActionSetDetail.ActionPlayType.Loop)
												{
													num = num2;
													continue;
												}
												num4 = clockTime - (float)(hour2 * 3600 + minute * 60);
											}
											else
											{
												global::System.Collections.Generic.List<global::Sekai.ActionSetPath> actionPaths5 = detail5.ActionPaths;
												actionSetDetailPlayer = actionSetDetailPlayer2;
												num = num2;
												actionSetDetailPlayer = actionSetDetailPlayer2;
												num = num2;
												global::System.Collections.Generic.List<global::Sekai.ActionSetPath>.Enumerator enumerator4 = actionPaths5.GetEnumerator();
												num4 = clockTime - (float)(hour2 * 3600 + minute * 60);
												global::System.Exception ex4;
												int num6;
												while (true)
												{
													float num5;
													try
													{
														if (enumerator4.MoveNext())
														{
															num5 = AreaClock.TickToTime(enumerator4.Current.DurationTick);
															enumerator3.Current.Chara.SetCellPosition(enumerator4.Current.CellPosition.x, enumerator4.Current.CellPosition.y);
															goto IL_0a6d;
														}
													}
													catch (global::System.Exception ex3)
													{
														ex4 = ex3;
														num6 = 0;
														break;
													}
													ex4 = null;
													num6 = 12;
													break;
													IL_0a6d:
													if (num4 >= num5)
													{
														int currentPathIndex = enumerator3.Current.CurrentPathIndex;
														enumerator3.Current.CurrentPathIndex = currentPathIndex + 1;
														num4 -= num5;
														continue;
													}
													ex4 = null;
													num6 = 12;
													progressTime = num4;
													break;
												}
												actionSetDetailPlayer = actionSetDetailPlayer2;
												num = num2;
												enumerator4.Dispose();
												if (ex4 != null)
												{
													actionSetDetailPlayer = actionSetDetailPlayer2;
													num = num2;
													throw ex4;
												}
												if (num6 == 12)
												{
													num = num2;
													continue;
												}
												detail5 = enumerator3.Current.Detail;
												actionSetDetailPlayer = actionSetDetailPlayer2;
												num = num2;
												if (detail5.PlayType != ActionSetDetail.ActionPlayType.Loop)
												{
													num = num2;
													continue;
												}
											}
											while (true)
											{
												enumerator3.Current.CurrentPathIndex = 0;
												actionSetDetailPlayer = actionSetDetailPlayer2;
												num = num2;
												global::System.Collections.Generic.List<global::Sekai.ActionSetPath> actionPaths6 = detail5.ActionPaths;
												actionSetDetailPlayer = actionSetDetailPlayer2;
												num = num2;
												actionSetDetailPlayer = actionSetDetailPlayer2;
												num = num2;
												global::System.Collections.Generic.List<global::Sekai.ActionSetPath>.Enumerator enumerator5 = actionPaths6.GetEnumerator();
												bool flag4;
												global::System.Exception ex6;
												while (true)
												{
													float num7;
													try
													{
														flag4 = enumerator5.MoveNext();
														if (flag4)
														{
															num7 = AreaClock.TickToTime(enumerator5.Current.DurationTick);
															enumerator3.Current.Chara.SetCellPosition(enumerator5.Current.CellPosition.x, enumerator5.Current.CellPosition.y);
															enumerator3.Current.Chara.UpdateDrawOrder();
															goto IL_0cd9;
														}
													}
													catch (global::System.Exception ex5)
													{
														ex6 = ex5;
														flag4 = false;
														break;
													}
													ex6 = null;
													break;
													IL_0cd9:
													if (num4 >= num7)
													{
														int currentPathIndex2 = enumerator3.Current.CurrentPathIndex;
														enumerator3.Current.CurrentPathIndex = currentPathIndex2 + 1;
														num4 -= num7;
														continue;
													}
													ex6 = null;
													progressTime = num4;
													break;
												}
												actionSetDetailPlayer = actionSetDetailPlayer2;
												num = num2;
												enumerator5.Dispose();
												if (ex6 == null)
												{
													if (flag4)
													{
														break;
													}
													detail5 = enumerator3.Current.Detail;
													continue;
												}
												actionSetDetailPlayer = actionSetDetailPlayer2;
												num = num2;
												throw ex6;
											}
											num = num2;
											continue;
											end_IL_0555:;
										}
										catch (global::System.Exception ex7)
										{
											ex8 = ex7;
											break;
										}
										ex8 = null;
										actionSetDetailPlayer = actionSetDetailPlayer2;
										break;
									}
									enumerator3.Dispose();
									if (ex8 != null)
									{
										throw ex8;
									}
									global::System.Collections.Generic.List<global::Sekai.ActionSetDetailPlayer>.Enumerator enumerator6 = currentPlayer[current.ActionSetId].DetailPlayers.GetEnumerator();
									global::System.Exception ex10;
									int num8;
									while (true)
									{
										try
										{
											if (enumerator6.MoveNext())
											{
												global::System.Collections.Generic.List<global::Sekai.ActionSetPath> actionPaths7 = enumerator6.Current.Detail.ActionPaths;
												int currentPathIndex3 = enumerator6.Current.CurrentPathIndex;
												int count = actionPaths7.Count;
												AreaObjectCharacter chara2 = enumerator6.Current.Chara;
												if (currentPathIndex3 < count)
												{
													chara2.PlayActionSet(progressTime);
												}
												else
												{
													chara2.CancelAttachedDetailPlayer();
												}
												continue;
											}
										}
										catch (global::System.Exception ex9)
										{
											ex10 = ex9;
											num8 = 0;
											break;
										}
										ex10 = null;
										num8 = 29;
										break;
									}
									enumerator6.Dispose();
									if (ex10 != null)
									{
										throw ex10;
									}
									if (num8 == 29)
									{
										goto IL_1520;
									}
								}
								if (planPlayMode == ActionSetPlanPlayMode.Blend)
								{
									global::System.Collections.Generic.List<global::Sekai.ActionSetDetailPlayer>.Enumerator enumerator7 = currentPlayer[current.ActionSetId].DetailPlayers.GetEnumerator();
									global::System.Exception ex12;
									while (true)
									{
										try
										{
											actionSetDetailPlayer3 = actionSetDetailPlayer;
											if (enumerator7.MoveNext())
											{
												actionSetDetailPlayer3 = actionSetDetailPlayer;
												AreaObjectCharacter chara3 = enumerator7.Current.Chara;
												actionSetDetailPlayer3 = actionSetDetailPlayer;
												if (chara3.ActionSetState != AreaObjectCharacter.ActionSetPlayState.Ready)
												{
													continue;
												}
												ActionSetDetail detail6 = enumerator7.Current.Detail;
												actionSetDetailPlayer3 = actionSetDetailPlayer;
												global::System.Collections.Generic.List<global::Sekai.ActionSetPath> actionPaths8 = detail6.ActionPaths;
												if (actionPaths8 != null && actionPaths8.Count >= 1)
												{
													actionSetDetailPlayer3 = actionSetDetailPlayer;
													ActionSetPath actionSetPath5 = actionPaths8[0];
													actionSetDetailPlayer3 = actionSetDetailPlayer;
													ActionSetDetail detail7 = enumerator7.Current.Detail;
													actionSetDetailPlayer3 = actionSetDetailPlayer;
													global::System.Collections.Generic.List<global::Sekai.ActionSetPath> actionPaths9 = detail7.ActionPaths;
													actionSetDetailPlayer3 = actionSetDetailPlayer;
													float x3 = actionSetPath5.CellPosition.x;
													actionSetDetailPlayer3 = actionSetDetailPlayer;
													ActionSetPath actionSetPath6 = actionPaths9[0];
													actionSetDetailPlayer3 = actionSetDetailPlayer;
													float y2 = actionSetPath6.CellPosition.y;
													if (x3 + y2 >= num)
													{
														ActionSetDetail detail8 = enumerator7.Current.Detail;
														actionSetDetailPlayer3 = actionSetDetailPlayer;
														if (detail8.Reaction == ActionSetDetail.ReactionType.Scenario)
														{
															if (x3 + y2 == num)
															{
																global::System.Collections.Generic.List<global::Sekai.ActionSetPath> actionPaths10 = detail8.ActionPaths;
																actionSetDetailPlayer3 = actionSetDetailPlayer;
																actionSetDetailPlayer3 = actionSetDetailPlayer;
																ActionSetPath actionSetPath7 = actionPaths10[0];
																actionSetDetailPlayer3 = actionSetDetailPlayer;
																if (actionSetPath7 == null)
																{
																	throw new global::System.NullReferenceException();
																}
																actionSetDetailPlayer3 = null;
																ActionSetDetail detail9 = actionSetDetailPlayer.Detail;
																actionSetDetailPlayer3 = actionSetDetailPlayer;
																global::System.Collections.Generic.List<global::Sekai.ActionSetPath> actionPaths11 = detail9.ActionPaths;
																actionSetDetailPlayer3 = actionSetDetailPlayer;
																float x4 = actionSetPath7.CellPosition.x;
																actionSetDetailPlayer3 = actionSetDetailPlayer;
																ActionSetPath actionSetPath8 = actionPaths11[0];
																actionSetDetailPlayer3 = actionSetDetailPlayer;
																if (!(x4 > actionSetPath8.CellPosition.x))
																{
																	goto IL_1328;
																}
															}
															float num9 = x3 + y2;
															actionSetDetailPlayer = enumerator7.Current;
															num = num9;
														}
													}
												}
											}
											else
											{
												goto end_IL_1012;
											}
											IL_1328:
											ActionSetDetail detail10 = enumerator7.Current.Detail;
											actionSetDetailPlayer3 = actionSetDetailPlayer;
											global::System.Collections.Generic.List<global::Sekai.ActionSetPath> actionPaths12 = detail10.ActionPaths;
											actionSetDetailPlayer3 = actionSetDetailPlayer;
											actionSetDetailPlayer3 = actionSetDetailPlayer;
											ActionSetPath actionSetPath9 = actionPaths12[0];
											actionSetDetailPlayer3 = actionSetDetailPlayer;
											AreaObjectCharacter chara4 = enumerator7.Current.Chara;
											actionSetDetailPlayer3 = actionSetDetailPlayer;
											AreaObjectCharacter.State currentState = chara4.CurrentState;
											float x5 = actionSetPath9.CellPosition.x;
											float y3 = actionSetPath9.CellPosition.y;
											if (currentState != AreaObjectCharacter.State.NotBirth)
											{
												global::UnityEngine.Vector2Int cellPosition = chara4.CellPosition;
												if (x5 == (float)cellPosition.x && y3 == (float)cellPosition.y)
												{
													actionSetDetailPlayer3 = actionSetDetailPlayer;
													chara4.PlayActionSet(0f);
												}
												else
												{
													actionSetDetailPlayer3 = actionSetDetailPlayer;
													chara4.BlendActionSet();
												}
											}
											else
											{
												actionSetDetailPlayer3 = actionSetDetailPlayer;
												chara4.SetCellPosition(x5, y3);
												AreaObjectCharacter chara5 = enumerator7.Current.Chara;
												actionSetDetailPlayer3 = actionSetDetailPlayer;
												actionSetDetailPlayer3 = actionSetDetailPlayer;
												chara5.PlayActionSet(0f);
											}
											continue;
											end_IL_1012:;
										}
										catch (global::System.Exception ex11)
										{
											ex12 = ex11;
											break;
										}
										ex12 = null;
										actionSetDetailPlayer3 = actionSetDetailPlayer;
										break;
									}
									enumerator7.Dispose();
									if (ex12 != null)
									{
										throw ex12;
									}
									actionSetDetailPlayer = actionSetDetailPlayer3;
								}
								goto IL_1520;
							}
							throw ex2;
						}
						flag = false;
						throw new global::System.NullReferenceException();
					}
					list.Add(current);
					continue;
					IL_1520:
					bool flag5 = current.UserActionSet.status == "unread";
					if (actionSetDetailPlayer != null && flag5)
					{
						MasterActionSet masterActionSet = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterActionSet(current.ActionSetId);
						actionSetDetailPlayer.Chara.ViewComponent.SetupStatusIcon(AreaObjectCharacterView.StatusIconType.New);
					}
				}
			}
			finally
			{
				enumerator.Dispose();
			}
			foreach (UseActionSetPlanData item in list)
			{
				bool flag6 = plans.Remove(item);
			}
			int count2 = list.Count;
			list.Clear();
			if (flag)
			{
				areaController.CurrentAreaDataContoller.AttachDynamicObjectEvent();
			}
		}

		private bool CreatePlayer(ActionSetData data, UserActionSet userActionSet)
		{
			try
			{
				ActionSetPlayer actionSetPlayer = new ActionSetPlayer();
				actionSetPlayer.Data = data;
				actionSetPlayer.UserActionSet = userActionSet;
				actionSetPlayer.DetailPlayers = new global::System.Collections.Generic.List<global::Sekai.ActionSetDetailPlayer>();
				foreach (ActionSetDetail detail in data.Details)
				{
					ActionSetDetailPlayer actionSetDetailPlayer = new ActionSetDetailPlayer();
					actionSetDetailPlayer.Detail = detail;
					actionSetDetailPlayer.ActionSetId = userActionSet.id;
					actionSetDetailPlayer.Chara = areaController.SpawnCharacters[detail.AreaCharacterId];
					actionSetDetailPlayer.Chara.AttachActionSetDetail(actionSetDetailPlayer, OnFinishActionSetDetailPlayer);
					actionSetDetailPlayer.Controller = this;
					actionSetDetailPlayer.CurrentPathIndex = 0;
					actionSetDetailPlayer.TimeProgress = 0f;
					actionSetDetailPlayer.IsFinish = false;
					actionSetPlayer.DetailPlayers.Add(actionSetDetailPlayer);
				}
				currentPlayer.Add(userActionSet.id, actionSetPlayer);
			}
			catch (global::System.Exception exception)
			{
				global::CP.LogUtility.LogException(exception);
				return false;
			}
			return true;
		}

		private void OnFinishActionSetDetailPlayer(ActionSetDetailPlayer detailPlayer)
		{
			if (detailPlayer.Chara.ActionSetDetailPlayerQueueCount <= 0 && detailPlayer.Chara.CurrentState == AreaObjectCharacter.State.NotBirth)
			{
				AreaController areaController = this.areaController;
				ActionSetDetail detail = detailPlayer.Detail;
				if (areaController.SpawnCharacters.ContainsKey(detail.AreaCharacterId))
				{
					AreaController areaController2 = this.areaController;
					ActionSetDetail detail2 = detailPlayer.Detail;
					bool flag = areaController2.SpawnCharacters.Remove(detail2.AreaCharacterId);
					UnityEngine.Object.Destroy(detailPlayer.Chara.gameObject);
				}
			}
			if (!currentPlayer.ContainsKey(detailPlayer.ActionSetId))
			{
				return;
			}
			foreach (ActionSetDetailPlayer detailPlayer2 in currentPlayer[detailPlayer.ActionSetId].DetailPlayers)
			{
				if (detailPlayer2.IsFinish)
				{
					continue;
				}
				return;
			}
			if (currentPlayer[detailPlayer.ActionSetId].Data != null)
			{
				global::UnityEngine.Resources.UnloadAsset(currentPlayer[detailPlayer.ActionSetId].Data);
			}
			bool flag2 = currentPlayer.Remove(detailPlayer.ActionSetId);
			detailPlayer.Detail = null;
		}

		public int GetSyncTargetPathNumber(int actionSetId, int areaCharacterId)
		{
			int result;
			if ((uint)actionSetId >> 31 << 31 == 0)
			{
				if (!currentPlayer.ContainsKey(actionSetId))
				{
					result = (ExistsActionSetPlan(actionSetId) ? 1 : 0) + -1;
					return result;
				}
				global::System.Collections.Generic.List<global::Sekai.ActionSetDetailPlayer>.Enumerator enumerator = currentPlayer[actionSetId].DetailPlayers.GetEnumerator();
				while (true)
				{
					ActionSetDetail detail;
					try
					{
						if (enumerator.MoveNext())
						{
							detail = enumerator.Current.Detail;
							goto IL_012b;
						}
					}
					catch (global::System.Exception ex)
					{
						enumerator.Dispose();
						if (ex == null)
						{
							break;
						}
						throw;
					}
					enumerator.Dispose();
					break;
					IL_012b:
					if (detail.AreaCharacterId != areaCharacterId)
					{
						continue;
					}
					result = enumerator.Current.CurrentPathIndex;
					enumerator.Dispose();
					return result;
				}
			}
			result = -1;
			return result;
		}

		public void AlreadyReadScenario(int actionSetId)
		{
			if (!currentPlayer.ContainsKey(actionSetId))
			{
				return;
			}
			ActionSetPlayer actionSetPlayer = currentPlayer[actionSetId];
			if (!(actionSetPlayer.UserActionSet.status == "unread"))
			{
				return;
			}
			actionSetPlayer.UserActionSet.status = "already_read";
			foreach (ActionSetDetailPlayer detailPlayer in actionSetPlayer.DetailPlayers)
			{
				detailPlayer.Chara.ViewComponent.SetupStatusIcon(AreaObjectCharacterView.StatusIconType.None);
			}
		}

		public string GetReadScenarioStatus(int actionSetId)
		{
			if (currentPlayer.ContainsKey(actionSetId))
			{
				return currentPlayer[actionSetId].UserActionSet.status;
			}
			return string.Empty;
		}
	}
}
