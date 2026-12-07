using System;
using DG.Tweening.Core;
using DG.Tweening.Core.Easing;
using DG.Tweening.Plugins;
using DG.Tweening.Plugins.Core.PathCore;
using DG.Tweening.Plugins.Options;
using UnityEngine;

namespace DG.Tweening
{
	public static class TweenSettingsExtensions
	{
		public static T SetAutoKill<T>(this T t) where T : Tween
		{
			if (t != null)
			{
				if (!t.active)
				{
					return t;
				}
				if (t.creationLocked)
				{
					return t;
				}
				t.autoKill = true;
				return t;
			}
			return t;
		}

		public static T SetAutoKill<T>(this T t, bool autoKillOnCompletion) where T : Tween
		{
			if (t != null)
			{
				if (!t.active)
				{
					return t;
				}
				if (t.creationLocked)
				{
					return t;
				}
				t.autoKill = autoKillOnCompletion;
				return t;
			}
			return t;
		}

		public static T SetId<T>(this T t, object id) where T : Tween
		{
			if (t != null)
			{
				if (!t.active)
				{
					return t;
				}
				t.id = id;
			}
			return t;
		}

		public static T SetTarget<T>(this T t, object target) where T : Tween
		{
			if (t != null)
			{
				if (!t.active)
				{
					return t;
				}
				t.target = target;
			}
			return t;
		}

		public static T SetLoops<T>(this T t, int loops) where T : Tween
		{
			if (t != null)
			{
				if (!t.active)
				{
					return t;
				}
				if (t.creationLocked)
				{
					return t;
				}
				TweenType tweenType = t.tweenType;
				t.loops = ((loops < -1) ? (-1) : ((loops == 0) ? 1 : loops));
				if (tweenType != TweenType.Tweener)
				{
					return t;
				}
				if (((loops < -1) ? 1 : ((loops != 0) ? ((uint)loops >> 31) : 0)) << 31 == 0)
				{
					t.fullDuration = t.duration * (float)((loops < -1) ? (-1) : ((loops == 0) ? 1 : loops));
					return t;
				}
				t.fullDuration = float.PositiveInfinity;
				return t;
			}
			return t;
		}

		public static T SetLoops<T>(this T t, int loops, LoopType loopType) where T : Tween
		{
			if (t != null)
			{
				if (!t.active)
				{
					return t;
				}
				if (t.creationLocked)
				{
					return t;
				}
				TweenType tweenType = t.tweenType;
				t.loops = ((loops < -1) ? (-1) : ((loops == 0) ? 1 : loops));
				t.loopType = loopType;
				if (tweenType != TweenType.Tweener)
				{
					return t;
				}
				if (((loops < -1) ? 1 : ((loops != 0) ? ((uint)loops >> 31) : 0)) << 31 == 0)
				{
					t.fullDuration = t.duration * (float)((loops < -1) ? (-1) : ((loops == 0) ? 1 : loops));
					return t;
				}
				t.fullDuration = float.PositiveInfinity;
				return t;
			}
			return t;
		}

		public static T SetEase<T>(this T t, Ease ease) where T : Tween
		{
			if (t != null)
			{
				if (!t.active)
				{
					return t;
				}
				t.easeType = ease;
				if (global::DG.Tweening.Core.Easing.EaseManager.IsFlashEase(ease))
				{
					float easeOvershootOrAmplitude = t.easeOvershootOrAmplitude;
					float easeOvershootOrAmplitude2;
					if (easeOvershootOrAmplitude == float.PositiveInfinity)
					{
						easeOvershootOrAmplitude2 = -2.1474836E+09f;
					}
					else
					{
						float num = easeOvershootOrAmplitude;
						easeOvershootOrAmplitude2 = ((num == num) ? ((!(num < 2.1474836E+09f)) ? int.MaxValue : ((num > -2.1474836E+09f) ? ((int)num) : int.MinValue)) : 0);
					}
					t.easeOvershootOrAmplitude = easeOvershootOrAmplitude2;
				}
				t.customEase = null;
			}
			return t;
		}

		public static T SetEase<T>(this T t, Ease ease, float overshoot) where T : Tween
		{
			if (t != null)
			{
				if (!t.active)
				{
					return t;
				}
				t.easeType = ease;
				bool flag = global::DG.Tweening.Core.Easing.EaseManager.IsFlashEase(ease);
				t.customEase = null;
				float easeOvershootOrAmplitude;
				if (flag)
				{
					if (overshoot == float.PositiveInfinity)
					{
						easeOvershootOrAmplitude = -2.1474836E+09f;
					}
					else
					{
						easeOvershootOrAmplitude = ((overshoot == overshoot) ? ((!(overshoot < 2.1474836E+09f)) ? int.MaxValue : ((overshoot > -2.1474836E+09f) ? ((int)overshoot) : int.MinValue)) : 0);
					}
				}
				else
				{
					easeOvershootOrAmplitude = overshoot;
				}
				t.easeOvershootOrAmplitude = easeOvershootOrAmplitude;
			}
			return t;
		}

		public static T SetEase<T>(this T t, Ease ease, float amplitude, float period) where T : Tween
		{
			if (t != null)
			{
				if (!t.active)
				{
					return t;
				}
				t.easeType = ease;
				bool flag = global::DG.Tweening.Core.Easing.EaseManager.IsFlashEase(ease);
				t.customEase = null;
				float easeOvershootOrAmplitude;
				if (flag)
				{
					if (amplitude == float.PositiveInfinity)
					{
						easeOvershootOrAmplitude = -2.1474836E+09f;
					}
					else
					{
						easeOvershootOrAmplitude = ((amplitude == amplitude) ? ((!(amplitude < 2.1474836E+09f)) ? int.MaxValue : ((amplitude > -2.1474836E+09f) ? ((int)amplitude) : int.MinValue)) : 0);
					}
				}
				else
				{
					easeOvershootOrAmplitude = amplitude;
				}
				t.easeOvershootOrAmplitude = easeOvershootOrAmplitude;
				t.easePeriod = period;
			}
			return t;
		}

		public static T SetEase<T>(this T t, global::UnityEngine.AnimationCurve animCurve) where T : Tween
		{
			if (t != null)
			{
				if (!t.active)
				{
					return t;
				}
				t.easeType = Ease.INTERNAL_Custom;
				t.customEase = new global::DG.Tweening.Core.Easing.EaseCurve(animCurve).Evaluate;
			}
			return t;
		}

		public static T SetEase<T>(this T t, EaseFunction customEase) where T : Tween
		{
			if (t != null)
			{
				if (!t.active)
				{
					return t;
				}
				t.customEase = customEase;
				t.easeType = Ease.INTERNAL_Custom;
			}
			return t;
		}

		public static T SetRecyclable<T>(this T t) where T : Tween
		{
			if (t != null)
			{
				if (!t.active)
				{
					return t;
				}
				t.isRecyclable = true;
			}
			return t;
		}

		public static T SetRecyclable<T>(this T t, bool recyclable) where T : Tween
		{
			if (t != null)
			{
				if (!t.active)
				{
					return t;
				}
				t.isRecyclable = recyclable;
			}
			return t;
		}

		public static T SetUpdate<T>(this T t, bool isIndependentUpdate) where T : Tween
		{
			if (t != null)
			{
				if (!t.active)
				{
					return t;
				}
				global::DG.Tweening.Core.TweenManager.SetUpdateType(t, DOTween.defaultUpdateType, isIndependentUpdate);
			}
			return t;
		}

		public static T SetUpdate<T>(this T t, UpdateType updateType) where T : Tween
		{
			if (t != null)
			{
				if (!t.active)
				{
					return t;
				}
				global::DG.Tweening.Core.TweenManager.SetUpdateType(t, updateType, DOTween.defaultTimeScaleIndependent);
			}
			return t;
		}

		public static T SetUpdate<T>(this T t, UpdateType updateType, bool isIndependentUpdate) where T : Tween
		{
			if (t != null)
			{
				if (!t.active)
				{
					return t;
				}
				global::DG.Tweening.Core.TweenManager.SetUpdateType(t, updateType, isIndependentUpdate);
			}
			return t;
		}

		public static T OnStart<T>(this T t, TweenCallback action) where T : Tween
		{
			if (t != null)
			{
				if (!t.active)
				{
					return t;
				}
				t.onStart = action;
			}
			return t;
		}

		public static T OnPlay<T>(this T t, TweenCallback action) where T : Tween
		{
			if (t != null)
			{
				if (!t.active)
				{
					return t;
				}
				t.onPlay = action;
			}
			return t;
		}

		public static T OnPause<T>(this T t, TweenCallback action) where T : Tween
		{
			if (t != null)
			{
				if (!t.active)
				{
					return t;
				}
				t.onPause = action;
			}
			return t;
		}

		public static T OnRewind<T>(this T t, TweenCallback action) where T : Tween
		{
			if (t != null)
			{
				if (!t.active)
				{
					return t;
				}
				t.onRewind = action;
			}
			return t;
		}

		public static T OnUpdate<T>(this T t, TweenCallback action) where T : Tween
		{
			if (t != null)
			{
				if (!t.active)
				{
					return t;
				}
				t.onUpdate = action;
			}
			return t;
		}

		public static T OnStepComplete<T>(this T t, TweenCallback action) where T : Tween
		{
			if (t != null)
			{
				if (!t.active)
				{
					return t;
				}
				t.onStepComplete = action;
			}
			return t;
		}

		public static T OnComplete<T>(this T t, TweenCallback action) where T : Tween
		{
			if (t != null)
			{
				if (!t.active)
				{
					return t;
				}
				t.onComplete = action;
			}
			return t;
		}

		public static T OnKill<T>(this T t, TweenCallback action) where T : Tween
		{
			if (t != null)
			{
				if (!t.active)
				{
					return t;
				}
				t.onKill = action;
			}
			return t;
		}

		public static T OnWaypointChange<T>(this T t, TweenCallback<int> action) where T : Tween
		{
			if (t != null)
			{
				if (!t.active)
				{
					return t;
				}
				t.onWaypointChange = action;
			}
			return t;
		}

		public static T SetAs<T>(this T t, Tween asTween) where T : Tween
		{
			if (t != null)
			{
				if (!t.active)
				{
					return t;
				}
				if (t.creationLocked)
				{
					return t;
				}
				t.timeScale = asTween.timeScale;
				t.isBackwards = asTween.isBackwards;
				global::DG.Tweening.Core.TweenManager.SetUpdateType(t, asTween.updateType, asTween.isIndependentUpdate);
				t.id = asTween.id;
				t.onStart = asTween.onStart;
				t.onPlay = asTween.onPlay;
				t.onRewind = asTween.onRewind;
				t.onUpdate = asTween.onUpdate;
				t.onStepComplete = asTween.onStepComplete;
				t.onComplete = asTween.onComplete;
				t.onKill = asTween.onKill;
				t.onWaypointChange = asTween.onWaypointChange;
				t.isRecyclable = asTween.isRecyclable;
				t.isSpeedBased = asTween.isSpeedBased;
				t.autoKill = asTween.autoKill;
				int loops = asTween.loops;
				LoopType loopType = asTween.loopType;
				TweenType tweenType = t.tweenType;
				t.loops = loops;
				t.loopType = loopType;
				if (tweenType == TweenType.Tweener)
				{
					t.fullDuration = (((uint)loops >> 31 << 31 != 0) ? float.PositiveInfinity : (t.duration * (float)loops));
				}
				t.delayComplete = (t.delay = asTween.delay) <= 0f;
				t.isRelative = asTween.isRelative;
				t.easeType = asTween.easeType;
				t.customEase = asTween.customEase;
				float easeOvershootOrAmplitude = asTween.easeOvershootOrAmplitude;
				float easePeriod = asTween.easePeriod;
				t.easeOvershootOrAmplitude = easeOvershootOrAmplitude;
				t.easePeriod = easePeriod;
			}
			return t;
		}

		public static T SetAs<T>(this T t, TweenParams tweenParams) where T : Tween
		{
			if (t != null)
			{
				if (!t.active)
				{
					return t;
				}
				if (t.creationLocked)
				{
					return t;
				}
				global::DG.Tweening.Core.TweenManager.SetUpdateType(t, tweenParams.updateType, tweenParams.isIndependentUpdate);
				t.id = tweenParams.id;
				t.onStart = tweenParams.onStart;
				t.onPlay = tweenParams.onPlay;
				t.onRewind = tweenParams.onRewind;
				t.onUpdate = tweenParams.onUpdate;
				t.onStepComplete = tweenParams.onStepComplete;
				t.onComplete = tweenParams.onComplete;
				t.onKill = tweenParams.onKill;
				t.onWaypointChange = tweenParams.onWaypointChange;
				t.isRecyclable = tweenParams.isRecyclable;
				t.isSpeedBased = tweenParams.isSpeedBased;
				t.autoKill = tweenParams.autoKill;
				int loops = tweenParams.loops;
				LoopType loopType = tweenParams.loopType;
				TweenType tweenType = t.tweenType;
				t.loops = loops;
				t.loopType = loopType;
				if (tweenType == TweenType.Tweener)
				{
					t.fullDuration = (((uint)loops >> 31 << 31 != 0) ? float.PositiveInfinity : (t.duration * (float)loops));
				}
				t.delayComplete = (t.delay = tweenParams.delay) <= 0f;
				t.isRelative = tweenParams.isRelative;
				Ease ease = tweenParams.easeType;
				if (ease == Ease.Unset)
				{
					ease = ((tweenType == TweenType.Sequence) ? Ease.Linear : DOTween.defaultEaseType);
				}
				t.easeType = ease;
				t.customEase = tweenParams.customEase;
				float easeOvershootOrAmplitude = tweenParams.easeOvershootOrAmplitude;
				float easePeriod = tweenParams.easePeriod;
				t.easeOvershootOrAmplitude = easeOvershootOrAmplitude;
				t.easePeriod = easePeriod;
			}
			return t;
		}

		public static Sequence Append(this Sequence s, Tween t)
		{
			if (s == null)
			{
				return null;
			}
			if (!s.active)
			{
				return s;
			}
			if (t == null)
			{
				return s;
			}
			if (s.creationLocked)
			{
				return s;
			}
			if (!t.active)
			{
				return s;
			}
			if (t.isSequenced)
			{
				return s;
			}
			return Sequence.DoInsert(s, t, s.duration);
		}

		public static Sequence Prepend(this Sequence s, Tween t)
		{
			if (s == null)
			{
				return null;
			}
			if (!s.active)
			{
				return s;
			}
			if (t == null)
			{
				return s;
			}
			if (s.creationLocked)
			{
				return s;
			}
			if (!t.active)
			{
				return s;
			}
			if (t.isSequenced)
			{
				return s;
			}
			return Sequence.DoPrepend(s, t);
		}

		public static Sequence Join(this Sequence s, Tween t)
		{
			if (s == null)
			{
				return null;
			}
			if (!s.active)
			{
				return s;
			}
			if (t == null)
			{
				return s;
			}
			if (s.creationLocked)
			{
				return s;
			}
			if (!t.active)
			{
				return s;
			}
			if (t.isSequenced)
			{
				return s;
			}
			return Sequence.DoInsert(s, t, s.lastTweenInsertTime);
		}

		public static Sequence Insert(this Sequence s, float atPosition, Tween t)
		{
			if (s == null)
			{
				return null;
			}
			if (!s.active)
			{
				return s;
			}
			if (t == null)
			{
				return s;
			}
			if (s.creationLocked)
			{
				return s;
			}
			if (!t.active)
			{
				return s;
			}
			if (t.isSequenced)
			{
				return s;
			}
			return Sequence.DoInsert(s, t, atPosition);
		}

		public static Sequence AppendInterval(this Sequence s, float interval)
		{
			if (s != null)
			{
				if (!s.active)
				{
					return s;
				}
				if (s.creationLocked)
				{
					return s;
				}
				s.duration = (s.lastTweenInsertTime = s.duration) + interval;
				return s;
			}
			return s;
		}

		public static Sequence PrependInterval(this Sequence s, float interval)
		{
			if (s == null)
			{
				return null;
			}
			if (!s.active)
			{
				return s;
			}
			if (s.creationLocked)
			{
				return s;
			}
			return Sequence.DoPrependInterval(s, interval);
		}

		public static Sequence AppendCallback(this Sequence s, TweenCallback callback)
		{
			if (s == null)
			{
				return null;
			}
			if (!s.active)
			{
				return s;
			}
			if (callback == null)
			{
				return s;
			}
			if (s.creationLocked)
			{
				return s;
			}
			return Sequence.DoInsertCallback(s, callback, s.duration);
		}

		public static Sequence PrependCallback(this Sequence s, TweenCallback callback)
		{
			if (s == null)
			{
				return null;
			}
			if (!s.active)
			{
				return s;
			}
			if (callback == null)
			{
				return s;
			}
			if (s.creationLocked)
			{
				return s;
			}
			return Sequence.DoInsertCallback(s, callback, 0f);
		}

		public static Sequence InsertCallback(this Sequence s, float atPosition, TweenCallback callback)
		{
			if (s == null)
			{
				return null;
			}
			if (!s.active)
			{
				return s;
			}
			if (callback == null)
			{
				return s;
			}
			if (s.creationLocked)
			{
				return s;
			}
			return Sequence.DoInsertCallback(s, callback, atPosition);
		}

		public static T From<T>(this T t) where T : Tweener
		{
			if (t != null)
			{
				if (!t.active)
				{
					return t;
				}
				if (t.creationLocked)
				{
					return t;
				}
				if (!t.isFromAllowed)
				{
					return t;
				}
				t.isFrom = true;
				Tweener tweener = t.SetFrom(relative: false);
			}
			return t;
		}

		public static T From<T>(this T t, bool isRelative) where T : Tweener
		{
			if (t != null)
			{
				if (!t.active)
				{
					return t;
				}
				if (t.creationLocked)
				{
					return t;
				}
				if (!t.isFromAllowed)
				{
					return t;
				}
				t.isFrom = true;
				if (isRelative)
				{
					bool isBlendable = t.isBlendable;
					Tweener tweener = t.SetFrom(!isBlendable);
				}
				else
				{
					Tweener tweener2 = t.SetFrom(relative: false);
				}
			}
			return t;
		}

		public static T SetDelay<T>(this T t, float delay) where T : Tween
		{
			if (t != null)
			{
				if (!t.active)
				{
					return t;
				}
				if (t.creationLocked)
				{
					return t;
				}
				if (t.tweenType == TweenType.Sequence)
				{
					Sequence sequence = (t as Sequence).PrependInterval(delay);
				}
				else
				{
					t.delay = delay;
					t.delayComplete = delay <= 0f;
				}
			}
			return t;
		}

		public static T SetRelative<T>(this T t) where T : Tween
		{
			if (t != null)
			{
				if (!t.active)
				{
					return t;
				}
				if (t.creationLocked)
				{
					return t;
				}
				if (t.isFrom)
				{
					return t;
				}
				if (t.isBlendable)
				{
					return t;
				}
				t.isRelative = true;
				return t;
			}
			return t;
		}

		public static T SetRelative<T>(this T t, bool isRelative) where T : Tween
		{
			if (t != null)
			{
				if (!t.active)
				{
					return t;
				}
				if (t.creationLocked)
				{
					return t;
				}
				if (t.isFrom)
				{
					return t;
				}
				if (t.isBlendable)
				{
					return t;
				}
				t.isRelative = isRelative;
				return t;
			}
			return t;
		}

		public static T SetSpeedBased<T>(this T t) where T : Tween
		{
			if (t != null)
			{
				if (!t.active)
				{
					return t;
				}
				if (t.creationLocked)
				{
					return t;
				}
				t.isSpeedBased = true;
				return t;
			}
			return t;
		}

		public static T SetSpeedBased<T>(this T t, bool isSpeedBased) where T : Tween
		{
			if (t != null)
			{
				if (!t.active)
				{
					return t;
				}
				if (t.creationLocked)
				{
					return t;
				}
				t.isSpeedBased = isSpeedBased;
				return t;
			}
			return t;
		}

		public static Tweener SetOptions(this global::DG.Tweening.Core.TweenerCore<float, float, global::DG.Tweening.Plugins.Options.FloatOptions> t, bool snapping)
		{
			if (t != null)
			{
				if (!t.active)
				{
					return t;
				}
				t.plugOptions = new global::DG.Tweening.Plugins.Options.FloatOptions
				{
					snapping = snapping
				};
			}
			return t;
		}

		public static Tweener SetOptions(this global::DG.Tweening.Core.TweenerCore<global::UnityEngine.Vector2, global::UnityEngine.Vector2, global::DG.Tweening.Plugins.Options.VectorOptions> t, bool snapping)
		{
			if (t != null)
			{
				if (!t.active)
				{
					return t;
				}
				t.plugOptions.snapping = snapping;
			}
			return t;
		}

		public static Tweener SetOptions(this global::DG.Tweening.Core.TweenerCore<global::UnityEngine.Vector2, global::UnityEngine.Vector2, global::DG.Tweening.Plugins.Options.VectorOptions> t, AxisConstraint axisConstraint, bool snapping = false)
		{
			if (t != null)
			{
				if (!t.active)
				{
					return t;
				}
				t.plugOptions.axisConstraint = axisConstraint;
				t.plugOptions.snapping = snapping;
			}
			return t;
		}

		public static Tweener SetOptions(this global::DG.Tweening.Core.TweenerCore<global::UnityEngine.Vector3, global::UnityEngine.Vector3, global::DG.Tweening.Plugins.Options.VectorOptions> t, bool snapping)
		{
			if (t != null)
			{
				if (!t.active)
				{
					return t;
				}
				t.plugOptions.snapping = snapping;
			}
			return t;
		}

		public static Tweener SetOptions(this global::DG.Tweening.Core.TweenerCore<global::UnityEngine.Vector3, global::UnityEngine.Vector3, global::DG.Tweening.Plugins.Options.VectorOptions> t, AxisConstraint axisConstraint, bool snapping = false)
		{
			if (t != null)
			{
				if (!t.active)
				{
					return t;
				}
				t.plugOptions.axisConstraint = axisConstraint;
				t.plugOptions.snapping = snapping;
			}
			return t;
		}

		public static Tweener SetOptions(this global::DG.Tweening.Core.TweenerCore<global::UnityEngine.Vector4, global::UnityEngine.Vector4, global::DG.Tweening.Plugins.Options.VectorOptions> t, bool snapping)
		{
			if (t != null)
			{
				if (!t.active)
				{
					return t;
				}
				t.plugOptions.snapping = snapping;
			}
			return t;
		}

		public static Tweener SetOptions(this global::DG.Tweening.Core.TweenerCore<global::UnityEngine.Vector4, global::UnityEngine.Vector4, global::DG.Tweening.Plugins.Options.VectorOptions> t, AxisConstraint axisConstraint, bool snapping = false)
		{
			if (t != null)
			{
				if (!t.active)
				{
					return t;
				}
				t.plugOptions.axisConstraint = axisConstraint;
				t.plugOptions.snapping = snapping;
			}
			return t;
		}

		public static Tweener SetOptions(this global::DG.Tweening.Core.TweenerCore<global::UnityEngine.Quaternion, global::UnityEngine.Vector3, global::DG.Tweening.Plugins.Options.QuaternionOptions> t, bool useShortest360Route = true)
		{
			if (t != null)
			{
				if (!t.active)
				{
					return t;
				}
				t.plugOptions.rotateMode = (RotateMode)(((!useShortest360Route) ? 1 : 0) & 1);
			}
			return t;
		}

		public static Tweener SetOptions(this global::DG.Tweening.Core.TweenerCore<global::UnityEngine.Color, global::UnityEngine.Color, global::DG.Tweening.Plugins.Options.ColorOptions> t, bool alphaOnly)
		{
			if (t != null)
			{
				if (!t.active)
				{
					return t;
				}
				t.plugOptions = new global::DG.Tweening.Plugins.Options.ColorOptions
				{
					alphaOnly = alphaOnly
				};
			}
			return t;
		}

		public static Tweener SetOptions(this global::DG.Tweening.Core.TweenerCore<global::UnityEngine.Rect, global::UnityEngine.Rect, global::DG.Tweening.Plugins.Options.RectOptions> t, bool snapping)
		{
			if (t != null)
			{
				if (!t.active)
				{
					return t;
				}
				t.plugOptions = new global::DG.Tweening.Plugins.Options.RectOptions
				{
					snapping = snapping
				};
			}
			return t;
		}

		public static Tweener SetOptions(this global::DG.Tweening.Core.TweenerCore<string, string, global::DG.Tweening.Plugins.Options.StringOptions> t, bool richTextEnabled, ScrambleMode scrambleMode = ScrambleMode.None, string scrambleChars = null)
		{
			if (t != null)
			{
				if (!t.active)
				{
					return t;
				}
				t.plugOptions.richTextEnabled = richTextEnabled;
				t.plugOptions.scrambleMode = scrambleMode;
				if (string.IsNullOrEmpty(scrambleChars))
				{
					return t;
				}
				char[] scrambledChars = ((scrambleChars.Length <= 1) ? (scrambleChars + scrambleChars) : scrambleChars).ToCharArray();
				t.plugOptions.scrambledChars = scrambledChars;
				t.plugOptions.scrambledChars.ScrambleChars();
			}
			return t;
		}

		public static Tweener SetOptions(this global::DG.Tweening.Core.TweenerCore<global::UnityEngine.Vector3, global::UnityEngine.Vector3[], global::DG.Tweening.Plugins.Options.Vector3ArrayOptions> t, bool snapping)
		{
			if (t != null)
			{
				if (!t.active)
				{
					return t;
				}
				t.plugOptions.snapping = snapping;
			}
			return t;
		}

		public static Tweener SetOptions(this global::DG.Tweening.Core.TweenerCore<global::UnityEngine.Vector3, global::UnityEngine.Vector3[], global::DG.Tweening.Plugins.Options.Vector3ArrayOptions> t, AxisConstraint axisConstraint, bool snapping = false)
		{
			if (t != null)
			{
				if (!t.active)
				{
					return t;
				}
				t.plugOptions.axisConstraint = axisConstraint;
				t.plugOptions.snapping = snapping;
			}
			return t;
		}

		public static global::DG.Tweening.Core.TweenerCore<global::UnityEngine.Vector3, global::DG.Tweening.Plugins.Core.PathCore.Path, global::DG.Tweening.Plugins.Options.PathOptions> SetOptions(this global::DG.Tweening.Core.TweenerCore<global::UnityEngine.Vector3, global::DG.Tweening.Plugins.Core.PathCore.Path, global::DG.Tweening.Plugins.Options.PathOptions> t, AxisConstraint lockPosition, AxisConstraint lockRotation = AxisConstraint.None)
		{
			if (t != null)
			{
				if (!t.active)
				{
					return t;
				}
				t.plugOptions.isClosedPath = false;
				t.plugOptions.lockPositionAxis = lockPosition;
				t.plugOptions.lockRotationAxis = lockRotation;
			}
			return t;
		}

		public static global::DG.Tweening.Core.TweenerCore<global::UnityEngine.Vector3, global::DG.Tweening.Plugins.Core.PathCore.Path, global::DG.Tweening.Plugins.Options.PathOptions> SetOptions(this global::DG.Tweening.Core.TweenerCore<global::UnityEngine.Vector3, global::DG.Tweening.Plugins.Core.PathCore.Path, global::DG.Tweening.Plugins.Options.PathOptions> t, bool closePath, AxisConstraint lockPosition = AxisConstraint.None, AxisConstraint lockRotation = AxisConstraint.None)
		{
			if (t != null)
			{
				if (!t.active)
				{
					return t;
				}
				t.plugOptions.lockPositionAxis = lockPosition;
				t.plugOptions.isClosedPath = closePath;
				t.plugOptions.lockRotationAxis = lockRotation;
			}
			return t;
		}

		public static global::DG.Tweening.Core.TweenerCore<global::UnityEngine.Vector3, global::DG.Tweening.Plugins.Core.PathCore.Path, global::DG.Tweening.Plugins.Options.PathOptions> SetLookAt(this global::DG.Tweening.Core.TweenerCore<global::UnityEngine.Vector3, global::DG.Tweening.Plugins.Core.PathCore.Path, global::DG.Tweening.Plugins.Options.PathOptions> t, global::UnityEngine.Vector3 lookAtPosition, global::UnityEngine.Vector3? forwardDirection = null, global::UnityEngine.Vector3? up = null)
		{
			if (t != null)
			{
				if (!t.active)
				{
					return t;
				}
				t.plugOptions.lookAtPosition.x = lookAtPosition.x;
				t.plugOptions.lookAtPosition.y = lookAtPosition.y;
				t.plugOptions.orientType = global::DG.Tweening.Plugins.Options.OrientType.LookAtPosition;
				t.plugOptions.lookAtPosition.z = lookAtPosition.z;
				t.SetPathForwardDirection(forwardDirection, up);
			}
			return t;
		}

		public static global::DG.Tweening.Core.TweenerCore<global::UnityEngine.Vector3, global::DG.Tweening.Plugins.Core.PathCore.Path, global::DG.Tweening.Plugins.Options.PathOptions> SetLookAt(this global::DG.Tweening.Core.TweenerCore<global::UnityEngine.Vector3, global::DG.Tweening.Plugins.Core.PathCore.Path, global::DG.Tweening.Plugins.Options.PathOptions> t, global::UnityEngine.Transform lookAtTransform, global::UnityEngine.Vector3? forwardDirection = null, global::UnityEngine.Vector3? up = null)
		{
			if (t != null)
			{
				if (!t.active)
				{
					return t;
				}
				t.plugOptions.orientType = global::DG.Tweening.Plugins.Options.OrientType.LookAtTransform;
				t.plugOptions.lookAtTransform = lookAtTransform;
				t.SetPathForwardDirection(forwardDirection, up);
			}
			return t;
		}

		public static global::DG.Tweening.Core.TweenerCore<global::UnityEngine.Vector3, global::DG.Tweening.Plugins.Core.PathCore.Path, global::DG.Tweening.Plugins.Options.PathOptions> SetLookAt(this global::DG.Tweening.Core.TweenerCore<global::UnityEngine.Vector3, global::DG.Tweening.Plugins.Core.PathCore.Path, global::DG.Tweening.Plugins.Options.PathOptions> t, float lookAhead, global::UnityEngine.Vector3? forwardDirection = null, global::UnityEngine.Vector3? up = null)
		{
			if (t != null)
			{
				if (!t.active)
				{
					return t;
				}
				t.plugOptions.orientType = global::DG.Tweening.Plugins.Options.OrientType.ToPath;
				ref global::DG.Tweening.Plugins.Options.PathOptions plugOptions = ref t.plugOptions;
				float num = 0.0001f;
				uint num2 = (uint)global::System.BitConverter.SingleToInt32Bits(lookAhead);
				uint num3 = (uint)global::System.BitConverter.SingleToInt32Bits(num);
				plugOptions.lookAhead = ((lookAhead == num) ? global::System.BitConverter.Int32BitsToSingle((int)(num2 & num3)) : (((num2 & 0x7FFFFFFF) > 2139095040 && (num2 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num2 | 0x400000)) : (((num3 & 0x7FFFFFFF) > 2139095040 && (num3 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num3 | 0x400000)) : (((num2 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num2 | 0x400000)) : (((num3 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num3 | 0x400000)) : ((!(lookAhead > num)) ? num : lookAhead))))));
				t.SetPathForwardDirection(forwardDirection, up);
			}
			return t;
		}

		private static void SetPathForwardDirection(this global::DG.Tweening.Core.TweenerCore<global::UnityEngine.Vector3, global::DG.Tweening.Plugins.Core.PathCore.Path, global::DG.Tweening.Plugins.Options.PathOptions> t, global::UnityEngine.Vector3? forwardDirection = null, global::UnityEngine.Vector3? up = null)
		{
			if (t == null || !t.active)
			{
				return;
			}
			bool hasCustomForwardDirection;
			int num;
			if (forwardDirection.HasValue)
			{
				float x = global::UnityEngine.Vector3.zero.x;
				float y = global::UnityEngine.Vector3.zero.y;
				float z = global::UnityEngine.Vector3.zero.z;
				if (!((forwardDirection.GetValueOrDefault().z - z) * (forwardDirection.GetValueOrDefault().z - z) + ((forwardDirection.GetValueOrDefault().y - y) * (forwardDirection.GetValueOrDefault().y - y) + (forwardDirection.GetValueOrDefault().x - x) * (forwardDirection.GetValueOrDefault().x - x)) < 9.9999994E-11f))
				{
					hasCustomForwardDirection = true;
					num = 1;
					goto IL_02d6;
				}
			}
			if (up.HasValue)
			{
				float x2 = global::UnityEngine.Vector3.zero.x;
				float y2 = global::UnityEngine.Vector3.zero.y;
				float z2 = global::UnityEngine.Vector3.zero.z;
				bool flag = !((up.GetValueOrDefault().z - z2) * (up.GetValueOrDefault().z - z2) + ((up.GetValueOrDefault().y - y2) * (up.GetValueOrDefault().y - y2) + (up.GetValueOrDefault().x - x2) * (up.GetValueOrDefault().x - x2)) < 9.9999994E-11f);
				num = ((!((up.GetValueOrDefault().z - z2) * (up.GetValueOrDefault().z - z2) + ((up.GetValueOrDefault().y - y2) * (up.GetValueOrDefault().y - y2) + (up.GetValueOrDefault().x - x2) * (up.GetValueOrDefault().x - x2)) < 9.9999994E-11f)) ? 1 : 0) & 1;
				hasCustomForwardDirection = flag;
			}
			else
			{
				hasCustomForwardDirection = false;
				num = 0;
			}
			IL_02d6:
			t.plugOptions.hasCustomForwardDirection = hasCustomForwardDirection;
			if (num == 0)
			{
				return;
			}
			float z4;
			float y5;
			float x5;
			if (forwardDirection.HasValue)
			{
				float x3 = global::UnityEngine.Vector3.zero.x;
				float y3 = global::UnityEngine.Vector3.zero.y;
				float z3 = global::UnityEngine.Vector3.zero.z;
				if ((forwardDirection.GetValueOrDefault().z - z3) * (forwardDirection.GetValueOrDefault().z - z3) + ((forwardDirection.GetValueOrDefault().y - y3) * (forwardDirection.GetValueOrDefault().y - y3) + (forwardDirection.GetValueOrDefault().x - x3) * (forwardDirection.GetValueOrDefault().x - x3)) < 9.9999994E-11f)
				{
					global::UnityEngine.Vector3 forward = global::UnityEngine.Vector3.forward;
					global::UnityEngine.Vector3? vector = forwardDirection;
					vector = forward;
					if (vector.HasValue)
					{
						global::UnityEngine.Vector3 value = vector.Value;
						float x4 = value.x;
						float y4 = value.y;
						z4 = value.z;
						y5 = y4;
						x5 = x4;
					}
					else
					{
						x5 = global::UnityEngine.Vector3.forward.x;
						y5 = global::UnityEngine.Vector3.forward.y;
						z4 = global::UnityEngine.Vector3.forward.z;
					}
				}
				else
				{
					global::UnityEngine.Vector3 value = ((global::UnityEngine.Vector3?)forwardDirection).Value;
					float x6 = value.x;
					float y6 = value.y;
					z4 = value.z;
					y5 = y6;
					x5 = x6;
				}
			}
			else
			{
				x5 = global::UnityEngine.Vector3.forward.x;
				y5 = global::UnityEngine.Vector3.forward.y;
				z4 = global::UnityEngine.Vector3.forward.z;
			}
			float z5;
			float y8;
			float x8;
			if (up.HasValue)
			{
				global::UnityEngine.Vector3 value2 = ((global::UnityEngine.Vector3?)up).Value;
				float x7 = value2.x;
				float y7 = value2.y;
				z5 = value2.z;
				y8 = y7;
				x8 = x7;
			}
			else
			{
				x8 = global::UnityEngine.Vector3.up.x;
				y8 = global::UnityEngine.Vector3.up.y;
				z5 = global::UnityEngine.Vector3.up.z;
			}
			global::UnityEngine.Quaternion forward2 = global::UnityEngine.Quaternion.LookRotation(new global::UnityEngine.Vector3
			{
				x = x5,
				y = y5,
				z = z4
			}, new global::UnityEngine.Vector3
			{
				x = x8,
				y = y8,
				z = z5
			});
			t.plugOptions.forward = forward2;
		}
	}
}
