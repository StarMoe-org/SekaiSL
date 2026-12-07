using System;
using Beebyte.Obfuscator;
using CP;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Sekai.UI
{
	[global::UnityEngine.AddComponentMenu("Custom UI/Custom Scroll Rect")]
	public class CustomScrollRect : global::UnityEngine.UI.ScrollRect
	{
		public class ReachedEdgeData
		{
			public bool Top { get; set; }

			public bool Bottom { get; set; }

			public bool Left { get; set; }

			public bool Right { get; set; }
		}

		[global::UnityEngine.SerializeField]
		private bool absolutelyControl;

		[global::UnityEngine.SerializeField]
		private bool disableVerticalScrollByAuto;

		[global::UnityEngine.SerializeField]
		private bool disableHorizontalScrollByAuto;

		[global::UnityEngine.SerializeField]
		private ScrollMask mask;

		private const float NORMALIZED_POSITION_TOLERANCE_DEFAULT = 0.01f;

		[global::UnityEngine.SerializeField]
		[global::UnityEngine.MinAttribute(0.01f)]
		[global::UnityEngine.HeaderAttribute("慣性スクロールが止まるのを防ぐ許容誤差(px)。スクロール範囲が巨大なリストのみ1程度に上げる（通常は0.01のまま）")]
		private float normalizedPositionTolerance = 0.01f;

		private bool hasRebuiltLayout;

		public global::System.Action OnBeginDragEvent;

		public global::System.Action OnDragEvent;

		public global::System.Action OnEndDragEvent;

		public float Velocity
		{
			get
			{
				float x = velocity.x;
				float y = velocity.y;
				float num2;
				float num3;
				if ((float)global::System.Math.Sqrt(x * x + y * y) > 1E-05f)
				{
					float num = x / (float)global::System.Math.Sqrt(x * x + y * y);
					num2 = y / (float)global::System.Math.Sqrt(x * x + y * y);
					num3 = num;
				}
				else
				{
					num3 = global::UnityEngine.Vector2.zero.x;
					num2 = global::UnityEngine.Vector2.zero.y;
				}
				return num3 * num3 + num2 * num2;
			}
		}

		public bool Scrollable => CheckScrollableNeed(vertical);

		public bool HasMask => mask != null;

		public global::UnityEngine.Vector2 MaskSoftness => mask.MaskSoftness;

		public override void LayoutComplete()
		{
			base.LayoutComplete();
			SetMask();
		}

		public override void SetLayoutHorizontal()
		{
			base.SetLayoutHorizontal();
			SetMask();
		}

		public override void SetLayoutVertical()
		{
			base.SetLayoutVertical();
			SetMask();
		}

		private void SetMask()
		{
			if (mask == null)
			{
				return;
			}
			mask.SetMaskEnabled(maskEnabled: true);
			bool flag = horizontal;
			bool flag2 = vertical;
			int num;
			if (flag)
			{
				num = (flag2 ? 1 : 0);
			}
			else
			{
				if (!flag2)
				{
					goto IL_0112;
				}
				num = 1;
			}
			if (CheckScrollableNeed(num != 0))
			{
				SetMaskByScroll();
				return;
			}
			mask.ResetMaskPadding(vertical);
			IL_0112:
			SetMaskByScroll();
		}

		[global::Beebyte.Obfuscator.SkipAttribute]
		public override void OnBeginDrag(global::UnityEngine.EventSystems.PointerEventData eventData)
		{
			if (disableVerticalScrollByAuto)
			{
				UpdateScrollableByAuto();
			}
			if (global::CP.SingletonMonoBehaviour<global::Sekai.InputManager>.Instance.EnableControledTouchCount() || absolutelyControl)
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.InputManager>.Instance.RegisterTouchControl(this, eventData);
				base.OnBeginDrag(eventData);
				OnBeginDragEvent?.Invoke();
			}
		}

		[global::Beebyte.Obfuscator.SkipAttribute]
		public override void OnDrag(global::UnityEngine.EventSystems.PointerEventData eventData)
		{
			if (global::CP.SingletonMonoBehaviour<global::Sekai.InputManager>.Instance.EnableTouchControl(this, eventData) || absolutelyControl)
			{
				base.OnDrag(eventData);
				OnDragEvent?.Invoke();
			}
		}

		[global::Beebyte.Obfuscator.SkipAttribute]
		public override void OnEndDrag(global::UnityEngine.EventSystems.PointerEventData eventData)
		{
			if (global::CP.SingletonMonoBehaviour<global::Sekai.InputManager>.Instance.EnableTouchControl(this, eventData) || absolutelyControl)
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.InputManager>.Instance.ReleaseTouchControl(this);
				base.OnEndDrag(eventData);
				OnEndDragEvent?.Invoke();
			}
		}

		private bool CheckScrollableNeed(bool isVertical)
		{
			global::UnityEngine.Rect rect = viewport.rect;
			global::UnityEngine.RectTransform rectTransform = content;
			bool flag;
			if (isVertical)
			{
				global::UnityEngine.Rect rect2 = rectTransform.rect;
				flag = !(rect.height < rect2.height);
			}
			else
			{
				global::UnityEngine.Rect rect3 = rectTransform.rect;
				flag = !(rect.width < rect3.width);
			}
			return !flag;
		}

		private void UpdateScrollableByAuto()
		{
			if (disableVerticalScrollByAuto)
			{
				vertical = CheckScrollableNeed(isVertical: true);
			}
			if (disableHorizontalScrollByAuto)
			{
				horizontal = CheckScrollableNeed(isVertical: false);
			}
		}

		protected override void SetContentAnchoredPosition(global::UnityEngine.Vector2 position)
		{
			base.SetContentAnchoredPosition(position);
			SetMask();
		}

		public override void Rebuild(global::UnityEngine.UI.CanvasUpdate executing)
		{
			base.Rebuild(executing);
			if (executing == global::UnityEngine.UI.CanvasUpdate.PostLayout)
			{
				hasRebuiltLayout = true;
			}
		}

		protected override void OnDisable()
		{
			hasRebuiltLayout = false;
			base.OnDisable();
		}

		protected override void SetNormalizedPosition(float value, int axis)
		{
			float num;
			float num2;
			float num6;
			float num7;
			float num8;
			float num9;
			if (normalizedPositionTolerance > 0.01f)
			{
				if (!hasRebuiltLayout && !global::UnityEngine.UI.CanvasUpdateRegistry.IsRebuildingLayout())
				{
					global::UnityEngine.Canvas.ForceUpdateCanvases();
				}
				UpdateBounds();
				global::UnityEngine.Rect rect = viewRect.rect;
				global::UnityEngine.Rect rect2 = viewRect.rect;
				if (axis != 0)
				{
					if (axis != 1)
					{
						if (axis != 2)
						{
							throw new global::System.IndexOutOfRangeException("Invalid Vector3 index!");
						}
						float z = ((global::UnityEngine.Bounds)m_ContentBounds).extents.z;
						num = 0f;
						num2 = z + z;
					}
					else
					{
						float y = ((global::UnityEngine.Bounds)m_ContentBounds).extents.y;
						float num3 = rect.y + rect.height * 0.5f;
						float num4 = rect2.height * 0.5f;
						num = num3 - num4;
						num2 = y + y - (num4 + num4);
					}
				}
				else
				{
					float y = ((global::UnityEngine.Bounds)m_ContentBounds).extents.x;
					float num5 = rect.x + rect.width * 0.5f;
					float num4 = rect2.width * 0.5f;
					num = num5 - num4;
					num2 = y + y - (num4 + num4);
				}
				global::UnityEngine.Vector2 anchoredPosition = content.anchoredPosition;
				if (axis != 1)
				{
					if (axis != 0)
					{
						throw new global::System.IndexOutOfRangeException("Invalid Vector2 index!");
					}
					global::UnityEngine.RectTransform rectTransform = content;
					num6 = ((global::UnityEngine.Bounds)m_ContentBounds).center.x;
					num7 = ((global::UnityEngine.Bounds)m_ContentBounds).extents.x;
					global::UnityEngine.Vector2 anchoredPosition2 = rectTransform.anchoredPosition;
					if (axis != 0)
					{
						float y2 = anchoredPosition2.y;
						num8 = anchoredPosition.x;
						num9 = y2;
						goto IL_03eb;
					}
					float x = anchoredPosition2.x;
					num8 = anchoredPosition.x;
					num9 = x;
				}
				else
				{
					global::UnityEngine.RectTransform rectTransform2 = content;
					num6 = ((global::UnityEngine.Bounds)m_ContentBounds).center.y;
					num7 = ((global::UnityEngine.Bounds)m_ContentBounds).extents.y;
					global::UnityEngine.Vector2 anchoredPosition3 = rectTransform2.anchoredPosition;
					if (axis != 0)
					{
						float y3 = anchoredPosition3.y;
						num8 = anchoredPosition.y;
						num9 = y3;
						goto IL_03eb;
					}
					float x2 = anchoredPosition3.x;
					num8 = anchoredPosition.y;
					num9 = x2;
				}
				goto IL_043e;
			}
			base.SetNormalizedPosition(value, axis);
			return;
			IL_03eb:
			if (axis != 1)
			{
				throw new global::System.IndexOutOfRangeException("Invalid Vector2 index!");
			}
			IL_043e:
			float num10 = normalizedPositionTolerance;
			if (!(global::System.Math.Abs(num9 - (num - num2 * value + num8 - (num6 - num7))) <= num10))
			{
				base.SetNormalizedPosition(value, axis);
			}
		}

		public ReachedEdgeData GetReachedEdge()
		{
			global::UnityEngine.Bounds bounds = global::UnityEngine.RectTransformUtility.CalculateRelativeRectTransformBounds(viewport, content);
			global::UnityEngine.Rect rect = viewport.rect;
			ReachedEdgeData reachedEdgeData = new ReachedEdgeData();
			if (vertical)
			{
				reachedEdgeData.Top = rect.height + rect.y >= bounds.center.y + bounds.extents.y + -0.1f;
				reachedEdgeData.Bottom = rect.y <= bounds.center.y - bounds.extents.y + 0.1f;
			}
			else if (horizontal)
			{
				reachedEdgeData.Left = rect.x <= bounds.center.x - bounds.extents.x + 0.1f;
				reachedEdgeData.Right = rect.width + rect.x >= bounds.center.x + bounds.extents.x + -0.1f;
			}
			return reachedEdgeData;
		}

		private void SetMaskByScroll()
		{
			if (CheckScrollableNeed(vertical) && !(mask == null))
			{
				global::UnityEngine.Vector3[] array = new global::UnityEngine.Vector3[4];
				viewport.GetWorldCorners(array);
				global::Sekai.ScreenManager instance = global::Sekai.ScreenManager.Instance;
				if (array.Length == 0)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				if (instance is null)
				{
					throw new global::System.NullReferenceException();
				}
				global::UnityEngine.Vector2 leftBottomViewportPos = instance.WorldToScreenPoint(array[0]);
				global::Sekai.ScreenManager instance2 = global::Sekai.ScreenManager.Instance;
				if (2u >= (uint)array.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				if (instance2 is null)
				{
					throw new global::System.NullReferenceException();
				}
				global::UnityEngine.Vector2 rightTopViewportPos = instance2.WorldToScreenPoint(array[2]);
				global::UnityEngine.Vector3[] array2 = new global::UnityEngine.Vector3[4];
				content.GetWorldCorners(array2);
				global::Sekai.ScreenManager instance3 = global::Sekai.ScreenManager.Instance;
				if (array2.Length == 0)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				if (instance3 is null)
				{
					throw new global::System.NullReferenceException();
				}
				global::UnityEngine.Vector2 leftBottomContentPos = instance3.WorldToScreenPoint(array2[0]);
				global::Sekai.ScreenManager instance4 = global::Sekai.ScreenManager.Instance;
				if (2u >= (uint)array2.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				if (instance4 is null)
				{
					throw new global::System.NullReferenceException();
				}
				global::UnityEngine.Vector2 rightTopContentPos = instance4.WorldToScreenPoint(array2[2]);
				if (vertical)
				{
					mask.SetMaskVertical(leftBottomViewportPos, rightTopViewportPos, leftBottomContentPos, rightTopContentPos);
				}
				else if (horizontal)
				{
					mask.SetMaskHorizontal(leftBottomViewportPos, rightTopViewportPos, leftBottomContentPos, rightTopContentPos);
				}
			}
		}
	}
}
