using System;
using System.Collections;
using CP;
using CP.Easing;
using DG.Tweening;
using UnityEngine;

namespace Sekai
{
	public class AreaExpRankExpElement : AreaExpElementBase
	{
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.AnimationCurve startTweenCurve;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.AnimationCurve baseTweenCurve;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.AnimationCurve absoluteCurve;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.ParticleSystem starParticle;

		private global::UnityEngine.RectTransform rectTransform;

		private global::UnityEngine.RectTransform targetRectTransform;

		private global::UnityEngine.MonoBehaviour executor;

		public void Setup(int exp, global::UnityEngine.Vector3 startPosition, global::UnityEngine.RectTransform targetRectTransform, global::UnityEngine.MonoBehaviour executor)
		{
			this.executor = executor;
			if (exp >= 1)
			{
				SetupExp(exp);
			}
			else
			{
				CloseExpForce(null);
			}
			gameObject.SetActive(value: false);
			this.targetRectTransform = targetRectTransform;
			rectTransform = GetComponent<global::UnityEngine.RectTransform>();
			rectTransform.localScale = global::UnityEngine.Vector3.zero;
			transform.position = startPosition;
		}

		public void Show(global::System.Action onFinished)
		{
			executor.StartCoroutine(PlayCore(onFinished));
		}

		private global::System.Collections.IEnumerator PlayCore(global::System.Action onFinished)
		{
			gameObject.SetActive(value: true);
			this.rectTransform.DOScale(1f, 0.2f).OnComplete(() =>
			{
				OpenExp(null);
			});
			uint seId = global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.PlaySE("SE_COUNTUP");
			float time = 0f;
			float allTime = 0f;
			float targetTime = 0.5f;
			global::UnityEngine.Vector2 startPos = this.rectTransform.anchoredPosition;
			global::UnityEngine.Vector2 targetPos = startPos;
			int num = UnityEngine.Random.Range(-160, 160);
			int num2 = UnityEngine.Random.Range(0, 128);
			_ = this.rectTransform.anchoredPosition;
			global::UnityEngine.Vector2 vector = targetPos;
			targetPos = new global::UnityEngine.Vector2
			{
				x = vector.x + (float)num,
				y = vector.y + (float)(0 - num2)
			};
			while (true)
			{
				float num3 = time;
				float num4 = targetTime;
				if (!(num3 < num4))
				{
					break;
				}
				float num5 = startTweenCurve.Evaluate(num3 / num4);
				global::UnityEngine.RectTransform rectTransform = this.rectTransform;
				global::UnityEngine.Vector2 vector2 = startPos;
				global::UnityEngine.Vector2 vector3 = targetPos;
				global::UnityEngine.Vector2 anchoredPosition = default;
				float x = vector2.x;
				float num6 = vector3.x - vector2.x;
				float num11;
				if (!(num5 < 0f))
				{
					float num7 = 1f;
					float num8 = num5;
					uint num9 = (uint)global::System.BitConverter.SingleToInt32Bits(num8);
					uint num10 = (uint)global::System.BitConverter.SingleToInt32Bits(num7);
					num11 = ((num8 == num7) ? global::System.BitConverter.Int32BitsToSingle((int)(num9 | num10)) : (((num9 & 0x7FFFFFFF) > 2139095040 && (num9 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num9 | 0x400000)) : (((num10 & 0x7FFFFFFF) > 2139095040 && (num10 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num10 | 0x400000)) : (((num9 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num9 | 0x400000)) : (((num10 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num10 | 0x400000)) : ((!(num8 < num7)) ? num7 : num8))))));
				}
				else
				{
					num11 = 0f;
				}
				anchoredPosition.x = x + num6 * num11;
				float y = vector2.y;
				float num12 = vector3.y - vector2.y;
				float num17;
				if (!(num5 < 0f))
				{
					float num13 = 1f;
					float num14 = num5;
					uint num15 = (uint)global::System.BitConverter.SingleToInt32Bits(num14);
					uint num16 = (uint)global::System.BitConverter.SingleToInt32Bits(num13);
					num17 = ((num14 == num13) ? global::System.BitConverter.Int32BitsToSingle((int)(num15 | num16)) : (((num15 & 0x7FFFFFFF) > 2139095040 && (num15 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num15 | 0x400000)) : (((num16 & 0x7FFFFFFF) > 2139095040 && (num16 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num16 | 0x400000)) : (((num15 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num15 | 0x400000)) : (((num16 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num16 | 0x400000)) : ((!(num14 < num13)) ? num13 : num14))))));
				}
				else
				{
					num17 = 0f;
				}
				anchoredPosition.y = y + num12 * num17;
				rectTransform.anchoredPosition = anchoredPosition;
				float num18 = allTime;
				float deltaTime = global::UnityEngine.Time.deltaTime;
				float num19 = time;
				allTime = num18 + deltaTime;
				time = num19 + global::UnityEngine.Time.deltaTime;
				yield return null;
			}
			global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.StopSE(seId);
			time = 0f;
			targetTime = 0.75f;
			startPos = this.rectTransform.anchoredPosition;
			global::UnityEngine.Vector2 anchoredPosition2 = targetRectTransform.anchoredPosition;
			targetPos = anchoredPosition2;
			float x2 = expBarSizeTarget.x;
			targetPos.x = anchoredPosition2.x - (x2 + -36f);
			_ = this.rectTransform.anchoredPosition;
			while (true)
			{
				float num20 = time;
				float num21 = targetTime;
				if (!(num20 < num21))
				{
					break;
				}
				float num22 = baseTweenCurve.Evaluate(num20 / num21);
				global::UnityEngine.RectTransform rectTransform2 = this.rectTransform;
				global::UnityEngine.Vector2 vector4 = startPos;
				global::UnityEngine.Vector2 vector5 = targetPos;
				global::UnityEngine.Vector2 anchoredPosition3 = default;
				float x3 = vector4.x;
				float num23 = vector5.x - vector4.x;
				float num28;
				if (!(num22 < 0f))
				{
					float num24 = 1f;
					float num25 = num22;
					uint num26 = (uint)global::System.BitConverter.SingleToInt32Bits(num25);
					uint num27 = (uint)global::System.BitConverter.SingleToInt32Bits(num24);
					num28 = ((num25 == num24) ? global::System.BitConverter.Int32BitsToSingle((int)(num26 | num27)) : (((num26 & 0x7FFFFFFF) > 2139095040 && (num26 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num26 | 0x400000)) : (((num27 & 0x7FFFFFFF) > 2139095040 && (num27 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num27 | 0x400000)) : (((num26 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num26 | 0x400000)) : (((num27 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num27 | 0x400000)) : ((!(num25 < num24)) ? num24 : num25))))));
				}
				else
				{
					num28 = 0f;
				}
				anchoredPosition3.x = x3 + num23 * num28;
				float y2 = vector4.y;
				float num29 = vector5.y - vector4.y;
				float num34;
				if (!(num22 < 0f))
				{
					float num30 = 1f;
					float num31 = num22;
					uint num32 = (uint)global::System.BitConverter.SingleToInt32Bits(num31);
					uint num33 = (uint)global::System.BitConverter.SingleToInt32Bits(num30);
					num34 = ((num31 == num30) ? global::System.BitConverter.Int32BitsToSingle((int)(num32 | num33)) : (((num32 & 0x7FFFFFFF) > 2139095040 && (num32 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num32 | 0x400000)) : (((num33 & 0x7FFFFFFF) > 2139095040 && (num33 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num33 | 0x400000)) : (((num32 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num32 | 0x400000)) : (((num33 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num33 | 0x400000)) : ((!(num31 < num30)) ? num30 : num31))))));
				}
				else
				{
					num34 = 0f;
				}
				anchoredPosition3.y = y2 + num29 * num34;
				rectTransform2.anchoredPosition = anchoredPosition3;
				float num35 = time;
				float deltaTime2 = global::UnityEngine.Time.deltaTime;
				float num36 = allTime;
				time = num35 + deltaTime2;
				allTime = num36 + global::UnityEngine.Time.deltaTime;
				yield return null;
			}
			global::CP.SystemUtility.SafeCallback(onFinished);
		}

		private float GetContentWidth()
		{
			return expBarSizeTarget.x + -36f;
		}

		public void PlayAddExpAnimation(global::UnityEngine.Vector2 targetPosition, global::System.Action onFinished)
		{
			CloseExp(() =>
			{
				AreaExpRankExpElement areaExpRankExpElement = this;
				areaExpRankExpElement.StartCoroutine(areaExpRankExpElement.AddExpAnimation(targetPosition, onFinished));
			});
		}

		private global::System.Collections.IEnumerator AddExpAnimation(global::UnityEngine.Vector2 targetPosition, global::System.Action onFinished)
		{
			this.rectTransform.DOScale(0f, 0.25f).SetEase(global::DG.Tweening.Ease.InSine);
			starParticle.Stop();
			float time = 0f;
			float targetTime = 0.25f;
			global::UnityEngine.Vector2 basePos = this.rectTransform.anchoredPosition;
			_ = this.rectTransform.anchoredPosition;
			while (true)
			{
				float num = time;
				float num2 = targetTime;
				if (!(num < num2))
				{
					break;
				}
				float num3 = global::CP.Easing.Quad.EaseOut(num / num2);
				global::UnityEngine.AnimationCurve animationCurve = absoluteCurve;
				float x = basePos.x;
				float y = basePos.y;
				float x2 = targetPosition.x;
				float y2 = targetPosition.y;
				float num4 = animationCurve.Evaluate(num3);
				global::UnityEngine.RectTransform rectTransform = this.rectTransform;
				global::UnityEngine.Vector2 anchoredPosition = default;
				float num5 = x2 - x;
				float num10;
				if (!(num3 < 0f))
				{
					float num6 = 1f;
					float num7 = num3;
					uint num8 = (uint)global::System.BitConverter.SingleToInt32Bits(num7);
					uint num9 = (uint)global::System.BitConverter.SingleToInt32Bits(num6);
					num10 = ((num7 == num6) ? global::System.BitConverter.Int32BitsToSingle((int)(num8 | num9)) : (((num8 & 0x7FFFFFFF) > 2139095040 && (num8 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num8 | 0x400000)) : (((num9 & 0x7FFFFFFF) > 2139095040 && (num9 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num9 | 0x400000)) : (((num8 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num8 | 0x400000)) : (((num9 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num9 | 0x400000)) : ((!(num7 < num6)) ? num6 : num7))))));
				}
				else
				{
					num10 = 0f;
				}
				anchoredPosition.x = x + num5 * num10;
				float num15;
				if (!(num3 < 0f))
				{
					float num11 = 1f;
					float num12 = num3;
					uint num13 = (uint)global::System.BitConverter.SingleToInt32Bits(num12);
					uint num14 = (uint)global::System.BitConverter.SingleToInt32Bits(num11);
					num15 = ((num12 == num11) ? global::System.BitConverter.Int32BitsToSingle((int)(num13 | num14)) : (((num13 & 0x7FFFFFFF) > 2139095040 && (num13 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num13 | 0x400000)) : (((num14 & 0x7FFFFFFF) > 2139095040 && (num14 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num14 | 0x400000)) : (((num13 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num13 | 0x400000)) : (((num14 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num14 | 0x400000)) : ((!(num12 < num11)) ? num11 : num12))))));
				}
				else
				{
					num15 = 0f;
				}
				anchoredPosition.y = y + num15 * (y2 - y) + num4 * 10f;
				rectTransform.anchoredPosition = anchoredPosition;
				time += global::UnityEngine.Time.deltaTime;
				yield return null;
			}
			global::CP.SystemUtility.SafeCallback(onFinished);
		}
	}
}
