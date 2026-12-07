using DG.Tweening.Core.Easing;
using UnityEngine;

namespace DG.Tweening
{
	public class TweenParams
	{
		public static readonly TweenParams Params = new TweenParams();

		internal object id;

		internal object target;

		internal UpdateType updateType;

		internal bool isIndependentUpdate;

		internal TweenCallback onStart;

		internal TweenCallback onPlay;

		internal TweenCallback onRewind;

		internal TweenCallback onUpdate;

		internal TweenCallback onStepComplete;

		internal TweenCallback onComplete;

		internal TweenCallback onKill;

		internal TweenCallback<int> onWaypointChange;

		internal bool isRecyclable;

		internal bool isSpeedBased;

		internal bool autoKill;

		internal int loops;

		internal LoopType loopType;

		internal float delay;

		internal bool isRelative;

		internal Ease easeType;

		internal EaseFunction customEase;

		internal float easeOvershootOrAmplitude;

		internal float easePeriod;

		public TweenParams()
		{
			Clear();
		}

		public TweenParams Clear()
		{
			target = null;
			id = null;
			updateType = DOTween.defaultUpdateType;
			isIndependentUpdate = DOTween.defaultTimeScaleIndependent;
			onKill = null;
			onComplete = null;
			onStepComplete = null;
			onUpdate = null;
			onRewind = null;
			onPlay = null;
			onStart = null;
			onWaypointChange = null;
			bool defaultRecyclable = DOTween.defaultRecyclable;
			isSpeedBased = false;
			isRecyclable = defaultRecyclable;
			bool defaultAutoKill = DOTween.defaultAutoKill;
			loops = 1;
			autoKill = defaultAutoKill;
			LoopType defaultLoopType = DOTween.defaultLoopType;
			isRelative = false;
			easeType = Ease.Unset;
			loopType = defaultLoopType;
			delay = 0f;
			customEase = null;
			float defaultEaseOvershootOrAmplitude = DOTween.defaultEaseOvershootOrAmplitude;
			float defaultEasePeriod = DOTween.defaultEasePeriod;
			easeOvershootOrAmplitude = defaultEaseOvershootOrAmplitude;
			easePeriod = defaultEasePeriod;
			return this;
		}

		public TweenParams SetAutoKill(bool autoKillOnCompletion = true)
		{
			autoKill = autoKillOnCompletion;
			return this;
		}

		public TweenParams SetId(object id)
		{
			this.id = id;
			return this;
		}

		public TweenParams SetTarget(object target)
		{
			this.target = target;
			return this;
		}

		public TweenParams SetLoops(int loops, LoopType? loopType = null)
		{
			this.loops = ((loops < -1) ? (-1) : ((loops == 0) ? 1 : loops));
			if (loopType.HasValue)
			{
				this.loopType = ((LoopType?)loopType).Value;
			}
			return this;
		}

		public TweenParams SetEase(Ease ease, float? overshootOrAmplitude = null, float? period = null)
		{
			easeType = ease;
			easeOvershootOrAmplitude = ((!overshootOrAmplitude.HasValue) ? DOTween.defaultEaseOvershootOrAmplitude : ((float?)overshootOrAmplitude).Value);
			easePeriod = ((!period.HasValue) ? DOTween.defaultEasePeriod : ((float?)period).Value);
			customEase = null;
			return this;
		}

		public TweenParams SetEase(global::UnityEngine.AnimationCurve animCurve)
		{
			easeType = Ease.INTERNAL_Custom;
			customEase = new global::DG.Tweening.Core.Easing.EaseCurve(animCurve).Evaluate;
			return this;
		}

		public TweenParams SetEase(EaseFunction customEase)
		{
			easeType = Ease.INTERNAL_Custom;
			this.customEase = customEase;
			return this;
		}

		public TweenParams SetRecyclable(bool recyclable = true)
		{
			isRecyclable = recyclable;
			return this;
		}

		public TweenParams SetUpdate(bool isIndependentUpdate)
		{
			UpdateType defaultUpdateType = DOTween.defaultUpdateType;
			this.isIndependentUpdate = isIndependentUpdate;
			updateType = defaultUpdateType;
			return this;
		}

		public TweenParams SetUpdate(UpdateType updateType, bool isIndependentUpdate = false)
		{
			this.updateType = updateType;
			this.isIndependentUpdate = isIndependentUpdate;
			return this;
		}

		public TweenParams OnStart(TweenCallback action)
		{
			onStart = action;
			return this;
		}

		public TweenParams OnPlay(TweenCallback action)
		{
			onPlay = action;
			return this;
		}

		public TweenParams OnRewind(TweenCallback action)
		{
			onRewind = action;
			return this;
		}

		public TweenParams OnUpdate(TweenCallback action)
		{
			onUpdate = action;
			return this;
		}

		public TweenParams OnStepComplete(TweenCallback action)
		{
			onStepComplete = action;
			return this;
		}

		public TweenParams OnComplete(TweenCallback action)
		{
			onComplete = action;
			return this;
		}

		public TweenParams OnKill(TweenCallback action)
		{
			onKill = action;
			return this;
		}

		public TweenParams OnWaypointChange(TweenCallback<int> action)
		{
			onWaypointChange = action;
			return this;
		}

		public TweenParams SetDelay(float delay)
		{
			this.delay = delay;
			return this;
		}

		public TweenParams SetRelative(bool isRelative = true)
		{
			this.isRelative = isRelative;
			return this;
		}

		public TweenParams SetSpeedBased(bool isSpeedBased = true)
		{
			this.isSpeedBased = isSpeedBased;
			return this;
		}
	}
}
