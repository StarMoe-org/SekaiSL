using System;
using DG.Tweening.Core;
using DG.Tweening.Core.Easing;
using DG.Tweening.Core.Enums;
using DG.Tweening.Plugins.Core;
using DG.Tweening.Plugins.Options;
using UnityEngine;

namespace DG.Tweening.Plugins
{
	public class Vector2Plugin : global::DG.Tweening.Plugins.Core.ABSTweenPlugin<global::UnityEngine.Vector2, global::UnityEngine.Vector2, global::DG.Tweening.Plugins.Options.VectorOptions>
	{
		public override void Reset(global::DG.Tweening.Core.TweenerCore<global::UnityEngine.Vector2, global::UnityEngine.Vector2, global::DG.Tweening.Plugins.Options.VectorOptions> t)
		{
		}

		public override void SetFrom(global::DG.Tweening.Core.TweenerCore<global::UnityEngine.Vector2, global::UnityEngine.Vector2, global::DG.Tweening.Plugins.Options.VectorOptions> t, bool isRelative)
		{
			global::DG.Tweening.Core.DOGetter<global::UnityEngine.Vector2> getter = t.getter;
			float x = t.endValue.x;
			global::UnityEngine.Vector2 endValue = t.endValue;
			float y = t.endValue.y;
			global::UnityEngine.Vector2 endValue2 = getter();
			global::DG.Tweening.AxisConstraint axisConstraint = t.plugOptions.axisConstraint;
			t.endValue = endValue2;
			t.startValue = ((!isRelative) ? endValue : new global::UnityEngine.Vector2
			{
				x = x + endValue2.x,
				y = y + endValue2.y
			});
			float num2;
			float num3;
			switch (axisConstraint)
			{
			default:
			{
				float num4 = ((!isRelative) ? x : (x + endValue2.x));
				num2 = ((!isRelative) ? y : (y + endValue2.y));
				num3 = num4;
				break;
			}
			case global::DG.Tweening.AxisConstraint.Y:
			{
				float x2 = endValue2.x;
				num2 = ((!isRelative) ? y : (y + endValue2.y));
				num3 = x2;
				break;
			}
			case global::DG.Tweening.AxisConstraint.X:
			{
				float num = ((!isRelative) ? x : (x + endValue2.x));
				num2 = endValue2.y;
				num3 = num;
				break;
			}
			}
			if (t.plugOptions.snapping)
			{
				double num7;
				if (!(num3 >= 0f))
				{
					if ((((double)num3 != global::System.Math.Truncate(num3)) ? ((double)num3 - global::System.Math.Truncate(num3)) : (((double)num3 == 0.0) ? ((double)num3) : ((!((double)num3 < 0.0)) ? 0.0 : -0.0))) == -0.5)
					{
						double num5 = -1.0;
						double num6 = global::System.Math.Truncate(num3);
						num7 = (((((num6 != num6) ? 0L : ((!(num6 < 9.223372036854776E+18)) ? long.MaxValue : ((num6 > -9.223372036854776E+18) ? ((long)num6) : long.MinValue))) & 1L) != 0L) ? (global::System.Math.Truncate(num3) + num5) : global::System.Math.Truncate(num3));
					}
					else
					{
						num7 = global::System.Math.Ceiling((double)num3 + -0.5);
					}
				}
				else if ((((double)num3 != global::System.Math.Truncate(num3)) ? ((double)num3 - global::System.Math.Truncate(num3)) : (((double)num3 == 0.0) ? ((double)num3) : ((!((double)num3 < 0.0)) ? 0.0 : -0.0))) == 0.5)
				{
					double num5 = 1.0;
					double num8 = global::System.Math.Truncate(num3);
					num7 = (((((num8 != num8) ? 0L : ((!(num8 < 9.223372036854776E+18)) ? long.MaxValue : ((num8 > -9.223372036854776E+18) ? ((long)num8) : long.MinValue))) & 1L) != 0L) ? (global::System.Math.Truncate(num3) + num5) : global::System.Math.Truncate(num3));
				}
				else
				{
					num7 = global::System.Math.Floor((double)num3 + 0.5);
				}
				double num11;
				if (!(num2 >= 0f))
				{
					if ((((double)num2 != global::System.Math.Truncate(num2)) ? ((double)num2 - global::System.Math.Truncate(num2)) : (((double)num2 == 0.0) ? ((double)num2) : ((!((double)num2 < 0.0)) ? 0.0 : -0.0))) == -0.5)
					{
						double num9 = -1.0;
						double num10 = global::System.Math.Truncate(num2);
						num11 = (((((num10 != num10) ? 0L : ((!(num10 < 9.223372036854776E+18)) ? long.MaxValue : ((num10 > -9.223372036854776E+18) ? ((long)num10) : long.MinValue))) & 1L) != 0L) ? (global::System.Math.Truncate(num2) + num9) : global::System.Math.Truncate(num2));
					}
					else
					{
						num11 = global::System.Math.Ceiling((double)num2 + -0.5);
					}
				}
				else if ((((double)num2 != global::System.Math.Truncate(num2)) ? ((double)num2 - global::System.Math.Truncate(num2)) : (((double)num2 == 0.0) ? ((double)num2) : ((!((double)num2 < 0.0)) ? 0.0 : -0.0))) == 0.5)
				{
					double num9 = 1.0;
					double num12 = global::System.Math.Truncate(num2);
					num11 = (((((num12 != num12) ? 0L : ((!(num12 < 9.223372036854776E+18)) ? long.MaxValue : ((num12 > -9.223372036854776E+18) ? ((long)num12) : long.MinValue))) & 1L) != 0L) ? (global::System.Math.Truncate(num2) + num9) : global::System.Math.Truncate(num2));
				}
				else
				{
					num11 = global::System.Math.Floor((double)num2 + 0.5);
				}
				num3 = (float)num7;
				num2 = (float)num11;
			}
			t.setter(new global::UnityEngine.Vector2
			{
				x = num3,
				y = num2
			});
		}

		public override global::UnityEngine.Vector2 ConvertToStartValue(global::DG.Tweening.Core.TweenerCore<global::UnityEngine.Vector2, global::UnityEngine.Vector2, global::DG.Tweening.Plugins.Options.VectorOptions> t, global::UnityEngine.Vector2 value)
		{
			return value;
		}

		public override void SetRelativeEndValue(global::DG.Tweening.Core.TweenerCore<global::UnityEngine.Vector2, global::UnityEngine.Vector2, global::DG.Tweening.Plugins.Options.VectorOptions> t)
		{
			global::UnityEngine.Vector2 startValue = t.startValue;
			global::UnityEngine.Vector2 endValue = t.endValue;
			t.endValue = new global::UnityEngine.Vector2
			{
				x = endValue.x + startValue.x,
				y = endValue.y + startValue.y
			};
		}

		public override void SetChangeValue(global::DG.Tweening.Core.TweenerCore<global::UnityEngine.Vector2, global::UnityEngine.Vector2, global::DG.Tweening.Plugins.Options.VectorOptions> t)
		{
			switch (t.plugOptions.axisConstraint)
			{
			case global::DG.Tweening.AxisConstraint.X:
			{
				float x = t.endValue.x;
				float x2 = t.startValue.x;
				t.changeValue = new global::UnityEngine.Vector2
				{
					x = x - x2
				};
				break;
			}
			default:
			{
				global::UnityEngine.Vector2 startValue = t.startValue;
				global::UnityEngine.Vector2 endValue = t.endValue;
				t.changeValue = new global::UnityEngine.Vector2
				{
					x = endValue.x - startValue.x,
					y = endValue.y - startValue.y
				};
				break;
			}
			case global::DG.Tweening.AxisConstraint.Y:
			{
				float y = t.endValue.y;
				float y2 = t.startValue.y;
				t.changeValue = new global::UnityEngine.Vector2
				{
					y = y - y2
				};
				break;
			}
			}
		}

		public override float GetSpeedBasedDuration(global::DG.Tweening.Plugins.Options.VectorOptions options, float unitsXSecond, global::UnityEngine.Vector2 changeValue)
		{
			return (float)global::System.Math.Sqrt(changeValue.x * changeValue.x + changeValue.y * changeValue.y) / unitsXSecond;
		}

		public override void EvaluateAndApply(global::DG.Tweening.Plugins.Options.VectorOptions options, global::DG.Tweening.Tween t, bool isRelative, global::DG.Tweening.Core.DOGetter<global::UnityEngine.Vector2> getter, global::DG.Tweening.Core.DOSetter<global::UnityEngine.Vector2> setter, float elapsed, global::UnityEngine.Vector2 startValue, global::UnityEngine.Vector2 changeValue, float duration, bool usingInversePosition, global::DG.Tweening.Core.Enums.UpdateNotice updateNotice)
		{
			global::DG.Tweening.LoopType loopType = t.loopType;
			float num;
			float num2;
			if (loopType != global::DG.Tweening.LoopType.Incremental)
			{
				float x = startValue.x;
				num = startValue.y;
				num2 = x;
			}
			else
			{
				bool isComplete = t.isComplete;
				int completedLoops = t.completedLoops;
				float num3 = startValue.x + changeValue.x * (float)(completedLoops - (isComplete ? 1 : 0));
				num = startValue.y + changeValue.y * (float)(completedLoops - (isComplete ? 1 : 0));
				num2 = num3;
			}
			if (t.isSequenced)
			{
				global::DG.Tweening.Sequence sequenceParent = t.sequenceParent;
				if (sequenceParent.loopType == global::DG.Tweening.LoopType.Incremental)
				{
					int num4 = ((loopType != global::DG.Tweening.LoopType.Incremental) ? 1 : t.loops);
					bool isComplete2 = sequenceParent.isComplete;
					int completedLoops2 = sequenceParent.completedLoops;
					float num5 = num2 + changeValue.x * (float)num4 * (float)(completedLoops2 - (isComplete2 ? 1 : 0));
					num += changeValue.y * (float)num4 * (float)(completedLoops2 - (isComplete2 ? 1 : 0));
					num2 = num5;
				}
			}
			float num6 = global::DG.Tweening.Core.Easing.EaseManager.Evaluate(t.easeType, t.customEase, elapsed, duration, t.easeOvershootOrAmplitude, t.easePeriod);
			if (options.axisConstraint != global::DG.Tweening.AxisConstraint.Y)
			{
				float y;
				float x2;
				if (options.axisConstraint == global::DG.Tweening.AxisConstraint.X)
				{
					global::UnityEngine.Vector2 vector = getter();
					if ((ulong)(byte)((options.snapping ? 1 : 0) & 1) << 32 == 0L)
					{
						float num7 = num2 + changeValue.x * num6;
						y = vector.y;
						x2 = num7;
					}
					else
					{
						double num10;
						if (!(num2 + changeValue.x * num6 >= 0f))
						{
							if ((((double)(num2 + changeValue.x * num6) != global::System.Math.Truncate(num2 + changeValue.x * num6)) ? ((double)(num2 + changeValue.x * num6) - global::System.Math.Truncate(num2 + changeValue.x * num6)) : (((double)(num2 + changeValue.x * num6) == 0.0) ? ((double)(num2 + changeValue.x * num6)) : ((!((double)(num2 + changeValue.x * num6) < 0.0)) ? 0.0 : -0.0))) == -0.5)
							{
								double num8 = -1.0;
								double num9 = global::System.Math.Truncate(num2 + changeValue.x * num6);
								num10 = (((((num9 != num9) ? 0L : ((!(num9 < 9.223372036854776E+18)) ? long.MaxValue : ((num9 > -9.223372036854776E+18) ? ((long)num9) : long.MinValue))) & 1L) != 0L) ? (global::System.Math.Truncate(num2 + changeValue.x * num6) + num8) : global::System.Math.Truncate(num2 + changeValue.x * num6));
							}
							else
							{
								num10 = global::System.Math.Ceiling((double)(num2 + changeValue.x * num6) + -0.5);
							}
						}
						else if ((((double)(num2 + changeValue.x * num6) != global::System.Math.Truncate(num2 + changeValue.x * num6)) ? ((double)(num2 + changeValue.x * num6) - global::System.Math.Truncate(num2 + changeValue.x * num6)) : (((double)(num2 + changeValue.x * num6) == 0.0) ? ((double)(num2 + changeValue.x * num6)) : ((!((double)(num2 + changeValue.x * num6) < 0.0)) ? 0.0 : -0.0))) == 0.5)
						{
							double num8 = 1.0;
							double num11 = global::System.Math.Truncate(num2 + changeValue.x * num6);
							num10 = (((((num11 != num11) ? 0L : ((!(num11 < 9.223372036854776E+18)) ? long.MaxValue : ((num11 > -9.223372036854776E+18) ? ((long)num11) : long.MinValue))) & 1L) != 0L) ? (global::System.Math.Truncate(num2 + changeValue.x * num6) + num8) : global::System.Math.Truncate(num2 + changeValue.x * num6));
						}
						else
						{
							num10 = global::System.Math.Floor((double)(num2 + changeValue.x * num6) + 0.5);
						}
						float num12 = (float)num10;
						y = vector.y;
						x2 = num12;
					}
				}
				else if ((ulong)(byte)((options.snapping ? 1 : 0) & 1) << 32 == 0L)
				{
					float num13 = num2 + changeValue.x * num6;
					y = num + changeValue.y * num6;
					x2 = num13;
				}
				else
				{
					double num16;
					if (!(num2 + changeValue.x * num6 >= 0f))
					{
						if ((((double)(num2 + changeValue.x * num6) != global::System.Math.Truncate(num2 + changeValue.x * num6)) ? ((double)(num2 + changeValue.x * num6) - global::System.Math.Truncate(num2 + changeValue.x * num6)) : (((double)(num2 + changeValue.x * num6) == 0.0) ? ((double)(num2 + changeValue.x * num6)) : ((!((double)(num2 + changeValue.x * num6) < 0.0)) ? 0.0 : -0.0))) == -0.5)
						{
							double num14 = -1.0;
							double num15 = global::System.Math.Truncate(num2 + changeValue.x * num6);
							num16 = (((((num15 != num15) ? 0L : ((!(num15 < 9.223372036854776E+18)) ? long.MaxValue : ((num15 > -9.223372036854776E+18) ? ((long)num15) : long.MinValue))) & 1L) != 0L) ? (global::System.Math.Truncate(num2 + changeValue.x * num6) + num14) : global::System.Math.Truncate(num2 + changeValue.x * num6));
						}
						else
						{
							num16 = global::System.Math.Ceiling((double)(num2 + changeValue.x * num6) + -0.5);
						}
					}
					else if ((((double)(num2 + changeValue.x * num6) != global::System.Math.Truncate(num2 + changeValue.x * num6)) ? ((double)(num2 + changeValue.x * num6) - global::System.Math.Truncate(num2 + changeValue.x * num6)) : (((double)(num2 + changeValue.x * num6) == 0.0) ? ((double)(num2 + changeValue.x * num6)) : ((!((double)(num2 + changeValue.x * num6) < 0.0)) ? 0.0 : -0.0))) == 0.5)
					{
						double num14 = 1.0;
						double num17 = global::System.Math.Truncate(num2 + changeValue.x * num6);
						num16 = (((((num17 != num17) ? 0L : ((!(num17 < 9.223372036854776E+18)) ? long.MaxValue : ((num17 > -9.223372036854776E+18) ? ((long)num17) : long.MinValue))) & 1L) != 0L) ? (global::System.Math.Truncate(num2 + changeValue.x * num6) + num14) : global::System.Math.Truncate(num2 + changeValue.x * num6));
					}
					else
					{
						num16 = global::System.Math.Floor((double)(num2 + changeValue.x * num6) + 0.5);
					}
					double num20;
					if (!(num + changeValue.y * num6 >= 0f))
					{
						if ((((double)(num + changeValue.y * num6) != global::System.Math.Truncate(num + changeValue.y * num6)) ? ((double)(num + changeValue.y * num6) - global::System.Math.Truncate(num + changeValue.y * num6)) : (((double)(num + changeValue.y * num6) == 0.0) ? ((double)(num + changeValue.y * num6)) : ((!((double)(num + changeValue.y * num6) < 0.0)) ? 0.0 : -0.0))) == -0.5)
						{
							double num18 = -1.0;
							double num19 = global::System.Math.Truncate(num + changeValue.y * num6);
							num20 = (((((num19 != num19) ? 0L : ((!(num19 < 9.223372036854776E+18)) ? long.MaxValue : ((num19 > -9.223372036854776E+18) ? ((long)num19) : long.MinValue))) & 1L) != 0L) ? (global::System.Math.Truncate(num + changeValue.y * num6) + num18) : global::System.Math.Truncate(num + changeValue.y * num6));
						}
						else
						{
							num20 = global::System.Math.Ceiling((double)(num + changeValue.y * num6) + -0.5);
						}
					}
					else if ((((double)(num + changeValue.y * num6) != global::System.Math.Truncate(num + changeValue.y * num6)) ? ((double)(num + changeValue.y * num6) - global::System.Math.Truncate(num + changeValue.y * num6)) : (((double)(num + changeValue.y * num6) == 0.0) ? ((double)(num + changeValue.y * num6)) : ((!((double)(num + changeValue.y * num6) < 0.0)) ? 0.0 : -0.0))) == 0.5)
					{
						double num18 = 1.0;
						double num21 = global::System.Math.Truncate(num + changeValue.y * num6);
						num20 = (((((num21 != num21) ? 0L : ((!(num21 < 9.223372036854776E+18)) ? long.MaxValue : ((num21 > -9.223372036854776E+18) ? ((long)num21) : long.MinValue))) & 1L) != 0L) ? (global::System.Math.Truncate(num + changeValue.y * num6) + num18) : global::System.Math.Truncate(num + changeValue.y * num6));
					}
					else
					{
						num20 = global::System.Math.Floor((double)(num + changeValue.y * num6) + 0.5);
					}
					x2 = (float)num16;
					y = (float)num20;
				}
				setter(new global::UnityEngine.Vector2
				{
					x = x2,
					y = y
				});
				return;
			}
			global::UnityEngine.Vector2 vector2 = getter();
			float y2;
			if ((ulong)(byte)((options.snapping ? 1 : 0) & 1) << 32 == 0L)
			{
				y2 = num + changeValue.y * num6;
			}
			else
			{
				double num24;
				if (!(num + changeValue.y * num6 >= 0f))
				{
					if ((((double)(num + changeValue.y * num6) != global::System.Math.Truncate(num + changeValue.y * num6)) ? ((double)(num + changeValue.y * num6) - global::System.Math.Truncate(num + changeValue.y * num6)) : (((double)(num + changeValue.y * num6) == 0.0) ? ((double)(num + changeValue.y * num6)) : ((!((double)(num + changeValue.y * num6) < 0.0)) ? 0.0 : -0.0))) == -0.5)
					{
						double num22 = -1.0;
						double num23 = global::System.Math.Truncate(num + changeValue.y * num6);
						num24 = (((((num23 != num23) ? 0L : ((!(num23 < 9.223372036854776E+18)) ? long.MaxValue : ((num23 > -9.223372036854776E+18) ? ((long)num23) : long.MinValue))) & 1L) != 0L) ? (global::System.Math.Truncate(num + changeValue.y * num6) + num22) : global::System.Math.Truncate(num + changeValue.y * num6));
					}
					else
					{
						num24 = global::System.Math.Ceiling((double)(num + changeValue.y * num6) + -0.5);
					}
				}
				else if ((((double)(num + changeValue.y * num6) != global::System.Math.Truncate(num + changeValue.y * num6)) ? ((double)(num + changeValue.y * num6) - global::System.Math.Truncate(num + changeValue.y * num6)) : (((double)(num + changeValue.y * num6) == 0.0) ? ((double)(num + changeValue.y * num6)) : ((!((double)(num + changeValue.y * num6) < 0.0)) ? 0.0 : -0.0))) == 0.5)
				{
					double num22 = 1.0;
					double num25 = global::System.Math.Truncate(num + changeValue.y * num6);
					num24 = (((((num25 != num25) ? 0L : ((!(num25 < 9.223372036854776E+18)) ? long.MaxValue : ((num25 > -9.223372036854776E+18) ? ((long)num25) : long.MinValue))) & 1L) != 0L) ? (global::System.Math.Truncate(num + changeValue.y * num6) + num22) : global::System.Math.Truncate(num + changeValue.y * num6));
				}
				else
				{
					num24 = global::System.Math.Floor((double)(num + changeValue.y * num6) + 0.5);
				}
				y2 = (float)num24;
			}
			setter(new global::UnityEngine.Vector2
			{
				x = vector2.x,
				y = y2
			});
		}
	}
}
