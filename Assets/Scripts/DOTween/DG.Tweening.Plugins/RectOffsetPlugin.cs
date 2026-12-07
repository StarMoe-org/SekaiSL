using System;
using DG.Tweening.Core;
using DG.Tweening.Core.Easing;
using DG.Tweening.Core.Enums;
using DG.Tweening.Plugins.Core;
using DG.Tweening.Plugins.Options;
using UnityEngine;

namespace DG.Tweening.Plugins
{
	public class RectOffsetPlugin : global::DG.Tweening.Plugins.Core.ABSTweenPlugin<global::UnityEngine.RectOffset, global::UnityEngine.RectOffset, global::DG.Tweening.Plugins.Options.NoOptions>
	{
		private static global::UnityEngine.RectOffset _r = new global::UnityEngine.RectOffset();

		public override void Reset(global::DG.Tweening.Core.TweenerCore<global::UnityEngine.RectOffset, global::UnityEngine.RectOffset, global::DG.Tweening.Plugins.Options.NoOptions> t)
		{
			t.changeValue = null;
			t.endValue = null;
			t.startValue = null;
		}

		public override void SetFrom(global::DG.Tweening.Core.TweenerCore<global::UnityEngine.RectOffset, global::UnityEngine.RectOffset, global::DG.Tweening.Plugins.Options.NoOptions> t, bool isRelative)
		{
			global::DG.Tweening.Core.DOGetter<global::UnityEngine.RectOffset> getter = t.getter;
			global::UnityEngine.RectOffset endValue = t.endValue;
			t.endValue = getter();
			t.startValue = endValue;
			if (isRelative)
			{
				global::UnityEngine.RectOffset startValue = t.startValue;
				int left = startValue.left;
				startValue.left = t.endValue.left + left;
				global::UnityEngine.RectOffset startValue2 = t.startValue;
				int right = startValue2.right;
				startValue2.right = t.endValue.right + right;
				global::UnityEngine.RectOffset startValue3 = t.startValue;
				int top = startValue3.top;
				startValue3.top = t.endValue.top + top;
				global::UnityEngine.RectOffset startValue4 = t.startValue;
				int bottom = startValue4.bottom;
				startValue4.bottom = t.endValue.bottom + bottom;
			}
			t.setter(t.startValue);
		}

		public override global::UnityEngine.RectOffset ConvertToStartValue(global::DG.Tweening.Core.TweenerCore<global::UnityEngine.RectOffset, global::UnityEngine.RectOffset, global::DG.Tweening.Plugins.Options.NoOptions> t, global::UnityEngine.RectOffset value)
		{
			return new global::UnityEngine.RectOffset(value.left, value.right, value.top, value.bottom);
		}

		public override void SetRelativeEndValue(global::DG.Tweening.Core.TweenerCore<global::UnityEngine.RectOffset, global::UnityEngine.RectOffset, global::DG.Tweening.Plugins.Options.NoOptions> t)
		{
			global::UnityEngine.RectOffset endValue = t.endValue;
			int left = endValue.left;
			endValue.left = t.startValue.left + left;
			global::UnityEngine.RectOffset endValue2 = t.endValue;
			int right = endValue2.right;
			endValue2.right = t.startValue.right + right;
			global::UnityEngine.RectOffset endValue3 = t.endValue;
			int top = endValue3.top;
			endValue3.top = t.startValue.top + top;
			global::UnityEngine.RectOffset endValue4 = t.endValue;
			int bottom = endValue4.bottom;
			endValue4.bottom = t.startValue.bottom + bottom;
		}

		public override void SetChangeValue(global::DG.Tweening.Core.TweenerCore<global::UnityEngine.RectOffset, global::UnityEngine.RectOffset, global::DG.Tweening.Plugins.Options.NoOptions> t)
		{
			t.changeValue = new global::UnityEngine.RectOffset(t.endValue.left - t.startValue.left, t.endValue.right - t.startValue.right, t.endValue.top - t.startValue.top, t.endValue.bottom - t.startValue.bottom);
		}

		public override float GetSpeedBasedDuration(global::DG.Tweening.Plugins.Options.NoOptions options, float unitsXSecond, global::UnityEngine.RectOffset changeValue)
		{
			int right = changeValue.right;
			int bottom = changeValue.bottom;
			return (float)global::System.Math.Sqrt(((right >= 0) ? ((float)right) : (-(float)right)) * ((right >= 0) ? ((float)right) : (-(float)right)) + ((bottom >= 0) ? ((float)bottom) : (-(float)bottom)) * ((bottom >= 0) ? ((float)bottom) : (-(float)bottom))) / unitsXSecond;
		}

		public override void EvaluateAndApply(global::DG.Tweening.Plugins.Options.NoOptions options, global::DG.Tweening.Tween t, bool isRelative, global::DG.Tweening.Core.DOGetter<global::UnityEngine.RectOffset> getter, global::DG.Tweening.Core.DOSetter<global::UnityEngine.RectOffset> setter, float elapsed, global::UnityEngine.RectOffset startValue, global::UnityEngine.RectOffset changeValue, float duration, bool usingInversePosition, global::DG.Tweening.Core.Enums.UpdateNotice updateNotice)
		{
			_r.left = startValue.left;
			_r.right = startValue.right;
			_r.top = startValue.top;
			_r.bottom = startValue.bottom;
			if (t.loopType == global::DG.Tweening.LoopType.Incremental)
			{
				bool isComplete = t.isComplete;
				int completedLoops = t.completedLoops;
				global::UnityEngine.RectOffset r = _r;
				r.left += changeValue.left * (completedLoops - (isComplete ? 1 : 0));
				global::UnityEngine.RectOffset r2 = _r;
				r2.right += changeValue.right * (completedLoops - (isComplete ? 1 : 0));
				global::UnityEngine.RectOffset r3 = _r;
				r3.top += changeValue.top * (completedLoops - (isComplete ? 1 : 0));
				global::UnityEngine.RectOffset r4 = _r;
				r4.bottom += changeValue.bottom * (completedLoops - (isComplete ? 1 : 0));
			}
			if (t.isSequenced)
			{
				global::DG.Tweening.Sequence sequenceParent = t.sequenceParent;
				if (sequenceParent.loopType == global::DG.Tweening.LoopType.Incremental)
				{
					int num = ((t.loopType != global::DG.Tweening.LoopType.Incremental) ? 1 : t.loops);
					bool isComplete2 = sequenceParent.isComplete;
					int completedLoops2 = sequenceParent.completedLoops;
					global::UnityEngine.RectOffset r5 = _r;
					r5.left += changeValue.left * ((completedLoops2 - (isComplete2 ? 1 : 0)) * num);
					global::UnityEngine.RectOffset r6 = _r;
					r6.right += changeValue.right * ((completedLoops2 - (isComplete2 ? 1 : 0)) * num);
					global::UnityEngine.RectOffset r7 = _r;
					r7.top += changeValue.top * ((completedLoops2 - (isComplete2 ? 1 : 0)) * num);
					global::UnityEngine.RectOffset r8 = _r;
					r8.bottom += changeValue.bottom * ((completedLoops2 - (isComplete2 ? 1 : 0)) * num);
				}
			}
			float num2 = global::DG.Tweening.Core.Easing.EaseManager.Evaluate(t.easeType, t.customEase, elapsed, duration, t.easeOvershootOrAmplitude, t.easePeriod);
			int left = _r.left;
			int left2 = changeValue.left;
			double num5;
			if (!(num2 * (float)left2 + (float)left >= 0f))
			{
				if ((((double)(num2 * (float)left2 + (float)left) != global::System.Math.Truncate(num2 * (float)left2 + (float)left)) ? ((double)(num2 * (float)left2 + (float)left) - global::System.Math.Truncate(num2 * (float)left2 + (float)left)) : (((double)(num2 * (float)left2 + (float)left) == 0.0) ? ((double)(num2 * (float)left2 + (float)left)) : ((!((double)(num2 * (float)left2 + (float)left) < 0.0)) ? 0.0 : -0.0))) == -0.5)
				{
					double num3 = -1.0;
					double num4 = global::System.Math.Truncate(num2 * (float)left2 + (float)left);
					num5 = (((((num4 != num4) ? 0L : ((!(num4 < 9.223372036854776E+18)) ? long.MaxValue : ((num4 > -9.223372036854776E+18) ? ((long)num4) : long.MinValue))) & 1L) != 0L) ? (global::System.Math.Truncate(num2 * (float)left2 + (float)left) + num3) : global::System.Math.Truncate(num2 * (float)left2 + (float)left));
				}
				else
				{
					num5 = global::System.Math.Ceiling((double)(num2 * (float)left2 + (float)left) + -0.5);
				}
			}
			else if ((((double)(num2 * (float)left2 + (float)left) != global::System.Math.Truncate(num2 * (float)left2 + (float)left)) ? ((double)(num2 * (float)left2 + (float)left) - global::System.Math.Truncate(num2 * (float)left2 + (float)left)) : (((double)(num2 * (float)left2 + (float)left) == 0.0) ? ((double)(num2 * (float)left2 + (float)left)) : ((!((double)(num2 * (float)left2 + (float)left) < 0.0)) ? 0.0 : -0.0))) == 0.5)
			{
				double num3 = 1.0;
				double num6 = global::System.Math.Truncate(num2 * (float)left2 + (float)left);
				num5 = (((((num6 != num6) ? 0L : ((!(num6 < 9.223372036854776E+18)) ? long.MaxValue : ((num6 > -9.223372036854776E+18) ? ((long)num6) : long.MinValue))) & 1L) != 0L) ? (global::System.Math.Truncate(num2 * (float)left2 + (float)left) + num3) : global::System.Math.Truncate(num2 * (float)left2 + (float)left));
			}
			else
			{
				num5 = global::System.Math.Floor((double)(num2 * (float)left2 + (float)left) + 0.5);
			}
			int right = _r.right;
			int right2 = changeValue.right;
			double num9;
			if (!(num2 * (float)right2 + (float)right >= 0f))
			{
				if ((((double)(num2 * (float)right2 + (float)right) != global::System.Math.Truncate(num2 * (float)right2 + (float)right)) ? ((double)(num2 * (float)right2 + (float)right) - global::System.Math.Truncate(num2 * (float)right2 + (float)right)) : (((double)(num2 * (float)right2 + (float)right) == 0.0) ? ((double)(num2 * (float)right2 + (float)right)) : ((!((double)(num2 * (float)right2 + (float)right) < 0.0)) ? 0.0 : -0.0))) == -0.5)
				{
					double num7 = -1.0;
					double num8 = global::System.Math.Truncate(num2 * (float)right2 + (float)right);
					num9 = (((((num8 != num8) ? 0L : ((!(num8 < 9.223372036854776E+18)) ? long.MaxValue : ((num8 > -9.223372036854776E+18) ? ((long)num8) : long.MinValue))) & 1L) != 0L) ? (global::System.Math.Truncate(num2 * (float)right2 + (float)right) + num7) : global::System.Math.Truncate(num2 * (float)right2 + (float)right));
				}
				else
				{
					num9 = global::System.Math.Ceiling((double)(num2 * (float)right2 + (float)right) + -0.5);
				}
			}
			else if ((((double)(num2 * (float)right2 + (float)right) != global::System.Math.Truncate(num2 * (float)right2 + (float)right)) ? ((double)(num2 * (float)right2 + (float)right) - global::System.Math.Truncate(num2 * (float)right2 + (float)right)) : (((double)(num2 * (float)right2 + (float)right) == 0.0) ? ((double)(num2 * (float)right2 + (float)right)) : ((!((double)(num2 * (float)right2 + (float)right) < 0.0)) ? 0.0 : -0.0))) == 0.5)
			{
				double num7 = 1.0;
				double num10 = global::System.Math.Truncate(num2 * (float)right2 + (float)right);
				num9 = (((((num10 != num10) ? 0L : ((!(num10 < 9.223372036854776E+18)) ? long.MaxValue : ((num10 > -9.223372036854776E+18) ? ((long)num10) : long.MinValue))) & 1L) != 0L) ? (global::System.Math.Truncate(num2 * (float)right2 + (float)right) + num7) : global::System.Math.Truncate(num2 * (float)right2 + (float)right));
			}
			else
			{
				num9 = global::System.Math.Floor((double)(num2 * (float)right2 + (float)right) + 0.5);
			}
			int top = _r.top;
			int top2 = changeValue.top;
			double num13;
			if (!(num2 * (float)top2 + (float)top >= 0f))
			{
				if ((((double)(num2 * (float)top2 + (float)top) != global::System.Math.Truncate(num2 * (float)top2 + (float)top)) ? ((double)(num2 * (float)top2 + (float)top) - global::System.Math.Truncate(num2 * (float)top2 + (float)top)) : (((double)(num2 * (float)top2 + (float)top) == 0.0) ? ((double)(num2 * (float)top2 + (float)top)) : ((!((double)(num2 * (float)top2 + (float)top) < 0.0)) ? 0.0 : -0.0))) == -0.5)
				{
					double num11 = -1.0;
					double num12 = global::System.Math.Truncate(num2 * (float)top2 + (float)top);
					num13 = (((((num12 != num12) ? 0L : ((!(num12 < 9.223372036854776E+18)) ? long.MaxValue : ((num12 > -9.223372036854776E+18) ? ((long)num12) : long.MinValue))) & 1L) != 0L) ? (global::System.Math.Truncate(num2 * (float)top2 + (float)top) + num11) : global::System.Math.Truncate(num2 * (float)top2 + (float)top));
				}
				else
				{
					num13 = global::System.Math.Ceiling((double)(num2 * (float)top2 + (float)top) + -0.5);
				}
			}
			else if ((((double)(num2 * (float)top2 + (float)top) != global::System.Math.Truncate(num2 * (float)top2 + (float)top)) ? ((double)(num2 * (float)top2 + (float)top) - global::System.Math.Truncate(num2 * (float)top2 + (float)top)) : (((double)(num2 * (float)top2 + (float)top) == 0.0) ? ((double)(num2 * (float)top2 + (float)top)) : ((!((double)(num2 * (float)top2 + (float)top) < 0.0)) ? 0.0 : -0.0))) == 0.5)
			{
				double num11 = 1.0;
				double num14 = global::System.Math.Truncate(num2 * (float)top2 + (float)top);
				num13 = (((((num14 != num14) ? 0L : ((!(num14 < 9.223372036854776E+18)) ? long.MaxValue : ((num14 > -9.223372036854776E+18) ? ((long)num14) : long.MinValue))) & 1L) != 0L) ? (global::System.Math.Truncate(num2 * (float)top2 + (float)top) + num11) : global::System.Math.Truncate(num2 * (float)top2 + (float)top));
			}
			else
			{
				num13 = global::System.Math.Floor((double)(num2 * (float)top2 + (float)top) + 0.5);
			}
			int bottom = _r.bottom;
			int bottom2 = changeValue.bottom;
			double num17;
			if (!(num2 * (float)bottom2 + (float)bottom >= 0f))
			{
				if ((((double)(num2 * (float)bottom2 + (float)bottom) != global::System.Math.Truncate(num2 * (float)bottom2 + (float)bottom)) ? ((double)(num2 * (float)bottom2 + (float)bottom) - global::System.Math.Truncate(num2 * (float)bottom2 + (float)bottom)) : (((double)(num2 * (float)bottom2 + (float)bottom) == 0.0) ? ((double)(num2 * (float)bottom2 + (float)bottom)) : ((!((double)(num2 * (float)bottom2 + (float)bottom) < 0.0)) ? 0.0 : -0.0))) == -0.5)
				{
					double num15 = -1.0;
					double num16 = global::System.Math.Truncate(num2 * (float)bottom2 + (float)bottom);
					num17 = (((((num16 != num16) ? 0L : ((!(num16 < 9.223372036854776E+18)) ? long.MaxValue : ((num16 > -9.223372036854776E+18) ? ((long)num16) : long.MinValue))) & 1L) != 0L) ? (global::System.Math.Truncate(num2 * (float)bottom2 + (float)bottom) + num15) : global::System.Math.Truncate(num2 * (float)bottom2 + (float)bottom));
				}
				else
				{
					num17 = global::System.Math.Ceiling((double)(num2 * (float)bottom2 + (float)bottom) + -0.5);
				}
			}
			else if ((((double)(num2 * (float)bottom2 + (float)bottom) != global::System.Math.Truncate(num2 * (float)bottom2 + (float)bottom)) ? ((double)(num2 * (float)bottom2 + (float)bottom) - global::System.Math.Truncate(num2 * (float)bottom2 + (float)bottom)) : (((double)(num2 * (float)bottom2 + (float)bottom) == 0.0) ? ((double)(num2 * (float)bottom2 + (float)bottom)) : ((!((double)(num2 * (float)bottom2 + (float)bottom) < 0.0)) ? 0.0 : -0.0))) == 0.5)
			{
				double num15 = 1.0;
				double num18 = global::System.Math.Truncate(num2 * (float)bottom2 + (float)bottom);
				num17 = (((((num18 != num18) ? 0L : ((!(num18 < 9.223372036854776E+18)) ? long.MaxValue : ((num18 > -9.223372036854776E+18) ? ((long)num18) : long.MinValue))) & 1L) != 0L) ? (global::System.Math.Truncate(num2 * (float)bottom2 + (float)bottom) + num15) : global::System.Math.Truncate(num2 * (float)bottom2 + (float)bottom));
			}
			else
			{
				num17 = global::System.Math.Floor((double)(num2 * (float)bottom2 + (float)bottom) + 0.5);
			}
			int left3;
			if (num5 == double.PositiveInfinity)
			{
				left3 = int.MinValue;
			}
			else
			{
				double num19 = num5;
				left3 = ((num19 == num19) ? ((!(num19 < 2147483648.0)) ? int.MaxValue : ((num19 > -2147483648.0) ? ((int)num19) : int.MinValue)) : 0);
			}
			int right3;
			if (num9 == double.PositiveInfinity)
			{
				right3 = int.MinValue;
			}
			else
			{
				double num20 = num9;
				right3 = ((num20 == num20) ? ((!(num20 < 2147483648.0)) ? int.MaxValue : ((num20 > -2147483648.0) ? ((int)num20) : int.MinValue)) : 0);
			}
			int top3;
			if (num13 == double.PositiveInfinity)
			{
				top3 = int.MinValue;
			}
			else
			{
				double num21 = num13;
				top3 = ((num21 == num21) ? ((!(num21 < 2147483648.0)) ? int.MaxValue : ((num21 > -2147483648.0) ? ((int)num21) : int.MinValue)) : 0);
			}
			int bottom3;
			if (num17 == double.PositiveInfinity)
			{
				bottom3 = int.MinValue;
			}
			else
			{
				double num22 = num17;
				bottom3 = ((num22 == num22) ? ((!(num22 < 2147483648.0)) ? int.MaxValue : ((num22 > -2147483648.0) ? ((int)num22) : int.MinValue)) : 0);
			}
			setter(new global::UnityEngine.RectOffset(left3, right3, top3, bottom3));
		}
	}
}
