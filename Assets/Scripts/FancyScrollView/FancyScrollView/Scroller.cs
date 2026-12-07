using System;
using EasingCore;
using ReSekai.Decompiler;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace FancyScrollView
{
	public class Scroller : global::UnityEngine.EventSystems.UIBehaviour, global::UnityEngine.EventSystems.IPointerUpHandler, global::UnityEngine.EventSystems.IEventSystemHandler, global::UnityEngine.EventSystems.IPointerDownHandler, global::UnityEngine.EventSystems.IBeginDragHandler, global::UnityEngine.EventSystems.IEndDragHandler, global::UnityEngine.EventSystems.IDragHandler, global::UnityEngine.EventSystems.IScrollHandler
	{
		[global::System.SerializableAttribute]
		private class Snap
		{
			public bool Enable;

			public float VelocityThreshold;

			public float Duration;

			public global::EasingCore.Ease Easing;
		}

		private class AutoScrollState
		{
			public bool Enable;

			public bool Elastic;

			public float Duration;

			public global::EasingCore.EasingFunction EasingFunction;

			public float StartTime;

			public float EndPosition;

			public global::System.Action OnComplete;

			public void Reset()
			{
				Enable = false;
				Elastic = false;
				Duration = 0f;
				StartTime = 0f;
				EasingFunction = DefaultEasingFunction;
				OnComplete = null;
				EndPosition = 0f;
			}

			public void Complete()
			{
				OnComplete?.Invoke();
				Reset();
			}
		}

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.RectTransform viewport;

		[global::UnityEngine.SerializeField]
		private ScrollDirection scrollDirection;

		[global::UnityEngine.SerializeField]
		private MovementType movementType = MovementType.Elastic;

		[global::UnityEngine.SerializeField]
		private float elasticity = 0.1f;

		[global::UnityEngine.SerializeField]
		private float scrollSensitivity = 1f;

		[global::UnityEngine.SerializeField]
		private bool inertia = true;

		[global::UnityEngine.SerializeField]
		private float decelerationRate = 0.03f;

		[global::UnityEngine.SerializeField]
		private Snap snap = new Snap
		{
			Enable = true,
			Easing = global::EasingCore.Ease.InOutCubic,
			VelocityThreshold = 0.5f,
			Duration = 0.3f
		};

		[global::UnityEngine.SerializeField]
		private bool draggable = true;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.UI.Scrollbar scrollbar;

		private readonly AutoScrollState autoScrollState = new AutoScrollState();

		private global::System.Action<float> onValueChanged;

		private global::System.Action<int> onSelectionChanged;

		private global::UnityEngine.Vector2 beginDragPointerPosition;

		private float scrollStartPosition;

		private float prevPosition;

		private float currentPosition;

		private int totalCount;

		private bool hold;

		private bool scrolling;

		private bool dragging;

		private float velocity;

		private static readonly global::EasingCore.EasingFunction DefaultEasingFunction = global::EasingCore.Easing.Get(global::EasingCore.Ease.OutCubic);

		public float ViewportSize
		{
			get
			{
				global::UnityEngine.RectTransform rectTransform = viewport;
				ScrollDirection scrollDirection = this.scrollDirection;
				global::UnityEngine.Rect rect = rectTransform.rect;
				return (scrollDirection != ScrollDirection.Horizontal) ? rect.height : rect.width;
			}
		}

		public ScrollDirection ScrollDirection => scrollDirection;

		public MovementType MovementType
		{
			get
			{
				return movementType;
			}
			set
			{
				movementType = value;
			}
		}

		public float Elasticity
		{
			get
			{
				return elasticity;
			}
			set
			{
				elasticity = value;
			}
		}

		public float ScrollSensitivity
		{
			get
			{
				return scrollSensitivity;
			}
			set
			{
				scrollSensitivity = value;
			}
		}

		public bool Inertia
		{
			get
			{
				return inertia;
			}
			set
			{
				inertia = value;
			}
		}

		public float DecelerationRate
		{
			get
			{
				return decelerationRate;
			}
			set
			{
				decelerationRate = value;
			}
		}

		public bool SnapEnabled
		{
			get
			{
				return snap.Enable;
			}
			set
			{
				snap.Enable = value;
			}
		}

		public bool Draggable
		{
			get
			{
				return draggable;
			}
			set
			{
				draggable = value;
			}
		}

		public global::UnityEngine.UI.Scrollbar Scrollbar => scrollbar;

		public float Position
		{
			get
			{
				return currentPosition;
			}
			set
			{
				autoScrollState.Reset();
				velocity = 0f;
				dragging = false;
				UpdatePosition(value);
			}
		}

		protected override void Start()
		{
			base.Start();
			if ((bool)scrollbar)
			{
				scrollbar.onValueChanged.AddListener((float x) =>
				{
					UpdatePosition(((float)totalCount + -1f) * x, updateScrollbar: false);
				});
			}
		}

		public void OnValueChanged(global::System.Action<float> callback)
		{
			onValueChanged = callback;
		}

		public void OnSelectionChanged(global::System.Action<int> callback)
		{
			onSelectionChanged = callback;
		}

		public void SetTotalCount(int totalCount)
		{
			this.totalCount = totalCount;
		}

		public void ScrollTo(float position, float duration, global::System.Action onComplete = null)
		{
			ScrollTo(position, duration, global::EasingCore.Easing.Get(global::EasingCore.Ease.OutCubic), onComplete);
		}

		public void ScrollTo(float position, float duration, global::EasingCore.Ease easing, global::System.Action onComplete = null)
		{
			ScrollTo(position, duration, global::EasingCore.Easing.Get(easing), onComplete);
		}

		public void ScrollTo(float position, float duration, global::EasingCore.EasingFunction easingFunction, global::System.Action onComplete = null)
		{
			if (!(duration <= 0f))
			{
				this.autoScrollState.Reset();
				AutoScrollState autoScrollState = this.autoScrollState;
				autoScrollState.Enable = true;
				autoScrollState.Duration = duration;
				autoScrollState.EasingFunction = ((easingFunction == null) ? DefaultEasingFunction : easingFunction);
				this.autoScrollState.StartTime = global::UnityEngine.Time.unscaledTime;
				AutoScrollState autoScrollState2 = this.autoScrollState;
				if (autoScrollState2 == null)
				{
					throw new global::System.NullReferenceException();
				}
				float num = currentPosition;
				float num2 = CalculateMovementAmount(num, position);
				autoScrollState2.OnComplete = onComplete;
				autoScrollState2.EndPosition = num + num2;
				float num3 = currentPosition;
				AutoScrollState autoScrollState3 = this.autoScrollState;
				velocity = 0f;
				scrollStartPosition = num3;
				if (autoScrollState3 == null)
				{
					throw new global::System.NullReferenceException();
				}
				int num4 = totalCount;
				float num5;
				if (num4 >= 1)
				{
					float endPosition = autoScrollState3.EndPosition;
					num5 = ((!(endPosition < 0f)) ? global::ReSekai.Decompiler.NativeImports.fmodf(endPosition, num4) : (global::ReSekai.Decompiler.NativeImports.fmodf(endPosition + 1f, num4) + (float)(num4 + -1)));
				}
				else
				{
					num5 = 0f;
				}
				double num8;
				if (!(num5 >= 0f))
				{
					if ((((double)num5 != global::System.Math.Truncate(num5)) ? ((double)num5 - global::System.Math.Truncate(num5)) : (((double)num5 == 0.0) ? ((double)num5) : ((!((double)num5 < 0.0)) ? 0.0 : -0.0))) == -0.5)
					{
						double num6 = -1.0;
						double num7 = global::System.Math.Truncate(num5);
						num8 = (((((num7 != num7) ? 0L : ((!(num7 < 9.223372036854776E+18)) ? long.MaxValue : ((num7 > -9.223372036854776E+18) ? ((long)num7) : long.MinValue))) & 1L) != 0L) ? (global::System.Math.Truncate(num5) + num6) : global::System.Math.Truncate(num5));
					}
					else
					{
						num8 = global::System.Math.Ceiling((double)num5 + -0.5);
					}
				}
				else if ((((double)num5 != global::System.Math.Truncate(num5)) ? ((double)num5 - global::System.Math.Truncate(num5)) : (((double)num5 == 0.0) ? ((double)num5) : ((!((double)num5 < 0.0)) ? 0.0 : -0.0))) == 0.5)
				{
					double num6 = 1.0;
					double num9 = global::System.Math.Truncate(num5);
					num8 = (((((num9 != num9) ? 0L : ((!(num9 < 9.223372036854776E+18)) ? long.MaxValue : ((num9 > -9.223372036854776E+18) ? ((long)num9) : long.MinValue))) & 1L) != 0L) ? (global::System.Math.Truncate(num5) + num6) : global::System.Math.Truncate(num5));
				}
				else
				{
					num8 = global::System.Math.Floor((double)num5 + 0.5);
				}
				global::System.Action<int> action = onSelectionChanged;
				if (action != null)
				{
					int obj;
					if (num8 == double.PositiveInfinity)
					{
						obj = int.MinValue;
					}
					else
					{
						double num10 = num8;
						obj = ((num10 == num10) ? ((!(num10 < 2147483648.0)) ? int.MaxValue : ((num10 > -2147483648.0) ? ((int)num10) : int.MinValue)) : 0);
					}
					action(obj);
				}
			}
			else
			{
				int num11 = totalCount;
				Position = ((num11 < 1) ? 0f : ((!(position < 0f)) ? global::ReSekai.Decompiler.NativeImports.fmodf(position, num11) : (global::ReSekai.Decompiler.NativeImports.fmodf(position + 1f, num11) + (float)(num11 + -1))));
				onComplete?.Invoke();
			}
		}

		public void JumpTo(int index)
		{
			if ((uint)index >> 31 << 31 == 0)
			{
				if (totalCount + -1 < index)
				{
					throw new global::System.ArgumentOutOfRangeException("index");
				}
				onSelectionChanged?.Invoke(index);
				Position = index;
				return;
			}
			throw new global::System.ArgumentOutOfRangeException("index");
		}

		public MovementDirection GetMovementDirection(int sourceIndex, int destIndex)
		{
			float num = CalculateMovementAmount(sourceIndex, destIndex);
			if (scrollDirection == ScrollDirection.Horizontal)
			{
				return (MovementDirection)(((!(num > 0f)) ? 1 : 0) & 1);
			}
			return (!(num > 0f)) ? MovementDirection.Down : MovementDirection.Up;
		}

		void global::UnityEngine.EventSystems.IPointerDownHandler.OnPointerDown(global::UnityEngine.EventSystems.PointerEventData eventData)
		{
			if (draggable && eventData.button == global::UnityEngine.EventSystems.PointerEventData.InputButton.Left)
			{
				AutoScrollState autoScrollState = this.autoScrollState;
				hold = true;
				velocity = 0f;
				autoScrollState.Reset();
			}
		}

		void global::UnityEngine.EventSystems.IPointerUpHandler.OnPointerUp(global::UnityEngine.EventSystems.PointerEventData eventData)
		{
			if (!draggable || eventData.button != global::UnityEngine.EventSystems.PointerEventData.InputButton.Left)
			{
				return;
			}
			if (hold)
			{
				if (!this.snap.Enable)
				{
					hold = false;
					return;
				}
				float num = currentPosition;
				double num4;
				if (!(num >= 0f))
				{
					if ((((double)num != global::System.Math.Truncate(num)) ? ((double)num - global::System.Math.Truncate(num)) : (((double)num == 0.0) ? ((double)num) : ((!((double)num < 0.0)) ? 0.0 : -0.0))) == -0.5)
					{
						double num2 = -1.0;
						double num3 = global::System.Math.Truncate(num);
						num4 = (((((num3 != num3) ? 0L : ((!(num3 < 9.223372036854776E+18)) ? long.MaxValue : ((num3 > -9.223372036854776E+18) ? ((long)num3) : long.MinValue))) & 1L) != 0L) ? (global::System.Math.Truncate(num) + num2) : global::System.Math.Truncate(num));
					}
					else
					{
						num4 = global::System.Math.Ceiling((double)num + -0.5);
					}
				}
				else if ((((double)num != global::System.Math.Truncate(num)) ? ((double)num - global::System.Math.Truncate(num)) : (((double)num == 0.0) ? ((double)num) : ((!((double)num < 0.0)) ? 0.0 : -0.0))) == 0.5)
				{
					double num2 = 1.0;
					double num5 = global::System.Math.Truncate(num);
					num4 = (((((num5 != num5) ? 0L : ((!(num5 < 9.223372036854776E+18)) ? long.MaxValue : ((num5 > -9.223372036854776E+18) ? ((long)num5) : long.MinValue))) & 1L) != 0L) ? (global::System.Math.Truncate(num) + num2) : global::System.Math.Truncate(num));
				}
				else
				{
					num4 = global::System.Math.Floor((double)num + 0.5);
				}
				global::System.Action<int> action = onSelectionChanged;
				if (action != null)
				{
					int num6 = totalCount;
					int num7;
					if (num4 == double.PositiveInfinity)
					{
						num7 = int.MinValue;
					}
					else
					{
						double num8 = num4;
						num7 = ((num8 == num8) ? ((!(num8 < 2147483648.0)) ? int.MaxValue : ((num8 > -2147483648.0) ? ((int)num8) : int.MinValue)) : 0);
					}
					int obj;
					if (num7 < 0)
					{
						obj = 0;
					}
					else
					{
						int num9;
						if (num4 == double.PositiveInfinity)
						{
							num9 = int.MinValue;
						}
						else
						{
							double num10 = num4;
							num9 = ((num10 == num10) ? ((!(num10 < 2147483648.0)) ? int.MaxValue : ((num10 > -2147483648.0) ? ((int)num10) : int.MinValue)) : 0);
						}
						if (num9 > num6 + -1)
						{
							obj = num6 + -1;
						}
						else if (num4 == double.PositiveInfinity)
						{
							obj = int.MinValue;
						}
						else
						{
							double num11 = num4;
							obj = ((num11 == num11) ? ((!(num11 < 2147483648.0)) ? int.MaxValue : ((num11 > -2147483648.0) ? ((int)num11) : int.MinValue)) : 0);
						}
					}
					action(obj);
				}
				float num12 = currentPosition;
				double num15;
				if (!(num12 >= 0f))
				{
					if ((((double)num12 != global::System.Math.Truncate(num12)) ? ((double)num12 - global::System.Math.Truncate(num12)) : (((double)num12 == 0.0) ? ((double)num12) : ((!((double)num12 < 0.0)) ? 0.0 : -0.0))) == -0.5)
					{
						double num13 = -1.0;
						double num14 = global::System.Math.Truncate(num12);
						num15 = (((((num14 != num14) ? 0L : ((!(num14 < 9.223372036854776E+18)) ? long.MaxValue : ((num14 > -9.223372036854776E+18) ? ((long)num14) : long.MinValue))) & 1L) != 0L) ? (global::System.Math.Truncate(num12) + num13) : global::System.Math.Truncate(num12));
					}
					else
					{
						num15 = global::System.Math.Ceiling((double)num12 + -0.5);
					}
				}
				else if ((((double)num12 != global::System.Math.Truncate(num12)) ? ((double)num12 - global::System.Math.Truncate(num12)) : (((double)num12 == 0.0) ? ((double)num12) : ((!((double)num12 < 0.0)) ? 0.0 : -0.0))) == 0.5)
				{
					double num13 = 1.0;
					double num16 = global::System.Math.Truncate(num12);
					num15 = (((((num16 != num16) ? 0L : ((!(num16 < 9.223372036854776E+18)) ? long.MaxValue : ((num16 > -9.223372036854776E+18) ? ((long)num16) : long.MinValue))) & 1L) != 0L) ? (global::System.Math.Truncate(num12) + num13) : global::System.Math.Truncate(num12));
				}
				else
				{
					num15 = global::System.Math.Floor((double)num12 + 0.5);
				}
				Snap snap = this.snap;
				global::EasingCore.Ease easing = snap.Easing;
				float duration = snap.Duration;
				global::EasingCore.EasingFunction easingFunction = global::EasingCore.Easing.Get(easing);
				float position;
				if (num15 == double.PositiveInfinity)
				{
					position = -2.1474836E+09f;
				}
				else
				{
					double num17 = num15;
					position = ((num17 == num17) ? ((!(num17 < 2147483648.0)) ? int.MaxValue : ((num17 > -2147483648.0) ? ((int)num17) : int.MinValue)) : 0);
				}
				ScrollTo(position, duration, easingFunction);
				hold = false;
			}
			else
			{
				hold = false;
			}
		}

		void global::UnityEngine.EventSystems.IScrollHandler.OnScroll(global::UnityEngine.EventSystems.PointerEventData eventData)
		{
			if (!draggable)
			{
				return;
			}
			ScrollDirection scrollDirection = this.scrollDirection;
			float y = eventData.scrollDelta.y;
			float num = eventData.scrollDelta.x;
			if (scrollDirection == ScrollDirection.Horizontal)
			{
				if (global::System.Math.Abs(-y) > global::System.Math.Abs(num))
				{
					num = -y;
				}
			}
			else if (!(global::System.Math.Abs(num) > global::System.Math.Abs(-y)))
			{
				num = -y;
			}
			if (eventData.IsScrolling())
			{
				scrolling = true;
			}
			float num2 = currentPosition;
			float viewportSize = ViewportSize;
			float num3 = scrollSensitivity;
			float position;
			if (movementType != MovementType.Clamped)
			{
				position = num2 + num / viewportSize * num3;
			}
			else
			{
				float num4;
				if (num2 + num / viewportSize * num3 < 0f)
				{
					num4 = -(num2 + num / viewportSize * num3);
				}
				else
				{
					int num5 = totalCount;
					num4 = ((num2 + num / viewportSize * num3 > (float)(num5 + -1)) ? ((float)(num5 + -1) - (num2 + num / viewportSize * num3)) : 0f);
				}
				position = num2 + num / viewportSize * num3 + num4;
			}
			AutoScrollState autoScrollState = this.autoScrollState;
			if (autoScrollState.Enable)
			{
				autoScrollState.Reset();
			}
			UpdatePosition(position);
		}

		void global::UnityEngine.EventSystems.IBeginDragHandler.OnBeginDrag(global::UnityEngine.EventSystems.PointerEventData eventData)
		{
			if (draggable && eventData.button == global::UnityEngine.EventSystems.PointerEventData.InputButton.Left)
			{
				hold = false;
				bool flag = global::UnityEngine.RectTransformUtility.ScreenPointToLocalPointInRectangle(viewport, eventData.position, eventData.pressEventCamera, out beginDragPointerPosition);
				float num = currentPosition;
				AutoScrollState autoScrollState = this.autoScrollState;
				dragging = true;
				scrollStartPosition = num;
				autoScrollState.Reset();
			}
		}

		void global::UnityEngine.EventSystems.IDragHandler.OnDrag(global::UnityEngine.EventSystems.PointerEventData eventData)
		{
			if (!draggable || eventData.button != global::UnityEngine.EventSystems.PointerEventData.InputButton.Left || !dragging || !global::UnityEngine.RectTransformUtility.ScreenPointToLocalPointInRectangle(viewport, eventData.position, eventData.pressEventCamera, out var localPoint))
			{
				return;
			}
			float x = beginDragPointerPosition.x;
			float y = beginDragPointerPosition.y;
			ScrollDirection scrollDirection = this.scrollDirection;
			float viewportSize = ViewportSize;
			float num = scrollSensitivity;
			float num2 = scrollStartPosition;
			MovementType movementType = this.movementType;
			float position;
			if (movementType != MovementType.Unrestricted)
			{
				float num3;
				if (num2 + num * (((scrollDirection != ScrollDirection.Horizontal) ? (localPoint.y - y) : (-(localPoint.x - x))) / viewportSize) < 0f)
				{
					num3 = -(num2 + num * (((scrollDirection != ScrollDirection.Horizontal) ? (localPoint.y - y) : (-(localPoint.x - x))) / viewportSize));
				}
				else
				{
					int num4 = totalCount;
					if (!(num2 + num * (((scrollDirection != ScrollDirection.Horizontal) ? (localPoint.y - y) : (-(localPoint.x - x))) / viewportSize) > (float)(num4 + -1)))
					{
						position = num2 + num * (((scrollDirection != ScrollDirection.Horizontal) ? (localPoint.y - y) : (-(localPoint.x - x))) / viewportSize) + 0f;
						goto IL_0543;
					}
					num3 = (float)(num4 + -1) - (num2 + num * (((scrollDirection != ScrollDirection.Horizontal) ? (localPoint.y - y) : (-(localPoint.x - x))) / viewportSize));
				}
				position = ((movementType == MovementType.Elastic) ? ((num3 != 0f) ? (num2 + num * (((scrollDirection != ScrollDirection.Horizontal) ? (localPoint.y - y) : (-(localPoint.x - x))) / viewportSize) + num3 - ((!(num3 >= 0f)) ? (-(num * (1f - 1f / (global::System.Math.Abs(num3) * 0.55f / num + 1f)))) : (num * (1f - 1f / (global::System.Math.Abs(num3) * 0.55f / num + 1f))))) : (num2 + num * (((scrollDirection != ScrollDirection.Horizontal) ? (localPoint.y - y) : (-(localPoint.x - x))) / viewportSize) + num3)) : (num2 + num * (((scrollDirection != ScrollDirection.Horizontal) ? (localPoint.y - y) : (-(localPoint.x - x))) / viewportSize) + num3));
			}
			else
			{
				position = num2 + num * (((scrollDirection != ScrollDirection.Horizontal) ? (localPoint.y - y) : (-(localPoint.x - x))) / viewportSize) + 0f;
			}
			IL_0543:
			UpdatePosition(position);
		}

		void global::UnityEngine.EventSystems.IEndDragHandler.OnEndDrag(global::UnityEngine.EventSystems.PointerEventData eventData)
		{
			if (draggable && eventData.button == global::UnityEngine.EventSystems.PointerEventData.InputButton.Left)
			{
				dragging = false;
			}
		}

		private float CalculateOffset(float position)
		{
			if (movementType == MovementType.Unrestricted)
			{
				return 0f;
			}
			if (position < 0f)
			{
				return -position;
			}
			int num = totalCount;
			if (!((float)(num + -1) < position))
			{
				return 0f;
			}
			return (float)(num + -1) - position;
		}

		private void UpdatePosition(float position, bool updateScrollbar = true)
		{
			global::System.Action<float> action = onValueChanged;
			if (action != null)
			{
				currentPosition = position;
				action(position);
			}
			if ((bool)this.scrollbar && updateScrollbar)
			{
				global::UnityEngine.UI.Scrollbar scrollbar = this.scrollbar;
				int num = totalCount;
				float num2 = (float)num + -1f;
				float num3 = 0.0001f;
				float num4 = num2;
				uint num5 = (uint)global::System.BitConverter.SingleToInt32Bits(num4);
				uint num6 = (uint)global::System.BitConverter.SingleToInt32Bits(num3);
				float value;
				if (!(position / ((num4 == num3) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 & num6)) : (((num5 & 0x7FFFFFFF) > 2139095040 && (num5 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : (((num6 & 0x7FFFFFFF) > 2139095040 && (num6 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : (((num5 & 0x7FFFFFFF) > 2139095040) ? (((num6 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num6)) : (((num6 & 0x7FFFFFFF) > 2139095040) ? (((num5 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num5)) : ((!(num4 > num3)) ? num3 : num4)))))) < 0f))
				{
					float num7 = (float)num + -1f;
					float num8 = 0.0001f;
					float num9 = num7;
					uint num10 = (uint)global::System.BitConverter.SingleToInt32Bits(num9);
					uint num11 = (uint)global::System.BitConverter.SingleToInt32Bits(num8);
					float num12 = position / ((num9 == num8) ? global::System.BitConverter.Int32BitsToSingle((int)(num10 & num11)) : (((num10 & 0x7FFFFFFF) > 2139095040 && (num10 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num10 | 0x400000)) : (((num11 & 0x7FFFFFFF) > 2139095040 && (num11 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num11 | 0x400000)) : (((num10 & 0x7FFFFFFF) > 2139095040) ? (((num11 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num10 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num11)) : (((num11 & 0x7FFFFFFF) > 2139095040) ? (((num10 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num11 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num10)) : ((!(num9 > num8)) ? num8 : num9))))));
					float num13 = 1f;
					float num14 = num12;
					uint num15 = (uint)global::System.BitConverter.SingleToInt32Bits(num14);
					uint num16 = (uint)global::System.BitConverter.SingleToInt32Bits(num13);
					value = ((num14 == num13) ? global::System.BitConverter.Int32BitsToSingle((int)(num15 | num16)) : (((num15 & 0x7FFFFFFF) > 2139095040 && (num15 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num15 | 0x400000)) : (((num16 & 0x7FFFFFFF) > 2139095040 && (num16 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num16 | 0x400000)) : (((num15 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num15 | 0x400000)) : (((num16 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num16 | 0x400000)) : ((!(num14 < num13)) ? num13 : num14))))));
				}
				else
				{
					value = 0f;
				}
				scrollbar.value = value;
			}
		}

		private void UpdateSelection(int index)
		{
			onSelectionChanged?.Invoke(index);
		}

		private float RubberDelta(float overStretching, float viewSize)
		{
			return (!(overStretching >= 0f)) ? (-((1f - 1f / (global::System.Math.Abs(overStretching) * 0.55f / viewSize + 1f)) * viewSize)) : ((1f - 1f / (global::System.Math.Abs(overStretching) * 0.55f / viewSize + 1f)) * viewSize);
		}

		private void Update()
		{
			float unscaledDeltaTime = global::UnityEngine.Time.unscaledDeltaTime;
			MovementType movementType = this.movementType;
			float num = currentPosition;
			float num2;
			if (movementType == MovementType.Unrestricted)
			{
				num2 = 0f;
			}
			else if (num < 0f)
			{
				num2 = -num;
			}
			else
			{
				int num3 = totalCount;
				num2 = ((num > (float)(num3 + -1)) ? ((float)(num3 + -1) - num) : 0f);
			}
			AutoScrollState autoScrollState = this.autoScrollState;
			float num4;
			if (autoScrollState.Enable)
			{
				if (autoScrollState.Elastic)
				{
					num4 = global::UnityEngine.Mathf.SmoothDamp(smoothTime: elasticity, current: num, target: num + num2, currentVelocity: ref velocity, maxSpeed: float.PositiveInfinity, deltaTime: unscaledDeltaTime);
					if (global::System.Math.Abs(velocity) < 0.01f)
					{
						double num7;
						if (!(num4 >= 0f))
						{
							if ((((double)num4 != global::System.Math.Truncate(num4)) ? ((double)num4 - global::System.Math.Truncate(num4)) : (((double)num4 == 0.0) ? ((double)num4) : ((!((double)num4 < 0.0)) ? 0.0 : -0.0))) == -0.5)
							{
								double num5 = -1.0;
								double num6 = global::System.Math.Truncate(num4);
								num7 = (((((num6 != num6) ? 0L : ((!(num6 < 9.223372036854776E+18)) ? long.MaxValue : ((num6 > -9.223372036854776E+18) ? ((long)num6) : long.MinValue))) & 1L) != 0L) ? (global::System.Math.Truncate(num4) + num5) : global::System.Math.Truncate(num4));
							}
							else
							{
								num7 = global::System.Math.Ceiling((double)num4 + -0.5);
							}
						}
						else if ((((double)num4 != global::System.Math.Truncate(num4)) ? ((double)num4 - global::System.Math.Truncate(num4)) : (((double)num4 == 0.0) ? ((double)num4) : ((!((double)num4 < 0.0)) ? 0.0 : -0.0))) == 0.5)
						{
							double num5 = 1.0;
							double num8 = global::System.Math.Truncate(num4);
							num7 = (((((num8 != num8) ? 0L : ((!(num8 < 9.223372036854776E+18)) ? long.MaxValue : ((num8 > -9.223372036854776E+18) ? ((long)num8) : long.MinValue))) & 1L) != 0L) ? (global::System.Math.Truncate(num4) + num5) : global::System.Math.Truncate(num4));
						}
						else
						{
							num7 = global::System.Math.Floor((double)num4 + 0.5);
						}
						int num9 = totalCount;
						AutoScrollState autoScrollState2 = this.autoScrollState;
						velocity = 0f;
						autoScrollState2.OnComplete?.Invoke();
						int num10;
						if (num7 == double.PositiveInfinity)
						{
							num10 = int.MinValue;
						}
						else
						{
							double num11 = num7;
							num10 = ((num11 == num11) ? ((!(num11 < 2147483648.0)) ? int.MaxValue : ((num11 > -2147483648.0) ? ((int)num11) : int.MinValue)) : 0);
						}
						int num12;
						if (num10 < 0)
						{
							num12 = 0;
						}
						else
						{
							int num13;
							if (num7 == double.PositiveInfinity)
							{
								num13 = int.MinValue;
							}
							else
							{
								double num14 = num7;
								num13 = ((num14 == num14) ? ((!(num14 < 2147483648.0)) ? int.MaxValue : ((num14 > -2147483648.0) ? ((int)num14) : int.MinValue)) : 0);
							}
							if (num13 > num9 + -1)
							{
								num12 = num9 + -1;
							}
							else if (num7 == double.PositiveInfinity)
							{
								num12 = int.MinValue;
							}
							else
							{
								double num15 = num7;
								num12 = ((num15 == num15) ? ((!(num15 < 2147483648.0)) ? int.MaxValue : ((num15 > -2147483648.0) ? ((int)num15) : int.MinValue)) : 0);
							}
						}
						num4 = num12;
						autoScrollState2.Reset();
					}
				}
				else
				{
					float unscaledTime = global::UnityEngine.Time.unscaledTime;
					AutoScrollState autoScrollState3 = this.autoScrollState;
					float startTime = autoScrollState3.StartTime;
					float duration = autoScrollState3.Duration;
					global::EasingCore.EasingFunction easingFunction = autoScrollState3.EasingFunction;
					float endPosition = autoScrollState3.EndPosition;
					float num16 = scrollStartPosition;
					float num17 = unscaledTime - startTime;
					float num18 = float.Epsilon;
					float num19 = duration;
					uint num20 = (uint)global::System.BitConverter.SingleToInt32Bits(num19);
					uint num21 = (uint)global::System.BitConverter.SingleToInt32Bits(num18);
					float t;
					if (!(num17 / ((num19 == num18) ? global::System.BitConverter.Int32BitsToSingle((int)(num20 & num21)) : (((num20 & 0x7FFFFFFF) > 2139095040 && (num20 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num20 | 0x400000)) : (((num21 & 0x7FFFFFFF) > 2139095040 && (num21 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num21 | 0x400000)) : (((num20 & 0x7FFFFFFF) > 2139095040) ? (((num21 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num20 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num21)) : (((num21 & 0x7FFFFFFF) > 2139095040) ? (((num20 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num21 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num20)) : ((!(num19 > num18)) ? num18 : num19)))))) < 0f))
					{
						float num22 = unscaledTime - startTime;
						float num23 = float.Epsilon;
						float num24 = duration;
						uint num25 = (uint)global::System.BitConverter.SingleToInt32Bits(num24);
						uint num26 = (uint)global::System.BitConverter.SingleToInt32Bits(num23);
						float num27 = num22 / ((num24 == num23) ? global::System.BitConverter.Int32BitsToSingle((int)(num25 & num26)) : (((num25 & 0x7FFFFFFF) > 2139095040 && (num25 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num25 | 0x400000)) : (((num26 & 0x7FFFFFFF) > 2139095040 && (num26 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num26 | 0x400000)) : (((num25 & 0x7FFFFFFF) > 2139095040) ? (((num26 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num25 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num26)) : (((num26 & 0x7FFFFFFF) > 2139095040) ? (((num25 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num26 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num25)) : ((!(num24 > num23)) ? num23 : num24))))));
						float num28 = 1f;
						float num29 = num27;
						uint num30 = (uint)global::System.BitConverter.SingleToInt32Bits(num29);
						uint num31 = (uint)global::System.BitConverter.SingleToInt32Bits(num28);
						t = ((num29 == num28) ? global::System.BitConverter.Int32BitsToSingle((int)(num30 | num31)) : (((num30 & 0x7FFFFFFF) > 2139095040 && (num30 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num30 | 0x400000)) : (((num31 & 0x7FFFFFFF) > 2139095040 && (num31 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num31 | 0x400000)) : (((num30 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num30 | 0x400000)) : (((num31 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num31 | 0x400000)) : ((!(num29 < num28)) ? num28 : num29))))));
					}
					else
					{
						t = 0f;
					}
					float num32 = easingFunction(t);
					float epsilon = global::UnityEngine.Mathf.Epsilon;
					float num33 = unscaledTime - startTime;
					float num34 = float.Epsilon;
					float num35 = duration;
					uint num36 = (uint)global::System.BitConverter.SingleToInt32Bits(num35);
					uint num37 = (uint)global::System.BitConverter.SingleToInt32Bits(num34);
					float num48;
					if (!(num33 / ((num35 == num34) ? global::System.BitConverter.Int32BitsToSingle((int)(num36 & num37)) : (((num36 & 0x7FFFFFFF) > 2139095040 && (num36 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num36 | 0x400000)) : (((num37 & 0x7FFFFFFF) > 2139095040 && (num37 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num37 | 0x400000)) : (((num36 & 0x7FFFFFFF) > 2139095040) ? (((num37 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num36 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num37)) : (((num37 & 0x7FFFFFFF) > 2139095040) ? (((num36 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num37 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num36)) : ((!(num35 > num34)) ? num34 : num35)))))) < 0f))
					{
						float num38 = unscaledTime - startTime;
						float num39 = float.Epsilon;
						float num40 = duration;
						uint num41 = (uint)global::System.BitConverter.SingleToInt32Bits(num40);
						uint num42 = (uint)global::System.BitConverter.SingleToInt32Bits(num39);
						float num43 = num38 / ((num40 == num39) ? global::System.BitConverter.Int32BitsToSingle((int)(num41 & num42)) : (((num41 & 0x7FFFFFFF) > 2139095040 && (num41 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num41 | 0x400000)) : (((num42 & 0x7FFFFFFF) > 2139095040 && (num42 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num42 | 0x400000)) : (((num41 & 0x7FFFFFFF) > 2139095040) ? (((num42 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num41 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num42)) : (((num42 & 0x7FFFFFFF) > 2139095040) ? (((num41 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num42 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num41)) : ((!(num40 > num39)) ? num39 : num40))))));
						float num44 = 1f;
						float num45 = num43;
						uint num46 = (uint)global::System.BitConverter.SingleToInt32Bits(num45);
						uint num47 = (uint)global::System.BitConverter.SingleToInt32Bits(num44);
						num48 = ((num45 == num44) ? global::System.BitConverter.Int32BitsToSingle((int)(num46 | num47)) : (((num46 & 0x7FFFFFFF) > 2139095040 && (num46 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num46 | 0x400000)) : (((num47 & 0x7FFFFFFF) > 2139095040 && (num47 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num47 | 0x400000)) : (((num46 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num46 | 0x400000)) : (((num47 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num47 | 0x400000)) : ((!(num45 < num44)) ? num44 : num45))))));
					}
					else
					{
						num48 = 0f;
					}
					float num49 = global::System.Math.Abs(1f - num48);
					float num50 = unscaledTime - startTime;
					float num51 = float.Epsilon;
					float num52 = duration;
					uint num53 = (uint)global::System.BitConverter.SingleToInt32Bits(num52);
					uint num54 = (uint)global::System.BitConverter.SingleToInt32Bits(num51);
					float value;
					if (!(num50 / ((num52 == num51) ? global::System.BitConverter.Int32BitsToSingle((int)(num53 & num54)) : (((num53 & 0x7FFFFFFF) > 2139095040 && (num53 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num53 | 0x400000)) : (((num54 & 0x7FFFFFFF) > 2139095040 && (num54 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num54 | 0x400000)) : (((num53 & 0x7FFFFFFF) > 2139095040) ? (((num54 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num53 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num54)) : (((num54 & 0x7FFFFFFF) > 2139095040) ? (((num53 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num54 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num53)) : ((!(num52 > num51)) ? num51 : num52)))))) < 0f))
					{
						float num55 = unscaledTime - startTime;
						float num56 = float.Epsilon;
						float num57 = duration;
						uint num58 = (uint)global::System.BitConverter.SingleToInt32Bits(num57);
						uint num59 = (uint)global::System.BitConverter.SingleToInt32Bits(num56);
						float num60 = num55 / ((num57 == num56) ? global::System.BitConverter.Int32BitsToSingle((int)(num58 & num59)) : (((num58 & 0x7FFFFFFF) > 2139095040 && (num58 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num58 | 0x400000)) : (((num59 & 0x7FFFFFFF) > 2139095040 && (num59 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num59 | 0x400000)) : (((num58 & 0x7FFFFFFF) > 2139095040) ? (((num59 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num58 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num59)) : (((num59 & 0x7FFFFFFF) > 2139095040) ? (((num58 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num59 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num58)) : ((!(num57 > num56)) ? num56 : num57))))));
						float num61 = 1f;
						float num62 = num60;
						uint num63 = (uint)global::System.BitConverter.SingleToInt32Bits(num62);
						uint num64 = (uint)global::System.BitConverter.SingleToInt32Bits(num61);
						value = ((num62 == num61) ? global::System.BitConverter.Int32BitsToSingle((int)(num63 | num64)) : (((num63 & 0x7FFFFFFF) > 2139095040 && (num63 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num63 | 0x400000)) : (((num64 & 0x7FFFFFFF) > 2139095040 && (num64 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num64 | 0x400000)) : (((num63 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num63 | 0x400000)) : (((num64 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num64 | 0x400000)) : ((!(num62 < num61)) ? num61 : num62))))));
					}
					else
					{
						value = 0f;
					}
					float num65 = global::System.Math.Abs(value);
					float num66 = 1f;
					float num67 = num65;
					uint num68 = (uint)global::System.BitConverter.SingleToInt32Bits(num67);
					uint num69 = (uint)global::System.BitConverter.SingleToInt32Bits(num66);
					float num90;
					if (((num67 == num66) ? global::System.BitConverter.Int32BitsToSingle((int)(num68 & num69)) : (((num68 & 0x7FFFFFFF) > 2139095040 && (num68 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num68 | 0x400000)) : (((num69 & 0x7FFFFFFF) > 2139095040 && (num69 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num69 | 0x400000)) : (((num68 & 0x7FFFFFFF) > 2139095040) ? (((num69 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num68 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num69)) : (((num69 & 0x7FFFFFFF) > 2139095040) ? (((num68 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num69 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num68)) : ((!(num67 > num66)) ? num66 : num67)))))) * 1E-06f > epsilon * 8f)
					{
						float num70 = unscaledTime - startTime;
						float num71 = float.Epsilon;
						float num72 = duration;
						uint num73 = (uint)global::System.BitConverter.SingleToInt32Bits(num72);
						uint num74 = (uint)global::System.BitConverter.SingleToInt32Bits(num71);
						float value2;
						if (!(num70 / ((num72 == num71) ? global::System.BitConverter.Int32BitsToSingle((int)(num73 & num74)) : (((num73 & 0x7FFFFFFF) > 2139095040 && (num73 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num73 | 0x400000)) : (((num74 & 0x7FFFFFFF) > 2139095040 && (num74 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num74 | 0x400000)) : (((num73 & 0x7FFFFFFF) > 2139095040) ? (((num74 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num73 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num74)) : (((num74 & 0x7FFFFFFF) > 2139095040) ? (((num73 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num74 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num73)) : ((!(num72 > num71)) ? num71 : num72)))))) < 0f))
						{
							float num75 = unscaledTime - startTime;
							float num76 = float.Epsilon;
							float num77 = duration;
							uint num78 = (uint)global::System.BitConverter.SingleToInt32Bits(num77);
							uint num79 = (uint)global::System.BitConverter.SingleToInt32Bits(num76);
							float num80 = num75 / ((num77 == num76) ? global::System.BitConverter.Int32BitsToSingle((int)(num78 & num79)) : (((num78 & 0x7FFFFFFF) > 2139095040 && (num78 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num78 | 0x400000)) : (((num79 & 0x7FFFFFFF) > 2139095040 && (num79 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num79 | 0x400000)) : (((num78 & 0x7FFFFFFF) > 2139095040) ? (((num79 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num78 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num79)) : (((num79 & 0x7FFFFFFF) > 2139095040) ? (((num78 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num79 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num78)) : ((!(num77 > num76)) ? num76 : num77))))));
							float num81 = 1f;
							float num82 = num80;
							uint num83 = (uint)global::System.BitConverter.SingleToInt32Bits(num82);
							uint num84 = (uint)global::System.BitConverter.SingleToInt32Bits(num81);
							value2 = ((num82 == num81) ? global::System.BitConverter.Int32BitsToSingle((int)(num83 | num84)) : (((num83 & 0x7FFFFFFF) > 2139095040 && (num83 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num83 | 0x400000)) : (((num84 & 0x7FFFFFFF) > 2139095040 && (num84 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num84 | 0x400000)) : (((num83 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num83 | 0x400000)) : (((num84 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num84 | 0x400000)) : ((!(num82 < num81)) ? num81 : num82))))));
						}
						else
						{
							value2 = 0f;
						}
						float num85 = global::System.Math.Abs(value2);
						float num86 = 1f;
						float num87 = num85;
						uint num88 = (uint)global::System.BitConverter.SingleToInt32Bits(num87);
						uint num89 = (uint)global::System.BitConverter.SingleToInt32Bits(num86);
						num90 = ((num87 == num86) ? global::System.BitConverter.Int32BitsToSingle((int)(num88 & num89)) : (((num88 & 0x7FFFFFFF) > 2139095040 && (num88 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num88 | 0x400000)) : (((num89 & 0x7FFFFFFF) > 2139095040 && (num89 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num89 | 0x400000)) : (((num88 & 0x7FFFFFFF) > 2139095040) ? (((num89 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num88 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num89)) : (((num89 & 0x7FFFFFFF) > 2139095040) ? (((num88 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num89 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num88)) : ((!(num87 > num86)) ? num86 : num87)))))) * 1E-06f;
					}
					else
					{
						num90 = epsilon * 8f;
					}
					if (!(num49 < num90))
					{
						num4 = num16 + (endPosition - num16) * num32;
					}
					else
					{
						AutoScrollState autoScrollState2 = this.autoScrollState;
						global::System.Action onComplete = autoScrollState2.OnComplete;
						if (onComplete == null)
						{
							num4 = num16 + (endPosition - num16) * num32;
							autoScrollState2.Reset();
						}
						else
						{
							onComplete();
							num4 = num16 + (endPosition - num16) * num32;
							autoScrollState2.Reset();
						}
					}
				}
				goto IL_40f9;
			}
			if (!(dragging || scrolling))
			{
				float epsilon2 = global::UnityEngine.Mathf.Epsilon;
				float num91 = global::System.Math.Abs(0f - num2);
				float num92 = global::System.Math.Abs(num2);
				float num93 = 0f;
				float num94 = num92;
				uint num95 = (uint)global::System.BitConverter.SingleToInt32Bits(num94);
				uint num96 = (uint)global::System.BitConverter.SingleToInt32Bits(num93);
				float num102;
				if (((num94 == num93) ? global::System.BitConverter.Int32BitsToSingle((int)(num95 & num96)) : (((num95 & 0x7FFFFFFF) > 2139095040 && (num95 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num95 | 0x400000)) : (((num96 & 0x7FFFFFFF) > 2139095040 && (num96 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num96 | 0x400000)) : (((num95 & 0x7FFFFFFF) > 2139095040) ? (((num96 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num95 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num96)) : (((num96 & 0x7FFFFFFF) > 2139095040) ? (((num95 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num96 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num95)) : ((!(num94 > num93)) ? num93 : num94)))))) * 1E-06f > epsilon2 * 8f)
				{
					float num97 = global::System.Math.Abs(num2);
					float num98 = 0f;
					float num99 = num97;
					uint num100 = (uint)global::System.BitConverter.SingleToInt32Bits(num99);
					uint num101 = (uint)global::System.BitConverter.SingleToInt32Bits(num98);
					num102 = ((num99 == num98) ? global::System.BitConverter.Int32BitsToSingle((int)(num100 & num101)) : (((num100 & 0x7FFFFFFF) > 2139095040 && (num100 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num100 | 0x400000)) : (((num101 & 0x7FFFFFFF) > 2139095040 && (num101 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num101 | 0x400000)) : (((num100 & 0x7FFFFFFF) > 2139095040) ? (((num101 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num100 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num101)) : (((num101 & 0x7FFFFFFF) > 2139095040) ? (((num100 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num101 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num100)) : ((!(num99 > num98)) ? num98 : num99)))))) * 1E-06f;
				}
				else
				{
					num102 = epsilon2 * 8f;
				}
				if (num91 < num102)
				{
					float num103 = velocity;
					float num104 = global::System.Math.Abs(0f - num103);
					float num105 = global::System.Math.Abs(num103);
					float num106 = 0f;
					float num107 = num105;
					uint num108 = (uint)global::System.BitConverter.SingleToInt32Bits(num107);
					uint num109 = (uint)global::System.BitConverter.SingleToInt32Bits(num106);
					float num115;
					if (((num107 == num106) ? global::System.BitConverter.Int32BitsToSingle((int)(num108 & num109)) : (((num108 & 0x7FFFFFFF) > 2139095040 && (num108 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num108 | 0x400000)) : (((num109 & 0x7FFFFFFF) > 2139095040 && (num109 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num109 | 0x400000)) : (((num108 & 0x7FFFFFFF) > 2139095040) ? (((num109 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num108 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num109)) : (((num109 & 0x7FFFFFFF) > 2139095040) ? (((num108 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num109 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num108)) : ((!(num107 > num106)) ? num106 : num107)))))) * 1E-06f > epsilon2 * 8f)
					{
						float num110 = global::System.Math.Abs(num103);
						float num111 = 0f;
						float num112 = num110;
						uint num113 = (uint)global::System.BitConverter.SingleToInt32Bits(num112);
						uint num114 = (uint)global::System.BitConverter.SingleToInt32Bits(num111);
						num115 = ((num112 == num111) ? global::System.BitConverter.Int32BitsToSingle((int)(num113 & num114)) : (((num113 & 0x7FFFFFFF) > 2139095040 && (num113 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num113 | 0x400000)) : (((num114 & 0x7FFFFFFF) > 2139095040 && (num114 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num114 | 0x400000)) : (((num113 & 0x7FFFFFFF) > 2139095040) ? (((num114 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num113 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num114)) : (((num114 & 0x7FFFFFFF) > 2139095040) ? (((num113 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num114 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num113)) : ((!(num112 > num111)) ? num111 : num112)))))) * 1E-06f;
					}
					else
					{
						num115 = epsilon2 * 8f;
					}
					if (num104 < num115)
					{
						goto IL_410e;
					}
				}
				MovementType movementType2 = this.movementType;
				num4 = currentPosition;
				if (movementType2 == MovementType.Elastic)
				{
					float epsilon3 = global::UnityEngine.Mathf.Epsilon;
					float num116 = global::System.Math.Abs(0f - num2);
					float num117 = global::System.Math.Abs(num2);
					float num118 = 0f;
					float num119 = num117;
					uint num120 = (uint)global::System.BitConverter.SingleToInt32Bits(num119);
					uint num121 = (uint)global::System.BitConverter.SingleToInt32Bits(num118);
					float num127;
					if (((num119 == num118) ? global::System.BitConverter.Int32BitsToSingle((int)(num120 & num121)) : (((num120 & 0x7FFFFFFF) > 2139095040 && (num120 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num120 | 0x400000)) : (((num121 & 0x7FFFFFFF) > 2139095040 && (num121 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num121 | 0x400000)) : (((num120 & 0x7FFFFFFF) > 2139095040) ? (((num121 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num120 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num121)) : (((num121 & 0x7FFFFFFF) > 2139095040) ? (((num120 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num121 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num120)) : ((!(num119 > num118)) ? num118 : num119)))))) * 1E-06f > epsilon3 * 8f)
					{
						float num122 = global::System.Math.Abs(num2);
						float num123 = 0f;
						float num124 = num122;
						uint num125 = (uint)global::System.BitConverter.SingleToInt32Bits(num124);
						uint num126 = (uint)global::System.BitConverter.SingleToInt32Bits(num123);
						num127 = ((num124 == num123) ? global::System.BitConverter.Int32BitsToSingle((int)(num125 & num126)) : (((num125 & 0x7FFFFFFF) > 2139095040 && (num125 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num125 | 0x400000)) : (((num126 & 0x7FFFFFFF) > 2139095040 && (num126 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num126 | 0x400000)) : (((num125 & 0x7FFFFFFF) > 2139095040) ? (((num126 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num125 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num126)) : (((num126 & 0x7FFFFFFF) > 2139095040) ? (((num125 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num126 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num125)) : ((!(num124 > num123)) ? num123 : num124)))))) * 1E-06f;
					}
					else
					{
						num127 = epsilon3 * 8f;
					}
					if (!(num116 < num127))
					{
						this.autoScrollState.Reset();
						AutoScrollState autoScrollState4 = this.autoScrollState;
						autoScrollState4.Enable = true;
						autoScrollState4.Elastic = true;
						double num130;
						if (!(num4 >= 0f))
						{
							if ((((double)num4 != global::System.Math.Truncate(num4)) ? ((double)num4 - global::System.Math.Truncate(num4)) : (((double)num4 == 0.0) ? ((double)num4) : ((!((double)num4 < 0.0)) ? 0.0 : -0.0))) == -0.5)
							{
								double num128 = -1.0;
								double num129 = global::System.Math.Truncate(num4);
								num130 = (((((num129 != num129) ? 0L : ((!(num129 < 9.223372036854776E+18)) ? long.MaxValue : ((num129 > -9.223372036854776E+18) ? ((long)num129) : long.MinValue))) & 1L) != 0L) ? (global::System.Math.Truncate(num4) + num128) : global::System.Math.Truncate(num4));
							}
							else
							{
								num130 = global::System.Math.Ceiling((double)num4 + -0.5);
							}
						}
						else if ((((double)num4 != global::System.Math.Truncate(num4)) ? ((double)num4 - global::System.Math.Truncate(num4)) : (((double)num4 == 0.0) ? ((double)num4) : ((!((double)num4 < 0.0)) ? 0.0 : -0.0))) == 0.5)
						{
							double num128 = 1.0;
							double num131 = global::System.Math.Truncate(num4);
							num130 = (((((num131 != num131) ? 0L : ((!(num131 < 9.223372036854776E+18)) ? long.MaxValue : ((num131 > -9.223372036854776E+18) ? ((long)num131) : long.MinValue))) & 1L) != 0L) ? (global::System.Math.Truncate(num4) + num128) : global::System.Math.Truncate(num4));
						}
						else
						{
							num130 = global::System.Math.Floor((double)num4 + 0.5);
						}
						global::System.Action<int> action = onSelectionChanged;
						if (action != null)
						{
							int num132 = totalCount;
							int num133;
							if (num130 == double.PositiveInfinity)
							{
								num133 = int.MinValue;
							}
							else
							{
								double num134 = num130;
								num133 = ((num134 == num134) ? ((!(num134 < 2147483648.0)) ? int.MaxValue : ((num134 > -2147483648.0) ? ((int)num134) : int.MinValue)) : 0);
							}
							int obj;
							if (num133 < 0)
							{
								obj = 0;
							}
							else
							{
								int num135;
								if (num130 == double.PositiveInfinity)
								{
									num135 = int.MinValue;
								}
								else
								{
									double num136 = num130;
									num135 = ((num136 == num136) ? ((!(num136 < 2147483648.0)) ? int.MaxValue : ((num136 > -2147483648.0) ? ((int)num136) : int.MinValue)) : 0);
								}
								if (num135 > num132 + -1)
								{
									obj = num132 + -1;
								}
								else if (num130 == double.PositiveInfinity)
								{
									obj = int.MinValue;
								}
								else
								{
									double num137 = num130;
									obj = ((num137 == num137) ? ((!(num137 < 2147483648.0)) ? int.MaxValue : ((num137 > -2147483648.0) ? ((int)num137) : int.MinValue)) : 0);
								}
							}
							action(obj);
						}
						goto IL_338e;
					}
				}
				if (inertia)
				{
					float value3 = decelerationRate;
					float num138 = velocity;
					float num139 = global::ReSekai.Decompiler.NativeImports.powf(value3, unscaledDeltaTime);
					Snap snap = this.snap;
					velocity = ((!(global::System.Math.Abs(num138 * num139) < 0.001f)) ? (num138 * num139) : 0f);
					if (!snap.Enable)
					{
						num4 += unscaledDeltaTime * ((!(global::System.Math.Abs(num138 * num139) < 0.001f)) ? (num138 * num139) : 0f);
					}
					else
					{
						float velocityThreshold = snap.VelocityThreshold;
						if (!(global::System.Math.Abs((!(global::System.Math.Abs(num138 * num139) < 0.001f)) ? (num138 * num139) : 0f) < velocityThreshold))
						{
							num4 += unscaledDeltaTime * ((!(global::System.Math.Abs(num138 * num139) < 0.001f)) ? (num138 * num139) : 0f);
						}
						else
						{
							float num140 = currentPosition;
							double num143;
							if (!(num140 >= 0f))
							{
								if ((((double)num140 != global::System.Math.Truncate(num140)) ? ((double)num140 - global::System.Math.Truncate(num140)) : (((double)num140 == 0.0) ? ((double)num140) : ((!((double)num140 < 0.0)) ? 0.0 : -0.0))) == -0.5)
								{
									double num141 = -1.0;
									double num142 = global::System.Math.Truncate(num140);
									num143 = (((((num142 != num142) ? 0L : ((!(num142 < 9.223372036854776E+18)) ? long.MaxValue : ((num142 > -9.223372036854776E+18) ? ((long)num142) : long.MinValue))) & 1L) != 0L) ? (global::System.Math.Truncate(num140) + num141) : global::System.Math.Truncate(num140));
								}
								else
								{
									num143 = global::System.Math.Ceiling((double)num140 + -0.5);
								}
							}
							else if ((((double)num140 != global::System.Math.Truncate(num140)) ? ((double)num140 - global::System.Math.Truncate(num140)) : (((double)num140 == 0.0) ? ((double)num140) : ((!((double)num140 < 0.0)) ? 0.0 : -0.0))) == 0.5)
							{
								double num141 = 1.0;
								double num144 = global::System.Math.Truncate(num140);
								num143 = (((((num144 != num144) ? 0L : ((!(num144 < 9.223372036854776E+18)) ? long.MaxValue : ((num144 > -9.223372036854776E+18) ? ((long)num144) : long.MinValue))) & 1L) != 0L) ? (global::System.Math.Truncate(num140) + num141) : global::System.Math.Truncate(num140));
							}
							else
							{
								num143 = global::System.Math.Floor((double)num140 + 0.5);
							}
							Snap snap2 = this.snap;
							global::EasingCore.Ease easing = snap2.Easing;
							float duration2 = snap2.Duration;
							global::EasingCore.EasingFunction easingFunction2 = global::EasingCore.Easing.Get(easing);
							float position;
							if (num143 == double.PositiveInfinity)
							{
								position = -2.1474836E+09f;
							}
							else
							{
								double num145 = num143;
								position = ((num145 == num145) ? ((!(num145 < 2147483648.0)) ? int.MaxValue : ((num145 > -2147483648.0) ? ((int)num145) : int.MinValue)) : 0);
							}
							ScrollTo(position, duration2, easingFunction2);
							num4 += unscaledDeltaTime * ((!(global::System.Math.Abs(num138 * num139) < 0.001f)) ? (num138 * num139) : 0f);
						}
					}
				}
				else
				{
					velocity = 0f;
				}
				goto IL_338e;
			}
			IL_410e:
			float num146;
			if (!this.autoScrollState.Enable)
			{
				if (!dragging && !scrolling)
				{
					num146 = currentPosition;
					scrolling = false;
					prevPosition = num146;
					return;
				}
				if (!inertia)
				{
					num146 = currentPosition;
					scrolling = false;
					prevPosition = num146;
					return;
				}
				float num147 = prevPosition;
				float num148 = currentPosition;
				float num149 = velocity;
				float num155;
				if (!(unscaledDeltaTime * 10f < 0f))
				{
					float num150 = unscaledDeltaTime * 10f;
					float num151 = 1f;
					float num152 = num150;
					uint num153 = (uint)global::System.BitConverter.SingleToInt32Bits(num152);
					uint num154 = (uint)global::System.BitConverter.SingleToInt32Bits(num151);
					num155 = ((num152 == num151) ? global::System.BitConverter.Int32BitsToSingle((int)(num153 | num154)) : (((num153 & 0x7FFFFFFF) > 2139095040 && (num153 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num153 | 0x400000)) : (((num154 & 0x7FFFFFFF) > 2139095040 && (num154 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num154 | 0x400000)) : (((num153 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num153 | 0x400000)) : (((num154 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num154 | 0x400000)) : ((!(num152 < num151)) ? num151 : num152))))));
				}
				else
				{
					num155 = 0f;
				}
				velocity = num149 + num155 * ((num148 - num147) / unscaledDeltaTime - num149);
			}
			num146 = currentPosition;
			scrolling = false;
			prevPosition = num146;
			return;
			IL_40f9:
			UpdatePosition(num4);
			goto IL_410e;
			IL_338e:
			float num156 = velocity;
			float epsilon4 = global::UnityEngine.Mathf.Epsilon;
			float num157 = global::System.Math.Abs(0f - num156);
			float num158 = global::System.Math.Abs(num156);
			float num159 = 0f;
			float num160 = num158;
			uint num161 = (uint)global::System.BitConverter.SingleToInt32Bits(num160);
			uint num162 = (uint)global::System.BitConverter.SingleToInt32Bits(num159);
			float num168;
			if (((num160 == num159) ? global::System.BitConverter.Int32BitsToSingle((int)(num161 & num162)) : (((num161 & 0x7FFFFFFF) > 2139095040 && (num161 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num161 | 0x400000)) : (((num162 & 0x7FFFFFFF) > 2139095040 && (num162 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num162 | 0x400000)) : (((num161 & 0x7FFFFFFF) > 2139095040) ? (((num162 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num161 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num162)) : (((num162 & 0x7FFFFFFF) > 2139095040) ? (((num161 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num162 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num161)) : ((!(num160 > num159)) ? num159 : num160)))))) * 1E-06f > epsilon4 * 8f)
			{
				float num163 = global::System.Math.Abs(num156);
				float num164 = 0f;
				float num165 = num163;
				uint num166 = (uint)global::System.BitConverter.SingleToInt32Bits(num165);
				uint num167 = (uint)global::System.BitConverter.SingleToInt32Bits(num164);
				num168 = ((num165 == num164) ? global::System.BitConverter.Int32BitsToSingle((int)(num166 & num167)) : (((num166 & 0x7FFFFFFF) > 2139095040 && (num166 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num166 | 0x400000)) : (((num167 & 0x7FFFFFFF) > 2139095040 && (num167 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num167 | 0x400000)) : (((num166 & 0x7FFFFFFF) > 2139095040) ? (((num167 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num166 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num167)) : (((num167 & 0x7FFFFFFF) > 2139095040) ? (((num166 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num167 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num166)) : ((!(num165 > num164)) ? num164 : num165)))))) * 1E-06f;
			}
			else
			{
				num168 = epsilon4 * 8f;
			}
			if (num157 < num168)
			{
				goto IL_410e;
			}
			if (this.movementType == MovementType.Clamped)
			{
				float num169;
				if (num4 < 0f)
				{
					num169 = -num4;
				}
				else
				{
					int num170 = totalCount;
					num169 = ((num4 > (float)(num170 + -1)) ? ((float)(num170 + -1) - num4) : 0f);
				}
				float num171 = global::System.Math.Abs(0f - (num4 + num169));
				float num172 = global::System.Math.Abs(num4 + num169);
				float num173 = 0f;
				float num174 = num172;
				uint num175 = (uint)global::System.BitConverter.SingleToInt32Bits(num174);
				uint num176 = (uint)global::System.BitConverter.SingleToInt32Bits(num173);
				float num182;
				if (((num174 == num173) ? global::System.BitConverter.Int32BitsToSingle((int)(num175 & num176)) : (((num175 & 0x7FFFFFFF) > 2139095040 && (num175 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num175 | 0x400000)) : (((num176 & 0x7FFFFFFF) > 2139095040 && (num176 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num176 | 0x400000)) : (((num175 & 0x7FFFFFFF) > 2139095040) ? (((num176 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num175 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num176)) : (((num176 & 0x7FFFFFFF) > 2139095040) ? (((num175 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num176 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num175)) : ((!(num174 > num173)) ? num173 : num174)))))) * 1E-06f > epsilon4 * 8f)
				{
					float num177 = global::System.Math.Abs(num4 + num169);
					float num178 = 0f;
					float num179 = num177;
					uint num180 = (uint)global::System.BitConverter.SingleToInt32Bits(num179);
					uint num181 = (uint)global::System.BitConverter.SingleToInt32Bits(num178);
					num182 = ((num179 == num178) ? global::System.BitConverter.Int32BitsToSingle((int)(num180 & num181)) : (((num180 & 0x7FFFFFFF) > 2139095040 && (num180 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num180 | 0x400000)) : (((num181 & 0x7FFFFFFF) > 2139095040 && (num181 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num181 | 0x400000)) : (((num180 & 0x7FFFFFFF) > 2139095040) ? (((num181 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num180 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num181)) : (((num181 & 0x7FFFFFFF) > 2139095040) ? (((num180 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num181 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num180)) : ((!(num179 > num178)) ? num178 : num179)))))) * 1E-06f;
				}
				else
				{
					num182 = epsilon4 * 8f;
				}
				if (!(num171 < num182))
				{
					int num183 = totalCount;
					if (!(global::System.Math.Abs((float)num183 + -1f - (num4 + num169)) < ((!(((!(global::System.Math.Abs(num4 + num169) > global::System.Math.Abs((float)num183 + -1f))) ? global::System.Math.Abs((float)num183 + -1f) : global::System.Math.Abs(num4 + num169)) * 1E-06f > epsilon4 * 8f)) ? (epsilon4 * 8f) : (((!(global::System.Math.Abs(num4 + num169) > global::System.Math.Abs((float)num183 + -1f))) ? global::System.Math.Abs((float)num183 + -1f) : global::System.Math.Abs(num4 + num169)) * 1E-06f))))
					{
						num4 += num169;
						goto IL_40f9;
					}
				}
				velocity = 0f;
				double num186;
				if (!(num4 + num169 >= 0f))
				{
					if ((((double)(num4 + num169) != global::System.Math.Truncate(num4 + num169)) ? ((double)(num4 + num169) - global::System.Math.Truncate(num4 + num169)) : (((double)(num4 + num169) == 0.0) ? ((double)(num4 + num169)) : ((!((double)(num4 + num169) < 0.0)) ? 0.0 : -0.0))) == -0.5)
					{
						double num184 = -1.0;
						double num185 = global::System.Math.Truncate(num4 + num169);
						num186 = (((((num185 != num185) ? 0L : ((!(num185 < 9.223372036854776E+18)) ? long.MaxValue : ((num185 > -9.223372036854776E+18) ? ((long)num185) : long.MinValue))) & 1L) != 0L) ? (global::System.Math.Truncate(num4 + num169) + num184) : global::System.Math.Truncate(num4 + num169));
					}
					else
					{
						num186 = global::System.Math.Ceiling((double)(num4 + num169) + -0.5);
					}
				}
				else if ((((double)(num4 + num169) != global::System.Math.Truncate(num4 + num169)) ? ((double)(num4 + num169) - global::System.Math.Truncate(num4 + num169)) : (((double)(num4 + num169) == 0.0) ? ((double)(num4 + num169)) : ((!((double)(num4 + num169) < 0.0)) ? 0.0 : -0.0))) == 0.5)
				{
					double num184 = 1.0;
					double num187 = global::System.Math.Truncate(num4 + num169);
					num186 = (((((num187 != num187) ? 0L : ((!(num187 < 9.223372036854776E+18)) ? long.MaxValue : ((num187 > -9.223372036854776E+18) ? ((long)num187) : long.MinValue))) & 1L) != 0L) ? (global::System.Math.Truncate(num4 + num169) + num184) : global::System.Math.Truncate(num4 + num169));
				}
				else
				{
					num186 = global::System.Math.Floor((double)(num4 + num169) + 0.5);
				}
				global::System.Action<int> action2 = onSelectionChanged;
				if (action2 == null)
				{
					num4 += num169;
				}
				else
				{
					int obj2;
					if (num186 == double.PositiveInfinity)
					{
						obj2 = int.MinValue;
					}
					else
					{
						double num188 = num186;
						obj2 = ((num188 == num188) ? ((!(num188 < 2147483648.0)) ? int.MaxValue : ((num188 > -2147483648.0) ? ((int)num188) : int.MinValue)) : 0);
					}
					action2(obj2);
					num4 += num169;
				}
			}
			goto IL_40f9;
		}

		private float CalculateMovementAmount(float sourcePosition, float destPosition)
		{
			MovementType movementType = this.movementType;
			int num = totalCount;
			if (movementType != MovementType.Unrestricted)
			{
				return ((destPosition < 0f) ? 0f : ((!((float)(num + -1) < destPosition)) ? destPosition : ((float)(num + -1)))) - sourcePosition;
			}
			float num2;
			float num3;
			if (num > 0)
			{
				num2 = ((!(destPosition < 0f)) ? global::ReSekai.Decompiler.NativeImports.fmodf(destPosition, num) : (global::ReSekai.Decompiler.NativeImports.fmodf(destPosition + 1f, num) + (float)(num + -1)));
				num3 = ((!(sourcePosition < 0f)) ? global::ReSekai.Decompiler.NativeImports.fmodf(sourcePosition, num) : (global::ReSekai.Decompiler.NativeImports.fmodf(sourcePosition + 1f, num) + (float)(num + -1)));
			}
			else
			{
				num2 = 0f;
				num3 = 0f;
			}
			if (!(global::System.Math.Abs(num2 - num3) > (float)num * 0.5f))
			{
				return num2 - num3;
			}
			return (!(num2 - num3 <= 0f)) ? (-((float)num - global::System.Math.Abs(num2 - num3))) : ((float)num - global::System.Math.Abs(num2 - num3));
		}

		private float CircularPosition(float p, int size)
		{
			if (size >= 1)
			{
				if (p < 0f)
				{
					return global::ReSekai.Decompiler.NativeImports.fmodf(p + 1f, size) + (float)(size + -1);
				}
				return global::ReSekai.Decompiler.NativeImports.fmodf(p, size);
			}
			return 0f;
		}
	}
}
