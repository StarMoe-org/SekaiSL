using DG.Tweening.Core;
using DG.Tweening.Core.Easing;
using DG.Tweening.Core.Enums;
using DG.Tweening.Plugins.Core;
using DG.Tweening.Plugins.Options;

namespace DG.Tweening.Plugins
{
	public class UlongPlugin : global::DG.Tweening.Plugins.Core.ABSTweenPlugin<ulong, ulong, global::DG.Tweening.Plugins.Options.NoOptions>
	{
		public override void Reset(global::DG.Tweening.Core.TweenerCore<ulong, ulong, global::DG.Tweening.Plugins.Options.NoOptions> t)
		{
		}

		public override void SetFrom(global::DG.Tweening.Core.TweenerCore<ulong, ulong, global::DG.Tweening.Plugins.Options.NoOptions> t, bool isRelative)
		{
			global::DG.Tweening.Core.DOGetter<ulong> getter = t.getter;
			ulong endValue = t.endValue;
			ulong num = getter();
			global::DG.Tweening.Core.DOSetter<ulong> setter = t.setter;
			t.startValue = ((!isRelative) ? 0L : num) + endValue;
			t.endValue = num;
			setter(((!isRelative) ? 0L : num) + endValue);
		}

		public override ulong ConvertToStartValue(global::DG.Tweening.Core.TweenerCore<ulong, ulong, global::DG.Tweening.Plugins.Options.NoOptions> t, ulong value)
		{
			return value;
		}

		public override void SetRelativeEndValue(global::DG.Tweening.Core.TweenerCore<ulong, ulong, global::DG.Tweening.Plugins.Options.NoOptions> t)
		{
			t.endValue = t.startValue + t.endValue;
		}

		public override void SetChangeValue(global::DG.Tweening.Core.TweenerCore<ulong, ulong, global::DG.Tweening.Plugins.Options.NoOptions> t)
		{
			ulong startValue = t.startValue;
			t.changeValue = t.endValue - startValue;
		}

		public override float GetSpeedBasedDuration(global::DG.Tweening.Plugins.Options.NoOptions options, float unitsXSecond, ulong changeValue)
		{
			return (!((float)(double)changeValue / unitsXSecond < 0f)) ? ((float)(double)changeValue / unitsXSecond) : (-((float)(double)changeValue / unitsXSecond));
		}

		public override void EvaluateAndApply(global::DG.Tweening.Plugins.Options.NoOptions options, global::DG.Tweening.Tween t, bool isRelative, global::DG.Tweening.Core.DOGetter<ulong> getter, global::DG.Tweening.Core.DOSetter<ulong> setter, float elapsed, ulong startValue, ulong changeValue, float duration, bool usingInversePosition, global::DG.Tweening.Core.Enums.UpdateNotice updateNotice)
		{
			global::DG.Tweening.LoopType loopType = t.loopType;
			ulong num;
			if (loopType != global::DG.Tweening.LoopType.Incremental)
			{
				num = startValue;
			}
			else
			{
				bool isComplete = t.isComplete;
				num = startValue + (uint)(t.completedLoops - (isComplete ? 1 : 0)) * changeValue;
			}
			if (t.isSequenced)
			{
				global::DG.Tweening.Sequence sequenceParent = t.sequenceParent;
				if (sequenceParent.loopType == global::DG.Tweening.LoopType.Incremental)
				{
					ulong num2 = ((loopType != global::DG.Tweening.LoopType.Incremental) ? 1uL : ((uint)t.loops));
					bool isComplete2 = sequenceParent.isComplete;
					num += num2 * changeValue * (uint)(sequenceParent.completedLoops - (isComplete2 ? 1 : 0));
				}
			}
			setter((ulong)((decimal)num + (decimal)changeValue * (decimal)global::DG.Tweening.Core.Easing.EaseManager.Evaluate(t.easeType, t.customEase, elapsed, duration, t.easeOvershootOrAmplitude, t.easePeriod)));
		}
	}
}
