using System;
using DG.Tweening.Core;
using DG.Tweening.Core.Easing;
using DG.Tweening.Core.Enums;
using DG.Tweening.Plugins.Core;
using DG.Tweening.Plugins.Options;

namespace DG.Tweening.Plugins
{
	public class FloatPlugin : global::DG.Tweening.Plugins.Core.ABSTweenPlugin<float, float, global::DG.Tweening.Plugins.Options.FloatOptions>
	{
		public override void Reset(global::DG.Tweening.Core.TweenerCore<float, float, global::DG.Tweening.Plugins.Options.FloatOptions> t)
		{
		}

		public override void SetFrom(global::DG.Tweening.Core.TweenerCore<float, float, global::DG.Tweening.Plugins.Options.FloatOptions> t, bool isRelative)
		{
			global::DG.Tweening.Core.DOGetter<float> getter = t.getter;
			float endValue = t.endValue;
			float num = getter();
			global::DG.Tweening.Plugins.Options.FloatOptions plugOptions = t.plugOptions;
			global::DG.Tweening.Core.DOSetter<float> setter = t.setter;
			t.endValue = num;
			t.startValue = ((!isRelative) ? endValue : (endValue + num));
			float pNewValue;
			if (!plugOptions.snapping)
			{
				pNewValue = ((!isRelative) ? endValue : (endValue + num));
			}
			else
			{
				double num4;
				if (!(((!isRelative) ? endValue : (endValue + num)) >= 0f))
				{
					if ((((double)((!isRelative) ? endValue : (endValue + num)) != global::System.Math.Truncate((!isRelative) ? endValue : (endValue + num))) ? ((double)((!isRelative) ? endValue : (endValue + num)) - global::System.Math.Truncate((!isRelative) ? endValue : (endValue + num))) : (((double)((!isRelative) ? endValue : (endValue + num)) == 0.0) ? ((double)((!isRelative) ? endValue : (endValue + num))) : ((!((double)((!isRelative) ? endValue : (endValue + num)) < 0.0)) ? 0.0 : -0.0))) == -0.5)
					{
						double num2 = -1.0;
						double num3 = global::System.Math.Truncate((!isRelative) ? endValue : (endValue + num));
						num4 = (((((num3 != num3) ? 0L : ((!(num3 < 9.223372036854776E+18)) ? long.MaxValue : ((num3 > -9.223372036854776E+18) ? ((long)num3) : long.MinValue))) & 1L) != 0L) ? (global::System.Math.Truncate((!isRelative) ? endValue : (endValue + num)) + num2) : global::System.Math.Truncate((!isRelative) ? endValue : (endValue + num)));
					}
					else
					{
						num4 = global::System.Math.Ceiling((double)((!isRelative) ? endValue : (endValue + num)) + -0.5);
					}
				}
				else if ((((double)((!isRelative) ? endValue : (endValue + num)) != global::System.Math.Truncate((!isRelative) ? endValue : (endValue + num))) ? ((double)((!isRelative) ? endValue : (endValue + num)) - global::System.Math.Truncate((!isRelative) ? endValue : (endValue + num))) : (((double)((!isRelative) ? endValue : (endValue + num)) == 0.0) ? ((double)((!isRelative) ? endValue : (endValue + num))) : ((!((double)((!isRelative) ? endValue : (endValue + num)) < 0.0)) ? 0.0 : -0.0))) == 0.5)
				{
					double num2 = 1.0;
					double num5 = global::System.Math.Truncate((!isRelative) ? endValue : (endValue + num));
					num4 = (((((num5 != num5) ? 0L : ((!(num5 < 9.223372036854776E+18)) ? long.MaxValue : ((num5 > -9.223372036854776E+18) ? ((long)num5) : long.MinValue))) & 1L) != 0L) ? (global::System.Math.Truncate((!isRelative) ? endValue : (endValue + num)) + num2) : global::System.Math.Truncate((!isRelative) ? endValue : (endValue + num)));
				}
				else
				{
					num4 = global::System.Math.Floor((double)((!isRelative) ? endValue : (endValue + num)) + 0.5);
				}
				pNewValue = (float)num4;
			}
			setter(pNewValue);
		}

		public override float ConvertToStartValue(global::DG.Tweening.Core.TweenerCore<float, float, global::DG.Tweening.Plugins.Options.FloatOptions> t, float value)
		{
			return value;
		}

		public override void SetRelativeEndValue(global::DG.Tweening.Core.TweenerCore<float, float, global::DG.Tweening.Plugins.Options.FloatOptions> t)
		{
			t.endValue += t.startValue;
		}

		public override void SetChangeValue(global::DG.Tweening.Core.TweenerCore<float, float, global::DG.Tweening.Plugins.Options.FloatOptions> t)
		{
			t.changeValue = t.endValue - t.startValue;
		}

		public override float GetSpeedBasedDuration(global::DG.Tweening.Plugins.Options.FloatOptions options, float unitsXSecond, float changeValue)
		{
			return (!(changeValue / unitsXSecond < 0f)) ? (changeValue / unitsXSecond) : (-(changeValue / unitsXSecond));
		}

		public override void EvaluateAndApply(global::DG.Tweening.Plugins.Options.FloatOptions options, global::DG.Tweening.Tween t, bool isRelative, global::DG.Tweening.Core.DOGetter<float> getter, global::DG.Tweening.Core.DOSetter<float> setter, float elapsed, float startValue, float changeValue, float duration, bool usingInversePosition, global::DG.Tweening.Core.Enums.UpdateNotice updateNotice)
		{
			global::DG.Tweening.LoopType loopType = t.loopType;
			float num;
			if (loopType != global::DG.Tweening.LoopType.Incremental)
			{
				num = startValue;
			}
			else
			{
				bool isComplete = t.isComplete;
				num = (float)(t.completedLoops - (isComplete ? 1 : 0)) * changeValue + startValue;
			}
			if (t.isSequenced)
			{
				global::DG.Tweening.Sequence sequenceParent = t.sequenceParent;
				if (sequenceParent.loopType == global::DG.Tweening.LoopType.Incremental)
				{
					float num2 = ((loopType == global::DG.Tweening.LoopType.Incremental) ? ((float)t.loops) : 1f);
					bool isComplete2 = sequenceParent.isComplete;
					num += num2 * changeValue * (float)(sequenceParent.completedLoops - (isComplete2 ? 1 : 0));
				}
			}
			float num3 = global::DG.Tweening.Core.Easing.EaseManager.Evaluate(t.easeType, t.customEase, elapsed, duration, t.easeOvershootOrAmplitude, t.easePeriod);
			float pNewValue;
			if (!options.snapping)
			{
				pNewValue = num + num3 * changeValue;
			}
			else
			{
				double num6;
				if (!(num + num3 * changeValue >= 0f))
				{
					if ((((double)(num + num3 * changeValue) != global::System.Math.Truncate(num + num3 * changeValue)) ? ((double)(num + num3 * changeValue) - global::System.Math.Truncate(num + num3 * changeValue)) : (((double)(num + num3 * changeValue) == 0.0) ? ((double)(num + num3 * changeValue)) : ((!((double)(num + num3 * changeValue) < 0.0)) ? 0.0 : -0.0))) == -0.5)
					{
						double num4 = -1.0;
						double num5 = global::System.Math.Truncate(num + num3 * changeValue);
						num6 = (((((num5 != num5) ? 0L : ((!(num5 < 9.223372036854776E+18)) ? long.MaxValue : ((num5 > -9.223372036854776E+18) ? ((long)num5) : long.MinValue))) & 1L) != 0L) ? (global::System.Math.Truncate(num + num3 * changeValue) + num4) : global::System.Math.Truncate(num + num3 * changeValue));
					}
					else
					{
						num6 = global::System.Math.Ceiling((double)(num + num3 * changeValue) + -0.5);
					}
				}
				else if ((((double)(num + num3 * changeValue) != global::System.Math.Truncate(num + num3 * changeValue)) ? ((double)(num + num3 * changeValue) - global::System.Math.Truncate(num + num3 * changeValue)) : (((double)(num + num3 * changeValue) == 0.0) ? ((double)(num + num3 * changeValue)) : ((!((double)(num + num3 * changeValue) < 0.0)) ? 0.0 : -0.0))) == 0.5)
				{
					double num4 = 1.0;
					double num7 = global::System.Math.Truncate(num + num3 * changeValue);
					num6 = (((((num7 != num7) ? 0L : ((!(num7 < 9.223372036854776E+18)) ? long.MaxValue : ((num7 > -9.223372036854776E+18) ? ((long)num7) : long.MinValue))) & 1L) != 0L) ? (global::System.Math.Truncate(num + num3 * changeValue) + num4) : global::System.Math.Truncate(num + num3 * changeValue));
				}
				else
				{
					num6 = global::System.Math.Floor((double)(num + num3 * changeValue) + 0.5);
				}
				pNewValue = (float)num6;
			}
			setter(pNewValue);
		}
	}
}
