using System;
using DG.Tweening.Core;
using DG.Tweening.Core.Easing;
using DG.Tweening.Core.Enums;
using DG.Tweening.Plugins.Core;
using DG.Tweening.Plugins.Options;
using UnityEngine;

namespace DG.Tweening.Plugins
{
	public class ColorPlugin : global::DG.Tweening.Plugins.Core.ABSTweenPlugin<global::UnityEngine.Color, global::UnityEngine.Color, global::DG.Tweening.Plugins.Options.ColorOptions>
	{
		public override void Reset(global::DG.Tweening.Core.TweenerCore<global::UnityEngine.Color, global::UnityEngine.Color, global::DG.Tweening.Plugins.Options.ColorOptions> t)
		{
		}

		public override void SetFrom(global::DG.Tweening.Core.TweenerCore<global::UnityEngine.Color, global::UnityEngine.Color, global::DG.Tweening.Plugins.Options.ColorOptions> t, bool isRelative)
		{
			global::DG.Tweening.Core.DOGetter<global::UnityEngine.Color> getter = t.getter;
			if (getter == null)
			{
				throw new global::System.NullReferenceException();
			}
			float num = t.endValue.b;
			float num2 = t.endValue.a;
			float num3 = t.endValue.r;
			float num4 = t.endValue.g;
			global::UnityEngine.Color color = (t.endValue = getter());
			if (isRelative)
			{
				float num5 = num3 + color.r;
				float num6 = num4 + color.g;
				float num7 = num + color.b;
				num2 += color.a;
				num = num7;
				num4 = num6;
				num3 = num5;
			}
			t.startValue.r = num3;
			t.startValue.g = num4;
			global::DG.Tweening.Core.DOSetter<global::UnityEngine.Color> setter = t.setter;
			t.startValue.b = num;
			t.startValue.a = num2;
			global::DG.Tweening.Plugins.Options.ColorOptions plugOptions = t.plugOptions;
			float r = t.startValue.r;
			float r2 = t.endValue.r;
			float g = t.startValue.g;
			float g2 = t.endValue.g;
			float b = t.startValue.b;
			float b2 = t.endValue.b;
			setter(new global::UnityEngine.Color
			{
				r = (plugOptions.alphaOnly ? r2 : r),
				g = (plugOptions.alphaOnly ? g2 : g),
				b = (plugOptions.alphaOnly ? b2 : b),
				a = num2
			});
		}

		public override global::UnityEngine.Color ConvertToStartValue(global::DG.Tweening.Core.TweenerCore<global::UnityEngine.Color, global::UnityEngine.Color, global::DG.Tweening.Plugins.Options.ColorOptions> t, global::UnityEngine.Color value)
		{
			return value;
		}

		public override void SetRelativeEndValue(global::DG.Tweening.Core.TweenerCore<global::UnityEngine.Color, global::UnityEngine.Color, global::DG.Tweening.Plugins.Options.ColorOptions> t)
		{
			global::UnityEngine.Color startValue = t.startValue;
			global::UnityEngine.Color endValue = t.endValue;
			t.endValue = new global::UnityEngine.Color
			{
				r = endValue.r + startValue.r,
				g = endValue.g + startValue.g,
				b = endValue.b + startValue.b,
				a = endValue.a + startValue.a
			};
		}

		public override void SetChangeValue(global::DG.Tweening.Core.TweenerCore<global::UnityEngine.Color, global::UnityEngine.Color, global::DG.Tweening.Plugins.Options.ColorOptions> t)
		{
			global::UnityEngine.Color startValue = t.startValue;
			global::UnityEngine.Color endValue = t.endValue;
			t.changeValue = new global::UnityEngine.Color
			{
				r = endValue.r - startValue.r,
				g = endValue.g - startValue.g,
				b = endValue.b - startValue.b,
				a = endValue.a - startValue.a
			};
		}

		public override float GetSpeedBasedDuration(global::DG.Tweening.Plugins.Options.ColorOptions options, float unitsXSecond, global::UnityEngine.Color changeValue)
		{
			return 1f / unitsXSecond;
		}

		public override void EvaluateAndApply(global::DG.Tweening.Plugins.Options.ColorOptions options, global::DG.Tweening.Tween t, bool isRelative, global::DG.Tweening.Core.DOGetter<global::UnityEngine.Color> getter, global::DG.Tweening.Core.DOSetter<global::UnityEngine.Color> setter, float elapsed, global::UnityEngine.Color startValue, global::UnityEngine.Color changeValue, float duration, bool usingInversePosition, global::DG.Tweening.Core.Enums.UpdateNotice updateNotice)
		{
			global::DG.Tweening.LoopType loopType = t.loopType;
			float num;
			float num2;
			float num3;
			float num4;
			if (loopType != global::DG.Tweening.LoopType.Incremental)
			{
				float r = startValue.r;
				float g = startValue.g;
				float b = startValue.b;
				num = startValue.a;
				num2 = b;
				num3 = g;
				num4 = r;
			}
			else
			{
				bool isComplete = t.isComplete;
				int completedLoops = t.completedLoops;
				float num5 = startValue.r + changeValue.r * (float)(completedLoops - (isComplete ? 1 : 0));
				float num6 = startValue.g + changeValue.g * (float)(completedLoops - (isComplete ? 1 : 0));
				float num7 = startValue.b + changeValue.b * (float)(completedLoops - (isComplete ? 1 : 0));
				num = startValue.a + changeValue.a * (float)(completedLoops - (isComplete ? 1 : 0));
				num2 = num7;
				num3 = num6;
				num4 = num5;
			}
			if (t.isSequenced)
			{
				global::DG.Tweening.Sequence sequenceParent = t.sequenceParent;
				if (sequenceParent.loopType == global::DG.Tweening.LoopType.Incremental)
				{
					float num8 = ((loopType == global::DG.Tweening.LoopType.Incremental) ? ((float)t.loops) : 1f);
					bool isComplete2 = sequenceParent.isComplete;
					int completedLoops2 = sequenceParent.completedLoops;
					float num9 = num4 + changeValue.r * num8 * (float)(completedLoops2 - (isComplete2 ? 1 : 0));
					float num10 = num3 + changeValue.g * num8 * (float)(completedLoops2 - (isComplete2 ? 1 : 0));
					float num11 = num2 + changeValue.b * num8 * (float)(completedLoops2 - (isComplete2 ? 1 : 0));
					num += changeValue.a * num8 * (float)(completedLoops2 - (isComplete2 ? 1 : 0));
					num2 = num11;
					num3 = num10;
					num4 = num9;
				}
			}
			float num12 = global::DG.Tweening.Core.Easing.EaseManager.Evaluate(t.easeType, t.customEase, elapsed, duration, t.easeOvershootOrAmplitude, t.easePeriod);
			if (!options.alphaOnly)
			{
				setter(new global::UnityEngine.Color
				{
					r = num4 + changeValue.r * num12,
					g = num3 + changeValue.g * num12,
					b = num2 + changeValue.b * num12,
					a = num + changeValue.a * num12
				});
			}
			else
			{
				global::UnityEngine.Color color = getter();
				setter(new global::UnityEngine.Color
				{
					r = color.r,
					g = color.g,
					b = color.b,
					a = num + changeValue.a * num12
				});
			}
		}
	}
}
