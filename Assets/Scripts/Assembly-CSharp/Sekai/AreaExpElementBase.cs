using System;
using CP;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	public class AreaExpElementBase : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject expContent;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.RectTransform expIcon;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.RectTransform expBar;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomText expNumber;

		[global::UnityEngine.SerializeField]
		private float expBarMinWidth;

		private global::UnityEngine.Vector2 expBarSize;

		protected internal global::UnityEngine.Vector2 expBarSizeTarget;

		private global::UnityEngine.Vector2 expBarSizeBase;

		private global::System.Action onFinishOpenClose;

		protected float exp;

		public float Exp => exp;

		protected virtual void Awake()
		{
			float x = expBarMinWidth;
			expBarSizeBase = new global::UnityEngine.Vector2
			{
				x = x,
				y = 64f
			};
		}

		protected void SetupExp(float exp)
		{
			global::Sekai.UI.CustomText customText = expNumber;
			this.exp = exp;
			customText.text = ((float)exp).ToString();
			float preferredWidth = expNumber.preferredWidth;
			float num = expBarMinWidth;
			expBarSizeBase = new global::UnityEngine.Vector2
			{
				x = num,
				y = 64f
			};
			global::UnityEngine.Vector2 vector = expBarSizeBase;
			global::UnityEngine.RectTransform rectTransform = expBar;
			global::UnityEngine.Vector2 vector2 = default;
			float x;
			if (!(num + (preferredWidth + 32f) < 148f))
			{
				float num2 = num + (preferredWidth + 32f);
				float num3 = 512f;
				float num4 = num2;
				uint num5 = (uint)global::System.BitConverter.SingleToInt32Bits(num4);
				uint num6 = (uint)global::System.BitConverter.SingleToInt32Bits(num3);
				x = ((num4 == num3) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | num6)) : (((num5 & 0x7FFFFFFF) > 2139095040 && (num5 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : (((num6 & 0x7FFFFFFF) > 2139095040 && (num6 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : (((num5 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : (((num6 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : ((!(num4 < num3)) ? num3 : num4))))));
			}
			else
			{
				x = 148f;
			}
			vector2.x = x;
			vector2.y = 64f;
			expBarSizeTarget = vector2;
			expBarSize = vector;
			rectTransform.sizeDelta = new global::UnityEngine.Vector2
			{
				x = vector.x,
				y = 64f
			};
			expIcon.gameObject.SetActive(value: false);
			expNumber.gameObject.SetActive(value: false);
			expContent.SetActive(value: false);
		}

		protected void OpenExpForce(global::System.Action onFinish)
		{
			expBar.sizeDelta = expBarSizeTarget;
			expContent.SetActive(value: true);
			expIcon.gameObject.SetActive(value: true);
			expNumber.gameObject.SetActive(value: true);
			global::CP.SystemUtility.SafeCallback(onFinishOpenClose);
		}

		protected void OpenExp(global::System.Action onFinish)
		{
			if (exp == 0f)
			{
				CloseExpForce(onFinish);
				return;
			}
			onFinishOpenClose = onFinish;
			global::DG.Tweening.Core.TweenerCore<global::UnityEngine.Vector2, global::UnityEngine.Vector2, global::DG.Tweening.Plugins.Options.VectorOptions> t = global::DG.Tweening.DOTween.To(() => expBar.sizeDelta, (global::UnityEngine.Vector2 x) =>
			{
				expBar.sizeDelta = x;
			}, expBarSizeTarget, 0.2f);
			global::DG.Tweening.Tweener tweener = ((global::DG.Tweening.Tweener)t).SetEase(global::DG.Tweening.Ease.OutCubic);
			global::DG.Tweening.Tweener tweener2 = ((global::DG.Tweening.Tweener)t).OnComplete((global::DG.Tweening.TweenCallback)OnCompleteOpen);
			expContent.SetActive(value: true);
		}

		private void OnCompleteOpen()
		{
			expIcon.gameObject.SetActive(value: true);
			expNumber.gameObject.SetActive(value: true);
			global::CP.SystemUtility.SafeCallback(onFinishOpenClose);
		}

		public void CloseExp(global::System.Action onFinish)
		{
			if (exp == 0f)
			{
				CloseExpForce(onFinish);
				return;
			}
			global::DG.Tweening.Core.TweenerCore<global::UnityEngine.Vector2, global::UnityEngine.Vector2, global::DG.Tweening.Plugins.Options.VectorOptions> t = global::DG.Tweening.DOTween.To(() => expBar.sizeDelta, (global::UnityEngine.Vector2 x) =>
			{
				expBar.sizeDelta = x;
			}, expBarSizeBase, 0.2f);
			onFinishOpenClose = onFinish;
			global::DG.Tweening.Tweener tweener = ((global::DG.Tweening.Tweener)t).SetEase(global::DG.Tweening.Ease.OutQuad);
			global::DG.Tweening.Tweener tweener2 = ((global::DG.Tweening.Tweener)t).OnComplete((global::DG.Tweening.TweenCallback)OnCompleteClose);
			expIcon.gameObject.SetActive(value: false);
			expNumber.gameObject.SetActive(value: false);
		}

		protected void CloseExpForce(global::System.Action onFinish)
		{
			onFinishOpenClose = onFinish;
			expBar.sizeDelta = expBarSizeBase;
			expContent.SetActive(value: false);
			expIcon.gameObject.SetActive(value: false);
			expNumber.gameObject.SetActive(value: false);
			global::CP.SystemUtility.SafeCallback(onFinishOpenClose);
		}

		private void OnCompleteClose()
		{
			global::CP.SystemUtility.SafeCallback(onFinishOpenClose);
			expContent.SetActive(value: false);
		}
	}
}
