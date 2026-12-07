using DG.Tweening.Core.Easing;
using ReSekai.Decompiler;
using UnityEngine;

namespace DG.Tweening
{
	public class EaseFactory
	{
		public static EaseFunction StopMotion(int motionFps, Ease? ease = null)
		{
			return StopMotion(motionFps, global::DG.Tweening.Core.Easing.EaseManager.ToEaseFunction((!ease.HasValue) ? DOTween.defaultEaseType : ((Ease?)ease).Value));
		}

		public static EaseFunction StopMotion(int motionFps, global::UnityEngine.AnimationCurve animCurve)
		{
			return StopMotion(motionFps, new global::DG.Tweening.Core.Easing.EaseCurve(animCurve).Evaluate);
		}

		public static EaseFunction StopMotion(int motionFps, EaseFunction customEase)
		{
			float motionDelay = 1f / (float)motionFps;
			return (float time, float duration, float overshootOrAmplitude, float period) =>
			{
				float time2 = ((time < duration) ? (time - global::ReSekai.Decompiler.NativeImports.fmodf(time, motionDelay)) : time);
				return customEase(time2, duration, overshootOrAmplitude, period);
			};
		}
	}
}
