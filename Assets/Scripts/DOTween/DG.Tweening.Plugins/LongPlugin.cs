using System;
using DG.Tweening.Core;
using DG.Tweening.Core.Easing;
using DG.Tweening.Core.Enums;
using DG.Tweening.Plugins.Core;
using DG.Tweening.Plugins.Options;

namespace DG.Tweening.Plugins
{
	public class LongPlugin : global::DG.Tweening.Plugins.Core.ABSTweenPlugin<long, long, global::DG.Tweening.Plugins.Options.NoOptions>
	{
		public override void Reset(global::DG.Tweening.Core.TweenerCore<long, long, global::DG.Tweening.Plugins.Options.NoOptions> t)
		{
		}

		public override void SetFrom(global::DG.Tweening.Core.TweenerCore<long, long, global::DG.Tweening.Plugins.Options.NoOptions> t, bool isRelative)
		{
			global::DG.Tweening.Core.DOGetter<long> getter = t.getter;
			long endValue = t.endValue;
			long num = getter();
			global::DG.Tweening.Core.DOSetter<long> setter = t.setter;
			t.startValue = ((!isRelative) ? 0L : num) + endValue;
			t.endValue = num;
			setter(((!isRelative) ? 0L : num) + endValue);
		}

		public override long ConvertToStartValue(global::DG.Tweening.Core.TweenerCore<long, long, global::DG.Tweening.Plugins.Options.NoOptions> t, long value)
		{
			return value;
		}

		public override void SetRelativeEndValue(global::DG.Tweening.Core.TweenerCore<long, long, global::DG.Tweening.Plugins.Options.NoOptions> t)
		{
			t.endValue = t.startValue + t.endValue;
		}

		public override void SetChangeValue(global::DG.Tweening.Core.TweenerCore<long, long, global::DG.Tweening.Plugins.Options.NoOptions> t)
		{
			long startValue = t.startValue;
			t.changeValue = t.endValue - startValue;
		}

		public override float GetSpeedBasedDuration(global::DG.Tweening.Plugins.Options.NoOptions options, float unitsXSecond, long changeValue)
		{
			return (!((float)changeValue / unitsXSecond < 0f)) ? ((float)changeValue / unitsXSecond) : (-((float)changeValue / unitsXSecond));
		}

		public override void EvaluateAndApply(global::DG.Tweening.Plugins.Options.NoOptions options, global::DG.Tweening.Tween t, bool isRelative, global::DG.Tweening.Core.DOGetter<long> getter, global::DG.Tweening.Core.DOSetter<long> setter, float elapsed, long startValue, long changeValue, float duration, bool usingInversePosition, global::DG.Tweening.Core.Enums.UpdateNotice updateNotice)
		{
			global::DG.Tweening.LoopType loopType = t.loopType;
			long num;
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
					long num2 = ((loopType != global::DG.Tweening.LoopType.Incremental) ? 1L : t.loops);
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
			long pNewValue;
			if (num6 == double.PositiveInfinity)
			{
				pNewValue = long.MinValue;
			}
			else
			{
				double num8 = num6;
				pNewValue = ((num8 != num8) ? 0L : ((!(num8 < 9.223372036854776E+18)) ? long.MaxValue : ((num8 > -9.223372036854776E+18) ? ((long)num8) : long.MinValue)));
			}
			setter(pNewValue);
		}
	}
}
