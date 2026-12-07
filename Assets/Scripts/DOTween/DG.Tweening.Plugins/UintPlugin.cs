using System;
using DG.Tweening.Core;
using DG.Tweening.Core.Easing;
using DG.Tweening.Core.Enums;
using DG.Tweening.Plugins.Core;
using DG.Tweening.Plugins.Options;

namespace DG.Tweening.Plugins
{
	public class UintPlugin : global::DG.Tweening.Plugins.Core.ABSTweenPlugin<uint, uint, global::DG.Tweening.Plugins.Options.UintOptions>
	{
		public override void Reset(global::DG.Tweening.Core.TweenerCore<uint, uint, global::DG.Tweening.Plugins.Options.UintOptions> t)
		{
		}

		public override void SetFrom(global::DG.Tweening.Core.TweenerCore<uint, uint, global::DG.Tweening.Plugins.Options.UintOptions> t, bool isRelative)
		{
			global::DG.Tweening.Core.DOGetter<uint> getter = t.getter;
			uint endValue = t.endValue;
			uint num = getter();
			global::DG.Tweening.Core.DOSetter<uint> setter = t.setter;
			t.endValue = num;
			t.startValue = (isRelative ? num : 0) + endValue;
			setter((isRelative ? num : 0) + endValue);
		}

		public override uint ConvertToStartValue(global::DG.Tweening.Core.TweenerCore<uint, uint, global::DG.Tweening.Plugins.Options.UintOptions> t, uint value)
		{
			return value;
		}

		public override void SetRelativeEndValue(global::DG.Tweening.Core.TweenerCore<uint, uint, global::DG.Tweening.Plugins.Options.UintOptions> t)
		{
			uint endValue = t.endValue;
			t.endValue = t.startValue + endValue;
		}

		public override void SetChangeValue(global::DG.Tweening.Core.TweenerCore<uint, uint, global::DG.Tweening.Plugins.Options.UintOptions> t)
		{
			uint endValue = t.endValue;
			uint startValue = t.startValue;
			t.plugOptions = new global::DG.Tweening.Plugins.Options.UintOptions
			{
				isNegativeChangeValue = (endValue < startValue)
			};
			t.changeValue = ((endValue >= startValue) ? (endValue - startValue) : (startValue - endValue));
		}

		public override float GetSpeedBasedDuration(global::DG.Tweening.Plugins.Options.UintOptions options, float unitsXSecond, uint changeValue)
		{
			return (!((float)changeValue / unitsXSecond < 0f)) ? ((float)changeValue / unitsXSecond) : (-((float)changeValue / unitsXSecond));
		}

		public override void EvaluateAndApply(global::DG.Tweening.Plugins.Options.UintOptions options, global::DG.Tweening.Tween t, bool isRelative, global::DG.Tweening.Core.DOGetter<uint> getter, global::DG.Tweening.Core.DOSetter<uint> setter, float elapsed, uint startValue, uint changeValue, float duration, bool usingInversePosition, global::DG.Tweening.Core.Enums.UpdateNotice updateNotice)
		{
			global::DG.Tweening.LoopType loopType = t.loopType;
			uint num;
			if (loopType != global::DG.Tweening.LoopType.Incremental)
			{
				num = startValue;
			}
			else
			{
				bool isComplete = t.isComplete;
				int completedLoops = t.completedLoops;
				num = (options.isNegativeChangeValue ? (startValue - (uint)((completedLoops - (isComplete ? 1 : 0)) * (int)changeValue)) : ((uint)((completedLoops - (isComplete ? 1 : 0)) * (int)changeValue) + startValue));
			}
			if (t.isSequenced)
			{
				global::DG.Tweening.Sequence sequenceParent = t.sequenceParent;
				if (sequenceParent.loopType == global::DG.Tweening.LoopType.Incremental)
				{
					int num2 = ((loopType != global::DG.Tweening.LoopType.Incremental) ? 1 : t.loops);
					bool isComplete2 = sequenceParent.isComplete;
					int completedLoops2 = sequenceParent.completedLoops;
					num = (options.isNegativeChangeValue ? (num - (uint)(num2 * (int)changeValue * (completedLoops2 - (isComplete2 ? 1 : 0)))) : ((uint)(num2 * (int)changeValue * (completedLoops2 - (isComplete2 ? 1 : 0))) + num));
				}
			}
			float num3 = global::DG.Tweening.Core.Easing.EaseManager.Evaluate(t.easeType, t.customEase, elapsed, duration, t.easeOvershootOrAmplitude, t.easePeriod);
			double num6;
			if (!(num3 * (float)changeValue >= 0f))
			{
				if ((((double)(num3 * (float)changeValue) != global::System.Math.Truncate(num3 * (float)changeValue)) ? ((double)(num3 * (float)changeValue) - global::System.Math.Truncate(num3 * (float)changeValue)) : (((double)(num3 * (float)changeValue) == 0.0) ? ((double)(num3 * (float)changeValue)) : ((!((double)(num3 * (float)changeValue) < 0.0)) ? 0.0 : -0.0))) == -0.5)
				{
					double num4 = -1.0;
					double num5 = global::System.Math.Truncate(num3 * (float)changeValue);
					num6 = (((((num5 != num5) ? 0L : ((!(num5 < 9.223372036854776E+18)) ? long.MaxValue : ((num5 > -9.223372036854776E+18) ? ((long)num5) : long.MinValue))) & 1L) != 0L) ? (global::System.Math.Truncate(num3 * (float)changeValue) + num4) : global::System.Math.Truncate(num3 * (float)changeValue));
				}
				else
				{
					num6 = global::System.Math.Ceiling((double)(num3 * (float)changeValue) + -0.5);
				}
			}
			else if ((((double)(num3 * (float)changeValue) != global::System.Math.Truncate(num3 * (float)changeValue)) ? ((double)(num3 * (float)changeValue) - global::System.Math.Truncate(num3 * (float)changeValue)) : (((double)(num3 * (float)changeValue) == 0.0) ? ((double)(num3 * (float)changeValue)) : ((!((double)(num3 * (float)changeValue) < 0.0)) ? 0.0 : -0.0))) == 0.5)
			{
				double num4 = 1.0;
				double num7 = global::System.Math.Truncate(num3 * (float)changeValue);
				num6 = (((((num7 != num7) ? 0L : ((!(num7 < 9.223372036854776E+18)) ? long.MaxValue : ((num7 > -9.223372036854776E+18) ? ((long)num7) : long.MinValue))) & 1L) != 0L) ? (global::System.Math.Truncate(num3 * (float)changeValue) + num4) : global::System.Math.Truncate(num3 * (float)changeValue));
			}
			else
			{
				num6 = global::System.Math.Floor((double)(num3 * (float)changeValue) + 0.5);
			}
			if (!options.isNegativeChangeValue)
			{
				int num9;
				if (num6 < 0.0)
				{
					double num8 = num6;
					num9 = ((num8 == num8) ? ((!(num8 < 2147483648.0)) ? int.MaxValue : ((num8 > -2147483648.0) ? ((int)num8) : int.MinValue)) : 0);
				}
				else
				{
					double num10 = num6;
					num9 = ((num10 == num10) ? ((!(num10 < 4294967296.0)) ? (-1) : ((int)((num10 > 0.0) ? ((uint)num10) : 0))) : 0);
				}
				setter((uint)num9 + num);
				return;
			}
			uint num11 = num;
			int num13;
			if (num6 < 0.0)
			{
				double num12 = num6;
				num13 = ((num12 == num12) ? ((!(num12 < 2147483648.0)) ? int.MaxValue : ((num12 > -2147483648.0) ? ((int)num12) : int.MinValue)) : 0);
			}
			else
			{
				double num14 = num6;
				num13 = ((num14 == num14) ? ((!(num14 < 4294967296.0)) ? (-1) : ((int)((num14 > 0.0) ? ((uint)num14) : 0))) : 0);
			}
			setter(num11 - (uint)num13);
		}
	}
}
