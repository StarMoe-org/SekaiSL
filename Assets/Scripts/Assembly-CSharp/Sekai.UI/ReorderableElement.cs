using System;
using Beebyte.Obfuscator;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Sekai.UI
{
	public class ReorderableElement : global::UnityEngine.MonoBehaviour, global::UnityEngine.EventSystems.IPointerDownHandler, global::UnityEngine.EventSystems.IEventSystemHandler, global::UnityEngine.EventSystems.IPointerUpHandler, global::UnityEngine.EventSystems.IPointerClickHandler, global::UnityEngine.EventSystems.IBeginDragHandler, global::UnityEngine.EventSystems.IDragHandler, global::UnityEngine.EventSystems.IEndDragHandler
	{
		[global::UnityEngine.SerializeField]
		private bool interactable = true;

		[global::UnityEngine.SerializeField]
		private bool draggable = true;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Vector3 draggingScale;

		private ReorderableList list;

		private bool isPointerDown;

		private int pointerId;

		private float pointerDownTime;

		private bool isDragging;

		private global::UnityEngine.UI.Selectable[] selectableComponents;

		private global::UnityEngine.EventSystems.PointerEventData lastEventData;

		private global::UnityEngine.RectTransform rectTransform;

		private global::UnityEngine.Vector2 dragOffsetPosition;

		public global::UnityEngine.RectTransform RectTransform
		{
			get
			{
				if (this.rectTransform == null)
				{
					global::UnityEngine.Transform transform = base.transform;
					if (transform is not null)
					{
						this.rectTransform = transform as global::UnityEngine.RectTransform;
						global::UnityEngine.RectTransform rectTransform = transform as global::UnityEngine.RectTransform;
					}
					else
					{
						this.rectTransform = null;
					}
				}
				return this.rectTransform;
			}
		}

		public bool Interactable
		{
			get
			{
				return interactable;
			}
			set
			{
				global::UnityEngine.UI.Selectable[] array = selectableComponents;
				if (array != null)
				{
					int num = 0;
					long num2 = 0L;
					while (true)
					{
						if (num >= array.Length)
						{
							interactable = value;
							return;
						}
						array[(nint)num2].interactable = value;
						array = selectableComponents;
						if (array == null)
						{
							break;
						}
						num++;
						num2++;
					}
					interactable = value;
				}
				else
				{
					interactable = value;
				}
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

		public bool IsMoving { get; private set; }

		public global::UnityEngine.Vector2 MoveDirection { get; private set; }

		private void Awake()
		{
			list = GetComponentInParent<ReorderableList>();
			selectableComponents = GetComponentsInChildren<global::UnityEngine.UI.Selectable>();
		}

		private void Update()
		{
			if (!interactable || !list.CanControlElement(this) || !isPointerDown)
			{
				return;
			}
			ReorderableList reorderableList = list;
			if (!reorderableList.Orderable && draggable)
			{
				float num = pointerDownTime;
				if (num > reorderableList.LongPressTimeSec)
				{
					isPointerDown = false;
					reorderableList.BeginOrder(this, null);
					transform.localScale = draggingScale;
					num = pointerDownTime;
				}
				pointerDownTime = num + global::UnityEngine.Time.deltaTime;
			}
		}

		public void OnPointerDown(global::UnityEngine.EventSystems.PointerEventData eventData)
		{
			if (!interactable || !list.CanControlElement(this))
			{
				return;
			}
			if (!isPointerDown)
			{
				if (isDragging)
				{
					lastEventData = eventData;
					return;
				}
				int num = eventData.pointerId;
				if ((uint)(num + 1) > 1u)
				{
					lastEventData = eventData;
					return;
				}
				pointerId = num;
				pointerDownTime = 0f;
				isDragging = false;
				isPointerDown = true;
				IsMoving = false;
			}
			lastEventData = eventData;
		}

		public void OnPointerUp(global::UnityEngine.EventSystems.PointerEventData eventData)
		{
			if (interactable && list.CanControlElement(this))
			{
				if (!isDragging && !eventData.hovered.Contains(eventData.pointerPress))
				{
					lastEventData = eventData;
				}
				isPointerDown = false;
				transform.localScale = global::UnityEngine.Vector3.one;
				ReorderableList reorderableList = list;
				IsMoving = false;
				if (reorderableList.Orderable && !isDragging)
				{
					reorderableList.EndOrder(this, eventData);
				}
			}
		}

		[global::Beebyte.Obfuscator.SkipAttribute]
		public void OnPointerClick(global::UnityEngine.EventSystems.PointerEventData eventData)
		{
			if (!interactable || !list.CanControlElement(this) || eventData.pointerId != pointerId)
			{
				return;
			}
			ReorderableList reorderableList = list;
			if (!reorderableList.Orderable)
			{
				if (isDragging)
				{
					lastEventData = eventData;
					return;
				}
				reorderableList.SelectTo(this, null);
			}
			lastEventData = eventData;
		}

		[global::Beebyte.Obfuscator.SkipAttribute]
		public void OnBeginDrag(global::UnityEngine.EventSystems.PointerEventData eventData)
		{
			if (!interactable || !list.CanControlElement(this) || eventData.pointerId != pointerId)
			{
				return;
			}
			ReorderableList reorderableList = list;
			if (!reorderableList.Orderable)
			{
				reorderableList.ScrollRect.OnBeginDrag(eventData);
				isPointerDown = false;
			}
			if (draggable)
			{
				global::UnityEngine.Vector2 vector;
				if (list.ScreenPointToLocalPoint(eventData.position, out var localPoint))
				{
					global::UnityEngine.Vector3 localPosition = RectTransform.localPosition;
					vector = new global::UnityEngine.Vector2
					{
						x = localPosition.x - localPoint.x,
						y = localPosition.y - localPoint.y
					};
				}
				else
				{
					vector = global::UnityEngine.Vector2.zero;
				}
				dragOffsetPosition = vector;
			}
			lastEventData = eventData;
			isDragging = true;
			IsMoving = false;
		}

		[global::Beebyte.Obfuscator.SkipAttribute]
		public void OnDrag(global::UnityEngine.EventSystems.PointerEventData eventData)
		{
			if (!interactable || !list.CanControlElement(this) || eventData.pointerId != pointerId)
			{
				return;
			}
			ReorderableList reorderableList = list;
			if (reorderableList.Orderable)
			{
				global::UnityEngine.Vector2 localPoint;
				if (!draggable)
				{
					reorderableList.ScrollRect.OnDrag(eventData);
				}
				else if (reorderableList.ScreenPointToLocalPoint(eventData.position, out localPoint))
				{
					global::UnityEngine.Vector3 localPosition = RectTransform.localPosition;
					global::UnityEngine.UI.ScrollRect scrollRect = list.ScrollRect;
					float num;
					if (scrollRect.vertical)
					{
						float y = dragOffsetPosition.y;
						num = localPoint.y + y;
					}
					else
					{
						num = localPosition.y;
					}
					float num2;
					if (!scrollRect.horizontal)
					{
						num2 = localPosition.x;
					}
					else
					{
						float x = dragOffsetPosition.x;
						num2 = localPoint.x + x;
					}
					global::UnityEngine.Vector3 localPosition2 = RectTransform.localPosition;
					IsMoving = IsMoving | ((num2 - localPosition2.x) * (num2 - localPosition2.x) + (num - localPosition2.y) * (num - localPosition2.y) > 0.1f);
					float y2;
					float x2;
					if ((float)global::System.Math.Sqrt((num2 - localPosition2.x) * (num2 - localPosition2.x) + (num - localPosition2.y) * (num - localPosition2.y)) > 1E-05f)
					{
						float num3 = (num2 - localPosition2.x) / (float)global::System.Math.Sqrt((num2 - localPosition2.x) * (num2 - localPosition2.x) + (num - localPosition2.y) * (num - localPosition2.y));
						y2 = (num - localPosition2.y) / (float)global::System.Math.Sqrt((num2 - localPosition2.x) * (num2 - localPosition2.x) + (num - localPosition2.y) * (num - localPosition2.y));
						x2 = num3;
					}
					else
					{
						x2 = global::UnityEngine.Vector2.zero.x;
						y2 = global::UnityEngine.Vector2.zero.y;
					}
					MoveDirection = new global::UnityEngine.Vector2
					{
						x = x2,
						y = y2
					};
					RectTransform.localPosition = new global::UnityEngine.Vector3
					{
						x = num2,
						y = num,
						z = localPosition.z
					};
				}
			}
			else
			{
				reorderableList.ScrollRect.OnDrag(eventData);
			}
			lastEventData = eventData;
		}

		[global::Beebyte.Obfuscator.SkipAttribute]
		public void OnEndDrag(global::UnityEngine.EventSystems.PointerEventData eventData)
		{
			if (!interactable || !list.CanControlElement(this))
			{
				return;
			}
			ReorderableList reorderableList = list;
			if (reorderableList.Orderable)
			{
				if (!draggable)
				{
					reorderableList.ScrollRect.OnEndDrag(eventData);
				}
				else
				{
					reorderableList.EndOrder(this, null);
				}
			}
			else
			{
				reorderableList.ScrollRect.OnEndDrag(eventData);
			}
			lastEventData = eventData;
			isPointerDown = false;
			pointerDownTime = 0f;
			isDragging = false;
			IsMoving = false;
		}

		public ReorderableElement()
		{
			global::UnityEngine.Vector3 one = global::UnityEngine.Vector3.one;
			pointerId = int.MinValue;
			draggingScale = one;
			dragOffsetPosition = global::UnityEngine.Vector2.zero;
		}
	}
}
