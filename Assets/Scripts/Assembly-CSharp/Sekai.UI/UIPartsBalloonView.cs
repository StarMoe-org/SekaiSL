using System;
using Cysharp.Threading.Tasks;
using Sekai.Extensions;
using Sekai.UI.BalloonView;
using UnityEngine;
using UnityEngine.UI;

namespace Sekai.UI
{
	public sealed class UIPartsBalloonView : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.RectTransform contentRect;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.CanvasGroup canvasGroup;

		[global::UnityEngine.SerializeField]
		private global::Sekai.TouchController touchController;

		private global::Sekai.UI.BalloonView.IBalloonViewContent content;

		public async global::Cysharp.Threading.Tasks.UniTask Setup<T>(global::Sekai.UI.BalloonView.BalloonViewContent<T> contentPrefab, T data, global::UnityEngine.RectTransform areaRect, global::UnityEngine.RectTransform parentRect) where T : global::Sekai.UI.BalloonView.BalloonViewData
		{
			canvasGroup.alpha = 0f;
			global::UnityEngine.RectTransform rectTransform = contentRect;
			touchController.SetHitTarget(rectTransform.gameObject);
			touchController.OnHit = CheckClose;
			SetCanvas();
			SetContent(contentPrefab, data);
			await global::Cysharp.Threading.Tasks.UniTask.DelayFrame(1);
			SetLayout(areaRect);
			canvasGroup.alpha = 1f;
		}

		private void SetContent<T>(global::Sekai.UI.BalloonView.BalloonViewContent<T> contentPrefab, T data) where T : global::Sekai.UI.BalloonView.BalloonViewData
		{
			global::Sekai.UI.BalloonView.BalloonViewContent<T> balloonViewContent = UnityEngine.Object.Instantiate(contentPrefab, contentRect);
			balloonViewContent.SetData(data);
			balloonViewContent.Setup();
			content = balloonViewContent;
		}

		private void SetCanvas()
		{
			global::UnityEngine.Canvas componentInParent = gameObject.GetComponentInParent<global::UnityEngine.Canvas>();
			global::UnityEngine.Canvas canvas = gameObject.AddComponent<global::UnityEngine.Canvas>();
			canvas.overrideSorting = true;
			canvas.sortingLayerName = componentInParent.sortingLayerName;
			canvas.sortingOrder = componentInParent.sortingOrder + 1;
			global::UnityEngine.UI.GraphicRaycaster graphicRaycaster = gameObject.AddComponent<global::UnityEngine.UI.GraphicRaycaster>();
			global::Sekai.Extensions.GameObjectExtensions.SetLayer(layer: global::UnityEngine.LayerMask.NameToLayer(canvas.sortingLayerName), gameObject: gameObject);
		}

		private void CheckClose(bool isHit)
		{
			if (!isHit)
			{
				Close();
			}
		}

		private void Close()
		{
			UnityEngine.Object.Destroy(gameObject);
			content?.Close();
		}

		private void SetLayout(global::UnityEngine.RectTransform areaRect)
		{
			global::UnityEngine.Vector3[] array = new global::UnityEngine.Vector3[4];
			areaRect.GetWorldCorners(array);
			global::UnityEngine.Vector3[] array2 = new global::UnityEngine.Vector3[4];
			contentRect.GetWorldCorners(array2);
			if (2u >= (uint)array.Length)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			if (2u >= (uint)array2.Length)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			float x = array[2].x;
			float y = array[2].y;
			float x2 = array2[2].x;
			float y2 = array2[2].y;
			if (!AdjustLayout(new global::UnityEngine.Vector2
			{
				x = x,
				y = y
			}, new global::UnityEngine.Vector2
			{
				x = x2,
				y = y2
			}, isRight: true))
			{
				if (array.Length == 0)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				if (array2.Length == 0)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				float x3 = array[0].x;
				float y3 = array[0].y;
				float x4 = array2[0].x;
				float y4 = array2[0].y;
				AdjustLayout(new global::UnityEngine.Vector2
				{
					x = x3,
					y = y3
				}, new global::UnityEngine.Vector2
				{
					x = x4,
					y = y4
				}, isRight: false);
			}
		}

		private bool AdjustLayout(global::UnityEngine.Vector2 source, global::UnityEngine.Vector2 target, bool isRight)
		{
			global::UnityEngine.Vector2 vector = global::Sekai.ScreenManager.Instance.WorldToScreenPoint(new global::UnityEngine.Vector3
			{
				x = source.x,
				y = source.y
			});
			global::UnityEngine.Vector2 vector2 = global::Sekai.ScreenManager.Instance.WorldToScreenPoint(new global::UnityEngine.Vector3
			{
				x = target.x,
				y = target.y
			});
			global::UnityEngine.RectTransform rectTransform;
			float y;
			float x;
			if (vector2.x - vector.x > 0f && isRight)
			{
				rectTransform = contentRect;
				global::UnityEngine.Vector2 anchoredPosition = rectTransform.anchoredPosition;
				float num = anchoredPosition.x - global::System.Math.Abs(vector2.x - vector.x);
				y = anchoredPosition.y;
				x = num;
				rectTransform.anchoredPosition = new global::UnityEngine.Vector2
				{
					x = x,
					y = y
				};
				return true;
			}
			if (!(vector2.x - vector.x < 0f))
			{
				return false;
			}
			if (isRight)
			{
				return false;
			}
			rectTransform = contentRect;
			global::UnityEngine.Vector2 anchoredPosition2 = rectTransform.anchoredPosition;
			float num2 = global::System.Math.Abs(vector2.x - vector.x) + anchoredPosition2.x;
			y = anchoredPosition2.y + 0f;
			x = num2;
			rectTransform.anchoredPosition = new global::UnityEngine.Vector2
			{
				x = x,
				y = y
			};
			return true;
		}
	}
}
