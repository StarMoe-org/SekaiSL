using System;
using CP;
using CP.Easing;
using Sekai.Core.Live;
using UnityEngine;

namespace Sekai
{
	public class ScoreView : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.SpriteRenderer scoreGauge;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.SpriteRenderer rankSpriteRenderer;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Sprite[] rankSprites;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.SpriteRenderer rankTextSpriteRenderer;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Transform gaugeRankS;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Transform gaugeRankA;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Transform gaugeRankB;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Transform gaugeRankC;

		[global::UnityEngine.SerializeField]
		private NumberView number;

		[global::UnityEngine.SerializeField]
		private NumberView outlineNumber;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Transform addScoreRoot;

		[global::UnityEngine.SerializeField]
		private NumberView addScoreNumber;

		[global::UnityEngine.SerializeField]
		private NumberView addScoreOutlineNumber;

		private int lastScoreRank;

		private global::CP.Tween[] tweens;

		private global::CP.TweenFloat.ValueChangeCallback updateAlphaCallback;

		private global::CP.Tween.Callback hideCallback;

		private global::Sekai.Core.Live.ScoreGaugeCalculator scoreGaugeCalculator;

		private global::UnityEngine.Vector2 scoreGaugeSizeCache = new global::UnityEngine.Vector2
		{
			x = 5.648148f,
			y = 0.2222222f
		};

		private bool inverseScale;

		public void Setup(LiveMusicData musicData)
		{
			scoreGaugeSizeCache = scoreGauge.size;
			SetupGaugeRankPosition(gaugeRankS, global::Sekai.Core.Live.ScoreGaugeCalculator.RankRateS);
			SetupGaugeRankPosition(gaugeRankA, global::Sekai.Core.Live.ScoreGaugeCalculator.RankRateA);
			SetupGaugeRankPosition(gaugeRankB, global::Sekai.Core.Live.ScoreGaugeCalculator.RankRateB);
			SetupGaugeRankPosition(gaugeRankC, global::Sekai.Core.Live.ScoreGaugeCalculator.RankRateC);
			scoreGaugeCalculator = global::Sekai.Core.Live.ScoreGaugeCalculator.Create(musicData.Score);
			inverseScale = addScoreRoot.localScale.y < 0f;
			updateAlphaCallback = (float alpha) =>
			{
				UpdateAddNumberAlpha(alpha);
			};
			hideCallback = () =>
			{
				addScoreRoot.localScale = global::UnityEngine.Vector3.zero;
			};
			CreateAddScoreAnimation();
			Clear();
		}

		public void ChangeScoreCalculator(global::Sekai.Core.Live.ScoreGaugeCalculator newCalculator)
		{
			scoreGaugeCalculator = newCalculator;
		}

		public void SetupScore(global::Sekai.Core.Live.LiveScore score)
		{
			global::Sekai.Core.Live.LiveScore score2 = score;
			UpdateScore(ref score2, 0);
		}

		private void SetupGaugeRankPosition(global::UnityEngine.Transform t, float value)
		{
			global::UnityEngine.Vector3 localPosition = scoreGauge.transform.localPosition;
			float x = scoreGaugeSizeCache.x;
			global::UnityEngine.Vector3 localPosition2 = t.localPosition;
			global::UnityEngine.Vector3 localPosition3 = default;
			float x2 = localPosition.x;
			float num4;
			if (!(value < 0f))
			{
				float num = 1f;
				uint num2 = (uint)global::System.BitConverter.SingleToInt32Bits(value);
				uint num3 = (uint)global::System.BitConverter.SingleToInt32Bits(num);
				num4 = ((value == num) ? global::System.BitConverter.Int32BitsToSingle((int)(num2 | num3)) : (((num2 & 0x7FFFFFFF) > 2139095040 && (num2 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num2 | 0x400000)) : (((num3 & 0x7FFFFFFF) > 2139095040 && (num3 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num3 | 0x400000)) : (((num2 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num2 | 0x400000)) : (((num3 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num3 | 0x400000)) : ((!(value < num)) ? num : value))))));
			}
			else
			{
				num4 = 0f;
			}
			localPosition3.x = x2 + num4 * (localPosition.x + x - localPosition.x);
			localPosition3.y = localPosition2.y;
			localPosition3.z = localPosition2.z;
			t.localPosition = localPosition3;
		}

		public void Clear()
		{
			global::UnityEngine.SpriteRenderer spriteRenderer = scoreGauge;
			lastScoreRank = -1;
			float y = scoreGaugeSizeCache.y;
			spriteRenderer.size = new global::UnityEngine.Vector2
			{
				y = y
			};
			rankSpriteRenderer.sprite = null;
			number.Setup("#ffffff", "#CCCCEE");
			outlineNumber.Setup("#444466", "#444466");
			addScoreNumber.Setup("#ffffff");
			addScoreOutlineNumber.Setup("#444466");
			addScoreRoot.localScale = global::UnityEngine.Vector3.zero;
		}

		public float CalculateGaugeProgress(global::Sekai.Core.Live.LiveScore score)
		{
			return scoreGaugeCalculator.CalculateGaugeProgress(score.totalScore);
		}

		public void UpdateScore(ref global::Sekai.Core.Live.LiveScore score, int addScore)
		{
			float num = scoreGaugeCalculator.CalculateGaugeProgress(score.totalScore);
			global::UnityEngine.SpriteRenderer spriteRenderer = scoreGauge;
			float x = scoreGaugeSizeCache.x;
			float y = scoreGaugeSizeCache.y;
			spriteRenderer.size = new global::UnityEngine.Vector2
			{
				x = (((uint)(global::System.BitConverter.SingleToInt32Bits(num) & 0x7FFFFFFF) <= 2139095040u) ? num : 0f) * x,
				y = y
			};
			number.UpdateNumber(score.totalScore);
			outlineNumber.UpdateNumber(score.totalScore);
			ScoreRank rank = score.rank;
			if (lastScoreRank != (int)rank)
			{
				global::UnityEngine.Sprite[] array = rankSprites;
				int num2 = array.Length;
				rankSpriteRenderer.sprite = (((int)rank >= num2) ? null : array[(int)rank]);
				rankTextSpriteRenderer.color = ColorUtility.GetScoreRankColor((int)rank);
				lastScoreRank = (int)rank;
			}
			if (addScore >= 1)
			{
				addScoreRoot.localScale = global::UnityEngine.Vector3.one;
				if (inverseScale)
				{
					global::UnityEngine.Vector3 localScale = addScoreRoot.localScale;
					addScoreRoot.localScale = new global::UnityEngine.Vector3
					{
						x = localScale.x,
						y = -1f,
						z = localScale.z
					};
				}
				global::CP.Tween[] array2 = tweens;
				int num3 = 0;
				long num4 = 0L;
				while (num3 < array2.Length)
				{
					array2[(nint)num4].Start();
					array2 = tweens;
					num3++;
					num4++;
				}
				addScoreNumber.UpdateNumber(addScore);
				addScoreOutlineNumber.UpdateNumber(addScore);
			}
		}

		private void CreateAddScoreAnimation()
		{
			global::UnityEngine.Vector3 localPosition = addScoreRoot.localPosition;
			global::CP.Tween[] array = new global::CP.Tween[3]
			{
				new global::CP.TweenMove(addScoreRoot).Move(new global::UnityEngine.Vector3
				{
					x = -0.5f,
					y = localPosition.y,
					z = localPosition.z
				}, new global::UnityEngine.Vector3
				{
					y = localPosition.y,
					z = localPosition.z
				}, 0.2f, 0f, global::CP.Easing.EasingFunction.Quad, global::CP.Easing.EasingMode.EaseOut, autoStart: false),
				new global::CP.TweenFloat(0f, 1f, 0.2f, updateAlphaCallback).SetEasing(global::CP.Easing.EasingFunction.Quad, global::CP.Easing.EasingMode.EaseOut),
				null
			};
			global::CP.DelayCall delayCall = new global::CP.DelayCall(0.5f, hideCallback);
			if (delayCall != null)
			{
				array[2] = delayCall;
				tweens = array;
			}
			else
			{
				array[2] = delayCall;
				tweens = array;
			}
		}

		private void UpdateAddNumberAlpha(float alpha)
		{
			addScoreNumber.UpdateAlpha(alpha);
			addScoreOutlineNumber.UpdateAlpha(alpha);
		}
	}
}
