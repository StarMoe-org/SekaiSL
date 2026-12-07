using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Events;
using UnityEngine.UI;

namespace SRF.UI
{
	[global::UnityEngine.AddComponentMenu("SRF/UI/Spinner")]
	public class SRSpinner : global::UnityEngine.UI.Selectable, global::UnityEngine.EventSystems.IDragHandler, global::UnityEngine.EventSystems.IEventSystemHandler, global::UnityEngine.EventSystems.IBeginDragHandler
	{
		[global::System.SerializableAttribute]
		public class SpinEvent : global::UnityEngine.Events.UnityEvent
		{
		}

		private float _dragDelta;

		[global::UnityEngine.SerializeField]
		private SpinEvent _onSpinDecrement = new SpinEvent();

		[global::UnityEngine.SerializeField]
		private SpinEvent _onSpinIncrement = new SpinEvent();

		public float DragThreshold = 20f;

		public SpinEvent OnSpinIncrement
		{
			get
			{
				return _onSpinIncrement;
			}
			set
			{
				_onSpinIncrement = value;
			}
		}

		public SpinEvent OnSpinDecrement
		{
			get
			{
				return _onSpinDecrement;
			}
			set
			{
				_onSpinDecrement = value;
			}
		}

		public void OnBeginDrag(global::UnityEngine.EventSystems.PointerEventData eventData)
		{
			_dragDelta = 0f;
		}

		public void OnDrag(global::UnityEngine.EventSystems.PointerEventData eventData)
		{
			if (!interactable)
			{
				return;
			}
			float dragDelta = _dragDelta;
			float x = eventData.delta.x;
			float dragThreshold = DragThreshold;
			_dragDelta = dragDelta + x;
			if (!(global::System.Math.Abs(dragDelta + x) > dragThreshold))
			{
				return;
			}
			if (dragDelta + x >= 0f)
			{
				int amount;
				if ((float)global::System.Math.Floor(global::System.Math.Abs(dragDelta + x) / dragThreshold) == float.PositiveInfinity)
				{
					amount = int.MinValue;
				}
				else
				{
					float num = (float)global::System.Math.Floor(global::System.Math.Abs(dragDelta + x) / dragThreshold);
					amount = ((num == num) ? ((!(num < 2.1474836E+09f)) ? int.MaxValue : ((num > -2.1474836E+09f) ? ((int)num) : int.MinValue)) : 0);
				}
				OnIncrement(amount);
			}
			else
			{
				int amount2;
				if ((float)global::System.Math.Floor(global::System.Math.Abs(dragDelta + x) / dragThreshold) == float.PositiveInfinity)
				{
					amount2 = int.MinValue;
				}
				else
				{
					float num2 = (float)global::System.Math.Floor(global::System.Math.Abs(dragDelta + x) / dragThreshold);
					amount2 = ((num2 == num2) ? ((!(num2 < 2.1474836E+09f)) ? int.MaxValue : ((num2 > -2.1474836E+09f) ? ((int)num2) : int.MinValue)) : 0);
				}
				OnDecrement(amount2);
			}
			float dragThreshold2 = DragThreshold;
			float dragDelta2 = _dragDelta;
			float num5;
			if (dragDelta + x >= 0f)
			{
				int num3;
				if ((float)global::System.Math.Floor(global::System.Math.Abs(dragDelta + x) / dragThreshold) == float.PositiveInfinity)
				{
					num3 = int.MinValue;
				}
				else
				{
					float num4 = (float)global::System.Math.Floor(global::System.Math.Abs(dragDelta + x) / dragThreshold);
					num3 = ((num4 == num4) ? ((!(num4 < 2.1474836E+09f)) ? int.MaxValue : ((num4 > -2.1474836E+09f) ? ((int)num4) : int.MinValue)) : 0);
				}
				num5 = dragThreshold2 * (float)num3;
			}
			else
			{
				int num6;
				if ((float)global::System.Math.Floor(global::System.Math.Abs(dragDelta + x) / dragThreshold) == float.PositiveInfinity)
				{
					num6 = int.MinValue;
				}
				else
				{
					float num7 = (float)global::System.Math.Floor(global::System.Math.Abs(dragDelta + x) / dragThreshold);
					num6 = ((num7 == num7) ? ((!(num7 < 2.1474836E+09f)) ? int.MaxValue : ((num7 > -2.1474836E+09f) ? ((int)num7) : int.MinValue)) : 0);
				}
				num5 = -(dragThreshold2 * (float)num6);
			}
			_dragDelta = dragDelta2 - num5;
		}

		private void OnIncrement(int amount)
		{
			if (amount < 1)
			{
				return;
			}
			int num = amount;
			while (true)
			{
				_onSpinIncrement.Invoke();
				if (num == 1)
				{
					break;
				}
				num += -1;
			}
		}

		private void OnDecrement(int amount)
		{
			if (amount < 1)
			{
				return;
			}
			int num = amount;
			while (true)
			{
				_onSpinDecrement.Invoke();
				if (num == 1)
				{
					break;
				}
				num += -1;
			}
		}
	}
}
