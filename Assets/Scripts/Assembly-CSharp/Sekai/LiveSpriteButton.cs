using System;
using DG.Tweening;
using UnityEngine;

namespace Sekai
{
	public class LiveSpriteButton : global::UnityEngine.MonoBehaviour
	{
		private struct ButtonBounds
		{
			public float left;

			public float bottom;

			public float right;

			public float top;
		}

		private static readonly int DisableId = int.MinValue;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.SpriteRenderer spriteRenderer;

		[global::UnityEngine.SerializeField]
		protected float pressScale = 0.95f;

		[global::UnityEngine.SerializeField]
		protected float raycastPadding = 24f;

		private float scaleTime = 0.125f;

		private global::System.Action onClick;

		private bool isEnable;

		private int touchId;

		private ButtonBounds bounds;

		private global::UnityEngine.Vector3 baseScale;

		private global::DG.Tweening.Tweener pressTween;

		public void Setup(global::System.Action onClick)
		{
			this.onClick = onClick;
			touchId = DisableId;
			baseScale = transform.localScale;
		}

		public void CalculateBounds(global::UnityEngine.Camera camera)
		{
			global::UnityEngine.SpriteRenderer spriteRenderer = this.spriteRenderer;
			isEnable = true;
			global::UnityEngine.Bounds bounds = spriteRenderer.bounds;
			global::UnityEngine.Vector3 vector = camera.WorldToScreenPoint(new global::UnityEngine.Vector3
			{
				x = bounds.center.x - bounds.extents.x,
				y = bounds.center.y - bounds.extents.y,
				z = bounds.center.z - bounds.extents.z
			});
			global::UnityEngine.Vector3 vector2 = camera.WorldToScreenPoint(new global::UnityEngine.Vector3
			{
				x = bounds.center.x + bounds.extents.x,
				y = bounds.center.y + bounds.extents.y,
				z = bounds.center.z + bounds.extents.z
			});
			float num = raycastPadding;
			this.bounds = new ButtonBounds
			{
				left = vector.x - num,
				bottom = vector.y - num,
				right = vector2.x + num,
				top = vector2.y + num
			};
		}

		private void UpdateMouse()
		{
			if (!isEnable)
			{
				return;
			}
			if (global::UnityEngine.Input.GetMouseButtonDown(0))
			{
				if (touchId == DisableId)
				{
					global::UnityEngine.Vector3 mousePosition = global::UnityEngine.Input.mousePosition;
					if (!(bounds.left > mousePosition.x) && !(bounds.right < mousePosition.x) && !(bounds.bottom > mousePosition.y) && !(bounds.top < mousePosition.y))
					{
						ScaleDown();
						touchId = 0;
					}
				}
			}
			else
			{
				if (!global::UnityEngine.Input.GetMouseButtonUp(0) || touchId != 0)
				{
					return;
				}
				global::UnityEngine.Vector3 mousePosition2 = global::UnityEngine.Input.mousePosition;
				if (!(bounds.left > mousePosition2.x))
				{
					if (bounds.right < mousePosition2.x)
					{
						touchId = DisableId;
						return;
					}
					if (bounds.bottom > mousePosition2.y)
					{
						touchId = DisableId;
						return;
					}
					if (bounds.top < mousePosition2.y)
					{
						touchId = DisableId;
						return;
					}
					onClick();
					ScaleUp();
					touchId = DisableId;
				}
				else
				{
					touchId = DisableId;
				}
			}
		}

		private void UpdateTouches()
		{
			global::UnityEngine.Touch[] touches = global::UnityEngine.Input.touches;
			if (!isEnable)
			{
				return;
			}
			int num = touches.Length;
			if (num == 0 || num < 1)
			{
				return;
			}
			long num2 = 0L;
			while (true)
			{
				if ((uint)num2 >= (uint)num)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				global::UnityEngine.Touch touch = touches[(nint)num2];
				global::UnityEngine.Vector2 position = touch.position;
				switch (touch.phase)
				{
				case global::UnityEngine.TouchPhase.Began:
					if (touchId != DisableId || bounds.left > position.x || bounds.right < position.x || bounds.bottom > position.y || bounds.top < position.y)
					{
						break;
					}
					ScaleDown();
					touchId = touch.fingerId;
					return;
				case global::UnityEngine.TouchPhase.Ended:
					if (touchId == touch.fingerId)
					{
						if (!(bounds.left > position.x) && !(bounds.right < position.x) && !(bounds.bottom > position.y) && !(bounds.top < position.y))
						{
							onClick();
							ScaleUp();
							touchId = DisableId;
							return;
						}
						touchId = DisableId;
					}
					break;
				}
				num = touches.Length;
				if (num2 + 1L >= num)
				{
					break;
				}
				num2++;
			}
		}

		private void ScaleDown()
		{
			global::DG.Tweening.Tweener tweener = pressTween;
			if (tweener != null && tweener.IsActive())
			{
				tweener.Kill();
			}
			global::UnityEngine.Transform target = transform;
			float num = pressScale;
			float x = baseScale.x;
			float y = baseScale.y;
			float z = baseScale.z;
			pressTween = global::DG.Tweening.ShortcutExtensions.DOScale(target, new global::UnityEngine.Vector3
			{
				x = x * num,
				y = y * num,
				z = z * num
			}, scaleTime);
		}

		private void ScaleUp()
		{
			global::DG.Tweening.Tweener tweener = pressTween;
			if (tweener != null && tweener.IsActive())
			{
				tweener.Kill();
			}
			pressTween = transform.DOScale(baseScale, scaleTime);
		}

		private void KillPressTween()
		{
			global::DG.Tweening.Tweener tweener = pressTween;
			if (tweener != null && tweener.IsActive())
			{
				tweener.Kill();
			}
		}

		private void LateUpdate()
		{
			// SekaiSL: the game reads only touches here (UpdateMouse was its editor's path); a mouse makes no touches, so on a
			// desktop or in a desktop browser the button follows the mouse (a touch screen there arrives as the mouse too).
			if (global::UnityEngine.Application.isMobilePlatform)
			{
				UpdateTouches();
			}
			else
			{
				UpdateMouse();
			}
		}

		public void OnClick()
		{
			onClick?.Invoke();
		}
	}
}
