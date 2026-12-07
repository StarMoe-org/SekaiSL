using System;
using DG.Tweening.Core;
using DG.Tweening.Core.Enums;
using DG.Tweening.Plugins.Core.PathCore;
using DG.Tweening.Plugins.Options;
using UnityEngine;

namespace DG.Tweening
{
	public static class TweenExtensions
	{
		public static void Complete(this Tween t)
		{
			t.Complete(withCallbacks: false);
		}

		public static void Complete(this Tween t, bool withCallbacks)
		{
			if (t != null)
			{
				if (t.active)
				{
					if (t.isSequenced)
					{
						if (global::DG.Tweening.Core.Debugger.logPriority >= 2)
						{
							global::DG.Tweening.Core.Debugger.LogNestedTween(t);
						}
					}
					else
					{
						global::DG.Tweening.Core.TweenManager.Complete(t, modifyActiveLists: true, (global::DG.Tweening.Core.Enums.UpdateMode)(((!withCallbacks) ? 1 : 0) & 1));
					}
				}
				else if (global::DG.Tweening.Core.Debugger.logPriority >= 2)
				{
					global::DG.Tweening.Core.Debugger.LogInvalidTween(t);
				}
			}
			else if (global::DG.Tweening.Core.Debugger.logPriority >= 2)
			{
				global::DG.Tweening.Core.Debugger.LogNullTween(null);
			}
		}

		public static void Flip(this Tween t)
		{
			if (t != null)
			{
				if (t.active)
				{
					if (t.isSequenced)
					{
						if (global::DG.Tweening.Core.Debugger.logPriority >= 2)
						{
							global::DG.Tweening.Core.Debugger.LogNestedTween(t);
						}
					}
					else
					{
						global::DG.Tweening.Core.TweenManager.Flip(t);
					}
				}
				else if (global::DG.Tweening.Core.Debugger.logPriority >= 2)
				{
					global::DG.Tweening.Core.Debugger.LogInvalidTween(t);
				}
			}
			else if (global::DG.Tweening.Core.Debugger.logPriority >= 2)
			{
				global::DG.Tweening.Core.Debugger.LogNullTween(null);
			}
		}

		public static void ForceInit(this Tween t)
		{
			if (t != null)
			{
				if (t.active)
				{
					if (t.isSequenced)
					{
						if (global::DG.Tweening.Core.Debugger.logPriority >= 2)
						{
							global::DG.Tweening.Core.Debugger.LogNestedTween(t);
						}
					}
					else
					{
						global::DG.Tweening.Core.TweenManager.ForceInit(t);
					}
				}
				else if (global::DG.Tweening.Core.Debugger.logPriority >= 2)
				{
					global::DG.Tweening.Core.Debugger.LogInvalidTween(t);
				}
			}
			else if (global::DG.Tweening.Core.Debugger.logPriority >= 2)
			{
				global::DG.Tweening.Core.Debugger.LogNullTween(null);
			}
		}

		public static void Goto(this Tween t, float to, bool andPlay = false)
		{
			if (t != null)
			{
				if (t.active)
				{
					if (t.isSequenced)
					{
						if (global::DG.Tweening.Core.Debugger.logPriority >= 2)
						{
							global::DG.Tweening.Core.Debugger.LogNestedTween(t);
						}
					}
					else
					{
						float num = 0f;
						uint num2 = (uint)global::System.BitConverter.SingleToInt32Bits(to);
						uint num3 = (uint)global::System.BitConverter.SingleToInt32Bits(num);
						global::DG.Tweening.Core.TweenManager.Goto(t, (to == num) ? global::System.BitConverter.Int32BitsToSingle((int)(num2 & num3)) : (((num2 & 0x7FFFFFFF) > 2139095040 && (num2 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num2 | 0x400000)) : (((num3 & 0x7FFFFFFF) > 2139095040 && (num3 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num3 | 0x400000)) : (((num2 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num2 | 0x400000)) : (((num3 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num3 | 0x400000)) : ((!(to > num)) ? num : to))))), andPlay);
					}
				}
				else if (global::DG.Tweening.Core.Debugger.logPriority >= 2)
				{
					global::DG.Tweening.Core.Debugger.LogInvalidTween(t);
				}
			}
			else if (global::DG.Tweening.Core.Debugger.logPriority >= 2)
			{
				global::DG.Tweening.Core.Debugger.LogNullTween(null);
			}
		}

		public static void Kill(this Tween t, bool complete = false)
		{
			if (t != null)
			{
				if (t.active)
				{
					if (t.isSequenced)
					{
						if (global::DG.Tweening.Core.Debugger.logPriority >= 2)
						{
							global::DG.Tweening.Core.Debugger.LogNestedTween(t);
						}
						return;
					}
					if (complete)
					{
						bool flag = global::DG.Tweening.Core.TweenManager.Complete(t);
						if (t.autoKill && (uint)t.loops >> 31 << 31 == 0)
						{
							return;
						}
					}
					if (global::DG.Tweening.Core.TweenManager.isUpdateLoop)
					{
						t.active = false;
					}
					else
					{
						global::DG.Tweening.Core.TweenManager.Despawn(t);
					}
				}
				else if (global::DG.Tweening.Core.Debugger.logPriority >= 2)
				{
					global::DG.Tweening.Core.Debugger.LogInvalidTween(t);
				}
			}
			else if (global::DG.Tweening.Core.Debugger.logPriority >= 2)
			{
				global::DG.Tweening.Core.Debugger.LogNullTween(null);
			}
		}

		public static T Pause<T>(this T t) where T : Tween
		{
			if (t != null)
			{
				if (t.active)
				{
					if (t.isSequenced)
					{
						if (global::DG.Tweening.Core.Debugger.logPriority >= 2)
						{
							global::DG.Tweening.Core.Debugger.LogNestedTween(t);
						}
					}
					else
					{
						bool flag = global::DG.Tweening.Core.TweenManager.Pause(t);
					}
				}
				else if (global::DG.Tweening.Core.Debugger.logPriority >= 2)
				{
					global::DG.Tweening.Core.Debugger.LogInvalidTween(t);
				}
			}
			else if (global::DG.Tweening.Core.Debugger.logPriority >= 2)
			{
				global::DG.Tweening.Core.Debugger.LogNullTween(null);
			}
			return t;
		}

		public static T Play<T>(this T t) where T : Tween
		{
			if (t != null)
			{
				if (t.active)
				{
					if (t.isSequenced)
					{
						if (global::DG.Tweening.Core.Debugger.logPriority >= 2)
						{
							global::DG.Tweening.Core.Debugger.LogNestedTween(t);
						}
					}
					else
					{
						bool flag = global::DG.Tweening.Core.TweenManager.Play(t);
					}
				}
				else if (global::DG.Tweening.Core.Debugger.logPriority >= 2)
				{
					global::DG.Tweening.Core.Debugger.LogInvalidTween(t);
				}
			}
			else if (global::DG.Tweening.Core.Debugger.logPriority >= 2)
			{
				global::DG.Tweening.Core.Debugger.LogNullTween(null);
			}
			return t;
		}

		public static void PlayBackwards(this Tween t)
		{
			if (t != null)
			{
				if (t.active)
				{
					if (t.isSequenced)
					{
						if (global::DG.Tweening.Core.Debugger.logPriority >= 2)
						{
							global::DG.Tweening.Core.Debugger.LogNestedTween(t);
						}
					}
					else
					{
						global::DG.Tweening.Core.TweenManager.PlayBackwards(t);
					}
				}
				else if (global::DG.Tweening.Core.Debugger.logPriority >= 2)
				{
					global::DG.Tweening.Core.Debugger.LogInvalidTween(t);
				}
			}
			else if (global::DG.Tweening.Core.Debugger.logPriority >= 2)
			{
				global::DG.Tweening.Core.Debugger.LogNullTween(null);
			}
		}

		public static void PlayForward(this Tween t)
		{
			if (t != null)
			{
				if (t.active)
				{
					if (t.isSequenced)
					{
						if (global::DG.Tweening.Core.Debugger.logPriority >= 2)
						{
							global::DG.Tweening.Core.Debugger.LogNestedTween(t);
						}
					}
					else
					{
						global::DG.Tweening.Core.TweenManager.PlayForward(t);
					}
				}
				else if (global::DG.Tweening.Core.Debugger.logPriority >= 2)
				{
					global::DG.Tweening.Core.Debugger.LogInvalidTween(t);
				}
			}
			else if (global::DG.Tweening.Core.Debugger.logPriority >= 2)
			{
				global::DG.Tweening.Core.Debugger.LogNullTween(null);
			}
		}

		public static void Restart(this Tween t, bool includeDelay = true, float changeDelayTo = -1f)
		{
			if (t != null)
			{
				if (t.active)
				{
					if (t.isSequenced)
					{
						if (global::DG.Tweening.Core.Debugger.logPriority >= 2)
						{
							global::DG.Tweening.Core.Debugger.LogNestedTween(t);
						}
					}
					else
					{
						global::DG.Tweening.Core.TweenManager.Restart(t, includeDelay, changeDelayTo);
					}
				}
				else if (global::DG.Tweening.Core.Debugger.logPriority >= 2)
				{
					global::DG.Tweening.Core.Debugger.LogInvalidTween(t);
				}
			}
			else if (global::DG.Tweening.Core.Debugger.logPriority >= 2)
			{
				global::DG.Tweening.Core.Debugger.LogNullTween(null);
			}
		}

		public static void Rewind(this Tween t, bool includeDelay = true)
		{
			if (t != null)
			{
				if (t.active)
				{
					if (t.isSequenced)
					{
						if (global::DG.Tweening.Core.Debugger.logPriority >= 2)
						{
							global::DG.Tweening.Core.Debugger.LogNestedTween(t);
						}
					}
					else
					{
						global::DG.Tweening.Core.TweenManager.Rewind(t, includeDelay);
					}
				}
				else if (global::DG.Tweening.Core.Debugger.logPriority >= 2)
				{
					global::DG.Tweening.Core.Debugger.LogInvalidTween(t);
				}
			}
			else if (global::DG.Tweening.Core.Debugger.logPriority >= 2)
			{
				global::DG.Tweening.Core.Debugger.LogNullTween(null);
			}
		}

		public static void SmoothRewind(this Tween t)
		{
			if (t != null)
			{
				if (t.active)
				{
					if (t.isSequenced)
					{
						if (global::DG.Tweening.Core.Debugger.logPriority >= 2)
						{
							global::DG.Tweening.Core.Debugger.LogNestedTween(t);
						}
					}
					else
					{
						global::DG.Tweening.Core.TweenManager.SmoothRewind(t);
					}
				}
				else if (global::DG.Tweening.Core.Debugger.logPriority >= 2)
				{
					global::DG.Tweening.Core.Debugger.LogInvalidTween(t);
				}
			}
			else if (global::DG.Tweening.Core.Debugger.logPriority >= 2)
			{
				global::DG.Tweening.Core.Debugger.LogNullTween(null);
			}
		}

		public static void TogglePause(this Tween t)
		{
			if (t != null)
			{
				if (t.active)
				{
					if (t.isSequenced)
					{
						if (global::DG.Tweening.Core.Debugger.logPriority >= 2)
						{
							global::DG.Tweening.Core.Debugger.LogNestedTween(t);
						}
					}
					else
					{
						global::DG.Tweening.Core.TweenManager.TogglePause(t);
					}
				}
				else if (global::DG.Tweening.Core.Debugger.logPriority >= 2)
				{
					global::DG.Tweening.Core.Debugger.LogInvalidTween(t);
				}
			}
			else if (global::DG.Tweening.Core.Debugger.logPriority >= 2)
			{
				global::DG.Tweening.Core.Debugger.LogNullTween(null);
			}
		}

		public static void GotoWaypoint(this Tween t, int waypointIndex, bool andPlay = false)
		{
			if (t != null)
			{
				if (t.active)
				{
					if (t.isSequenced)
					{
						if (global::DG.Tweening.Core.Debugger.logPriority >= 2)
						{
							global::DG.Tweening.Core.Debugger.LogNestedTween(t);
						}
					}
					else if (t is global::DG.Tweening.Core.TweenerCore<global::UnityEngine.Vector3, global::DG.Tweening.Plugins.Core.PathCore.Path, global::DG.Tweening.Plugins.Options.PathOptions>)
					{
						global::DG.Tweening.Core.TweenerCore<global::UnityEngine.Vector3, global::DG.Tweening.Plugins.Core.PathCore.Path, global::DG.Tweening.Plugins.Options.PathOptions> tweenerCore = t as global::DG.Tweening.Core.TweenerCore<global::UnityEngine.Vector3, global::DG.Tweening.Plugins.Core.PathCore.Path, global::DG.Tweening.Plugins.Options.PathOptions>;
						if (!tweenerCore.startupDone)
						{
							global::DG.Tweening.Core.TweenManager.ForceInit(tweenerCore);
						}
						global::DG.Tweening.Plugins.Core.PathCore.Path changeValue = tweenerCore.changeValue;
						int num2;
						if ((uint)waypointIndex >> 31 << 31 == 0)
						{
							int num = changeValue.wps.Length;
							num2 = ((((num + -1 >= waypointIndex) ? waypointIndex : (num + -1)) + 1 >= 1) ? (((num + -1 >= waypointIndex) ? waypointIndex : (num + -1)) + 1) : 0);
						}
						else
						{
							num2 = 1;
						}
						float num6;
						if (num2 != 0)
						{
							float[] wpLengths = changeValue.wpLengths;
							long num3 = 0L;
							float num4 = 0f;
							float num5;
							while (true)
							{
								num5 = wpLengths[(nint)num3];
								if ((uint)num2 == num3 + 1L)
								{
									break;
								}
								num3++;
								num4 += num5;
							}
							num6 = num4 + num5;
						}
						else
						{
							num6 = 0f;
						}
						LoopType loopType = tweenerCore.loopType;
						float length = changeValue.length;
						float duration;
						int completedLoops;
						float num7;
						if (loopType == LoopType.Yoyo)
						{
							float position = tweenerCore.position;
							duration = tweenerCore.duration;
							completedLoops = tweenerCore.completedLoops;
							num7 = ((((((position < duration) ? 1 : 0) & 1) ^ (completedLoops & 1)) == 0) ? (1f - num6 / length) : (num6 / length));
						}
						else
						{
							completedLoops = tweenerCore.completedLoops;
							duration = tweenerCore.duration;
							num7 = num6 / length;
						}
						global::DG.Tweening.Core.TweenManager.Goto(tweenerCore, num7 * duration + duration * (float)(completedLoops - (tweenerCore.isComplete ? 1 : 0)), andPlay);
					}
					else if (global::DG.Tweening.Core.Debugger.logPriority >= 2)
					{
						global::DG.Tweening.Core.Debugger.LogNonPathTween(t);
					}
				}
				else if (global::DG.Tweening.Core.Debugger.logPriority >= 2)
				{
					global::DG.Tweening.Core.Debugger.LogInvalidTween(t);
				}
			}
			else if (global::DG.Tweening.Core.Debugger.logPriority >= 2)
			{
				global::DG.Tweening.Core.Debugger.LogNullTween(null);
			}
		}

		public static global::UnityEngine.YieldInstruction WaitForCompletion(this Tween t)
		{
			if (t.active)
			{
				global::DG.Tweening.Core.DOTweenComponent instance = DOTween.instance;
				return instance.StartCoroutine(instance.WaitForCompletion(t));
			}
			if (global::DG.Tweening.Core.Debugger.logPriority >= 1)
			{
				global::DG.Tweening.Core.Debugger.LogInvalidTween(t);
			}
			return null;
		}

		public static global::UnityEngine.YieldInstruction WaitForRewind(this Tween t)
		{
			if (t.active)
			{
				global::DG.Tweening.Core.DOTweenComponent instance = DOTween.instance;
				return instance.StartCoroutine(instance.WaitForRewind(t));
			}
			if (global::DG.Tweening.Core.Debugger.logPriority >= 1)
			{
				global::DG.Tweening.Core.Debugger.LogInvalidTween(t);
			}
			return null;
		}

		public static global::UnityEngine.YieldInstruction WaitForKill(this Tween t)
		{
			if (t.active)
			{
				global::DG.Tweening.Core.DOTweenComponent instance = DOTween.instance;
				return instance.StartCoroutine(instance.WaitForKill(t));
			}
			if (global::DG.Tweening.Core.Debugger.logPriority >= 1)
			{
				global::DG.Tweening.Core.Debugger.LogInvalidTween(t);
			}
			return null;
		}

		public static global::UnityEngine.YieldInstruction WaitForElapsedLoops(this Tween t, int elapsedLoops)
		{
			if (t.active)
			{
				global::DG.Tweening.Core.DOTweenComponent instance = DOTween.instance;
				return instance.StartCoroutine(instance.WaitForElapsedLoops(t, elapsedLoops));
			}
			if (global::DG.Tweening.Core.Debugger.logPriority >= 1)
			{
				global::DG.Tweening.Core.Debugger.LogInvalidTween(t);
			}
			return null;
		}

		public static global::UnityEngine.YieldInstruction WaitForPosition(this Tween t, float position)
		{
			if (t.active)
			{
				global::DG.Tweening.Core.DOTweenComponent instance = DOTween.instance;
				return instance.StartCoroutine(instance.WaitForPosition(t, position));
			}
			if (global::DG.Tweening.Core.Debugger.logPriority >= 1)
			{
				global::DG.Tweening.Core.Debugger.LogInvalidTween(t);
			}
			return null;
		}

		public static global::UnityEngine.Coroutine WaitForStart(this Tween t)
		{
			if (t.active)
			{
				global::DG.Tweening.Core.DOTweenComponent instance = DOTween.instance;
				return instance.StartCoroutine(instance.WaitForStart(t));
			}
			if (global::DG.Tweening.Core.Debugger.logPriority >= 1)
			{
				global::DG.Tweening.Core.Debugger.LogInvalidTween(t);
			}
			return null;
		}

		public static int CompletedLoops(this Tween t)
		{
			if (t.active)
			{
				return t.completedLoops;
			}
			if (global::DG.Tweening.Core.Debugger.logPriority >= 1)
			{
				global::DG.Tweening.Core.Debugger.LogInvalidTween(t);
			}
			return 0;
		}

		public static float Delay(this Tween t)
		{
			if (t.active)
			{
				return t.delay;
			}
			if (global::DG.Tweening.Core.Debugger.logPriority < 1)
			{
				return 0f;
			}
			global::DG.Tweening.Core.Debugger.LogInvalidTween(t);
			return 0f;
		}

		public static float Duration(this Tween t, bool includeLoops = true)
		{
			if (t.active)
			{
				if (includeLoops)
				{
					int loops = t.loops;
					if (loops != -1)
					{
						return t.duration * (float)loops;
					}
					return float.PositiveInfinity;
				}
				return t.duration;
			}
			if (global::DG.Tweening.Core.Debugger.logPriority < 1)
			{
				return 0f;
			}
			global::DG.Tweening.Core.Debugger.LogInvalidTween(t);
			return 0f;
		}

		public static float Elapsed(this Tween t, bool includeLoops = true)
		{
			float num;
			if (t.active)
			{
				num = t.position;
				if (includeLoops)
				{
					float duration = t.duration;
					num += duration * (float)(t.completedLoops - (((num >= duration) ? 1 : 0) & 1));
				}
			}
			else if (global::DG.Tweening.Core.Debugger.logPriority < 1)
			{
				num = 0f;
			}
			else
			{
				global::DG.Tweening.Core.Debugger.LogInvalidTween(t);
				num = 0f;
			}
			return num;
		}

		public static float ElapsedPercentage(this Tween t, bool includeLoops = true)
		{
			if (t.active)
			{
				float position = t.position;
				float duration = t.duration;
				if (includeLoops)
				{
					return (position + duration * (float)(t.completedLoops - (((position >= duration) ? 1 : 0) & 1))) / t.fullDuration;
				}
				return position / duration;
			}
			if (global::DG.Tweening.Core.Debugger.logPriority < 1)
			{
				return 0f;
			}
			global::DG.Tweening.Core.Debugger.LogInvalidTween(t);
			return 0f;
		}

		public static float ElapsedDirectionalPercentage(this Tween t)
		{
			if (t.active)
			{
				float position = t.position;
				int completedLoops = t.completedLoops;
				float duration = t.duration;
				if (completedLoops < 1)
				{
					return position / duration;
				}
				if (t.loopType != LoopType.Yoyo)
				{
					return position / duration;
				}
				if (t.isComplete)
				{
					if ((completedLoops & 1) != 0)
					{
						return position / duration;
					}
				}
				else if ((completedLoops & 1) == 0)
				{
					return position / duration;
				}
				return 1f - position / duration;
			}
			if (global::DG.Tweening.Core.Debugger.logPriority < 1)
			{
				return 0f;
			}
			global::DG.Tweening.Core.Debugger.LogInvalidTween(t);
			return 0f;
		}

		public static bool IsActive(this Tween t)
		{
			return t.active;
		}

		public static bool IsBackwards(this Tween t)
		{
			if (t.active)
			{
				return t.isBackwards;
			}
			if (global::DG.Tweening.Core.Debugger.logPriority >= 1)
			{
				global::DG.Tweening.Core.Debugger.LogInvalidTween(t);
			}
			return false;
		}

		public static bool IsComplete(this Tween t)
		{
			if (t.active)
			{
				return t.isComplete;
			}
			if (global::DG.Tweening.Core.Debugger.logPriority >= 1)
			{
				global::DG.Tweening.Core.Debugger.LogInvalidTween(t);
			}
			return false;
		}

		public static bool IsInitialized(this Tween t)
		{
			if (t.active)
			{
				return t.startupDone;
			}
			if (global::DG.Tweening.Core.Debugger.logPriority >= 1)
			{
				global::DG.Tweening.Core.Debugger.LogInvalidTween(t);
			}
			return false;
		}

		public static bool IsPlaying(this Tween t)
		{
			if (t.active)
			{
				return t.isPlaying;
			}
			if (global::DG.Tweening.Core.Debugger.logPriority >= 1)
			{
				global::DG.Tweening.Core.Debugger.LogInvalidTween(t);
			}
			return false;
		}

		public static int Loops(this Tween t)
		{
			if (t.active)
			{
				return t.loops;
			}
			if (global::DG.Tweening.Core.Debugger.logPriority >= 1)
			{
				global::DG.Tweening.Core.Debugger.LogInvalidTween(t);
			}
			return 0;
		}

		public static global::UnityEngine.Vector3 PathGetPoint(this Tween t, float pathPercentage)
		{
			float perc = ((!(pathPercentage > 1f)) ? ((pathPercentage < 0f) ? 0f : pathPercentage) : 1f);
			float z;
			float y2;
			float x2;
			if (t != null)
			{
				if (t.active)
				{
					if (t.isSequenced)
					{
						if (global::DG.Tweening.Core.Debugger.logPriority >= 2)
						{
							global::DG.Tweening.Core.Debugger.LogNestedTween(t);
						}
					}
					else if (t is global::DG.Tweening.Core.TweenerCore<global::UnityEngine.Vector3, global::DG.Tweening.Plugins.Core.PathCore.Path, global::DG.Tweening.Plugins.Options.PathOptions>)
					{
						global::DG.Tweening.Plugins.Core.PathCore.Path endValue = (t as global::DG.Tweening.Core.TweenerCore<global::UnityEngine.Vector3, global::DG.Tweening.Plugins.Core.PathCore.Path, global::DG.Tweening.Plugins.Options.PathOptions>).endValue;
						if (endValue.isFinalized)
						{
							global::UnityEngine.Vector3 point = endValue.GetPoint(perc, convertToConstantPerc: true);
							float x = point.x;
							float y = point.y;
							z = point.z;
							y2 = y;
							x2 = x;
							return new global::UnityEngine.Vector3
							{
								x = x2,
								y = y2,
								z = z
							};
						}
						if (global::DG.Tweening.Core.Debugger.logPriority >= 2)
						{
							global::DG.Tweening.Core.Debugger.LogWarning("The path is not finalized yet");
						}
					}
					else if (global::DG.Tweening.Core.Debugger.logPriority >= 2)
					{
						global::DG.Tweening.Core.Debugger.LogNonPathTween(t);
					}
				}
				else if (global::DG.Tweening.Core.Debugger.logPriority >= 2)
				{
					global::DG.Tweening.Core.Debugger.LogInvalidTween(t);
				}
			}
			else if (global::DG.Tweening.Core.Debugger.logPriority >= 2)
			{
				global::DG.Tweening.Core.Debugger.LogNullTween(null);
			}
			x2 = global::UnityEngine.Vector3.zero.x;
			y2 = global::UnityEngine.Vector3.zero.y;
			z = global::UnityEngine.Vector3.zero.z;
			return new global::UnityEngine.Vector3
			{
				x = x2,
				y = y2,
				z = z
			};
		}

		public static global::UnityEngine.Vector3[] PathGetDrawPoints(this Tween t, int subdivisionsXSegment = 10)
		{
			if (t != null)
			{
				if (t.active)
				{
					if (t.isSequenced)
					{
						if (global::DG.Tweening.Core.Debugger.logPriority >= 2)
						{
							global::DG.Tweening.Core.Debugger.LogNestedTween(t);
						}
					}
					else if (t is global::DG.Tweening.Core.TweenerCore<global::UnityEngine.Vector3, global::DG.Tweening.Plugins.Core.PathCore.Path, global::DG.Tweening.Plugins.Options.PathOptions>)
					{
						global::DG.Tweening.Plugins.Core.PathCore.Path endValue = (t as global::DG.Tweening.Core.TweenerCore<global::UnityEngine.Vector3, global::DG.Tweening.Plugins.Core.PathCore.Path, global::DG.Tweening.Plugins.Options.PathOptions>).endValue;
						if (endValue.isFinalized)
						{
							return global::DG.Tweening.Plugins.Core.PathCore.Path.GetDrawPoints(endValue, subdivisionsXSegment);
						}
						if (global::DG.Tweening.Core.Debugger.logPriority >= 2)
						{
							global::DG.Tweening.Core.Debugger.LogWarning("The path is not finalized yet");
						}
					}
					else if (global::DG.Tweening.Core.Debugger.logPriority >= 2)
					{
						global::DG.Tweening.Core.Debugger.LogNonPathTween(t);
					}
				}
				else if (global::DG.Tweening.Core.Debugger.logPriority >= 2)
				{
					global::DG.Tweening.Core.Debugger.LogInvalidTween(t);
				}
			}
			else if (global::DG.Tweening.Core.Debugger.logPriority >= 2)
			{
				global::DG.Tweening.Core.Debugger.LogNullTween(null);
			}
			return null;
		}

		public static float PathLength(this Tween t)
		{
			if (t != null)
			{
				if (t.active)
				{
					if (t.isSequenced)
					{
						if (global::DG.Tweening.Core.Debugger.logPriority < 2)
						{
							return -1f;
						}
						global::DG.Tweening.Core.Debugger.LogNestedTween(t);
						return -1f;
					}
					if (t is global::DG.Tweening.Core.TweenerCore<global::UnityEngine.Vector3, global::DG.Tweening.Plugins.Core.PathCore.Path, global::DG.Tweening.Plugins.Options.PathOptions>)
					{
						global::DG.Tweening.Plugins.Core.PathCore.Path endValue = (t as global::DG.Tweening.Core.TweenerCore<global::UnityEngine.Vector3, global::DG.Tweening.Plugins.Core.PathCore.Path, global::DG.Tweening.Plugins.Options.PathOptions>).endValue;
						if (endValue.isFinalized)
						{
							return endValue.length;
						}
						if (global::DG.Tweening.Core.Debugger.logPriority < 2)
						{
							return -1f;
						}
						global::DG.Tweening.Core.Debugger.LogWarning("The path is not finalized yet");
						return -1f;
					}
					if (global::DG.Tweening.Core.Debugger.logPriority < 2)
					{
						return -1f;
					}
					global::DG.Tweening.Core.Debugger.LogNonPathTween(t);
					return -1f;
				}
				if (global::DG.Tweening.Core.Debugger.logPriority < 2)
				{
					return -1f;
				}
				global::DG.Tweening.Core.Debugger.LogInvalidTween(t);
				return -1f;
			}
			if (global::DG.Tweening.Core.Debugger.logPriority < 2)
			{
				return -1f;
			}
			global::DG.Tweening.Core.Debugger.LogNullTween(null);
			return -1f;
		}
	}
}
