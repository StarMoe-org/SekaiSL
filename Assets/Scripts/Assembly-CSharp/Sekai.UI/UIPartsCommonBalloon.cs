using DG.Tweening;
using Sekai.Extensions;
using UnityEngine;
using UnityEngine.UI;

namespace Sekai.UI
{
	public class UIPartsCommonBalloon : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		[global::UnityEngine.HeaderAttribute("外部タップで閉じることが可能か")]
		private bool isAllowedClose = true;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.CanvasGroup canvasGroup;

		[global::UnityEngine.SerializeField]
		private CustomTextMesh mainText;

		[global::UnityEngine.SerializeField]
		private global::Sekai.TouchController touchController;

		[global::UnityEngine.HeaderAttribute("ランタイムで自動サイズ調整をするか")]
		[global::UnityEngine.SpaceAttribute(24f)]
		[global::UnityEngine.SerializeField]
		private bool adjustSize;

		[global::UnityEngine.HeaderAttribute("吹き出し付のベース画像")]
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.RectTransform baseCenterRt;

		[global::UnityEngine.SerializeField]
		[global::UnityEngine.HeaderAttribute("スライスする左右のベース画像")]
		private global::UnityEngine.RectTransform[] baseSideRts;

		[global::UnityEngine.HeaderAttribute("テキスト表示のパディング")]
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.RectOffset padding;

		[global::UnityEngine.HeaderAttribute("バルーン自体の最大サイズ")]
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Vector2 maxSize;

		[global::UnityEngine.SerializeField]
		[global::UnityEngine.HeaderAttribute("テキスト自動サイズ調整用")]
		private global::UnityEngine.UI.ContentSizeFitter textSizeFitter;

		[global::UnityEngine.HeaderAttribute("テキスト自動レイアウト用")]
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.UI.LayoutElement textLayoutElement;

		private bool _needsCanvas = true;

		private global::DG.Tweening.Tweener tween;

		protected global::UnityEngine.RectTransform MainTextRt => mainText.rectTransform;

		public bool IsHide => !canvasGroup.blocksRaycasts;

		public void Initialize()
		{
			if (isAllowedClose)
			{
				touchController.SetHitTarget(gameObject);
				touchController.OnHit = CheckClose;
			}
			Hide(useAnimation: false);
		}

		public void Setup(string text, bool needsCanvas = true, bool useShowAnimation = true)
		{
			CustomTextMesh customTextMesh = mainText;
			_needsCanvas = needsCanvas;
			customTextMesh.SetText(text);
			if (adjustSize)
			{
				AdjustSize(padding);
			}
			Show(useShowAnimation);
		}

		public void SetupFontAsset()
		{
			mainText.SetDefaultFontDB();
		}

		private void AdjustSize()
		{
			AdjustSize(padding);
		}

		protected virtual void AdjustSize(global::UnityEngine.RectOffset padding)
		{
			global::UnityEngine.Canvas.ForceUpdateCanvases();
			textSizeFitter.enabled = false;
			float x = maxSize.x;
			int horizontal = padding.horizontal;
			float y = maxSize.y;
			int vertical = padding.vertical;
			global::UnityEngine.Rect rect = mainText.RectTransform.rect;
			if (rect.width > x - (float)horizontal)
			{
				textLayoutElement.preferredWidth = x - (float)horizontal;
			}
			if (rect.height > y - (float)vertical)
			{
				textLayoutElement.preferredHeight = y - (float)vertical;
			}
			textSizeFitter.enabled = true;
			global::UnityEngine.Canvas.ForceUpdateCanvases();
			global::UnityEngine.Rect rect2 = mainText.RectTransform.rect;
			int left = padding.left;
			int right = padding.right;
			global::UnityEngine.Rect rect3 = baseCenterRt.rect;
			global::UnityEngine.RectTransform[] array = baseSideRts;
			if (array.Length >= 1)
			{
				long num = 0L;
				int num2 = 0;
				while (true)
				{
					array[(nint)num].SetSizeWithCurrentAnchors(global::UnityEngine.RectTransform.Axis.Horizontal, (rect2.width + (float)left + (float)right - rect3.width) * 0.5f);
					if (num2 + 1 >= array.Length)
					{
						break;
					}
					num = (uint)(num2 + 1);
					num2++;
				}
			}
			global::UnityEngine.Transform transform = base.transform;
			int top = padding.top;
			int bottom = padding.bottom;
			(transform as global::UnityEngine.RectTransform).SetSizeWithCurrentAnchors(global::UnityEngine.RectTransform.Axis.Horizontal, rect2.width + (float)left + (float)right);
			((global::UnityEngine.RectTransform)transform).SetSizeWithCurrentAnchors(global::UnityEngine.RectTransform.Axis.Vertical, rect2.height + (float)top + (float)bottom);
		}

		private void CheckClose(bool isHit)
		{
			if (!isHit)
			{
				Hide();
			}
		}

		public void Show(bool useAnimation = true)
		{
			SetCanvas();
			canvasGroup.blocksRaycasts = true;
			if (useAnimation)
			{
				tween?.Kill();
				tween = canvasGroup.DOFade(1f, 0.1f);
			}
			else
			{
				canvasGroup.alpha = 1f;
			}
		}

		public void Hide(bool useAnimation = true)
		{
			global::DG.Tweening.Tweener tweener = tween;
			if (useAnimation)
			{
				tweener?.Kill();
				tween = canvasGroup.DOFade(0f, 0.1f).OnComplete(() =>
				{
					canvasGroup.blocksRaycasts = false;
					RemoveCanvas();
				});
			}
			else
			{
				tweener?.Kill();
				canvasGroup.alpha = 0f;
				canvasGroup.blocksRaycasts = false;
				RemoveCanvas();
			}
		}

		private void SetCanvas()
		{
			if (_needsCanvas)
			{
				global::UnityEngine.Canvas componentInParent = gameObject.GetComponentInParent<global::UnityEngine.Canvas>();
				global::UnityEngine.Canvas componentOrAdd = gameObject.GetComponentOrAdd<global::UnityEngine.Canvas>();
				componentOrAdd.overrideSorting = true;
				componentOrAdd.sortingLayerName = componentInParent.sortingLayerName;
				componentOrAdd.sortingOrder = componentInParent.sortingOrder + 1;
				global::UnityEngine.UI.GraphicRaycaster componentOrAdd2 = gameObject.GetComponentOrAdd<global::UnityEngine.UI.GraphicRaycaster>();
				global::Sekai.Extensions.GameObjectExtensions.SetLayer(layer: global::UnityEngine.LayerMask.NameToLayer(componentOrAdd.sortingLayerName), gameObject: gameObject);
			}
		}

		private void RemoveCanvas()
		{
			if (_needsCanvas)
			{
				gameObject.RemoveComponentIfExists<global::UnityEngine.UI.GraphicRaycaster>();
				gameObject.RemoveComponentIfExists<global::UnityEngine.Canvas>();
			}
		}
	}
}
