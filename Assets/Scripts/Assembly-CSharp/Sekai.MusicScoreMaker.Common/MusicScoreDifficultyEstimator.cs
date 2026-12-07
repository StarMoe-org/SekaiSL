using System;
using JetBrains.Annotations;
using Sekai.MusicScoreMaker.Ingame.Models;

namespace Sekai.MusicScoreMaker.Common
{
	public static class MusicScoreDifficultyEstimator
	{
		private static readonly global::Sekai.MusicDifficulty[] Difficulties = new global::Sekai.MusicDifficulty[4]
		{
			global::Sekai.MusicDifficulty.easy,
			global::Sekai.MusicDifficulty.normal,
			global::Sekai.MusicDifficulty.hard,
			global::Sekai.MusicDifficulty.expert
		};

		public static global::Sekai.MusicDifficulty Estimate([global::JetBrains.Annotations.CanBeNullAttribute] global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerData musicScoreData, int durationSec)
		{
			if (musicScoreData != null)
			{
				return ResolveDifficulty(ranges: GetLevelDesignMaxValuesFromDuration(durationSec), totalCombo: global::Sekai.MusicScoreMaker.Ingame.Models.NoteAndComboCountInfo.Calculate(musicScoreData).TotalComboCount);
			}
			return global::Sekai.MusicDifficulty.easy;
		}

		public static int CalculateComboCountMinimum(int durationSec)
		{
			int levelDesignRangeStartNumerator = global::Sekai.ClientConfig.MusicScoreMaker.LevelDesignRangeStartNumerator;
			int levelDesignRangeStartDenominator = global::Sekai.ClientConfig.MusicScoreMaker.LevelDesignRangeStartDenominator;
			int levelDesignRangeStartOffset = global::Sekai.ClientConfig.MusicScoreMaker.LevelDesignRangeStartOffset;
			int comboCountMinimumValue = global::Sekai.ClientConfig.MusicScoreMaker.ComboCountMinimumValue;
			int val;
			if (global::System.Math.Ceiling((double)levelDesignRangeStartNumerator / (double)levelDesignRangeStartDenominator * (double)durationSec - (double)levelDesignRangeStartOffset) == double.PositiveInfinity)
			{
				val = int.MinValue;
			}
			else
			{
				double num = global::System.Math.Ceiling((double)levelDesignRangeStartNumerator / (double)levelDesignRangeStartDenominator * (double)durationSec - (double)levelDesignRangeStartOffset);
				val = ((num == num) ? ((!(num < 2147483648.0)) ? int.MaxValue : ((num > -2147483648.0) ? ((int)num) : int.MinValue)) : 0);
			}
			return global::System.Math.Max(val, comboCountMinimumValue);
		}

		public static int CalculateLevelDesignRangeEnd(int durationSec, int rangeStart)
		{
			int levelDesignRangeEndNumerator = global::Sekai.ClientConfig.MusicScoreMaker.LevelDesignRangeEndNumerator;
			int levelDesignRangeEndDenominator = global::Sekai.ClientConfig.MusicScoreMaker.LevelDesignRangeEndDenominator;
			int levelDesignRangeEndOffset = global::Sekai.ClientConfig.MusicScoreMaker.LevelDesignRangeEndOffset;
			int num;
			if (global::System.Math.Ceiling((double)levelDesignRangeEndNumerator / (double)levelDesignRangeEndDenominator * (double)durationSec - (double)levelDesignRangeEndOffset) == double.PositiveInfinity)
			{
				num = int.MinValue;
			}
			else
			{
				double num2 = global::System.Math.Ceiling((double)levelDesignRangeEndNumerator / (double)levelDesignRangeEndDenominator * (double)durationSec - (double)levelDesignRangeEndOffset);
				num = ((num2 == num2) ? ((!(num2 < 2147483648.0)) ? int.MaxValue : ((num2 > -2147483648.0) ? ((int)num2) : int.MinValue)) : 0);
			}
			int result;
			if (num > rangeStart)
			{
				if (global::System.Math.Ceiling((double)levelDesignRangeEndNumerator / (double)levelDesignRangeEndDenominator * (double)durationSec - (double)levelDesignRangeEndOffset) == double.PositiveInfinity)
				{
					result = int.MinValue;
				}
				else
				{
					double num3 = global::System.Math.Ceiling((double)levelDesignRangeEndNumerator / (double)levelDesignRangeEndDenominator * (double)durationSec - (double)levelDesignRangeEndOffset);
					result = ((num3 == num3) ? ((!(num3 < 2147483648.0)) ? int.MaxValue : ((num3 > -2147483648.0) ? ((int)num3) : int.MinValue)) : 0);
				}
			}
			else
			{
				result = rangeStart + 1;
			}
			return result;
		}

		public static int[] GetLevelDesignMaxValuesFromDuration(int durationSec)
		{
			int num = CalculateComboCountMinimum(durationSec);
			int end = CalculateLevelDesignRangeEnd(durationSec, num);
			decimal ratio = decimal.Round((decimal)global::Sekai.ClientConfig.MusicScoreMaker.LevelDesignRatioEasy, 2);
			decimal ratio2 = decimal.Round((decimal)global::Sekai.ClientConfig.MusicScoreMaker.LevelDesignRatioNormal, 2);
			decimal ratio3 = decimal.Round((decimal)global::Sekai.ClientConfig.MusicScoreMaker.LevelDesignRatioHard, 2);
			decimal ratio4 = decimal.Round((decimal)global::Sekai.ClientConfig.MusicScoreMaker.LevelDesignRatioExpert, 2);
			int num2 = IndexRowByRatio(num, end, ratio);
			int num3 = IndexRowByRatio(num, end, ratio2);
			int num4 = IndexRowByRatio(num, end, ratio3);
			int num5 = IndexRowByRatio(num, end, ratio4);
			int[] array = new int[4];
			int num6 = array.Length;
			array[0] = num2;
			array[1] = num3;
			array[2] = num4;
			array[3] = num5;
			return array;
		}

		private static int IndexRowByRatio(int start, int end, decimal ratio)
		{
			if (end - start + 1 < 1)
			{
				return start;
			}
			return start + (int)decimal.Ceiling(ratio * (decimal)(end - start + 1)) + -1;
		}

		private static global::Sekai.MusicDifficulty ResolveDifficulty(int totalCombo, int[] ranges)
		{
			if (totalCombo >= 1)
			{
				int num = 0;
				long num2 = 0L;
				while (num < Difficulties.Length)
				{
					if (ranges[(nint)num2] < totalCombo)
					{
						num2 = (uint)(num + 1);
						num++;
						continue;
					}
					return Difficulties[(nint)num2];
				}
				return global::Sekai.MusicDifficulty.master;
			}
			return global::Sekai.MusicDifficulty.easy;
		}
	}
}
