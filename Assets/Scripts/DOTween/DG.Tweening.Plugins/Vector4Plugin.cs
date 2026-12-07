using System;
using DG.Tweening.Core;
using DG.Tweening.Core.Easing;
using DG.Tweening.Core.Enums;
using DG.Tweening.Plugins.Core;
using DG.Tweening.Plugins.Options;
using UnityEngine;

namespace DG.Tweening.Plugins
{
	public class Vector4Plugin : global::DG.Tweening.Plugins.Core.ABSTweenPlugin<global::UnityEngine.Vector4, global::UnityEngine.Vector4, global::DG.Tweening.Plugins.Options.VectorOptions>
	{
		public override void Reset(global::DG.Tweening.Core.TweenerCore<global::UnityEngine.Vector4, global::UnityEngine.Vector4, global::DG.Tweening.Plugins.Options.VectorOptions> t)
		{
		}

		public override void SetFrom(global::DG.Tweening.Core.TweenerCore<global::UnityEngine.Vector4, global::UnityEngine.Vector4, global::DG.Tweening.Plugins.Options.VectorOptions> t, bool isRelative)
		{
			global::DG.Tweening.Core.DOGetter<global::UnityEngine.Vector4> getter = t.getter;
			float num = t.endValue.x;
			float num2 = t.endValue.y;
			float num3 = t.endValue.z;
			float num4 = t.endValue.w;
			global::UnityEngine.Vector4 vector = (t.endValue = getter());
			if (isRelative)
			{
				float num5 = num + vector.x;
				float num6 = num2 + vector.y;
				float num7 = num3 + vector.z;
				num4 += vector.w;
				num3 = num7;
				num2 = num6;
				num = num5;
			}
			global::DG.Tweening.AxisConstraint axisConstraint = t.plugOptions.axisConstraint;
			t.startValue = new global::UnityEngine.Vector4
			{
				x = num,
				y = num2,
				z = num3,
				w = num4
			};
			if (axisConstraint > global::DG.Tweening.AxisConstraint.Y)
			{
				if (axisConstraint != global::DG.Tweening.AxisConstraint.Z)
				{
					if (axisConstraint != global::DG.Tweening.AxisConstraint.W)
					{
						goto IL_0277;
					}
					num3 = vector.z;
				}
				else
				{
					num4 = vector.w;
				}
				num2 = vector.y;
				num = vector.x;
			}
			else
			{
				switch (axisConstraint)
				{
				case global::DG.Tweening.AxisConstraint.Y:
				{
					float z2 = vector.z;
					num4 = vector.w;
					num3 = z2;
					num = vector.x;
					break;
				}
				case global::DG.Tweening.AxisConstraint.X:
				{
					float y = vector.y;
					float z = vector.z;
					num4 = vector.w;
					num3 = z;
					num2 = y;
					break;
				}
				}
			}
			IL_0277:
			if (t.plugOptions.snapping)
			{
				double num10;
				if (!(num >= 0f))
				{
					if ((((double)num != global::System.Math.Truncate(num)) ? ((double)num - global::System.Math.Truncate(num)) : (((double)num == 0.0) ? ((double)num) : ((!((double)num < 0.0)) ? 0.0 : -0.0))) == -0.5)
					{
						double num8 = -1.0;
						double num9 = global::System.Math.Truncate(num);
						num10 = (((((num9 != num9) ? 0L : ((!(num9 < 9.223372036854776E+18)) ? long.MaxValue : ((num9 > -9.223372036854776E+18) ? ((long)num9) : long.MinValue))) & 1L) != 0L) ? (global::System.Math.Truncate(num) + num8) : global::System.Math.Truncate(num));
					}
					else
					{
						num10 = global::System.Math.Ceiling((double)num + -0.5);
					}
				}
				else if ((((double)num != global::System.Math.Truncate(num)) ? ((double)num - global::System.Math.Truncate(num)) : (((double)num == 0.0) ? ((double)num) : ((!((double)num < 0.0)) ? 0.0 : -0.0))) == 0.5)
				{
					double num8 = 1.0;
					double num11 = global::System.Math.Truncate(num);
					num10 = (((((num11 != num11) ? 0L : ((!(num11 < 9.223372036854776E+18)) ? long.MaxValue : ((num11 > -9.223372036854776E+18) ? ((long)num11) : long.MinValue))) & 1L) != 0L) ? (global::System.Math.Truncate(num) + num8) : global::System.Math.Truncate(num));
				}
				else
				{
					num10 = global::System.Math.Floor((double)num + 0.5);
				}
				double num14;
				if (!(num2 >= 0f))
				{
					if ((((double)num2 != global::System.Math.Truncate(num2)) ? ((double)num2 - global::System.Math.Truncate(num2)) : (((double)num2 == 0.0) ? ((double)num2) : ((!((double)num2 < 0.0)) ? 0.0 : -0.0))) == -0.5)
					{
						double num12 = -1.0;
						double num13 = global::System.Math.Truncate(num2);
						num14 = (((((num13 != num13) ? 0L : ((!(num13 < 9.223372036854776E+18)) ? long.MaxValue : ((num13 > -9.223372036854776E+18) ? ((long)num13) : long.MinValue))) & 1L) != 0L) ? (global::System.Math.Truncate(num2) + num12) : global::System.Math.Truncate(num2));
					}
					else
					{
						num14 = global::System.Math.Ceiling((double)num2 + -0.5);
					}
				}
				else if ((((double)num2 != global::System.Math.Truncate(num2)) ? ((double)num2 - global::System.Math.Truncate(num2)) : (((double)num2 == 0.0) ? ((double)num2) : ((!((double)num2 < 0.0)) ? 0.0 : -0.0))) == 0.5)
				{
					double num12 = 1.0;
					double num15 = global::System.Math.Truncate(num2);
					num14 = (((((num15 != num15) ? 0L : ((!(num15 < 9.223372036854776E+18)) ? long.MaxValue : ((num15 > -9.223372036854776E+18) ? ((long)num15) : long.MinValue))) & 1L) != 0L) ? (global::System.Math.Truncate(num2) + num12) : global::System.Math.Truncate(num2));
				}
				else
				{
					num14 = global::System.Math.Floor((double)num2 + 0.5);
				}
				double num18;
				if (!(num3 >= 0f))
				{
					if ((((double)num3 != global::System.Math.Truncate(num3)) ? ((double)num3 - global::System.Math.Truncate(num3)) : (((double)num3 == 0.0) ? ((double)num3) : ((!((double)num3 < 0.0)) ? 0.0 : -0.0))) == -0.5)
					{
						double num16 = -1.0;
						double num17 = global::System.Math.Truncate(num3);
						num18 = (((((num17 != num17) ? 0L : ((!(num17 < 9.223372036854776E+18)) ? long.MaxValue : ((num17 > -9.223372036854776E+18) ? ((long)num17) : long.MinValue))) & 1L) != 0L) ? (global::System.Math.Truncate(num3) + num16) : global::System.Math.Truncate(num3));
					}
					else
					{
						num18 = global::System.Math.Ceiling((double)num3 + -0.5);
					}
				}
				else if ((((double)num3 != global::System.Math.Truncate(num3)) ? ((double)num3 - global::System.Math.Truncate(num3)) : (((double)num3 == 0.0) ? ((double)num3) : ((!((double)num3 < 0.0)) ? 0.0 : -0.0))) == 0.5)
				{
					double num16 = 1.0;
					double num19 = global::System.Math.Truncate(num3);
					num18 = (((((num19 != num19) ? 0L : ((!(num19 < 9.223372036854776E+18)) ? long.MaxValue : ((num19 > -9.223372036854776E+18) ? ((long)num19) : long.MinValue))) & 1L) != 0L) ? (global::System.Math.Truncate(num3) + num16) : global::System.Math.Truncate(num3));
				}
				else
				{
					num18 = global::System.Math.Floor((double)num3 + 0.5);
				}
				double num22;
				if (!(num4 >= 0f))
				{
					if ((((double)num4 != global::System.Math.Truncate(num4)) ? ((double)num4 - global::System.Math.Truncate(num4)) : (((double)num4 == 0.0) ? ((double)num4) : ((!((double)num4 < 0.0)) ? 0.0 : -0.0))) == -0.5)
					{
						double num20 = -1.0;
						double num21 = global::System.Math.Truncate(num4);
						num22 = (((((num21 != num21) ? 0L : ((!(num21 < 9.223372036854776E+18)) ? long.MaxValue : ((num21 > -9.223372036854776E+18) ? ((long)num21) : long.MinValue))) & 1L) != 0L) ? (global::System.Math.Truncate(num4) + num20) : global::System.Math.Truncate(num4));
					}
					else
					{
						num22 = global::System.Math.Ceiling((double)num4 + -0.5);
					}
				}
				else if ((((double)num4 != global::System.Math.Truncate(num4)) ? ((double)num4 - global::System.Math.Truncate(num4)) : (((double)num4 == 0.0) ? ((double)num4) : ((!((double)num4 < 0.0)) ? 0.0 : -0.0))) == 0.5)
				{
					double num20 = 1.0;
					double num23 = global::System.Math.Truncate(num4);
					num22 = (((((num23 != num23) ? 0L : ((!(num23 < 9.223372036854776E+18)) ? long.MaxValue : ((num23 > -9.223372036854776E+18) ? ((long)num23) : long.MinValue))) & 1L) != 0L) ? (global::System.Math.Truncate(num4) + num20) : global::System.Math.Truncate(num4));
				}
				else
				{
					num22 = global::System.Math.Floor((double)num4 + 0.5);
				}
				num = (float)num10;
				num2 = (float)num14;
				num3 = (float)num18;
				num4 = (float)num22;
			}
			t.setter(new global::UnityEngine.Vector4
			{
				x = num,
				y = num2,
				z = num3,
				w = num4
			});
		}

		public override global::UnityEngine.Vector4 ConvertToStartValue(global::DG.Tweening.Core.TweenerCore<global::UnityEngine.Vector4, global::UnityEngine.Vector4, global::DG.Tweening.Plugins.Options.VectorOptions> t, global::UnityEngine.Vector4 value)
		{
			return value;
		}

		public override void SetRelativeEndValue(global::DG.Tweening.Core.TweenerCore<global::UnityEngine.Vector4, global::UnityEngine.Vector4, global::DG.Tweening.Plugins.Options.VectorOptions> t)
		{
			global::UnityEngine.Vector4 startValue = t.startValue;
			global::UnityEngine.Vector4 endValue = t.endValue;
			t.endValue = new global::UnityEngine.Vector4
			{
				x = endValue.x + startValue.x,
				y = endValue.y + startValue.y,
				z = endValue.z + startValue.z,
				w = endValue.w + startValue.w
			};
		}

		public override void SetChangeValue(global::DG.Tweening.Core.TweenerCore<global::UnityEngine.Vector4, global::UnityEngine.Vector4, global::DG.Tweening.Plugins.Options.VectorOptions> t)
		{
			float x;
			float y;
			float z;
			float w;
			switch (t.plugOptions.axisConstraint)
			{
			case global::DG.Tweening.AxisConstraint.W:
			{
				float w4 = t.endValue.w;
				float w5 = t.startValue.w;
				x = 0f;
				y = 0f;
				z = 0f;
				w = w4 - w5;
				break;
			}
			case global::DG.Tweening.AxisConstraint.Z:
			{
				float z4 = t.endValue.z;
				float z5 = t.startValue.z;
				x = 0f;
				y = 0f;
				z = z4 - z5;
				w = 0f;
				break;
			}
			case global::DG.Tweening.AxisConstraint.Y:
			{
				float y4 = t.endValue.y;
				float y5 = t.startValue.y;
				x = 0f;
				y = y4 - y5;
				z = 0f;
				w = 0f;
				break;
			}
			default:
			{
				float x2 = t.endValue.x;
				float y2 = t.endValue.y;
				float z2 = t.endValue.z;
				float w2 = t.endValue.w;
				float x3 = t.startValue.x;
				float y3 = t.startValue.y;
				float z3 = t.startValue.z;
				float w3 = t.startValue.w;
				x = x2 - x3;
				y = y2 - y3;
				z = z2 - z3;
				w = w2 - w3;
				break;
			}
			case global::DG.Tweening.AxisConstraint.X:
				x = t.endValue.x - t.startValue.x;
				y = 0f;
				z = 0f;
				w = 0f;
				break;
			}
			t.changeValue = new global::UnityEngine.Vector4
			{
				x = x,
				y = y,
				z = z,
				w = w
			};
		}

		public override float GetSpeedBasedDuration(global::DG.Tweening.Plugins.Options.VectorOptions options, float unitsXSecond, global::UnityEngine.Vector4 changeValue)
		{
			return (float)global::System.Math.Sqrt(changeValue.w * changeValue.w + (changeValue.z * changeValue.z + (changeValue.x * changeValue.x + changeValue.y * changeValue.y))) / unitsXSecond;
		}

		public override void EvaluateAndApply(global::DG.Tweening.Plugins.Options.VectorOptions options, global::DG.Tweening.Tween t, bool isRelative, global::DG.Tweening.Core.DOGetter<global::UnityEngine.Vector4> getter, global::DG.Tweening.Core.DOSetter<global::UnityEngine.Vector4> setter, float elapsed, global::UnityEngine.Vector4 startValue, global::UnityEngine.Vector4 changeValue, float duration, bool usingInversePosition, global::DG.Tweening.Core.Enums.UpdateNotice updateNotice)
		{
			global::DG.Tweening.LoopType loopType = t.loopType;
			float num;
			float num2;
			float num3;
			float num4;
			if (loopType != global::DG.Tweening.LoopType.Incremental)
			{
				float w = startValue.w;
				float z = startValue.z;
				float y = startValue.y;
				num = startValue.x;
				num2 = y;
				num3 = z;
				num4 = w;
			}
			else
			{
				bool isComplete = t.isComplete;
				int completedLoops = t.completedLoops;
				float num5 = startValue.w + changeValue.w * (float)(completedLoops - (isComplete ? 1 : 0));
				float num6 = startValue.z + changeValue.z * (float)(completedLoops - (isComplete ? 1 : 0));
				float num7 = startValue.y + changeValue.y * (float)(completedLoops - (isComplete ? 1 : 0));
				num = startValue.x + changeValue.x * (float)(completedLoops - (isComplete ? 1 : 0));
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
					float num9 = num4 + changeValue.w * (float)num8 * (float)(completedLoops2 - (isComplete2 ? 1 : 0));
					float num10 = num3 + changeValue.z * (float)num8 * (float)(completedLoops2 - (isComplete2 ? 1 : 0));
					float num11 = num2 + changeValue.y * (float)num8 * (float)(completedLoops2 - (isComplete2 ? 1 : 0));
					num += changeValue.x * (float)num8 * (float)(completedLoops2 - (isComplete2 ? 1 : 0));
					num2 = num11;
					num3 = num10;
					num4 = num9;
				}
			}
			float num12 = global::DG.Tweening.Core.Easing.EaseManager.Evaluate(t.easeType, t.customEase, elapsed, duration, t.easeOvershootOrAmplitude, t.easePeriod);
			float z2;
			float w2;
			float y3;
			float x2;
			if (options.axisConstraint > global::DG.Tweening.AxisConstraint.Y)
			{
				if (options.axisConstraint == global::DG.Tweening.AxisConstraint.Z)
				{
					global::UnityEngine.Vector4 vector = getter();
					if ((ulong)(byte)((options.snapping ? 1 : 0) & 1) << 32 == 0L)
					{
						z2 = num3 + changeValue.z * num12;
					}
					else
					{
						double num15;
						if (!(num3 + changeValue.z * num12 >= 0f))
						{
							if ((((double)(num3 + changeValue.z * num12) != global::System.Math.Truncate(num3 + changeValue.z * num12)) ? ((double)(num3 + changeValue.z * num12) - global::System.Math.Truncate(num3 + changeValue.z * num12)) : (((double)(num3 + changeValue.z * num12) == 0.0) ? ((double)(num3 + changeValue.z * num12)) : ((!((double)(num3 + changeValue.z * num12) < 0.0)) ? 0.0 : -0.0))) == -0.5)
							{
								double num13 = -1.0;
								double num14 = global::System.Math.Truncate(num3 + changeValue.z * num12);
								num15 = (((((num14 != num14) ? 0L : ((!(num14 < 9.223372036854776E+18)) ? long.MaxValue : ((num14 > -9.223372036854776E+18) ? ((long)num14) : long.MinValue))) & 1L) != 0L) ? (global::System.Math.Truncate(num3 + changeValue.z * num12) + num13) : global::System.Math.Truncate(num3 + changeValue.z * num12));
							}
							else
							{
								num15 = global::System.Math.Ceiling((double)(num3 + changeValue.z * num12) + -0.5);
							}
						}
						else if ((((double)(num3 + changeValue.z * num12) != global::System.Math.Truncate(num3 + changeValue.z * num12)) ? ((double)(num3 + changeValue.z * num12) - global::System.Math.Truncate(num3 + changeValue.z * num12)) : (((double)(num3 + changeValue.z * num12) == 0.0) ? ((double)(num3 + changeValue.z * num12)) : ((!((double)(num3 + changeValue.z * num12) < 0.0)) ? 0.0 : -0.0))) == 0.5)
						{
							double num13 = 1.0;
							double num16 = global::System.Math.Truncate(num3 + changeValue.z * num12);
							num15 = (((((num16 != num16) ? 0L : ((!(num16 < 9.223372036854776E+18)) ? long.MaxValue : ((num16 > -9.223372036854776E+18) ? ((long)num16) : long.MinValue))) & 1L) != 0L) ? (global::System.Math.Truncate(num3 + changeValue.z * num12) + num13) : global::System.Math.Truncate(num3 + changeValue.z * num12));
						}
						else
						{
							num15 = global::System.Math.Floor((double)(num3 + changeValue.z * num12) + 0.5);
						}
						z2 = (float)num15;
					}
					float x = vector.x;
					float y2 = vector.y;
					w2 = vector.w;
					y3 = y2;
					x2 = x;
					goto IL_2882;
				}
				if (options.axisConstraint == global::DG.Tweening.AxisConstraint.W)
				{
					global::UnityEngine.Vector4 vector2 = getter();
					float w3;
					if ((ulong)(byte)((options.snapping ? 1 : 0) & 1) << 32 == 0L)
					{
						w3 = num4 + changeValue.w * num12;
					}
					else
					{
						double num19;
						if (!(num4 + changeValue.w * num12 >= 0f))
						{
							if ((((double)(num4 + changeValue.w * num12) != global::System.Math.Truncate(num4 + changeValue.w * num12)) ? ((double)(num4 + changeValue.w * num12) - global::System.Math.Truncate(num4 + changeValue.w * num12)) : (((double)(num4 + changeValue.w * num12) == 0.0) ? ((double)(num4 + changeValue.w * num12)) : ((!((double)(num4 + changeValue.w * num12) < 0.0)) ? 0.0 : -0.0))) == -0.5)
							{
								double num17 = -1.0;
								double num18 = global::System.Math.Truncate(num4 + changeValue.w * num12);
								num19 = (((((num18 != num18) ? 0L : ((!(num18 < 9.223372036854776E+18)) ? long.MaxValue : ((num18 > -9.223372036854776E+18) ? ((long)num18) : long.MinValue))) & 1L) != 0L) ? (global::System.Math.Truncate(num4 + changeValue.w * num12) + num17) : global::System.Math.Truncate(num4 + changeValue.w * num12));
							}
							else
							{
								num19 = global::System.Math.Ceiling((double)(num4 + changeValue.w * num12) + -0.5);
							}
						}
						else if ((((double)(num4 + changeValue.w * num12) != global::System.Math.Truncate(num4 + changeValue.w * num12)) ? ((double)(num4 + changeValue.w * num12) - global::System.Math.Truncate(num4 + changeValue.w * num12)) : (((double)(num4 + changeValue.w * num12) == 0.0) ? ((double)(num4 + changeValue.w * num12)) : ((!((double)(num4 + changeValue.w * num12) < 0.0)) ? 0.0 : -0.0))) == 0.5)
						{
							double num17 = 1.0;
							double num20 = global::System.Math.Truncate(num4 + changeValue.w * num12);
							num19 = (((((num20 != num20) ? 0L : ((!(num20 < 9.223372036854776E+18)) ? long.MaxValue : ((num20 > -9.223372036854776E+18) ? ((long)num20) : long.MinValue))) & 1L) != 0L) ? (global::System.Math.Truncate(num4 + changeValue.w * num12) + num17) : global::System.Math.Truncate(num4 + changeValue.w * num12));
						}
						else
						{
							num19 = global::System.Math.Floor((double)(num4 + changeValue.w * num12) + 0.5);
						}
						w3 = (float)num19;
					}
					setter(new global::UnityEngine.Vector4
					{
						x = vector2.x,
						y = vector2.y,
						z = vector2.z,
						w = w3
					});
					return;
				}
			}
			else
			{
				if (options.axisConstraint == global::DG.Tweening.AxisConstraint.X)
				{
					global::UnityEngine.Vector4 vector3 = getter();
					float x3;
					if ((ulong)(byte)((options.snapping ? 1 : 0) & 1) << 32 == 0L)
					{
						x3 = num + changeValue.x * num12;
					}
					else
					{
						double num23;
						if (!(num + changeValue.x * num12 >= 0f))
						{
							if ((((double)(num + changeValue.x * num12) != global::System.Math.Truncate(num + changeValue.x * num12)) ? ((double)(num + changeValue.x * num12) - global::System.Math.Truncate(num + changeValue.x * num12)) : (((double)(num + changeValue.x * num12) == 0.0) ? ((double)(num + changeValue.x * num12)) : ((!((double)(num + changeValue.x * num12) < 0.0)) ? 0.0 : -0.0))) == -0.5)
							{
								double num21 = -1.0;
								double num22 = global::System.Math.Truncate(num + changeValue.x * num12);
								num23 = (((((num22 != num22) ? 0L : ((!(num22 < 9.223372036854776E+18)) ? long.MaxValue : ((num22 > -9.223372036854776E+18) ? ((long)num22) : long.MinValue))) & 1L) != 0L) ? (global::System.Math.Truncate(num + changeValue.x * num12) + num21) : global::System.Math.Truncate(num + changeValue.x * num12));
							}
							else
							{
								num23 = global::System.Math.Ceiling((double)(num + changeValue.x * num12) + -0.5);
							}
						}
						else if ((((double)(num + changeValue.x * num12) != global::System.Math.Truncate(num + changeValue.x * num12)) ? ((double)(num + changeValue.x * num12) - global::System.Math.Truncate(num + changeValue.x * num12)) : (((double)(num + changeValue.x * num12) == 0.0) ? ((double)(num + changeValue.x * num12)) : ((!((double)(num + changeValue.x * num12) < 0.0)) ? 0.0 : -0.0))) == 0.5)
						{
							double num21 = 1.0;
							double num24 = global::System.Math.Truncate(num + changeValue.x * num12);
							num23 = (((((num24 != num24) ? 0L : ((!(num24 < 9.223372036854776E+18)) ? long.MaxValue : ((num24 > -9.223372036854776E+18) ? ((long)num24) : long.MinValue))) & 1L) != 0L) ? (global::System.Math.Truncate(num + changeValue.x * num12) + num21) : global::System.Math.Truncate(num + changeValue.x * num12));
						}
						else
						{
							num23 = global::System.Math.Floor((double)(num + changeValue.x * num12) + 0.5);
						}
						x3 = (float)num23;
					}
					setter(new global::UnityEngine.Vector4
					{
						x = x3,
						y = vector3.y,
						z = vector3.z,
						w = vector3.w
					});
					return;
				}
				if (options.axisConstraint == global::DG.Tweening.AxisConstraint.Y)
				{
					global::UnityEngine.Vector4 vector4 = getter();
					float y4;
					if ((ulong)(byte)((options.snapping ? 1 : 0) & 1) << 32 == 0L)
					{
						y4 = num2 + changeValue.y * num12;
					}
					else
					{
						double num27;
						if (!(num2 + changeValue.y * num12 >= 0f))
						{
							if ((((double)(num2 + changeValue.y * num12) != global::System.Math.Truncate(num2 + changeValue.y * num12)) ? ((double)(num2 + changeValue.y * num12) - global::System.Math.Truncate(num2 + changeValue.y * num12)) : (((double)(num2 + changeValue.y * num12) == 0.0) ? ((double)(num2 + changeValue.y * num12)) : ((!((double)(num2 + changeValue.y * num12) < 0.0)) ? 0.0 : -0.0))) == -0.5)
							{
								double num25 = -1.0;
								double num26 = global::System.Math.Truncate(num2 + changeValue.y * num12);
								num27 = (((((num26 != num26) ? 0L : ((!(num26 < 9.223372036854776E+18)) ? long.MaxValue : ((num26 > -9.223372036854776E+18) ? ((long)num26) : long.MinValue))) & 1L) != 0L) ? (global::System.Math.Truncate(num2 + changeValue.y * num12) + num25) : global::System.Math.Truncate(num2 + changeValue.y * num12));
							}
							else
							{
								num27 = global::System.Math.Ceiling((double)(num2 + changeValue.y * num12) + -0.5);
							}
						}
						else if ((((double)(num2 + changeValue.y * num12) != global::System.Math.Truncate(num2 + changeValue.y * num12)) ? ((double)(num2 + changeValue.y * num12) - global::System.Math.Truncate(num2 + changeValue.y * num12)) : (((double)(num2 + changeValue.y * num12) == 0.0) ? ((double)(num2 + changeValue.y * num12)) : ((!((double)(num2 + changeValue.y * num12) < 0.0)) ? 0.0 : -0.0))) == 0.5)
						{
							double num25 = 1.0;
							double num28 = global::System.Math.Truncate(num2 + changeValue.y * num12);
							num27 = (((((num28 != num28) ? 0L : ((!(num28 < 9.223372036854776E+18)) ? long.MaxValue : ((num28 > -9.223372036854776E+18) ? ((long)num28) : long.MinValue))) & 1L) != 0L) ? (global::System.Math.Truncate(num2 + changeValue.y * num12) + num25) : global::System.Math.Truncate(num2 + changeValue.y * num12));
						}
						else
						{
							num27 = global::System.Math.Floor((double)(num2 + changeValue.y * num12) + 0.5);
						}
						y4 = (float)num27;
					}
					setter(new global::UnityEngine.Vector4
					{
						x = vector4.x,
						y = y4,
						z = vector4.z,
						w = vector4.w
					});
					return;
				}
			}
			if ((ulong)(byte)((options.snapping ? 1 : 0) & 1) << 32 == 0L)
			{
				float num29 = num + changeValue.x * num12;
				float num30 = num2 + changeValue.y * num12;
				float num31 = num3 + changeValue.z * num12;
				w2 = num4 + changeValue.w * num12;
				z2 = num31;
				y3 = num30;
				x2 = num29;
			}
			else
			{
				double num34;
				if (!(num + changeValue.x * num12 >= 0f))
				{
					if ((((double)(num + changeValue.x * num12) != global::System.Math.Truncate(num + changeValue.x * num12)) ? ((double)(num + changeValue.x * num12) - global::System.Math.Truncate(num + changeValue.x * num12)) : (((double)(num + changeValue.x * num12) == 0.0) ? ((double)(num + changeValue.x * num12)) : ((!((double)(num + changeValue.x * num12) < 0.0)) ? 0.0 : -0.0))) == -0.5)
					{
						double num32 = -1.0;
						double num33 = global::System.Math.Truncate(num + changeValue.x * num12);
						num34 = (((((num33 != num33) ? 0L : ((!(num33 < 9.223372036854776E+18)) ? long.MaxValue : ((num33 > -9.223372036854776E+18) ? ((long)num33) : long.MinValue))) & 1L) != 0L) ? (global::System.Math.Truncate(num + changeValue.x * num12) + num32) : global::System.Math.Truncate(num + changeValue.x * num12));
					}
					else
					{
						num34 = global::System.Math.Ceiling((double)(num + changeValue.x * num12) + -0.5);
					}
				}
				else if ((((double)(num + changeValue.x * num12) != global::System.Math.Truncate(num + changeValue.x * num12)) ? ((double)(num + changeValue.x * num12) - global::System.Math.Truncate(num + changeValue.x * num12)) : (((double)(num + changeValue.x * num12) == 0.0) ? ((double)(num + changeValue.x * num12)) : ((!((double)(num + changeValue.x * num12) < 0.0)) ? 0.0 : -0.0))) == 0.5)
				{
					double num32 = 1.0;
					double num35 = global::System.Math.Truncate(num + changeValue.x * num12);
					num34 = (((((num35 != num35) ? 0L : ((!(num35 < 9.223372036854776E+18)) ? long.MaxValue : ((num35 > -9.223372036854776E+18) ? ((long)num35) : long.MinValue))) & 1L) != 0L) ? (global::System.Math.Truncate(num + changeValue.x * num12) + num32) : global::System.Math.Truncate(num + changeValue.x * num12));
				}
				else
				{
					num34 = global::System.Math.Floor((double)(num + changeValue.x * num12) + 0.5);
				}
				double num38;
				if (!(num2 + changeValue.y * num12 >= 0f))
				{
					if ((((double)(num2 + changeValue.y * num12) != global::System.Math.Truncate(num2 + changeValue.y * num12)) ? ((double)(num2 + changeValue.y * num12) - global::System.Math.Truncate(num2 + changeValue.y * num12)) : (((double)(num2 + changeValue.y * num12) == 0.0) ? ((double)(num2 + changeValue.y * num12)) : ((!((double)(num2 + changeValue.y * num12) < 0.0)) ? 0.0 : -0.0))) == -0.5)
					{
						double num36 = -1.0;
						double num37 = global::System.Math.Truncate(num2 + changeValue.y * num12);
						num38 = (((((num37 != num37) ? 0L : ((!(num37 < 9.223372036854776E+18)) ? long.MaxValue : ((num37 > -9.223372036854776E+18) ? ((long)num37) : long.MinValue))) & 1L) != 0L) ? (global::System.Math.Truncate(num2 + changeValue.y * num12) + num36) : global::System.Math.Truncate(num2 + changeValue.y * num12));
					}
					else
					{
						num38 = global::System.Math.Ceiling((double)(num2 + changeValue.y * num12) + -0.5);
					}
				}
				else if ((((double)(num2 + changeValue.y * num12) != global::System.Math.Truncate(num2 + changeValue.y * num12)) ? ((double)(num2 + changeValue.y * num12) - global::System.Math.Truncate(num2 + changeValue.y * num12)) : (((double)(num2 + changeValue.y * num12) == 0.0) ? ((double)(num2 + changeValue.y * num12)) : ((!((double)(num2 + changeValue.y * num12) < 0.0)) ? 0.0 : -0.0))) == 0.5)
				{
					double num36 = 1.0;
					double num39 = global::System.Math.Truncate(num2 + changeValue.y * num12);
					num38 = (((((num39 != num39) ? 0L : ((!(num39 < 9.223372036854776E+18)) ? long.MaxValue : ((num39 > -9.223372036854776E+18) ? ((long)num39) : long.MinValue))) & 1L) != 0L) ? (global::System.Math.Truncate(num2 + changeValue.y * num12) + num36) : global::System.Math.Truncate(num2 + changeValue.y * num12));
				}
				else
				{
					num38 = global::System.Math.Floor((double)(num2 + changeValue.y * num12) + 0.5);
				}
				double num42;
				if (!(num3 + changeValue.z * num12 >= 0f))
				{
					if ((((double)(num3 + changeValue.z * num12) != global::System.Math.Truncate(num3 + changeValue.z * num12)) ? ((double)(num3 + changeValue.z * num12) - global::System.Math.Truncate(num3 + changeValue.z * num12)) : (((double)(num3 + changeValue.z * num12) == 0.0) ? ((double)(num3 + changeValue.z * num12)) : ((!((double)(num3 + changeValue.z * num12) < 0.0)) ? 0.0 : -0.0))) == -0.5)
					{
						double num40 = -1.0;
						double num41 = global::System.Math.Truncate(num3 + changeValue.z * num12);
						num42 = (((((num41 != num41) ? 0L : ((!(num41 < 9.223372036854776E+18)) ? long.MaxValue : ((num41 > -9.223372036854776E+18) ? ((long)num41) : long.MinValue))) & 1L) != 0L) ? (global::System.Math.Truncate(num3 + changeValue.z * num12) + num40) : global::System.Math.Truncate(num3 + changeValue.z * num12));
					}
					else
					{
						num42 = global::System.Math.Ceiling((double)(num3 + changeValue.z * num12) + -0.5);
					}
				}
				else if ((((double)(num3 + changeValue.z * num12) != global::System.Math.Truncate(num3 + changeValue.z * num12)) ? ((double)(num3 + changeValue.z * num12) - global::System.Math.Truncate(num3 + changeValue.z * num12)) : (((double)(num3 + changeValue.z * num12) == 0.0) ? ((double)(num3 + changeValue.z * num12)) : ((!((double)(num3 + changeValue.z * num12) < 0.0)) ? 0.0 : -0.0))) == 0.5)
				{
					double num40 = 1.0;
					double num43 = global::System.Math.Truncate(num3 + changeValue.z * num12);
					num42 = (((((num43 != num43) ? 0L : ((!(num43 < 9.223372036854776E+18)) ? long.MaxValue : ((num43 > -9.223372036854776E+18) ? ((long)num43) : long.MinValue))) & 1L) != 0L) ? (global::System.Math.Truncate(num3 + changeValue.z * num12) + num40) : global::System.Math.Truncate(num3 + changeValue.z * num12));
				}
				else
				{
					num42 = global::System.Math.Floor((double)(num3 + changeValue.z * num12) + 0.5);
				}
				double num46;
				if (!(num4 + changeValue.w * num12 >= 0f))
				{
					if ((((double)(num4 + changeValue.w * num12) != global::System.Math.Truncate(num4 + changeValue.w * num12)) ? ((double)(num4 + changeValue.w * num12) - global::System.Math.Truncate(num4 + changeValue.w * num12)) : (((double)(num4 + changeValue.w * num12) == 0.0) ? ((double)(num4 + changeValue.w * num12)) : ((!((double)(num4 + changeValue.w * num12) < 0.0)) ? 0.0 : -0.0))) == -0.5)
					{
						double num44 = -1.0;
						double num45 = global::System.Math.Truncate(num4 + changeValue.w * num12);
						num46 = (((((num45 != num45) ? 0L : ((!(num45 < 9.223372036854776E+18)) ? long.MaxValue : ((num45 > -9.223372036854776E+18) ? ((long)num45) : long.MinValue))) & 1L) != 0L) ? (global::System.Math.Truncate(num4 + changeValue.w * num12) + num44) : global::System.Math.Truncate(num4 + changeValue.w * num12));
					}
					else
					{
						num46 = global::System.Math.Ceiling((double)(num4 + changeValue.w * num12) + -0.5);
					}
				}
				else if ((((double)(num4 + changeValue.w * num12) != global::System.Math.Truncate(num4 + changeValue.w * num12)) ? ((double)(num4 + changeValue.w * num12) - global::System.Math.Truncate(num4 + changeValue.w * num12)) : (((double)(num4 + changeValue.w * num12) == 0.0) ? ((double)(num4 + changeValue.w * num12)) : ((!((double)(num4 + changeValue.w * num12) < 0.0)) ? 0.0 : -0.0))) == 0.5)
				{
					double num44 = 1.0;
					double num47 = global::System.Math.Truncate(num4 + changeValue.w * num12);
					num46 = (((((num47 != num47) ? 0L : ((!(num47 < 9.223372036854776E+18)) ? long.MaxValue : ((num47 > -9.223372036854776E+18) ? ((long)num47) : long.MinValue))) & 1L) != 0L) ? (global::System.Math.Truncate(num4 + changeValue.w * num12) + num44) : global::System.Math.Truncate(num4 + changeValue.w * num12));
				}
				else
				{
					num46 = global::System.Math.Floor((double)(num4 + changeValue.w * num12) + 0.5);
				}
				x2 = (float)num34;
				y3 = (float)num38;
				z2 = (float)num42;
				w2 = (float)num46;
			}
			IL_2882:
			setter(new global::UnityEngine.Vector4
			{
				x = x2,
				y = y3,
				z = z2,
				w = w2
			});
		}
	}
}
