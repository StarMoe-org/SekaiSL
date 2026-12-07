using System;
using ReSekai.Decompiler;

namespace DG.Tweening.Core.Easing
{
	public static class EaseManager
	{
		private const float _PiOver2 = (float)3.141592653589793 / 2f;

		private const float _TwoPi = (float)3.141592653589793 * 2f;

		public static float Evaluate(global::DG.Tweening.Tween t, float time, float duration, float overshootOrAmplitude, float period)
		{
			return Evaluate(t.easeType, t.customEase, time, duration, overshootOrAmplitude, period);
		}

		public static float Evaluate(global::DG.Tweening.Ease easeType, global::DG.Tweening.EaseFunction customEase, float time, float duration, float overshootOrAmplitude, float period)
		{
			if ((uint)(easeType + -1) <= 36u)
			{
				float num14;
				float num2;
				float num;
				float num15;
				float num5;
				float num6;
				switch (easeType + -1)
				{
				case global::DG.Tweening.Ease.InOutFlash:
					return 1f;
				case global::DG.Tweening.Ease.INTERNAL_Zero:
					return customEase(time, duration, overshootOrAmplitude, period);
				case global::DG.Tweening.Ease.OutFlash:
					return Flash.EaseInOut(time, duration, overshootOrAmplitude, period);
				case global::DG.Tweening.Ease.InFlash:
					return Flash.EaseOut(time, duration, overshootOrAmplitude, period);
				case global::DG.Tweening.Ease.Flash:
					return Flash.EaseIn(time, duration, overshootOrAmplitude, period);
				case global::DG.Tweening.Ease.InOutBounce:
					return Flash.Ease(time, duration, overshootOrAmplitude, period);
				case global::DG.Tweening.Ease.OutBounce:
					return Bounce.EaseInOut(time, duration, overshootOrAmplitude, period);
				case global::DG.Tweening.Ease.InBounce:
					return Bounce.EaseOut(time, duration, overshootOrAmplitude, period);
				case global::DG.Tweening.Ease.InOutBack:
					return 1f - Bounce.EaseOut(duration - time, duration, overshootOrAmplitude, period);
				case global::DG.Tweening.Ease.OutBack:
					if (time / (duration * 0.5f) < 1f)
					{
						return time / (duration * 0.5f) * (time / (duration * 0.5f)) * (time / (duration * 0.5f) * (overshootOrAmplitude * 1.525f + 1f) - overshootOrAmplitude * 1.525f) * 0.5f;
					}
					num14 = (time / (duration * 0.5f) + -2f) * (time / (duration * 0.5f) + -2f) * (overshootOrAmplitude * 1.525f + (overshootOrAmplitude * 1.525f + 1f) * (time / (duration * 0.5f) + -2f));
					goto IL_11af;
				case global::DG.Tweening.Ease.InBack:
					return (time / duration + -1f) * (time / duration + -1f) * ((overshootOrAmplitude + 1f) * (time / duration + -1f) + overshootOrAmplitude) + 1f;
				case global::DG.Tweening.Ease.InOutElastic:
					return time / duration * (time / duration) * (time / duration * (overshootOrAmplitude + 1f) - overshootOrAmplitude);
				case global::DG.Tweening.Ease.OutElastic:
				{
					if (time == 0f)
					{
						goto IL_0d36;
					}
					if (time / (duration * 0.5f) == 2f)
					{
						return 1f;
					}
					float num18;
					float num19;
					if (overshootOrAmplitude < 1f)
					{
						float num17 = ((period != 0f) ? period : (duration * 0.45000002f)) * 0.25f;
						num18 = 1f;
						num19 = num17;
					}
					else
					{
						double num20 = global::ReSekai.Decompiler.NativeImports.asin(1f / overshootOrAmplitude);
						float num21 = ((period != 0f) ? period : (duration * 0.45000002f)) / ((float)3.141592653589793 * 2f) * (float)num20;
						num18 = overshootOrAmplitude;
						num19 = num21;
					}
					if (time / (duration * 0.5f) < 1f)
					{
						num = num18 * (float)global::System.Math.Pow(2.0, (time / (duration * 0.5f) + -1f) * 10f) * (float)global::ReSekai.Decompiler.NativeImports.sin(((time / (duration * 0.5f) + -1f) * duration - num19) * ((float)3.141592653589793 * 2f) / ((period != 0f) ? period : (duration * 0.45000002f)));
						goto IL_14c6;
					}
					return num18 * (float)global::System.Math.Pow(2.0, (time / (duration * 0.5f) + -1f) * -10f) * (float)global::ReSekai.Decompiler.NativeImports.sin(((time / (duration * 0.5f) + -1f) * duration - num19) * ((float)3.141592653589793 * 2f) / ((period != 0f) ? period : (duration * 0.45000002f))) * 0.5f + 1f;
				}
				case global::DG.Tweening.Ease.InElastic:
				{
					if (time == 0f)
					{
						goto IL_0d36;
					}
					if (time / duration == 1f)
					{
						return 1f;
					}
					float num23;
					float num24;
					if (overshootOrAmplitude < 1f)
					{
						float num22 = ((period != 0f) ? period : (duration * 0.3f)) * 0.25f;
						num23 = 1f;
						num24 = num22;
					}
					else
					{
						double num25 = global::ReSekai.Decompiler.NativeImports.asin(1f / overshootOrAmplitude);
						float num26 = ((period != 0f) ? period : (duration * 0.3f)) / ((float)3.141592653589793 * 2f) * (float)num25;
						num23 = overshootOrAmplitude;
						num24 = num26;
					}
					return num23 * (float)global::System.Math.Pow(2.0, time / duration * -10f) * (float)global::ReSekai.Decompiler.NativeImports.sin((time / duration * duration - num24) * ((float)3.141592653589793 * 2f) / ((period != 0f) ? period : (duration * 0.3f))) + 1f;
				}
				case global::DG.Tweening.Ease.InOutCirc:
				{
					if (time == 0f)
					{
						goto IL_0d36;
					}
					if (time / duration == 1f)
					{
						return 1f;
					}
					float num8;
					float num9;
					if (overshootOrAmplitude < 1f)
					{
						float num7 = ((period != 0f) ? period : (duration * 0.3f)) * 0.25f;
						num8 = 1f;
						num9 = num7;
					}
					else
					{
						double num10 = global::ReSekai.Decompiler.NativeImports.asin(1f / overshootOrAmplitude);
						float num11 = ((period != 0f) ? period : (duration * 0.3f)) / ((float)3.141592653589793 * 2f) * (float)num10;
						num8 = overshootOrAmplitude;
						num9 = num11;
					}
					return num8 * (float)global::System.Math.Pow(2.0, (time / duration + -1f) * 10f) * (float)global::ReSekai.Decompiler.NativeImports.sin(((time / duration + -1f) * duration - num9) * ((float)3.141592653589793 * -2f) / ((period != 0f) ? period : (duration * 0.3f)));
				}
				case global::DG.Tweening.Ease.OutCirc:
					if (time / (duration * 0.5f) < 1f)
					{
						num = (float)global::System.Math.Sqrt(1f - time / (duration * 0.5f) * (time / (duration * 0.5f))) + -1f;
						num2 = -0.5f;
					}
					else
					{
						num = (float)global::System.Math.Sqrt(1f - (time / (duration * 0.5f) + -2f) * (time / (duration * 0.5f) + -2f)) + 1f;
						num2 = 0.5f;
					}
					goto IL_14e9;
				case global::DG.Tweening.Ease.InCirc:
					return (float)global::System.Math.Sqrt(1f - (time / duration + -1f) * (time / duration + -1f));
				case global::DG.Tweening.Ease.InOutExpo:
					return -((float)global::System.Math.Sqrt(1f - time / duration * (time / duration)) + -1f);
				case global::DG.Tweening.Ease.OutExpo:
					if (time == 0f)
					{
						goto IL_0d36;
					}
					if (time == duration)
					{
						return 1f;
					}
					if (time / (duration * 0.5f) < 1f)
					{
						num = (float)global::System.Math.Pow(2.0, (time / (duration * 0.5f) + -1f) * 10f);
						num2 = 0.5f;
					}
					else
					{
						num = 2f - (float)global::System.Math.Pow(2.0, (time / (duration * 0.5f) + -1f) * -10f);
						num2 = 0.5f;
					}
					goto IL_14e9;
				case global::DG.Tweening.Ease.InExpo:
					if (time == duration)
					{
						return 1f;
					}
					return 1f - (float)global::System.Math.Pow(2.0, time * -10f / duration);
				case global::DG.Tweening.Ease.InOutQuint:
					if (time == 0f)
					{
						goto IL_0d36;
					}
					return (float)global::System.Math.Pow(2.0, (time / duration + -1f) * 10f);
				case global::DG.Tweening.Ease.OutQuint:
				{
					if (time / (duration * 0.5f) < 1f)
					{
						float num16 = time / (duration * 0.5f) * (time / (duration * 0.5f) * 0.5f);
						return time / (duration * 0.5f) * (time / (duration * 0.5f) * (time / (duration * 0.5f) * num16));
					}
					float num13 = (time / (duration * 0.5f) + -2f) * ((time / (duration * 0.5f) + -2f) * ((time / (duration * 0.5f) + -2f) * (time / (duration * 0.5f) + -2f)));
					return ((time / (duration * 0.5f) + -2f) * num13 + 2f) * 0.5f;
				}
				case global::DG.Tweening.Ease.InQuint:
				{
					float num12 = (time / duration + -1f) * ((time / duration + -1f) * ((time / duration + -1f) * (time / duration + -1f)));
					return (time / duration + -1f) * num12 + 1f;
				}
				case global::DG.Tweening.Ease.InOutQuart:
					num = time / duration;
					num15 = num * (time / duration * (time / duration));
					goto IL_1414;
				case global::DG.Tweening.Ease.OutQuart:
				{
					if (time / (duration * 0.5f) < 1f)
					{
						num = time / (duration * 0.5f);
						num15 = num * (time / (duration * 0.5f) * 0.5f);
						goto IL_1414;
					}
					float num3 = time / (duration * 0.5f) + -2f;
					float num4 = (time / (duration * 0.5f) + -2f) * ((time / (duration * 0.5f) + -2f) * (time / (duration * 0.5f) + -2f));
					num5 = -2f;
					num6 = num3 * num4;
					goto IL_14a3;
				}
				case global::DG.Tweening.Ease.InQuart:
					return -((time / duration + -1f) * ((time / duration + -1f) * ((time / duration + -1f) * (time / duration + -1f))) + -1f);
				case global::DG.Tweening.Ease.InOutCubic:
					num = time / duration;
					num2 = num * (time / duration * (time / duration));
					goto IL_14e9;
				case global::DG.Tweening.Ease.OutCubic:
				{
					if (time / (duration * 0.5f) < 1f)
					{
						return time / (duration * 0.5f) * (time / (duration * 0.5f) * (time / (duration * 0.5f) * 0.5f));
					}
					float num13 = (time / (duration * 0.5f) + -2f) * (time / (duration * 0.5f) + -2f);
					num14 = (time / (duration * 0.5f) + -2f) * num13;
					goto IL_11af;
				}
				case global::DG.Tweening.Ease.InCubic:
				{
					float num12 = (time / duration + -1f) * (time / duration + -1f);
					return (time / duration + -1f) * num12 + 1f;
				}
				case global::DG.Tweening.Ease.InOutQuad:
					return time / duration * (time / duration * (time / duration));
				case global::DG.Tweening.Ease.OutQuad:
				{
					if (time / (duration * 0.5f) < 1f)
					{
						num = time / (duration * 0.5f);
						num2 = num * 0.5f;
						goto IL_14e9;
					}
					float num3 = time / (duration * 0.5f) + -1f;
					float num4 = time / (duration * 0.5f) + -1f + -2f;
					num5 = -1f;
					num6 = num3 * num4;
					goto IL_14a3;
				}
				case global::DG.Tweening.Ease.InOutSine:
					return time / duration * (time / duration);
				case global::DG.Tweening.Ease.OutSine:
					num = (float)global::ReSekai.Decompiler.NativeImports.cos(time * (float)3.141592653589793 / duration) + -1f;
					goto IL_14c6;
				case global::DG.Tweening.Ease.InSine:
					return (float)global::ReSekai.Decompiler.NativeImports.sin(time / duration * ((float)3.141592653589793 / 2f));
				case global::DG.Tweening.Ease.Linear:
					return 1f - (float)global::ReSekai.Decompiler.NativeImports.cos(time / duration * ((float)3.141592653589793 / 2f));
				default:
					return time / duration;
				case global::DG.Tweening.Ease.InQuad:
					break;
					IL_11af:
					return (num14 + 2f) * 0.5f;
					IL_14a3:
					num = num6 + num5;
					num2 = -0.5f;
					goto IL_14e9;
					IL_1414:
					return num * (num * num15);
					IL_0d36:
					return 0f;
					IL_14c6:
					return num * -0.5f;
					IL_14e9:
					return num * num2;
				}
			}
			return (time / duration + -2f) * -(time / duration);
		}

		public static global::DG.Tweening.EaseFunction ToEaseFunction(global::DG.Tweening.Ease ease)
		{
			return ((uint)(ease + -1) > 34u) ? ((global::DG.Tweening.EaseFunction)((float time, float duration, float overshootOrAmplitude, float period) => (time / duration + -2f) * -(time / duration))) : ((ease + -1) switch
			{
				global::DG.Tweening.Ease.OutFlash => (global::DG.Tweening.EaseFunction)((float time, float duration, float overshootOrAmplitude, float period) => Flash.EaseInOut(time, duration, overshootOrAmplitude, period)), 
				global::DG.Tweening.Ease.InFlash => (float time, float duration, float overshootOrAmplitude, float period) => Flash.EaseOut(time, duration, overshootOrAmplitude, period), 
				global::DG.Tweening.Ease.Flash => (float time, float duration, float overshootOrAmplitude, float period) => Flash.EaseIn(time, duration, overshootOrAmplitude, period), 
				global::DG.Tweening.Ease.InOutBounce => (float time, float duration, float overshootOrAmplitude, float period) => Flash.Ease(time, duration, overshootOrAmplitude, period), 
				global::DG.Tweening.Ease.OutBounce => (float time, float duration, float overshootOrAmplitude, float period) => Bounce.EaseInOut(time, duration, overshootOrAmplitude, period), 
				global::DG.Tweening.Ease.InBounce => (float time, float duration, float overshootOrAmplitude, float period) => Bounce.EaseOut(time, duration, overshootOrAmplitude, period), 
				global::DG.Tweening.Ease.InOutBack => (float time, float duration, float overshootOrAmplitude, float period) => 1f - Bounce.EaseOut(duration - time, duration, overshootOrAmplitude, period), 
				global::DG.Tweening.Ease.OutBack => (float time, float duration, float overshootOrAmplitude, float period) => ((!(time / (duration * 0.5f) < 1f)) ? ((time / (duration * 0.5f) + -2f) * (time / (duration * 0.5f) + -2f) * (overshootOrAmplitude * 1.525f + (overshootOrAmplitude * 1.525f + 1f) * (time / (duration * 0.5f) + -2f)) + 2f) : (time / (duration * 0.5f) * (time / (duration * 0.5f)) * (time / (duration * 0.5f) * (overshootOrAmplitude * 1.525f + 1f) - overshootOrAmplitude * 1.525f))) * 0.5f, 
				global::DG.Tweening.Ease.InBack => (float time, float duration, float overshootOrAmplitude, float period) => (time / duration + -1f) * (time / duration + -1f) * ((overshootOrAmplitude + 1f) * (time / duration + -1f) + overshootOrAmplitude) + 1f, 
				global::DG.Tweening.Ease.InOutElastic => (float time, float duration, float overshootOrAmplitude, float period) => time / duration * (time / duration) * (time / duration * (overshootOrAmplitude + 1f) - overshootOrAmplitude), 
				global::DG.Tweening.Ease.OutElastic => (float time, float duration, float overshootOrAmplitude, float period) =>
				{
					if (time != 0f)
					{
						if (time / (duration * 0.5f) != 2f)
						{
							float num2;
							float num3;
							if (overshootOrAmplitude < 1f)
							{
								float num = ((period != 0f) ? period : (duration * 0.45000002f)) * 0.25f;
								num2 = 1f;
								num3 = num;
							}
							else
							{
								double num4 = global::ReSekai.Decompiler.NativeImports.asin(1f / overshootOrAmplitude);
								float num5 = ((period != 0f) ? period : (duration * 0.45000002f)) / ((float)3.141592653589793 * 2f) * (float)num4;
								num2 = overshootOrAmplitude;
								num3 = num5;
							}
							if (time / (duration * 0.5f) < 1f)
							{
								return num2 * (float)global::System.Math.Pow(2.0, (time / (duration * 0.5f) + -1f) * 10f) * (float)global::ReSekai.Decompiler.NativeImports.sin(((time / (duration * 0.5f) + -1f) * duration - num3) * ((float)3.141592653589793 * 2f) / ((period != 0f) ? period : (duration * 0.45000002f))) * -0.5f;
							}
							return num2 * (float)global::System.Math.Pow(2.0, (time / (duration * 0.5f) + -1f) * -10f) * (float)global::ReSekai.Decompiler.NativeImports.sin(((time / (duration * 0.5f) + -1f) * duration - num3) * ((float)3.141592653589793 * 2f) / ((period != 0f) ? period : (duration * 0.45000002f))) * 0.5f + 1f;
						}
						return 1f;
					}
					return 0f;
				}, 
				global::DG.Tweening.Ease.InElastic => (float time, float duration, float overshootOrAmplitude, float period) =>
				{
					if (time != 0f)
					{
						if (time / duration == 1f)
						{
							return 1f;
						}
						float num2;
						float num3;
						if (overshootOrAmplitude < 1f)
						{
							float num = ((period != 0f) ? period : (duration * 0.3f)) * 0.25f;
							num2 = 1f;
							num3 = num;
						}
						else
						{
							double num4 = global::ReSekai.Decompiler.NativeImports.asin(1f / overshootOrAmplitude);
							float num5 = ((period != 0f) ? period : (duration * 0.3f)) / ((float)3.141592653589793 * 2f) * (float)num4;
							num2 = overshootOrAmplitude;
							num3 = num5;
						}
						return num2 * (float)global::System.Math.Pow(2.0, time / duration * -10f) * (float)global::ReSekai.Decompiler.NativeImports.sin((time / duration * duration - num3) * ((float)3.141592653589793 * 2f) / ((period != 0f) ? period : (duration * 0.3f))) + 1f;
					}
					return 0f;
				}, 
				global::DG.Tweening.Ease.InOutCirc => (float time, float duration, float overshootOrAmplitude, float period) =>
				{
					if (time != 0f)
					{
						if (time / duration == 1f)
						{
							return 1f;
						}
						float num2;
						float num3;
						if (overshootOrAmplitude < 1f)
						{
							float num = ((period != 0f) ? period : (duration * 0.3f)) * 0.25f;
							num2 = 1f;
							num3 = num;
						}
						else
						{
							double num4 = global::ReSekai.Decompiler.NativeImports.asin(1f / overshootOrAmplitude);
							float num5 = ((period != 0f) ? period : (duration * 0.3f)) / ((float)3.141592653589793 * 2f) * (float)num4;
							num2 = overshootOrAmplitude;
							num3 = num5;
						}
						return num2 * (float)global::System.Math.Pow(2.0, (time / duration + -1f) * 10f) * (float)global::ReSekai.Decompiler.NativeImports.sin(((time / duration + -1f) * duration - num3) * ((float)3.141592653589793 * -2f) / ((period != 0f) ? period : (duration * 0.3f)));
					}
					return 0f;
				}, 
				global::DG.Tweening.Ease.OutCirc => (float time, float duration, float overshootOrAmplitude, float period) =>
				{
					float num;
					float num2;
					float num3;
					if (time / (duration * 0.5f) < 1f)
					{
						num = time / (duration * 0.5f) * (time / (duration * 0.5f));
						num2 = -1f;
						num3 = -0.5f;
					}
					else
					{
						num = (time / (duration * 0.5f) + -2f) * (time / (duration * 0.5f) + -2f);
						num2 = 1f;
						num3 = 0.5f;
					}
					return ((float)global::System.Math.Sqrt(1f - num) + num2) * num3;
				}, 
				global::DG.Tweening.Ease.InCirc => (float time, float duration, float overshootOrAmplitude, float period) => (float)global::System.Math.Sqrt(1f - (time / duration + -1f) * (time / duration + -1f)), 
				global::DG.Tweening.Ease.InOutExpo => (float time, float duration, float overshootOrAmplitude, float period) => -((float)global::System.Math.Sqrt(1f - time / duration * (time / duration)) + -1f), 
				global::DG.Tweening.Ease.OutExpo => (float time, float duration, float overshootOrAmplitude, float period) =>
				{
					if (time == 0f)
					{
						return 0f;
					}
					return (time == duration) ? 1f : (((!(time / (duration * 0.5f) < 1f)) ? (2f - (float)global::System.Math.Pow(2.0, (time / (duration * 0.5f) + -1f) * -10f)) : ((float)global::System.Math.Pow(2.0, (time / (duration * 0.5f) + -1f) * 10f))) * 0.5f);
				}, 
				global::DG.Tweening.Ease.InExpo => (float time, float duration, float overshootOrAmplitude, float period) => (time == duration) ? 1f : (1f - (float)global::System.Math.Pow(2.0, time * -10f / duration)), 
				global::DG.Tweening.Ease.InOutQuint => (float time, float duration, float overshootOrAmplitude, float period) => (time == 0f) ? 0f : ((float)global::System.Math.Pow(2.0, (time / duration + -1f) * 10f)), 
				global::DG.Tweening.Ease.OutQuint => (float time, float duration, float overshootOrAmplitude, float period) => (time / (duration * 0.5f) < 1f) ? (time / (duration * 0.5f) * (time / (duration * 0.5f) * (time / (duration * 0.5f) * (time / (duration * 0.5f) * (time / (duration * 0.5f) * 0.5f))))) : (((time / (duration * 0.5f) + -2f) * ((time / (duration * 0.5f) + -2f) * ((time / (duration * 0.5f) + -2f) * ((time / (duration * 0.5f) + -2f) * (time / (duration * 0.5f) + -2f)))) + 2f) * 0.5f), 
				global::DG.Tweening.Ease.InQuint => (float time, float duration, float overshootOrAmplitude, float period) => (time / duration + -1f) * ((time / duration + -1f) * ((time / duration + -1f) * ((time / duration + -1f) * (time / duration + -1f)))) + 1f, 
				global::DG.Tweening.Ease.InOutQuart => (float time, float duration, float overshootOrAmplitude, float period) => time / duration * (time / duration * (time / duration * (time / duration * (time / duration)))), 
				global::DG.Tweening.Ease.OutQuart => (float time, float duration, float overshootOrAmplitude, float period) =>
				{
					float num;
					float num2;
					if (time / (duration * 0.5f) < 1f)
					{
						num = time / (duration * 0.5f);
						num2 = time / (duration * 0.5f) * (time / (duration * 0.5f) * (time / (duration * 0.5f) * 0.5f));
					}
					else
					{
						num = (time / (duration * 0.5f) + -2f) * ((time / (duration * 0.5f) + -2f) * ((time / (duration * 0.5f) + -2f) * (time / (duration * 0.5f) + -2f))) + -2f;
						num2 = -0.5f;
					}
					return num * num2;
				}, 
				global::DG.Tweening.Ease.InQuart => (float time, float duration, float overshootOrAmplitude, float period) => -((time / duration + -1f) * ((time / duration + -1f) * ((time / duration + -1f) * (time / duration + -1f))) + -1f), 
				global::DG.Tweening.Ease.InOutCubic => (float time, float duration, float overshootOrAmplitude, float period) => time / duration * (time / duration * (time / duration * (time / duration))), 
				global::DG.Tweening.Ease.OutCubic => (float time, float duration, float overshootOrAmplitude, float period) => (time / (duration * 0.5f) < 1f) ? (time / (duration * 0.5f) * (time / (duration * 0.5f) * (time / (duration * 0.5f) * 0.5f))) : (((time / (duration * 0.5f) + -2f) * ((time / (duration * 0.5f) + -2f) * (time / (duration * 0.5f) + -2f)) + 2f) * 0.5f), 
				global::DG.Tweening.Ease.InCubic => (float time, float duration, float overshootOrAmplitude, float period) => (time / duration + -1f) * ((time / duration + -1f) * (time / duration + -1f)) + 1f, 
				global::DG.Tweening.Ease.InOutQuad => (float time, float duration, float overshootOrAmplitude, float period) => time / duration * (time / duration * (time / duration)), 
				global::DG.Tweening.Ease.OutQuad => (float time, float duration, float overshootOrAmplitude, float period) =>
				{
					float num;
					float num2;
					if (time / (duration * 0.5f) < 1f)
					{
						num = time / (duration * 0.5f);
						num2 = time / (duration * 0.5f) * 0.5f;
					}
					else
					{
						num = (time / (duration * 0.5f) + -1f) * (time / (duration * 0.5f) + -1f + -2f) + -1f;
						num2 = -0.5f;
					}
					return num * num2;
				}, 
				global::DG.Tweening.Ease.InQuad => (float time, float duration, float overshootOrAmplitude, float period) => (time / duration + -2f) * -(time / duration), 
				global::DG.Tweening.Ease.InOutSine => (float time, float duration, float overshootOrAmplitude, float period) => time / duration * (time / duration), 
				global::DG.Tweening.Ease.OutSine => (float time, float duration, float overshootOrAmplitude, float period) => ((float)global::ReSekai.Decompiler.NativeImports.cos(time * (float)3.141592653589793 / duration) + -1f) * -0.5f, 
				global::DG.Tweening.Ease.InSine => (float time, float duration, float overshootOrAmplitude, float period) => (float)global::ReSekai.Decompiler.NativeImports.sin(time / duration * ((float)3.141592653589793 / 2f)), 
				global::DG.Tweening.Ease.Linear => (float time, float duration, float overshootOrAmplitude, float period) => 1f - (float)global::ReSekai.Decompiler.NativeImports.cos(time / duration * ((float)3.141592653589793 / 2f)), 
				_ => (float time, float duration, float overshootOrAmplitude, float period) => time / duration, 
			});
		}

		internal static bool IsFlashEase(global::DG.Tweening.Ease ease)
		{
			return (uint)ease >> 2 << 2 == 32;
		}
	}
}
