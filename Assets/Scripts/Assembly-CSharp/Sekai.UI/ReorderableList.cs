using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Sekai.UI
{
	[global::UnityEngine.RequireComponent(typeof(global::UnityEngine.UI.ScrollRect))]
	public class ReorderableList : global::UnityEngine.MonoBehaviour
	{
		[global::System.SerializableAttribute]
		public class OnChangeModeCallback : global::UnityEngine.Events.UnityEvent<bool>
		{
		}

		[global::System.SerializableAttribute]
		public class OnReorderCallback : global::UnityEngine.Events.UnityEvent<int>
		{
		}

		public enum ELayout
		{
			Unidirectional,
			Grid
		}

		private readonly string EMPTY_CONTENT_NAME = "Empty";

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.UI.ScrollRect scrollRect;

		[global::UnityEngine.SerializeField]
		private bool interactable = true;

		[global::UnityEngine.SerializeField]
		[global::UnityEngine.RangeAttribute(0f, 1f)]
		private float outOfRangeScrollSpeed = 1f;

		[global::UnityEngine.SerializeField]
		private float longPressTimeSec = 0.4f;

		[global::UnityEngine.SerializeField]
		private float outOfRangeScrollTimeSecToMaxSpeed = 1f;

		[global::UnityEngine.SerializeField]
		private ELayout layoutType;

		[global::UnityEngine.SerializeField]
		private bool neutralGridReorderable;

		[global::UnityEngine.MinAttribute(1f)]
		[global::UnityEngine.SerializeField]
		private int columnCountPerStep = 1;

		[global::UnityEngine.SerializeField]
		private OnChangeModeCallback onChangeMode;

		[global::UnityEngine.SerializeField]
		private OnReorderCallback onSelect;

		[global::UnityEngine.SerializeField]
		private OnReorderCallback onBeginOrder;

		[global::UnityEngine.SerializeField]
		private OnReorderCallback onUpdateOrder;

		[global::UnityEngine.SerializeField]
		private OnReorderCallback onEndOrder;

		private global::UnityEngine.GameObject emptyContent;

		private bool orderable;

		private global::UnityEngine.Canvas canvas;

		private float outOfRangeProcessTimeSec;

		public OnChangeModeCallback OnChangeMode => onChangeMode;

		public OnReorderCallback OnSelect => onSelect;

		public OnReorderCallback OnBeginOrder => onBeginOrder;

		public OnReorderCallback OnUpdateOrder => onUpdateOrder;

		public OnReorderCallback OnEndOrder => onEndOrder;

		public int ElementCount => scrollRect.content.childCount;

		public float LongPressTimeSec
		{
			get
			{
				return longPressTimeSec;
			}
			set
			{
				longPressTimeSec = value;
			}
		}

		public global::UnityEngine.UI.ScrollRect ScrollRect => scrollRect;

		public ReorderableElement ActiveOrderableElement { get; private set; }

		public bool Interactable
		{
			get
			{
				return interactable;
			}
			set
			{
				interactable = value;
				ReorderableElement[] componentsInChildren = GetComponentsInChildren<ReorderableElement>();
				if (componentsInChildren.Length >= 1)
				{
					long num = 0L;
					int num2 = 0;
					while (true)
					{
						componentsInChildren[(nint)num].Interactable = value;
						if (num2 + 1 >= componentsInChildren.Length)
						{
							break;
						}
						num = (uint)(num2 + 1);
						num2++;
					}
				}
				if (!value && ActiveOrderableElement != null)
				{
					EndOrder(ActiveOrderableElement, null);
				}
			}
		}

		public bool Orderable
		{
			get
			{
				return orderable;
			}
			private set
			{
				if (orderable != value)
				{
					onChangeMode.Invoke(value);
				}
				orderable = value;
			}
		}

		public void AddElement(global::UnityEngine.GameObject element)
		{
			element.transform.SetParent(scrollRect.content);
			element.transform.SetAsLastSibling();
		}

		public void AddElementRange(global::System.Collections.Generic.IEnumerable<global::UnityEngine.GameObject> elements)
		{
			foreach (global::UnityEngine.GameObject element in elements)
			{
				AddElement(element);
			}
		}

		public void ClearElement()
		{
			ActiveOrderableElement = null;
			UnityEngine.Object.Destroy(emptyContent);
			int childCount = scrollRect.content.childCount;
			if (childCount + -1 < 0)
			{
				return;
			}
			int num = childCount + -1;
			while (true)
			{
				UnityEngine.Object.Destroy(scrollRect.content.GetChild(num).gameObject);
				if (num + -1 < 0)
				{
					break;
				}
				num += -1;
			}
		}

		public void RemoveElementAt(int index)
		{
			UnityEngine.Object.Destroy(scrollRect.content.GetChild(index).gameObject);
		}

		public bool CanControlElement(ReorderableElement element)
		{
			if (ActiveOrderableElement == null)
			{
				return true;
			}
			return ActiveOrderableElement == element;
		}

		public void SelectTo(ReorderableElement element, global::UnityEngine.EventSystems.PointerEventData eventData)
		{
			onSelect.Invoke(element.transform.GetSiblingIndex());
		}

		public void BeginOrder(ReorderableElement element, global::UnityEngine.EventSystems.PointerEventData eventData)
		{
			Orderable = true;
			ActiveOrderableElement = element;
			int siblingIndex = element.transform.GetSiblingIndex();
			onBeginOrder.Invoke(siblingIndex);
			emptyContent = CreateEmptySpace(element.gameObject);
		}

		public void EndOrder(ReorderableElement element, global::UnityEngine.EventSystems.PointerEventData eventData)
		{
			ActiveOrderableElement = null;
			Orderable = false;
			scrollRect.velocity = global::UnityEngine.Vector2.zero;
			DestroyEmptySpace(element);
			StartCoroutine(DelayCallFunction(() =>
			{
				ReorderableList reorderableList = this;
				ReorderableElement reorderableElement = element;
				reorderableList.onEndOrder.Invoke(reorderableElement.transform.GetSiblingIndex());
			}));
		}

		public global::UnityEngine.GameObject GetElementOf(int index)
		{
			return scrollRect.content.GetChild(index).gameObject;
		}

		public bool ScreenPointToLocalPoint(global::UnityEngine.Vector2 inputScreenPoint, out global::UnityEngine.Vector2 localPoint)
		{
			if (canvas == null)
			{
				canvas = GetComponentInParent<global::UnityEngine.Canvas>();
			}
			global::UnityEngine.UI.ScrollRect scrollRect = this.scrollRect;
			return global::UnityEngine.RectTransformUtility.ScreenPointToLocalPointInRectangle(scrollRect.viewport, inputScreenPoint, canvas.worldCamera, out localPoint);
		}

		private void Awake()
		{
			Interactable = interactable;
		}

		private void LateUpdate()
		{
			float num170 = default;
			float num169 = default;
			float num168 = default;
			global::UnityEngine.Vector2 vector = default;
			if (ActiveOrderableElement == null)
			{
				return;
			}
			ReorderableElement reorderableElement = ActiveOrderableElement;
			if (!reorderableElement.IsMoving)
			{
				return;
			}
			global::UnityEngine.Vector2 anchoredPosition = reorderableElement.RectTransform.anchoredPosition;
			int childCount = this.scrollRect.content.childCount;
			global::UnityEngine.Rect rect = this.scrollRect.content.rect;
			int num148;
			if (layoutType == ELayout.Grid)
			{
				global::UnityEngine.Vector2 anchoredPosition2 = this.scrollRect.content.anchoredPosition;
				global::UnityEngine.Rect rect2 = ActiveOrderableElement.RectTransform.rect;
				global::UnityEngine.Vector2 pivot = ActiveOrderableElement.RectTransform.pivot;
				float x = global::UnityEngine.Vector2.one.x;
				float y = global::UnityEngine.Vector2.one.y;
				float x2 = global::UnityEngine.Vector2.zero.x;
				float y2 = global::UnityEngine.Vector2.zero.y;
				int num = columnCountPerStep;
				double num4;
				if (!(((!(((!((anchoredPosition.x - ((rect.x + (rect.width + rect.x)) * 0.5f + anchoredPosition2.x) + rect2.width * pivot.x) / rect.width < x)) ? x : ((anchoredPosition.x - ((rect.x + (rect.width + rect.x)) * 0.5f + anchoredPosition2.x) + rect2.width * pivot.x) / rect.width)) > x2)) ? x2 : ((!((anchoredPosition.x - ((rect.x + (rect.width + rect.x)) * 0.5f + anchoredPosition2.x) + rect2.width * pivot.x) / rect.width < x)) ? x : ((anchoredPosition.x - ((rect.x + (rect.width + rect.x)) * 0.5f + anchoredPosition2.x) + rect2.width * pivot.x) / rect.width))) / (1f / (float)num) >= 0f))
				{
					if ((((double)(((!(((!((anchoredPosition.x - ((rect.x + (rect.width + rect.x)) * 0.5f + anchoredPosition2.x) + rect2.width * pivot.x) / rect.width < x)) ? x : ((anchoredPosition.x - ((rect.x + (rect.width + rect.x)) * 0.5f + anchoredPosition2.x) + rect2.width * pivot.x) / rect.width)) > x2)) ? x2 : ((!((anchoredPosition.x - ((rect.x + (rect.width + rect.x)) * 0.5f + anchoredPosition2.x) + rect2.width * pivot.x) / rect.width < x)) ? x : ((anchoredPosition.x - ((rect.x + (rect.width + rect.x)) * 0.5f + anchoredPosition2.x) + rect2.width * pivot.x) / rect.width))) / (1f / (float)num)) != global::System.Math.Truncate(((!(((!((anchoredPosition.x - ((rect.x + (rect.width + rect.x)) * 0.5f + anchoredPosition2.x) + rect2.width * pivot.x) / rect.width < x)) ? x : ((anchoredPosition.x - ((rect.x + (rect.width + rect.x)) * 0.5f + anchoredPosition2.x) + rect2.width * pivot.x) / rect.width)) > x2)) ? x2 : ((!((anchoredPosition.x - ((rect.x + (rect.width + rect.x)) * 0.5f + anchoredPosition2.x) + rect2.width * pivot.x) / rect.width < x)) ? x : ((anchoredPosition.x - ((rect.x + (rect.width + rect.x)) * 0.5f + anchoredPosition2.x) + rect2.width * pivot.x) / rect.width))) / (1f / (float)num))) ? ((double)(((!(((!((anchoredPosition.x - ((rect.x + (rect.width + rect.x)) * 0.5f + anchoredPosition2.x) + rect2.width * pivot.x) / rect.width < x)) ? x : ((anchoredPosition.x - ((rect.x + (rect.width + rect.x)) * 0.5f + anchoredPosition2.x) + rect2.width * pivot.x) / rect.width)) > x2)) ? x2 : ((!((anchoredPosition.x - ((rect.x + (rect.width + rect.x)) * 0.5f + anchoredPosition2.x) + rect2.width * pivot.x) / rect.width < x)) ? x : ((anchoredPosition.x - ((rect.x + (rect.width + rect.x)) * 0.5f + anchoredPosition2.x) + rect2.width * pivot.x) / rect.width))) / (1f / (float)num)) - global::System.Math.Truncate(((!(((!((anchoredPosition.x - ((rect.x + (rect.width + rect.x)) * 0.5f + anchoredPosition2.x) + rect2.width * pivot.x) / rect.width < x)) ? x : ((anchoredPosition.x - ((rect.x + (rect.width + rect.x)) * 0.5f + anchoredPosition2.x) + rect2.width * pivot.x) / rect.width)) > x2)) ? x2 : ((!((anchoredPosition.x - ((rect.x + (rect.width + rect.x)) * 0.5f + anchoredPosition2.x) + rect2.width * pivot.x) / rect.width < x)) ? x : ((anchoredPosition.x - ((rect.x + (rect.width + rect.x)) * 0.5f + anchoredPosition2.x) + rect2.width * pivot.x) / rect.width))) / (1f / (float)num))) : (((double)(((!(((!((anchoredPosition.x - ((rect.x + (rect.width + rect.x)) * 0.5f + anchoredPosition2.x) + rect2.width * pivot.x) / rect.width < x)) ? x : ((anchoredPosition.x - ((rect.x + (rect.width + rect.x)) * 0.5f + anchoredPosition2.x) + rect2.width * pivot.x) / rect.width)) > x2)) ? x2 : ((!((anchoredPosition.x - ((rect.x + (rect.width + rect.x)) * 0.5f + anchoredPosition2.x) + rect2.width * pivot.x) / rect.width < x)) ? x : ((anchoredPosition.x - ((rect.x + (rect.width + rect.x)) * 0.5f + anchoredPosition2.x) + rect2.width * pivot.x) / rect.width))) / (1f / (float)num)) == 0.0) ? ((double)(((!(((!((anchoredPosition.x - ((rect.x + (rect.width + rect.x)) * 0.5f + anchoredPosition2.x) + rect2.width * pivot.x) / rect.width < x)) ? x : ((anchoredPosition.x - ((rect.x + (rect.width + rect.x)) * 0.5f + anchoredPosition2.x) + rect2.width * pivot.x) / rect.width)) > x2)) ? x2 : ((!((anchoredPosition.x - ((rect.x + (rect.width + rect.x)) * 0.5f + anchoredPosition2.x) + rect2.width * pivot.x) / rect.width < x)) ? x : ((anchoredPosition.x - ((rect.x + (rect.width + rect.x)) * 0.5f + anchoredPosition2.x) + rect2.width * pivot.x) / rect.width))) / (1f / (float)num))) : ((!((double)(((!(((!((anchoredPosition.x - ((rect.x + (rect.width + rect.x)) * 0.5f + anchoredPosition2.x) + rect2.width * pivot.x) / rect.width < x)) ? x : ((anchoredPosition.x - ((rect.x + (rect.width + rect.x)) * 0.5f + anchoredPosition2.x) + rect2.width * pivot.x) / rect.width)) > x2)) ? x2 : ((!((anchoredPosition.x - ((rect.x + (rect.width + rect.x)) * 0.5f + anchoredPosition2.x) + rect2.width * pivot.x) / rect.width < x)) ? x : ((anchoredPosition.x - ((rect.x + (rect.width + rect.x)) * 0.5f + anchoredPosition2.x) + rect2.width * pivot.x) / rect.width))) / (1f / (float)num)) < 0.0)) ? 0.0 : -0.0))) == -0.5)
					{
						double num2 = -1.0;
						double num3 = global::System.Math.Truncate(((!(((!((anchoredPosition.x - ((rect.x + (rect.width + rect.x)) * 0.5f + anchoredPosition2.x) + rect2.width * pivot.x) / rect.width < x)) ? x : ((anchoredPosition.x - ((rect.x + (rect.width + rect.x)) * 0.5f + anchoredPosition2.x) + rect2.width * pivot.x) / rect.width)) > x2)) ? x2 : ((!((anchoredPosition.x - ((rect.x + (rect.width + rect.x)) * 0.5f + anchoredPosition2.x) + rect2.width * pivot.x) / rect.width < x)) ? x : ((anchoredPosition.x - ((rect.x + (rect.width + rect.x)) * 0.5f + anchoredPosition2.x) + rect2.width * pivot.x) / rect.width))) / (1f / (float)num));
						num4 = (((((num3 != num3) ? 0L : ((!(num3 < 9.223372036854776E+18)) ? long.MaxValue : ((num3 > -9.223372036854776E+18) ? ((long)num3) : long.MinValue))) & 1L) != 0L) ? (global::System.Math.Truncate(((!(((!((anchoredPosition.x - ((rect.x + (rect.width + rect.x)) * 0.5f + anchoredPosition2.x) + rect2.width * pivot.x) / rect.width < x)) ? x : ((anchoredPosition.x - ((rect.x + (rect.width + rect.x)) * 0.5f + anchoredPosition2.x) + rect2.width * pivot.x) / rect.width)) > x2)) ? x2 : ((!((anchoredPosition.x - ((rect.x + (rect.width + rect.x)) * 0.5f + anchoredPosition2.x) + rect2.width * pivot.x) / rect.width < x)) ? x : ((anchoredPosition.x - ((rect.x + (rect.width + rect.x)) * 0.5f + anchoredPosition2.x) + rect2.width * pivot.x) / rect.width))) / (1f / (float)num)) + num2) : global::System.Math.Truncate(((!(((!((anchoredPosition.x - ((rect.x + (rect.width + rect.x)) * 0.5f + anchoredPosition2.x) + rect2.width * pivot.x) / rect.width < x)) ? x : ((anchoredPosition.x - ((rect.x + (rect.width + rect.x)) * 0.5f + anchoredPosition2.x) + rect2.width * pivot.x) / rect.width)) > x2)) ? x2 : ((!((anchoredPosition.x - ((rect.x + (rect.width + rect.x)) * 0.5f + anchoredPosition2.x) + rect2.width * pivot.x) / rect.width < x)) ? x : ((anchoredPosition.x - ((rect.x + (rect.width + rect.x)) * 0.5f + anchoredPosition2.x) + rect2.width * pivot.x) / rect.width))) / (1f / (float)num)));
					}
					else
					{
						num4 = global::System.Math.Ceiling((double)(((!(((!((anchoredPosition.x - ((rect.x + (rect.width + rect.x)) * 0.5f + anchoredPosition2.x) + rect2.width * pivot.x) / rect.width < x)) ? x : ((anchoredPosition.x - ((rect.x + (rect.width + rect.x)) * 0.5f + anchoredPosition2.x) + rect2.width * pivot.x) / rect.width)) > x2)) ? x2 : ((!((anchoredPosition.x - ((rect.x + (rect.width + rect.x)) * 0.5f + anchoredPosition2.x) + rect2.width * pivot.x) / rect.width < x)) ? x : ((anchoredPosition.x - ((rect.x + (rect.width + rect.x)) * 0.5f + anchoredPosition2.x) + rect2.width * pivot.x) / rect.width))) / (1f / (float)num)) + -0.5);
					}
				}
				else if ((((double)(((!(((!((anchoredPosition.x - ((rect.x + (rect.width + rect.x)) * 0.5f + anchoredPosition2.x) + rect2.width * pivot.x) / rect.width < x)) ? x : ((anchoredPosition.x - ((rect.x + (rect.width + rect.x)) * 0.5f + anchoredPosition2.x) + rect2.width * pivot.x) / rect.width)) > x2)) ? x2 : ((!((anchoredPosition.x - ((rect.x + (rect.width + rect.x)) * 0.5f + anchoredPosition2.x) + rect2.width * pivot.x) / rect.width < x)) ? x : ((anchoredPosition.x - ((rect.x + (rect.width + rect.x)) * 0.5f + anchoredPosition2.x) + rect2.width * pivot.x) / rect.width))) / (1f / (float)num)) != global::System.Math.Truncate(((!(((!((anchoredPosition.x - ((rect.x + (rect.width + rect.x)) * 0.5f + anchoredPosition2.x) + rect2.width * pivot.x) / rect.width < x)) ? x : ((anchoredPosition.x - ((rect.x + (rect.width + rect.x)) * 0.5f + anchoredPosition2.x) + rect2.width * pivot.x) / rect.width)) > x2)) ? x2 : ((!((anchoredPosition.x - ((rect.x + (rect.width + rect.x)) * 0.5f + anchoredPosition2.x) + rect2.width * pivot.x) / rect.width < x)) ? x : ((anchoredPosition.x - ((rect.x + (rect.width + rect.x)) * 0.5f + anchoredPosition2.x) + rect2.width * pivot.x) / rect.width))) / (1f / (float)num))) ? ((double)(((!(((!((anchoredPosition.x - ((rect.x + (rect.width + rect.x)) * 0.5f + anchoredPosition2.x) + rect2.width * pivot.x) / rect.width < x)) ? x : ((anchoredPosition.x - ((rect.x + (rect.width + rect.x)) * 0.5f + anchoredPosition2.x) + rect2.width * pivot.x) / rect.width)) > x2)) ? x2 : ((!((anchoredPosition.x - ((rect.x + (rect.width + rect.x)) * 0.5f + anchoredPosition2.x) + rect2.width * pivot.x) / rect.width < x)) ? x : ((anchoredPosition.x - ((rect.x + (rect.width + rect.x)) * 0.5f + anchoredPosition2.x) + rect2.width * pivot.x) / rect.width))) / (1f / (float)num)) - global::System.Math.Truncate(((!(((!((anchoredPosition.x - ((rect.x + (rect.width + rect.x)) * 0.5f + anchoredPosition2.x) + rect2.width * pivot.x) / rect.width < x)) ? x : ((anchoredPosition.x - ((rect.x + (rect.width + rect.x)) * 0.5f + anchoredPosition2.x) + rect2.width * pivot.x) / rect.width)) > x2)) ? x2 : ((!((anchoredPosition.x - ((rect.x + (rect.width + rect.x)) * 0.5f + anchoredPosition2.x) + rect2.width * pivot.x) / rect.width < x)) ? x : ((anchoredPosition.x - ((rect.x + (rect.width + rect.x)) * 0.5f + anchoredPosition2.x) + rect2.width * pivot.x) / rect.width))) / (1f / (float)num))) : (((double)(((!(((!((anchoredPosition.x - ((rect.x + (rect.width + rect.x)) * 0.5f + anchoredPosition2.x) + rect2.width * pivot.x) / rect.width < x)) ? x : ((anchoredPosition.x - ((rect.x + (rect.width + rect.x)) * 0.5f + anchoredPosition2.x) + rect2.width * pivot.x) / rect.width)) > x2)) ? x2 : ((!((anchoredPosition.x - ((rect.x + (rect.width + rect.x)) * 0.5f + anchoredPosition2.x) + rect2.width * pivot.x) / rect.width < x)) ? x : ((anchoredPosition.x - ((rect.x + (rect.width + rect.x)) * 0.5f + anchoredPosition2.x) + rect2.width * pivot.x) / rect.width))) / (1f / (float)num)) == 0.0) ? ((double)(((!(((!((anchoredPosition.x - ((rect.x + (rect.width + rect.x)) * 0.5f + anchoredPosition2.x) + rect2.width * pivot.x) / rect.width < x)) ? x : ((anchoredPosition.x - ((rect.x + (rect.width + rect.x)) * 0.5f + anchoredPosition2.x) + rect2.width * pivot.x) / rect.width)) > x2)) ? x2 : ((!((anchoredPosition.x - ((rect.x + (rect.width + rect.x)) * 0.5f + anchoredPosition2.x) + rect2.width * pivot.x) / rect.width < x)) ? x : ((anchoredPosition.x - ((rect.x + (rect.width + rect.x)) * 0.5f + anchoredPosition2.x) + rect2.width * pivot.x) / rect.width))) / (1f / (float)num))) : ((!((double)(((!(((!((anchoredPosition.x - ((rect.x + (rect.width + rect.x)) * 0.5f + anchoredPosition2.x) + rect2.width * pivot.x) / rect.width < x)) ? x : ((anchoredPosition.x - ((rect.x + (rect.width + rect.x)) * 0.5f + anchoredPosition2.x) + rect2.width * pivot.x) / rect.width)) > x2)) ? x2 : ((!((anchoredPosition.x - ((rect.x + (rect.width + rect.x)) * 0.5f + anchoredPosition2.x) + rect2.width * pivot.x) / rect.width < x)) ? x : ((anchoredPosition.x - ((rect.x + (rect.width + rect.x)) * 0.5f + anchoredPosition2.x) + rect2.width * pivot.x) / rect.width))) / (1f / (float)num)) < 0.0)) ? 0.0 : -0.0))) == 0.5)
				{
					double num2 = 1.0;
					double num5 = global::System.Math.Truncate(((!(((!((anchoredPosition.x - ((rect.x + (rect.width + rect.x)) * 0.5f + anchoredPosition2.x) + rect2.width * pivot.x) / rect.width < x)) ? x : ((anchoredPosition.x - ((rect.x + (rect.width + rect.x)) * 0.5f + anchoredPosition2.x) + rect2.width * pivot.x) / rect.width)) > x2)) ? x2 : ((!((anchoredPosition.x - ((rect.x + (rect.width + rect.x)) * 0.5f + anchoredPosition2.x) + rect2.width * pivot.x) / rect.width < x)) ? x : ((anchoredPosition.x - ((rect.x + (rect.width + rect.x)) * 0.5f + anchoredPosition2.x) + rect2.width * pivot.x) / rect.width))) / (1f / (float)num));
					num4 = (((((num5 != num5) ? 0L : ((!(num5 < 9.223372036854776E+18)) ? long.MaxValue : ((num5 > -9.223372036854776E+18) ? ((long)num5) : long.MinValue))) & 1L) != 0L) ? (global::System.Math.Truncate(((!(((!((anchoredPosition.x - ((rect.x + (rect.width + rect.x)) * 0.5f + anchoredPosition2.x) + rect2.width * pivot.x) / rect.width < x)) ? x : ((anchoredPosition.x - ((rect.x + (rect.width + rect.x)) * 0.5f + anchoredPosition2.x) + rect2.width * pivot.x) / rect.width)) > x2)) ? x2 : ((!((anchoredPosition.x - ((rect.x + (rect.width + rect.x)) * 0.5f + anchoredPosition2.x) + rect2.width * pivot.x) / rect.width < x)) ? x : ((anchoredPosition.x - ((rect.x + (rect.width + rect.x)) * 0.5f + anchoredPosition2.x) + rect2.width * pivot.x) / rect.width))) / (1f / (float)num)) + num2) : global::System.Math.Truncate(((!(((!((anchoredPosition.x - ((rect.x + (rect.width + rect.x)) * 0.5f + anchoredPosition2.x) + rect2.width * pivot.x) / rect.width < x)) ? x : ((anchoredPosition.x - ((rect.x + (rect.width + rect.x)) * 0.5f + anchoredPosition2.x) + rect2.width * pivot.x) / rect.width)) > x2)) ? x2 : ((!((anchoredPosition.x - ((rect.x + (rect.width + rect.x)) * 0.5f + anchoredPosition2.x) + rect2.width * pivot.x) / rect.width < x)) ? x : ((anchoredPosition.x - ((rect.x + (rect.width + rect.x)) * 0.5f + anchoredPosition2.x) + rect2.width * pivot.x) / rect.width))) / (1f / (float)num)));
				}
				else
				{
					num4 = global::System.Math.Floor((double)(((!(((!((anchoredPosition.x - ((rect.x + (rect.width + rect.x)) * 0.5f + anchoredPosition2.x) + rect2.width * pivot.x) / rect.width < x)) ? x : ((anchoredPosition.x - ((rect.x + (rect.width + rect.x)) * 0.5f + anchoredPosition2.x) + rect2.width * pivot.x) / rect.width)) > x2)) ? x2 : ((!((anchoredPosition.x - ((rect.x + (rect.width + rect.x)) * 0.5f + anchoredPosition2.x) + rect2.width * pivot.x) / rect.width < x)) ? x : ((anchoredPosition.x - ((rect.x + (rect.width + rect.x)) * 0.5f + anchoredPosition2.x) + rect2.width * pivot.x) / rect.width))) / (1f / (float)num)) + 0.5);
				}
				int num6 = columnCountPerStep;
				double num9;
				if (!((float)childCount / (float)num6 >= 0f))
				{
					if ((((double)((float)childCount / (float)num6) != global::System.Math.Truncate((float)childCount / (float)num6)) ? ((double)((float)childCount / (float)num6) - global::System.Math.Truncate((float)childCount / (float)num6)) : (((double)((float)childCount / (float)num6) == 0.0) ? ((double)((float)childCount / (float)num6)) : ((!((double)((float)childCount / (float)num6) < 0.0)) ? 0.0 : -0.0))) == -0.5)
					{
						double num7 = -1.0;
						double num8 = global::System.Math.Truncate((float)childCount / (float)num6);
						num9 = (((((num8 != num8) ? 0L : ((!(num8 < 9.223372036854776E+18)) ? long.MaxValue : ((num8 > -9.223372036854776E+18) ? ((long)num8) : long.MinValue))) & 1L) != 0L) ? (global::System.Math.Truncate((float)childCount / (float)num6) + num7) : global::System.Math.Truncate((float)childCount / (float)num6));
					}
					else
					{
						num9 = global::System.Math.Ceiling((double)((float)childCount / (float)num6) + -0.5);
					}
				}
				else if ((((double)((float)childCount / (float)num6) != global::System.Math.Truncate((float)childCount / (float)num6)) ? ((double)((float)childCount / (float)num6) - global::System.Math.Truncate((float)childCount / (float)num6)) : (((double)((float)childCount / (float)num6) == 0.0) ? ((double)((float)childCount / (float)num6)) : ((!((double)((float)childCount / (float)num6) < 0.0)) ? 0.0 : -0.0))) == 0.5)
				{
					double num7 = 1.0;
					double num10 = global::System.Math.Truncate((float)childCount / (float)num6);
					num9 = (((((num10 != num10) ? 0L : ((!(num10 < 9.223372036854776E+18)) ? long.MaxValue : ((num10 > -9.223372036854776E+18) ? ((long)num10) : long.MinValue))) & 1L) != 0L) ? (global::System.Math.Truncate((float)childCount / (float)num6) + num7) : global::System.Math.Truncate((float)childCount / (float)num6));
				}
				else
				{
					num9 = global::System.Math.Floor((double)((float)childCount / (float)num6) + 0.5);
				}
				int num11 = columnCountPerStep;
				int siblingIndex = emptyContent.transform.GetSiblingIndex();
				if (neutralGridReorderable)
				{
					global::UnityEngine.UI.ScrollRect scrollRect = this.scrollRect;
					int num12 = 0;
					while (num12 < scrollRect.content.childCount)
					{
						int num13;
						if (num4 == double.PositiveInfinity)
						{
							num13 = int.MinValue;
						}
						else
						{
							double num14 = num4;
							num13 = ((num14 == num14) ? ((!(num14 < 2147483648.0)) ? int.MaxValue : ((num14 > -2147483648.0) ? ((int)num14) : int.MinValue)) : 0);
						}
						int num15 = num13;
						float num16 = 1f - ((!(((!((anchoredPosition.y - ((rect.y + (rect.height + rect.y)) * 0.5f + anchoredPosition2.y) + rect2.height * pivot.y) / rect.height < y)) ? y : ((anchoredPosition.y - ((rect.y + (rect.height + rect.y)) * 0.5f + anchoredPosition2.y) + rect2.height * pivot.y) / rect.height)) > y2)) ? y2 : ((!((anchoredPosition.y - ((rect.y + (rect.height + rect.y)) * 0.5f + anchoredPosition2.y) + rect2.height * pivot.y) / rect.height < y)) ? y : ((anchoredPosition.y - ((rect.y + (rect.height + rect.y)) * 0.5f + anchoredPosition2.y) + rect2.height * pivot.y) / rect.height)));
						float num17;
						if (num9 == double.PositiveInfinity)
						{
							num17 = -4.656613E-10f;
						}
						else
						{
							double num18 = num9;
							num17 = 1f / (float)((num18 == num18) ? ((!(num18 < 2147483648.0)) ? int.MaxValue : ((num18 > -2147483648.0) ? ((int)num18) : int.MinValue)) : 0);
						}
						int num19;
						if ((float)global::System.Math.Floor(num16 / num17) == float.PositiveInfinity)
						{
							num19 = int.MinValue;
						}
						else
						{
							float num20 = 1f - ((!(((!((anchoredPosition.y - ((rect.y + (rect.height + rect.y)) * 0.5f + anchoredPosition2.y) + rect2.height * pivot.y) / rect.height < y)) ? y : ((anchoredPosition.y - ((rect.y + (rect.height + rect.y)) * 0.5f + anchoredPosition2.y) + rect2.height * pivot.y) / rect.height)) > y2)) ? y2 : ((!((anchoredPosition.y - ((rect.y + (rect.height + rect.y)) * 0.5f + anchoredPosition2.y) + rect2.height * pivot.y) / rect.height < y)) ? y : ((anchoredPosition.y - ((rect.y + (rect.height + rect.y)) * 0.5f + anchoredPosition2.y) + rect2.height * pivot.y) / rect.height)));
							float num21;
							if (num9 == double.PositiveInfinity)
							{
								num21 = -4.656613E-10f;
							}
							else
							{
								double num22 = num9;
								num21 = 1f / (float)((num22 == num22) ? ((!(num22 < 2147483648.0)) ? int.MaxValue : ((num22 > -2147483648.0) ? ((int)num22) : int.MinValue)) : 0);
							}
							float num23 = (float)global::System.Math.Floor(num20 / num21);
							num19 = ((num23 == num23) ? ((!(num23 < 2.1474836E+09f)) ? int.MaxValue : ((num23 > -2.1474836E+09f) ? ((int)num23) : int.MinValue)) : 0);
						}
						int num24;
						if (num15 + num19 * num11 < 0)
						{
							num24 = 0;
						}
						else
						{
							int num25;
							if (num4 == double.PositiveInfinity)
							{
								num25 = int.MinValue;
							}
							else
							{
								double num26 = num4;
								num25 = ((num26 == num26) ? ((!(num26 < 2147483648.0)) ? int.MaxValue : ((num26 > -2147483648.0) ? ((int)num26) : int.MinValue)) : 0);
							}
							int num27 = num25;
							float num28 = 1f - ((!(((!((anchoredPosition.y - ((rect.y + (rect.height + rect.y)) * 0.5f + anchoredPosition2.y) + rect2.height * pivot.y) / rect.height < y)) ? y : ((anchoredPosition.y - ((rect.y + (rect.height + rect.y)) * 0.5f + anchoredPosition2.y) + rect2.height * pivot.y) / rect.height)) > y2)) ? y2 : ((!((anchoredPosition.y - ((rect.y + (rect.height + rect.y)) * 0.5f + anchoredPosition2.y) + rect2.height * pivot.y) / rect.height < y)) ? y : ((anchoredPosition.y - ((rect.y + (rect.height + rect.y)) * 0.5f + anchoredPosition2.y) + rect2.height * pivot.y) / rect.height)));
							float num29;
							if (num9 == double.PositiveInfinity)
							{
								num29 = -4.656613E-10f;
							}
							else
							{
								double num30 = num9;
								num29 = 1f / (float)((num30 == num30) ? ((!(num30 < 2147483648.0)) ? int.MaxValue : ((num30 > -2147483648.0) ? ((int)num30) : int.MinValue)) : 0);
							}
							int num31;
							if ((float)global::System.Math.Floor(num28 / num29) == float.PositiveInfinity)
							{
								num31 = int.MinValue;
							}
							else
							{
								float num32 = 1f - ((!(((!((anchoredPosition.y - ((rect.y + (rect.height + rect.y)) * 0.5f + anchoredPosition2.y) + rect2.height * pivot.y) / rect.height < y)) ? y : ((anchoredPosition.y - ((rect.y + (rect.height + rect.y)) * 0.5f + anchoredPosition2.y) + rect2.height * pivot.y) / rect.height)) > y2)) ? y2 : ((!((anchoredPosition.y - ((rect.y + (rect.height + rect.y)) * 0.5f + anchoredPosition2.y) + rect2.height * pivot.y) / rect.height < y)) ? y : ((anchoredPosition.y - ((rect.y + (rect.height + rect.y)) * 0.5f + anchoredPosition2.y) + rect2.height * pivot.y) / rect.height)));
								float num33;
								if (num9 == double.PositiveInfinity)
								{
									num33 = -4.656613E-10f;
								}
								else
								{
									double num34 = num9;
									num33 = 1f / (float)((num34 == num34) ? ((!(num34 < 2147483648.0)) ? int.MaxValue : ((num34 > -2147483648.0) ? ((int)num34) : int.MinValue)) : 0);
								}
								float num35 = (float)global::System.Math.Floor(num32 / num33);
								num31 = ((num35 == num35) ? ((!(num35 < 2.1474836E+09f)) ? int.MaxValue : ((num35 > -2.1474836E+09f) ? ((int)num35) : int.MinValue)) : 0);
							}
							if (num27 + num31 * num11 > childCount + -1)
							{
								num24 = childCount + -1;
							}
							else
							{
								int num36;
								if (num4 == double.PositiveInfinity)
								{
									num36 = int.MinValue;
								}
								else
								{
									double num37 = num4;
									num36 = ((num37 == num37) ? ((!(num37 < 2147483648.0)) ? int.MaxValue : ((num37 > -2147483648.0) ? ((int)num37) : int.MinValue)) : 0);
								}
								int num38 = num36;
								float num39 = 1f - ((!(((!((anchoredPosition.y - ((rect.y + (rect.height + rect.y)) * 0.5f + anchoredPosition2.y) + rect2.height * pivot.y) / rect.height < y)) ? y : ((anchoredPosition.y - ((rect.y + (rect.height + rect.y)) * 0.5f + anchoredPosition2.y) + rect2.height * pivot.y) / rect.height)) > y2)) ? y2 : ((!((anchoredPosition.y - ((rect.y + (rect.height + rect.y)) * 0.5f + anchoredPosition2.y) + rect2.height * pivot.y) / rect.height < y)) ? y : ((anchoredPosition.y - ((rect.y + (rect.height + rect.y)) * 0.5f + anchoredPosition2.y) + rect2.height * pivot.y) / rect.height)));
								float num40;
								if (num9 == double.PositiveInfinity)
								{
									num40 = -4.656613E-10f;
								}
								else
								{
									double num41 = num9;
									num40 = 1f / (float)((num41 == num41) ? ((!(num41 < 2147483648.0)) ? int.MaxValue : ((num41 > -2147483648.0) ? ((int)num41) : int.MinValue)) : 0);
								}
								int num42;
								if ((float)global::System.Math.Floor(num39 / num40) == float.PositiveInfinity)
								{
									num42 = int.MinValue;
								}
								else
								{
									float num43 = 1f - ((!(((!((anchoredPosition.y - ((rect.y + (rect.height + rect.y)) * 0.5f + anchoredPosition2.y) + rect2.height * pivot.y) / rect.height < y)) ? y : ((anchoredPosition.y - ((rect.y + (rect.height + rect.y)) * 0.5f + anchoredPosition2.y) + rect2.height * pivot.y) / rect.height)) > y2)) ? y2 : ((!((anchoredPosition.y - ((rect.y + (rect.height + rect.y)) * 0.5f + anchoredPosition2.y) + rect2.height * pivot.y) / rect.height < y)) ? y : ((anchoredPosition.y - ((rect.y + (rect.height + rect.y)) * 0.5f + anchoredPosition2.y) + rect2.height * pivot.y) / rect.height)));
									float num44;
									if (num9 == double.PositiveInfinity)
									{
										num44 = -4.656613E-10f;
									}
									else
									{
										double num45 = num9;
										num44 = 1f / (float)((num45 == num45) ? ((!(num45 < 2147483648.0)) ? int.MaxValue : ((num45 > -2147483648.0) ? ((int)num45) : int.MinValue)) : 0);
									}
									float num46 = (float)global::System.Math.Floor(num43 / num44);
									num42 = ((num46 == num46) ? ((!(num46 < 2.1474836E+09f)) ? int.MaxValue : ((num46 > -2.1474836E+09f) ? ((int)num46) : int.MinValue)) : 0);
								}
								num24 = num38 + num42 * num11;
							}
						}
						if (num24 + 1 != num12 + 1)
						{
							scrollRect = this.scrollRect;
							num12++;
							continue;
						}
						global::UnityEngine.RectTransform content = this.scrollRect.content;
						int num47;
						if (num4 == double.PositiveInfinity)
						{
							num47 = int.MinValue;
						}
						else
						{
							double num48 = num4;
							num47 = ((num48 == num48) ? ((!(num48 < 2147483648.0)) ? int.MaxValue : ((num48 > -2147483648.0) ? ((int)num48) : int.MinValue)) : 0);
						}
						int num49 = num47;
						float num50 = 1f - ((!(((!((anchoredPosition.y - ((rect.y + (rect.height + rect.y)) * 0.5f + anchoredPosition2.y) + rect2.height * pivot.y) / rect.height < y)) ? y : ((anchoredPosition.y - ((rect.y + (rect.height + rect.y)) * 0.5f + anchoredPosition2.y) + rect2.height * pivot.y) / rect.height)) > y2)) ? y2 : ((!((anchoredPosition.y - ((rect.y + (rect.height + rect.y)) * 0.5f + anchoredPosition2.y) + rect2.height * pivot.y) / rect.height < y)) ? y : ((anchoredPosition.y - ((rect.y + (rect.height + rect.y)) * 0.5f + anchoredPosition2.y) + rect2.height * pivot.y) / rect.height)));
						float num51;
						if (num9 == double.PositiveInfinity)
						{
							num51 = -4.656613E-10f;
						}
						else
						{
							double num52 = num9;
							num51 = 1f / (float)((num52 == num52) ? ((!(num52 < 2147483648.0)) ? int.MaxValue : ((num52 > -2147483648.0) ? ((int)num52) : int.MinValue)) : 0);
						}
						int num53;
						if ((float)global::System.Math.Floor(num50 / num51) == float.PositiveInfinity)
						{
							num53 = int.MinValue;
						}
						else
						{
							float num54 = 1f - ((!(((!((anchoredPosition.y - ((rect.y + (rect.height + rect.y)) * 0.5f + anchoredPosition2.y) + rect2.height * pivot.y) / rect.height < y)) ? y : ((anchoredPosition.y - ((rect.y + (rect.height + rect.y)) * 0.5f + anchoredPosition2.y) + rect2.height * pivot.y) / rect.height)) > y2)) ? y2 : ((!((anchoredPosition.y - ((rect.y + (rect.height + rect.y)) * 0.5f + anchoredPosition2.y) + rect2.height * pivot.y) / rect.height < y)) ? y : ((anchoredPosition.y - ((rect.y + (rect.height + rect.y)) * 0.5f + anchoredPosition2.y) + rect2.height * pivot.y) / rect.height)));
							float num55;
							if (num9 == double.PositiveInfinity)
							{
								num55 = -4.656613E-10f;
							}
							else
							{
								double num56 = num9;
								num55 = 1f / (float)((num56 == num56) ? ((!(num56 < 2147483648.0)) ? int.MaxValue : ((num56 > -2147483648.0) ? ((int)num56) : int.MinValue)) : 0);
							}
							float num57 = (float)global::System.Math.Floor(num54 / num55);
							num53 = ((num57 == num57) ? ((!(num57 < 2.1474836E+09f)) ? int.MaxValue : ((num57 > -2.1474836E+09f) ? ((int)num57) : int.MinValue)) : 0);
						}
						int index;
						if (num49 + num53 * num11 < 0)
						{
							index = 0;
						}
						else
						{
							int num58;
							if (num4 == double.PositiveInfinity)
							{
								num58 = int.MinValue;
							}
							else
							{
								double num59 = num4;
								num58 = ((num59 == num59) ? ((!(num59 < 2147483648.0)) ? int.MaxValue : ((num59 > -2147483648.0) ? ((int)num59) : int.MinValue)) : 0);
							}
							int num60 = num58;
							float num61 = 1f - ((!(((!((anchoredPosition.y - ((rect.y + (rect.height + rect.y)) * 0.5f + anchoredPosition2.y) + rect2.height * pivot.y) / rect.height < y)) ? y : ((anchoredPosition.y - ((rect.y + (rect.height + rect.y)) * 0.5f + anchoredPosition2.y) + rect2.height * pivot.y) / rect.height)) > y2)) ? y2 : ((!((anchoredPosition.y - ((rect.y + (rect.height + rect.y)) * 0.5f + anchoredPosition2.y) + rect2.height * pivot.y) / rect.height < y)) ? y : ((anchoredPosition.y - ((rect.y + (rect.height + rect.y)) * 0.5f + anchoredPosition2.y) + rect2.height * pivot.y) / rect.height)));
							float num62;
							if (num9 == double.PositiveInfinity)
							{
								num62 = -4.656613E-10f;
							}
							else
							{
								double num63 = num9;
								num62 = 1f / (float)((num63 == num63) ? ((!(num63 < 2147483648.0)) ? int.MaxValue : ((num63 > -2147483648.0) ? ((int)num63) : int.MinValue)) : 0);
							}
							int num64;
							if ((float)global::System.Math.Floor(num61 / num62) == float.PositiveInfinity)
							{
								num64 = int.MinValue;
							}
							else
							{
								float num65 = 1f - ((!(((!((anchoredPosition.y - ((rect.y + (rect.height + rect.y)) * 0.5f + anchoredPosition2.y) + rect2.height * pivot.y) / rect.height < y)) ? y : ((anchoredPosition.y - ((rect.y + (rect.height + rect.y)) * 0.5f + anchoredPosition2.y) + rect2.height * pivot.y) / rect.height)) > y2)) ? y2 : ((!((anchoredPosition.y - ((rect.y + (rect.height + rect.y)) * 0.5f + anchoredPosition2.y) + rect2.height * pivot.y) / rect.height < y)) ? y : ((anchoredPosition.y - ((rect.y + (rect.height + rect.y)) * 0.5f + anchoredPosition2.y) + rect2.height * pivot.y) / rect.height)));
								float num66;
								if (num9 == double.PositiveInfinity)
								{
									num66 = -4.656613E-10f;
								}
								else
								{
									double num67 = num9;
									num66 = 1f / (float)((num67 == num67) ? ((!(num67 < 2147483648.0)) ? int.MaxValue : ((num67 > -2147483648.0) ? ((int)num67) : int.MinValue)) : 0);
								}
								float num68 = (float)global::System.Math.Floor(num65 / num66);
								num64 = ((num68 == num68) ? ((!(num68 < 2.1474836E+09f)) ? int.MaxValue : ((num68 > -2.1474836E+09f) ? ((int)num68) : int.MinValue)) : 0);
							}
							if (num60 + num64 * num11 > childCount + -1)
							{
								index = childCount + -1;
							}
							else
							{
								int num69;
								if (num4 == double.PositiveInfinity)
								{
									num69 = int.MinValue;
								}
								else
								{
									double num70 = num4;
									num69 = ((num70 == num70) ? ((!(num70 < 2147483648.0)) ? int.MaxValue : ((num70 > -2147483648.0) ? ((int)num70) : int.MinValue)) : 0);
								}
								int num71 = num69;
								float num72 = 1f - ((!(((!((anchoredPosition.y - ((rect.y + (rect.height + rect.y)) * 0.5f + anchoredPosition2.y) + rect2.height * pivot.y) / rect.height < y)) ? y : ((anchoredPosition.y - ((rect.y + (rect.height + rect.y)) * 0.5f + anchoredPosition2.y) + rect2.height * pivot.y) / rect.height)) > y2)) ? y2 : ((!((anchoredPosition.y - ((rect.y + (rect.height + rect.y)) * 0.5f + anchoredPosition2.y) + rect2.height * pivot.y) / rect.height < y)) ? y : ((anchoredPosition.y - ((rect.y + (rect.height + rect.y)) * 0.5f + anchoredPosition2.y) + rect2.height * pivot.y) / rect.height)));
								float num73;
								if (num9 == double.PositiveInfinity)
								{
									num73 = -4.656613E-10f;
								}
								else
								{
									double num74 = num9;
									num73 = 1f / (float)((num74 == num74) ? ((!(num74 < 2147483648.0)) ? int.MaxValue : ((num74 > -2147483648.0) ? ((int)num74) : int.MinValue)) : 0);
								}
								int num75;
								if ((float)global::System.Math.Floor(num72 / num73) == float.PositiveInfinity)
								{
									num75 = int.MinValue;
								}
								else
								{
									float num76 = 1f - ((!(((!((anchoredPosition.y - ((rect.y + (rect.height + rect.y)) * 0.5f + anchoredPosition2.y) + rect2.height * pivot.y) / rect.height < y)) ? y : ((anchoredPosition.y - ((rect.y + (rect.height + rect.y)) * 0.5f + anchoredPosition2.y) + rect2.height * pivot.y) / rect.height)) > y2)) ? y2 : ((!((anchoredPosition.y - ((rect.y + (rect.height + rect.y)) * 0.5f + anchoredPosition2.y) + rect2.height * pivot.y) / rect.height < y)) ? y : ((anchoredPosition.y - ((rect.y + (rect.height + rect.y)) * 0.5f + anchoredPosition2.y) + rect2.height * pivot.y) / rect.height)));
									float num77;
									if (num9 == double.PositiveInfinity)
									{
										num77 = -4.656613E-10f;
									}
									else
									{
										double num78 = num9;
										num77 = 1f / (float)((num78 == num78) ? ((!(num78 < 2147483648.0)) ? int.MaxValue : ((num78 > -2147483648.0) ? ((int)num78) : int.MinValue)) : 0);
									}
									float num79 = (float)global::System.Math.Floor(num76 / num77);
									num75 = ((num79 == num79) ? ((!(num79 < 2.1474836E+09f)) ? int.MaxValue : ((num79 > -2.1474836E+09f) ? ((int)num79) : int.MinValue)) : 0);
								}
								index = num71 + num75 * num11;
							}
						}
						content.GetChild(index).SetSiblingIndex(siblingIndex);
						break;
					}
				}
				int num80;
				if (num4 == double.PositiveInfinity)
				{
					num80 = int.MinValue;
				}
				else
				{
					double num81 = num4;
					num80 = ((num81 == num81) ? ((!(num81 < 2147483648.0)) ? int.MaxValue : ((num81 > -2147483648.0) ? ((int)num81) : int.MinValue)) : 0);
				}
				int num82 = num80;
				float num83 = 1f - ((!(((!((anchoredPosition.y - ((rect.y + (rect.height + rect.y)) * 0.5f + anchoredPosition2.y) + rect2.height * pivot.y) / rect.height < y)) ? y : ((anchoredPosition.y - ((rect.y + (rect.height + rect.y)) * 0.5f + anchoredPosition2.y) + rect2.height * pivot.y) / rect.height)) > y2)) ? y2 : ((!((anchoredPosition.y - ((rect.y + (rect.height + rect.y)) * 0.5f + anchoredPosition2.y) + rect2.height * pivot.y) / rect.height < y)) ? y : ((anchoredPosition.y - ((rect.y + (rect.height + rect.y)) * 0.5f + anchoredPosition2.y) + rect2.height * pivot.y) / rect.height)));
				float num84;
				if (num9 == double.PositiveInfinity)
				{
					num84 = -4.656613E-10f;
				}
				else
				{
					double num85 = num9;
					num84 = 1f / (float)((num85 == num85) ? ((!(num85 < 2147483648.0)) ? int.MaxValue : ((num85 > -2147483648.0) ? ((int)num85) : int.MinValue)) : 0);
				}
				int num86;
				if ((float)global::System.Math.Floor(num83 / num84) == float.PositiveInfinity)
				{
					num86 = int.MinValue;
				}
				else
				{
					float num87 = 1f - ((!(((!((anchoredPosition.y - ((rect.y + (rect.height + rect.y)) * 0.5f + anchoredPosition2.y) + rect2.height * pivot.y) / rect.height < y)) ? y : ((anchoredPosition.y - ((rect.y + (rect.height + rect.y)) * 0.5f + anchoredPosition2.y) + rect2.height * pivot.y) / rect.height)) > y2)) ? y2 : ((!((anchoredPosition.y - ((rect.y + (rect.height + rect.y)) * 0.5f + anchoredPosition2.y) + rect2.height * pivot.y) / rect.height < y)) ? y : ((anchoredPosition.y - ((rect.y + (rect.height + rect.y)) * 0.5f + anchoredPosition2.y) + rect2.height * pivot.y) / rect.height)));
					float num88;
					if (num9 == double.PositiveInfinity)
					{
						num88 = -4.656613E-10f;
					}
					else
					{
						double num89 = num9;
						num88 = 1f / (float)((num89 == num89) ? ((!(num89 < 2147483648.0)) ? int.MaxValue : ((num89 > -2147483648.0) ? ((int)num89) : int.MinValue)) : 0);
					}
					float num90 = (float)global::System.Math.Floor(num87 / num88);
					num86 = ((num90 == num90) ? ((!(num90 < 2.1474836E+09f)) ? int.MaxValue : ((num90 > -2.1474836E+09f) ? ((int)num90) : int.MinValue)) : 0);
				}
				int num91;
				if (num82 + num86 * num11 < 0)
				{
					num91 = 0;
				}
				else
				{
					int num92;
					if (num4 == double.PositiveInfinity)
					{
						num92 = int.MinValue;
					}
					else
					{
						double num93 = num4;
						num92 = ((num93 == num93) ? ((!(num93 < 2147483648.0)) ? int.MaxValue : ((num93 > -2147483648.0) ? ((int)num93) : int.MinValue)) : 0);
					}
					int num94 = num92;
					float num95 = 1f - ((!(((!((anchoredPosition.y - ((rect.y + (rect.height + rect.y)) * 0.5f + anchoredPosition2.y) + rect2.height * pivot.y) / rect.height < y)) ? y : ((anchoredPosition.y - ((rect.y + (rect.height + rect.y)) * 0.5f + anchoredPosition2.y) + rect2.height * pivot.y) / rect.height)) > y2)) ? y2 : ((!((anchoredPosition.y - ((rect.y + (rect.height + rect.y)) * 0.5f + anchoredPosition2.y) + rect2.height * pivot.y) / rect.height < y)) ? y : ((anchoredPosition.y - ((rect.y + (rect.height + rect.y)) * 0.5f + anchoredPosition2.y) + rect2.height * pivot.y) / rect.height)));
					float num96;
					if (num9 == double.PositiveInfinity)
					{
						num96 = -4.656613E-10f;
					}
					else
					{
						double num97 = num9;
						num96 = 1f / (float)((num97 == num97) ? ((!(num97 < 2147483648.0)) ? int.MaxValue : ((num97 > -2147483648.0) ? ((int)num97) : int.MinValue)) : 0);
					}
					int num98;
					if ((float)global::System.Math.Floor(num95 / num96) == float.PositiveInfinity)
					{
						num98 = int.MinValue;
					}
					else
					{
						float num99 = 1f - ((!(((!((anchoredPosition.y - ((rect.y + (rect.height + rect.y)) * 0.5f + anchoredPosition2.y) + rect2.height * pivot.y) / rect.height < y)) ? y : ((anchoredPosition.y - ((rect.y + (rect.height + rect.y)) * 0.5f + anchoredPosition2.y) + rect2.height * pivot.y) / rect.height)) > y2)) ? y2 : ((!((anchoredPosition.y - ((rect.y + (rect.height + rect.y)) * 0.5f + anchoredPosition2.y) + rect2.height * pivot.y) / rect.height < y)) ? y : ((anchoredPosition.y - ((rect.y + (rect.height + rect.y)) * 0.5f + anchoredPosition2.y) + rect2.height * pivot.y) / rect.height)));
						float num100;
						if (num9 == double.PositiveInfinity)
						{
							num100 = -4.656613E-10f;
						}
						else
						{
							double num101 = num9;
							num100 = 1f / (float)((num101 == num101) ? ((!(num101 < 2147483648.0)) ? int.MaxValue : ((num101 > -2147483648.0) ? ((int)num101) : int.MinValue)) : 0);
						}
						float num102 = (float)global::System.Math.Floor(num99 / num100);
						num98 = ((num102 == num102) ? ((!(num102 < 2.1474836E+09f)) ? int.MaxValue : ((num102 > -2.1474836E+09f) ? ((int)num102) : int.MinValue)) : 0);
					}
					if (num94 + num98 * num11 > childCount + -1)
					{
						num91 = childCount + -1;
					}
					else
					{
						int num103;
						if (num4 == double.PositiveInfinity)
						{
							num103 = int.MinValue;
						}
						else
						{
							double num104 = num4;
							num103 = ((num104 == num104) ? ((!(num104 < 2147483648.0)) ? int.MaxValue : ((num104 > -2147483648.0) ? ((int)num104) : int.MinValue)) : 0);
						}
						int num105 = num103;
						float num106 = 1f - ((!(((!((anchoredPosition.y - ((rect.y + (rect.height + rect.y)) * 0.5f + anchoredPosition2.y) + rect2.height * pivot.y) / rect.height < y)) ? y : ((anchoredPosition.y - ((rect.y + (rect.height + rect.y)) * 0.5f + anchoredPosition2.y) + rect2.height * pivot.y) / rect.height)) > y2)) ? y2 : ((!((anchoredPosition.y - ((rect.y + (rect.height + rect.y)) * 0.5f + anchoredPosition2.y) + rect2.height * pivot.y) / rect.height < y)) ? y : ((anchoredPosition.y - ((rect.y + (rect.height + rect.y)) * 0.5f + anchoredPosition2.y) + rect2.height * pivot.y) / rect.height)));
						float num107;
						if (num9 == double.PositiveInfinity)
						{
							num107 = -4.656613E-10f;
						}
						else
						{
							double num108 = num9;
							num107 = 1f / (float)((num108 == num108) ? ((!(num108 < 2147483648.0)) ? int.MaxValue : ((num108 > -2147483648.0) ? ((int)num108) : int.MinValue)) : 0);
						}
						int num109;
						if ((float)global::System.Math.Floor(num106 / num107) == float.PositiveInfinity)
						{
							num109 = int.MinValue;
						}
						else
						{
							float num110 = 1f - ((!(((!((anchoredPosition.y - ((rect.y + (rect.height + rect.y)) * 0.5f + anchoredPosition2.y) + rect2.height * pivot.y) / rect.height < y)) ? y : ((anchoredPosition.y - ((rect.y + (rect.height + rect.y)) * 0.5f + anchoredPosition2.y) + rect2.height * pivot.y) / rect.height)) > y2)) ? y2 : ((!((anchoredPosition.y - ((rect.y + (rect.height + rect.y)) * 0.5f + anchoredPosition2.y) + rect2.height * pivot.y) / rect.height < y)) ? y : ((anchoredPosition.y - ((rect.y + (rect.height + rect.y)) * 0.5f + anchoredPosition2.y) + rect2.height * pivot.y) / rect.height)));
							float num111;
							if (num9 == double.PositiveInfinity)
							{
								num111 = -4.656613E-10f;
							}
							else
							{
								double num112 = num9;
								num111 = 1f / (float)((num112 == num112) ? ((!(num112 < 2147483648.0)) ? int.MaxValue : ((num112 > -2147483648.0) ? ((int)num112) : int.MinValue)) : 0);
							}
							float num113 = (float)global::System.Math.Floor(num110 / num111);
							num109 = ((num113 == num113) ? ((!(num113 < 2.1474836E+09f)) ? int.MaxValue : ((num113 > -2.1474836E+09f) ? ((int)num113) : int.MinValue)) : 0);
						}
						num91 = num105 + num109 * num11;
					}
				}
				if (siblingIndex != num91)
				{
					int num114;
					if (num4 == double.PositiveInfinity)
					{
						num114 = int.MinValue;
					}
					else
					{
						double num115 = num4;
						num114 = ((num115 == num115) ? ((!(num115 < 2147483648.0)) ? int.MaxValue : ((num115 > -2147483648.0) ? ((int)num115) : int.MinValue)) : 0);
					}
					int num116 = num114;
					float num117 = 1f - ((!(((!((anchoredPosition.y - ((rect.y + (rect.height + rect.y)) * 0.5f + anchoredPosition2.y) + rect2.height * pivot.y) / rect.height < y)) ? y : ((anchoredPosition.y - ((rect.y + (rect.height + rect.y)) * 0.5f + anchoredPosition2.y) + rect2.height * pivot.y) / rect.height)) > y2)) ? y2 : ((!((anchoredPosition.y - ((rect.y + (rect.height + rect.y)) * 0.5f + anchoredPosition2.y) + rect2.height * pivot.y) / rect.height < y)) ? y : ((anchoredPosition.y - ((rect.y + (rect.height + rect.y)) * 0.5f + anchoredPosition2.y) + rect2.height * pivot.y) / rect.height)));
					float num118;
					if (num9 == double.PositiveInfinity)
					{
						num118 = -4.656613E-10f;
					}
					else
					{
						double num119 = num9;
						num118 = 1f / (float)((num119 == num119) ? ((!(num119 < 2147483648.0)) ? int.MaxValue : ((num119 > -2147483648.0) ? ((int)num119) : int.MinValue)) : 0);
					}
					int num120;
					if ((float)global::System.Math.Floor(num117 / num118) == float.PositiveInfinity)
					{
						num120 = int.MinValue;
					}
					else
					{
						float num121 = 1f - ((!(((!((anchoredPosition.y - ((rect.y + (rect.height + rect.y)) * 0.5f + anchoredPosition2.y) + rect2.height * pivot.y) / rect.height < y)) ? y : ((anchoredPosition.y - ((rect.y + (rect.height + rect.y)) * 0.5f + anchoredPosition2.y) + rect2.height * pivot.y) / rect.height)) > y2)) ? y2 : ((!((anchoredPosition.y - ((rect.y + (rect.height + rect.y)) * 0.5f + anchoredPosition2.y) + rect2.height * pivot.y) / rect.height < y)) ? y : ((anchoredPosition.y - ((rect.y + (rect.height + rect.y)) * 0.5f + anchoredPosition2.y) + rect2.height * pivot.y) / rect.height)));
						float num122;
						if (num9 == double.PositiveInfinity)
						{
							num122 = -4.656613E-10f;
						}
						else
						{
							double num123 = num9;
							num122 = 1f / (float)((num123 == num123) ? ((!(num123 < 2147483648.0)) ? int.MaxValue : ((num123 > -2147483648.0) ? ((int)num123) : int.MinValue)) : 0);
						}
						float num124 = (float)global::System.Math.Floor(num121 / num122);
						num120 = ((num124 == num124) ? ((!(num124 < 2.1474836E+09f)) ? int.MaxValue : ((num124 > -2.1474836E+09f) ? ((int)num124) : int.MinValue)) : 0);
					}
					int num125;
					if (num116 + num120 * num11 < 0)
					{
						num125 = 0;
					}
					else
					{
						int num126;
						if (num4 == double.PositiveInfinity)
						{
							num126 = int.MinValue;
						}
						else
						{
							double num127 = num4;
							num126 = ((num127 == num127) ? ((!(num127 < 2147483648.0)) ? int.MaxValue : ((num127 > -2147483648.0) ? ((int)num127) : int.MinValue)) : 0);
						}
						int num128 = num126;
						float num129 = 1f - ((!(((!((anchoredPosition.y - ((rect.y + (rect.height + rect.y)) * 0.5f + anchoredPosition2.y) + rect2.height * pivot.y) / rect.height < y)) ? y : ((anchoredPosition.y - ((rect.y + (rect.height + rect.y)) * 0.5f + anchoredPosition2.y) + rect2.height * pivot.y) / rect.height)) > y2)) ? y2 : ((!((anchoredPosition.y - ((rect.y + (rect.height + rect.y)) * 0.5f + anchoredPosition2.y) + rect2.height * pivot.y) / rect.height < y)) ? y : ((anchoredPosition.y - ((rect.y + (rect.height + rect.y)) * 0.5f + anchoredPosition2.y) + rect2.height * pivot.y) / rect.height)));
						float num130;
						if (num9 == double.PositiveInfinity)
						{
							num130 = -4.656613E-10f;
						}
						else
						{
							double num131 = num9;
							num130 = 1f / (float)((num131 == num131) ? ((!(num131 < 2147483648.0)) ? int.MaxValue : ((num131 > -2147483648.0) ? ((int)num131) : int.MinValue)) : 0);
						}
						int num132;
						if ((float)global::System.Math.Floor(num129 / num130) == float.PositiveInfinity)
						{
							num132 = int.MinValue;
						}
						else
						{
							float num133 = 1f - ((!(((!((anchoredPosition.y - ((rect.y + (rect.height + rect.y)) * 0.5f + anchoredPosition2.y) + rect2.height * pivot.y) / rect.height < y)) ? y : ((anchoredPosition.y - ((rect.y + (rect.height + rect.y)) * 0.5f + anchoredPosition2.y) + rect2.height * pivot.y) / rect.height)) > y2)) ? y2 : ((!((anchoredPosition.y - ((rect.y + (rect.height + rect.y)) * 0.5f + anchoredPosition2.y) + rect2.height * pivot.y) / rect.height < y)) ? y : ((anchoredPosition.y - ((rect.y + (rect.height + rect.y)) * 0.5f + anchoredPosition2.y) + rect2.height * pivot.y) / rect.height)));
							float num134;
							if (num9 == double.PositiveInfinity)
							{
								num134 = -4.656613E-10f;
							}
							else
							{
								double num135 = num9;
								num134 = 1f / (float)((num135 == num135) ? ((!(num135 < 2147483648.0)) ? int.MaxValue : ((num135 > -2147483648.0) ? ((int)num135) : int.MinValue)) : 0);
							}
							float num136 = (float)global::System.Math.Floor(num133 / num134);
							num132 = ((num136 == num136) ? ((!(num136 < 2.1474836E+09f)) ? int.MaxValue : ((num136 > -2.1474836E+09f) ? ((int)num136) : int.MinValue)) : 0);
						}
						if (num128 + num132 * num11 > childCount + -1)
						{
							num125 = childCount + -1;
						}
						else
						{
							int num137;
							if (num4 == double.PositiveInfinity)
							{
								num137 = int.MinValue;
							}
							else
							{
								double num138 = num4;
								num137 = ((num138 == num138) ? ((!(num138 < 2147483648.0)) ? int.MaxValue : ((num138 > -2147483648.0) ? ((int)num138) : int.MinValue)) : 0);
							}
							int num139 = num137;
							float num140 = 1f - ((!(((!((anchoredPosition.y - ((rect.y + (rect.height + rect.y)) * 0.5f + anchoredPosition2.y) + rect2.height * pivot.y) / rect.height < y)) ? y : ((anchoredPosition.y - ((rect.y + (rect.height + rect.y)) * 0.5f + anchoredPosition2.y) + rect2.height * pivot.y) / rect.height)) > y2)) ? y2 : ((!((anchoredPosition.y - ((rect.y + (rect.height + rect.y)) * 0.5f + anchoredPosition2.y) + rect2.height * pivot.y) / rect.height < y)) ? y : ((anchoredPosition.y - ((rect.y + (rect.height + rect.y)) * 0.5f + anchoredPosition2.y) + rect2.height * pivot.y) / rect.height)));
							float num141;
							if (num9 == double.PositiveInfinity)
							{
								num141 = -4.656613E-10f;
							}
							else
							{
								double num142 = num9;
								num141 = 1f / (float)((num142 == num142) ? ((!(num142 < 2147483648.0)) ? int.MaxValue : ((num142 > -2147483648.0) ? ((int)num142) : int.MinValue)) : 0);
							}
							int num143;
							if ((float)global::System.Math.Floor(num140 / num141) == float.PositiveInfinity)
							{
								num143 = int.MinValue;
							}
							else
							{
								float num144 = 1f - ((!(((!((anchoredPosition.y - ((rect.y + (rect.height + rect.y)) * 0.5f + anchoredPosition2.y) + rect2.height * pivot.y) / rect.height < y)) ? y : ((anchoredPosition.y - ((rect.y + (rect.height + rect.y)) * 0.5f + anchoredPosition2.y) + rect2.height * pivot.y) / rect.height)) > y2)) ? y2 : ((!((anchoredPosition.y - ((rect.y + (rect.height + rect.y)) * 0.5f + anchoredPosition2.y) + rect2.height * pivot.y) / rect.height < y)) ? y : ((anchoredPosition.y - ((rect.y + (rect.height + rect.y)) * 0.5f + anchoredPosition2.y) + rect2.height * pivot.y) / rect.height)));
								float num145;
								if (num9 == double.PositiveInfinity)
								{
									num145 = -4.656613E-10f;
								}
								else
								{
									double num146 = num9;
									num145 = 1f / (float)((num146 == num146) ? ((!(num146 < 2147483648.0)) ? int.MaxValue : ((num146 > -2147483648.0) ? ((int)num146) : int.MinValue)) : 0);
								}
								float num147 = (float)global::System.Math.Floor(num144 / num145);
								num143 = ((num147 == num147) ? ((!(num147 < 2.1474836E+09f)) ? int.MaxValue : ((num147 > -2.1474836E+09f) ? ((int)num147) : int.MinValue)) : 0);
							}
							num125 = num139 + num143 * num11;
						}
					}
					num148 = num125;
					goto IL_8329;
				}
			}
			else
			{
				global::UnityEngine.Vector2 anchoredPosition3 = this.scrollRect.content.anchoredPosition;
				global::UnityEngine.Rect rect3 = ActiveOrderableElement.RectTransform.rect;
				global::UnityEngine.Vector2 pivot2 = ActiveOrderableElement.RectTransform.pivot;
				float x3 = global::UnityEngine.Vector2.one.x;
				float y3 = global::UnityEngine.Vector2.one.y;
				float x4 = global::UnityEngine.Vector2.zero.x;
				float y4 = global::UnityEngine.Vector2.zero.y;
				global::UnityEngine.UI.ScrollRect scrollRect2 = this.scrollRect;
				float num149;
				if (scrollRect2.vertical)
				{
					num149 = (1f - ((!(((!((anchoredPosition.y - (rect.y + anchoredPosition3.y) + rect3.height * pivot2.y) / rect.height < y3)) ? y3 : ((anchoredPosition.y - (rect.y + anchoredPosition3.y) + rect3.height * pivot2.y) / rect.height)) > y4)) ? y4 : ((!((anchoredPosition.y - (rect.y + anchoredPosition3.y) + rect3.height * pivot2.y) / rect.height < y3)) ? y3 : ((anchoredPosition.y - (rect.y + anchoredPosition3.y) + rect3.height * pivot2.y) / rect.height)))) / (1f / (float)childCount);
				}
				else
				{
					if (!scrollRect2.horizontal)
					{
						goto IL_836a;
					}
					num149 = ((!(((!((anchoredPosition.x - (rect.x + anchoredPosition3.x) + rect3.width * pivot2.x) / rect.width < x3)) ? x3 : ((anchoredPosition.x - (rect.x + anchoredPosition3.x) + rect3.width * pivot2.x) / rect.width)) > x4)) ? x4 : ((!((anchoredPosition.x - (rect.x + anchoredPosition3.x) + rect3.width * pivot2.x) / rect.width < x3)) ? x3 : ((anchoredPosition.x - (rect.x + anchoredPosition3.x) + rect3.width * pivot2.x) / rect.width))) / (1f / (float)childCount);
				}
				double num152;
				if (!(num149 >= 0f))
				{
					if ((((double)num149 != global::System.Math.Truncate(num149)) ? ((double)num149 - global::System.Math.Truncate(num149)) : (((double)num149 == 0.0) ? ((double)num149) : ((!((double)num149 < 0.0)) ? 0.0 : -0.0))) == -0.5)
					{
						double num150 = -1.0;
						double num151 = global::System.Math.Truncate(num149);
						num152 = (((((num151 != num151) ? 0L : ((!(num151 < 9.223372036854776E+18)) ? long.MaxValue : ((num151 > -9.223372036854776E+18) ? ((long)num151) : long.MinValue))) & 1L) != 0L) ? (global::System.Math.Truncate(num149) + num150) : global::System.Math.Truncate(num149));
					}
					else
					{
						num152 = global::System.Math.Ceiling((double)num149 + -0.5);
					}
				}
				else if ((((double)num149 != global::System.Math.Truncate(num149)) ? ((double)num149 - global::System.Math.Truncate(num149)) : (((double)num149 == 0.0) ? ((double)num149) : ((!((double)num149 < 0.0)) ? 0.0 : -0.0))) == 0.5)
				{
					double num150 = 1.0;
					double num153 = global::System.Math.Truncate(num149);
					num152 = (((((num153 != num153) ? 0L : ((!(num153 < 9.223372036854776E+18)) ? long.MaxValue : ((num153 > -9.223372036854776E+18) ? ((long)num153) : long.MinValue))) & 1L) != 0L) ? (global::System.Math.Truncate(num149) + num150) : global::System.Math.Truncate(num149));
				}
				else
				{
					num152 = global::System.Math.Floor((double)num149 + 0.5);
				}
				int siblingIndex2 = emptyContent.transform.GetSiblingIndex();
				int num154;
				if (num152 == double.PositiveInfinity)
				{
					num154 = int.MinValue;
				}
				else
				{
					double num155 = num152;
					num154 = ((num155 == num155) ? ((!(num155 < 2147483648.0)) ? int.MaxValue : ((num155 > -2147483648.0) ? ((int)num155) : int.MinValue)) : 0);
				}
				int num156;
				if (num154 < 0)
				{
					num156 = 0;
				}
				else
				{
					int num157;
					if (num152 == double.PositiveInfinity)
					{
						num157 = int.MinValue;
					}
					else
					{
						double num158 = num152;
						num157 = ((num158 == num158) ? ((!(num158 < 2147483648.0)) ? int.MaxValue : ((num158 > -2147483648.0) ? ((int)num158) : int.MinValue)) : 0);
					}
					if (num157 > childCount + -1)
					{
						num156 = childCount + -1;
					}
					else if (num152 == double.PositiveInfinity)
					{
						num156 = int.MinValue;
					}
					else
					{
						double num159 = num152;
						num156 = ((num159 == num159) ? ((!(num159 < 2147483648.0)) ? int.MaxValue : ((num159 > -2147483648.0) ? ((int)num159) : int.MinValue)) : 0);
					}
				}
				if (siblingIndex2 != num156)
				{
					int num160;
					if (num152 == double.PositiveInfinity)
					{
						num160 = int.MinValue;
					}
					else
					{
						double num161 = num152;
						num160 = ((num161 == num161) ? ((!(num161 < 2147483648.0)) ? int.MaxValue : ((num161 > -2147483648.0) ? ((int)num161) : int.MinValue)) : 0);
					}
					int num162;
					if (num160 < 0)
					{
						num162 = 0;
					}
					else
					{
						int num163;
						if (num152 == double.PositiveInfinity)
						{
							num163 = int.MinValue;
						}
						else
						{
							double num164 = num152;
							num163 = ((num164 == num164) ? ((!(num164 < 2147483648.0)) ? int.MaxValue : ((num164 > -2147483648.0) ? ((int)num164) : int.MinValue)) : 0);
						}
						if (num163 > childCount + -1)
						{
							num162 = childCount + -1;
						}
						else if (num152 == double.PositiveInfinity)
						{
							num162 = int.MinValue;
						}
						else
						{
							double num165 = num152;
							num162 = ((num165 == num165) ? ((!(num165 < 2147483648.0)) ? int.MaxValue : ((num165 > -2147483648.0) ? ((int)num165) : int.MinValue)) : 0);
						}
					}
					num148 = num162;
					goto IL_8329;
				}
			}
			goto IL_836a;
			IL_897e:
			global::UnityEngine.UI.ScrollRect scrollRect3 = this.scrollRect;
			if (scrollRect3.vertical)
			{
				global::UnityEngine.Rect rect4 = scrollRect3.viewport.rect;
				global::UnityEngine.Rect rect5 = this.scrollRect.content.rect;
				if (rect4.height < rect5.height)
				{
					if (vector.y < 0f && this.scrollRect.verticalNormalizedPosition >= 0f)
					{
						goto IL_8ade;
					}
					if (vector.y > 0f)
					{
						if (this.scrollRect.verticalNormalizedPosition <= 1f)
						{
							goto IL_8ade;
						}
						outOfRangeProcessTimeSec = 0f;
					}
					else
					{
						outOfRangeProcessTimeSec = 0f;
					}
				}
			}
			goto IL_8c59;
			IL_8ade:
			global::UnityEngine.Vector2 sizeDelta = ActiveOrderableElement.RectTransform.sizeDelta;
			ReorderableElement reorderableElement2 = ActiveOrderableElement;
			if (reorderableElement2 is null)
			{
				throw new global::System.NullReferenceException();
			}
			float num166 = outOfRangeScrollSpeed;
			float y5 = reorderableElement2.MoveDirection.y;
			if ((vector.y * (sizeDelta.y * num166) > 0f && y5 > 0f) || (vector.y * (sizeDelta.y * num166) < 0f && y5 < 0f))
			{
				global::UnityEngine.Vector2 up = global::UnityEngine.Vector2.up;
				float num167 = num168 - num169 * (sizeDelta.x * num166) * up.x;
				num170 -= vector.y * (sizeDelta.y * num166) * up.y;
				num168 = num167;
			}
			goto IL_8c59;
			IL_836a:
			global::UnityEngine.Rect rect6 = this.scrollRect.viewport.rect;
			global::UnityEngine.Vector2 anchoredPosition4 = this.scrollRect.viewport.anchoredPosition;
			global::UnityEngine.Rect rect7 = ActiveOrderableElement.RectTransform.rect;
			global::UnityEngine.Vector3 localPosition = ActiveOrderableElement.RectTransform.localPosition;
			global::UnityEngine.Rect area = rect6;
			area.x = rect6.x + anchoredPosition4.x;
			area.y = rect6.y + anchoredPosition4.y;
			vector = OutArea(new global::UnityEngine.Vector2
			{
				x = rect7.x + localPosition.x,
				y = rect7.y + localPosition.y
			}, new global::UnityEngine.Vector2
			{
				x = rect7.width + rect7.x + localPosition.x,
				y = rect7.height + rect7.y + localPosition.y
			}, area);
			global::UnityEngine.UI.ScrollRect scrollRect4 = this.scrollRect;
			bool horizontal = scrollRect4.horizontal;
			global::UnityEngine.Vector2 zero = global::UnityEngine.Vector2.zero;
			if (horizontal)
			{
				global::UnityEngine.Rect rect8 = scrollRect4.viewport.rect;
				global::UnityEngine.Rect rect9 = this.scrollRect.content.rect;
				if (!(rect8.width < rect9.width))
				{
					float x5 = zero.x;
					num170 = zero.y;
					num169 = 0f;
					num168 = x5;
				}
				else
				{
					if (vector.x < 0f && this.scrollRect.horizontalNormalizedPosition >= 0f)
					{
						goto IL_86bc;
					}
					if (vector.x > 0f)
					{
						if (this.scrollRect.horizontalNormalizedPosition <= 1f)
						{
							goto IL_86bc;
						}
						outOfRangeProcessTimeSec = 0f;
						float x6 = zero.x;
						float x7 = vector.x;
						num170 = zero.y;
						num169 = x7;
						num168 = x6;
					}
					else
					{
						outOfRangeProcessTimeSec = 0f;
						float x8 = zero.x;
						float x9 = vector.x;
						num170 = zero.y;
						num169 = x9;
						num168 = x8;
					}
				}
			}
			else
			{
				float x10 = zero.x;
				num170 = zero.y;
				num169 = 0f;
				num168 = x10;
			}
			goto IL_897e;
			IL_8c59:
			if (num168 * num168 + num170 * num170 > 0.1f)
			{
				float num171 = outOfRangeProcessTimeSec;
				float deltaTime = global::UnityEngine.Time.deltaTime;
				float num172 = outOfRangeScrollTimeSecToMaxSpeed;
				outOfRangeProcessTimeSec = num171 + deltaTime;
				global::UnityEngine.UI.ScrollRect scrollRect5 = this.scrollRect;
				global::UnityEngine.Vector2 zero2 = global::UnityEngine.Vector2.zero;
				global::UnityEngine.Vector2 velocity = default;
				float x11 = zero2.x;
				float num173 = num168 - zero2.x;
				float num179;
				if (!(((num172 <= 0f) ? 1f : ((num171 + deltaTime) / num172)) < 0f))
				{
					float num174 = ((num172 <= 0f) ? 1f : ((num171 + deltaTime) / num172));
					float num175 = 1f;
					float num176 = num174;
					uint num177 = (uint)global::System.BitConverter.SingleToInt32Bits(num176);
					uint num178 = (uint)global::System.BitConverter.SingleToInt32Bits(num175);
					num179 = ((num176 == num175) ? global::System.BitConverter.Int32BitsToSingle((int)(num177 | num178)) : (((num177 & 0x7FFFFFFF) > 2139095040 && (num177 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num177 | 0x400000)) : (((num178 & 0x7FFFFFFF) > 2139095040 && (num178 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num178 | 0x400000)) : (((num177 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num177 | 0x400000)) : (((num178 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num178 | 0x400000)) : ((!(num176 < num175)) ? num175 : num176))))));
				}
				else
				{
					num179 = 0f;
				}
				velocity.x = x11 + num173 * num179;
				float y6 = zero2.y;
				float num180 = num170 - zero2.y;
				float num186;
				if (!(((num172 <= 0f) ? 1f : ((num171 + deltaTime) / num172)) < 0f))
				{
					float num181 = ((num172 <= 0f) ? 1f : ((num171 + deltaTime) / num172));
					float num182 = 1f;
					float num183 = num181;
					uint num184 = (uint)global::System.BitConverter.SingleToInt32Bits(num183);
					uint num185 = (uint)global::System.BitConverter.SingleToInt32Bits(num182);
					num186 = ((num183 == num182) ? global::System.BitConverter.Int32BitsToSingle((int)(num184 | num185)) : (((num184 & 0x7FFFFFFF) > 2139095040 && (num184 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num184 | 0x400000)) : (((num185 & 0x7FFFFFFF) > 2139095040 && (num185 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num185 | 0x400000)) : (((num184 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num184 | 0x400000)) : (((num185 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num185 | 0x400000)) : ((!(num183 < num182)) ? num182 : num183))))));
				}
				else
				{
					num186 = 0f;
				}
				velocity.y = y6 + num180 * num186;
				scrollRect5.velocity = velocity;
			}
			else
			{
				this.scrollRect.velocity = global::UnityEngine.Vector2.zero;
				outOfRangeProcessTimeSec = 0f;
			}
			return;
			IL_8329:
			emptyContent.transform.SetSiblingIndex(num148);
			onUpdateOrder.Invoke(num148);
			goto IL_836a;
			IL_86bc:
			global::UnityEngine.Vector2 sizeDelta2 = ActiveOrderableElement.RectTransform.sizeDelta;
			float num187 = outOfRangeScrollSpeed;
			if (!(vector.x * (sizeDelta2.x * num187) > 0f) || !(ActiveOrderableElement.MoveDirection.x > 0f))
			{
				if (!(vector.x * (sizeDelta2.x * num187) < 0f))
				{
					float x12 = zero.x;
					float x13 = vector.x;
					num170 = zero.y;
					num169 = x13;
					num168 = x12;
				}
				else if (!(ActiveOrderableElement.MoveDirection.x < 0f))
				{
					float x14 = zero.x;
					float x15 = vector.x;
					num170 = zero.y;
					num169 = x15;
					num168 = x14;
				}
				else
				{
					global::UnityEngine.Vector2 right = global::UnityEngine.Vector2.right;
					float num188 = zero.x - vector.x * (sizeDelta2.x * num187) * right.x;
					float x16 = vector.x;
					num170 = zero.y - vector.y * (sizeDelta2.y * num187) * right.y;
					num169 = x16;
					num168 = num188;
				}
			}
			else
			{
				global::UnityEngine.Vector2 right = global::UnityEngine.Vector2.right;
				float num189 = zero.x - vector.x * (sizeDelta2.x * num187) * right.x;
				float x17 = vector.x;
				num170 = zero.y - vector.y * (sizeDelta2.y * num187) * right.y;
				num169 = x17;
				num168 = num189;
			}
			goto IL_897e;
		}

		private global::UnityEngine.GameObject CreateEmptySpace(global::UnityEngine.GameObject element)
		{
			global::UnityEngine.GameObject gameObject = new global::UnityEngine.GameObject(EMPTY_CONTENT_NAME, typeof(global::UnityEngine.RectTransform));
			gameObject.transform.SetParent(scrollRect.content);
			gameObject.transform.SetSiblingIndex(element.transform.GetSiblingIndex());
			element.transform.SetParent(transform);
			global::UnityEngine.RectTransform component = gameObject.GetComponent<global::UnityEngine.RectTransform>();
			global::UnityEngine.RectTransform component2 = element.GetComponent<global::UnityEngine.RectTransform>();
			component.sizeDelta = component2.sizeDelta;
			component.pivot = component2.pivot;
			component.localRotation = component2.localRotation;
			component.localScale = component2.localScale;
			return gameObject;
		}

		private void DestroyEmptySpace(ReorderableElement element)
		{
			element.transform.SetParent(scrollRect.content);
			int siblingIndex = emptyContent.transform.GetSiblingIndex();
			element.transform.SetSiblingIndex(siblingIndex);
			UnityEngine.Object.Destroy(emptyContent);
		}

		private global::UnityEngine.Vector2 OutArea(global::UnityEngine.Vector2 min, global::UnityEngine.Vector2 max, global::UnityEngine.Rect area)
		{
			float x = ((min.x < area.x) ? (min.x - area.x) : ((max.x > area.x + area.width) ? (max.x - area.x - area.width) : 0f));
			float y = ((min.y < area.y) ? (min.y - area.y) : ((max.y > area.y + area.height) ? (max.y - area.y - area.height) : 0f));
			return new global::UnityEngine.Vector2
			{
				x = x,
				y = y
			};
		}

		private global::System.Collections.IEnumerator DelayCallFunction(global::System.Action callback)
		{
			yield return new global::UnityEngine.WaitForEndOfFrame();
			callback();
		}
	}
}
