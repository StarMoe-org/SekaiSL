using System;
using DG.Tweening.Core;
using DG.Tweening.Core.Easing;
using DG.Tweening.Core.Enums;
using DG.Tweening.Plugins.Core;
using DG.Tweening.Plugins.Options;
using UnityEngine;

namespace DG.Tweening.Plugins
{
	public class Vector3Plugin : global::DG.Tweening.Plugins.Core.ABSTweenPlugin<global::UnityEngine.Vector3, global::UnityEngine.Vector3, global::DG.Tweening.Plugins.Options.VectorOptions>
	{
		public override void Reset(global::DG.Tweening.Core.TweenerCore<global::UnityEngine.Vector3, global::UnityEngine.Vector3, global::DG.Tweening.Plugins.Options.VectorOptions> t)
		{
		}

		public override void SetFrom(global::DG.Tweening.Core.TweenerCore<global::UnityEngine.Vector3, global::UnityEngine.Vector3, global::DG.Tweening.Plugins.Options.VectorOptions> t, bool isRelative)
		{
			global::DG.Tweening.Core.DOGetter<global::UnityEngine.Vector3> getter = t.getter;
			float x = t.endValue.x;
			global::UnityEngine.Vector3 endValue = t.endValue;
			float y = t.endValue.y;
			float z = t.endValue.z;
			global::UnityEngine.Vector3 endValue2 = getter();
			global::DG.Tweening.AxisConstraint axisConstraint = t.plugOptions.axisConstraint;
			t.endValue = endValue2;
			t.startValue = ((!isRelative) ? endValue : new global::UnityEngine.Vector3
			{
				x = x + endValue2.x,
				y = y + endValue2.y,
				z = z + endValue2.z
			});
			float num2;
			float num3;
			float num4;
			switch (axisConstraint)
			{
			default:
			{
				float num6 = ((!isRelative) ? x : (x + endValue2.x));
				float num7 = ((!isRelative) ? y : (y + endValue2.y));
				num2 = ((!isRelative) ? z : (z + endValue2.z));
				num3 = num7;
				num4 = num6;
				break;
			}
			case global::DG.Tweening.AxisConstraint.Y:
			{
				float num5 = ((!isRelative) ? y : (y + endValue2.y));
				num2 = endValue2.z;
				num3 = num5;
				num4 = endValue2.x;
				break;
			}
			case global::DG.Tweening.AxisConstraint.Z:
			{
				float y3 = endValue2.y;
				num2 = ((!isRelative) ? z : (z + endValue2.z));
				num3 = y3;
				num4 = endValue2.x;
				break;
			}
			case global::DG.Tweening.AxisConstraint.X:
			{
				float num = ((!isRelative) ? x : (x + endValue2.x));
				float y2 = endValue2.y;
				num2 = endValue2.z;
				num3 = y2;
				num4 = num;
				break;
			}
			}
			if (t.plugOptions.snapping)
			{
				double num10;
				if (!(num4 >= 0f))
				{
					if ((((double)num4 != global::System.Math.Truncate(num4)) ? ((double)num4 - global::System.Math.Truncate(num4)) : (((double)num4 == 0.0) ? ((double)num4) : ((!((double)num4 < 0.0)) ? 0.0 : -0.0))) == -0.5)
					{
						double num8 = -1.0;
						double num9 = global::System.Math.Truncate(num4);
						num10 = (((((num9 != num9) ? 0L : ((!(num9 < 9.223372036854776E+18)) ? long.MaxValue : ((num9 > -9.223372036854776E+18) ? ((long)num9) : long.MinValue))) & 1L) != 0L) ? (global::System.Math.Truncate(num4) + num8) : global::System.Math.Truncate(num4));
					}
					else
					{
						num10 = global::System.Math.Ceiling((double)num4 + -0.5);
					}
				}
				else if ((((double)num4 != global::System.Math.Truncate(num4)) ? ((double)num4 - global::System.Math.Truncate(num4)) : (((double)num4 == 0.0) ? ((double)num4) : ((!((double)num4 < 0.0)) ? 0.0 : -0.0))) == 0.5)
				{
					double num8 = 1.0;
					double num11 = global::System.Math.Truncate(num4);
					num10 = (((((num11 != num11) ? 0L : ((!(num11 < 9.223372036854776E+18)) ? long.MaxValue : ((num11 > -9.223372036854776E+18) ? ((long)num11) : long.MinValue))) & 1L) != 0L) ? (global::System.Math.Truncate(num4) + num8) : global::System.Math.Truncate(num4));
				}
				else
				{
					num10 = global::System.Math.Floor((double)num4 + 0.5);
				}
				double num14;
				if (!(num3 >= 0f))
				{
					if ((((double)num3 != global::System.Math.Truncate(num3)) ? ((double)num3 - global::System.Math.Truncate(num3)) : (((double)num3 == 0.0) ? ((double)num3) : ((!((double)num3 < 0.0)) ? 0.0 : -0.0))) == -0.5)
					{
						double num12 = -1.0;
						double num13 = global::System.Math.Truncate(num3);
						num14 = (((((num13 != num13) ? 0L : ((!(num13 < 9.223372036854776E+18)) ? long.MaxValue : ((num13 > -9.223372036854776E+18) ? ((long)num13) : long.MinValue))) & 1L) != 0L) ? (global::System.Math.Truncate(num3) + num12) : global::System.Math.Truncate(num3));
					}
					else
					{
						num14 = global::System.Math.Ceiling((double)num3 + -0.5);
					}
				}
				else if ((((double)num3 != global::System.Math.Truncate(num3)) ? ((double)num3 - global::System.Math.Truncate(num3)) : (((double)num3 == 0.0) ? ((double)num3) : ((!((double)num3 < 0.0)) ? 0.0 : -0.0))) == 0.5)
				{
					double num12 = 1.0;
					double num15 = global::System.Math.Truncate(num3);
					num14 = (((((num15 != num15) ? 0L : ((!(num15 < 9.223372036854776E+18)) ? long.MaxValue : ((num15 > -9.223372036854776E+18) ? ((long)num15) : long.MinValue))) & 1L) != 0L) ? (global::System.Math.Truncate(num3) + num12) : global::System.Math.Truncate(num3));
				}
				else
				{
					num14 = global::System.Math.Floor((double)num3 + 0.5);
				}
				double num18;
				if (!(num2 >= 0f))
				{
					if ((((double)num2 != global::System.Math.Truncate(num2)) ? ((double)num2 - global::System.Math.Truncate(num2)) : (((double)num2 == 0.0) ? ((double)num2) : ((!((double)num2 < 0.0)) ? 0.0 : -0.0))) == -0.5)
					{
						double num16 = -1.0;
						double num17 = global::System.Math.Truncate(num2);
						num18 = (((((num17 != num17) ? 0L : ((!(num17 < 9.223372036854776E+18)) ? long.MaxValue : ((num17 > -9.223372036854776E+18) ? ((long)num17) : long.MinValue))) & 1L) != 0L) ? (global::System.Math.Truncate(num2) + num16) : global::System.Math.Truncate(num2));
					}
					else
					{
						num18 = global::System.Math.Ceiling((double)num2 + -0.5);
					}
				}
				else if ((((double)num2 != global::System.Math.Truncate(num2)) ? ((double)num2 - global::System.Math.Truncate(num2)) : (((double)num2 == 0.0) ? ((double)num2) : ((!((double)num2 < 0.0)) ? 0.0 : -0.0))) == 0.5)
				{
					double num16 = 1.0;
					double num19 = global::System.Math.Truncate(num2);
					num18 = (((((num19 != num19) ? 0L : ((!(num19 < 9.223372036854776E+18)) ? long.MaxValue : ((num19 > -9.223372036854776E+18) ? ((long)num19) : long.MinValue))) & 1L) != 0L) ? (global::System.Math.Truncate(num2) + num16) : global::System.Math.Truncate(num2));
				}
				else
				{
					num18 = global::System.Math.Floor((double)num2 + 0.5);
				}
				num4 = (float)num10;
				num3 = (float)num14;
				num2 = (float)num18;
			}
			t.setter(new global::UnityEngine.Vector3
			{
				x = num4,
				y = num3,
				z = num2
			});
		}

		public override global::UnityEngine.Vector3 ConvertToStartValue(global::DG.Tweening.Core.TweenerCore<global::UnityEngine.Vector3, global::UnityEngine.Vector3, global::DG.Tweening.Plugins.Options.VectorOptions> t, global::UnityEngine.Vector3 value)
		{
			return value;
		}

		public override void SetRelativeEndValue(global::DG.Tweening.Core.TweenerCore<global::UnityEngine.Vector3, global::UnityEngine.Vector3, global::DG.Tweening.Plugins.Options.VectorOptions> t)
		{
			float x = t.endValue.x;
			float y = t.endValue.y;
			float z = t.endValue.z;
			float x2 = t.startValue.x;
			float y2 = t.startValue.y;
			float z2 = t.startValue.z;
			t.endValue = new global::UnityEngine.Vector3
			{
				x = x + x2,
				y = y + y2,
				z = z + z2
			};
		}

		public override void SetChangeValue(global::DG.Tweening.Core.TweenerCore<global::UnityEngine.Vector3, global::UnityEngine.Vector3, global::DG.Tweening.Plugins.Options.VectorOptions> t)
		{
			float x;
			float y;
			float z3;
			switch (t.plugOptions.axisConstraint)
			{
			case global::DG.Tweening.AxisConstraint.X:
				x = t.endValue.x - t.startValue.x;
				y = 0f;
				z3 = 0f;
				break;
			default:
			{
				float x2 = t.endValue.x;
				float y4 = t.endValue.y;
				float z4 = t.endValue.z;
				float x3 = t.startValue.x;
				float y5 = t.startValue.y;
				float z5 = t.startValue.z;
				x = x2 - x3;
				y = y4 - y5;
				z3 = z4 - z5;
				break;
			}
			case global::DG.Tweening.AxisConstraint.Y:
			{
				float y2 = t.endValue.y;
				float y3 = t.startValue.y;
				x = 0f;
				y = y2 - y3;
				z3 = 0f;
				break;
			}
			case global::DG.Tweening.AxisConstraint.Z:
			{
				float z = t.endValue.z;
				float z2 = t.startValue.z;
				x = 0f;
				y = 0f;
				z3 = z - z2;
				break;
			}
			}
			t.changeValue = new global::UnityEngine.Vector3
			{
				x = x,
				y = y,
				z = z3
			};
		}

		public override float GetSpeedBasedDuration(global::DG.Tweening.Plugins.Options.VectorOptions options, float unitsXSecond, global::UnityEngine.Vector3 changeValue)
		{
			return (float)global::System.Math.Sqrt(changeValue.z * changeValue.z + (changeValue.x * changeValue.x + changeValue.y * changeValue.y)) / unitsXSecond;
		}

		public override void EvaluateAndApply(global::DG.Tweening.Plugins.Options.VectorOptions options, global::DG.Tweening.Tween t, bool isRelative, global::DG.Tweening.Core.DOGetter<global::UnityEngine.Vector3> getter, global::DG.Tweening.Core.DOSetter<global::UnityEngine.Vector3> setter, float elapsed, global::UnityEngine.Vector3 startValue, global::UnityEngine.Vector3 changeValue, float duration, bool usingInversePosition, global::DG.Tweening.Core.Enums.UpdateNotice updateNotice)
		{
			global::DG.Tweening.LoopType loopType = t.loopType;
			float num;
			float num2;
			float num3;
			if (loopType != global::DG.Tweening.LoopType.Incremental)
			{
				float x = startValue.x;
				float y = startValue.y;
				num = startValue.z;
				num2 = y;
				num3 = x;
			}
			else
			{
				bool isComplete = t.isComplete;
				int completedLoops = t.completedLoops;
				float num4 = startValue.x + changeValue.x * (float)(completedLoops - (isComplete ? 1 : 0));
				float num5 = startValue.y + changeValue.y * (float)(completedLoops - (isComplete ? 1 : 0));
				num = startValue.z + changeValue.z * (float)(completedLoops - (isComplete ? 1 : 0));
				num2 = num5;
				num3 = num4;
			}
			if (t.isSequenced)
			{
				global::DG.Tweening.Sequence sequenceParent = t.sequenceParent;
				if (sequenceParent.loopType == global::DG.Tweening.LoopType.Incremental)
				{
					int num6 = ((loopType != global::DG.Tweening.LoopType.Incremental) ? 1 : t.loops);
					bool isComplete2 = sequenceParent.isComplete;
					int completedLoops2 = sequenceParent.completedLoops;
					float num7 = num3 + changeValue.x * (float)num6 * (float)(completedLoops2 - (isComplete2 ? 1 : 0));
					float num8 = num2 + changeValue.y * (float)num6 * (float)(completedLoops2 - (isComplete2 ? 1 : 0));
					num += changeValue.z * (float)num6 * (float)(completedLoops2 - (isComplete2 ? 1 : 0));
					num2 = num8;
					num3 = num7;
				}
			}
			float num9 = global::DG.Tweening.Core.Easing.EaseManager.Evaluate(t.easeType, t.customEase, elapsed, duration, t.easeOvershootOrAmplitude, t.easePeriod);
			if (options.axisConstraint != global::DG.Tweening.AxisConstraint.Z)
			{
				float z;
				float y2;
				float x3;
				if (options.axisConstraint != global::DG.Tweening.AxisConstraint.Y)
				{
					if (options.axisConstraint == global::DG.Tweening.AxisConstraint.X)
					{
						global::UnityEngine.Vector3 vector = getter();
						float x2;
						if ((ulong)(byte)((options.snapping ? 1 : 0) & 1) << 32 == 0L)
						{
							x2 = num3 + changeValue.x * num9;
						}
						else
						{
							double num12;
							if (!(num3 + changeValue.x * num9 >= 0f))
							{
								if ((((double)(num3 + changeValue.x * num9) != global::System.Math.Truncate(num3 + changeValue.x * num9)) ? ((double)(num3 + changeValue.x * num9) - global::System.Math.Truncate(num3 + changeValue.x * num9)) : (((double)(num3 + changeValue.x * num9) == 0.0) ? ((double)(num3 + changeValue.x * num9)) : ((!((double)(num3 + changeValue.x * num9) < 0.0)) ? 0.0 : -0.0))) == -0.5)
								{
									double num10 = -1.0;
									double num11 = global::System.Math.Truncate(num3 + changeValue.x * num9);
									num12 = (((((num11 != num11) ? 0L : ((!(num11 < 9.223372036854776E+18)) ? long.MaxValue : ((num11 > -9.223372036854776E+18) ? ((long)num11) : long.MinValue))) & 1L) != 0L) ? (global::System.Math.Truncate(num3 + changeValue.x * num9) + num10) : global::System.Math.Truncate(num3 + changeValue.x * num9));
								}
								else
								{
									num12 = global::System.Math.Ceiling((double)(num3 + changeValue.x * num9) + -0.5);
								}
							}
							else if ((((double)(num3 + changeValue.x * num9) != global::System.Math.Truncate(num3 + changeValue.x * num9)) ? ((double)(num3 + changeValue.x * num9) - global::System.Math.Truncate(num3 + changeValue.x * num9)) : (((double)(num3 + changeValue.x * num9) == 0.0) ? ((double)(num3 + changeValue.x * num9)) : ((!((double)(num3 + changeValue.x * num9) < 0.0)) ? 0.0 : -0.0))) == 0.5)
							{
								double num10 = 1.0;
								double num13 = global::System.Math.Truncate(num3 + changeValue.x * num9);
								num12 = (((((num13 != num13) ? 0L : ((!(num13 < 9.223372036854776E+18)) ? long.MaxValue : ((num13 > -9.223372036854776E+18) ? ((long)num13) : long.MinValue))) & 1L) != 0L) ? (global::System.Math.Truncate(num3 + changeValue.x * num9) + num10) : global::System.Math.Truncate(num3 + changeValue.x * num9));
							}
							else
							{
								num12 = global::System.Math.Floor((double)(num3 + changeValue.x * num9) + 0.5);
							}
							x2 = (float)num12;
						}
						setter(new global::UnityEngine.Vector3
						{
							x = x2,
							y = vector.y,
							z = vector.z
						});
						return;
					}
					if ((ulong)(byte)((options.snapping ? 1 : 0) & 1) << 32 == 0L)
					{
						float num14 = num3 + changeValue.x * num9;
						float num15 = num2 + changeValue.y * num9;
						z = num + changeValue.z * num9;
						y2 = num15;
						x3 = num14;
					}
					else
					{
						double num18;
						if (!(num3 + changeValue.x * num9 >= 0f))
						{
							if ((((double)(num3 + changeValue.x * num9) != global::System.Math.Truncate(num3 + changeValue.x * num9)) ? ((double)(num3 + changeValue.x * num9) - global::System.Math.Truncate(num3 + changeValue.x * num9)) : (((double)(num3 + changeValue.x * num9) == 0.0) ? ((double)(num3 + changeValue.x * num9)) : ((!((double)(num3 + changeValue.x * num9) < 0.0)) ? 0.0 : -0.0))) == -0.5)
							{
								double num16 = -1.0;
								double num17 = global::System.Math.Truncate(num3 + changeValue.x * num9);
								num18 = (((((num17 != num17) ? 0L : ((!(num17 < 9.223372036854776E+18)) ? long.MaxValue : ((num17 > -9.223372036854776E+18) ? ((long)num17) : long.MinValue))) & 1L) != 0L) ? (global::System.Math.Truncate(num3 + changeValue.x * num9) + num16) : global::System.Math.Truncate(num3 + changeValue.x * num9));
							}
							else
							{
								num18 = global::System.Math.Ceiling((double)(num3 + changeValue.x * num9) + -0.5);
							}
						}
						else if ((((double)(num3 + changeValue.x * num9) != global::System.Math.Truncate(num3 + changeValue.x * num9)) ? ((double)(num3 + changeValue.x * num9) - global::System.Math.Truncate(num3 + changeValue.x * num9)) : (((double)(num3 + changeValue.x * num9) == 0.0) ? ((double)(num3 + changeValue.x * num9)) : ((!((double)(num3 + changeValue.x * num9) < 0.0)) ? 0.0 : -0.0))) == 0.5)
						{
							double num16 = 1.0;
							double num19 = global::System.Math.Truncate(num3 + changeValue.x * num9);
							num18 = (((((num19 != num19) ? 0L : ((!(num19 < 9.223372036854776E+18)) ? long.MaxValue : ((num19 > -9.223372036854776E+18) ? ((long)num19) : long.MinValue))) & 1L) != 0L) ? (global::System.Math.Truncate(num3 + changeValue.x * num9) + num16) : global::System.Math.Truncate(num3 + changeValue.x * num9));
						}
						else
						{
							num18 = global::System.Math.Floor((double)(num3 + changeValue.x * num9) + 0.5);
						}
						double num22;
						if (!(num2 + changeValue.y * num9 >= 0f))
						{
							if ((((double)(num2 + changeValue.y * num9) != global::System.Math.Truncate(num2 + changeValue.y * num9)) ? ((double)(num2 + changeValue.y * num9) - global::System.Math.Truncate(num2 + changeValue.y * num9)) : (((double)(num2 + changeValue.y * num9) == 0.0) ? ((double)(num2 + changeValue.y * num9)) : ((!((double)(num2 + changeValue.y * num9) < 0.0)) ? 0.0 : -0.0))) == -0.5)
							{
								double num20 = -1.0;
								double num21 = global::System.Math.Truncate(num2 + changeValue.y * num9);
								num22 = (((((num21 != num21) ? 0L : ((!(num21 < 9.223372036854776E+18)) ? long.MaxValue : ((num21 > -9.223372036854776E+18) ? ((long)num21) : long.MinValue))) & 1L) != 0L) ? (global::System.Math.Truncate(num2 + changeValue.y * num9) + num20) : global::System.Math.Truncate(num2 + changeValue.y * num9));
							}
							else
							{
								num22 = global::System.Math.Ceiling((double)(num2 + changeValue.y * num9) + -0.5);
							}
						}
						else if ((((double)(num2 + changeValue.y * num9) != global::System.Math.Truncate(num2 + changeValue.y * num9)) ? ((double)(num2 + changeValue.y * num9) - global::System.Math.Truncate(num2 + changeValue.y * num9)) : (((double)(num2 + changeValue.y * num9) == 0.0) ? ((double)(num2 + changeValue.y * num9)) : ((!((double)(num2 + changeValue.y * num9) < 0.0)) ? 0.0 : -0.0))) == 0.5)
						{
							double num20 = 1.0;
							double num23 = global::System.Math.Truncate(num2 + changeValue.y * num9);
							num22 = (((((num23 != num23) ? 0L : ((!(num23 < 9.223372036854776E+18)) ? long.MaxValue : ((num23 > -9.223372036854776E+18) ? ((long)num23) : long.MinValue))) & 1L) != 0L) ? (global::System.Math.Truncate(num2 + changeValue.y * num9) + num20) : global::System.Math.Truncate(num2 + changeValue.y * num9));
						}
						else
						{
							num22 = global::System.Math.Floor((double)(num2 + changeValue.y * num9) + 0.5);
						}
						double num26;
						if (!(num + changeValue.z * num9 >= 0f))
						{
							if ((((double)(num + changeValue.z * num9) != global::System.Math.Truncate(num + changeValue.z * num9)) ? ((double)(num + changeValue.z * num9) - global::System.Math.Truncate(num + changeValue.z * num9)) : (((double)(num + changeValue.z * num9) == 0.0) ? ((double)(num + changeValue.z * num9)) : ((!((double)(num + changeValue.z * num9) < 0.0)) ? 0.0 : -0.0))) == -0.5)
							{
								double num24 = -1.0;
								double num25 = global::System.Math.Truncate(num + changeValue.z * num9);
								num26 = (((((num25 != num25) ? 0L : ((!(num25 < 9.223372036854776E+18)) ? long.MaxValue : ((num25 > -9.223372036854776E+18) ? ((long)num25) : long.MinValue))) & 1L) != 0L) ? (global::System.Math.Truncate(num + changeValue.z * num9) + num24) : global::System.Math.Truncate(num + changeValue.z * num9));
							}
							else
							{
								num26 = global::System.Math.Ceiling((double)(num + changeValue.z * num9) + -0.5);
							}
						}
						else if ((((double)(num + changeValue.z * num9) != global::System.Math.Truncate(num + changeValue.z * num9)) ? ((double)(num + changeValue.z * num9) - global::System.Math.Truncate(num + changeValue.z * num9)) : (((double)(num + changeValue.z * num9) == 0.0) ? ((double)(num + changeValue.z * num9)) : ((!((double)(num + changeValue.z * num9) < 0.0)) ? 0.0 : -0.0))) == 0.5)
						{
							double num24 = 1.0;
							double num27 = global::System.Math.Truncate(num + changeValue.z * num9);
							num26 = (((((num27 != num27) ? 0L : ((!(num27 < 9.223372036854776E+18)) ? long.MaxValue : ((num27 > -9.223372036854776E+18) ? ((long)num27) : long.MinValue))) & 1L) != 0L) ? (global::System.Math.Truncate(num + changeValue.z * num9) + num24) : global::System.Math.Truncate(num + changeValue.z * num9));
						}
						else
						{
							num26 = global::System.Math.Floor((double)(num + changeValue.z * num9) + 0.5);
						}
						x3 = (float)num18;
						y2 = (float)num22;
						z = (float)num26;
					}
				}
				else
				{
					global::UnityEngine.Vector3 vector2 = getter();
					if ((ulong)(byte)((options.snapping ? 1 : 0) & 1) << 32 == 0L)
					{
						y2 = num2 + changeValue.y * num9;
					}
					else
					{
						double num30;
						if (!(num2 + changeValue.y * num9 >= 0f))
						{
							if ((((double)(num2 + changeValue.y * num9) != global::System.Math.Truncate(num2 + changeValue.y * num9)) ? ((double)(num2 + changeValue.y * num9) - global::System.Math.Truncate(num2 + changeValue.y * num9)) : (((double)(num2 + changeValue.y * num9) == 0.0) ? ((double)(num2 + changeValue.y * num9)) : ((!((double)(num2 + changeValue.y * num9) < 0.0)) ? 0.0 : -0.0))) == -0.5)
							{
								double num28 = -1.0;
								double num29 = global::System.Math.Truncate(num2 + changeValue.y * num9);
								num30 = (((((num29 != num29) ? 0L : ((!(num29 < 9.223372036854776E+18)) ? long.MaxValue : ((num29 > -9.223372036854776E+18) ? ((long)num29) : long.MinValue))) & 1L) != 0L) ? (global::System.Math.Truncate(num2 + changeValue.y * num9) + num28) : global::System.Math.Truncate(num2 + changeValue.y * num9));
							}
							else
							{
								num30 = global::System.Math.Ceiling((double)(num2 + changeValue.y * num9) + -0.5);
							}
						}
						else if ((((double)(num2 + changeValue.y * num9) != global::System.Math.Truncate(num2 + changeValue.y * num9)) ? ((double)(num2 + changeValue.y * num9) - global::System.Math.Truncate(num2 + changeValue.y * num9)) : (((double)(num2 + changeValue.y * num9) == 0.0) ? ((double)(num2 + changeValue.y * num9)) : ((!((double)(num2 + changeValue.y * num9) < 0.0)) ? 0.0 : -0.0))) == 0.5)
						{
							double num28 = 1.0;
							double num31 = global::System.Math.Truncate(num2 + changeValue.y * num9);
							num30 = (((((num31 != num31) ? 0L : ((!(num31 < 9.223372036854776E+18)) ? long.MaxValue : ((num31 > -9.223372036854776E+18) ? ((long)num31) : long.MinValue))) & 1L) != 0L) ? (global::System.Math.Truncate(num2 + changeValue.y * num9) + num28) : global::System.Math.Truncate(num2 + changeValue.y * num9));
						}
						else
						{
							num30 = global::System.Math.Floor((double)(num2 + changeValue.y * num9) + 0.5);
						}
						y2 = (float)num30;
					}
					float x4 = vector2.x;
					z = vector2.z;
					x3 = x4;
				}
				setter(new global::UnityEngine.Vector3
				{
					x = x3,
					y = y2,
					z = z
				});
				return;
			}
			global::UnityEngine.Vector3 vector3 = getter();
			float z2;
			if ((ulong)(byte)((options.snapping ? 1 : 0) & 1) << 32 == 0L)
			{
				z2 = num + changeValue.z * num9;
			}
			else
			{
				double num34;
				if (!(num + changeValue.z * num9 >= 0f))
				{
					if ((((double)(num + changeValue.z * num9) != global::System.Math.Truncate(num + changeValue.z * num9)) ? ((double)(num + changeValue.z * num9) - global::System.Math.Truncate(num + changeValue.z * num9)) : (((double)(num + changeValue.z * num9) == 0.0) ? ((double)(num + changeValue.z * num9)) : ((!((double)(num + changeValue.z * num9) < 0.0)) ? 0.0 : -0.0))) == -0.5)
					{
						double num32 = -1.0;
						double num33 = global::System.Math.Truncate(num + changeValue.z * num9);
						num34 = (((((num33 != num33) ? 0L : ((!(num33 < 9.223372036854776E+18)) ? long.MaxValue : ((num33 > -9.223372036854776E+18) ? ((long)num33) : long.MinValue))) & 1L) != 0L) ? (global::System.Math.Truncate(num + changeValue.z * num9) + num32) : global::System.Math.Truncate(num + changeValue.z * num9));
					}
					else
					{
						num34 = global::System.Math.Ceiling((double)(num + changeValue.z * num9) + -0.5);
					}
				}
				else if ((((double)(num + changeValue.z * num9) != global::System.Math.Truncate(num + changeValue.z * num9)) ? ((double)(num + changeValue.z * num9) - global::System.Math.Truncate(num + changeValue.z * num9)) : (((double)(num + changeValue.z * num9) == 0.0) ? ((double)(num + changeValue.z * num9)) : ((!((double)(num + changeValue.z * num9) < 0.0)) ? 0.0 : -0.0))) == 0.5)
				{
					double num32 = 1.0;
					double num35 = global::System.Math.Truncate(num + changeValue.z * num9);
					num34 = (((((num35 != num35) ? 0L : ((!(num35 < 9.223372036854776E+18)) ? long.MaxValue : ((num35 > -9.223372036854776E+18) ? ((long)num35) : long.MinValue))) & 1L) != 0L) ? (global::System.Math.Truncate(num + changeValue.z * num9) + num32) : global::System.Math.Truncate(num + changeValue.z * num9));
				}
				else
				{
					num34 = global::System.Math.Floor((double)(num + changeValue.z * num9) + 0.5);
				}
				z2 = (float)num34;
			}
			setter(new global::UnityEngine.Vector3
			{
				x = vector3.x,
				y = vector3.y,
				z = z2
			});
		}
	}
}
