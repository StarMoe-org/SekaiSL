using System;
using System.Collections.Generic;
using DG.Tweening.Core.Enums;
using DG.Tweening.Plugins.Options;
using ReSekai.Decompiler;

namespace DG.Tweening.Core
{
	internal static class TweenManager
	{
		internal enum CapacityIncreaseMode
		{
			TweenersAndSequences,
			TweenersOnly,
			SequencesOnly
		}

		private const int _DefaultMaxTweeners = 200;

		private const int _DefaultMaxSequences = 50;

		private const string _MaxTweensReached = "Max Tweens reached: capacity has automatically been increased from #0 to #1. Use DOTween.SetTweensCapacity to set it manually at startup";

		internal static int maxActive = 250;

		internal static int maxTweeners = 200;

		internal static int maxSequences = 50;

		internal static bool hasActiveTweens;

		internal static bool hasActiveDefaultTweens;

		internal static bool hasActiveLateTweens;

		internal static bool hasActiveFixedTweens;

		internal static int totActiveTweens;

		internal static int totActiveDefaultTweens;

		internal static int totActiveLateTweens;

		internal static int totActiveFixedTweens;

		internal static int totActiveTweeners;

		internal static int totActiveSequences;

		internal static int totPooledTweeners;

		internal static int totPooledSequences;

		internal static int totTweeners;

		internal static int totSequences;

		internal static bool isUpdateLoop;

		internal static global::DG.Tweening.Tween[] _activeTweens = new global::DG.Tweening.Tween[250];

		private static global::DG.Tweening.Tween[] _pooledTweeners = new global::DG.Tweening.Tween[200];

		private static readonly global::System.Collections.Generic.Stack<global::DG.Tweening.Tween> _PooledSequences = new global::System.Collections.Generic.Stack<global::DG.Tweening.Tween>();

		private static readonly global::System.Collections.Generic.List<global::DG.Tweening.Tween> _KillList = new global::System.Collections.Generic.List<global::DG.Tweening.Tween>(250);

		private static int _maxActiveLookupId = -1;

		private static bool _requiresActiveReorganization;

		private static int _reorganizeFromId = -1;

		private static int _minPooledTweenerId = -1;

		private static int _maxPooledTweenerId = -1;

		private static bool _despawnAllCalledFromUpdateLoopCallback;

		internal static TweenerCore<T1, T2, TPlugOptions> GetTweener<T1, T2, TPlugOptions>() where TPlugOptions : struct, global::DG.Tweening.Plugins.Options.IPlugOptions
		{
			TweenerCore<T1, T2, TPlugOptions> tweenerCore;
			if (totPooledTweeners >= 1)
			{
				global::System.Type typeFromHandle = typeof(T1);
				global::System.Type typeFromHandle2 = typeof(T2);
				global::System.Type typeFromHandle3 = typeof(TPlugOptions);
				int num = _maxPooledTweenerId;
				long num2 = (uint)num;
				while (num > _minPooledTweenerId + -1)
				{
					global::DG.Tweening.Tween tween = _pooledTweeners[(nint)num2];
					if (tween != null && (object)tween.typeofT1 == typeFromHandle && (object)tween.typeofT2 == typeFromHandle2 && (object)tween.typeofTPlugOptions == typeFromHandle3)
					{
						if (!(tween is TweenerCore<T1, T2, TPlugOptions>))
						{
							throw new global::System.InvalidCastException();
						}
						tweenerCore = tween as TweenerCore<T1, T2, TPlugOptions>;
						AddActiveTween(tweenerCore);
						_pooledTweeners[(nint)num2] = null;
						int minPooledTweenerId = _minPooledTweenerId;
						int maxPooledTweenerId2 = _maxPooledTweenerId;
						if (maxPooledTweenerId2 != minPooledTweenerId)
						{
							if (maxPooledTweenerId2 == num)
							{
								_maxPooledTweenerId += -1;
							}
							else if (_minPooledTweenerId != num)
							{
								tweenerCore = ((maxPooledTweenerId2 != minPooledTweenerId) ? tweenerCore : null);
							}
							else
							{
								_minPooledTweenerId = num + 1;
								tweenerCore = ((maxPooledTweenerId2 != minPooledTweenerId) ? tweenerCore : null);
							}
						}
						totPooledTweeners += -1;
						return tweenerCore;
					}
					num2 = (uint)(num + -1);
					num += -1;
				}
				if (totTweeners >= maxTweeners)
				{
					_pooledTweeners[_maxPooledTweenerId] = null;
					int maxPooledTweenerId = _maxPooledTweenerId;
					int num3 = totPooledTweeners;
					int num4 = totTweeners;
					_maxPooledTweenerId = maxPooledTweenerId + -1;
					totPooledTweeners = num3 + -1;
					totTweeners = num4 + -1;
				}
			}
			else
			{
				int num5 = maxTweeners;
				if (totTweeners >= num5 + -1)
				{
					int num6 = maxTweeners;
					int num7 = maxSequences;
					IncreaseCapacities(CapacityIncreaseMode.TweenersOnly);
					if (Debugger.logPriority >= 1)
					{
						Debugger.LogWarning("Max Tweens reached: capacity has automatically been increased from #0 to #1. Use DOTween.SetTweensCapacity to set it manually at startup".Replace("#0", num6 + "/" + num7).Replace("#1", maxTweeners + "/" + maxSequences));
					}
				}
			}
			tweenerCore = new TweenerCore<T1, T2, TPlugOptions>();
			totTweeners++;
			AddActiveTween(tweenerCore);
			return tweenerCore;
		}

		internal static global::DG.Tweening.Sequence GetSequence()
		{
			global::DG.Tweening.Sequence sequence;
			if (totPooledSequences < 1)
			{
				int num = maxSequences;
				if (totSequences >= num + -1)
				{
					int num2 = maxSequences;
					int num3 = maxTweeners;
					IncreaseCapacities(CapacityIncreaseMode.SequencesOnly);
					if (Debugger.logPriority >= 1)
					{
						Debugger.LogWarning("Max Tweens reached: capacity has automatically been increased from #0 to #1. Use DOTween.SetTweensCapacity to set it manually at startup".Replace("#0", num3 + "/" + num2).Replace("#1", maxTweeners + "/" + maxSequences));
					}
				}
				sequence = new global::DG.Tweening.Sequence();
				totSequences++;
				AddActiveTween(sequence);
			}
			else
			{
				global::DG.Tweening.Tween tween = _PooledSequences.Pop();
				if (tween != null && !(tween is global::DG.Tweening.Sequence))
				{
					throw new global::System.InvalidCastException();
				}
				sequence = tween as global::DG.Tweening.Sequence;
				AddActiveTween(sequence);
				totPooledSequences += -1;
			}
			return sequence;
		}

		internal static void SetUpdateType(global::DG.Tweening.Tween t, global::DG.Tweening.UpdateType updateType, bool isIndependentUpdate)
		{
			if (t.active)
			{
				global::DG.Tweening.UpdateType updateType2 = t.updateType;
				if (updateType2 == updateType)
				{
					t.updateType = updateType;
					t.isIndependentUpdate = isIndependentUpdate;
					return;
				}
				switch (updateType2)
				{
				case global::DG.Tweening.UpdateType.Fixed:
				{
					int num3 = totActiveFixedTweens;
					totActiveFixedTweens = num3 + -1;
					hasActiveFixedTweens = num3 + -1 > 0;
					break;
				}
				default:
				{
					int num2 = totActiveLateTweens;
					totActiveLateTweens = num2 + -1;
					hasActiveLateTweens = num2 + -1 > 0;
					break;
				}
				case global::DG.Tweening.UpdateType.Normal:
				{
					int num = totActiveDefaultTweens;
					totActiveDefaultTweens = num + -1;
					hasActiveDefaultTweens = num + -1 > 0;
					break;
				}
				}
				t.updateType = updateType;
				t.isIndependentUpdate = isIndependentUpdate;
				switch (updateType)
				{
				case global::DG.Tweening.UpdateType.Fixed:
				{
					int num6 = totActiveFixedTweens;
					hasActiveFixedTweens = true;
					totActiveFixedTweens = num6 + 1;
					break;
				}
				default:
				{
					int num5 = totActiveLateTweens;
					hasActiveLateTweens = true;
					totActiveLateTweens = num5 + 1;
					break;
				}
				case global::DG.Tweening.UpdateType.Normal:
				{
					int num4 = totActiveDefaultTweens;
					hasActiveDefaultTweens = true;
					totActiveDefaultTweens = num4 + 1;
					break;
				}
				}
			}
			else
			{
				t.updateType = updateType;
				t.isIndependentUpdate = isIndependentUpdate;
			}
		}

		internal static void AddActiveTweenToSequence(global::DG.Tweening.Tween t)
		{
			RemoveActiveTween(t);
		}

		internal static int DespawnAll()
		{
			int result = totActiveTweens;
			long num = 0L;
			global::DG.Tweening.Tween[] activeTweens;
			while (true)
			{
				int maxActiveLookupId = _maxActiveLookupId;
				activeTweens = _activeTweens;
				if (num >= maxActiveLookupId + 1)
				{
					break;
				}
				global::DG.Tweening.Tween tween = activeTweens[(nint)num];
				if (tween != null)
				{
					Despawn(tween, modifyActiveLists: false);
				}
				num++;
			}
			ClearTweenArray(activeTweens);
			bool flag = isUpdateLoop;
			totActiveDefaultTweens = 0;
			totActiveLateTweens = 0;
			hasActiveTweens = false;
			hasActiveDefaultTweens = false;
			hasActiveLateTweens = false;
			hasActiveFixedTweens = false;
			totActiveTweens = 0;
			totActiveSequences = 0;
			totActiveFixedTweens = 0;
			totActiveTweeners = 0;
			_reorganizeFromId = -1;
			_maxActiveLookupId = -1;
			_requiresActiveReorganization = false;
			if (flag)
			{
				_despawnAllCalledFromUpdateLoopCallback = true;
			}
			return result;
		}

		internal static void Despawn(global::DG.Tweening.Tween t, bool modifyActiveLists = true)
		{
			global::DG.Tweening.TweenCallback onKill = t.onKill;
			if (onKill != null)
			{
				bool flag = global::DG.Tweening.Tween.OnTweenCallback(onKill);
			}
			if (modifyActiveLists)
			{
				RemoveActiveTween(t);
			}
			bool isRecyclable = t.isRecyclable;
			global::DG.Tweening.TweenType tweenType = t.tweenType;
			if (isRecyclable)
			{
				switch (tweenType)
				{
				case global::DG.Tweening.TweenType.Sequence:
				{
					_PooledSequences.Push(t);
					totPooledSequences++;
					if (!(t is global::DG.Tweening.Sequence))
					{
						throw new global::System.InvalidCastException();
					}
					global::DG.Tweening.Sequence sequence = t as global::DG.Tweening.Sequence;
					global::System.Collections.Generic.List<global::DG.Tweening.Tween> sequencedTweens = sequence.sequencedTweens;
					int count = sequencedTweens.Count;
					if (count < 1)
					{
						break;
					}
					int num6 = 0;
					while (true)
					{
						Despawn(sequencedTweens[num6], modifyActiveLists: false);
						if (count == num6 + 1)
						{
							break;
						}
						sequencedTweens = sequence.sequencedTweens;
						num6++;
					}
					break;
				}
				case global::DG.Tweening.TweenType.Tweener:
					{
						if (_maxPooledTweenerId == -1)
						{
							int num = maxTweeners;
							_minPooledTweenerId = num + -1;
							_maxPooledTweenerId = num + -1;
						}
						int num2 = maxTweeners;
						if (_maxPooledTweenerId < num2 + -1)
						{
							global::DG.Tweening.Tween[] pooledTweeners = _pooledTweeners;
							if (pooledTweeners == null)
							{
								throw new global::System.NullReferenceException();
							}
							int maxPooledTweenerId = _maxPooledTweenerId;
							if (((!pooledTweeners.GetType().GetElementType().IsInstanceOfType(t)) ? null : t) != null)
							{
								pooledTweeners[maxPooledTweenerId + 1] = t;
								int minPooledTweenerId = _minPooledTweenerId;
								int maxPooledTweenerId2 = _maxPooledTweenerId;
								_maxPooledTweenerId = maxPooledTweenerId2 + 1;
								if (minPooledTweenerId > maxPooledTweenerId2 + 1)
								{
									_minPooledTweenerId = _maxPooledTweenerId;
									totPooledTweeners++;
								}
								else
								{
									totPooledTweeners++;
								}
								break;
							}
						}
						else
						{
							int num3 = _maxPooledTweenerId;
							if ((uint)num3 >> 31 << 31 != 0)
							{
								totPooledTweeners++;
								break;
							}
							long num4 = (uint)num3;
							int num5 = num3;
							while (_pooledTweeners[(nint)num4] != null)
							{
								if (num3 <= 0)
								{
									goto IL_04ad;
								}
								num4 = (uint)(num3 + -1);
								num3 += -1;
								num5 += -1;
							}
							global::DG.Tweening.Tween[] pooledTweeners2 = _pooledTweeners;
							if (((!pooledTweeners2.GetType().GetElementType().IsInstanceOfType(t)) ? null : t) != null)
							{
								if ((uint)num3 >= (uint)pooledTweeners2.Length)
								{
									throw new global::System.IndexOutOfRangeException();
								}
								pooledTweeners2[num5] = t;
								if (num3 < _minPooledTweenerId)
								{
									_minPooledTweenerId = num3;
								}
								int minPooledTweenerId2 = _minPooledTweenerId;
								if (_maxPooledTweenerId >= minPooledTweenerId2)
								{
									totPooledTweeners++;
									break;
								}
								_maxPooledTweenerId = _minPooledTweenerId;
								totPooledTweeners++;
								break;
							}
						}
						throw new global::System.ArrayTypeMismatchException();
					}
					IL_04ad:
					totPooledTweeners++;
					break;
				}
			}
			else
			{
				switch (tweenType)
				{
				case global::DG.Tweening.TweenType.Sequence:
				{
					totSequences += -1;
					if (!(t is global::DG.Tweening.Sequence))
					{
						throw new global::System.InvalidCastException();
					}
					global::DG.Tweening.Sequence sequence2 = t as global::DG.Tweening.Sequence;
					global::System.Collections.Generic.List<global::DG.Tweening.Tween> sequencedTweens2 = sequence2.sequencedTweens;
					int count2 = sequencedTweens2.Count;
					if (count2 < 1)
					{
						break;
					}
					int num7 = 0;
					while (true)
					{
						Despawn(sequencedTweens2[num7], modifyActiveLists: false);
						if (count2 == num7 + 1)
						{
							break;
						}
						sequencedTweens2 = sequence2.sequencedTweens;
						num7++;
					}
					break;
				}
				case global::DG.Tweening.TweenType.Tweener:
					totTweeners += -1;
					break;
				}
			}
			t.active = false;
			t.Reset();
		}

		internal static void PurgeAll()
		{
			long num = 0L;
			global::DG.Tweening.Tween[] activeTweens;
			while (true)
			{
				int num2 = totActiveTweens;
				activeTweens = _activeTweens;
				if (num >= num2)
				{
					break;
				}
				global::DG.Tweening.Tween tween = activeTweens[(nint)num];
				if (tween != null)
				{
					global::DG.Tweening.TweenCallback onKill = tween.onKill;
					tween.active = false;
					if (onKill != null)
					{
						bool flag = global::DG.Tweening.Tween.OnTweenCallback(onKill);
					}
				}
				num++;
			}
			ClearTweenArray(activeTweens);
			totActiveDefaultTweens = 0;
			totActiveLateTweens = 0;
			hasActiveTweens = false;
			hasActiveDefaultTweens = false;
			hasActiveLateTweens = false;
			hasActiveFixedTweens = false;
			totActiveTweens = 0;
			totActiveSequences = 0;
			totActiveFixedTweens = 0;
			totActiveTweeners = 0;
			_reorganizeFromId = -1;
			_maxActiveLookupId = -1;
			_requiresActiveReorganization = false;
			PurgePools();
			ResetCapacities();
			totTweeners = 0;
			totSequences = 0;
		}

		internal static void PurgePools()
		{
			int num = totPooledTweeners;
			int num2 = totPooledSequences;
			int num3 = totTweeners;
			int num4 = totSequences;
			global::DG.Tweening.Tween[] pooledTweeners = _pooledTweeners;
			totTweeners = num3 - num;
			totSequences = num4 - num2;
			ClearTweenArray(pooledTweeners);
			_PooledSequences.Clear();
			totPooledTweeners = 0;
			totPooledSequences = 0;
			_minPooledTweenerId = -1;
			_maxPooledTweenerId = -1;
		}

		internal static void ResetCapacities()
		{
			SetCapacities(200, 50);
		}

		internal static void SetCapacities(int tweenersCapacity, int sequencesCapacity)
		{
			maxActive = ((tweenersCapacity >= sequencesCapacity) ? tweenersCapacity : sequencesCapacity) + sequencesCapacity;
			maxTweeners = ((tweenersCapacity >= sequencesCapacity) ? tweenersCapacity : sequencesCapacity);
			maxSequences = sequencesCapacity;
			global::System.Array.Resize(ref _activeTweens, ((tweenersCapacity >= sequencesCapacity) ? tweenersCapacity : sequencesCapacity) + sequencesCapacity);
			global::System.Array.Resize(ref _pooledTweeners, (tweenersCapacity >= sequencesCapacity) ? tweenersCapacity : sequencesCapacity);
			_KillList.Capacity = maxActive;
		}

		internal static int Validate()
		{
			if (_requiresActiveReorganization)
			{
				ReorganizeActiveTweens();
			}
			int num = 0;
			long num2 = 0L;
			int num3 = 0;
			while (num < _maxActiveLookupId + 1)
			{
				global::DG.Tweening.Tween tween = _activeTweens[(nint)num2];
				if (!tween.Validate())
				{
					MarkForKilling(tween);
					num3++;
				}
				num2 = (uint)(num + 1);
				num++;
			}
			if (num3 >= 1)
			{
				DespawnActiveTweens(_KillList);
				global::System.Collections.Generic.List<global::DG.Tweening.Tween> killList = _KillList;
				int count = killList.Count;
				killList.Clear();
			}
			return num3;
		}

		internal static void Update(global::DG.Tweening.UpdateType updateType, float deltaTime, float independentTime)
		{
			if (_requiresActiveReorganization)
			{
				ReorganizeActiveTweens();
			}
			int maxActiveLookupId = _maxActiveLookupId;
			isUpdateLoop = true;
			if (maxActiveLookupId + 1 >= 1)
			{
				long num = 0L;
				bool flag = false;
				while (true)
				{
					global::DG.Tweening.Tween tween = _activeTweens[(nint)num];
					if (tween == null || tween.updateType != updateType)
					{
						goto IL_07a4;
					}
					float duration;
					int num3;
					float position;
					float num5;
					float toPosition;
					if (tween.active)
					{
						if (!tween.isPlaying)
						{
							goto IL_07a4;
						}
						bool isIndependentUpdate = tween.isIndependentUpdate;
						float timeScale = tween.timeScale;
						bool delayComplete = tween.delayComplete;
						tween.creationLocked = true;
						float num2;
						if (delayComplete)
						{
							num2 = timeScale * (isIndependentUpdate ? independentTime : deltaTime);
						}
						else
						{
							float elapsedDelay = tween.elapsedDelay;
							num2 = tween.UpdateDelay(timeScale * (isIndependentUpdate ? independentTime : deltaTime) + elapsedDelay);
							if (num2 <= -1f)
							{
								goto IL_078c;
							}
							if (num2 <= 0f)
							{
								goto IL_07a4;
							}
							if (tween.playedOnce)
							{
								global::DG.Tweening.TweenCallback onPlay = tween.onPlay;
								if (onPlay != null)
								{
									bool flag2 = global::DG.Tweening.Tween.OnTweenCallback(onPlay);
								}
							}
						}
						if (tween.startupDone || tween.Startup())
						{
							duration = tween.duration;
							num3 = tween.completedLoops;
							if (!(duration <= 0f))
							{
								bool isBackwards = tween.isBackwards;
								position = tween.position;
								if (isBackwards)
								{
									bool flag3;
									if ((uint)num3 >> 31 << 31 == 0)
									{
										float num4 = position - num2;
										flag3 = (uint)num3 >> 31 != 0;
										num5 = num4;
										while (num5 < 0f)
										{
											if (num3 < 1)
											{
												bool flag4 = (uint)(num3 + -1) >> 31 != 0;
												int num6 = num3 + -1;
												num5 = duration + num5;
												num3 = num6;
												flag3 = flag4;
												break;
											}
											float num7 = duration + num5;
											int num8 = num3 + -1;
											flag3 = (uint)(num3 + -1) >> 31 != 0;
											num3 = num8;
											num5 = num7;
										}
									}
									else
									{
										bool flag5 = (uint)num3 >> 31 != 0;
										num5 = position - num2;
										flag3 = flag5;
									}
									if (!flag3)
									{
										if (num3 != 0 || !(position >= duration))
										{
											goto IL_0686;
										}
									}
									else if (!(position >= duration))
									{
										num3 = 0;
										num5 = 0f;
										goto IL_06b8;
									}
									num3 = 1;
									num5 = 0f;
								}
								else if (!(num2 + position >= duration))
								{
									num5 = num2 + position;
								}
								else
								{
									int loops = tween.loops;
									num5 = num2 + position;
									while (loops == -1 || num3 < loops)
									{
										if (num5 - duration >= duration)
										{
											num3++;
											num5 -= duration;
											continue;
										}
										num3++;
										num5 -= duration;
										break;
									}
								}
								goto IL_0686;
							}
							int loops2 = tween.loops;
							num3 = ((loops2 == -1) ? (num3 + 1) : loops2);
							toPosition = 0f;
							goto IL_0754;
						}
					}
					IL_078c:
					MarkForKilling(tween);
					flag = true;
					goto IL_07a4;
					IL_0754:
					if (global::DG.Tweening.Tween.DoGoto(tween, toPosition, num3, global::DG.Tweening.Core.Enums.UpdateMode.Update))
					{
						goto IL_078c;
					}
					IL_07a4:
					if (num + 1L == (uint)(maxActiveLookupId + 1))
					{
						break;
					}
					num++;
					continue;
					IL_06b8:
					int loops3 = tween.loops;
					toPosition = ((num3 >= loops3 && loops3 != -1) ? duration : num5);
					goto IL_0754;
					IL_0686:
					if (position >= duration)
					{
						num3 += -1;
					}
					goto IL_06b8;
				}
				if (!flag)
				{
					isUpdateLoop = false;
					return;
				}
				if (!_despawnAllCalledFromUpdateLoopCallback)
				{
					DespawnActiveTweens(_KillList);
				}
				else
				{
					_despawnAllCalledFromUpdateLoopCallback = false;
				}
				global::System.Collections.Generic.List<global::DG.Tweening.Tween> killList = _KillList;
				int count = killList.Count;
				killList.Clear();
			}
			isUpdateLoop = false;
		}

		internal static int FilteredOperation(global::DG.Tweening.Core.Enums.OperationType operationType, global::DG.Tweening.Core.Enums.FilterType filterType, object id, bool optionalBool, float optionalFloat, object optionalObj = null, object[] optionalArray = null)
		{
			int num = optionalArray?.Length ?? 0;
			int num2 = _maxActiveLookupId;
			int num4;
			if ((uint)num2 >> 31 << 31 == 0)
			{
				long num3 = (uint)num2;
				bool flag = false;
				num4 = 0;
				while (true)
				{
					global::DG.Tweening.Tween tween = _activeTweens[(nint)num3];
					if (tween != null && tween.active && (uint)filterType <= 3u)
					{
						switch (filterType)
						{
						case global::DG.Tweening.Core.Enums.FilterType.AllExceptTargetsOrIds:
						{
							if (num < 1)
							{
								goto default;
							}
							long num5 = 0L;
							int num6 = 0;
							while (true)
							{
								object obj = optionalArray[(nint)num5];
								if (obj.Equals(tween.id) || obj.Equals(tween.target))
								{
									break;
								}
								if (num == num6 + 1)
								{
									goto default;
								}
								num5 = (uint)(num6 + 1);
								num6++;
							}
							break;
						}
						case global::DG.Tweening.Core.Enums.FilterType.TargetAndId:
						{
							bool flag5 = id.Equals(tween.id);
							if (optionalObj == null || !flag5 || !optionalObj.Equals(tween.target))
							{
								break;
							}
							goto default;
						}
						case global::DG.Tweening.Core.Enums.FilterType.TargetOrId:
							if (!id.Equals(tween.id) && !id.Equals(tween.target))
							{
								break;
							}
							goto default;
						default:
						{
							if ((uint)operationType > 12u)
							{
								break;
							}
							bool flag2;
							switch (operationType)
							{
							case global::DG.Tweening.Core.Enums.OperationType.IsTweening:
								if ((!tween.isComplete || !tween.autoKill) && (!optionalBool || tween.isPlaying))
								{
									goto IL_058c;
								}
								break;
							case global::DG.Tweening.Core.Enums.OperationType.TogglePause:
								flag2 = TogglePause(tween);
								goto IL_052b;
							case global::DG.Tweening.Core.Enums.OperationType.Restart:
							{
								bool flag4 = Restart(tween, optionalBool, optionalFloat);
								goto IL_058c;
							}
							case global::DG.Tweening.Core.Enums.OperationType.SmoothRewind:
								flag2 = SmoothRewind(tween);
								goto IL_052b;
							case global::DG.Tweening.Core.Enums.OperationType.Rewind:
								flag2 = Rewind(tween, optionalBool);
								goto IL_052b;
							case global::DG.Tweening.Core.Enums.OperationType.PlayBackwards:
								flag2 = PlayBackwards(tween);
								goto IL_052b;
							case global::DG.Tweening.Core.Enums.OperationType.PlayForward:
								flag2 = PlayForward(tween);
								goto IL_052b;
							case global::DG.Tweening.Core.Enums.OperationType.Play:
								flag2 = Play(tween);
								goto IL_052b;
							case global::DG.Tweening.Core.Enums.OperationType.Pause:
								flag2 = Pause(tween);
								goto IL_052b;
							case global::DG.Tweening.Core.Enums.OperationType.Goto:
							{
								bool flag3 = Goto(tween, optionalFloat, optionalBool);
								goto IL_058c;
							}
							case global::DG.Tweening.Core.Enums.OperationType.Flip:
								tween.isBackwards = (byte)(sbyte)((tween.isBackwards ? 1u : 0u) ^ 1u) != 0;
								goto IL_058c;
							case global::DG.Tweening.Core.Enums.OperationType.Despawn:
								tween.active = false;
								if (isUpdateLoop)
								{
									num4++;
									break;
								}
								Despawn(tween, modifyActiveLists: false);
								num4++;
								goto IL_076a;
							default:
								{
									bool autoKill = tween.autoKill;
									if (!Complete(tween, modifyActiveLists: false, (global::DG.Tweening.Core.Enums.UpdateMode)(((!(optionalFloat > 0f)) ? 1 : 0) & 1)))
									{
										break;
									}
									if (!autoKill)
									{
										num4 += (((!autoKill && optionalBool) ? 1 : 0) & 1) ^ 1;
										break;
									}
									if (isUpdateLoop)
									{
										tween.active = false;
										num4 += (((!autoKill && optionalBool) ? 1 : 0) & 1) ^ 1;
										break;
									}
									num4 += (((!autoKill && optionalBool) ? 1 : 0) & 1) ^ 1;
									goto IL_076a;
								}
								IL_076a:
								_KillList.Add(tween);
								flag = true;
								break;
								IL_058c:
								num4++;
								break;
								IL_052b:
								num4 += (flag2 ? 1 : 0);
								break;
							}
							break;
						}
						}
					}
					if (num2 < 1)
					{
						break;
					}
					num3 = (uint)(num2 + -1);
					num2 += -1;
				}
				if (flag)
				{
					int count = _KillList.Count;
					bool flag6 = (uint)(count + -1) >> 31 != 0;
					int num7 = count + -1;
					bool flag7 = flag6;
					global::System.Collections.Generic.List<global::DG.Tweening.Tween> killList;
					while (true)
					{
						killList = _KillList;
						if (flag7)
						{
							break;
						}
						RemoveActiveTween(killList[num7]);
						bool flag8 = (uint)(num7 + -1) >> 31 != 0;
						num7 += -1;
						flag7 = flag8;
					}
					int count2 = killList.Count;
					killList.Clear();
				}
			}
			else
			{
				num4 = 0;
			}
			return num4;
		}

		internal static bool Complete(global::DG.Tweening.Tween t, bool modifyActiveLists = true, global::DG.Tweening.Core.Enums.UpdateMode updateMode = global::DG.Tweening.Core.Enums.UpdateMode.Goto)
		{
			int loops = t.loops;
			if (loops != -1)
			{
				if (t.isComplete)
				{
					return false;
				}
				bool flag = global::DG.Tweening.Tween.DoGoto(t, t.duration, loops, updateMode);
				bool autoKill = t.autoKill;
				t.isPlaying = false;
				if (autoKill)
				{
					if (isUpdateLoop)
					{
						t.active = false;
					}
					else
					{
						Despawn(t, modifyActiveLists);
					}
				}
				return true;
			}
			return false;
		}

		internal static bool Flip(global::DG.Tweening.Tween t)
		{
			t.isBackwards = (byte)(sbyte)((t.isBackwards ? 1u : 0u) ^ 1u) != 0;
			return true;
		}

		internal static void ForceInit(global::DG.Tweening.Tween t, bool isSequenced = false)
		{
			if (!t.startupDone && !t.Startup() && !isSequenced)
			{
				if (isUpdateLoop)
				{
					t.active = false;
				}
				else
				{
					RemoveActiveTween(t);
				}
			}
		}

		internal static bool Goto(global::DG.Tweening.Tween t, float to, bool andPlay = false, global::DG.Tweening.Core.Enums.UpdateMode updateMode = global::DG.Tweening.Core.Enums.UpdateMode.Goto)
		{
			float delay = t.delay;
			bool isPlaying = t.isPlaying;
			t.isPlaying = andPlay;
			t.delayComplete = true;
			t.elapsedDelay = delay;
			float duration = t.duration;
			float num = t.duration;
			float num2 = global::ReSekai.Decompiler.NativeImports.fmodf(to, num);
			int num3 = t.loops;
			if (num3 != -1)
			{
				int num4;
				if ((float)global::System.Math.Floor(to / duration) == float.PositiveInfinity)
				{
					num4 = int.MinValue;
				}
				else
				{
					float num5 = (float)global::System.Math.Floor(to / duration);
					num4 = ((num5 == num5) ? ((!(num5 < 2.1474836E+09f)) ? int.MaxValue : ((num5 > -2.1474836E+09f) ? ((int)num5) : int.MinValue)) : 0);
				}
				if (num4 >= num3)
				{
					goto IL_02b2;
				}
			}
			if (!(num2 >= num))
			{
				int num6;
				if ((float)global::System.Math.Floor(to / duration) == float.PositiveInfinity)
				{
					num6 = int.MinValue;
				}
				else
				{
					float num7 = (float)global::System.Math.Floor(to / duration);
					num6 = ((num7 == num7) ? ((!(num7 < 2.1474836E+09f)) ? int.MaxValue : ((num7 > -2.1474836E+09f) ? ((int)num7) : int.MinValue)) : 0);
				}
				num3 = num6;
				num = num2;
			}
			else
			{
				int num8;
				if ((float)global::System.Math.Floor(to / duration) == float.PositiveInfinity)
				{
					num8 = int.MinValue;
				}
				else
				{
					float num9 = (float)global::System.Math.Floor(to / duration);
					num8 = ((num9 == num9) ? ((!(num9 < 2.1474836E+09f)) ? int.MaxValue : ((num9 > -2.1474836E+09f) ? ((int)num9) : int.MinValue)) : 0);
				}
				num3 = num8;
				num = 0f;
			}
			IL_02b2:
			bool flag = global::DG.Tweening.Tween.DoGoto(t, num, num3, updateMode);
			if (isPlaying && !andPlay)
			{
				if (flag)
				{
					return flag;
				}
				global::DG.Tweening.TweenCallback onPause = t.onPause;
				if (onPause == null)
				{
					return flag;
				}
				bool flag2 = global::DG.Tweening.Tween.OnTweenCallback(onPause);
			}
			return flag;
		}

		internal static bool Pause(global::DG.Tweening.Tween t)
		{
			bool isPlaying = t.isPlaying;
			if (isPlaying)
			{
				global::DG.Tweening.TweenCallback onPause = t.onPause;
				t.isPlaying = false;
				if (onPause == null)
				{
					return isPlaying;
				}
				bool flag = global::DG.Tweening.Tween.OnTweenCallback(onPause);
			}
			return isPlaying;
		}

		internal static bool Play(global::DG.Tweening.Tween t)
		{
			if (!t.isPlaying)
			{
				if (t.isBackwards)
				{
					if (t.completedLoops <= 0 && !(t.position > 0f))
					{
						return false;
					}
				}
				else if (t.isComplete)
				{
					return false;
				}
				bool playedOnce = t.playedOnce;
				t.isPlaying = true;
				if (!playedOnce)
				{
					return true;
				}
				if (t.delayComplete)
				{
					global::DG.Tweening.TweenCallback onPlay = t.onPlay;
					if (onPlay == null)
					{
						return true;
					}
					bool flag = global::DG.Tweening.Tween.OnTweenCallback(onPlay);
					return true;
				}
				return true;
			}
			return false;
		}

		internal static bool PlayBackwards(global::DG.Tweening.Tween t)
		{
			if (t.isBackwards)
			{
				return Play(t);
			}
			t.isBackwards = true;
			bool flag = Play(t);
			return true;
		}

		internal static bool PlayForward(global::DG.Tweening.Tween t)
		{
			if (t.isBackwards)
			{
				t.isBackwards = false;
				bool flag = Play(t);
				return true;
			}
			return Play(t);
		}

		internal static bool Restart(global::DG.Tweening.Tween t, bool includeDelay = true, float changeDelayTo = -1f)
		{
			bool isPlaying = t.isPlaying;
			t.isBackwards = false;
			if (changeDelayTo >= 0f)
			{
				t.delay = changeDelayTo;
			}
			bool flag = Rewind(t, includeDelay);
			t.isPlaying = true;
			if (!isPlaying)
			{
				if (!t.playedOnce)
				{
					return true;
				}
				if (!t.delayComplete)
				{
					return true;
				}
				global::DG.Tweening.TweenCallback onPlay = t.onPlay;
				if (onPlay == null)
				{
					return true;
				}
				bool flag2 = global::DG.Tweening.Tween.OnTweenCallback(onPlay);
			}
			return true;
		}

		internal static bool Rewind(global::DG.Tweening.Tween t, bool includeDelay = true)
		{
			float delay = t.delay;
			bool isPlaying = t.isPlaying;
			t.isPlaying = false;
			byte result;
			if (!(delay > 0f))
			{
				result = 0;
			}
			else
			{
				float elapsedDelay = t.elapsedDelay;
				t.elapsedDelay = ((!includeDelay) ? delay : 0f);
				t.delayComplete = !includeDelay;
				result = (byte)(((!includeDelay) ? (((elapsedDelay < delay) ? 1 : 0) & 1) : (((elapsedDelay > 0f) ? 1 : 0) & 1)) & 0xFF);
			}
			if (t.position > 0f || t.completedLoops > 0 || !t.startupDone)
			{
				bool flag = global::DG.Tweening.Tween.DoGoto(t, 0f, 0, global::DG.Tweening.Core.Enums.UpdateMode.Goto);
				if (!isPlaying || flag)
				{
					return true;
				}
				global::DG.Tweening.TweenCallback onPause = t.onPause;
				if (onPause != null)
				{
					bool flag2 = global::DG.Tweening.Tween.OnTweenCallback(onPause);
				}
				result = 1;
			}
			return result != 0;
		}

		internal static bool SmoothRewind(global::DG.Tweening.Tween t)
		{
			float delay = t.delay;
			bool result;
			if (delay > 0f)
			{
				float elapsedDelay = t.elapsedDelay;
				t.elapsedDelay = delay;
				t.delayComplete = true;
				result = elapsedDelay < delay;
			}
			else
			{
				result = false;
			}
			if (!(t.position > 0f) && t.completedLoops <= 0 && t.startupDone)
			{
				t.isPlaying = false;
			}
			else
			{
				if (t.loopType != global::DG.Tweening.LoopType.Incremental)
				{
					t.Goto(t.ElapsedDirectionalPercentage() * t.duration);
				}
				t.PlayBackwards();
				result = true;
			}
			return result;
		}

		internal static bool TogglePause(global::DG.Tweening.Tween t)
		{
			if (t.isPlaying)
			{
				return Pause(t);
			}
			return Play(t);
		}

		internal static int TotalPooledTweens()
		{
			int num = totPooledTweeners;
			return totPooledSequences + num;
		}

		internal static int TotalPlayingTweens()
		{
			int num2;
			if (hasActiveTweens)
			{
				if (_requiresActiveReorganization)
				{
					ReorganizeActiveTweens();
				}
				long num = 0L;
				num2 = 0;
				while (num < _maxActiveLookupId + 1)
				{
					global::DG.Tweening.Tween tween = _activeTweens[(nint)num];
					if (tween != null)
					{
						num2 += (tween.isPlaying ? 1 : 0);
					}
					num++;
				}
			}
			else
			{
				num2 = 0;
			}
			return num2;
		}

		internal static global::System.Collections.Generic.List<global::DG.Tweening.Tween> GetActiveTweens(bool playing)
		{
			if (_requiresActiveReorganization)
			{
				ReorganizeActiveTweens();
			}
			if (totActiveTweens >= 1)
			{
				int num = totActiveTweens;
				global::System.Collections.Generic.List<global::DG.Tweening.Tween> list = new global::System.Collections.Generic.List<global::DG.Tweening.Tween>(num);
				if (num >= 1)
				{
					long num2 = 0L;
					int num3 = 0;
					while (true)
					{
						global::DG.Tweening.Tween tween = _activeTweens[(nint)num2];
						if (tween.isPlaying == playing)
						{
							list.Add(tween);
						}
						if (num == num3 + 1)
						{
							break;
						}
						num2 = (uint)(num3 + 1);
						num3++;
					}
					return (list.Count >= 1) ? list : null;
				}
				return (list.Count >= 1) ? list : null;
			}
			return null;
		}

		internal static global::System.Collections.Generic.List<global::DG.Tweening.Tween> GetTweensById(object id, bool playingOnly)
		{
			if (_requiresActiveReorganization)
			{
				ReorganizeActiveTweens();
			}
			if (totActiveTweens >= 1)
			{
				int num = totActiveTweens;
				global::System.Collections.Generic.List<global::DG.Tweening.Tween> list = new global::System.Collections.Generic.List<global::DG.Tweening.Tween>(num);
				if (num >= 1)
				{
					long num2 = 0L;
					while (true)
					{
						global::DG.Tweening.Tween tween = _activeTweens[(nint)num2];
						if (tween != null && object.Equals(id, tween.id) && (!playingOnly || tween.isPlaying))
						{
							list.Add(tween);
						}
						if ((uint)num == num2 + 1L)
						{
							break;
						}
						num2++;
					}
					return (list.Count >= 1) ? list : null;
				}
				return (list.Count >= 1) ? list : null;
			}
			return null;
		}

		internal static global::System.Collections.Generic.List<global::DG.Tweening.Tween> GetTweensByTarget(object target, bool playingOnly)
		{
			if (_requiresActiveReorganization)
			{
				ReorganizeActiveTweens();
			}
			if (totActiveTweens >= 1)
			{
				int num = totActiveTweens;
				global::System.Collections.Generic.List<global::DG.Tweening.Tween> list = new global::System.Collections.Generic.List<global::DG.Tweening.Tween>(num);
				if (num >= 1)
				{
					long num2 = 0L;
					int num3 = 0;
					while (true)
					{
						global::DG.Tweening.Tween tween = _activeTweens[(nint)num2];
						if (tween.target == target && (!playingOnly || tween.isPlaying))
						{
							list.Add(tween);
						}
						if (num == num3 + 1)
						{
							break;
						}
						num2 = (uint)(num3 + 1);
						num3++;
					}
				}
				return (list.Count >= 1) ? list : null;
			}
			return null;
		}

		private static void MarkForKilling(global::DG.Tweening.Tween t)
		{
			t.active = false;
			_KillList.Add(t);
		}

		private static void AddActiveTween(global::DG.Tweening.Tween t)
		{
			if (_requiresActiveReorganization)
			{
				ReorganizeActiveTweens();
			}
			t.active = true;
			t.updateType = global::DG.Tweening.DOTween.defaultUpdateType;
			t.isIndependentUpdate = global::DG.Tweening.DOTween.defaultTimeScaleIndependent;
			int num = (t.activeId = (_maxActiveLookupId = totActiveTweens));
			global::DG.Tweening.Tween[] activeTweens = _activeTweens;
			if (((!activeTweens.GetType().GetElementType().IsInstanceOfType(t)) ? null : t) != null)
			{
				activeTweens[num] = t;
				switch (t.updateType)
				{
				case global::DG.Tweening.UpdateType.Fixed:
				{
					int num4 = totActiveFixedTweens;
					hasActiveFixedTweens = true;
					totActiveFixedTweens = num4 + 1;
					break;
				}
				default:
				{
					int num3 = totActiveLateTweens;
					hasActiveLateTweens = true;
					totActiveLateTweens = num3 + 1;
					break;
				}
				case global::DG.Tweening.UpdateType.Normal:
				{
					int num2 = totActiveDefaultTweens;
					hasActiveDefaultTweens = true;
					totActiveDefaultTweens = num2 + 1;
					break;
				}
				}
				totActiveTweens++;
				if (t.tweenType == global::DG.Tweening.TweenType.Tweener)
				{
					totActiveTweeners++;
				}
				else
				{
					totActiveSequences++;
				}
				hasActiveTweens = true;
				return;
			}
			throw new global::System.ArrayTypeMismatchException();
		}

		private static void ReorganizeActiveTweens()
		{
			if (totActiveTweens <= 0)
			{
				_maxActiveLookupId = -1;
			}
			else
			{
				int maxActiveLookupId = _maxActiveLookupId;
				int reorganizeFromId = _reorganizeFromId;
				int maxActiveLookupId2 = _maxActiveLookupId;
				if (reorganizeFromId == maxActiveLookupId)
				{
					_maxActiveLookupId = maxActiveLookupId2 + -1;
				}
				else
				{
					int num = _reorganizeFromId;
					_maxActiveLookupId = num + -1;
					int num2 = 0;
					while (num + 1 < maxActiveLookupId2 + 1)
					{
						global::DG.Tweening.Tween[] activeTweens = _activeTweens;
						global::DG.Tweening.Tween tween = activeTweens[num + 1];
						if (tween != null)
						{
							_maxActiveLookupId = num2 + num;
							tween.activeId = num2 + num;
							object obj = tween;
							if (((!activeTweens.GetType().GetElementType().IsInstanceOfType(obj)) ? null : obj) == null)
							{
								throw new global::System.ArrayTypeMismatchException();
							}
							activeTweens[num2 + num] = tween;
							_activeTweens[num + 1] = null;
							num++;
						}
						else
						{
							num++;
							num2 += -1;
						}
					}
				}
			}
			_requiresActiveReorganization = false;
			_reorganizeFromId = -1;
		}

		private static void DespawnActiveTweens(global::System.Collections.Generic.List<global::DG.Tweening.Tween> tweens)
		{
			int count = tweens.Count;
			if (count + -1 < 0)
			{
				return;
			}
			int num = count + -1;
			while (true)
			{
				Despawn(tweens[num]);
				if (num + -1 < 0)
				{
					break;
				}
				num += -1;
			}
		}

		private static void RemoveActiveTween(global::DG.Tweening.Tween t)
		{
			int activeId = t.activeId;
			t.activeId = -1;
			int reorganizeFromId = _reorganizeFromId;
			_requiresActiveReorganization = true;
			if (reorganizeFromId != -1)
			{
				if (_reorganizeFromId > activeId)
				{
					_reorganizeFromId = activeId;
				}
			}
			else
			{
				_reorganizeFromId = activeId;
			}
			_activeTweens[activeId] = null;
			switch (t.updateType)
			{
			case global::DG.Tweening.UpdateType.Fixed:
				if (totActiveFixedTweens >= 1)
				{
					int num3 = totActiveFixedTweens;
					totActiveFixedTweens = num3 + -1;
					hasActiveFixedTweens = num3 + -1 > 0;
				}
				else
				{
					Debugger.LogRemoveActiveTweenError("totActiveFixedTweens");
				}
				break;
			default:
				if (totActiveLateTweens >= 1)
				{
					int num2 = totActiveLateTweens;
					totActiveLateTweens = num2 + -1;
					hasActiveLateTweens = num2 + -1 > 0;
				}
				else
				{
					Debugger.LogRemoveActiveTweenError("totActiveLateTweens");
				}
				break;
			case global::DG.Tweening.UpdateType.Normal:
				if (totActiveDefaultTweens >= 1)
				{
					int num = totActiveDefaultTweens;
					totActiveDefaultTweens = num + -1;
					hasActiveDefaultTweens = num + -1 > 0;
				}
				else
				{
					Debugger.LogRemoveActiveTweenError("totActiveDefaultTweens");
				}
				break;
			}
			int num4 = totActiveTweens;
			totActiveTweens = num4 + -1;
			hasActiveTweens = num4 + -1 > 0;
			if (t.tweenType == global::DG.Tweening.TweenType.Tweener)
			{
				totActiveTweeners += -1;
			}
			else
			{
				totActiveSequences += -1;
			}
			if ((uint)totActiveTweens >> 31 << 31 != 0)
			{
				totActiveTweens = 0;
				Debugger.LogRemoveActiveTweenError("totActiveTweens");
			}
			if ((uint)totActiveTweeners >> 31 << 31 != 0)
			{
				totActiveTweeners = 0;
				Debugger.LogRemoveActiveTweenError("totActiveTweeners");
			}
			if ((uint)totActiveSequences >> 31 << 31 != 0)
			{
				totActiveSequences = 0;
				Debugger.LogRemoveActiveTweenError("totActiveSequences");
			}
		}

		private static void ClearTweenArray(global::DG.Tweening.Tween[] tweens)
		{
			int num = tweens.Length;
			if (num < 1)
			{
				return;
			}
			if ((long)(uint)num == 0L)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			long num2 = 0L;
			while (true)
			{
				tweens[(nint)num2] = null;
				if ((uint)num + -1L == num2)
				{
					return;
				}
				if ((uint)(num2 + 1L) >= (uint)tweens.Length)
				{
					break;
				}
				num2++;
			}
			throw new global::System.IndexOutOfRangeException();
		}

		private static void IncreaseCapacities(CapacityIncreaseMode increaseMode)
		{
			int num = maxTweeners;
			int num2 = maxSequences;
			int num35;
			if (increaseMode != CapacityIncreaseMode.SequencesOnly)
			{
				int newSize;
				if (increaseMode == CapacityIncreaseMode.TweenersOnly)
				{
					int num3 = maxTweeners;
					int num4 = num3;
					int num5;
					if ((float)num * 1.5f == float.PositiveInfinity)
					{
						num5 = int.MinValue;
					}
					else
					{
						float num6 = (float)num * 1.5f;
						num5 = ((num6 == num6) ? ((!(num6 < 2.1474836E+09f)) ? int.MaxValue : ((num6 > -2.1474836E+09f) ? ((int)num6) : int.MinValue)) : 0);
					}
					int num7;
					if (num5 > 200)
					{
						if ((float)num * 1.5f == float.PositiveInfinity)
						{
							num7 = int.MinValue;
						}
						else
						{
							float num8 = (float)num * 1.5f;
							num7 = ((num8 == num8) ? ((!(num8 < 2.1474836E+09f)) ? int.MaxValue : ((num8 > -2.1474836E+09f) ? ((int)num8) : int.MinValue)) : 0);
						}
					}
					else
					{
						num7 = 200;
					}
					maxTweeners = num4 + num7;
					int num9 = num3;
					int num10;
					if ((float)num * 1.5f == float.PositiveInfinity)
					{
						num10 = int.MinValue;
					}
					else
					{
						float num11 = (float)num * 1.5f;
						num10 = ((num11 == num11) ? ((!(num11 < 2.1474836E+09f)) ? int.MaxValue : ((num11 > -2.1474836E+09f) ? ((int)num11) : int.MinValue)) : 0);
					}
					int num12;
					if (num10 > 200)
					{
						if ((float)num * 1.5f == float.PositiveInfinity)
						{
							num12 = int.MinValue;
						}
						else
						{
							float num13 = (float)num * 1.5f;
							num12 = ((num13 == num13) ? ((!(num13 < 2.1474836E+09f)) ? int.MaxValue : ((num13 > -2.1474836E+09f) ? ((int)num13) : int.MinValue)) : 0);
						}
					}
					else
					{
						num12 = 200;
					}
					newSize = num9 + num12;
				}
				else
				{
					int num14 = maxTweeners;
					int num15 = maxSequences;
					int num16 = num14;
					int num17;
					if ((float)num * 1.5f == float.PositiveInfinity)
					{
						num17 = int.MinValue;
					}
					else
					{
						float num18 = (float)num * 1.5f;
						num17 = ((num18 == num18) ? ((!(num18 < 2.1474836E+09f)) ? int.MaxValue : ((num18 > -2.1474836E+09f) ? ((int)num18) : int.MinValue)) : 0);
					}
					int num19;
					if (num17 > 200)
					{
						if ((float)num * 1.5f == float.PositiveInfinity)
						{
							num19 = int.MinValue;
						}
						else
						{
							float num20 = (float)num * 1.5f;
							num19 = ((num20 == num20) ? ((!(num20 < 2.1474836E+09f)) ? int.MaxValue : ((num20 > -2.1474836E+09f) ? ((int)num20) : int.MinValue)) : 0);
						}
					}
					else
					{
						num19 = 200;
					}
					maxTweeners = num16 + num19;
					int num21 = num15;
					int num22;
					if ((float)num2 * 1.5f == float.PositiveInfinity)
					{
						num22 = int.MinValue;
					}
					else
					{
						float num23 = (float)num2 * 1.5f;
						num22 = ((num23 == num23) ? ((!(num23 < 2.1474836E+09f)) ? int.MaxValue : ((num23 > -2.1474836E+09f) ? ((int)num23) : int.MinValue)) : 0);
					}
					int num24;
					if (num22 > 50)
					{
						if ((float)num2 * 1.5f == float.PositiveInfinity)
						{
							num24 = int.MinValue;
						}
						else
						{
							float num25 = (float)num2 * 1.5f;
							num24 = ((num25 == num25) ? ((!(num25 < 2.1474836E+09f)) ? int.MaxValue : ((num25 > -2.1474836E+09f) ? ((int)num25) : int.MinValue)) : 0);
						}
					}
					else
					{
						num24 = 50;
					}
					maxSequences = num21 + num24;
					int num26 = num14;
					int num27;
					if ((float)num * 1.5f == float.PositiveInfinity)
					{
						num27 = int.MinValue;
					}
					else
					{
						float num28 = (float)num * 1.5f;
						num27 = ((num28 == num28) ? ((!(num28 < 2.1474836E+09f)) ? int.MaxValue : ((num28 > -2.1474836E+09f) ? ((int)num28) : int.MinValue)) : 0);
					}
					int num29;
					if (num27 > 200)
					{
						if ((float)num * 1.5f == float.PositiveInfinity)
						{
							num29 = int.MinValue;
						}
						else
						{
							float num30 = (float)num * 1.5f;
							num29 = ((num30 == num30) ? ((!(num30 < 2.1474836E+09f)) ? int.MaxValue : ((num30 > -2.1474836E+09f) ? ((int)num30) : int.MinValue)) : 0);
						}
					}
					else
					{
						num29 = 200;
					}
					newSize = num26 + num29;
				}
				global::System.Array.Resize(ref _pooledTweeners, newSize);
				int num31;
				if ((float)num * 1.5f == float.PositiveInfinity)
				{
					num31 = int.MinValue;
				}
				else
				{
					float num32 = (float)num * 1.5f;
					num31 = ((num32 == num32) ? ((!(num32 < 2.1474836E+09f)) ? int.MaxValue : ((num32 > -2.1474836E+09f) ? ((int)num32) : int.MinValue)) : 0);
				}
				int num33;
				if (num31 > 200)
				{
					if ((float)num * 1.5f == float.PositiveInfinity)
					{
						num33 = int.MinValue;
					}
					else
					{
						float num34 = (float)num * 1.5f;
						num33 = ((num34 == num34) ? ((!(num34 < 2.1474836E+09f)) ? int.MaxValue : ((num34 > -2.1474836E+09f) ? ((int)num34) : int.MinValue)) : 0);
					}
				}
				else
				{
					num33 = 200;
				}
				num35 = num33;
			}
			else
			{
				int num36 = maxSequences;
				int num37;
				if ((float)num2 * 1.5f == float.PositiveInfinity)
				{
					num37 = int.MinValue;
				}
				else
				{
					float num38 = (float)num2 * 1.5f;
					num37 = ((num38 == num38) ? ((!(num38 < 2.1474836E+09f)) ? int.MaxValue : ((num38 > -2.1474836E+09f) ? ((int)num38) : int.MinValue)) : 0);
				}
				int num39;
				if (num37 > 50)
				{
					if ((float)num2 * 1.5f == float.PositiveInfinity)
					{
						num39 = int.MinValue;
					}
					else
					{
						float num40 = (float)num2 * 1.5f;
						num39 = ((num40 == num40) ? ((!(num40 < 2.1474836E+09f)) ? int.MaxValue : ((num40 > -2.1474836E+09f) ? ((int)num40) : int.MinValue)) : 0);
					}
				}
				else
				{
					num39 = 50;
				}
				maxSequences = num36 + num39;
				int num41;
				if ((float)num2 * 1.5f == float.PositiveInfinity)
				{
					num41 = int.MinValue;
				}
				else
				{
					float num42 = (float)num2 * 1.5f;
					num41 = ((num42 == num42) ? ((!(num42 < 2.1474836E+09f)) ? int.MaxValue : ((num42 > -2.1474836E+09f) ? ((int)num42) : int.MinValue)) : 0);
				}
				int num43;
				if (num41 > 50)
				{
					if ((float)num2 * 1.5f == float.PositiveInfinity)
					{
						num43 = int.MinValue;
					}
					else
					{
						float num44 = (float)num2 * 1.5f;
						num43 = ((num44 == num44) ? ((!(num44 < 2.1474836E+09f)) ? int.MaxValue : ((num44 > -2.1474836E+09f) ? ((int)num44) : int.MinValue)) : 0);
					}
				}
				else
				{
					num43 = 50;
				}
				num35 = num43;
			}
			int num45 = maxTweeners;
			int num46 = maxSequences;
			maxActive = num46 + num45;
			global::System.Array.Resize(ref _activeTweens, num46 + num45);
			global::System.Collections.Generic.List<global::DG.Tweening.Tween> killList = _KillList;
			killList.Capacity += num35;
		}
	}
}
