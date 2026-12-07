using DG.Tweening.Core.Easing;
using UnityEngine;

namespace DG.Tweening
{
	public static class DOVirtual
	{
		public static Tweener Float(float from, float to, float duration, TweenCallback<float> onVirtualUpdate)
		{
			return DOTween.To(() => from, (float x) =>
			{
				from = x;
			}, to, duration).OnUpdate(() =>
			{
				onVirtualUpdate(from);
			});
		}

		public static float EasedValue(float from, float to, float lifetimePercentage, Ease easeType)
		{
			return (to - from) * global::DG.Tweening.Core.Easing.EaseManager.Evaluate(easeType, null, lifetimePercentage, 1f, DOTween.defaultEaseOvershootOrAmplitude, DOTween.defaultEasePeriod) + from;
		}

		public static float EasedValue(float from, float to, float lifetimePercentage, Ease easeType, float overshoot)
		{
			return (to - from) * global::DG.Tweening.Core.Easing.EaseManager.Evaluate(easeType, null, lifetimePercentage, 1f, overshoot, DOTween.defaultEasePeriod) + from;
		}

		public static float EasedValue(float from, float to, float lifetimePercentage, Ease easeType, float amplitude, float period)
		{
			return (to - from) * global::DG.Tweening.Core.Easing.EaseManager.Evaluate(easeType, null, lifetimePercentage, 1f, amplitude, period) + from;
		}

		public static float EasedValue(float from, float to, float lifetimePercentage, global::UnityEngine.AnimationCurve easeCurve)
		{
			return (to - from) * global::DG.Tweening.Core.Easing.EaseManager.Evaluate(Ease.INTERNAL_Custom, new global::DG.Tweening.Core.Easing.EaseCurve(easeCurve).Evaluate, lifetimePercentage, 1f, DOTween.defaultEaseOvershootOrAmplitude, DOTween.defaultEasePeriod) + from;
		}

		public static Tween DelayedCall(float delay, TweenCallback callback, bool ignoreTimeScale = true)
		{
			Sequence sequence = DOTween.Sequence();
			if (sequence != null)
			{
				if (!sequence.active)
				{
					return sequence.OnStepComplete(callback).SetUpdate(UpdateType.Normal, ignoreTimeScale).SetAutoKill(autoKillOnCompletion: true);
				}
				if (sequence.creationLocked)
				{
					return sequence.OnStepComplete(callback).SetUpdate(UpdateType.Normal, ignoreTimeScale).SetAutoKill(autoKillOnCompletion: true);
				}
				sequence.duration = (sequence.lastTweenInsertTime = sequence.duration) + delay;
			}
			return sequence.OnStepComplete(callback).SetUpdate(UpdateType.Normal, ignoreTimeScale).SetAutoKill(autoKillOnCompletion: true);
		}
	}
}
