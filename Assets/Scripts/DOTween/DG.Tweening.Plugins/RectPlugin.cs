using System;
using DG.Tweening.Core;
using DG.Tweening.Core.Easing;
using DG.Tweening.Core.Enums;
using DG.Tweening.Plugins.Core;
using DG.Tweening.Plugins.Options;
using UnityEngine;

namespace DG.Tweening.Plugins
{
	public class RectPlugin : global::DG.Tweening.Plugins.Core.ABSTweenPlugin<global::UnityEngine.Rect, global::UnityEngine.Rect, global::DG.Tweening.Plugins.Options.RectOptions>
	{
		public override void Reset(global::DG.Tweening.Core.TweenerCore<global::UnityEngine.Rect, global::UnityEngine.Rect, global::DG.Tweening.Plugins.Options.RectOptions> t)
		{
		}

		public override void SetFrom(global::DG.Tweening.Core.TweenerCore<global::UnityEngine.Rect, global::UnityEngine.Rect, global::DG.Tweening.Plugins.Options.RectOptions> t, bool isRelative)
		{
			global::UnityEngine.Rect endValue = t.endValue;
			global::UnityEngine.Rect rect = (t.endValue = t.getter());
			t.startValue = endValue;
			global::UnityEngine.Rect pNewValue;
			float num5;
			float num6;
			float num7;
			float num8;
			if (isRelative)
			{
				float x = ((global::UnityEngine.Rect)t.startValue).x;
				float y = ((global::UnityEngine.Rect)t.startValue).y;
				float width = ((global::UnityEngine.Rect)t.startValue).width;
				float height = ((global::UnityEngine.Rect)t.startValue).height;
				t.startValue = new global::UnityEngine.Rect(x + rect.x, y + rect.y, width + rect.width, height + rect.height);
				float num = x + rect.x;
				float num2 = y + rect.y;
				float num3 = width + rect.width;
				float num4 = height + rect.height;
				pNewValue = new global::UnityEngine.Rect(x + rect.x, y + rect.y, width + rect.width, height + rect.height);
				num5 = num4;
				num6 = num3;
				num7 = num2;
				num8 = num;
			}
			else
			{
				num8 = ((global::UnityEngine.Rect)t.startValue).x;
				num7 = ((global::UnityEngine.Rect)t.startValue).y;
				num6 = ((global::UnityEngine.Rect)t.startValue).width;
				num5 = ((global::UnityEngine.Rect)t.startValue).height;
				pNewValue = t.startValue;
			}
			global::DG.Tweening.Plugins.Options.RectOptions plugOptions = t.plugOptions;
			if (plugOptions.snapping)
			{
				double num11;
				if (!(num8 >= 0f))
				{
					if ((((double)num8 != global::System.Math.Truncate(num8)) ? ((double)num8 - global::System.Math.Truncate(num8)) : (((double)num8 == 0.0) ? ((double)num8) : ((!((double)num8 < 0.0)) ? 0.0 : -0.0))) == -0.5)
					{
						double num9 = -1.0;
						double num10 = global::System.Math.Truncate(num8);
						num11 = (((((num10 != num10) ? 0L : ((!(num10 < 9.223372036854776E+18)) ? long.MaxValue : ((num10 > -9.223372036854776E+18) ? ((long)num10) : long.MinValue))) & 1L) != 0L) ? (global::System.Math.Truncate(num8) + num9) : global::System.Math.Truncate(num8));
					}
					else
					{
						num11 = global::System.Math.Ceiling((double)num8 + -0.5);
					}
				}
				else if ((((double)num8 != global::System.Math.Truncate(num8)) ? ((double)num8 - global::System.Math.Truncate(num8)) : (((double)num8 == 0.0) ? ((double)num8) : ((!((double)num8 < 0.0)) ? 0.0 : -0.0))) == 0.5)
				{
					double num9 = 1.0;
					double num12 = global::System.Math.Truncate(num8);
					num11 = (((((num12 != num12) ? 0L : ((!(num12 < 9.223372036854776E+18)) ? long.MaxValue : ((num12 > -9.223372036854776E+18) ? ((long)num12) : long.MinValue))) & 1L) != 0L) ? (global::System.Math.Truncate(num8) + num9) : global::System.Math.Truncate(num8));
				}
				else
				{
					num11 = global::System.Math.Floor((double)num8 + 0.5);
				}
				double num15;
				if (!(num7 >= 0f))
				{
					if ((((double)num7 != global::System.Math.Truncate(num7)) ? ((double)num7 - global::System.Math.Truncate(num7)) : (((double)num7 == 0.0) ? ((double)num7) : ((!((double)num7 < 0.0)) ? 0.0 : -0.0))) == -0.5)
					{
						double num13 = -1.0;
						double num14 = global::System.Math.Truncate(num7);
						num15 = (((((num14 != num14) ? 0L : ((!(num14 < 9.223372036854776E+18)) ? long.MaxValue : ((num14 > -9.223372036854776E+18) ? ((long)num14) : long.MinValue))) & 1L) != 0L) ? (global::System.Math.Truncate(num7) + num13) : global::System.Math.Truncate(num7));
					}
					else
					{
						num15 = global::System.Math.Ceiling((double)num7 + -0.5);
					}
				}
				else if ((((double)num7 != global::System.Math.Truncate(num7)) ? ((double)num7 - global::System.Math.Truncate(num7)) : (((double)num7 == 0.0) ? ((double)num7) : ((!((double)num7 < 0.0)) ? 0.0 : -0.0))) == 0.5)
				{
					double num13 = 1.0;
					double num16 = global::System.Math.Truncate(num7);
					num15 = (((((num16 != num16) ? 0L : ((!(num16 < 9.223372036854776E+18)) ? long.MaxValue : ((num16 > -9.223372036854776E+18) ? ((long)num16) : long.MinValue))) & 1L) != 0L) ? (global::System.Math.Truncate(num7) + num13) : global::System.Math.Truncate(num7));
				}
				else
				{
					num15 = global::System.Math.Floor((double)num7 + 0.5);
				}
				double num19;
				if (!(num6 >= 0f))
				{
					if ((((double)num6 != global::System.Math.Truncate(num6)) ? ((double)num6 - global::System.Math.Truncate(num6)) : (((double)num6 == 0.0) ? ((double)num6) : ((!((double)num6 < 0.0)) ? 0.0 : -0.0))) == -0.5)
					{
						double num17 = -1.0;
						double num18 = global::System.Math.Truncate(num6);
						num19 = (((((num18 != num18) ? 0L : ((!(num18 < 9.223372036854776E+18)) ? long.MaxValue : ((num18 > -9.223372036854776E+18) ? ((long)num18) : long.MinValue))) & 1L) != 0L) ? (global::System.Math.Truncate(num6) + num17) : global::System.Math.Truncate(num6));
					}
					else
					{
						num19 = global::System.Math.Ceiling((double)num6 + -0.5);
					}
				}
				else if ((((double)num6 != global::System.Math.Truncate(num6)) ? ((double)num6 - global::System.Math.Truncate(num6)) : (((double)num6 == 0.0) ? ((double)num6) : ((!((double)num6 < 0.0)) ? 0.0 : -0.0))) == 0.5)
				{
					double num17 = 1.0;
					double num20 = global::System.Math.Truncate(num6);
					num19 = (((((num20 != num20) ? 0L : ((!(num20 < 9.223372036854776E+18)) ? long.MaxValue : ((num20 > -9.223372036854776E+18) ? ((long)num20) : long.MinValue))) & 1L) != 0L) ? (global::System.Math.Truncate(num6) + num17) : global::System.Math.Truncate(num6));
				}
				else
				{
					num19 = global::System.Math.Floor((double)num6 + 0.5);
				}
				double num23;
				if (!(num5 >= 0f))
				{
					if ((((double)num5 != global::System.Math.Truncate(num5)) ? ((double)num5 - global::System.Math.Truncate(num5)) : (((double)num5 == 0.0) ? ((double)num5) : ((!((double)num5 < 0.0)) ? 0.0 : -0.0))) == -0.5)
					{
						double num21 = -1.0;
						double num22 = global::System.Math.Truncate(num5);
						num23 = (((((num22 != num22) ? 0L : ((!(num22 < 9.223372036854776E+18)) ? long.MaxValue : ((num22 > -9.223372036854776E+18) ? ((long)num22) : long.MinValue))) & 1L) != 0L) ? (global::System.Math.Truncate(num5) + num21) : global::System.Math.Truncate(num5));
					}
					else
					{
						num23 = global::System.Math.Ceiling((double)num5 + -0.5);
					}
				}
				else if ((((double)num5 != global::System.Math.Truncate(num5)) ? ((double)num5 - global::System.Math.Truncate(num5)) : (((double)num5 == 0.0) ? ((double)num5) : ((!((double)num5 < 0.0)) ? 0.0 : -0.0))) == 0.5)
				{
					double num21 = 1.0;
					double num24 = global::System.Math.Truncate(num5);
					num23 = (((((num24 != num24) ? 0L : ((!(num24 < 9.223372036854776E+18)) ? long.MaxValue : ((num24 > -9.223372036854776E+18) ? ((long)num24) : long.MinValue))) & 1L) != 0L) ? (global::System.Math.Truncate(num5) + num21) : global::System.Math.Truncate(num5));
				}
				else
				{
					num23 = global::System.Math.Floor((double)num5 + 0.5);
				}
				pNewValue = new global::UnityEngine.Rect((float)num11, (float)num15, (float)num19, (float)num23);
			}
			t.setter(pNewValue);
		}

		public override global::UnityEngine.Rect ConvertToStartValue(global::DG.Tweening.Core.TweenerCore<global::UnityEngine.Rect, global::UnityEngine.Rect, global::DG.Tweening.Plugins.Options.RectOptions> t, global::UnityEngine.Rect value)
		{
			return value;
		}

		public override void SetRelativeEndValue(global::DG.Tweening.Core.TweenerCore<global::UnityEngine.Rect, global::UnityEngine.Rect, global::DG.Tweening.Plugins.Options.RectOptions> t)
		{
			global::UnityEngine.Rect startValue = t.startValue;
			global::UnityEngine.Rect endValue = t.endValue;
			t.endValue = new global::UnityEngine.Rect(endValue.x + startValue.x, endValue.y + startValue.y, endValue.width + startValue.width, endValue.height + startValue.height);
		}

		public override void SetChangeValue(global::DG.Tweening.Core.TweenerCore<global::UnityEngine.Rect, global::UnityEngine.Rect, global::DG.Tweening.Plugins.Options.RectOptions> t)
		{
			global::UnityEngine.Rect startValue = t.startValue;
			global::UnityEngine.Rect endValue = t.endValue;
			t.changeValue = new global::UnityEngine.Rect(endValue.x - startValue.x, endValue.y - startValue.y, endValue.width - startValue.width, endValue.height - startValue.height);
		}

		public override float GetSpeedBasedDuration(global::DG.Tweening.Plugins.Options.RectOptions options, float unitsXSecond, global::UnityEngine.Rect changeValue)
		{
			return (float)global::System.Math.Sqrt(changeValue.width * changeValue.width + changeValue.height * changeValue.height) / unitsXSecond;
		}

		public override void EvaluateAndApply(global::DG.Tweening.Plugins.Options.RectOptions options, global::DG.Tweening.Tween t, bool isRelative, global::DG.Tweening.Core.DOGetter<global::UnityEngine.Rect> getter, global::DG.Tweening.Core.DOSetter<global::UnityEngine.Rect> setter, float elapsed, global::UnityEngine.Rect startValue, global::UnityEngine.Rect changeValue, float duration, bool usingInversePosition, global::DG.Tweening.Core.Enums.UpdateNotice updateNotice)
		{
			global::DG.Tweening.LoopType loopType = t.loopType;
			float num;
			float num2;
			float num3;
			float num4;
			if (loopType != global::DG.Tweening.LoopType.Incremental)
			{
				float x = startValue.x;
				float y = startValue.y;
				float width = startValue.width;
				num = startValue.height;
				num2 = width;
				num3 = y;
				num4 = x;
			}
			else
			{
				bool isComplete = t.isComplete;
				int completedLoops = t.completedLoops;
				float num5 = startValue.x + changeValue.x * (float)(completedLoops - (isComplete ? 1 : 0));
				float num6 = startValue.y + changeValue.y * (float)(completedLoops - (isComplete ? 1 : 0));
				float num7 = startValue.width + changeValue.width * (float)(completedLoops - (isComplete ? 1 : 0));
				num = startValue.height + changeValue.height * (float)(completedLoops - (isComplete ? 1 : 0));
				num2 = num7;
				num3 = num6;
				num4 = num5;
			}
			if (t.isSequenced)
			{
				global::DG.Tweening.Sequence sequenceParent = t.sequenceParent;
				if (sequenceParent.loopType == global::DG.Tweening.LoopType.Incremental)
				{
					int num8 = ((loopType != global::DG.Tweening.LoopType.Incremental) ? 1 : t.loops);
					bool isComplete2 = sequenceParent.isComplete;
					int completedLoops2 = sequenceParent.completedLoops;
					float num9 = num4 + changeValue.x * (float)((completedLoops2 - (isComplete2 ? 1 : 0)) * num8);
					float num10 = num3 + changeValue.y * (float)((completedLoops2 - (isComplete2 ? 1 : 0)) * num8);
					float num11 = num2 + changeValue.width * (float)((completedLoops2 - (isComplete2 ? 1 : 0)) * num8);
					num += changeValue.height * (float)((completedLoops2 - (isComplete2 ? 1 : 0)) * num8);
					num2 = num11;
					num3 = num10;
					num4 = num9;
				}
			}
			float num12 = global::DG.Tweening.Core.Easing.EaseManager.Evaluate(t.easeType, t.customEase, elapsed, duration, t.easeOvershootOrAmplitude, t.easePeriod);
			global::UnityEngine.Rect pNewValue;
			if (!options.snapping)
			{
				pNewValue = new global::UnityEngine.Rect(num4 + changeValue.x * num12, num3 + changeValue.y * num12, num2 + changeValue.width * num12, num + changeValue.height * num12);
			}
			else
			{
				double num15;
				if (!(num4 + changeValue.x * num12 >= 0f))
				{
					if ((((double)(num4 + changeValue.x * num12) != global::System.Math.Truncate(num4 + changeValue.x * num12)) ? ((double)(num4 + changeValue.x * num12) - global::System.Math.Truncate(num4 + changeValue.x * num12)) : (((double)(num4 + changeValue.x * num12) == 0.0) ? ((double)(num4 + changeValue.x * num12)) : ((!((double)(num4 + changeValue.x * num12) < 0.0)) ? 0.0 : -0.0))) == -0.5)
					{
						double num13 = -1.0;
						double num14 = global::System.Math.Truncate(num4 + changeValue.x * num12);
						num15 = (((((num14 != num14) ? 0L : ((!(num14 < 9.223372036854776E+18)) ? long.MaxValue : ((num14 > -9.223372036854776E+18) ? ((long)num14) : long.MinValue))) & 1L) != 0L) ? (global::System.Math.Truncate(num4 + changeValue.x * num12) + num13) : global::System.Math.Truncate(num4 + changeValue.x * num12));
					}
					else
					{
						num15 = global::System.Math.Ceiling((double)(num4 + changeValue.x * num12) + -0.5);
					}
				}
				else if ((((double)(num4 + changeValue.x * num12) != global::System.Math.Truncate(num4 + changeValue.x * num12)) ? ((double)(num4 + changeValue.x * num12) - global::System.Math.Truncate(num4 + changeValue.x * num12)) : (((double)(num4 + changeValue.x * num12) == 0.0) ? ((double)(num4 + changeValue.x * num12)) : ((!((double)(num4 + changeValue.x * num12) < 0.0)) ? 0.0 : -0.0))) == 0.5)
				{
					double num13 = 1.0;
					double num16 = global::System.Math.Truncate(num4 + changeValue.x * num12);
					num15 = (((((num16 != num16) ? 0L : ((!(num16 < 9.223372036854776E+18)) ? long.MaxValue : ((num16 > -9.223372036854776E+18) ? ((long)num16) : long.MinValue))) & 1L) != 0L) ? (global::System.Math.Truncate(num4 + changeValue.x * num12) + num13) : global::System.Math.Truncate(num4 + changeValue.x * num12));
				}
				else
				{
					num15 = global::System.Math.Floor((double)(num4 + changeValue.x * num12) + 0.5);
				}
				double num19;
				if (!(num3 + changeValue.y * num12 >= 0f))
				{
					if ((((double)(num3 + changeValue.y * num12) != global::System.Math.Truncate(num3 + changeValue.y * num12)) ? ((double)(num3 + changeValue.y * num12) - global::System.Math.Truncate(num3 + changeValue.y * num12)) : (((double)(num3 + changeValue.y * num12) == 0.0) ? ((double)(num3 + changeValue.y * num12)) : ((!((double)(num3 + changeValue.y * num12) < 0.0)) ? 0.0 : -0.0))) == -0.5)
					{
						double num17 = -1.0;
						double num18 = global::System.Math.Truncate(num3 + changeValue.y * num12);
						num19 = (((((num18 != num18) ? 0L : ((!(num18 < 9.223372036854776E+18)) ? long.MaxValue : ((num18 > -9.223372036854776E+18) ? ((long)num18) : long.MinValue))) & 1L) != 0L) ? (global::System.Math.Truncate(num3 + changeValue.y * num12) + num17) : global::System.Math.Truncate(num3 + changeValue.y * num12));
					}
					else
					{
						num19 = global::System.Math.Ceiling((double)(num3 + changeValue.y * num12) + -0.5);
					}
				}
				else if ((((double)(num3 + changeValue.y * num12) != global::System.Math.Truncate(num3 + changeValue.y * num12)) ? ((double)(num3 + changeValue.y * num12) - global::System.Math.Truncate(num3 + changeValue.y * num12)) : (((double)(num3 + changeValue.y * num12) == 0.0) ? ((double)(num3 + changeValue.y * num12)) : ((!((double)(num3 + changeValue.y * num12) < 0.0)) ? 0.0 : -0.0))) == 0.5)
				{
					double num17 = 1.0;
					double num20 = global::System.Math.Truncate(num3 + changeValue.y * num12);
					num19 = (((((num20 != num20) ? 0L : ((!(num20 < 9.223372036854776E+18)) ? long.MaxValue : ((num20 > -9.223372036854776E+18) ? ((long)num20) : long.MinValue))) & 1L) != 0L) ? (global::System.Math.Truncate(num3 + changeValue.y * num12) + num17) : global::System.Math.Truncate(num3 + changeValue.y * num12));
				}
				else
				{
					num19 = global::System.Math.Floor((double)(num3 + changeValue.y * num12) + 0.5);
				}
				double num23;
				if (!(num2 + changeValue.width * num12 >= 0f))
				{
					if ((((double)(num2 + changeValue.width * num12) != global::System.Math.Truncate(num2 + changeValue.width * num12)) ? ((double)(num2 + changeValue.width * num12) - global::System.Math.Truncate(num2 + changeValue.width * num12)) : (((double)(num2 + changeValue.width * num12) == 0.0) ? ((double)(num2 + changeValue.width * num12)) : ((!((double)(num2 + changeValue.width * num12) < 0.0)) ? 0.0 : -0.0))) == -0.5)
					{
						double num21 = -1.0;
						double num22 = global::System.Math.Truncate(num2 + changeValue.width * num12);
						num23 = (((((num22 != num22) ? 0L : ((!(num22 < 9.223372036854776E+18)) ? long.MaxValue : ((num22 > -9.223372036854776E+18) ? ((long)num22) : long.MinValue))) & 1L) != 0L) ? (global::System.Math.Truncate(num2 + changeValue.width * num12) + num21) : global::System.Math.Truncate(num2 + changeValue.width * num12));
					}
					else
					{
						num23 = global::System.Math.Ceiling((double)(num2 + changeValue.width * num12) + -0.5);
					}
				}
				else if ((((double)(num2 + changeValue.width * num12) != global::System.Math.Truncate(num2 + changeValue.width * num12)) ? ((double)(num2 + changeValue.width * num12) - global::System.Math.Truncate(num2 + changeValue.width * num12)) : (((double)(num2 + changeValue.width * num12) == 0.0) ? ((double)(num2 + changeValue.width * num12)) : ((!((double)(num2 + changeValue.width * num12) < 0.0)) ? 0.0 : -0.0))) == 0.5)
				{
					double num21 = 1.0;
					double num24 = global::System.Math.Truncate(num2 + changeValue.width * num12);
					num23 = (((((num24 != num24) ? 0L : ((!(num24 < 9.223372036854776E+18)) ? long.MaxValue : ((num24 > -9.223372036854776E+18) ? ((long)num24) : long.MinValue))) & 1L) != 0L) ? (global::System.Math.Truncate(num2 + changeValue.width * num12) + num21) : global::System.Math.Truncate(num2 + changeValue.width * num12));
				}
				else
				{
					num23 = global::System.Math.Floor((double)(num2 + changeValue.width * num12) + 0.5);
				}
				double num27;
				if (!(num + changeValue.height * num12 >= 0f))
				{
					if ((((double)(num + changeValue.height * num12) != global::System.Math.Truncate(num + changeValue.height * num12)) ? ((double)(num + changeValue.height * num12) - global::System.Math.Truncate(num + changeValue.height * num12)) : (((double)(num + changeValue.height * num12) == 0.0) ? ((double)(num + changeValue.height * num12)) : ((!((double)(num + changeValue.height * num12) < 0.0)) ? 0.0 : -0.0))) == -0.5)
					{
						double num25 = -1.0;
						double num26 = global::System.Math.Truncate(num + changeValue.height * num12);
						num27 = (((((num26 != num26) ? 0L : ((!(num26 < 9.223372036854776E+18)) ? long.MaxValue : ((num26 > -9.223372036854776E+18) ? ((long)num26) : long.MinValue))) & 1L) != 0L) ? (global::System.Math.Truncate(num + changeValue.height * num12) + num25) : global::System.Math.Truncate(num + changeValue.height * num12));
					}
					else
					{
						num27 = global::System.Math.Ceiling((double)(num + changeValue.height * num12) + -0.5);
					}
				}
				else if ((((double)(num + changeValue.height * num12) != global::System.Math.Truncate(num + changeValue.height * num12)) ? ((double)(num + changeValue.height * num12) - global::System.Math.Truncate(num + changeValue.height * num12)) : (((double)(num + changeValue.height * num12) == 0.0) ? ((double)(num + changeValue.height * num12)) : ((!((double)(num + changeValue.height * num12) < 0.0)) ? 0.0 : -0.0))) == 0.5)
				{
					double num25 = 1.0;
					double num28 = global::System.Math.Truncate(num + changeValue.height * num12);
					num27 = (((((num28 != num28) ? 0L : ((!(num28 < 9.223372036854776E+18)) ? long.MaxValue : ((num28 > -9.223372036854776E+18) ? ((long)num28) : long.MinValue))) & 1L) != 0L) ? (global::System.Math.Truncate(num + changeValue.height * num12) + num25) : global::System.Math.Truncate(num + changeValue.height * num12));
				}
				else
				{
					num27 = global::System.Math.Floor((double)(num + changeValue.height * num12) + 0.5);
				}
				pNewValue = new global::UnityEngine.Rect((float)num15, (float)num19, (float)num23, (float)num27);
			}
			setter(pNewValue);
		}
	}
}
