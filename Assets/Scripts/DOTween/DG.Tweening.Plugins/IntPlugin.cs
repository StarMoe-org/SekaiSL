using System;
using DG.Tweening.Core;
using DG.Tweening.Core.Easing;
using DG.Tweening.Core.Enums;
using DG.Tweening.Plugins.Core;
using DG.Tweening.Plugins.Options;

namespace DG.Tweening.Plugins
{
	public class IntPlugin : global::DG.Tweening.Plugins.Core.ABSTweenPlugin<int, int, global::DG.Tweening.Plugins.Options.NoOptions>
	{
		public override void Reset(global::DG.Tweening.Core.TweenerCore<int, int, global::DG.Tweening.Plugins.Options.NoOptions> t)
		{
		}

		public override void SetFrom(global::DG.Tweening.Core.TweenerCore<int, int, global::DG.Tweening.Plugins.Options.NoOptions> t, bool isRelative)
		{
			global::DG.Tweening.Core.DOGetter<int> getter = t.getter;
			int endValue = t.endValue;
			int num = getter();
			global::DG.Tweening.Core.DOSetter<int> setter = t.setter;
			t.endValue = num;
			t.startValue = (isRelative ? num : 0) + endValue;
			setter((isRelative ? num : 0) + endValue);
		}

		public override int ConvertToStartValue(global::DG.Tweening.Core.TweenerCore<int, int, global::DG.Tweening.Plugins.Options.NoOptions> t, int value)
		{
			return value;
		}

		public override void SetRelativeEndValue(global::DG.Tweening.Core.TweenerCore<int, int, global::DG.Tweening.Plugins.Options.NoOptions> t)
		{
			int endValue = t.endValue;
			t.endValue = t.startValue + endValue;
		}

		public override void SetChangeValue(global::DG.Tweening.Core.TweenerCore<int, int, global::DG.Tweening.Plugins.Options.NoOptions> t)
		{
			t.changeValue = t.endValue - t.startValue;
		}

		public override float GetSpeedBasedDuration(global::DG.Tweening.Plugins.Options.NoOptions options, float unitsXSecond, int changeValue)
		{
			return (!((float)changeValue / unitsXSecond < 0f)) ? ((float)changeValue / unitsXSecond) : (-((float)changeValue / unitsXSecond));
		}

		public override void EvaluateAndApply(global::DG.Tweening.Plugins.Options.NoOptions options, global::DG.Tweening.Tween t, bool isRelative, global::DG.Tweening.Core.DOGetter<int> getter, global::DG.Tweening.Core.DOSetter<int> setter, float elapsed, int startValue, int changeValue, float duration, bool usingInversePosition, global::DG.Tweening.Core.Enums.UpdateNotice updateNotice)
		{
			global::DG.Tweening.LoopType loopType = t.loopType;
			int num;
			if (loopType != global::DG.Tweening.LoopType.Incremental)
			{
				num = startValue;
			}
			else
			{
				bool isComplete = t.isComplete;
				num = startValue + (t.completedLoops - (isComplete ? 1 : 0)) * changeValue;
			}
			if (t.isSequenced)
			{
				global::DG.Tweening.Sequence sequenceParent = t.sequenceParent;
				if (sequenceParent.loopType == global::DG.Tweening.LoopType.Incremental)
				{
					int num2 = ((loopType != global::DG.Tweening.LoopType.Incremental) ? 1 : t.loops);
					bool isComplete2 = sequenceParent.isComplete;
					num += num2 * changeValue * (sequenceParent.completedLoops - (isComplete2 ? 1 : 0));
				}
			}
			float num3 = global::DG.Tweening.Core.Easing.EaseManager.Evaluate(t.easeType, t.customEase, elapsed, duration, t.easeOvershootOrAmplitude, t.easePeriod);
			double num6;
			if (!(num3 * (float)changeValue + (float)num >= 0f))
			{
				if ((((double)(num3 * (float)changeValue + (float)num) != global::System.Math.Truncate(num3 * (float)changeValue + (float)num)) ? ((double)(num3 * (float)changeValue + (float)num) - global::System.Math.Truncate(num3 * (float)changeValue + (float)num)) : (((double)(num3 * (float)changeValue + (float)num) == 0.0) ? ((double)(num3 * (float)changeValue + (float)num)) : ((!((double)(num3 * (float)changeValue + (float)num) < 0.0)) ? 0.0 : -0.0))) == -0.5)
				{
					double num4 = -1.0;
					double num5 = global::System.Math.Truncate(num3 * (float)changeValue + (float)num);
					num6 = (((((num5 != num5) ? 0L : ((!(num5 < 9.223372036854776E+18)) ? long.MaxValue : ((num5 > -9.223372036854776E+18) ? ((long)num5) : long.MinValue))) & 1L) != 0L) ? (global::System.Math.Truncate(num3 * (float)changeValue + (float)num) + num4) : global::System.Math.Truncate(num3 * (float)changeValue + (float)num));
				}
				else
				{
					num6 = global::System.Math.Ceiling((double)(num3 * (float)changeValue + (float)num) + -0.5);
				}
			}
			else if ((((double)(num3 * (float)changeValue + (float)num) != global::System.Math.Truncate(num3 * (float)changeValue + (float)num)) ? ((double)(num3 * (float)changeValue + (float)num) - global::System.Math.Truncate(num3 * (float)changeValue + (float)num)) : (((double)(num3 * (float)changeValue + (float)num) == 0.0) ? ((double)(num3 * (float)changeValue + (float)num)) : ((!((double)(num3 * (float)changeValue + (float)num) < 0.0)) ? 0.0 : -0.0))) == 0.5)
			{
				double num4 = 1.0;
				double num7 = global::System.Math.Truncate(num3 * (float)changeValue + (float)num);
				num6 = (((((num7 != num7) ? 0L : ((!(num7 < 9.223372036854776E+18)) ? long.MaxValue : ((num7 > -9.223372036854776E+18) ? ((long)num7) : long.MinValue))) & 1L) != 0L) ? (global::System.Math.Truncate(num3 * (float)changeValue + (float)num) + num4) : global::System.Math.Truncate(num3 * (float)changeValue + (float)num));
			}
			else
			{
				num6 = global::System.Math.Floor((double)(num3 * (float)changeValue + (float)num) + 0.5);
			}
			int pNewValue;
			if (num6 == double.PositiveInfinity)
			{
				pNewValue = int.MinValue;
			}
			else
			{
				double num8 = num6;
				pNewValue = ((num8 == num8) ? ((!(num8 < 2147483648.0)) ? int.MaxValue : ((num8 > -2147483648.0) ? ((int)num8) : int.MinValue)) : 0);
			}
			setter(pNewValue);
		}
	}
}
