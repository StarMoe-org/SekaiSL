using DG.Tweening.Core;
using DG.Tweening.Core.Easing;
using DG.Tweening.Core.Enums;
using DG.Tweening.Plugins.Core;
using DG.Tweening.Plugins.Options;

namespace DG.Tweening.Plugins
{
	public class DoublePlugin : global::DG.Tweening.Plugins.Core.ABSTweenPlugin<double, double, global::DG.Tweening.Plugins.Options.NoOptions>
	{
		public override void Reset(global::DG.Tweening.Core.TweenerCore<double, double, global::DG.Tweening.Plugins.Options.NoOptions> t)
		{
		}

		public override void SetFrom(global::DG.Tweening.Core.TweenerCore<double, double, global::DG.Tweening.Plugins.Options.NoOptions> t, bool isRelative)
		{
			global::DG.Tweening.Core.DOGetter<double> getter = t.getter;
			double endValue = t.endValue;
			double num = getter();
			global::DG.Tweening.Core.DOSetter<double> setter = t.setter;
			t.startValue = ((!isRelative) ? endValue : (endValue + num));
			t.endValue = num;
			setter((!isRelative) ? endValue : (endValue + num));
		}

		public override double ConvertToStartValue(global::DG.Tweening.Core.TweenerCore<double, double, global::DG.Tweening.Plugins.Options.NoOptions> t, double value)
		{
			return value;
		}

		public override void SetRelativeEndValue(global::DG.Tweening.Core.TweenerCore<double, double, global::DG.Tweening.Plugins.Options.NoOptions> t)
		{
			double startValue = t.startValue;
			t.endValue += startValue;
		}

		public override void SetChangeValue(global::DG.Tweening.Core.TweenerCore<double, double, global::DG.Tweening.Plugins.Options.NoOptions> t)
		{
			double startValue = t.startValue;
			t.changeValue = t.endValue - startValue;
		}

		public override float GetSpeedBasedDuration(global::DG.Tweening.Plugins.Options.NoOptions options, float unitsXSecond, double changeValue)
		{
			return (!((float)changeValue / unitsXSecond < 0f)) ? ((float)changeValue / unitsXSecond) : (-((float)changeValue / unitsXSecond));
		}

		public override void EvaluateAndApply(global::DG.Tweening.Plugins.Options.NoOptions options, global::DG.Tweening.Tween t, bool isRelative, global::DG.Tweening.Core.DOGetter<double> getter, global::DG.Tweening.Core.DOSetter<double> setter, float elapsed, double startValue, double changeValue, float duration, bool usingInversePosition, global::DG.Tweening.Core.Enums.UpdateNotice updateNotice)
		{
			global::DG.Tweening.LoopType loopType = t.loopType;
			double num;
			if (loopType != global::DG.Tweening.LoopType.Incremental)
			{
				num = startValue;
			}
			else
			{
				bool isComplete = t.isComplete;
				num = (double)(t.completedLoops - (isComplete ? 1 : 0)) * changeValue + startValue;
			}
			if (t.isSequenced)
			{
				global::DG.Tweening.Sequence sequenceParent = t.sequenceParent;
				if (sequenceParent.loopType == global::DG.Tweening.LoopType.Incremental)
				{
					double num2 = ((loopType == global::DG.Tweening.LoopType.Incremental) ? ((double)t.loops) : 1.0);
					bool isComplete2 = sequenceParent.isComplete;
					num += num2 * changeValue * (double)(sequenceParent.completedLoops - (isComplete2 ? 1 : 0));
				}
			}
			setter(num + (double)global::DG.Tweening.Core.Easing.EaseManager.Evaluate(t.easeType, t.customEase, elapsed, duration, t.easeOvershootOrAmplitude, t.easePeriod) * changeValue);
		}
	}
}
