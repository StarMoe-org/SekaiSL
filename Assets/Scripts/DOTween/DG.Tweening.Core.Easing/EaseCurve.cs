using UnityEngine;

namespace DG.Tweening.Core.Easing
{
	public class EaseCurve
	{
		private readonly global::UnityEngine.AnimationCurve _animCurve;

		public EaseCurve(global::UnityEngine.AnimationCurve animCurve)
		{
			_animCurve = animCurve;
		}

		public float Evaluate(float time, float duration, float unusedOvershoot, float unusedPeriod)
		{
			global::UnityEngine.AnimationCurve animCurve = _animCurve;
			float time2 = animCurve[animCurve.length + -1].time;
			return _animCurve.Evaluate(time / duration * time2);
		}
	}
}
