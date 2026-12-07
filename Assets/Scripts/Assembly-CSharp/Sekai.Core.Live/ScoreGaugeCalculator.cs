using System;
using System.Collections.Generic;

namespace Sekai.Core.Live
{
	public class ScoreGaugeCalculator
	{
		public static readonly float RankRateS = 0.9f;

		public static readonly float RankRateA = 0.75f;

		public static readonly float RankRateB = 0.6f;

		public static readonly float RankRateC = 0.45f;

		private global::System.Collections.Generic.List<global::System.Collections.Generic.KeyValuePair<int, float>> gaugeValues;

		public static ScoreGaugeCalculator Create(global::Sekai.MasterPlayLevelScore score)
		{
			return Create(score.s, score.a, score.b, score.c);
		}

		public static ScoreGaugeCalculator Create(int totalScore)
		{
			float rankRateS = RankRateS;
			float rankRateA = RankRateA;
			float rankRateB = RankRateB;
			float rankRateC = RankRateC;
			int s;
			if ((float)global::System.Math.Floor(rankRateS * (float)totalScore) == float.PositiveInfinity)
			{
				s = int.MinValue;
			}
			else
			{
				float num = (float)global::System.Math.Floor(rankRateS * (float)totalScore);
				s = ((num == num) ? ((!(num < 2.1474836E+09f)) ? int.MaxValue : ((num > -2.1474836E+09f) ? ((int)num) : int.MinValue)) : 0);
			}
			int a;
			if ((float)global::System.Math.Floor(rankRateA * (float)totalScore) == float.PositiveInfinity)
			{
				a = int.MinValue;
			}
			else
			{
				float num2 = (float)global::System.Math.Floor(rankRateA * (float)totalScore);
				a = ((num2 == num2) ? ((!(num2 < 2.1474836E+09f)) ? int.MaxValue : ((num2 > -2.1474836E+09f) ? ((int)num2) : int.MinValue)) : 0);
			}
			int b;
			if ((float)global::System.Math.Floor(rankRateB * (float)totalScore) == float.PositiveInfinity)
			{
				b = int.MinValue;
			}
			else
			{
				float num3 = (float)global::System.Math.Floor(rankRateB * (float)totalScore);
				b = ((num3 == num3) ? ((!(num3 < 2.1474836E+09f)) ? int.MaxValue : ((num3 > -2.1474836E+09f) ? ((int)num3) : int.MinValue)) : 0);
			}
			int c;
			if ((float)global::System.Math.Floor(rankRateC * (float)totalScore) == float.PositiveInfinity)
			{
				c = int.MinValue;
			}
			else
			{
				float num4 = (float)global::System.Math.Floor(rankRateC * (float)totalScore);
				c = ((num4 == num4) ? ((!(num4 < 2.1474836E+09f)) ? int.MaxValue : ((num4 > -2.1474836E+09f) ? ((int)num4) : int.MinValue)) : 0);
			}
			return Create(s, a, b, c);
		}

		public static ScoreGaugeCalculator Create(int s, int a, int b, int c)
		{
			ScoreGaugeCalculator scoreGaugeCalculator = new ScoreGaugeCalculator();
			scoreGaugeCalculator.gaugeValues = new global::System.Collections.Generic.List<global::System.Collections.Generic.KeyValuePair<int, float>>();
			global::System.Collections.Generic.List<global::System.Collections.Generic.KeyValuePair<int, float>> list = scoreGaugeCalculator.gaugeValues;
			global::System.Collections.Generic.KeyValuePair<int, float> keyValuePair = default;
			list.Add(new global::System.Collections.Generic.KeyValuePair<int, float>(0, 0f));
			global::System.Collections.Generic.List<global::System.Collections.Generic.KeyValuePair<int, float>> list2 = scoreGaugeCalculator.gaugeValues;
			float rankRateC = RankRateC;
			global::System.Collections.Generic.KeyValuePair<int, float> keyValuePair2 = default;
			list2.Add(new global::System.Collections.Generic.KeyValuePair<int, float>(c, rankRateC));
			global::System.Collections.Generic.List<global::System.Collections.Generic.KeyValuePair<int, float>> list3 = scoreGaugeCalculator.gaugeValues;
			float rankRateB = RankRateB;
			global::System.Collections.Generic.KeyValuePair<int, float> keyValuePair3 = default;
			list3.Add(new global::System.Collections.Generic.KeyValuePair<int, float>(b, rankRateB));
			global::System.Collections.Generic.List<global::System.Collections.Generic.KeyValuePair<int, float>> list4 = scoreGaugeCalculator.gaugeValues;
			float rankRateA = RankRateA;
			global::System.Collections.Generic.KeyValuePair<int, float> keyValuePair4 = default;
			list4.Add(new global::System.Collections.Generic.KeyValuePair<int, float>(a, rankRateA));
			global::System.Collections.Generic.List<global::System.Collections.Generic.KeyValuePair<int, float>> list5 = scoreGaugeCalculator.gaugeValues;
			float rankRateS = RankRateS;
			global::System.Collections.Generic.KeyValuePair<int, float> keyValuePair5 = default;
			list5.Add(new global::System.Collections.Generic.KeyValuePair<int, float>(s, rankRateS));
			return scoreGaugeCalculator;
		}

		public static global::Sekai.ScoreRank GetScoreRank(global::Sekai.MasterPlayLevelScore masterPlayLevelScore, int score)
		{
			if (masterPlayLevelScore.s > score)
			{
				if (masterPlayLevelScore.a > score)
				{
					if (masterPlayLevelScore.b > score)
					{
						return (masterPlayLevelScore.c > score) ? global::Sekai.ScoreRank.D : global::Sekai.ScoreRank.C;
					}
					return global::Sekai.ScoreRank.B;
				}
				return global::Sekai.ScoreRank.A;
			}
			return global::Sekai.ScoreRank.S;
		}

		public float CalculateGaugeProgress(int score)
		{
			global::System.Collections.Generic.List<global::System.Collections.Generic.KeyValuePair<int, float>> list = gaugeValues;
			int num = 0;
			global::System.Collections.Generic.KeyValuePair<int, float> keyValuePair;
			global::System.Collections.Generic.KeyValuePair<int, float> keyValuePair2;
			while (true)
			{
				if (num >= list.Count + -1)
				{
					return 0f;
				}
				keyValuePair = list[num];
				keyValuePair2 = gaugeValues[num + 1];
				if (keyValuePair2.Key > score)
				{
					break;
				}
				list = gaugeValues;
				if (num == list.Count + -2)
				{
					break;
				}
				num++;
			}
			if (((float)score - (float)keyValuePair.Key) / ((float)keyValuePair2.Key - (float)keyValuePair.Key) * (keyValuePair2.Value - keyValuePair.Value) + keyValuePair.Value < 0f)
			{
				return 0f;
			}
			float num2 = ((float)score - (float)keyValuePair.Key) / ((float)keyValuePair2.Key - (float)keyValuePair.Key) * (keyValuePair2.Value - keyValuePair.Value) + keyValuePair.Value;
			float num3 = 1f;
			float num4 = num2;
			uint num5 = (uint)global::System.BitConverter.SingleToInt32Bits(num4);
			uint num6 = (uint)global::System.BitConverter.SingleToInt32Bits(num3);
			return (num4 == num3) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | num6)) : (((num5 & 0x7FFFFFFF) > 2139095040 && (num5 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : (((num6 & 0x7FFFFFFF) > 2139095040 && (num6 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : (((num5 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : (((num6 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : ((!(num4 < num3)) ? num3 : num4)))));
		}

		public float[] CalculateMultiGaugeProgress(LiveScore[] scoreArray)
		{
			float[] array = new float[scoreArray.Length];
			int num = scoreArray.Length;
			int num4;
			if (num >= 1)
			{
				long num2 = 0L;
				int num3 = 0;
				int totalScore;
				while (true)
				{
					totalScore = scoreArray[(nint)num2].totalScore;
					if (num2 + 1L >= num)
					{
						break;
					}
					num2++;
					num3 = totalScore + num3;
				}
				num4 = totalScore + num3;
			}
			else
			{
				num4 = 0;
			}
			float num5 = CalculateGaugeProgress(num4);
			int num6 = scoreArray.Length;
			if (num6 >= 1)
			{
				long num7 = 0L;
				while (true)
				{
					float num8 = ((num4 >= 1) ? ((float)scoreArray[(nint)num7].totalScore / (float)num4) : 0f);
					nint num9 = (nint)num7;
					float num15;
					if (!(num5 * num8 < 0f))
					{
						float num10 = num5 * num8;
						float num11 = 1f;
						float num12 = num10;
						uint num13 = (uint)global::System.BitConverter.SingleToInt32Bits(num12);
						uint num14 = (uint)global::System.BitConverter.SingleToInt32Bits(num11);
						num15 = ((num12 == num11) ? global::System.BitConverter.Int32BitsToSingle((int)(num13 | num14)) : (((num13 & 0x7FFFFFFF) > 2139095040 && (num13 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num13 | 0x400000)) : (((num14 & 0x7FFFFFFF) > 2139095040 && (num14 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num14 | 0x400000)) : (((num13 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num13 | 0x400000)) : (((num14 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num14 | 0x400000)) : ((!(num12 < num11)) ? num11 : num12))))));
					}
					else
					{
						num15 = 0f;
					}
					array[num9] = num15;
					if (num7 + 1L >= num6)
					{
						break;
					}
					num7++;
				}
				return array;
			}
			return array;
		}

		public float[] CalculateMultiGaugeProgress(int[] scoreArray)
		{
			float[] array = new float[scoreArray.Length];
			int num = scoreArray.Length;
			int num5;
			if (num >= 1)
			{
				long num2 = 0L;
				int num3 = 0;
				int num4;
				while (true)
				{
					num4 = scoreArray[(nint)num2];
					if (num2 + 1L >= num)
					{
						break;
					}
					num2++;
					num3 = num4 + num3;
				}
				num5 = num4 + num3;
			}
			else
			{
				num5 = 0;
			}
			float num6 = CalculateGaugeProgress(num5);
			int num7 = scoreArray.Length;
			if (num7 >= 1)
			{
				long num8 = 0L;
				while (true)
				{
					float num9 = ((num5 >= 1) ? ((float)scoreArray[(nint)num8] / (float)num5) : 0f);
					nint num10 = (nint)num8;
					float num16;
					if (!(num6 * num9 < 0f))
					{
						float num11 = num6 * num9;
						float num12 = 1f;
						float num13 = num11;
						uint num14 = (uint)global::System.BitConverter.SingleToInt32Bits(num13);
						uint num15 = (uint)global::System.BitConverter.SingleToInt32Bits(num12);
						num16 = ((num13 == num12) ? global::System.BitConverter.Int32BitsToSingle((int)(num14 | num15)) : (((num14 & 0x7FFFFFFF) > 2139095040 && (num14 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num14 | 0x400000)) : (((num15 & 0x7FFFFFFF) > 2139095040 && (num15 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num15 | 0x400000)) : (((num14 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num14 | 0x400000)) : (((num15 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num15 | 0x400000)) : ((!(num13 < num12)) ? num12 : num13))))));
					}
					else
					{
						num16 = 0f;
					}
					array[num10] = num16;
					if (num8 + 1L >= num7)
					{
						break;
					}
					num8++;
				}
				return array;
			}
			return array;
		}
	}
}
