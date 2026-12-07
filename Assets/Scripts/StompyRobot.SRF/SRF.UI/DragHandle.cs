using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace SRF.UI
{
	public class DragHandle : global::UnityEngine.MonoBehaviour, global::UnityEngine.EventSystems.IBeginDragHandler, global::UnityEngine.EventSystems.IEventSystemHandler, global::UnityEngine.EventSystems.IEndDragHandler, global::UnityEngine.EventSystems.IDragHandler
	{
		private global::UnityEngine.UI.CanvasScaler _canvasScaler;

		private float _delta;

		private float _startValue;

		public global::UnityEngine.RectTransform.Axis Axis;

		public bool Invert;

		public float MaxSize = -1f;

		public global::UnityEngine.UI.LayoutElement TargetLayoutElement;

		public global::UnityEngine.RectTransform TargetRectTransform;

		private float Mult => Invert ? (-1f) : 1f;

		public void OnBeginDrag(global::UnityEngine.EventSystems.PointerEventData eventData)
		{
			if (Verify())
			{
				_startValue = GetCurrentValue();
				_delta = 0f;
			}
		}

		public void OnDrag(global::UnityEngine.EventSystems.PointerEventData eventData)
		{
			if (Verify())
			{
				global::UnityEngine.RectTransform.Axis axis = Axis;
				float x = eventData.delta.x;
				float y = eventData.delta.y;
				float num;
				if (!(_canvasScaler != null))
				{
					num = ((axis != global::UnityEngine.RectTransform.Axis.Horizontal) ? y : x) + 0f;
				}
				else
				{
					float scaleFactor = _canvasScaler.scaleFactor;
					num = (((axis != global::UnityEngine.RectTransform.Axis.Horizontal) ? y : x) + 0f) / scaleFactor;
				}
				bool invert = Invert;
				float delta = _delta;
				float startValue = _startValue;
				_delta = delta + (invert ? (-num) : num);
				float minSize = GetMinSize();
				float maxSize = MaxSize;
				SetCurrentValue((startValue + (delta + (invert ? (-num) : num)) < minSize) ? minSize : ((!(startValue + (delta + (invert ? (-num) : num)) > ((!(maxSize > 0f)) ? float.MaxValue : maxSize))) ? (startValue + (delta + (invert ? (-num) : num))) : ((!(maxSize > 0f)) ? float.MaxValue : maxSize)));
			}
		}

		public void OnEndDrag(global::UnityEngine.EventSystems.PointerEventData eventData)
		{
			if (Verify())
			{
				float delta = _delta;
				float startValue = _startValue;
				float minSize = GetMinSize();
				SetCurrentValue((!(startValue + delta > minSize)) ? minSize : (startValue + delta));
				_delta = 0f;
				CommitCurrentValue();
			}
		}

		private void Start()
		{
			bool flag = Verify();
			_canvasScaler = GetComponentInParent<global::UnityEngine.UI.CanvasScaler>();
		}

		private bool Verify()
		{
			if (TargetLayoutElement == null)
			{
				if (!(TargetRectTransform == null))
				{
					return true;
				}
				global::UnityEngine.Debug.LogWarning("DragHandle: TargetLayoutElement and TargetRectTransform are both null. Disabling behaviour.");
				enabled = false;
				return false;
			}
			return true;
		}

		private float GetCurrentValue()
		{
			if (TargetLayoutElement != null)
			{
				global::UnityEngine.UI.LayoutElement targetLayoutElement = TargetLayoutElement;
				if (Axis != global::UnityEngine.RectTransform.Axis.Horizontal)
				{
					return targetLayoutElement.preferredHeight;
				}
				return targetLayoutElement.preferredWidth;
			}
			if (TargetRectTransform != null)
			{
				global::UnityEngine.RectTransform targetRectTransform = TargetRectTransform;
				global::UnityEngine.RectTransform.Axis axis = Axis;
				global::UnityEngine.Vector2 sizeDelta = targetRectTransform.sizeDelta;
				if (axis != global::UnityEngine.RectTransform.Axis.Horizontal)
				{
					return sizeDelta.y;
				}
				return sizeDelta.x;
			}
			throw new global::System.InvalidOperationException();
		}

		private void SetCurrentValue(float value)
		{
			if (TargetLayoutElement != null)
			{
				global::UnityEngine.UI.LayoutElement targetLayoutElement = TargetLayoutElement;
				if (Axis != global::UnityEngine.RectTransform.Axis.Horizontal)
				{
					targetLayoutElement.preferredHeight = value;
				}
				else
				{
					targetLayoutElement.preferredWidth = value;
				}
				return;
			}
			if (TargetRectTransform != null)
			{
				global::UnityEngine.Vector2 sizeDelta = TargetRectTransform.sizeDelta;
				global::UnityEngine.RectTransform targetRectTransform = TargetRectTransform;
				global::UnityEngine.RectTransform.Axis axis = Axis;
				targetRectTransform.sizeDelta = new global::UnityEngine.Vector2
				{
					x = global::System.BitConverter.Int32BitsToSingle((int)(((axis != global::UnityEngine.RectTransform.Axis.Horizontal) ? ((uint)global::System.BitConverter.SingleToInt32Bits(sizeDelta.x) | ((ulong)(uint)global::System.BitConverter.SingleToInt32Bits(value) << 32)) : ((uint)global::System.BitConverter.SingleToInt32Bits(value) | ((ulong)(uint)global::System.BitConverter.SingleToInt32Bits(sizeDelta.y) << 32))) & 0xFFFFFFFFL)),
					y = global::System.BitConverter.Int32BitsToSingle((int)(((axis != global::UnityEngine.RectTransform.Axis.Horizontal) ? ((uint)global::System.BitConverter.SingleToInt32Bits(sizeDelta.x) | ((ulong)(uint)global::System.BitConverter.SingleToInt32Bits(value) << 32)) : ((uint)global::System.BitConverter.SingleToInt32Bits(value) | ((ulong)(uint)global::System.BitConverter.SingleToInt32Bits(sizeDelta.y) << 32))) >> 32))
				};
				return;
			}
			throw new global::System.InvalidOperationException();
		}

		private void CommitCurrentValue()
		{
			if (TargetLayoutElement != null)
			{
				global::UnityEngine.UI.LayoutElement targetLayoutElement = TargetLayoutElement;
				global::UnityEngine.RectTransform.Axis axis = Axis;
				global::UnityEngine.Vector2 sizeDelta = ((global::UnityEngine.RectTransform)targetLayoutElement.transform).sizeDelta;
				if (axis != global::UnityEngine.RectTransform.Axis.Horizontal)
				{
					targetLayoutElement.preferredHeight = sizeDelta.y;
				}
				else
				{
					targetLayoutElement.preferredWidth = sizeDelta.x;
				}
			}
		}

		private float GetMinSize()
		{
			if (TargetLayoutElement == null)
			{
				return 0f;
			}
			global::UnityEngine.UI.LayoutElement targetLayoutElement = TargetLayoutElement;
			if (Axis != global::UnityEngine.RectTransform.Axis.Horizontal)
			{
				return targetLayoutElement.minHeight;
			}
			return targetLayoutElement.minWidth;
		}

		private float GetMaxSize()
		{
			float maxSize = MaxSize;
			return (!(maxSize > 0f)) ? float.MaxValue : maxSize;
		}
	}
}
