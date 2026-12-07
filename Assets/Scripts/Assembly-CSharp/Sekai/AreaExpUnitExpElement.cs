using System;
using System.Collections;
using CP;
using CP.Easing;
using DG.Tweening;
using UnityEngine;

namespace Sekai
{
	public class AreaExpUnitExpElement : AreaExpElementBase
	{
		[global::UnityEngine.SerializeField]
		private UIPartsCharacterIcon characterIcon;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.AnimationCurve absoluteCurve;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.ParticleSystem starParticle;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject sparkParticleObject;

		private global::UnityEngine.RectTransform rectTransform;

		private int myIndex;

		public void Setup(int characterId, int exp, int index)
		{
			UIPartsCharacterIcon uIPartsCharacterIcon = characterIcon;
			myIndex = index;
			uIPartsCharacterIcon.Setup(characterId, UIPartsCharacterIcon.Size.AreaExp);
			if (exp >= 1)
			{
				SetupExp(exp);
			}
			else
			{
				CloseExpForce(null);
			}
			gameObject.SetActive(value: false);
			rectTransform = GetComponent<global::UnityEngine.RectTransform>();
			rectTransform.localScale = global::UnityEngine.Vector3.zero;
			sparkParticleObject.SetActive(value: false);
		}

		public void Show()
		{
			gameObject.SetActive(value: true);
			rectTransform.DOScale(1f, 0.2f).OnComplete(() =>
			{
				OpenExp(null);
			});
		}

		public void PlayAddExpAnimation(global::UnityEngine.Vector2 targetPosition, global::System.Action onFinished = null)
		{
			StartCoroutine(AddExpAnimation(targetPosition, onFinished));
		}

		private global::System.Collections.IEnumerator AddExpAnimation(global::UnityEngine.Vector2 targetPosition, global::System.Action onFinished = null)
		{
			starParticle.Play();
			this.rectTransform.DOScale(0f, 0.25f).SetEase(global::DG.Tweening.Ease.InSine);
			float time = 0f;
			float targetTime = 0.25f;
			global::UnityEngine.Vector2 basePos = this.rectTransform.anchoredPosition;
			_ = this.rectTransform.anchoredPosition;
			int num = myIndex;
			float yVecK = ((num - (int)((uint)((num < 0) ? (num + 1) : num) >> 1 << 1) != 1) ? 1f : (-1f));
			while (true)
			{
				float num2 = time;
				float num3 = targetTime;
				if (!(num2 < num3))
				{
					break;
				}
				float num4 = global::CP.Easing.Quad.EaseOut(num2 / num3);
				global::UnityEngine.AnimationCurve animationCurve = absoluteCurve;
				float x = basePos.x;
				float y = basePos.y;
				float x2 = targetPosition.x;
				float y2 = targetPosition.y;
				float num5 = animationCurve.Evaluate(num4);
				global::UnityEngine.RectTransform rectTransform = this.rectTransform;
				float num6 = yVecK;
				global::UnityEngine.Vector2 anchoredPosition = default;
				float num7 = x2 - x;
				float num12;
				if (!(num4 < 0f))
				{
					float num8 = 1f;
					float num9 = num4;
					uint num10 = (uint)global::System.BitConverter.SingleToInt32Bits(num9);
					uint num11 = (uint)global::System.BitConverter.SingleToInt32Bits(num8);
					num12 = ((num9 == num8) ? global::System.BitConverter.Int32BitsToSingle((int)(num10 | num11)) : (((num10 & 0x7FFFFFFF) > 2139095040 && (num10 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num10 | 0x400000)) : (((num11 & 0x7FFFFFFF) > 2139095040 && (num11 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num11 | 0x400000)) : (((num10 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num10 | 0x400000)) : (((num11 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num11 | 0x400000)) : ((!(num9 < num8)) ? num8 : num9))))));
				}
				else
				{
					num12 = 0f;
				}
				anchoredPosition.x = x + num7 * num12;
				float num17;
				if (!(num4 < 0f))
				{
					float num13 = 1f;
					float num14 = num4;
					uint num15 = (uint)global::System.BitConverter.SingleToInt32Bits(num14);
					uint num16 = (uint)global::System.BitConverter.SingleToInt32Bits(num13);
					num17 = ((num14 == num13) ? global::System.BitConverter.Int32BitsToSingle((int)(num15 | num16)) : (((num15 & 0x7FFFFFFF) > 2139095040 && (num15 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num15 | 0x400000)) : (((num16 & 0x7FFFFFFF) > 2139095040 && (num16 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num16 | 0x400000)) : (((num15 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num15 | 0x400000)) : (((num16 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num16 | 0x400000)) : ((!(num14 < num13)) ? num13 : num14))))));
				}
				else
				{
					num17 = 0f;
				}
				anchoredPosition.y = y + num17 * (y2 - y) + num5 * 24f * num6;
				rectTransform.anchoredPosition = anchoredPosition;
				time += global::UnityEngine.Time.deltaTime;
				yield return null;
			}
			starParticle.Stop();
			sparkParticleObject.SetActive(value: true);
			global::CP.SystemUtility.SafeCallback(onFinished);
		}
	}
}
