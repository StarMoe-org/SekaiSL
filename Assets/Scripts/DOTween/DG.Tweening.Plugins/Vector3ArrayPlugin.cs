using System;
using DG.Tweening.Core;
using DG.Tweening.Core.Easing;
using DG.Tweening.Core.Enums;
using DG.Tweening.Plugins.Core;
using DG.Tweening.Plugins.Options;
using UnityEngine;

namespace DG.Tweening.Plugins
{
	public class Vector3ArrayPlugin : global::DG.Tweening.Plugins.Core.ABSTweenPlugin<global::UnityEngine.Vector3, global::UnityEngine.Vector3[], global::DG.Tweening.Plugins.Options.Vector3ArrayOptions>
	{
		public override void Reset(global::DG.Tweening.Core.TweenerCore<global::UnityEngine.Vector3, global::UnityEngine.Vector3[], global::DG.Tweening.Plugins.Options.Vector3ArrayOptions> t)
		{
			t.changeValue = null;
			t.endValue = null;
			t.startValue = null;
		}

		public override void SetFrom(global::DG.Tweening.Core.TweenerCore<global::UnityEngine.Vector3, global::UnityEngine.Vector3[], global::DG.Tweening.Plugins.Options.Vector3ArrayOptions> t, bool isRelative)
		{
		}

		public override global::UnityEngine.Vector3[] ConvertToStartValue(global::DG.Tweening.Core.TweenerCore<global::UnityEngine.Vector3, global::UnityEngine.Vector3[], global::DG.Tweening.Plugins.Options.Vector3ArrayOptions> t, global::UnityEngine.Vector3 value)
		{
			int num = t.endValue.Length;
			global::UnityEngine.Vector3[] array = new global::UnityEngine.Vector3[num];
			if (num >= 1)
			{
				long num2 = 0L;
				int num3 = 0;
				while (true)
				{
					if (num2 != 0L)
					{
						global::UnityEngine.Vector3[] endValue = t.endValue;
						if ((uint)(num3 + -1) >= (uint)endValue.Length)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						if ((uint)num2 >= (uint)array.Length)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						array[(nint)num2] = endValue[(nint)(num2 + -1L)];
					}
					else
					{
						array[0] = value;
					}
					if ((uint)num == num2 + 1L)
					{
						break;
					}
					num2++;
					num3++;
				}
				return array;
			}
			return array;
		}

		public override void SetRelativeEndValue(global::DG.Tweening.Core.TweenerCore<global::UnityEngine.Vector3, global::UnityEngine.Vector3[], global::DG.Tweening.Plugins.Options.Vector3ArrayOptions> t)
		{
			int num = t.endValue.Length;
			if (num < 1)
			{
				return;
			}
			long num2 = 0L;
			int num3 = 0;
			while (true)
			{
				if (num2 * 12L != 0L)
				{
					global::UnityEngine.Vector3[] endValue = t.endValue;
					if ((uint)(num3 + -1) >= (uint)endValue.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					global::UnityEngine.Vector3[] startValue = t.startValue;
					if ((uint)num2 >= (uint)startValue.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					startValue[(nint)num2] = endValue[(nint)(num2 + -1L)];
				}
				global::UnityEngine.Vector3[] startValue2 = t.startValue;
				if ((uint)num2 >= (uint)startValue2.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				global::UnityEngine.Vector3[] endValue2 = t.endValue;
				if ((uint)num2 >= (uint)endValue2.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				float x = startValue2[(nint)num2].x;
				float y = startValue2[(nint)num2].y;
				float z = startValue2[(nint)num2].z;
				float x2 = endValue2[(nint)num2].x;
				float y2 = endValue2[(nint)num2].y;
				float z2 = endValue2[(nint)num2].z;
				endValue2[(nint)num2] = new global::UnityEngine.Vector3
				{
					x = x + x2,
					y = y + y2,
					z = z + z2
				};
				if ((long)(uint)num * 12L == num2 * 12L + 12L)
				{
					break;
				}
				num2++;
				num3++;
			}
		}

		public override void SetChangeValue(global::DG.Tweening.Core.TweenerCore<global::UnityEngine.Vector3, global::UnityEngine.Vector3[], global::DG.Tweening.Plugins.Options.Vector3ArrayOptions> t)
		{
			int num = t.endValue.Length;
			t.changeValue = new global::UnityEngine.Vector3[num];
			if (num < 1)
			{
				return;
			}
			long num2 = 0L;
			while (true)
			{
				global::UnityEngine.Vector3[] endValue = t.endValue;
				if ((uint)num2 >= (uint)endValue.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				global::UnityEngine.Vector3[] startValue = t.startValue;
				if ((uint)num2 >= (uint)startValue.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				global::UnityEngine.Vector3[] changeValue = t.changeValue;
				if ((uint)num2 >= (uint)changeValue.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				float x = endValue[(nint)num2].x;
				float y = endValue[(nint)num2].y;
				float z = endValue[(nint)num2].z;
				float x2 = startValue[(nint)num2].x;
				float y2 = startValue[(nint)num2].y;
				float z2 = startValue[(nint)num2].z;
				changeValue[(nint)num2] = new global::UnityEngine.Vector3
				{
					x = x - x2,
					y = y - y2,
					z = z - z2
				};
				if ((uint)num == num2 + 1L)
				{
					break;
				}
				num2++;
			}
		}

		public override float GetSpeedBasedDuration(global::DG.Tweening.Plugins.Options.Vector3ArrayOptions options, float unitsXSecond, global::UnityEngine.Vector3[] changeValue)
		{
			int num = changeValue.Length;
			if (num >= 1)
			{
				if ((long)(uint)num == 0L)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				long num2 = 0L;
				float num3 = 0f;
				while (true)
				{
					float x = changeValue[(nint)num2].x;
					float y = changeValue[(nint)num2].y;
					float z = changeValue[(nint)num2].z;
					float num4 = options.durations[(nint)num2];
					options.durations[(nint)num2] = (float)global::System.Math.Sqrt(x * x + y * y + z * z) / num4;
					if ((uint)num + -1L == num2)
					{
						return num3 + (float)global::System.Math.Sqrt(x * x + y * y + z * z) / num4;
					}
					if ((uint)(num2 + 1L) >= (uint)changeValue.Length)
					{
						break;
					}
					long num5 = num2 + 1L;
					num3 += (float)global::System.Math.Sqrt(x * x + y * y + z * z) / num4;
					num2 = num5;
				}
				throw new global::System.IndexOutOfRangeException();
			}
			return 0f;
		}

		public override void EvaluateAndApply(global::DG.Tweening.Plugins.Options.Vector3ArrayOptions options, global::DG.Tweening.Tween t, bool isRelative, global::DG.Tweening.Core.DOGetter<global::UnityEngine.Vector3> getter, global::DG.Tweening.Core.DOSetter<global::UnityEngine.Vector3> setter, float elapsed, global::UnityEngine.Vector3[] startValue, global::UnityEngine.Vector3[] changeValue, float duration, bool usingInversePosition, global::DG.Tweening.Core.Enums.UpdateNotice updateNotice)
		{
			global::DG.Tweening.LoopType loopType = t.loopType;
			float num = global::UnityEngine.Vector3.zero.x;
			float num2 = global::UnityEngine.Vector3.zero.y;
			float num3 = global::UnityEngine.Vector3.zero.z;
			if (loopType == global::DG.Tweening.LoopType.Incremental)
			{
				bool isComplete = t.isComplete;
				int completedLoops = t.completedLoops;
				if (completedLoops - (isComplete ? 1 : 0) >= 1)
				{
					int num4 = startValue.Length;
					if (num4 == 0)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					if ((uint)(num4 + -1) >= (uint)changeValue.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					float x = startValue[num4 + -1].x;
					float y = startValue[num4 + -1].y;
					float x2 = changeValue[num4 + -1].x;
					float y2 = changeValue[num4 + -1].y;
					float z = startValue[num4 + -1].z;
					float z2 = changeValue[num4 + -1].z;
					float x3 = startValue[0].x;
					float y3 = startValue[0].y;
					float z3 = startValue[0].z;
					num = (x + x2 - x3) * (float)(completedLoops - (isComplete ? 1 : 0));
					num2 = (y + y2 - y3) * (float)(completedLoops - (isComplete ? 1 : 0));
					num3 = (z + z2 - z3) * (float)(completedLoops - (isComplete ? 1 : 0));
				}
			}
			if (t.isSequenced)
			{
				global::DG.Tweening.Sequence sequenceParent = t.sequenceParent;
				if (sequenceParent.loopType == global::DG.Tweening.LoopType.Incremental)
				{
					int num5 = ((loopType != global::DG.Tweening.LoopType.Incremental) ? 1 : t.loops);
					bool isComplete2 = sequenceParent.isComplete;
					int completedLoops2 = sequenceParent.completedLoops;
					if ((completedLoops2 - (isComplete2 ? 1 : 0)) * num5 >= 1)
					{
						int num6 = startValue.Length;
						if (num6 == 0)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						if ((uint)(num6 + -1) >= (uint)changeValue.Length)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						float x4 = startValue[num6 + -1].x;
						float y4 = startValue[num6 + -1].y;
						float x5 = changeValue[num6 + -1].x;
						float y5 = changeValue[num6 + -1].y;
						float z4 = startValue[num6 + -1].z;
						float z5 = changeValue[num6 + -1].z;
						float x6 = startValue[0].x;
						float y6 = startValue[0].y;
						float z6 = startValue[0].z;
						num += (x4 + x5 - x6) * (float)((completedLoops2 - (isComplete2 ? 1 : 0)) * num5);
						num2 += (y4 + y5 - y6) * (float)((completedLoops2 - (isComplete2 ? 1 : 0)) * num5);
						num3 += (z4 + z5 - z6) * (float)((completedLoops2 - (isComplete2 ? 1 : 0)) * num5);
					}
				}
			}
			int num7 = options.durations.Length;
			int num11;
			float num12;
			float time;
			long num13;
			if (num7 >= 1)
			{
				long num8 = 0L;
				float num9 = 0f;
				float num10 = 0f;
				num11 = 0;
				while (true)
				{
					num12 = options.durations[(nint)num8];
					if (num9 + num12 < elapsed)
					{
						if ((uint)num7 != num8 + 1L)
						{
							num8++;
							num9 += num12;
							num10 += num12;
							num11++;
							continue;
						}
						time = num10 + num12;
						num11 = 0;
						num13 = 0L;
						break;
					}
					time = elapsed - num10;
					num13 = (uint)num11;
					break;
				}
			}
			else
			{
				time = 0f;
				num12 = 0f;
				num11 = 0;
				num13 = 0L;
			}
			float num14 = global::DG.Tweening.Core.Easing.EaseManager.Evaluate(t.easeType, t.customEase, time, num12, t.easeOvershootOrAmplitude, t.easePeriod);
			if (options.axisConstraint != global::DG.Tweening.AxisConstraint.Z)
			{
				if (options.axisConstraint != global::DG.Tweening.AxisConstraint.Y)
				{
					if (options.axisConstraint == global::DG.Tweening.AxisConstraint.X)
					{
						global::UnityEngine.Vector3 vector = getter();
						if ((uint)num11 >= (uint)startValue.Length)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						if ((uint)num11 >= (uint)changeValue.Length)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						float x7 = startValue[(nint)num13].x;
						float x8 = changeValue[(nint)num13].x;
						float x9;
						if ((ulong)(byte)((options.snapping ? 1 : 0) & 1) << 32 == 0L)
						{
							x9 = num + x7 + num14 * x8;
						}
						else
						{
							double num17;
							if (!(num + x7 + num14 * x8 >= 0f))
							{
								if ((((double)(num + x7 + num14 * x8) != global::System.Math.Truncate(num + x7 + num14 * x8)) ? ((double)(num + x7 + num14 * x8) - global::System.Math.Truncate(num + x7 + num14 * x8)) : (((double)(num + x7 + num14 * x8) == 0.0) ? ((double)(num + x7 + num14 * x8)) : ((!((double)(num + x7 + num14 * x8) < 0.0)) ? 0.0 : -0.0))) == -0.5)
								{
									double num15 = -1.0;
									double num16 = global::System.Math.Truncate(num + x7 + num14 * x8);
									num17 = (((((num16 != num16) ? 0L : ((!(num16 < 9.223372036854776E+18)) ? long.MaxValue : ((num16 > -9.223372036854776E+18) ? ((long)num16) : long.MinValue))) & 1L) != 0L) ? (global::System.Math.Truncate(num + x7 + num14 * x8) + num15) : global::System.Math.Truncate(num + x7 + num14 * x8));
								}
								else
								{
									num17 = global::System.Math.Ceiling((double)(num + x7 + num14 * x8) + -0.5);
								}
							}
							else if ((((double)(num + x7 + num14 * x8) != global::System.Math.Truncate(num + x7 + num14 * x8)) ? ((double)(num + x7 + num14 * x8) - global::System.Math.Truncate(num + x7 + num14 * x8)) : (((double)(num + x7 + num14 * x8) == 0.0) ? ((double)(num + x7 + num14 * x8)) : ((!((double)(num + x7 + num14 * x8) < 0.0)) ? 0.0 : -0.0))) == 0.5)
							{
								double num15 = 1.0;
								double num18 = global::System.Math.Truncate(num + x7 + num14 * x8);
								num17 = (((((num18 != num18) ? 0L : ((!(num18 < 9.223372036854776E+18)) ? long.MaxValue : ((num18 > -9.223372036854776E+18) ? ((long)num18) : long.MinValue))) & 1L) != 0L) ? (global::System.Math.Truncate(num + x7 + num14 * x8) + num15) : global::System.Math.Truncate(num + x7 + num14 * x8));
							}
							else
							{
								num17 = global::System.Math.Floor((double)(num + x7 + num14 * x8) + 0.5);
							}
							x9 = (float)num17;
						}
						setter(new global::UnityEngine.Vector3
						{
							x = x9,
							y = vector.y,
							z = vector.z
						});
						return;
					}
					if ((uint)num11 >= (uint)startValue.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					if ((uint)num11 >= (uint)changeValue.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					float x10 = startValue[(nint)num13].x;
					float z7 = startValue[(nint)num13].z;
					float x11 = changeValue[(nint)num13].x;
					float y7 = changeValue[(nint)num13].y;
					float z8 = changeValue[(nint)num13].z;
					float y8 = startValue[(nint)num13].y;
					float x12;
					float y9;
					float z9;
					if ((ulong)(byte)((options.snapping ? 1 : 0) & 1) << 32 == 0L)
					{
						x12 = num + x10 + x11 * num14;
						y9 = num2 + y8 + y7 * num14;
						z9 = num3 + z7 + num14 * z8;
					}
					else
					{
						double num21;
						if (!(num + x10 + x11 * num14 >= 0f))
						{
							if ((((double)(num + x10 + x11 * num14) != global::System.Math.Truncate(num + x10 + x11 * num14)) ? ((double)(num + x10 + x11 * num14) - global::System.Math.Truncate(num + x10 + x11 * num14)) : (((double)(num + x10 + x11 * num14) == 0.0) ? ((double)(num + x10 + x11 * num14)) : ((!((double)(num + x10 + x11 * num14) < 0.0)) ? 0.0 : -0.0))) == -0.5)
							{
								double num19 = -1.0;
								double num20 = global::System.Math.Truncate(num + x10 + x11 * num14);
								num21 = (((((num20 != num20) ? 0L : ((!(num20 < 9.223372036854776E+18)) ? long.MaxValue : ((num20 > -9.223372036854776E+18) ? ((long)num20) : long.MinValue))) & 1L) != 0L) ? (global::System.Math.Truncate(num + x10 + x11 * num14) + num19) : global::System.Math.Truncate(num + x10 + x11 * num14));
							}
							else
							{
								num21 = global::System.Math.Ceiling((double)(num + x10 + x11 * num14) + -0.5);
							}
						}
						else if ((((double)(num + x10 + x11 * num14) != global::System.Math.Truncate(num + x10 + x11 * num14)) ? ((double)(num + x10 + x11 * num14) - global::System.Math.Truncate(num + x10 + x11 * num14)) : (((double)(num + x10 + x11 * num14) == 0.0) ? ((double)(num + x10 + x11 * num14)) : ((!((double)(num + x10 + x11 * num14) < 0.0)) ? 0.0 : -0.0))) == 0.5)
						{
							double num19 = 1.0;
							double num22 = global::System.Math.Truncate(num + x10 + x11 * num14);
							num21 = (((((num22 != num22) ? 0L : ((!(num22 < 9.223372036854776E+18)) ? long.MaxValue : ((num22 > -9.223372036854776E+18) ? ((long)num22) : long.MinValue))) & 1L) != 0L) ? (global::System.Math.Truncate(num + x10 + x11 * num14) + num19) : global::System.Math.Truncate(num + x10 + x11 * num14));
						}
						else
						{
							num21 = global::System.Math.Floor((double)(num + x10 + x11 * num14) + 0.5);
						}
						double num25;
						if (!(num2 + y8 + y7 * num14 >= 0f))
						{
							if ((((double)(num2 + y8 + y7 * num14) != global::System.Math.Truncate(num2 + y8 + y7 * num14)) ? ((double)(num2 + y8 + y7 * num14) - global::System.Math.Truncate(num2 + y8 + y7 * num14)) : (((double)(num2 + y8 + y7 * num14) == 0.0) ? ((double)(num2 + y8 + y7 * num14)) : ((!((double)(num2 + y8 + y7 * num14) < 0.0)) ? 0.0 : -0.0))) == -0.5)
							{
								double num23 = -1.0;
								double num24 = global::System.Math.Truncate(num2 + y8 + y7 * num14);
								num25 = (((((num24 != num24) ? 0L : ((!(num24 < 9.223372036854776E+18)) ? long.MaxValue : ((num24 > -9.223372036854776E+18) ? ((long)num24) : long.MinValue))) & 1L) != 0L) ? (global::System.Math.Truncate(num2 + y8 + y7 * num14) + num23) : global::System.Math.Truncate(num2 + y8 + y7 * num14));
							}
							else
							{
								num25 = global::System.Math.Ceiling((double)(num2 + y8 + y7 * num14) + -0.5);
							}
						}
						else if ((((double)(num2 + y8 + y7 * num14) != global::System.Math.Truncate(num2 + y8 + y7 * num14)) ? ((double)(num2 + y8 + y7 * num14) - global::System.Math.Truncate(num2 + y8 + y7 * num14)) : (((double)(num2 + y8 + y7 * num14) == 0.0) ? ((double)(num2 + y8 + y7 * num14)) : ((!((double)(num2 + y8 + y7 * num14) < 0.0)) ? 0.0 : -0.0))) == 0.5)
						{
							double num23 = 1.0;
							double num26 = global::System.Math.Truncate(num2 + y8 + y7 * num14);
							num25 = (((((num26 != num26) ? 0L : ((!(num26 < 9.223372036854776E+18)) ? long.MaxValue : ((num26 > -9.223372036854776E+18) ? ((long)num26) : long.MinValue))) & 1L) != 0L) ? (global::System.Math.Truncate(num2 + y8 + y7 * num14) + num23) : global::System.Math.Truncate(num2 + y8 + y7 * num14));
						}
						else
						{
							num25 = global::System.Math.Floor((double)(num2 + y8 + y7 * num14) + 0.5);
						}
						double num29;
						if (!(num3 + z7 + num14 * z8 >= 0f))
						{
							if ((((double)(num3 + z7 + num14 * z8) != global::System.Math.Truncate(num3 + z7 + num14 * z8)) ? ((double)(num3 + z7 + num14 * z8) - global::System.Math.Truncate(num3 + z7 + num14 * z8)) : (((double)(num3 + z7 + num14 * z8) == 0.0) ? ((double)(num3 + z7 + num14 * z8)) : ((!((double)(num3 + z7 + num14 * z8) < 0.0)) ? 0.0 : -0.0))) == -0.5)
							{
								double num27 = -1.0;
								double num28 = global::System.Math.Truncate(num3 + z7 + num14 * z8);
								num29 = (((((num28 != num28) ? 0L : ((!(num28 < 9.223372036854776E+18)) ? long.MaxValue : ((num28 > -9.223372036854776E+18) ? ((long)num28) : long.MinValue))) & 1L) != 0L) ? (global::System.Math.Truncate(num3 + z7 + num14 * z8) + num27) : global::System.Math.Truncate(num3 + z7 + num14 * z8));
							}
							else
							{
								num29 = global::System.Math.Ceiling((double)(num3 + z7 + num14 * z8) + -0.5);
							}
						}
						else if ((((double)(num3 + z7 + num14 * z8) != global::System.Math.Truncate(num3 + z7 + num14 * z8)) ? ((double)(num3 + z7 + num14 * z8) - global::System.Math.Truncate(num3 + z7 + num14 * z8)) : (((double)(num3 + z7 + num14 * z8) == 0.0) ? ((double)(num3 + z7 + num14 * z8)) : ((!((double)(num3 + z7 + num14 * z8) < 0.0)) ? 0.0 : -0.0))) == 0.5)
						{
							double num27 = 1.0;
							double num30 = global::System.Math.Truncate(num3 + z7 + num14 * z8);
							num29 = (((((num30 != num30) ? 0L : ((!(num30 < 9.223372036854776E+18)) ? long.MaxValue : ((num30 > -9.223372036854776E+18) ? ((long)num30) : long.MinValue))) & 1L) != 0L) ? (global::System.Math.Truncate(num3 + z7 + num14 * z8) + num27) : global::System.Math.Truncate(num3 + z7 + num14 * z8));
						}
						else
						{
							num29 = global::System.Math.Floor((double)(num3 + z7 + num14 * z8) + 0.5);
						}
						x12 = (float)num21;
						y9 = (float)num25;
						z9 = (float)num29;
					}
					setter(new global::UnityEngine.Vector3
					{
						x = x12,
						y = y9,
						z = z9
					});
					return;
				}
				global::UnityEngine.Vector3 vector2 = getter();
				if ((uint)num11 >= (uint)startValue.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				if ((uint)num11 >= (uint)changeValue.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				float y10 = startValue[(nint)num13].y;
				float y11 = changeValue[(nint)num13].y;
				float y12;
				if ((ulong)(byte)((options.snapping ? 1 : 0) & 1) << 32 == 0L)
				{
					y12 = num2 + y10 + num14 * y11;
				}
				else
				{
					double num33;
					if (!(num2 + y10 + num14 * y11 >= 0f))
					{
						if ((((double)(num2 + y10 + num14 * y11) != global::System.Math.Truncate(num2 + y10 + num14 * y11)) ? ((double)(num2 + y10 + num14 * y11) - global::System.Math.Truncate(num2 + y10 + num14 * y11)) : (((double)(num2 + y10 + num14 * y11) == 0.0) ? ((double)(num2 + y10 + num14 * y11)) : ((!((double)(num2 + y10 + num14 * y11) < 0.0)) ? 0.0 : -0.0))) == -0.5)
						{
							double num31 = -1.0;
							double num32 = global::System.Math.Truncate(num2 + y10 + num14 * y11);
							num33 = (((((num32 != num32) ? 0L : ((!(num32 < 9.223372036854776E+18)) ? long.MaxValue : ((num32 > -9.223372036854776E+18) ? ((long)num32) : long.MinValue))) & 1L) != 0L) ? (global::System.Math.Truncate(num2 + y10 + num14 * y11) + num31) : global::System.Math.Truncate(num2 + y10 + num14 * y11));
						}
						else
						{
							num33 = global::System.Math.Ceiling((double)(num2 + y10 + num14 * y11) + -0.5);
						}
					}
					else if ((((double)(num2 + y10 + num14 * y11) != global::System.Math.Truncate(num2 + y10 + num14 * y11)) ? ((double)(num2 + y10 + num14 * y11) - global::System.Math.Truncate(num2 + y10 + num14 * y11)) : (((double)(num2 + y10 + num14 * y11) == 0.0) ? ((double)(num2 + y10 + num14 * y11)) : ((!((double)(num2 + y10 + num14 * y11) < 0.0)) ? 0.0 : -0.0))) == 0.5)
					{
						double num31 = 1.0;
						double num34 = global::System.Math.Truncate(num2 + y10 + num14 * y11);
						num33 = (((((num34 != num34) ? 0L : ((!(num34 < 9.223372036854776E+18)) ? long.MaxValue : ((num34 > -9.223372036854776E+18) ? ((long)num34) : long.MinValue))) & 1L) != 0L) ? (global::System.Math.Truncate(num2 + y10 + num14 * y11) + num31) : global::System.Math.Truncate(num2 + y10 + num14 * y11));
					}
					else
					{
						num33 = global::System.Math.Floor((double)(num2 + y10 + num14 * y11) + 0.5);
					}
					y12 = (float)num33;
				}
				setter(new global::UnityEngine.Vector3
				{
					x = vector2.x,
					y = y12,
					z = vector2.z
				});
				return;
			}
			global::UnityEngine.Vector3 vector3 = getter();
			if ((uint)num11 >= (uint)startValue.Length)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			if ((uint)num11 >= (uint)changeValue.Length)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			float z10 = startValue[(nint)num13].z;
			float z11 = changeValue[(nint)num13].z;
			float z12;
			if ((ulong)(byte)((options.snapping ? 1 : 0) & 1) << 32 == 0L)
			{
				z12 = num3 + z10 + num14 * z11;
			}
			else
			{
				double num37;
				if (!(num3 + z10 + num14 * z11 >= 0f))
				{
					if ((((double)(num3 + z10 + num14 * z11) != global::System.Math.Truncate(num3 + z10 + num14 * z11)) ? ((double)(num3 + z10 + num14 * z11) - global::System.Math.Truncate(num3 + z10 + num14 * z11)) : (((double)(num3 + z10 + num14 * z11) == 0.0) ? ((double)(num3 + z10 + num14 * z11)) : ((!((double)(num3 + z10 + num14 * z11) < 0.0)) ? 0.0 : -0.0))) == -0.5)
					{
						double num35 = -1.0;
						double num36 = global::System.Math.Truncate(num3 + z10 + num14 * z11);
						num37 = (((((num36 != num36) ? 0L : ((!(num36 < 9.223372036854776E+18)) ? long.MaxValue : ((num36 > -9.223372036854776E+18) ? ((long)num36) : long.MinValue))) & 1L) != 0L) ? (global::System.Math.Truncate(num3 + z10 + num14 * z11) + num35) : global::System.Math.Truncate(num3 + z10 + num14 * z11));
					}
					else
					{
						num37 = global::System.Math.Ceiling((double)(num3 + z10 + num14 * z11) + -0.5);
					}
				}
				else if ((((double)(num3 + z10 + num14 * z11) != global::System.Math.Truncate(num3 + z10 + num14 * z11)) ? ((double)(num3 + z10 + num14 * z11) - global::System.Math.Truncate(num3 + z10 + num14 * z11)) : (((double)(num3 + z10 + num14 * z11) == 0.0) ? ((double)(num3 + z10 + num14 * z11)) : ((!((double)(num3 + z10 + num14 * z11) < 0.0)) ? 0.0 : -0.0))) == 0.5)
				{
					double num35 = 1.0;
					double num38 = global::System.Math.Truncate(num3 + z10 + num14 * z11);
					num37 = (((((num38 != num38) ? 0L : ((!(num38 < 9.223372036854776E+18)) ? long.MaxValue : ((num38 > -9.223372036854776E+18) ? ((long)num38) : long.MinValue))) & 1L) != 0L) ? (global::System.Math.Truncate(num3 + z10 + num14 * z11) + num35) : global::System.Math.Truncate(num3 + z10 + num14 * z11));
				}
				else
				{
					num37 = global::System.Math.Floor((double)(num3 + z10 + num14 * z11) + 0.5);
				}
				z12 = (float)num37;
			}
			setter(new global::UnityEngine.Vector3
			{
				x = vector3.x,
				y = vector3.y,
				z = z12
			});
		}
	}
}
