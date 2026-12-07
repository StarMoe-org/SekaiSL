using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;
using DG.Tweening.Core;
using DG.Tweening.Core.Easing;
using DG.Tweening.Core.Enums;
using DG.Tweening.Plugins.Core;
using DG.Tweening.Plugins.Options;

namespace DG.Tweening.Plugins
{
	public class StringPlugin : global::DG.Tweening.Plugins.Core.ABSTweenPlugin<string, string, global::DG.Tweening.Plugins.Options.StringOptions>
	{
		private static readonly global::System.Text.StringBuilder _Buffer = new global::System.Text.StringBuilder();

		private static readonly global::System.Collections.Generic.List<char> _OpenedTags = new global::System.Collections.Generic.List<char>();

		public override void SetFrom(global::DG.Tweening.Core.TweenerCore<string, string, global::DG.Tweening.Plugins.Options.StringOptions> t, bool isRelative)
		{
			global::DG.Tweening.Core.DOGetter<string> getter = t.getter;
			string endValue = t.endValue;
			t.endValue = getter();
			t.startValue = endValue;
			t.setter(t.startValue);
		}

		public override void Reset(global::DG.Tweening.Core.TweenerCore<string, string, global::DG.Tweening.Plugins.Options.StringOptions> t)
		{
			t.changeValue = null;
			t.endValue = null;
			t.startValue = null;
		}

		public override string ConvertToStartValue(global::DG.Tweening.Core.TweenerCore<string, string, global::DG.Tweening.Plugins.Options.StringOptions> t, string value)
		{
			return value;
		}

		public override void SetRelativeEndValue(global::DG.Tweening.Core.TweenerCore<string, string, global::DG.Tweening.Plugins.Options.StringOptions> t)
		{
		}

		public override void SetChangeValue(global::DG.Tweening.Core.TweenerCore<string, string, global::DG.Tweening.Plugins.Options.StringOptions> t)
		{
			t.changeValue = t.endValue;
			int length = global::System.Text.RegularExpressions.Regex.Replace(t.startValue, "<[^>]*>", "").Length;
			string changeValue = t.changeValue;
			t.plugOptions.startValueStrippedLength = length;
			int length2 = global::System.Text.RegularExpressions.Regex.Replace(changeValue, "<[^>]*>", "").Length;
			t.plugOptions.changeValueStrippedLength = length2;
		}

		public override float GetSpeedBasedDuration(global::DG.Tweening.Plugins.Options.StringOptions options, float unitsXSecond, string changeValue)
		{
			int num = (options.richTextEnabled ? options.changeValueStrippedLength : changeValue.Length);
			return (!((float)num / unitsXSecond < 0f)) ? ((float)num / unitsXSecond) : (-((float)num / unitsXSecond));
		}

		public override void EvaluateAndApply(global::DG.Tweening.Plugins.Options.StringOptions options, global::DG.Tweening.Tween t, bool isRelative, global::DG.Tweening.Core.DOGetter<string> getter, global::DG.Tweening.Core.DOSetter<string> setter, float elapsed, string startValue, string changeValue, float duration, bool usingInversePosition, global::DG.Tweening.Core.Enums.UpdateNotice updateNotice)
		{
			global::System.Text.StringBuilder buffer = _Buffer;
			global::System.Text.StringBuilder stringBuilder = buffer.Remove(0, buffer.Length);
			string text;
			if (!isRelative)
			{
				text = startValue;
			}
			else if (t.loopType != global::DG.Tweening.LoopType.Incremental)
			{
				text = startValue;
			}
			else
			{
				bool isComplete = t.isComplete;
				int completedLoops = t.completedLoops;
				if (completedLoops - (isComplete ? 1 : 0) < 1)
				{
					text = startValue;
				}
				else
				{
					global::System.Text.StringBuilder stringBuilder2 = _Buffer.Append(startValue);
					int num = completedLoops - (isComplete ? 1 : 0);
					global::System.Text.StringBuilder buffer2;
					while (true)
					{
						buffer2 = _Buffer;
						if (num == 0)
						{
							break;
						}
						global::System.Text.StringBuilder stringBuilder3 = buffer2.Append(changeValue);
						num += -1;
					}
					text = buffer2.ToString();
					global::System.Text.StringBuilder buffer3 = _Buffer;
					global::System.Text.StringBuilder stringBuilder4 = buffer3.Remove(0, buffer3.Length);
				}
			}
			int num2;
			int num3;
			float num4;
			if (!options.richTextEnabled)
			{
				global::DG.Tweening.Ease easeType = t.easeType;
				global::DG.Tweening.EaseFunction customEase = t.customEase;
				float easeOvershootOrAmplitude = t.easeOvershootOrAmplitude;
				float easePeriod = t.easePeriod;
				num2 = text.Length;
				num3 = changeValue.Length;
				num4 = global::DG.Tweening.Core.Easing.EaseManager.Evaluate(easeType, customEase, elapsed, duration, easeOvershootOrAmplitude, easePeriod);
			}
			else
			{
				num4 = global::DG.Tweening.Core.Easing.EaseManager.Evaluate(t.easeType, t.customEase, elapsed, duration, t.easeOvershootOrAmplitude, t.easePeriod);
				int changeValueStrippedLength = options.changeValueStrippedLength;
				num2 = options.startValueStrippedLength;
				num3 = changeValueStrippedLength;
			}
			double num7;
			if (!(num4 * (float)num3 >= 0f))
			{
				if ((((double)(num4 * (float)num3) != global::System.Math.Truncate(num4 * (float)num3)) ? ((double)(num4 * (float)num3) - global::System.Math.Truncate(num4 * (float)num3)) : (((double)(num4 * (float)num3) == 0.0) ? ((double)(num4 * (float)num3)) : ((!((double)(num4 * (float)num3) < 0.0)) ? 0.0 : -0.0))) == -0.5)
				{
					double num5 = -1.0;
					double num6 = global::System.Math.Truncate(num4 * (float)num3);
					num7 = (((((num6 != num6) ? 0L : ((!(num6 < 9.223372036854776E+18)) ? long.MaxValue : ((num6 > -9.223372036854776E+18) ? ((long)num6) : long.MinValue))) & 1L) != 0L) ? (global::System.Math.Truncate(num4 * (float)num3) + num5) : global::System.Math.Truncate(num4 * (float)num3));
				}
				else
				{
					num7 = global::System.Math.Ceiling((double)(num4 * (float)num3) + -0.5);
				}
			}
			else if ((((double)(num4 * (float)num3) != global::System.Math.Truncate(num4 * (float)num3)) ? ((double)(num4 * (float)num3) - global::System.Math.Truncate(num4 * (float)num3)) : (((double)(num4 * (float)num3) == 0.0) ? ((double)(num4 * (float)num3)) : ((!((double)(num4 * (float)num3) < 0.0)) ? 0.0 : -0.0))) == 0.5)
			{
				double num5 = 1.0;
				double num8 = global::System.Math.Truncate(num4 * (float)num3);
				num7 = (((((num8 != num8) ? 0L : ((!(num8 < 9.223372036854776E+18)) ? long.MaxValue : ((num8 > -9.223372036854776E+18) ? ((long)num8) : long.MinValue))) & 1L) != 0L) ? (global::System.Math.Truncate(num4 * (float)num3) + num5) : global::System.Math.Truncate(num4 * (float)num3));
			}
			else
			{
				num7 = global::System.Math.Floor((double)(num4 * (float)num3) + 0.5);
			}
			global::System.Text.StringBuilder stringBuilder6;
			if (isRelative)
			{
				global::System.Text.StringBuilder stringBuilder5 = _Buffer.Append(text);
				int num9;
				if (num7 == double.PositiveInfinity)
				{
					num9 = int.MinValue;
				}
				else
				{
					double num10 = num7;
					num9 = ((num10 == num10) ? ((!(num10 < 2147483648.0)) ? int.MaxValue : ((num10 > -2147483648.0) ? ((int)num10) : int.MinValue)) : 0);
				}
				int length;
				if (num9 > num3)
				{
					length = num3;
				}
				else
				{
					int num11;
					if (num7 == double.PositiveInfinity)
					{
						num11 = int.MinValue;
					}
					else
					{
						double num12 = num7;
						num11 = ((num12 == num12) ? ((!(num12 < 2147483648.0)) ? int.MaxValue : ((num12 > -2147483648.0) ? ((int)num12) : int.MinValue)) : 0);
					}
					int num13 = num11;
					int num14;
					if (num7 == double.PositiveInfinity)
					{
						num14 = 1;
					}
					else
					{
						double num15 = num7;
						num14 = (((uint)((num15 == num15) ? ((!(num15 < 2147483648.0)) ? int.MaxValue : ((num15 > -2147483648.0) ? ((int)num15) : int.MinValue)) : 0) >> 31 != 0) ? 1 : 0);
					}
					length = num13 & ~((byte)num14 << 31 >> 31);
				}
				stringBuilder6 = Append(changeValue, 0, length, options.richTextEnabled);
				if (options.scrambleMode != global::DG.Tweening.ScrambleMode.None)
				{
					char[] chars = ScrambledCharsToUse(options);
					global::System.Text.StringBuilder buffer4 = stringBuilder6;
					int num16 = num3;
					int num17;
					if (num7 == double.PositiveInfinity)
					{
						num17 = int.MinValue;
					}
					else
					{
						double num18 = num7;
						num17 = ((num18 == num18) ? ((!(num18 < 2147483648.0)) ? int.MaxValue : ((num18 > -2147483648.0) ? ((int)num18) : int.MinValue)) : 0);
					}
					int num19;
					if (num17 > num3)
					{
						num19 = num3;
					}
					else
					{
						int num20;
						if (num7 == double.PositiveInfinity)
						{
							num20 = int.MinValue;
						}
						else
						{
							double num21 = num7;
							num20 = ((num21 == num21) ? ((!(num21 < 2147483648.0)) ? int.MaxValue : ((num21 > -2147483648.0) ? ((int)num21) : int.MinValue)) : 0);
						}
						int num22 = num20;
						int num23;
						if (num7 == double.PositiveInfinity)
						{
							num23 = 1;
						}
						else
						{
							double num24 = num7;
							num23 = (((uint)((num24 == num24) ? ((!(num24 < 2147483648.0)) ? int.MaxValue : ((num24 > -2147483648.0) ? ((int)num24) : int.MinValue)) : 0) >> 31 != 0) ? 1 : 0);
						}
						num19 = num22 & ~((byte)num23 << 31 >> 31);
					}
					global::System.Text.StringBuilder stringBuilder7 = buffer4.AppendScrambledChars(num16 - num19, chars);
				}
			}
			else if (options.scrambleMode != global::DG.Tweening.ScrambleMode.None)
			{
				int num25;
				if (num7 == double.PositiveInfinity)
				{
					num25 = int.MinValue;
				}
				else
				{
					double num26 = num7;
					num25 = ((num26 == num26) ? ((!(num26 < 2147483648.0)) ? int.MaxValue : ((num26 > -2147483648.0) ? ((int)num26) : int.MinValue)) : 0);
				}
				int length2;
				if (num25 > num3)
				{
					length2 = num3;
				}
				else
				{
					int num27;
					if (num7 == double.PositiveInfinity)
					{
						num27 = int.MinValue;
					}
					else
					{
						double num28 = num7;
						num27 = ((num28 == num28) ? ((!(num28 < 2147483648.0)) ? int.MaxValue : ((num28 > -2147483648.0) ? ((int)num28) : int.MinValue)) : 0);
					}
					int num29 = num27;
					int num30;
					if (num7 == double.PositiveInfinity)
					{
						num30 = 1;
					}
					else
					{
						double num31 = num7;
						num30 = (((uint)((num31 == num31) ? ((!(num31 < 2147483648.0)) ? int.MaxValue : ((num31 > -2147483648.0) ? ((int)num31) : int.MinValue)) : 0) >> 31 != 0) ? 1 : 0);
					}
					length2 = num29 & ~((byte)num30 << 31 >> 31);
				}
				stringBuilder6 = Append(changeValue, 0, length2, options.richTextEnabled);
				char[] chars2 = ScrambledCharsToUse(options);
				global::System.Text.StringBuilder buffer5 = stringBuilder6;
				int num32 = num3;
				int num33;
				if (num7 == double.PositiveInfinity)
				{
					num33 = int.MinValue;
				}
				else
				{
					double num34 = num7;
					num33 = ((num34 == num34) ? ((!(num34 < 2147483648.0)) ? int.MaxValue : ((num34 > -2147483648.0) ? ((int)num34) : int.MinValue)) : 0);
				}
				int num35;
				if (num33 > num3)
				{
					num35 = num3;
				}
				else
				{
					int num36;
					if (num7 == double.PositiveInfinity)
					{
						num36 = int.MinValue;
					}
					else
					{
						double num37 = num7;
						num36 = ((num37 == num37) ? ((!(num37 < 2147483648.0)) ? int.MaxValue : ((num37 > -2147483648.0) ? ((int)num37) : int.MinValue)) : 0);
					}
					int num38 = num36;
					int num39;
					if (num7 == double.PositiveInfinity)
					{
						num39 = 1;
					}
					else
					{
						double num40 = num7;
						num39 = (((uint)((num40 == num40) ? ((!(num40 < 2147483648.0)) ? int.MaxValue : ((num40 > -2147483648.0) ? ((int)num40) : int.MinValue)) : 0) >> 31 != 0) ? 1 : 0);
					}
					num35 = num38 & ~((byte)num39 << 31 >> 31);
				}
				global::System.Text.StringBuilder stringBuilder8 = buffer5.AppendScrambledChars(num32 - num35, chars2);
			}
			else
			{
				int num49;
				if (num2 - num3 < 1)
				{
					int num41;
					if (num7 == double.PositiveInfinity)
					{
						num41 = int.MinValue;
					}
					else
					{
						double num42 = num7;
						num41 = ((num42 == num42) ? ((!(num42 < 2147483648.0)) ? int.MaxValue : ((num42 > -2147483648.0) ? ((int)num42) : int.MinValue)) : 0);
					}
					int num43;
					if (num41 > num3)
					{
						num43 = num3;
					}
					else
					{
						int num44;
						if (num7 == double.PositiveInfinity)
						{
							num44 = int.MinValue;
						}
						else
						{
							double num45 = num7;
							num44 = ((num45 == num45) ? ((!(num45 < 2147483648.0)) ? int.MaxValue : ((num45 > -2147483648.0) ? ((int)num45) : int.MinValue)) : 0);
						}
						int num46 = num44;
						int num47;
						if (num7 == double.PositiveInfinity)
						{
							num47 = 1;
						}
						else
						{
							double num48 = num7;
							num47 = (((uint)((num48 == num48) ? ((!(num48 < 2147483648.0)) ? int.MaxValue : ((num48 > -2147483648.0) ? ((int)num48) : int.MinValue)) : 0) >> 31 != 0) ? 1 : 0);
						}
						num43 = num46 & ~((byte)num47 << 31 >> 31);
					}
					num49 = num43;
				}
				else
				{
					int num50;
					if (num7 == double.PositiveInfinity)
					{
						num50 = int.MinValue;
					}
					else
					{
						double num51 = num7;
						num50 = ((num51 == num51) ? ((!(num51 < 2147483648.0)) ? int.MaxValue : ((num51 > -2147483648.0) ? ((int)num51) : int.MinValue)) : 0);
					}
					int num52;
					if (num50 > num3)
					{
						num52 = num3;
					}
					else
					{
						int num53;
						if (num7 == double.PositiveInfinity)
						{
							num53 = int.MinValue;
						}
						else
						{
							double num54 = num7;
							num53 = ((num54 == num54) ? ((!(num54 < 2147483648.0)) ? int.MaxValue : ((num54 > -2147483648.0) ? ((int)num54) : int.MinValue)) : 0);
						}
						int num55 = num53;
						int num56;
						if (num7 == double.PositiveInfinity)
						{
							num56 = 1;
						}
						else
						{
							double num57 = num7;
							num56 = (((uint)((num57 == num57) ? ((!(num57 < 2147483648.0)) ? int.MaxValue : ((num57 > -2147483648.0) ? ((int)num57) : int.MinValue)) : 0) >> 31 != 0) ? 1 : 0);
						}
						num52 = num55 & ~((byte)num56 << 31 >> 31);
					}
					int num58;
					if ((float)num52 / (float)num3 * (float)num2 == float.PositiveInfinity)
					{
						num58 = int.MinValue;
					}
					else
					{
						int num59;
						if (num7 == double.PositiveInfinity)
						{
							num59 = int.MinValue;
						}
						else
						{
							double num60 = num7;
							num59 = ((num60 == num60) ? ((!(num60 < 2147483648.0)) ? int.MaxValue : ((num60 > -2147483648.0) ? ((int)num60) : int.MinValue)) : 0);
						}
						int num61;
						if (num59 > num3)
						{
							num61 = num3;
						}
						else
						{
							int num62;
							if (num7 == double.PositiveInfinity)
							{
								num62 = int.MinValue;
							}
							else
							{
								double num63 = num7;
								num62 = ((num63 == num63) ? ((!(num63 < 2147483648.0)) ? int.MaxValue : ((num63 > -2147483648.0) ? ((int)num63) : int.MinValue)) : 0);
							}
							int num64 = num62;
							int num65;
							if (num7 == double.PositiveInfinity)
							{
								num65 = 1;
							}
							else
							{
								double num66 = num7;
								num65 = (((uint)((num66 == num66) ? ((!(num66 < 2147483648.0)) ? int.MaxValue : ((num66 > -2147483648.0) ? ((int)num66) : int.MinValue)) : 0) >> 31 != 0) ? 1 : 0);
							}
							num61 = num64 & ~((byte)num65 << 31 >> 31);
						}
						float num67 = (float)num61 / (float)num3 * (float)num2;
						num58 = ((num67 == num67) ? ((!(num67 < 2.1474836E+09f)) ? int.MaxValue : ((num67 > -2.1474836E+09f) ? ((int)num67) : int.MinValue)) : 0);
					}
					num49 = num58;
				}
				int num68;
				if (num7 == double.PositiveInfinity)
				{
					num68 = int.MinValue;
				}
				else
				{
					double num69 = num7;
					num68 = ((num69 == num69) ? ((!(num69 < 2147483648.0)) ? int.MaxValue : ((num69 > -2147483648.0) ? ((int)num69) : int.MinValue)) : 0);
				}
				int length3;
				if (num68 > num3)
				{
					length3 = num3;
				}
				else
				{
					int num70;
					if (num7 == double.PositiveInfinity)
					{
						num70 = int.MinValue;
					}
					else
					{
						double num71 = num7;
						num70 = ((num71 == num71) ? ((!(num71 < 2147483648.0)) ? int.MaxValue : ((num71 > -2147483648.0) ? ((int)num71) : int.MinValue)) : 0);
					}
					int num72 = num70;
					int num73;
					if (num7 == double.PositiveInfinity)
					{
						num73 = 1;
					}
					else
					{
						double num74 = num7;
						num73 = (((uint)((num74 == num74) ? ((!(num74 < 2147483648.0)) ? int.MaxValue : ((num74 > -2147483648.0) ? ((int)num74) : int.MinValue)) : 0) >> 31 != 0) ? 1 : 0);
					}
					length3 = num72 & ~((byte)num73 << 31 >> 31);
				}
				global::System.Text.StringBuilder stringBuilder9 = Append(changeValue, 0, length3, options.richTextEnabled);
				int num75 = num3;
				int num76;
				if (num7 == double.PositiveInfinity)
				{
					num76 = int.MinValue;
				}
				else
				{
					double num77 = num7;
					num76 = ((num77 == num77) ? ((!(num77 < 2147483648.0)) ? int.MaxValue : ((num77 > -2147483648.0) ? ((int)num77) : int.MinValue)) : 0);
				}
				int num78;
				if (num76 > num3)
				{
					num78 = num3;
				}
				else
				{
					int num79;
					if (num7 == double.PositiveInfinity)
					{
						num79 = int.MinValue;
					}
					else
					{
						double num80 = num7;
						num79 = ((num80 == num80) ? ((!(num80 < 2147483648.0)) ? int.MaxValue : ((num80 > -2147483648.0) ? ((int)num80) : int.MinValue)) : 0);
					}
					int num81 = num79;
					int num82;
					if (num7 == double.PositiveInfinity)
					{
						num82 = 1;
					}
					else
					{
						double num83 = num7;
						num82 = (((uint)((num83 == num83) ? ((!(num83 < 2147483648.0)) ? int.MaxValue : ((num83 > -2147483648.0) ? ((int)num83) : int.MinValue)) : 0) >> 31 != 0) ? 1 : 0);
					}
					num78 = num81 & ~((byte)num82 << 31 >> 31);
				}
				if (num75 > num78)
				{
					int num84;
					if (num7 == double.PositiveInfinity)
					{
						num84 = int.MinValue;
					}
					else
					{
						double num85 = num7;
						num84 = ((num85 == num85) ? ((!(num85 < 2147483648.0)) ? int.MaxValue : ((num85 > -2147483648.0) ? ((int)num85) : int.MinValue)) : 0);
					}
					int num86;
					if (num84 > num3)
					{
						num86 = num3;
					}
					else
					{
						int num87;
						if (num7 == double.PositiveInfinity)
						{
							num87 = int.MinValue;
						}
						else
						{
							double num88 = num7;
							num87 = ((num88 == num88) ? ((!(num88 < 2147483648.0)) ? int.MaxValue : ((num88 > -2147483648.0) ? ((int)num88) : int.MinValue)) : 0);
						}
						int num89 = num87;
						int num90;
						if (num7 == double.PositiveInfinity)
						{
							num90 = 1;
						}
						else
						{
							double num91 = num7;
							num90 = (((uint)((num91 == num91) ? ((!(num91 < 2147483648.0)) ? int.MaxValue : ((num91 > -2147483648.0) ? ((int)num91) : int.MinValue)) : 0) >> 31 != 0) ? 1 : 0);
						}
						num86 = num89 & ~((byte)num90 << 31 >> 31);
					}
					if (num86 < num2)
					{
						if (this == null)
						{
							throw new global::System.NullReferenceException();
						}
						string value = text;
						int num92;
						if (num7 == double.PositiveInfinity)
						{
							num92 = int.MinValue;
						}
						else
						{
							double num93 = num7;
							num92 = ((num93 == num93) ? ((!(num93 < 2147483648.0)) ? int.MaxValue : ((num93 > -2147483648.0) ? ((int)num93) : int.MinValue)) : 0);
						}
						int startIndex;
						if (num92 > num3)
						{
							startIndex = num3;
						}
						else
						{
							int num94;
							if (num7 == double.PositiveInfinity)
							{
								num94 = int.MinValue;
							}
							else
							{
								double num95 = num7;
								num94 = ((num95 == num95) ? ((!(num95 < 2147483648.0)) ? int.MaxValue : ((num95 > -2147483648.0) ? ((int)num95) : int.MinValue)) : 0);
							}
							int num96 = num94;
							int num97;
							if (num7 == double.PositiveInfinity)
							{
								num97 = 1;
							}
							else
							{
								double num98 = num7;
								num97 = (((uint)((num98 == num98) ? ((!(num98 < 2147483648.0)) ? int.MaxValue : ((num98 > -2147483648.0) ? ((int)num98) : int.MinValue)) : 0) >> 31 != 0) ? 1 : 0);
							}
							startIndex = num96 & ~((byte)num97 << 31 >> 31);
						}
						int num99 = num2 - num49;
						int num100 = (byte)((options.richTextEnabled ? 1 : 0) & 1) << 31 >> 31;
						int num101;
						if (num7 == double.PositiveInfinity)
						{
							num101 = int.MinValue;
						}
						else
						{
							double num102 = num7;
							num101 = ((num102 == num102) ? ((!(num102 < 2147483648.0)) ? int.MaxValue : ((num102 > -2147483648.0) ? ((int)num102) : int.MinValue)) : 0);
						}
						int num103;
						if (num101 > num3)
						{
							num103 = num3;
						}
						else
						{
							int num104;
							if (num7 == double.PositiveInfinity)
							{
								num104 = int.MinValue;
							}
							else
							{
								double num105 = num7;
								num104 = ((num105 == num105) ? ((!(num105 < 2147483648.0)) ? int.MaxValue : ((num105 > -2147483648.0) ? ((int)num105) : int.MinValue)) : 0);
							}
							int num106 = num104;
							int num107;
							if (num7 == double.PositiveInfinity)
							{
								num107 = 1;
							}
							else
							{
								double num108 = num7;
								num107 = (((uint)((num108 == num108) ? ((!(num108 < 2147483648.0)) ? int.MaxValue : ((num108 > -2147483648.0) ? ((int)num108) : int.MinValue)) : 0) >> 31 != 0) ? 1 : 0);
							}
							num103 = num106 & ~((byte)num107 << 31 >> 31);
						}
						global::System.Text.StringBuilder stringBuilder10 = Append(value, startIndex, num99 + (num100 & num103), options.richTextEnabled);
					}
				}
				stringBuilder6 = _Buffer;
			}
			setter(stringBuilder6.ToString());
		}

		private global::System.Text.StringBuilder Append(string value, int startIndex, int length, bool richTextEnabled)
		{
			if (richTextEnabled)
			{
				_OpenedTags.Clear();
				int length2 = value.Length;
				int num9;
				if (length >= 1)
				{
					int num = 0;
					bool flag = false;
					int num2 = startIndex;
					int num3 = length;
					while (true)
					{
						char c = value[num];
						if (c == '<')
						{
							char c2 = value[num + 1];
							global::System.Collections.Generic.List<char> openedTags = _OpenedTags;
							if ((num >= length2 + -1) | (c2 != '/'))
							{
								openedTags.Add((char)(((c2 != '#') ? c2 : 'c') & 0xFFFF));
							}
							else
							{
								openedTags.RemoveAt(openedTags.Count + -1);
							}
							global::System.Text.RegularExpressions.Match match = global::System.Text.RegularExpressions.Regex.Match(value.Substring(num), "<.*?(>)");
							if (!match.Success)
							{
								flag = num >= length2 + -1 || c2 != '/';
							}
							else
							{
								if (!flag && num < length2 + -1 && c2 == '/')
								{
									char c3 = value[num + 1];
									char[] array;
									if (c3 != 'c')
									{
										array = new char[1] { c3 };
									}
									else
									{
										array = new char[2];
										int num4 = array.Length;
										array[0] = '#';
										if (num4 == 1)
										{
											throw new global::System.IndexOutOfRangeException();
										}
										array[1] = 'c';
									}
									if (num + -1 >= 0)
									{
										int num5 = num;
										while (true)
										{
											if (value[num5 + -1] == '<' && value[num5] != '/' && global::System.Array.IndexOf(array, value[num5 + 1]) != -1)
											{
												global::System.Text.StringBuilder stringBuilder = _Buffer.Insert(0, value.Substring(num5 + -1, value.IndexOf('>', num5 + -1) - num5 + 2));
												break;
											}
											if (num5 + -2 < 0)
											{
												break;
											}
											num5 += -1;
										}
									}
								}
								global::System.Text.StringBuilder stringBuilder2 = _Buffer.Append(match.Value);
								int index = match.Groups[1].Index;
								int num6 = index + num;
								int num7 = index + 1 + num3;
								bool num8 = num >= length2 + -1 || c2 != '/';
								num2 = index + 1 + num2;
								flag = num8;
								num3 = num7;
								num = num6;
							}
						}
						else if (num >= num2)
						{
							global::System.Text.StringBuilder stringBuilder3 = _Buffer.Append(c);
						}
						if (num + 1 >= num3)
						{
							break;
						}
						num++;
					}
					num9 = num + 1;
				}
				else
				{
					num9 = 0;
				}
				if (_OpenedTags.Count >= 1 && num9 < length2 + -1)
				{
					while (true)
					{
						global::System.Collections.Generic.List<char> openedTags2 = _OpenedTags;
						if (openedTags2 == null)
						{
							throw new global::System.NullReferenceException();
						}
						if (num9 >= length2 + -1 || openedTags2.Count <= 0)
						{
							break;
						}
						global::System.Text.RegularExpressions.Match match2 = global::System.Text.RegularExpressions.Regex.Match(value.Substring(num9), "(</).*?>");
						if (!match2.Success)
						{
							break;
						}
						char c4 = match2.Value[2];
						global::System.Collections.Generic.List<char> openedTags3 = _OpenedTags;
						if (c4 == openedTags3[openedTags3.Count + -1])
						{
							global::System.Text.StringBuilder stringBuilder4 = _Buffer.Append(match2.Value);
							global::System.Collections.Generic.List<char> openedTags4 = _OpenedTags;
							openedTags4.RemoveAt(openedTags4.Count + -1);
						}
						num9 = match2.Value.Length + num9;
					}
				}
			}
			else
			{
				global::System.Text.StringBuilder stringBuilder5 = _Buffer.Append(value, startIndex, length);
			}
			return _Buffer;
		}

		private char[] ScrambledCharsToUse(global::DG.Tweening.Plugins.Options.StringOptions options)
		{
			if ((uint)(options.scrambleMode + -2) <= 3u)
			{
				return (options.scrambleMode + -2) switch
				{
					global::DG.Tweening.ScrambleMode.Lowercase => options.scrambledChars, 
					global::DG.Tweening.ScrambleMode.Uppercase => StringPluginExtensions.ScrambledCharsNumerals, 
					global::DG.Tweening.ScrambleMode.All => StringPluginExtensions.ScrambledCharsLowercase, 
					_ => StringPluginExtensions.ScrambledCharsUppercase, 
				};
			}
			return StringPluginExtensions.ScrambledCharsAll;
		}
	}
}
