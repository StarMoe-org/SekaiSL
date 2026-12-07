using System;
using System.Collections;
using ReSekai.Decompiler;
using UnityEngine.EventSystems;
using UnityEngine.Events;

namespace UnityEngine.UI
{
	[global::UnityEngine.DisallowMultipleComponent]
	[global::UnityEngine.RequireComponent(typeof(global::UnityEngine.RectTransform))]
	[global::UnityEngine.AddComponentMenu("")]
	public abstract class LoopScrollRectBase : global::UnityEngine.EventSystems.UIBehaviour, global::UnityEngine.EventSystems.IInitializePotentialDragHandler, global::UnityEngine.EventSystems.IEventSystemHandler, global::UnityEngine.EventSystems.IBeginDragHandler, global::UnityEngine.EventSystems.IEndDragHandler, global::UnityEngine.EventSystems.IDragHandler, global::UnityEngine.EventSystems.IScrollHandler, ICanvasElement, ILayoutElement, ILayoutGroup, ILayoutController
	{
		protected enum LoopScrollRectDirection
		{
			Vertical,
			Horizontal
		}

		public enum MovementType
		{
			Unrestricted,
			Elastic,
			Clamped
		}

		public enum ScrollbarVisibility
		{
			Permanent,
			AutoHide,
			AutoHideAndExpandViewport
		}

		[global::System.SerializableAttribute]
		public class ScrollRectEvent : global::UnityEngine.Events.UnityEvent<global::UnityEngine.Vector2>
		{
		}

		[global::System.NonSerializedAttribute]
		[global::UnityEngine.HideInInspector]
		public LoopScrollPrefabSource prefabSource;

		[global::UnityEngine.TooltipAttribute("Total count, negative means INFINITE mode")]
		public int totalCount;

		[global::System.NonSerializedAttribute]
		[global::UnityEngine.HideInInspector]
		public LoopScrollSizeHelper sizeHelper;

		protected internal float threshold;

		[global::UnityEngine.TooltipAttribute("Reverse direction for dragging")]
		public bool reverseDirection;

		protected internal int itemTypeStart;

		protected int itemTypeEnd;

		protected LoopScrollRectDirection direction = LoopScrollRectDirection.Horizontal;

		private bool m_ContentSpaceInit;

		private float m_ContentSpacing;

		protected float m_ContentLeftPadding;

		protected float m_ContentRightPadding;

		protected float m_ContentTopPadding;

		protected float m_ContentBottomPadding;

		protected GridLayoutGroup m_GridLayout;

		private bool m_ContentConstraintCountInit;

		private int m_ContentConstraintCount;

		[global::UnityEngine.SerializeField]
		protected global::UnityEngine.RectTransform m_Content;

		[global::UnityEngine.SerializeField]
		private bool m_Horizontal = true;

		[global::UnityEngine.SerializeField]
		private bool m_Vertical = true;

		[global::UnityEngine.SerializeField]
		private MovementType m_MovementType = MovementType.Elastic;

		[global::UnityEngine.SerializeField]
		private float m_Elasticity = 0.1f;

		[global::UnityEngine.SerializeField]
		private bool m_Inertia = true;

		[global::UnityEngine.SerializeField]
		private float m_DecelerationRate = 0.135f;

		[global::UnityEngine.SerializeField]
		private float m_ScrollSensitivity = 1f;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.RectTransform m_Viewport;

		[global::UnityEngine.SerializeField]
		private Scrollbar m_HorizontalScrollbar;

		[global::UnityEngine.SerializeField]
		private Scrollbar m_VerticalScrollbar;

		[global::UnityEngine.SerializeField]
		private ScrollbarVisibility m_HorizontalScrollbarVisibility;

		[global::UnityEngine.SerializeField]
		private ScrollbarVisibility m_VerticalScrollbarVisibility;

		[global::UnityEngine.SerializeField]
		private float m_HorizontalScrollbarSpacing;

		[global::UnityEngine.SerializeField]
		private float m_VerticalScrollbarSpacing;

		[global::UnityEngine.SerializeField]
		private ScrollRectEvent m_OnValueChanged = new ScrollRectEvent();

		private global::UnityEngine.Vector2 m_PointerStartLocalCursor = global::UnityEngine.Vector2.zero;

		protected internal global::UnityEngine.Vector2 m_ContentStartPosition = global::UnityEngine.Vector2.zero;

		private global::UnityEngine.RectTransform m_ViewRect;

		protected global::UnityEngine.Bounds m_ContentBounds;

		private global::UnityEngine.Bounds m_ViewBounds;

		private global::UnityEngine.Vector2 m_Velocity;

		private bool m_Dragging;

		private bool m_Scrolling;

		private global::UnityEngine.Vector2 m_PrevPosition = global::UnityEngine.Vector2.zero;

		private global::UnityEngine.Bounds m_PrevContentBounds;

		private global::UnityEngine.Bounds m_PrevViewBounds;

		[global::System.NonSerializedAttribute]
		private bool m_HasRebuiltLayout;

		private bool m_HSliderExpand;

		private bool m_VSliderExpand;

		private float m_HSliderHeight;

		private float m_VSliderWidth;

		[global::System.NonSerializedAttribute]
		private global::UnityEngine.RectTransform m_Rect;

		private global::UnityEngine.RectTransform m_HorizontalScrollbarRect;

		private global::UnityEngine.RectTransform m_VerticalScrollbarRect;

		private global::UnityEngine.DrivenRectTransformTracker m_Tracker;

		protected int deletedItemTypeStart;

		protected int deletedItemTypeEnd;

		private readonly global::UnityEngine.Vector3[] m_Corners = new global::UnityEngine.Vector3[4];

		protected float contentSpacing
		{
			get
			{
				if (!m_ContentSpaceInit)
				{
					m_ContentSpacing = 0f;
					m_ContentSpaceInit = true;
					if (m_Content != null)
					{
						HorizontalOrVerticalLayoutGroup component = m_Content.GetComponent<HorizontalOrVerticalLayoutGroup>();
						if (component != null)
						{
							m_ContentSpacing = component.spacing;
							m_ContentLeftPadding = component.padding.left;
							m_ContentRightPadding = component.padding.right;
							m_ContentTopPadding = component.padding.top;
							m_ContentBottomPadding = component.padding.bottom;
						}
						m_GridLayout = m_Content.GetComponent<GridLayoutGroup>();
						if (!(m_GridLayout != null))
						{
							return m_ContentSpacing;
						}
						float absDimension = GetAbsDimension(m_GridLayout.spacing);
						GridLayoutGroup gridLayout = m_GridLayout;
						m_ContentSpacing = absDimension;
						int left = gridLayout.padding.left;
						GridLayoutGroup gridLayout2 = m_GridLayout;
						m_ContentLeftPadding = left;
						int right = gridLayout2.padding.right;
						GridLayoutGroup gridLayout3 = m_GridLayout;
						m_ContentRightPadding = right;
						int top = gridLayout3.padding.top;
						GridLayoutGroup gridLayout4 = m_GridLayout;
						m_ContentTopPadding = top;
						m_ContentBottomPadding = gridLayout4.padding.bottom;
					}
				}
				return m_ContentSpacing;
			}
		}

		protected int contentConstraintCount
		{
			get
			{
				if (!m_ContentConstraintCountInit)
				{
					m_ContentConstraintCount = 1;
					m_ContentConstraintCountInit = true;
					if (m_Content != null)
					{
						GridLayoutGroup component = m_Content.GetComponent<GridLayoutGroup>();
						if (!(component != null))
						{
							return m_ContentConstraintCount;
						}
						if (component.constraint == GridLayoutGroup.Constraint.Flexible)
						{
							global::UnityEngine.Debug.LogWarning("[LoopScrollRect] Flexible not supported yet");
						}
						m_ContentConstraintCount = component.constraintCount;
					}
				}
				return m_ContentConstraintCount;
			}
		}

		protected int StartLine
		{
			get
			{
				int num = itemTypeStart;
				int num2 = contentConstraintCount;
				int result;
				if ((float)global::System.Math.Ceiling((float)num / (float)num2) == float.PositiveInfinity)
				{
					result = int.MinValue;
				}
				else
				{
					float num3 = (float)global::System.Math.Ceiling((float)num / (float)num2);
					result = ((num3 == num3) ? ((!(num3 < 2.1474836E+09f)) ? int.MaxValue : ((num3 > -2.1474836E+09f) ? ((int)num3) : int.MinValue)) : 0);
				}
				return result;
			}
		}

		protected int CurrentLines
		{
			get
			{
				int num = itemTypeStart;
				int num2 = itemTypeEnd;
				int num3 = contentConstraintCount;
				int result;
				if ((float)global::System.Math.Ceiling((float)(num2 - num) / (float)num3) == float.PositiveInfinity)
				{
					result = int.MinValue;
				}
				else
				{
					float num4 = (float)global::System.Math.Ceiling((float)(num2 - num) / (float)num3);
					result = ((num4 == num4) ? ((!(num4 < 2.1474836E+09f)) ? int.MaxValue : ((num4 > -2.1474836E+09f) ? ((int)num4) : int.MinValue)) : 0);
				}
				return result;
			}
		}

		protected int TotalLines
		{
			get
			{
				int num = totalCount;
				int num2 = contentConstraintCount;
				int result;
				if ((float)global::System.Math.Ceiling((float)num / (float)num2) == float.PositiveInfinity)
				{
					result = int.MinValue;
				}
				else
				{
					float num3 = (float)global::System.Math.Ceiling((float)num / (float)num2);
					result = ((num3 == num3) ? ((!(num3 < 2.1474836E+09f)) ? int.MaxValue : ((num3 > -2.1474836E+09f) ? ((int)num3) : int.MinValue)) : 0);
				}
				return result;
			}
		}

		public global::UnityEngine.RectTransform content
		{
			get
			{
				return m_Content;
			}
			set
			{
				m_Content = value;
			}
		}

		public bool horizontal
		{
			get
			{
				return m_Horizontal;
			}
			set
			{
				m_Horizontal = value;
			}
		}

		public bool vertical
		{
			get
			{
				return m_Vertical;
			}
			set
			{
				m_Vertical = value;
			}
		}

		public MovementType movementType
		{
			get
			{
				return m_MovementType;
			}
			set
			{
				m_MovementType = value;
			}
		}

		public float elasticity
		{
			get
			{
				return m_Elasticity;
			}
			set
			{
				m_Elasticity = value;
			}
		}

		public bool inertia
		{
			get
			{
				return m_Inertia;
			}
			set
			{
				m_Inertia = value;
			}
		}

		public float decelerationRate
		{
			get
			{
				return m_DecelerationRate;
			}
			set
			{
				m_DecelerationRate = value;
			}
		}

		public float scrollSensitivity
		{
			get
			{
				return m_ScrollSensitivity;
			}
			set
			{
				m_ScrollSensitivity = value;
			}
		}

		public global::UnityEngine.RectTransform viewport
		{
			get
			{
				return m_Viewport;
			}
			set
			{
				m_Viewport = value;
				SetDirtyCaching();
			}
		}

		public Scrollbar horizontalScrollbar
		{
			get
			{
				return m_HorizontalScrollbar;
			}
			set
			{
				if ((bool)m_HorizontalScrollbar)
				{
					m_HorizontalScrollbar.onValueChanged.RemoveListener(SetHorizontalNormalizedPosition);
				}
				m_HorizontalScrollbar = value;
				if ((bool)m_HorizontalScrollbar)
				{
					m_HorizontalScrollbar.onValueChanged.AddListener(SetHorizontalNormalizedPosition);
				}
				SetDirtyCaching();
			}
		}

		public Scrollbar verticalScrollbar
		{
			get
			{
				return m_VerticalScrollbar;
			}
			set
			{
				if ((bool)m_VerticalScrollbar)
				{
					m_VerticalScrollbar.onValueChanged.RemoveListener(SetVerticalNormalizedPosition);
				}
				m_VerticalScrollbar = value;
				if ((bool)m_VerticalScrollbar)
				{
					m_VerticalScrollbar.onValueChanged.AddListener(SetVerticalNormalizedPosition);
				}
				SetDirtyCaching();
			}
		}

		public ScrollbarVisibility horizontalScrollbarVisibility
		{
			get
			{
				return m_HorizontalScrollbarVisibility;
			}
			set
			{
				m_HorizontalScrollbarVisibility = value;
				SetDirtyCaching();
			}
		}

		public ScrollbarVisibility verticalScrollbarVisibility
		{
			get
			{
				return m_VerticalScrollbarVisibility;
			}
			set
			{
				m_VerticalScrollbarVisibility = value;
				SetDirtyCaching();
			}
		}

		public float horizontalScrollbarSpacing
		{
			get
			{
				return m_HorizontalScrollbarSpacing;
			}
			set
			{
				m_HorizontalScrollbarSpacing = value;
				SetDirty();
			}
		}

		public float verticalScrollbarSpacing
		{
			get
			{
				return m_VerticalScrollbarSpacing;
			}
			set
			{
				m_VerticalScrollbarSpacing = value;
				SetDirty();
			}
		}

		public ScrollRectEvent onValueChanged
		{
			get
			{
				return m_OnValueChanged;
			}
			set
			{
				m_OnValueChanged = value;
			}
		}

		protected global::UnityEngine.RectTransform viewRect
		{
			get
			{
				if (m_ViewRect == null)
				{
					m_ViewRect = m_Viewport;
				}
				if (m_ViewRect == null)
				{
					global::UnityEngine.Transform transform = base.transform;
					if (transform is not null)
					{
						if (!(transform is global::UnityEngine.RectTransform))
						{
							throw new global::System.InvalidCastException();
						}
						m_ViewRect = transform as global::UnityEngine.RectTransform;
						if (!(transform is global::UnityEngine.RectTransform))
						{
							throw new global::System.InvalidCastException();
						}
					}
					else
					{
						m_ViewRect = null;
					}
				}
				return m_ViewRect;
			}
		}

		public global::UnityEngine.Vector2 velocity
		{
			get
			{
				return m_Velocity;
			}
			set
			{
				m_Velocity = value;
			}
		}

		private global::UnityEngine.RectTransform rectTransform
		{
			get
			{
				if (m_Rect == null)
				{
					m_Rect = GetComponent<global::UnityEngine.RectTransform>();
				}
				return m_Rect;
			}
		}

		public global::UnityEngine.Vector2 normalizedPosition
		{
			get
			{
				float x = horizontalNormalizedPosition;
				float y = verticalNormalizedPosition;
				return new global::UnityEngine.Vector2
				{
					x = x,
					y = y
				};
			}
			set
			{
				SetNormalizedPosition(value.x, 0);
				SetNormalizedPosition(value.y, 1);
			}
		}

		public float horizontalNormalizedPosition
		{
			get
			{
				UpdateBounds();
				if (totalCount < 1)
				{
					return 0.5f;
				}
				int num = itemTypeStart;
				if (itemTypeEnd <= num)
				{
					return 0.5f;
				}
				GetHorizonalOffsetAndSize(out var totalSize, out var offset);
				float x = ((global::UnityEngine.Bounds)m_ViewBounds).extents.x;
				float x2 = ((global::UnityEngine.Bounds)m_ViewBounds).center.x;
				if (!(totalSize <= x + x))
				{
					return (x2 - x - offset) / (totalSize - (x + x));
				}
				return (!(x2 - x > offset)) ? 0f : 1f;
			}
			set
			{
				SetNormalizedPosition(value, 0);
			}
		}

		public float verticalNormalizedPosition
		{
			get
			{
				UpdateBounds();
				if (totalCount < 1)
				{
					return 0.5f;
				}
				int num = itemTypeStart;
				if (itemTypeEnd <= num)
				{
					return 0.5f;
				}
				GetVerticalOffsetAndSize(out var totalSize, out var offset);
				float y = ((global::UnityEngine.Bounds)m_ViewBounds).extents.y;
				float y2 = ((global::UnityEngine.Bounds)m_ViewBounds).center.y;
				if (!(totalSize <= y + y))
				{
					return (offset - (y + y2)) / (totalSize - (y + y));
				}
				return (!(offset > y + y2)) ? 0f : 1f;
			}
			set
			{
				SetNormalizedPosition(value, 1);
			}
		}

		private bool hScrollingNeeded
		{
			get
			{
				if (global::UnityEngine.Application.isPlaying)
				{
					float x = ((global::UnityEngine.Bounds)m_ViewBounds).extents.x;
					float x2 = ((global::UnityEngine.Bounds)m_ContentBounds).extents.x;
					return x2 + x2 > x + x + 0.01f;
				}
				return true;
			}
		}

		private bool vScrollingNeeded
		{
			get
			{
				if (global::UnityEngine.Application.isPlaying)
				{
					float y = ((global::UnityEngine.Bounds)m_ViewBounds).extents.y;
					float y2 = ((global::UnityEngine.Bounds)m_ContentBounds).extents.y;
					return y2 + y2 > y + y + 0.01f;
				}
				return true;
			}
		}

		public virtual float minWidth => -1f;

		public virtual float preferredWidth => -1f;

		public virtual float flexibleWidth => -1f;

		public virtual float minHeight => -1f;

		public virtual float preferredHeight => -1f;

		public virtual float flexibleHeight => -1f;

		public virtual int layoutPriority => -1;

		protected abstract float GetSize(global::UnityEngine.RectTransform item, bool includeSpacing = true);

		protected abstract float GetDimension(global::UnityEngine.Vector2 vector);

		protected abstract float GetAbsDimension(global::UnityEngine.Vector2 vector);

		public abstract global::UnityEngine.Vector2 GetVector(float value);

		protected virtual bool UpdateItems(ref global::UnityEngine.Bounds viewBounds, ref global::UnityEngine.Bounds contentBounds)
		{
			return false;
		}

		public void ClearCells()
		{
			if (!global::UnityEngine.Application.isPlaying)
			{
				return;
			}
			global::UnityEngine.RectTransform rectTransform = m_Content;
			itemTypeStart = 0;
			itemTypeEnd = 0;
			totalCount = 0;
			int childCount = rectTransform.childCount;
			if (childCount + -1 < 0)
			{
				return;
			}
			int num = childCount + -1;
			while (true)
			{
				global::UnityEngine.RectTransform rectTransform2 = m_Content;
				prefabSource.ReturnObject(rectTransform2.GetChild(num));
				if (num + -1 < 0)
				{
					break;
				}
				num += -1;
			}
		}

		public int GetFirstItem(out float offset)
		{
			float num;
			float num2;
			if (direction != LoopScrollRectDirection.Vertical)
			{
				float x = ((global::UnityEngine.Bounds)m_ContentBounds).center.x;
				float x2 = ((global::UnityEngine.Bounds)m_ContentBounds).extents.x;
				float x3 = ((global::UnityEngine.Bounds)m_ViewBounds).center.x;
				float x4 = ((global::UnityEngine.Bounds)m_ViewBounds).extents.x;
				num = x - x2;
				num2 = x3 - x4;
			}
			else
			{
				float y = ((global::UnityEngine.Bounds)m_ViewBounds).center.y;
				float y2 = ((global::UnityEngine.Bounds)m_ViewBounds).extents.y;
				float y3 = ((global::UnityEngine.Bounds)m_ContentBounds).center.y;
				float y4 = ((global::UnityEngine.Bounds)m_ContentBounds).extents.y;
				num = y + y2;
				num2 = y3 + y4;
			}
			offset = num - num2;
			int num3 = itemTypeStart;
			if (itemTypeEnd > num3)
			{
				global::UnityEngine.Transform child = m_Content.GetChild(0);
				float size = GetSize((child is null) ? null : (child as global::UnityEngine.RectTransform), includeSpacing: false);
				if (!(size + offset <= 0f))
				{
					return itemTypeStart + 0;
				}
				int num4 = 0;
				int num5;
				while (true)
				{
					if (itemTypeStart + num4 + contentConstraintCount >= itemTypeEnd)
					{
						return itemTypeStart + num4;
					}
					offset = size + offset;
					num5 = contentConstraintCount;
					global::UnityEngine.Transform child2 = m_Content.GetChild(num5 + num4);
					size = GetSize((child2 is null) ? null : (child2 as global::UnityEngine.RectTransform));
					if (!(size + offset <= 0f))
					{
						break;
					}
					num4 = num5 + num4;
				}
				return itemTypeStart + (num5 + num4);
			}
			return itemTypeStart + 0;
		}

		public int GetLastItem(out float offset)
		{
			float num;
			float num2;
			if (direction != LoopScrollRectDirection.Vertical)
			{
				float x = ((global::UnityEngine.Bounds)m_ViewBounds).center.x;
				float x2 = ((global::UnityEngine.Bounds)m_ViewBounds).extents.x;
				float x3 = ((global::UnityEngine.Bounds)m_ContentBounds).center.x;
				float x4 = ((global::UnityEngine.Bounds)m_ContentBounds).extents.x;
				num = x + x2;
				num2 = x3 + x4;
			}
			else
			{
				float y = ((global::UnityEngine.Bounds)m_ContentBounds).center.y;
				float y2 = ((global::UnityEngine.Bounds)m_ContentBounds).extents.y;
				float y3 = ((global::UnityEngine.Bounds)m_ViewBounds).center.y;
				float y4 = ((global::UnityEngine.Bounds)m_ViewBounds).extents.y;
				num = y - y2;
				num2 = y3 - y4;
			}
			offset = num - num2;
			int num3 = itemTypeStart;
			float num4;
			int num5;
			if (itemTypeEnd > num3)
			{
				int childCount = m_Content.childCount;
				global::UnityEngine.Transform child = m_Content.GetChild(childCount + -1);
				float size = GetSize((child is null) ? null : (child as global::UnityEngine.RectTransform), includeSpacing: false);
				num4 = offset;
				if (!(size + num4 <= 0f))
				{
					num5 = 0;
					offset = -num4;
					return itemTypeEnd + ~num5;
				}
				num5 = 0;
				int num9;
				while (true)
				{
					int num6 = itemTypeStart;
					int num7 = itemTypeEnd;
					int num8 = contentConstraintCount;
					num4 = offset;
					if (num6 >= num7 - num5 - num8)
					{
						offset = -num4;
						return itemTypeEnd + ~num5;
					}
					offset = size + num4;
					num9 = contentConstraintCount;
					global::UnityEngine.Transform child2 = m_Content.GetChild(childCount + ~(num9 + num5));
					size = GetSize((child2 is null) ? null : (child2 as global::UnityEngine.RectTransform));
					num4 = offset;
					if (!(size + num4 <= 0f))
					{
						break;
					}
					num5 = num9 + num5;
				}
				num5 = num9 + num5;
				offset = -num4;
				return itemTypeEnd + ~num5;
			}
			num4 = num - num2;
			num5 = 0;
			offset = -num4;
			return itemTypeEnd + ~num5;
		}

		public void ScrollToCell(int index, float speed)
		{
			int num = totalCount;
			if ((uint)num >> 31 << 31 == 0 && ((uint)index >> 31 << 31 != 0 || num <= index))
			{
				object[] array = new object[1];
				object obj = index;
				if (obj != null)
				{
					array[0] = obj;
					global::UnityEngine.Debug.LogErrorFormat("invalid index {0}", array);
				}
				else
				{
					array[0] = obj;
					global::UnityEngine.Debug.LogErrorFormat("invalid index {0}", array);
				}
			}
			else
			{
				StopAllCoroutines();
				if (!(speed <= 0f))
				{
					StartCoroutine(ScrollToCellCoroutine(index, speed));
				}
				else
				{
					RefillCells(index);
				}
			}
		}

		public void ScrollToCellWithinTime(int index, float time)
		{
			int num = totalCount;
			if ((uint)num >> 31 << 31 == 0 && ((uint)index >> 31 << 31 != 0 || num <= index))
			{
				object[] array = new object[1];
				object obj = index;
				if (obj != null)
				{
					array[0] = obj;
					global::UnityEngine.Debug.LogErrorFormat("invalid index {0}", array);
				}
				else
				{
					array[0] = obj;
					global::UnityEngine.Debug.LogErrorFormat("invalid index {0}", array);
				}
				return;
			}
			StopAllCoroutines();
			if (!(time <= 0f))
			{
				int num2;
				float num3;
				if (reverseDirection)
				{
					num2 = GetLastItem(out var offset);
					num3 = offset;
				}
				else
				{
					num2 = GetFirstItem(out var offset2);
					num3 = offset2;
				}
				int num4 = contentConstraintCount;
				int num5 = contentConstraintCount;
				int num6 = num2;
				int num7 = num5;
				int num8 = num6;
				int num9 = num7 switch
				{
					0 => 0, 
					-1 => -num8, 
					_ => num8 / num7, 
				};
				int num10 = index;
				int num11 = num4;
				int num12 = num10;
				if (num9 != num11 switch
				{
					0 => 0, 
					-1 => -num12, 
					_ => num12 / num11, 
				})
				{
					LoopScrollSizeHelper loopScrollSizeHelper = sizeHelper;
					if (loopScrollSizeHelper != null)
					{
						global::UnityEngine.Vector2 itemsSize = loopScrollSizeHelper.GetItemsSize(num2);
						global::UnityEngine.Vector2 itemsSize2 = sizeHelper.GetItemsSize(index);
						float dimension = GetDimension(new global::UnityEngine.Vector2
						{
							x = itemsSize.x - itemsSize2.x,
							y = itemsSize.y - itemsSize2.y
						});
						float num13 = contentSpacing;
						float num14 = num3;
						int num15 = num2;
						int num16 = num5;
						int num17 = num15;
						uint num18 = num16 switch
						{
							0 => 0u, 
							-1 => (uint)(-num17), 
							_ => (uint)(num17 / num16), 
						};
						int num19 = index;
						int num20 = num4;
						int num21 = num19;
						num3 = num14 + (dimension + num13 * (float)((int)num18 + ~(num20 switch
						{
							0 => 0, 
							-1 => -num21, 
							_ => num21 / num20, 
						})));
					}
					else
					{
						float x = ((global::UnityEngine.Bounds)m_ContentBounds).extents.x;
						float y = ((global::UnityEngine.Bounds)m_ContentBounds).extents.y;
						float absDimension = GetAbsDimension(new global::UnityEngine.Vector2
						{
							x = x + x,
							y = y + y
						});
						float num22 = contentSpacing;
						int currentLines = CurrentLines;
						int currentLines2 = CurrentLines;
						float num23 = contentSpacing;
						int num24 = num2;
						int num25 = num5;
						int num26 = num24;
						uint num27 = num25 switch
						{
							0 => 0u, 
							-1 => (uint)(-num26), 
							_ => (uint)(num26 / num25), 
						};
						int num28 = index;
						int num29 = num4;
						int num30 = num28;
						float num31 = num23 * (float)((int)num27 - num29 switch
						{
							0 => 0, 
							-1 => -num30, 
							_ => num30 / num29, 
						} + -1);
						float num32 = (absDimension - num22 * (float)(currentLines + -1)) / (float)currentLines2;
						int num33 = num2;
						int num34 = num5;
						int num35 = num33;
						uint num36 = num34 switch
						{
							0 => 0u, 
							-1 => (uint)(-num35), 
							_ => (uint)(num35 / num34), 
						};
						int num37 = index;
						int num38 = num4;
						int num39 = num37;
						num3 = num31 + num32 * (float)((int)num36 - num38 switch
						{
							0 => 0, 
							-1 => -num39, 
							_ => num39 / num38, 
						}) - num3;
					}
				}
				global::UnityEngine.Coroutine coroutine = StartCoroutine(ScrollToCellCoroutine(index, global::System.Math.Abs(num3) / time));
			}
			else
			{
				RefillCells(index);
			}
		}

		private global::System.Collections.IEnumerator ScrollToCellCoroutine(int index, float speed)
		{
			bool needMoving = true;
			while (needMoving)
			{
				yield return null;
				if (m_Dragging)
				{
					continue;
				}
				float num;
				float num11;
				float num12;
				float num13;
				float num14;
				float num15;
				float num16;
				float num17;
				float num18;
				if (index < itemTypeStart)
				{
					num = speed * -global::UnityEngine.Time.deltaTime;
				}
				else
				{
					if (index < itemTypeEnd)
					{
						global::UnityEngine.Rect rect = viewRect.rect;
						global::UnityEngine.Rect rect2 = viewRect.rect;
						m_ViewBounds.center = new global::UnityEngine.Vector3
						{
							x = rect.x + rect.width * 0.5f,
							y = rect.y + rect.height * 0.5f
						};
						m_ViewBounds.extents = new global::UnityEngine.Vector3
						{
							x = rect2.width * 0.5f,
							y = rect2.height * 0.5f
						};
						global::UnityEngine.Bounds bounds4Item = GetBounds4Item(index);
						LoopScrollRectDirection loopScrollRectDirection = direction;
						bool flag = reverseDirection;
						if (loopScrollRectDirection != LoopScrollRectDirection.Vertical)
						{
							float num3;
							float num4;
							if (flag)
							{
								float x = ((global::UnityEngine.Bounds)m_ViewBounds).center.x;
								float x2 = ((global::UnityEngine.Bounds)m_ViewBounds).extents.x;
								float num2 = bounds4Item.center.x + bounds4Item.extents.x;
								num3 = x + x2;
								num4 = num2;
							}
							else
							{
								float x3 = ((global::UnityEngine.Bounds)m_ViewBounds).center.x;
								float x4 = ((global::UnityEngine.Bounds)m_ViewBounds).extents.x;
								float num5 = bounds4Item.center.x - bounds4Item.extents.x;
								num3 = x3 - x4;
								num4 = num5;
							}
							num = num4 - num3;
						}
						else
						{
							float y = ((global::UnityEngine.Bounds)m_ViewBounds).center.y;
							float y2 = ((global::UnityEngine.Bounds)m_ViewBounds).extents.y;
							float num7;
							float num8;
							if (flag)
							{
								float num6 = y - y2;
								num7 = bounds4Item.center.y - bounds4Item.extents.y;
								num8 = num6;
							}
							else
							{
								float num9 = y + y2;
								num7 = bounds4Item.center.y + bounds4Item.extents.y;
								num8 = num9;
							}
							num = num8 - num7;
						}
						int num10 = totalCount;
						if ((uint)num10 >> 31 << 31 == 0)
						{
							if (num > 0f && itemTypeEnd == num10 && !flag)
							{
								global::UnityEngine.Bounds bounds4Item2 = GetBounds4Item(num10 + -1);
								LoopScrollRectDirection loopScrollRectDirection2 = direction;
								if (loopScrollRectDirection2 == LoopScrollRectDirection.Horizontal)
								{
									num11 = ((global::UnityEngine.Bounds)m_ViewBounds).center.x;
									num12 = ((global::UnityEngine.Bounds)m_ViewBounds).extents.x;
									float x5 = bounds4Item2.center.x;
									num13 = bounds4Item2.extents.x;
									num14 = x5;
									goto IL_0780;
								}
								if (loopScrollRectDirection2 == LoopScrollRectDirection.Vertical)
								{
									num15 = ((global::UnityEngine.Bounds)m_ViewBounds).center.y;
									num16 = ((global::UnityEngine.Bounds)m_ViewBounds).extents.y;
									float y3 = bounds4Item2.center.y;
									num17 = bounds4Item2.extents.y;
									num18 = y3;
									goto IL_080f;
								}
							}
							else if (num < 0f && flag && itemTypeStart == 0)
							{
								global::UnityEngine.Bounds bounds4Item3 = GetBounds4Item(0);
								LoopScrollRectDirection loopScrollRectDirection3 = direction;
								if (loopScrollRectDirection3 == LoopScrollRectDirection.Horizontal)
								{
									num15 = ((global::UnityEngine.Bounds)m_ViewBounds).center.x;
									num16 = ((global::UnityEngine.Bounds)m_ViewBounds).extents.x;
									float x6 = bounds4Item3.center.x;
									num17 = bounds4Item3.extents.x;
									num18 = x6;
									goto IL_080f;
								}
								if (loopScrollRectDirection3 == LoopScrollRectDirection.Vertical)
								{
									num11 = ((global::UnityEngine.Bounds)m_ViewBounds).center.y;
									num12 = ((global::UnityEngine.Bounds)m_ViewBounds).extents.y;
									float y4 = bounds4Item3.center.y;
									num13 = bounds4Item3.extents.y;
									num14 = y4;
									goto IL_0780;
								}
							}
						}
						goto IL_084a;
					}
					num = global::UnityEngine.Time.deltaTime * speed;
				}
				goto IL_08f8;
				IL_084a:
				float deltaTime = global::UnityEngine.Time.deltaTime;
				if (global::System.Math.Abs(num) < deltaTime * speed)
				{
					needMoving = false;
				}
				else
				{
					num = ((!(num >= 0f)) ? (-(deltaTime * speed)) : (deltaTime * speed));
				}
				goto IL_08f8;
				IL_0780:
				if (!(num14 + num13 < num11 + num12))
				{
					goto IL_084a;
				}
				break;
				IL_080f:
				if (num18 - num17 > num15 - num16)
				{
					break;
				}
				goto IL_084a;
				IL_08f8:
				if (num != 0f)
				{
					global::UnityEngine.Vector2 vector = GetVector(num);
					global::UnityEngine.RectTransform rectTransform = m_Content;
					global::UnityEngine.Vector2 anchoredPosition = rectTransform.anchoredPosition;
					rectTransform.anchoredPosition = new global::UnityEngine.Vector2
					{
						x = vector.x + anchoredPosition.x,
						y = vector.y + anchoredPosition.y
					};
					global::UnityEngine.Vector2 prevPosition = m_PrevPosition;
					m_PrevPosition = new global::UnityEngine.Vector2
					{
						x = vector.x + prevPosition.x,
						y = vector.y + prevPosition.y
					};
					global::UnityEngine.Vector2 contentStartPosition = m_ContentStartPosition;
					m_ContentStartPosition = new global::UnityEngine.Vector2
					{
						x = vector.x + contentStartPosition.x,
						y = vector.y + contentStartPosition.y
					};
					UpdateBounds(updateItems: true);
				}
			}
			StopMovement();
			UpdatePrevData();
		}

		protected abstract void ProvideData(global::UnityEngine.Transform transform, int index);

		public void RefreshCells()
		{
			if (!global::UnityEngine.Application.isPlaying || !isActiveAndEnabled)
			{
				return;
			}
			int num = itemTypeStart;
			global::UnityEngine.RectTransform rectTransform = m_Content;
			itemTypeEnd = num;
			for (int num2 = 0; num2 < rectTransform.childCount; num2++)
			{
				if (itemTypeEnd < totalCount)
				{
					ProvideData(m_Content.GetChild(num2), itemTypeEnd);
					itemTypeEnd++;
				}
				else
				{
					global::UnityEngine.RectTransform rectTransform2 = m_Content;
					prefabSource.ReturnObject(rectTransform2.GetChild(num2));
					num2 += -1;
				}
				rectTransform = m_Content;
			}
			UpdateBounds(updateItems: true);
			UpdateScrollbars(global::UnityEngine.Vector2.zero);
		}

		public void RefillCellsFromEnd(int endItem = 0, bool alignStart = false)
		{
			if (!global::UnityEngine.Application.isPlaying)
			{
				return;
			}
			int num = ((!reverseDirection) ? (totalCount - endItem) : endItem);
			int num2 = totalCount;
			itemTypeStart = num;
			itemTypeEnd = num;
			if ((uint)num2 >> 31 << 31 == 0)
			{
				int num3 = contentConstraintCount;
				int num4 = num;
				int num5 = num;
				int num6 = num3;
				int num7 = num5;
				if (num4 - num6 switch
				{
					0 => 0, 
					-1 => -num7, 
					_ => num7 / num6, 
				} * num3 != 0)
				{
					int num8 = itemTypeStart;
					int num9 = contentConstraintCount;
					int num10 = contentConstraintCount;
					int num11 = num8;
					int num12 = num9;
					int num13 = num11;
					itemTypeStart = num12 switch
					{
						0 => 0, 
						-1 => -num13, 
						_ => num13 / num12, 
					} * num10;
				}
			}
			ReturnToTempPool(count: m_Content.childCount, fromStart: !reverseDirection);
			global::UnityEngine.Rect rect = viewRect.rect;
			float absDimension = GetAbsDimension(new global::UnityEngine.Vector2
			{
				x = rect.width,
				y = rect.height
			});
			bool flag;
			float num14;
			if (absDimension > 0f)
			{
				flag = true;
				num14 = 0f;
				while (true)
				{
					float num15 = ((!reverseDirection) ? NewItemAtStart(!flag) : NewItemAtEnd(!flag));
					if (num15 < 0f)
					{
						break;
					}
					if (absDimension > num14 + num15)
					{
						flag = false;
						num14 += num15;
						continue;
					}
					num14 += num15;
					flag = false;
					break;
				}
			}
			else
			{
				num14 = 0f;
				flag = true;
			}
			if (absDimension > num14)
			{
				while (true)
				{
					float num16 = ((!reverseDirection) ? NewItemAtEnd(!flag) : NewItemAtStart(!flag));
					if (num16 < 0f)
					{
						break;
					}
					if (!(absDimension > num14 + num16))
					{
						num14 += num16;
						break;
					}
					flag = false;
					num14 += num16;
				}
			}
			global::UnityEngine.Vector2 anchoredPosition = m_Content.anchoredPosition;
			bool flag2 = reverseDirection;
			LoopScrollRectDirection loopScrollRectDirection = direction;
			m_Content.anchoredPosition = new global::UnityEngine.Vector2
			{
				x = global::System.BitConverter.Int32BitsToSingle((int)(((loopScrollRectDirection != LoopScrollRectDirection.Vertical) ? ((long)((uint)global::System.BitConverter.SingleToInt32Bits(-(flag2 ? (-((!(num14 - absDimension < 0f) && !alignStart) ? (num14 - absDimension) : 0f)) : ((!(num14 - absDimension < 0f) && !alignStart) ? (num14 - absDimension) : 0f))) | ((ulong)(uint)global::System.BitConverter.SingleToInt32Bits(anchoredPosition.y) << 32))) : ((uint)global::System.BitConverter.SingleToInt32Bits(anchoredPosition.x) | ((flag2 ? ((uint)global::System.BitConverter.SingleToInt32Bits(-((!(num14 - absDimension < 0f) && !alignStart) ? (num14 - absDimension) : 0f))) : ((!(num14 - absDimension < 0f) && !alignStart) ? ((uint)global::System.BitConverter.SingleToInt32Bits(num14 - absDimension)) : 0L)) << 32))) & 0xFFFFFFFFL)),
				y = global::System.BitConverter.Int32BitsToSingle((int)((ulong)((loopScrollRectDirection != LoopScrollRectDirection.Vertical) ? ((long)((uint)global::System.BitConverter.SingleToInt32Bits(-(flag2 ? (-((!(num14 - absDimension < 0f) && !alignStart) ? (num14 - absDimension) : 0f)) : ((!(num14 - absDimension < 0f) && !alignStart) ? (num14 - absDimension) : 0f))) | ((ulong)(uint)global::System.BitConverter.SingleToInt32Bits(anchoredPosition.y) << 32))) : ((uint)global::System.BitConverter.SingleToInt32Bits(anchoredPosition.x) | ((flag2 ? ((uint)global::System.BitConverter.SingleToInt32Bits(-((!(num14 - absDimension < 0f) && !alignStart) ? (num14 - absDimension) : 0f))) : ((!(num14 - absDimension < 0f) && !alignStart) ? ((uint)global::System.BitConverter.SingleToInt32Bits(num14 - absDimension)) : 0L)) << 32))) >> 32))
			};
			m_ContentStartPosition = new global::UnityEngine.Vector2
			{
				x = global::System.BitConverter.Int32BitsToSingle((int)(((loopScrollRectDirection != LoopScrollRectDirection.Vertical) ? ((long)((uint)global::System.BitConverter.SingleToInt32Bits(-(flag2 ? (-((!(num14 - absDimension < 0f) && !alignStart) ? (num14 - absDimension) : 0f)) : ((!(num14 - absDimension < 0f) && !alignStart) ? (num14 - absDimension) : 0f))) | ((ulong)(uint)global::System.BitConverter.SingleToInt32Bits(anchoredPosition.y) << 32))) : ((uint)global::System.BitConverter.SingleToInt32Bits(anchoredPosition.x) | ((flag2 ? ((uint)global::System.BitConverter.SingleToInt32Bits(-((!(num14 - absDimension < 0f) && !alignStart) ? (num14 - absDimension) : 0f))) : ((!(num14 - absDimension < 0f) && !alignStart) ? ((uint)global::System.BitConverter.SingleToInt32Bits(num14 - absDimension)) : 0L)) << 32))) & 0xFFFFFFFFL)),
				y = global::System.BitConverter.Int32BitsToSingle((int)((ulong)((loopScrollRectDirection != LoopScrollRectDirection.Vertical) ? ((long)((uint)global::System.BitConverter.SingleToInt32Bits(-(flag2 ? (-((!(num14 - absDimension < 0f) && !alignStart) ? (num14 - absDimension) : 0f)) : ((!(num14 - absDimension < 0f) && !alignStart) ? (num14 - absDimension) : 0f))) | ((ulong)(uint)global::System.BitConverter.SingleToInt32Bits(anchoredPosition.y) << 32))) : ((uint)global::System.BitConverter.SingleToInt32Bits(anchoredPosition.x) | ((flag2 ? ((uint)global::System.BitConverter.SingleToInt32Bits(-((!(num14 - absDimension < 0f) && !alignStart) ? (num14 - absDimension) : 0f))) : ((!(num14 - absDimension < 0f) && !alignStart) ? ((uint)global::System.BitConverter.SingleToInt32Bits(num14 - absDimension)) : 0L)) << 32))) >> 32))
			};
			ClearTempPool();
			LayoutRebuilder.ForceRebuildLayoutImmediate(m_Content);
			global::UnityEngine.Canvas.ForceUpdateCanvases();
			UpdateBounds();
			UpdateScrollbars(global::UnityEngine.Vector2.zero);
			StopMovement();
			UpdatePrevData();
		}

		public void RefillCells(int startItem = 0, bool fillViewRect = false, float contentOffset = 0f)
		{
			if (!global::UnityEngine.Application.isPlaying)
			{
				return;
			}
			int num = (reverseDirection ? (totalCount - startItem) : startItem);
			int num2 = totalCount;
			itemTypeStart = num;
			if ((uint)num2 >> 31 << 31 == 0)
			{
				int num3 = contentConstraintCount;
				int num4 = itemTypeStart;
				int num5 = num;
				int num6 = num;
				int num7 = num3;
				int num8 = num6;
				if (num5 - num7 switch
				{
					0 => 0, 
					-1 => -num8, 
					_ => num8 / num7, 
				} * num3 == 0)
				{
					num = num4;
				}
				else
				{
					int num9 = contentConstraintCount;
					int num10 = contentConstraintCount;
					int num11 = num4;
					int num12 = num9;
					int num13 = num11;
					itemTypeStart = num12 switch
					{
						0 => 0, 
						-1 => -num13, 
						_ => num13 / num12, 
					} * num10;
					int num14 = num4;
					int num15 = num9;
					int num16 = num14;
					num = num15 switch
					{
						0 => 0, 
						-1 => -num16, 
						_ => num16 / num15, 
					} * num10;
				}
			}
			global::UnityEngine.RectTransform rectTransform = m_Content;
			itemTypeEnd = num;
			ReturnToTempPool(reverseDirection, rectTransform.childCount);
			global::UnityEngine.Rect rect = viewRect.rect;
			float absDimension = GetAbsDimension(new global::UnityEngine.Vector2
			{
				x = rect.width,
				y = rect.height
			});
			bool flag;
			float num17;
			float num19;
			if (global::System.Math.Abs(contentOffset) + absDimension > 0f)
			{
				flag = true;
				num17 = 0f;
				float num18 = 0f;
				while (true)
				{
					num19 = ((!reverseDirection) ? NewItemAtEnd(!flag) : NewItemAtStart(!flag));
					if (!(num19 < 0f))
					{
						if (global::System.Math.Abs(contentOffset) + absDimension > num17 + num19)
						{
							flag = false;
							num17 += num19;
							num18 = num19;
							continue;
						}
						num17 += num19;
						flag = false;
						break;
					}
					num19 = num18;
					break;
				}
			}
			else
			{
				num17 = 0f;
				num19 = 0f;
				flag = true;
			}
			if (global::System.Math.Abs(contentOffset) + absDimension > num17)
			{
				while (true)
				{
					float num20 = ((!reverseDirection) ? NewItemAtStart(!flag) : NewItemAtEnd(!flag));
					if (!(num20 < 0f))
					{
						if (!(global::System.Math.Abs(contentOffset) + absDimension > num17 + num20))
						{
							break;
						}
						flag = false;
						num17 += num20;
						continue;
					}
					if (!(num19 > 0f) || !fillViewRect)
					{
						break;
					}
					int num21 = startItem;
					int num22;
					if ((global::System.Math.Abs(contentOffset) + absDimension - num17) / num19 == float.PositiveInfinity)
					{
						num22 = int.MinValue;
					}
					else
					{
						float num23 = (global::System.Math.Abs(contentOffset) + absDimension - num17) / num19;
						num22 = ((num23 == num23) ? ((!(num23 < 2.1474836E+09f)) ? int.MaxValue : ((num23 > -2.1474836E+09f) ? ((int)num23) : int.MinValue)) : 0);
					}
					int num24 = num21 - num22;
					int num25 = startItem;
					int num26;
					if ((global::System.Math.Abs(contentOffset) + absDimension - num17) / num19 == float.PositiveInfinity)
					{
						num26 = int.MinValue;
					}
					else
					{
						float num27 = (global::System.Math.Abs(contentOffset) + absDimension - num17) / num19;
						num26 = ((num27 == num27) ? ((!(num27 < 2.1474836E+09f)) ? int.MaxValue : ((num27 > -2.1474836E+09f) ? ((int)num27) : int.MinValue)) : 0);
					}
					if ((num24 & ~((int)((uint)(num25 - num26) >> 31 << 31) >> 31)) != startItem)
					{
						int num28 = startItem;
						int num29;
						if ((global::System.Math.Abs(contentOffset) + absDimension - num17) / num19 == float.PositiveInfinity)
						{
							num29 = int.MinValue;
						}
						else
						{
							float num30 = (global::System.Math.Abs(contentOffset) + absDimension - num17) / num19;
							num29 = ((num30 == num30) ? ((!(num30 < 2.1474836E+09f)) ? int.MaxValue : ((num30 > -2.1474836E+09f) ? ((int)num30) : int.MinValue)) : 0);
						}
						int num31 = num28 - num29;
						int num32 = startItem;
						int num33;
						if ((global::System.Math.Abs(contentOffset) + absDimension - num17) / num19 == float.PositiveInfinity)
						{
							num33 = int.MinValue;
						}
						else
						{
							float num34 = (global::System.Math.Abs(contentOffset) + absDimension - num17) / num19;
							num33 = ((num34 == num34) ? ((!(num34 < 2.1474836E+09f)) ? int.MaxValue : ((num34 > -2.1474836E+09f) ? ((int)num34) : int.MinValue)) : 0);
						}
						RefillCells(num31 & ~((int)((uint)(num32 - num33) >> 31 << 31) >> 31));
					}
					break;
				}
			}
			global::UnityEngine.Vector2 anchoredPosition = m_Content.anchoredPosition;
			LoopScrollRectDirection loopScrollRectDirection = direction;
			m_Content.anchoredPosition = new global::UnityEngine.Vector2
			{
				x = global::System.BitConverter.Int32BitsToSingle((int)(((loopScrollRectDirection != LoopScrollRectDirection.Vertical) ? ((uint)global::System.BitConverter.SingleToInt32Bits(contentOffset) | ((ulong)(uint)global::System.BitConverter.SingleToInt32Bits(anchoredPosition.y) << 32)) : ((uint)global::System.BitConverter.SingleToInt32Bits(anchoredPosition.x) | ((ulong)(uint)global::System.BitConverter.SingleToInt32Bits(-contentOffset) << 32))) & 0xFFFFFFFFL)),
				y = global::System.BitConverter.Int32BitsToSingle((int)(((loopScrollRectDirection != LoopScrollRectDirection.Vertical) ? ((uint)global::System.BitConverter.SingleToInt32Bits(contentOffset) | ((ulong)(uint)global::System.BitConverter.SingleToInt32Bits(anchoredPosition.y) << 32)) : ((uint)global::System.BitConverter.SingleToInt32Bits(anchoredPosition.x) | ((ulong)(uint)global::System.BitConverter.SingleToInt32Bits(-contentOffset) << 32))) >> 32))
			};
			m_ContentStartPosition = new global::UnityEngine.Vector2
			{
				x = global::System.BitConverter.Int32BitsToSingle((int)(((loopScrollRectDirection != LoopScrollRectDirection.Vertical) ? ((uint)global::System.BitConverter.SingleToInt32Bits(contentOffset) | ((ulong)(uint)global::System.BitConverter.SingleToInt32Bits(anchoredPosition.y) << 32)) : ((uint)global::System.BitConverter.SingleToInt32Bits(anchoredPosition.x) | ((ulong)(uint)global::System.BitConverter.SingleToInt32Bits(-contentOffset) << 32))) & 0xFFFFFFFFL)),
				y = global::System.BitConverter.Int32BitsToSingle((int)(((loopScrollRectDirection != LoopScrollRectDirection.Vertical) ? ((uint)global::System.BitConverter.SingleToInt32Bits(contentOffset) | ((ulong)(uint)global::System.BitConverter.SingleToInt32Bits(anchoredPosition.y) << 32)) : ((uint)global::System.BitConverter.SingleToInt32Bits(anchoredPosition.x) | ((ulong)(uint)global::System.BitConverter.SingleToInt32Bits(-contentOffset) << 32))) >> 32))
			};
			ClearTempPool();
			LayoutRebuilder.ForceRebuildLayoutImmediate(m_Content);
			global::UnityEngine.Canvas.ForceUpdateCanvases();
			UpdateBounds();
			UpdateScrollbars(global::UnityEngine.Vector2.zero);
			StopMovement();
			UpdatePrevData();
		}

		protected float NewItemAtStart(bool includeSpacing = true)
		{
			float num;
			if ((uint)totalCount >> 31 << 31 == 0 && itemTypeStart - contentConstraintCount < 0)
			{
				num = -1f;
			}
			else
			{
				if (contentConstraintCount >= 1)
				{
					int num2 = 0;
					float num3 = 0f;
					float size;
					while (true)
					{
						int num4 = itemTypeStart;
						itemTypeStart = num4 + -1;
						global::UnityEngine.RectTransform fromTempPool = GetFromTempPool(num4 + -1);
						fromTempPool.SetSiblingIndex(deletedItemTypeStart);
						size = GetSize(fromTempPool, includeSpacing);
						if (num2 + 1 >= contentConstraintCount)
						{
							break;
						}
						int num5 = num2 + 1;
						num3 = ((!(size > num3)) ? num3 : size);
						num2 = num5;
					}
					num = ((!(size > num3)) ? num3 : size);
				}
				else
				{
					num = 0f;
				}
				float num6 = threshold;
				threshold = ((!(num6 > num * 1.5f)) ? (num * 1.5f) : num6);
				if (num > 0f)
				{
					bool flag = reverseDirection;
					m_HasRebuiltLayout = false;
					if (flag)
					{
						return num;
					}
					global::UnityEngine.Vector2 vector = GetVector(num);
					global::UnityEngine.RectTransform rectTransform = m_Content;
					global::UnityEngine.Vector2 anchoredPosition = rectTransform.anchoredPosition;
					rectTransform.anchoredPosition = new global::UnityEngine.Vector2
					{
						x = vector.x + anchoredPosition.x,
						y = vector.y + anchoredPosition.y
					};
					global::UnityEngine.Vector2 prevPosition = m_PrevPosition;
					m_PrevPosition = new global::UnityEngine.Vector2
					{
						x = vector.x + prevPosition.x,
						y = vector.y + prevPosition.y
					};
					global::UnityEngine.Vector2 contentStartPosition = m_ContentStartPosition;
					m_ContentStartPosition = new global::UnityEngine.Vector2
					{
						x = vector.x + contentStartPosition.x,
						y = vector.y + contentStartPosition.y
					};
				}
			}
			return num;
		}

		protected float DeleteItemAtStart()
		{
			if (!m_Dragging)
			{
				global::UnityEngine.Vector2 vector = m_Velocity;
				global::UnityEngine.Vector2 zero = global::UnityEngine.Vector2.zero;
				if ((vector.x - zero.x) * (vector.x - zero.x) + (vector.y - zero.y) * (vector.y - zero.y) < 9.9999994E-11f)
				{
					goto IL_0138;
				}
			}
			int num = totalCount;
			if (!((uint)num >> 31 << 31 != 0 || itemTypeEnd < num - contentConstraintCount))
			{
				return 0f;
			}
			IL_0138:
			int childCount = m_Content.childCount;
			int num2 = deletedItemTypeStart;
			int num3 = deletedItemTypeEnd;
			if (childCount - num2 == num3)
			{
				return 0f;
			}
			if (contentConstraintCount < 1)
			{
				return 0f;
			}
			int num4 = 0;
			float num5 = 0f;
			float size;
			while (true)
			{
				global::UnityEngine.Transform child = m_Content.GetChild(deletedItemTypeStart);
				size = GetSize((child is null) ? null : (child as global::UnityEngine.RectTransform));
				ReturnToTempPool(fromStart: true);
				itemTypeStart++;
				if (~num2 + (childCount - num3) == num4 || num4 + 1 >= contentConstraintCount)
				{
					break;
				}
				int num6 = num4 + 1;
				num5 = ((!(size > num5)) ? num5 : size);
				num4 = num6;
			}
			if (!(((!(size > num5)) ? num5 : size) > 0f))
			{
				return (!(size > num5)) ? num5 : size;
			}
			bool flag = reverseDirection;
			m_HasRebuiltLayout = false;
			if (flag)
			{
				return (!(size > num5)) ? num5 : size;
			}
			global::UnityEngine.Vector2 vector2 = GetVector((!(size > num5)) ? num5 : size);
			global::UnityEngine.RectTransform rectTransform = m_Content;
			global::UnityEngine.Vector2 anchoredPosition = rectTransform.anchoredPosition;
			rectTransform.anchoredPosition = new global::UnityEngine.Vector2
			{
				x = anchoredPosition.x - vector2.x,
				y = anchoredPosition.y - vector2.y
			};
			global::UnityEngine.Vector2 prevPosition = m_PrevPosition;
			m_PrevPosition = new global::UnityEngine.Vector2
			{
				x = prevPosition.x - vector2.x,
				y = prevPosition.y - vector2.y
			};
			global::UnityEngine.Vector2 contentStartPosition = m_ContentStartPosition;
			m_ContentStartPosition = new global::UnityEngine.Vector2
			{
				x = contentStartPosition.x - vector2.x,
				y = contentStartPosition.y - vector2.y
			};
			return (!(size > num5)) ? num5 : size;
		}

		protected float NewItemAtEnd(bool includeSpacing = true)
		{
			int num = totalCount;
			float num2;
			if ((uint)num >> 31 << 31 == 0 && itemTypeEnd >= num)
			{
				num2 = -1f;
			}
			else
			{
				int childCount = m_Content.childCount;
				int num3 = deletedItemTypeStart;
				int num4 = deletedItemTypeEnd;
				int num5 = contentConstraintCount;
				int num6 = contentConstraintCount;
				int num7 = num5;
				int num8 = childCount - num3 - num4;
				int num9 = childCount - num3 - num4;
				int num10 = num6;
				int num11 = num9;
				if (num7 - (num8 - num10 switch
				{
					0 => 0, 
					-1 => -num11, 
					_ => num11 / num10, 
				} * num6) >= 1)
				{
					int itemIdx = itemTypeEnd;
					int num12 = childCount - num3 - num4;
					int num13 = childCount - num3 - num4;
					int num14 = num6;
					int num15 = num13;
					int num16 = ~(num12 - num14 switch
					{
						0 => 0, 
						-1 => -num15, 
						_ => num15 / num14, 
					} * num6) + num5;
					float num17 = 0f;
					int num18 = num16;
					while (true)
					{
						global::UnityEngine.RectTransform fromTempPool = GetFromTempPool(itemIdx);
						fromTempPool.SetSiblingIndex(m_Content.childCount + ~deletedItemTypeEnd);
						float size = GetSize(fromTempPool, includeSpacing);
						int num19 = itemTypeEnd;
						int num20 = totalCount;
						itemTypeEnd = num19 + 1;
						if (num20 >= 0 && num19 + 1 >= num20)
						{
							num2 = ((!(size > num17)) ? num17 : size);
							break;
						}
						if (num18 != 0)
						{
							int num21 = num19 + 1;
							int num22 = num18 + -1;
							num17 = ((!(size > num17)) ? num17 : size);
							num18 = num22;
							itemIdx = num21;
							continue;
						}
						num2 = ((!(size > num17)) ? num17 : size);
						break;
					}
				}
				else
				{
					num2 = 0f;
				}
				float num23 = threshold;
				threshold = ((!(num23 > num2 * 1.5f)) ? (num2 * 1.5f) : num23);
				if (!(num2 > 0f))
				{
					return num2;
				}
				bool flag = reverseDirection;
				m_HasRebuiltLayout = false;
				if (!flag)
				{
					return num2;
				}
				global::UnityEngine.Vector2 vector = GetVector(num2);
				global::UnityEngine.RectTransform rectTransform = m_Content;
				global::UnityEngine.Vector2 anchoredPosition = rectTransform.anchoredPosition;
				rectTransform.anchoredPosition = new global::UnityEngine.Vector2
				{
					x = anchoredPosition.x - vector.x,
					y = anchoredPosition.y - vector.y
				};
				global::UnityEngine.Vector2 prevPosition = m_PrevPosition;
				m_PrevPosition = new global::UnityEngine.Vector2
				{
					x = prevPosition.x - vector.x,
					y = prevPosition.y - vector.y
				};
				global::UnityEngine.Vector2 contentStartPosition = m_ContentStartPosition;
				m_ContentStartPosition = new global::UnityEngine.Vector2
				{
					x = contentStartPosition.x - vector.x,
					y = contentStartPosition.y - vector.y
				};
			}
			return num2;
		}

		protected float DeleteItemAtEnd()
		{
			if (!m_Dragging)
			{
				global::UnityEngine.Vector2 vector = m_Velocity;
				global::UnityEngine.Vector2 zero = global::UnityEngine.Vector2.zero;
				if ((vector.x - zero.x) * (vector.x - zero.x) + (vector.y - zero.y) * (vector.y - zero.y) < 9.9999994E-11f)
				{
					goto IL_012d;
				}
			}
			if (!((uint)totalCount >> 31 << 31 != 0 || itemTypeStart >= contentConstraintCount))
			{
				return 0f;
			}
			IL_012d:
			int childCount = m_Content.childCount;
			int num = deletedItemTypeStart;
			int num2 = deletedItemTypeEnd;
			if (childCount - num == num2)
			{
				return 0f;
			}
			if (contentConstraintCount < 1)
			{
				return 0f;
			}
			int num3 = 0;
			float num4 = 0f;
			float size;
			while (true)
			{
				global::UnityEngine.RectTransform rectTransform = m_Content;
				global::UnityEngine.Transform child = rectTransform.GetChild(rectTransform.childCount + ~deletedItemTypeEnd);
				size = GetSize((child is null) ? null : (child as global::UnityEngine.RectTransform));
				ReturnToTempPool(fromStart: false);
				int num5 = itemTypeEnd;
				itemTypeEnd = num5 + -1;
				int num6 = contentConstraintCount;
				if (~num + (childCount - num2) == num3)
				{
					break;
				}
				int num7 = num5 + -1;
				int num8 = num5 + -1;
				int num9 = num6;
				int num10 = num8;
				if (num7 - num9 switch
				{
					0 => 0, 
					-1 => -num10, 
					_ => num10 / num9, 
				} * num6 == 0 || num3 + 1 >= contentConstraintCount)
				{
					break;
				}
				int num11 = num3 + 1;
				num4 = ((!(size > num4)) ? num4 : size);
				num3 = num11;
			}
			if (!(((!(size > num4)) ? num4 : size) > 0f))
			{
				return (!(size > num4)) ? num4 : size;
			}
			bool flag = reverseDirection;
			m_HasRebuiltLayout = false;
			if (!flag)
			{
				return (!(size > num4)) ? num4 : size;
			}
			global::UnityEngine.Vector2 vector2 = GetVector((!(size > num4)) ? num4 : size);
			global::UnityEngine.RectTransform rectTransform2 = m_Content;
			global::UnityEngine.Vector2 anchoredPosition = rectTransform2.anchoredPosition;
			rectTransform2.anchoredPosition = new global::UnityEngine.Vector2
			{
				x = vector2.x + anchoredPosition.x,
				y = vector2.y + anchoredPosition.y
			};
			global::UnityEngine.Vector2 prevPosition = m_PrevPosition;
			m_PrevPosition = new global::UnityEngine.Vector2
			{
				x = vector2.x + prevPosition.x,
				y = vector2.y + prevPosition.y
			};
			global::UnityEngine.Vector2 contentStartPosition = m_ContentStartPosition;
			m_ContentStartPosition = new global::UnityEngine.Vector2
			{
				x = vector2.x + contentStartPosition.x,
				y = vector2.y + contentStartPosition.y
			};
			return (!(size > num4)) ? num4 : size;
		}

		protected abstract global::UnityEngine.RectTransform GetFromTempPool(int itemIdx);

		protected abstract void ReturnToTempPool(bool fromStart, int count = 1);

		protected abstract void ClearTempPool();

		[global::System.ObsoleteAttribute("SrollToCell(int, float) has been renamed to ScrollToCell(int, float).")]
		public void SrollToCell(int index, float speed)
		{
			ScrollToCell(index, speed);
		}

		[global::System.ObsoleteAttribute("SrollToCellWithinTime(int, float) has been renamed to ScrollToCellWithinTime(int, float).")]
		public void SrollToCellWithinTime(int index, float time)
		{
			ScrollToCellWithinTime(index, time);
		}

		public virtual void Rebuild(CanvasUpdate executing)
		{
			switch (executing)
			{
			case CanvasUpdate.Prelayout:
				UpdateCachedData();
				break;
			case CanvasUpdate.PostLayout:
				UpdateBounds();
				UpdateScrollbars(global::UnityEngine.Vector2.zero);
				UpdatePrevData();
				m_HasRebuiltLayout = true;
				break;
			}
		}

		public virtual void LayoutComplete()
		{
		}

		public virtual void GraphicUpdateComplete()
		{
		}

		private void UpdateCachedData()
		{
			global::UnityEngine.Transform transform = base.transform;
			global::UnityEngine.RectTransform horizontalScrollbarRect;
			if (m_HorizontalScrollbar == null)
			{
				horizontalScrollbarRect = null;
			}
			else
			{
				global::UnityEngine.Transform transform2 = m_HorizontalScrollbar.transform;
				horizontalScrollbarRect = ((transform2 is null) ? null : (transform2 as global::UnityEngine.RectTransform));
			}
			m_HorizontalScrollbarRect = horizontalScrollbarRect;
			global::UnityEngine.RectTransform verticalScrollbarRect;
			if (m_VerticalScrollbar == null)
			{
				verticalScrollbarRect = null;
			}
			else
			{
				global::UnityEngine.Transform transform3 = m_VerticalScrollbar.transform;
				verticalScrollbarRect = ((transform3 is null) ? null : (transform3 as global::UnityEngine.RectTransform));
			}
			m_VerticalScrollbarRect = verticalScrollbarRect;
			bool flag = viewRect.parent == transform;
			bool vSliderExpand;
			if ((!m_HorizontalScrollbarRect || m_HorizontalScrollbarRect.parent == transform) & flag & (!m_VerticalScrollbarRect || m_VerticalScrollbarRect.parent == transform))
			{
				m_HSliderExpand = (bool)m_HorizontalScrollbarRect && m_HorizontalScrollbarVisibility == ScrollbarVisibility.AutoHideAndExpandViewport;
				vSliderExpand = (bool)m_VerticalScrollbarRect && m_VerticalScrollbarVisibility == ScrollbarVisibility.AutoHideAndExpandViewport;
			}
			else
			{
				m_HSliderExpand = false;
				vSliderExpand = false;
			}
			m_VSliderExpand = vSliderExpand;
			m_HSliderHeight = ((!(m_HorizontalScrollbarRect == null)) ? m_HorizontalScrollbarRect.rect.height : 0f);
			m_VSliderWidth = ((!(m_VerticalScrollbarRect == null)) ? m_VerticalScrollbarRect.rect.width : 0f);
		}

		protected override void OnEnable()
		{
			base.OnEnable();
			if ((bool)m_HorizontalScrollbar)
			{
				m_HorizontalScrollbar.onValueChanged.AddListener(SetHorizontalNormalizedPosition);
			}
			if ((bool)m_VerticalScrollbar)
			{
				m_VerticalScrollbar.onValueChanged.AddListener(SetVerticalNormalizedPosition);
			}
			CanvasUpdateRegistry.RegisterCanvasElementForLayoutRebuild(this);
			SetDirty();
		}

		protected override void OnDisable()
		{
			CanvasUpdateRegistry.UnRegisterCanvasElementForRebuild(this);
			if ((bool)m_HorizontalScrollbar)
			{
				m_HorizontalScrollbar.onValueChanged.RemoveListener(SetHorizontalNormalizedPosition);
			}
			if ((bool)m_VerticalScrollbar)
			{
				m_VerticalScrollbar.onValueChanged.RemoveListener(SetVerticalNormalizedPosition);
			}
			m_Dragging = false;
			m_Scrolling = false;
			m_HasRebuiltLayout = false;
			m_Tracker.Clear();
			m_Velocity = global::UnityEngine.Vector2.zero;
			LayoutRebuilder.MarkLayoutForRebuild(rectTransform);
			base.OnDisable();
		}

		public override bool IsActive()
		{
			if (base.IsActive())
			{
				return m_Content != null;
			}
			return false;
		}

		private void EnsureLayoutHasRebuilt()
		{
			if (!m_HasRebuiltLayout && !CanvasUpdateRegistry.IsRebuildingLayout())
			{
				global::UnityEngine.Canvas.ForceUpdateCanvases();
			}
		}

		public virtual void StopMovement()
		{
			m_Velocity = global::UnityEngine.Vector2.zero;
		}

		public virtual void OnScroll(global::UnityEngine.EventSystems.PointerEventData data)
		{
			if (!IsActive())
			{
				return;
			}
			EnsureLayoutHasRebuilt();
			UpdateBounds();
			float y = data.scrollDelta.y;
			float num = data.scrollDelta.x;
			bool flag = m_Vertical;
			bool flag2 = m_Horizontal;
			float num2;
			if (flag)
			{
				if (flag2)
				{
					goto IL_017f;
				}
				if (!(global::System.Math.Abs(num) > global::System.Math.Abs(-y)))
				{
					num = -y;
					num2 = 0f;
				}
				else
				{
					num2 = 0f;
				}
			}
			else
			{
				if (!flag2)
				{
					goto IL_017f;
				}
				if (global::System.Math.Abs(-y) > global::System.Math.Abs(num))
				{
					num = -y;
				}
				num2 = num;
				num = 0f;
			}
			IL_0197:
			if (data.IsScrolling())
			{
				m_Scrolling = true;
			}
			global::UnityEngine.Vector2 anchoredPosition = m_Content.anchoredPosition;
			float num3 = m_ScrollSensitivity;
			float y2;
			float x;
			if (m_MovementType != MovementType.Clamped)
			{
				float num4 = anchoredPosition.x + num2 * num3;
				y2 = anchoredPosition.y + num * num3;
				x = num4;
			}
			else
			{
				global::UnityEngine.Vector2 anchoredPosition2 = m_Content.anchoredPosition;
				global::UnityEngine.Vector2 vector = CalculateOffset(new global::UnityEngine.Vector2
				{
					x = anchoredPosition.x + num2 * num3 - anchoredPosition2.x,
					y = anchoredPosition.y + num * num3 - anchoredPosition2.y
				});
				float num5 = anchoredPosition.x + num2 * num3 + vector.x;
				y2 = anchoredPosition.y + num * num3 + vector.y;
				x = num5;
			}
			SetContentAnchoredPosition(new global::UnityEngine.Vector2
			{
				x = x,
				y = y2
			});
			UpdateBounds();
			return;
			IL_017f:
			float num6 = num;
			num = -y;
			num2 = num6;
			goto IL_0197;
		}

		public virtual void OnInitializePotentialDrag(global::UnityEngine.EventSystems.PointerEventData eventData)
		{
			if (eventData.button == global::UnityEngine.EventSystems.PointerEventData.InputButton.Left)
			{
				m_Velocity = global::UnityEngine.Vector2.zero;
			}
		}

		public virtual void OnBeginDrag(global::UnityEngine.EventSystems.PointerEventData eventData)
		{
			if (eventData.button == global::UnityEngine.EventSystems.PointerEventData.InputButton.Left && IsActive())
			{
				UpdateBounds();
				m_PointerStartLocalCursor = global::UnityEngine.Vector2.zero;
				bool flag = global::UnityEngine.RectTransformUtility.ScreenPointToLocalPointInRectangle(viewRect, eventData.position, eventData.pressEventCamera, out m_PointerStartLocalCursor);
				m_ContentStartPosition = m_Content.anchoredPosition;
				m_Dragging = true;
			}
		}

		public virtual void OnEndDrag(global::UnityEngine.EventSystems.PointerEventData eventData)
		{
			if (eventData.button == global::UnityEngine.EventSystems.PointerEventData.InputButton.Left)
			{
				m_Dragging = false;
			}
		}

		public virtual void OnDrag(global::UnityEngine.EventSystems.PointerEventData eventData)
		{
			if (!m_Dragging || eventData.button != global::UnityEngine.EventSystems.PointerEventData.InputButton.Left || !IsActive() || !global::UnityEngine.RectTransformUtility.ScreenPointToLocalPointInRectangle(viewRect, eventData.position, eventData.pressEventCamera, out var localPoint))
			{
				return;
			}
			UpdateBounds();
			global::UnityEngine.RectTransform rectTransform = m_Content;
			float x = m_PointerStartLocalCursor.x;
			float y = m_PointerStartLocalCursor.y;
			float x2 = m_ContentStartPosition.x;
			float y2 = m_ContentStartPosition.y;
			global::UnityEngine.Vector2 anchoredPosition = rectTransform.anchoredPosition;
			global::UnityEngine.Vector2 vector = CalculateOffset(new global::UnityEngine.Vector2
			{
				x = localPoint.x - x + x2 - anchoredPosition.x,
				y = localPoint.y - y + y2 - anchoredPosition.y
			});
			float x3;
			if (m_MovementType != MovementType.Elastic)
			{
				float num = localPoint.x - x + x2 + vector.x;
				float y3 = localPoint.y - y + y2 + vector.y;
				x3 = num;
				SetContentAnchoredPosition(new global::UnityEngine.Vector2
				{
					x = x3,
					y = y3
				});
				return;
			}
			if (vector.x == 0f)
			{
				x3 = localPoint.x - x + x2 + vector.x;
			}
			else
			{
				float x4 = ((global::UnityEngine.Bounds)m_ViewBounds).extents.x;
				x3 = localPoint.x - x + x2 + vector.x - ((!(vector.x >= 0f)) ? (-((x4 + x4) * (1f - 1f / (global::System.Math.Abs(vector.x) * 0.55f / (x4 + x4) + 1f)))) : ((x4 + x4) * (1f - 1f / (global::System.Math.Abs(vector.x) * 0.55f / (x4 + x4) + 1f))));
			}
			if (vector.y == 0f)
			{
				float y3 = localPoint.y - y + y2 + vector.y;
				SetContentAnchoredPosition(new global::UnityEngine.Vector2
				{
					x = x3,
					y = y3
				});
			}
			else
			{
				float y4 = ((global::UnityEngine.Bounds)m_ViewBounds).extents.y;
				float y3 = localPoint.y - y + y2 + vector.y - ((!(vector.y >= 0f)) ? (-((y4 + y4) * (1f - 1f / (global::System.Math.Abs(vector.y) * 0.55f / (y4 + y4) + 1f)))) : ((y4 + y4) * (1f - 1f / (global::System.Math.Abs(vector.y) * 0.55f / (y4 + y4) + 1f))));
				SetContentAnchoredPosition(new global::UnityEngine.Vector2
				{
					x = x3,
					y = y3
				});
			}
		}

		protected virtual void SetContentAnchoredPosition(global::UnityEngine.Vector2 position)
		{
			float num = ((!m_Horizontal) ? m_Content.anchoredPosition.x : position.x);
			float num2 = ((!m_Vertical) ? m_Content.anchoredPosition.y : position.y);
			global::UnityEngine.Vector2 anchoredPosition = m_Content.anchoredPosition;
			if ((num - anchoredPosition.x) * (num - anchoredPosition.x) + (num2 - anchoredPosition.y) * (num2 - anchoredPosition.y) > 0.001f)
			{
				m_Content.anchoredPosition = new global::UnityEngine.Vector2
				{
					x = num,
					y = num2
				};
				UpdateBounds(updateItems: true);
			}
		}

		protected virtual void LateUpdate()
		{
			if (!m_Content)
			{
				return;
			}
			EnsureLayoutHasRebuilt();
			UpdateBounds();
			float unscaledDeltaTime = global::UnityEngine.Time.unscaledDeltaTime;
			global::UnityEngine.Vector2 vector = CalculateOffset(global::UnityEngine.Vector2.zero);
			float y;
			float x2;
			if (m_Dragging)
			{
				float x = vector.x;
				y = vector.y;
				x2 = x;
			}
			else
			{
				float x3 = global::UnityEngine.Vector2.zero.x;
				float y2 = global::UnityEngine.Vector2.zero.y;
				float num;
				float num2;
				bool flag;
				if ((vector.x - x3) * (vector.x - x3) + (vector.y - y2) * (vector.y - y2) < 9.9999994E-11f)
				{
					float x4 = m_Velocity.x;
					float y3 = m_Velocity.y;
					if ((x4 - x3) * (x4 - x3) + (y3 - y2) * (y3 - y2) < 9.9999994E-11f)
					{
						float x5 = vector.x;
						y = vector.y;
						x2 = x5;
						goto IL_080f;
					}
					global::UnityEngine.Vector2 anchoredPosition = m_Content.anchoredPosition;
					float y4 = anchoredPosition.y;
					num = anchoredPosition.x;
					num2 = y4;
					flag = true;
				}
				else
				{
					global::UnityEngine.Vector2 anchoredPosition = m_Content.anchoredPosition;
					float y5 = anchoredPosition.y;
					num = anchoredPosition.x;
					num2 = y5;
					flag = true;
				}
				while (true)
				{
					MovementType movementType = m_MovementType;
					float currentVelocity;
					while (true)
					{
						float num6;
						if (movementType == MovementType.Elastic && ((!flag) ? vector.y : vector.x) != 0f)
						{
							float x6 = m_Velocity.x;
							float y6 = m_Velocity.y;
							float num3 = m_Elasticity;
							bool scrolling = m_Scrolling;
							global::UnityEngine.Vector2 anchoredPosition2 = m_Content.anchoredPosition;
							global::UnityEngine.Vector2 anchoredPosition3 = m_Content.anchoredPosition;
							if (flag)
							{
								currentVelocity = ((!flag) ? y6 : x6);
								num = global::UnityEngine.Mathf.SmoothDamp((!flag) ? anchoredPosition2.y : anchoredPosition2.x, vector.x + anchoredPosition3.x, ref currentVelocity, scrolling ? (num3 * 3f) : num3, float.PositiveInfinity, unscaledDeltaTime);
							}
							else
							{
								currentVelocity = ((!flag) ? y6 : x6);
								num2 = global::UnityEngine.Mathf.SmoothDamp((!flag) ? anchoredPosition2.y : anchoredPosition2.x, vector.y + anchoredPosition3.y, ref currentVelocity, scrolling ? (num3 * 3f) : num3, float.PositiveInfinity, unscaledDeltaTime);
							}
							if (global::System.Math.Abs(currentVelocity) < 1f)
							{
								currentVelocity = 0f;
							}
							if (flag)
							{
								break;
							}
							m_Velocity.y = currentVelocity;
						}
						else if (!m_Inertia)
						{
							if (flag)
							{
								m_Velocity.x = 0f;
								flag = false;
								continue;
							}
							m_Velocity.y = 0f;
						}
						else
						{
							float value2;
							if (flag)
							{
								float value = m_DecelerationRate;
								float x7 = m_Velocity.x;
								float num4 = global::ReSekai.Decompiler.NativeImports.powf(value, unscaledDeltaTime);
								m_Velocity.x = x7 * num4;
								value2 = x7 * num4;
							}
							else
							{
								float value3 = m_DecelerationRate;
								float y7 = m_Velocity.y;
								float num5 = global::ReSekai.Decompiler.NativeImports.powf(value3, unscaledDeltaTime);
								m_Velocity.y = y7 * num5;
								value2 = y7 * num5;
							}
							if (global::System.Math.Abs(value2) < 1f)
							{
								if (flag)
								{
									m_Velocity.x = 0f;
									num6 = 0f;
									goto IL_0687;
								}
								m_Velocity.y = 0f;
								num2 += unscaledDeltaTime * 0f;
							}
							else
							{
								if (flag)
								{
									num6 = m_Velocity.x;
									goto IL_0687;
								}
								num2 += unscaledDeltaTime * m_Velocity.y;
							}
						}
						if (m_MovementType != MovementType.Clamped)
						{
							float x8 = vector.x;
							y = vector.y;
							x2 = x8;
						}
						else
						{
							global::UnityEngine.Vector2 anchoredPosition4 = m_Content.anchoredPosition;
							global::UnityEngine.Vector2 vector2 = CalculateOffset(new global::UnityEngine.Vector2
							{
								x = num - anchoredPosition4.x,
								y = num2 - anchoredPosition4.y
							});
							float num7 = num + vector2.x;
							float num8 = num2 + vector2.y;
							float x9 = vector2.x;
							y = vector2.y;
							x2 = x9;
							num2 = num8;
							num = num7;
						}
						SetContentAnchoredPosition(new global::UnityEngine.Vector2
						{
							x = num,
							y = num2
						});
						goto end_IL_021c;
						IL_0687:
						flag = false;
						num += unscaledDeltaTime * num6;
					}
					m_Velocity.x = currentVelocity;
					flag = false;
					continue;
					end_IL_021c:
					break;
				}
				goto IL_080f;
			}
			IL_0837:
			if (m_Inertia)
			{
				global::UnityEngine.Vector2 anchoredPosition5 = m_Content.anchoredPosition;
				global::UnityEngine.Vector2 prevPosition = m_PrevPosition;
				global::UnityEngine.Vector2 vector3 = m_Velocity;
				global::UnityEngine.Vector2 vector4 = default;
				float x10 = vector3.x;
				float num9 = (anchoredPosition5.x - prevPosition.x) / unscaledDeltaTime - vector3.x;
				float num15;
				if (!(unscaledDeltaTime * 10f < 0f))
				{
					float num10 = unscaledDeltaTime * 10f;
					float num11 = 1f;
					float num12 = num10;
					uint num13 = (uint)global::System.BitConverter.SingleToInt32Bits(num12);
					uint num14 = (uint)global::System.BitConverter.SingleToInt32Bits(num11);
					num15 = ((num12 == num11) ? global::System.BitConverter.Int32BitsToSingle((int)(num13 | num14)) : (((num13 & 0x7FFFFFFF) > 2139095040 && (num13 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num13 | 0x400000)) : (((num14 & 0x7FFFFFFF) > 2139095040 && (num14 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num14 | 0x400000)) : (((num13 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num13 | 0x400000)) : (((num14 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num14 | 0x400000)) : ((!(num12 < num11)) ? num11 : num12))))));
				}
				else
				{
					num15 = 0f;
				}
				vector4.x = x10 + num9 * num15;
				float y8 = vector3.y;
				float num16 = (anchoredPosition5.y - prevPosition.y) / unscaledDeltaTime - vector3.y;
				float num22;
				if (!(unscaledDeltaTime * 10f < 0f))
				{
					float num17 = unscaledDeltaTime * 10f;
					float num18 = 1f;
					float num19 = num17;
					uint num20 = (uint)global::System.BitConverter.SingleToInt32Bits(num19);
					uint num21 = (uint)global::System.BitConverter.SingleToInt32Bits(num18);
					num22 = ((num19 == num18) ? global::System.BitConverter.Int32BitsToSingle((int)(num20 | num21)) : (((num20 & 0x7FFFFFFF) > 2139095040 && (num20 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num20 | 0x400000)) : (((num21 & 0x7FFFFFFF) > 2139095040 && (num21 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num21 | 0x400000)) : (((num20 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num20 | 0x400000)) : (((num21 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num21 | 0x400000)) : ((!(num19 < num18)) ? num18 : num19))))));
				}
				else
				{
					num22 = 0f;
				}
				vector4.y = y8 + num16 * num22;
				m_Velocity = vector4;
			}
			goto IL_0be2;
			IL_080f:
			if (m_Dragging)
			{
				goto IL_0837;
			}
			goto IL_0be2;
			IL_1129:
			UpdateScrollbarVisibility();
			m_Scrolling = false;
			return;
			IL_0be2:
			float x11 = ((global::UnityEngine.Bounds)m_ViewBounds).center.x;
			float y9 = ((global::UnityEngine.Bounds)m_ViewBounds).center.y;
			float z = ((global::UnityEngine.Bounds)m_ViewBounds).center.z;
			float x12 = ((global::UnityEngine.Bounds)m_PrevViewBounds).center.x;
			float y10 = ((global::UnityEngine.Bounds)m_PrevViewBounds).center.y;
			float z2 = ((global::UnityEngine.Bounds)m_PrevViewBounds).center.z;
			if ((z - z2) * (z - z2) + ((x11 - x12) * (x11 - x12) + (y9 - y10) * (y9 - y10)) < 9.9999994E-11f)
			{
				float y11 = ((global::UnityEngine.Bounds)m_PrevViewBounds).extents.y;
				float z3 = ((global::UnityEngine.Bounds)m_PrevViewBounds).extents.z;
				float x13 = ((global::UnityEngine.Bounds)m_PrevViewBounds).extents.x;
				float x14 = ((global::UnityEngine.Bounds)m_ViewBounds).extents.x;
				float y12 = ((global::UnityEngine.Bounds)m_ViewBounds).extents.y;
				float z4 = ((global::UnityEngine.Bounds)m_ViewBounds).extents.z;
				if ((z4 - z3) * (z4 - z3) + ((y12 - y11) * (y12 - y11) + (x14 - x13) * (x14 - x13)) < 9.9999994E-11f)
				{
					float x15 = ((global::UnityEngine.Bounds)m_ContentBounds).center.x;
					float y13 = ((global::UnityEngine.Bounds)m_ContentBounds).center.y;
					float z5 = ((global::UnityEngine.Bounds)m_ContentBounds).center.z;
					float x16 = ((global::UnityEngine.Bounds)m_PrevContentBounds).center.x;
					float y14 = ((global::UnityEngine.Bounds)m_PrevContentBounds).center.y;
					float z6 = ((global::UnityEngine.Bounds)m_PrevContentBounds).center.z;
					if ((z5 - z6) * (z5 - z6) + ((x15 - x16) * (x15 - x16) + (y13 - y14) * (y13 - y14)) < 9.9999994E-11f)
					{
						float y15 = ((global::UnityEngine.Bounds)m_PrevContentBounds).extents.y;
						float z7 = ((global::UnityEngine.Bounds)m_PrevContentBounds).extents.z;
						float x17 = ((global::UnityEngine.Bounds)m_PrevContentBounds).extents.x;
						float x18 = ((global::UnityEngine.Bounds)m_ContentBounds).extents.x;
						float y16 = ((global::UnityEngine.Bounds)m_ContentBounds).extents.y;
						float z8 = ((global::UnityEngine.Bounds)m_ContentBounds).extents.z;
						if ((z8 - z7) * (z8 - z7) + ((y16 - y15) * (y16 - y15) + (x18 - x17) * (x18 - x17)) < 9.9999994E-11f)
						{
							global::UnityEngine.Vector2 anchoredPosition6 = m_Content.anchoredPosition;
							float x19 = m_PrevPosition.x;
							float y17 = m_PrevPosition.y;
							if ((anchoredPosition6.x - x19) * (anchoredPosition6.x - x19) + (anchoredPosition6.y - y17) * (anchoredPosition6.y - y17) < 9.9999994E-11f)
							{
								goto IL_1129;
							}
						}
					}
				}
			}
			UpdateScrollbars(new global::UnityEngine.Vector2
			{
				x = x2,
				y = y
			});
			global::UnityEngine.UISystemProfilerApi.AddMarker("ScrollRect.value", this);
			ScrollRectEvent scrollRectEvent = m_OnValueChanged;
			float x20 = horizontalNormalizedPosition;
			float y18 = verticalNormalizedPosition;
			scrollRectEvent.Invoke(new global::UnityEngine.Vector2
			{
				x = x20,
				y = y18
			});
			UpdatePrevData();
			goto IL_1129;
		}

		protected void UpdatePrevData()
		{
			float x;
			float y;
			if (m_Content == null)
			{
				x = global::UnityEngine.Vector2.zero.x;
				y = global::UnityEngine.Vector2.zero.y;
			}
			else
			{
				global::UnityEngine.Vector2 anchoredPosition = m_Content.anchoredPosition;
				float x2 = anchoredPosition.x;
				y = anchoredPosition.y;
				x = x2;
			}
			m_PrevPosition.x = x;
			float x3 = ((global::UnityEngine.Bounds)m_ViewBounds).center.x;
			float y2 = ((global::UnityEngine.Bounds)m_ViewBounds).center.y;
			float z = ((global::UnityEngine.Bounds)m_ViewBounds).center.z;
			float x4 = ((global::UnityEngine.Bounds)m_ViewBounds).extents.x;
			m_PrevPosition.y = y;
			m_PrevViewBounds.center = ((global::UnityEngine.Bounds)m_ViewBounds).center;
			m_PrevContentBounds = m_ContentBounds;
			m_PrevViewBounds.extents = ((global::UnityEngine.Bounds)m_ViewBounds).extents;
		}

		public void GetHorizonalOffsetAndSize(out float totalSize, out float offset)
		{
			LoopScrollSizeHelper loopScrollSizeHelper = sizeHelper;
			float num2;
			int startLine;
			float num3;
			if (loopScrollSizeHelper != null)
			{
				global::UnityEngine.Vector2 itemsSize = loopScrollSizeHelper.GetItemsSize(TotalLines);
				float num = contentSpacing;
				int totalLines = TotalLines;
				totalSize = itemsSize.x + num * (float)(totalLines + -1);
				float x = ((global::UnityEngine.Bounds)m_ContentBounds).center.x;
				float x2 = ((global::UnityEngine.Bounds)m_ContentBounds).extents.x;
				global::UnityEngine.Vector2 itemsSize2 = sizeHelper.GetItemsSize(StartLine);
				num2 = contentSpacing;
				startLine = StartLine;
				num3 = x - x2 - itemsSize2.x;
			}
			else
			{
				float x3 = ((global::UnityEngine.Bounds)m_ContentBounds).extents.x;
				float num4 = contentSpacing;
				int currentLines = CurrentLines;
				int currentLines2 = CurrentLines;
				int totalLines2 = TotalLines;
				float num5 = contentSpacing;
				int totalLines3 = TotalLines;
				totalSize = (x3 + x3 - num4 * (float)(currentLines + -1)) / (float)currentLines2 * (float)totalLines2 + num5 * (float)(totalLines3 + -1);
				float x4 = ((global::UnityEngine.Bounds)m_ContentBounds).center.x;
				float x5 = ((global::UnityEngine.Bounds)m_ContentBounds).extents.x;
				int startLine2 = StartLine;
				num2 = contentSpacing;
				startLine = StartLine;
				num3 = x4 - x5 - (x3 + x3 - num4 * (float)(currentLines + -1)) / (float)currentLines2 * (float)startLine2;
			}
			offset = num3 - num2 * (float)startLine;
		}

		public void GetVerticalOffsetAndSize(out float totalSize, out float offset)
		{
			LoopScrollSizeHelper loopScrollSizeHelper = sizeHelper;
			float num2;
			int startLine;
			float num3;
			if (loopScrollSizeHelper != null)
			{
				global::UnityEngine.Vector2 itemsSize = loopScrollSizeHelper.GetItemsSize(TotalLines);
				float num = contentSpacing;
				int totalLines = TotalLines;
				totalSize = itemsSize.y + num * (float)(totalLines + -1);
				float y = ((global::UnityEngine.Bounds)m_ContentBounds).center.y;
				float y2 = ((global::UnityEngine.Bounds)m_ContentBounds).extents.y;
				global::UnityEngine.Vector2 itemsSize2 = sizeHelper.GetItemsSize(StartLine);
				num2 = contentSpacing;
				startLine = StartLine;
				num3 = y + y2 + itemsSize2.y;
			}
			else
			{
				float y3 = ((global::UnityEngine.Bounds)m_ContentBounds).extents.y;
				float num4 = contentSpacing;
				int currentLines = CurrentLines;
				int currentLines2 = CurrentLines;
				int totalLines2 = TotalLines;
				float num5 = contentSpacing;
				int totalLines3 = TotalLines;
				totalSize = (y3 + y3 - num4 * (float)(currentLines + -1)) / (float)currentLines2 * (float)totalLines2 + num5 * (float)(totalLines3 + -1);
				float y4 = ((global::UnityEngine.Bounds)m_ContentBounds).center.y;
				float y5 = ((global::UnityEngine.Bounds)m_ContentBounds).extents.y;
				int startLine2 = StartLine;
				num2 = contentSpacing;
				startLine = StartLine;
				num3 = y4 + y5 + (y3 + y3 - num4 * (float)(currentLines + -1)) / (float)currentLines2 * (float)startLine2;
			}
			offset = num3 + num2 * (float)startLine;
		}

		private void UpdateScrollbars(global::UnityEngine.Vector2 offset)
		{
			if ((bool)m_HorizontalScrollbar)
			{
				float x = ((global::UnityEngine.Bounds)m_ContentBounds).extents.x;
				Scrollbar scrollbar;
				float size;
				if (x + x > 0f)
				{
					if (totalCount < 1)
					{
						scrollbar = m_HorizontalScrollbar;
						size = 1f;
					}
					else
					{
						GetHorizonalOffsetAndSize(out var totalSize, out var _);
						scrollbar = m_HorizontalScrollbar;
						float x2 = ((global::UnityEngine.Bounds)m_ViewBounds).extents.x;
						float num6;
						if (!((x2 + x2 - global::System.Math.Abs(offset.x)) / totalSize < 0f))
						{
							float num = (x2 + x2 - global::System.Math.Abs(offset.x)) / totalSize;
							float num2 = 1f;
							float num3 = num;
							uint num4 = (uint)global::System.BitConverter.SingleToInt32Bits(num3);
							uint num5 = (uint)global::System.BitConverter.SingleToInt32Bits(num2);
							num6 = ((num3 == num2) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | num5)) : (((num4 & 0x7FFFFFFF) > 2139095040 && (num4 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | 0x400000)) : (((num5 & 0x7FFFFFFF) > 2139095040 && (num5 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : (((num4 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | 0x400000)) : (((num5 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : ((!(num3 < num2)) ? num2 : num3))))));
						}
						else
						{
							num6 = 0f;
						}
						size = num6;
					}
				}
				else
				{
					scrollbar = m_HorizontalScrollbar;
					size = 1f;
				}
				scrollbar.size = size;
				m_HorizontalScrollbar.value = horizontalNormalizedPosition;
			}
			if (!m_VerticalScrollbar)
			{
				return;
			}
			float y = ((global::UnityEngine.Bounds)m_ContentBounds).extents.y;
			Scrollbar scrollbar2;
			float size2;
			if (y + y > 0f)
			{
				if (totalCount < 1)
				{
					scrollbar2 = m_VerticalScrollbar;
					size2 = 1f;
				}
				else
				{
					GetVerticalOffsetAndSize(out var totalSize2, out var _);
					scrollbar2 = m_VerticalScrollbar;
					float y2 = ((global::UnityEngine.Bounds)m_ViewBounds).extents.y;
					float num12;
					if (!((y2 + y2 - global::System.Math.Abs(offset.y)) / totalSize2 < 0f))
					{
						float num7 = (y2 + y2 - global::System.Math.Abs(offset.y)) / totalSize2;
						float num8 = 1f;
						float num9 = num7;
						uint num10 = (uint)global::System.BitConverter.SingleToInt32Bits(num9);
						uint num11 = (uint)global::System.BitConverter.SingleToInt32Bits(num8);
						num12 = ((num9 == num8) ? global::System.BitConverter.Int32BitsToSingle((int)(num10 | num11)) : (((num10 & 0x7FFFFFFF) > 2139095040 && (num10 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num10 | 0x400000)) : (((num11 & 0x7FFFFFFF) > 2139095040 && (num11 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num11 | 0x400000)) : (((num10 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num10 | 0x400000)) : (((num11 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num11 | 0x400000)) : ((!(num9 < num8)) ? num8 : num9))))));
					}
					else
					{
						num12 = 0f;
					}
					size2 = num12;
				}
			}
			else
			{
				scrollbar2 = m_VerticalScrollbar;
				size2 = 1f;
			}
			scrollbar2.size = size2;
			m_VerticalScrollbar.value = verticalNormalizedPosition;
		}

		private void SetHorizontalNormalizedPosition(float value)
		{
			SetNormalizedPosition(value, 0);
		}

		private void SetVerticalNormalizedPosition(float value)
		{
			SetNormalizedPosition(value, 1);
		}

		protected virtual void SetNormalizedPosition(float value, int axis)
		{
			if (totalCount < 1)
			{
				return;
			}
			int num = itemTypeStart;
			if (itemTypeEnd <= num)
			{
				return;
			}
			EnsureLayoutHasRebuilt();
			UpdateBounds();
			global::UnityEngine.Vector2 anchoredPosition = m_Content.anchoredPosition;
			float num2;
			if (axis != 0)
			{
				if (axis != 1)
				{
					throw new global::System.IndexOutOfRangeException("Invalid Vector2 index!");
				}
				GetVerticalOffsetAndSize(out var totalSize, out var offset);
				float y = ((global::UnityEngine.Bounds)m_ViewBounds).extents.y;
				if (!(totalSize >= y + y))
				{
					num2 = anchoredPosition.y;
				}
				else
				{
					float y2 = ((global::UnityEngine.Bounds)m_ViewBounds).center.y;
					num2 = anchoredPosition.y - (offset - (totalSize - (y + y)) * value - (y + y2));
				}
			}
			else
			{
				GetHorizonalOffsetAndSize(out var totalSize2, out var offset2);
				float x = ((global::UnityEngine.Bounds)m_ViewBounds).extents.x;
				if (!(totalSize2 >= x + x))
				{
					num2 = anchoredPosition.x;
				}
				else
				{
					float x2 = ((global::UnityEngine.Bounds)m_ViewBounds).center.x;
					num2 = anchoredPosition.x + (x2 - x - (totalSize2 - (x + x)) * value - offset2);
				}
			}
			global::UnityEngine.Vector2 anchoredPosition2 = m_Content.anchoredPosition;
			float num3;
			if (axis == 0)
			{
				num3 = anchoredPosition2.x;
			}
			else
			{
				if (axis != 1)
				{
					throw new global::System.IndexOutOfRangeException("Invalid Vector3 index!");
				}
				num3 = anchoredPosition2.y;
			}
			if (!(global::System.Math.Abs(num3 - num2) > 0.01f))
			{
				return;
			}
			float x3;
			if (axis != 0)
			{
				if (axis != 1)
				{
					throw new global::System.IndexOutOfRangeException("Invalid Vector3 index!");
				}
				x3 = anchoredPosition2.x;
			}
			else
			{
				float num4 = num2;
				num2 = anchoredPosition2.y;
				x3 = num4;
			}
			m_Content.anchoredPosition = new global::UnityEngine.Vector2
			{
				x = x3,
				y = num2
			};
			if (axis != 1)
			{
				if (axis != 0)
				{
					throw new global::System.IndexOutOfRangeException("Invalid Vector2 index!");
				}
				m_Velocity.x = 0f;
			}
			else
			{
				m_Velocity.y = 0f;
			}
			UpdateBounds(updateItems: true);
			return;
		}

		private static float RubberDelta(float overStretching, float viewSize)
		{
			return (!(overStretching >= 0f)) ? (-((1f - 1f / (global::System.Math.Abs(overStretching) * 0.55f / viewSize + 1f)) * viewSize)) : ((1f - 1f / (global::System.Math.Abs(overStretching) * 0.55f / viewSize + 1f)) * viewSize);
		}

		protected override void OnRectTransformDimensionsChange()
		{
			SetDirty();
		}

		public virtual void CalculateLayoutInputHorizontal()
		{
		}

		public virtual void CalculateLayoutInputVertical()
		{
		}

		public virtual void SetLayoutHorizontal()
		{
			m_Tracker.Clear();
			if (m_HSliderExpand || m_VSliderExpand)
			{
				global::UnityEngine.RectTransform rectTransform = viewRect;
				m_Tracker.Add(this, rectTransform, global::UnityEngine.DrivenTransformProperties.None);
				viewRect.anchorMin = global::UnityEngine.Vector2.zero;
				viewRect.anchorMax = global::UnityEngine.Vector2.one;
				viewRect.sizeDelta = global::UnityEngine.Vector2.zero;
				viewRect.anchoredPosition = global::UnityEngine.Vector2.zero;
				LayoutRebuilder.ForceRebuildLayoutImmediate(m_Content);
				global::UnityEngine.Rect rect = viewRect.rect;
				global::UnityEngine.Rect rect2 = viewRect.rect;
				m_ViewBounds.center = new global::UnityEngine.Vector3
				{
					x = rect.x + rect.width * 0.5f,
					y = rect.y + rect.height * 0.5f
				};
				m_ViewBounds.extents = new global::UnityEngine.Vector3
				{
					x = rect2.width * 0.5f,
					y = rect2.height * 0.5f
				};
				global::UnityEngine.Bounds bounds = GetBounds();
				bool vSliderExpand = m_VSliderExpand;
				m_ContentBounds = bounds;
				if (vSliderExpand && vScrollingNeeded)
				{
					global::UnityEngine.RectTransform rectTransform2 = viewRect;
					float vSliderWidth = m_VSliderWidth;
					float num = m_VerticalScrollbarSpacing;
					global::UnityEngine.Vector2 sizeDelta = viewRect.sizeDelta;
					rectTransform2.sizeDelta = new global::UnityEngine.Vector2
					{
						x = -(vSliderWidth + num),
						y = sizeDelta.y
					};
					LayoutRebuilder.ForceRebuildLayoutImmediate(m_Content);
					global::UnityEngine.Rect rect3 = viewRect.rect;
					global::UnityEngine.Rect rect4 = viewRect.rect;
					m_ViewBounds.center = new global::UnityEngine.Vector3
					{
						x = rect3.x + rect3.width * 0.5f,
						y = rect3.y + rect3.height * 0.5f
					};
					m_ViewBounds.extents = new global::UnityEngine.Vector3
					{
						x = rect4.width * 0.5f,
						y = rect4.height * 0.5f
					};
					m_ContentBounds = GetBounds();
				}
			}
			if (m_HSliderExpand && hScrollingNeeded)
			{
				global::UnityEngine.RectTransform rectTransform3 = viewRect;
				global::UnityEngine.Vector2 sizeDelta2 = viewRect.sizeDelta;
				float hSliderHeight = m_HSliderHeight;
				float num2 = m_HorizontalScrollbarSpacing;
				rectTransform3.sizeDelta = new global::UnityEngine.Vector2
				{
					x = sizeDelta2.x,
					y = -(hSliderHeight + num2)
				};
				global::UnityEngine.Rect rect5 = viewRect.rect;
				global::UnityEngine.Rect rect6 = viewRect.rect;
				m_ViewBounds.center = new global::UnityEngine.Vector3
				{
					x = rect5.x + rect5.width * 0.5f,
					y = rect5.y + rect5.height * 0.5f
				};
				m_ViewBounds.extents = new global::UnityEngine.Vector3
				{
					x = rect6.width * 0.5f,
					y = rect6.height * 0.5f
				};
				m_ContentBounds = GetBounds();
			}
			if (m_VSliderExpand && vScrollingNeeded && viewRect.sizeDelta.x == 0f && viewRect.sizeDelta.y < 0f)
			{
				global::UnityEngine.RectTransform rectTransform4 = viewRect;
				float vSliderWidth2 = m_VSliderWidth;
				float num3 = m_VerticalScrollbarSpacing;
				global::UnityEngine.Vector2 sizeDelta3 = viewRect.sizeDelta;
				rectTransform4.sizeDelta = new global::UnityEngine.Vector2
				{
					x = -(vSliderWidth2 + num3),
					y = sizeDelta3.y
				};
			}
		}

		public virtual void SetLayoutVertical()
		{
			UpdateScrollbarLayout();
			global::UnityEngine.Rect rect = viewRect.rect;
			global::UnityEngine.Rect rect2 = viewRect.rect;
			m_ViewBounds.center = new global::UnityEngine.Vector3
			{
				x = rect.x + rect.width * 0.5f,
				y = rect.y + rect.height * 0.5f
			};
			m_ViewBounds.extents = new global::UnityEngine.Vector3
			{
				x = rect2.width * 0.5f,
				y = rect2.height * 0.5f
			};
			m_ContentBounds = GetBounds();
		}

		private void UpdateScrollbarVisibility()
		{
			UpdateOneScrollbarVisibility(vScrollingNeeded, m_Vertical, m_VerticalScrollbarVisibility, m_VerticalScrollbar);
			UpdateOneScrollbarVisibility(hScrollingNeeded, m_Horizontal, m_HorizontalScrollbarVisibility, m_HorizontalScrollbar);
		}

		private static void UpdateOneScrollbarVisibility(bool xScrollingNeeded, bool xAxisEnabled, ScrollbarVisibility scrollbarVisibility, Scrollbar scrollbar)
		{
			if (!scrollbar)
			{
				return;
			}
			bool activeSelf = scrollbar.gameObject.activeSelf;
			global::UnityEngine.GameObject gameObject;
			bool active;
			if (scrollbarVisibility != ScrollbarVisibility.Permanent)
			{
				if (activeSelf == xScrollingNeeded)
				{
					return;
				}
				gameObject = scrollbar.gameObject;
				active = xScrollingNeeded;
			}
			else
			{
				if (activeSelf == xAxisEnabled)
				{
					return;
				}
				gameObject = scrollbar.gameObject;
				active = xAxisEnabled;
			}
			gameObject.SetActive(active);
		}

		private void UpdateScrollbarLayout()
		{
			if (m_VSliderExpand && (bool)m_HorizontalScrollbar)
			{
				global::UnityEngine.RectTransform horizontalScrollbarRect = m_HorizontalScrollbarRect;
				m_Tracker.Add(this, horizontalScrollbarRect, global::UnityEngine.DrivenTransformProperties.None);
				global::UnityEngine.RectTransform horizontalScrollbarRect2 = m_HorizontalScrollbarRect;
				global::UnityEngine.Vector2 anchorMin = horizontalScrollbarRect2.anchorMin;
				horizontalScrollbarRect2.anchorMin = new global::UnityEngine.Vector2
				{
					y = anchorMin.y
				};
				global::UnityEngine.RectTransform horizontalScrollbarRect3 = m_HorizontalScrollbarRect;
				global::UnityEngine.Vector2 anchorMax = horizontalScrollbarRect3.anchorMax;
				horizontalScrollbarRect3.anchorMax = new global::UnityEngine.Vector2
				{
					x = 1f,
					y = anchorMax.y
				};
				global::UnityEngine.RectTransform horizontalScrollbarRect4 = m_HorizontalScrollbarRect;
				global::UnityEngine.Vector2 anchoredPosition = horizontalScrollbarRect4.anchoredPosition;
				horizontalScrollbarRect4.anchoredPosition = new global::UnityEngine.Vector2
				{
					y = anchoredPosition.y
				};
				bool flag = vScrollingNeeded;
				global::UnityEngine.RectTransform horizontalScrollbarRect5 = m_HorizontalScrollbarRect;
				float y;
				float x;
				if (flag)
				{
					float num = m_VerticalScrollbarSpacing;
					float vSliderWidth = m_VSliderWidth;
					global::UnityEngine.Vector2 sizeDelta = horizontalScrollbarRect5.sizeDelta;
					float num2 = -(num + vSliderWidth);
					y = sizeDelta.y;
					x = num2;
				}
				else
				{
					global::UnityEngine.Vector2 sizeDelta2 = horizontalScrollbarRect5.sizeDelta;
					y = sizeDelta2.y;
					x = 0f;
				}
				horizontalScrollbarRect5.sizeDelta = new global::UnityEngine.Vector2
				{
					x = x,
					y = y
				};
			}
			if (m_HSliderExpand && (bool)m_VerticalScrollbar)
			{
				global::UnityEngine.RectTransform verticalScrollbarRect = m_VerticalScrollbarRect;
				m_Tracker.Add(this, verticalScrollbarRect, global::UnityEngine.DrivenTransformProperties.None);
				global::UnityEngine.RectTransform verticalScrollbarRect2 = m_VerticalScrollbarRect;
				global::UnityEngine.Vector2 anchorMin2 = verticalScrollbarRect2.anchorMin;
				verticalScrollbarRect2.anchorMin = new global::UnityEngine.Vector2
				{
					x = anchorMin2.x
				};
				global::UnityEngine.RectTransform verticalScrollbarRect3 = m_VerticalScrollbarRect;
				global::UnityEngine.Vector2 anchorMax2 = verticalScrollbarRect3.anchorMax;
				verticalScrollbarRect3.anchorMax = new global::UnityEngine.Vector2
				{
					x = anchorMax2.x,
					y = 1f
				};
				global::UnityEngine.RectTransform verticalScrollbarRect4 = m_VerticalScrollbarRect;
				global::UnityEngine.Vector2 anchoredPosition2 = verticalScrollbarRect4.anchoredPosition;
				verticalScrollbarRect4.anchoredPosition = new global::UnityEngine.Vector2
				{
					x = anchoredPosition2.x
				};
				bool flag2 = hScrollingNeeded;
				global::UnityEngine.RectTransform verticalScrollbarRect5 = m_VerticalScrollbarRect;
				global::UnityEngine.Vector2 sizeDelta3 = verticalScrollbarRect5.sizeDelta;
				float y2 = ((!flag2) ? 0f : (-(m_HSliderHeight + m_HorizontalScrollbarSpacing)));
				verticalScrollbarRect5.sizeDelta = new global::UnityEngine.Vector2
				{
					x = sizeDelta3.x,
					y = y2
				};
			}
		}

		protected void UpdateBounds(bool updateItems = false)
		{
			global::UnityEngine.Rect rect = viewRect.rect;
			global::UnityEngine.Rect rect2 = viewRect.rect;
			m_ViewBounds.center = new global::UnityEngine.Vector3
			{
				x = rect.x + rect.width * 0.5f,
				y = rect.y + rect.height * 0.5f
			};
			m_ViewBounds.extents = new global::UnityEngine.Vector3
			{
				x = rect2.width * 0.5f,
				y = rect2.height * 0.5f
			};
			m_ContentBounds = GetBounds();
			if (m_Content == null)
			{
				return;
			}
			if (global::UnityEngine.Application.isPlaying && updateItems && UpdateItems(ref m_ViewBounds, ref m_ContentBounds))
			{
				EnsureLayoutHasRebuilt();
				m_ContentBounds = GetBounds();
			}
			global::UnityEngine.RectTransform rectTransform = m_Content;
			if (rectTransform is null)
			{
				throw new global::System.NullReferenceException();
			}
			float x = ((global::UnityEngine.Bounds)m_ContentBounds).extents.x;
			float y = ((global::UnityEngine.Bounds)m_ContentBounds).extents.y;
			float z = ((global::UnityEngine.Bounds)m_ContentBounds).extents.z;
			float x2 = ((global::UnityEngine.Bounds)m_ContentBounds).center.x;
			float y2 = ((global::UnityEngine.Bounds)m_ContentBounds).center.y;
			float z2 = ((global::UnityEngine.Bounds)m_ContentBounds).center.z;
			global::UnityEngine.Vector2 pivot = rectTransform.pivot;
			float x3 = ((global::UnityEngine.Bounds)m_ViewBounds).extents.x;
			float y3 = ((global::UnityEngine.Bounds)m_ViewBounds).extents.y;
			MovementType movementType = m_MovementType;
			m_ContentBounds.center = new global::UnityEngine.Vector3
			{
				x = global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(x2 - (pivot.x + -0.5f) * (x3 + x3 - (x + x))) ^ ((global::System.BitConverter.SingleToInt32Bits(x2 - (pivot.x + -0.5f) * (x3 + x3 - (x + x))) ^ global::System.BitConverter.SingleToInt32Bits(x2)) & ~((x3 + x3 - (x + x) > 0f) ? (-1) : 0))),
				y = global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(y2 - (pivot.y + -0.5f) * (y3 + y3 - (y + y))) ^ ((global::System.BitConverter.SingleToInt32Bits(y2 - (pivot.y + -0.5f) * (y3 + y3 - (y + y))) ^ global::System.BitConverter.SingleToInt32Bits(y2)) & ~((y3 + y3 - (y + y) > 0f) ? (-1) : 0))),
				z = z2
			};
			m_ContentBounds.extents = new global::UnityEngine.Vector3
			{
				x = global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(x3 + x3) ^ ((global::System.BitConverter.SingleToInt32Bits(x3 + x3) ^ global::System.BitConverter.SingleToInt32Bits(x + x)) & ~((x3 + x3 - (x + x) > 0f) ? (-1) : 0))) * 0.5f,
				y = global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(y3 + y3) ^ ((global::System.BitConverter.SingleToInt32Bits(y3 + y3) ^ global::System.BitConverter.SingleToInt32Bits(y + y)) & ~((y3 + y3 - (y + y) > 0f) ? (-1) : 0))) * 0.5f,
				z = (z + z) * 0.5f
			};
			if (movementType != MovementType.Clamped)
			{
				return;
			}
			float x4 = ((global::UnityEngine.Bounds)m_ViewBounds).extents.x;
			float x5 = ((global::UnityEngine.Bounds)m_ContentBounds).center.x;
			float x6 = ((global::UnityEngine.Bounds)m_ContentBounds).extents.x;
			float x7 = ((global::UnityEngine.Bounds)m_ViewBounds).center.x;
			float num = global::UnityEngine.Vector2.zero.y;
			float num2 = ((x7 + x4 > x5 + x6) ? global::System.Math.Min(x7 - x4 - (x5 - x6), x7 + x4 - (x5 + x6)) : ((!(x7 - x4 < x5 - x6)) ? global::UnityEngine.Vector2.zero.x : global::System.Math.Max(x7 - x4 - (x5 - x6), x7 + x4 - (x5 + x6))));
			float y4 = ((global::UnityEngine.Bounds)m_ViewBounds).center.y;
			float y5 = ((global::UnityEngine.Bounds)m_ViewBounds).extents.y;
			float y6 = ((global::UnityEngine.Bounds)m_ContentBounds).center.y;
			float y7 = ((global::UnityEngine.Bounds)m_ContentBounds).extents.y;
			if (y4 - y5 < y6 - y7)
			{
				num = global::System.Math.Max(y4 - y5 - (y6 - y7), y4 + y5 - (y6 + y7));
			}
			else if (y4 + y5 > y6 + y7)
			{
				num = global::System.Math.Min(y4 - y5 - (y6 - y7), y4 + y5 - (y6 + y7));
			}
			if (num2 * num2 + num * num > float.Epsilon)
			{
				global::UnityEngine.Vector2 anchoredPosition = m_Content.anchoredPosition;
				if (!m_Horizontal)
				{
					global::UnityEngine.Vector2 anchoredPosition2 = m_Content.anchoredPosition;
				}
				if (!m_Vertical)
				{
					_ = m_Content.anchoredPosition;
				}
			}
		}

		internal static void AdjustBounds(ref global::UnityEngine.Bounds viewBounds, ref global::UnityEngine.Vector2 contentPivot, ref global::UnityEngine.Vector3 contentSize, ref global::UnityEngine.Vector3 contentPos)
		{
			float x = viewBounds.extents.x;
			float y = viewBounds.extents.y;
			float x2 = contentSize.x;
			float y2 = contentSize.y;
			if (x + x - x2 > 0f)
			{
				float x3 = contentPivot.x;
				contentPos.x -= (x + x - x2) * (x3 + -0.5f);
				float x4 = viewBounds.extents.x;
				contentSize.x = x4 + x4;
			}
			if (y + y - y2 > 0f)
			{
				float y3 = contentPivot.y;
				contentPos.y -= (y + y - y2) * (y3 + -0.5f);
				float y4 = viewBounds.extents.y;
				contentSize.y = y4 + y4;
			}
		}

		private global::UnityEngine.Bounds GetBounds()
		{
			if (m_Content == null)
			{
				return new global::UnityEngine.Bounds
				{
					center = default
				};
			}
			m_Content.GetWorldCorners(m_Corners);
			global::UnityEngine.Matrix4x4 viewWorldToLocalMatrix = viewRect.worldToLocalMatrix;
			return InternalGetBounds(m_Corners, ref viewWorldToLocalMatrix);
		}

		internal static global::UnityEngine.Bounds InternalGetBounds(global::UnityEngine.Vector3[] corners, ref global::UnityEngine.Matrix4x4 viewWorldToLocalMatrix)
		{
			long num = 0L;
			float num2 = float.MaxValue;
			float num3 = float.MinValue;
			float num4 = float.MaxValue;
			float num5 = float.MinValue;
			float num6 = float.MaxValue;
			float num7 = float.MinValue;
			global::UnityEngine.Vector3 vector;
			while (true)
			{
				vector = viewWorldToLocalMatrix.MultiplyPoint3x4(corners[(nint)num]);
				if (num + 1L == 4L)
				{
					break;
				}
				long num8 = num + 1L;
				float num9 = ((!(vector.x < num2)) ? num2 : vector.x);
				float num10 = ((!(vector.x > num3)) ? num3 : vector.x);
				float num11 = ((!(vector.y < num4)) ? num4 : vector.y);
				float num12 = ((!(vector.y > num5)) ? num5 : vector.y);
				float num13 = ((!(vector.z < num6)) ? num6 : vector.z);
				num7 = ((!(vector.z > num7)) ? num7 : vector.z);
				num6 = num13;
				num5 = num12;
				num4 = num11;
				num3 = num10;
				num2 = num9;
				num = num8;
			}
			float x = global::UnityEngine.Vector3.zero.x;
			float y = global::UnityEngine.Vector3.zero.y;
			float z = global::UnityEngine.Vector3.zero.z;
			return new global::UnityEngine.Bounds
			{
				center = new global::UnityEngine.Vector3
				{
					x = ((((!(vector.x < num2)) ? num2 : vector.x) - x * 0.5f < ((!(vector.x > num3)) ? num3 : vector.x)) ? (((!(vector.x < num2)) ? num2 : vector.x) - x * 0.5f) : ((!(vector.x > num3)) ? num3 : vector.x)) + (((((!(vector.x < num2)) ? num2 : vector.x) + x * 0.5f > ((!(vector.x > num3)) ? num3 : vector.x)) ? (((!(vector.x < num2)) ? num2 : vector.x) + x * 0.5f) : ((!(vector.x > num3)) ? num3 : vector.x)) - ((((!(vector.x < num2)) ? num2 : vector.x) - x * 0.5f < ((!(vector.x > num3)) ? num3 : vector.x)) ? (((!(vector.x < num2)) ? num2 : vector.x) - x * 0.5f) : ((!(vector.x > num3)) ? num3 : vector.x))) * 0.5f,
					y = ((((!(vector.y < num4)) ? num4 : vector.y) - y * 0.5f < ((!(vector.y > num5)) ? num5 : vector.y)) ? (((!(vector.y < num4)) ? num4 : vector.y) - y * 0.5f) : ((!(vector.y > num5)) ? num5 : vector.y)) + (((((!(vector.y < num4)) ? num4 : vector.y) + y * 0.5f > ((!(vector.y > num5)) ? num5 : vector.y)) ? (((!(vector.y < num4)) ? num4 : vector.y) + y * 0.5f) : ((!(vector.y > num5)) ? num5 : vector.y)) - ((((!(vector.y < num4)) ? num4 : vector.y) - y * 0.5f < ((!(vector.y > num5)) ? num5 : vector.y)) ? (((!(vector.y < num4)) ? num4 : vector.y) - y * 0.5f) : ((!(vector.y > num5)) ? num5 : vector.y))) * 0.5f,
					z = ((((!(vector.z < num6)) ? num6 : vector.z) - z * 0.5f < ((!(vector.z > num7)) ? num7 : vector.z)) ? (((!(vector.z < num6)) ? num6 : vector.z) - z * 0.5f) : ((!(vector.z > num7)) ? num7 : vector.z)) + (((((!(vector.z < num6)) ? num6 : vector.z) + z * 0.5f > ((!(vector.z > num7)) ? num7 : vector.z)) ? (((!(vector.z < num6)) ? num6 : vector.z) + z * 0.5f) : ((!(vector.z > num7)) ? num7 : vector.z)) - ((((!(vector.z < num6)) ? num6 : vector.z) - z * 0.5f < ((!(vector.z > num7)) ? num7 : vector.z)) ? (((!(vector.z < num6)) ? num6 : vector.z) - z * 0.5f) : ((!(vector.z > num7)) ? num7 : vector.z))) * 0.5f
				},
				extents = new global::UnityEngine.Vector3
				{
					x = (((((!(vector.x < num2)) ? num2 : vector.x) + x * 0.5f > ((!(vector.x > num3)) ? num3 : vector.x)) ? (((!(vector.x < num2)) ? num2 : vector.x) + x * 0.5f) : ((!(vector.x > num3)) ? num3 : vector.x)) - ((((!(vector.x < num2)) ? num2 : vector.x) - x * 0.5f < ((!(vector.x > num3)) ? num3 : vector.x)) ? (((!(vector.x < num2)) ? num2 : vector.x) - x * 0.5f) : ((!(vector.x > num3)) ? num3 : vector.x))) * 0.5f,
					y = (((((!(vector.y < num4)) ? num4 : vector.y) + y * 0.5f > ((!(vector.y > num5)) ? num5 : vector.y)) ? (((!(vector.y < num4)) ? num4 : vector.y) + y * 0.5f) : ((!(vector.y > num5)) ? num5 : vector.y)) - ((((!(vector.y < num4)) ? num4 : vector.y) - y * 0.5f < ((!(vector.y > num5)) ? num5 : vector.y)) ? (((!(vector.y < num4)) ? num4 : vector.y) - y * 0.5f) : ((!(vector.y > num5)) ? num5 : vector.y))) * 0.5f,
					z = (((((!(vector.z < num6)) ? num6 : vector.z) + z * 0.5f > ((!(vector.z > num7)) ? num7 : vector.z)) ? (((!(vector.z < num6)) ? num6 : vector.z) + z * 0.5f) : ((!(vector.z > num7)) ? num7 : vector.z)) - ((((!(vector.z < num6)) ? num6 : vector.z) - z * 0.5f < ((!(vector.z > num7)) ? num7 : vector.z)) ? (((!(vector.z < num6)) ? num6 : vector.z) - z * 0.5f) : ((!(vector.z > num7)) ? num7 : vector.z))) * 0.5f
				}
			};
		}

		private global::UnityEngine.Bounds GetBounds4Item(int index)
		{
			if (!(m_Content == null))
			{
				int num = itemTypeStart;
				if (index - num < 0)
				{
					return new global::UnityEngine.Bounds
					{
						center = default
					};
				}
				if (index - num >= m_Content.childCount)
				{
					return new global::UnityEngine.Bounds
					{
						center = default
					};
				}
				global::UnityEngine.Transform child = m_Content.GetChild(index - num);
				global::UnityEngine.RectTransform rectTransform = ((child is null) ? null : (child as global::UnityEngine.RectTransform));
				if (rectTransform == null)
				{
					return new global::UnityEngine.Bounds
					{
						center = default
					};
				}
				rectTransform.GetWorldCorners(m_Corners);
				global::UnityEngine.Matrix4x4 viewWorldToLocalMatrix = viewRect.worldToLocalMatrix;
				return InternalGetBounds(m_Corners, ref viewWorldToLocalMatrix);
			}
			return new global::UnityEngine.Bounds
			{
				center = default
			};
		}

		private global::UnityEngine.Vector2 CalculateOffset(global::UnityEngine.Vector2 delta)
		{
			if ((uint)totalCount >> 31 << 31 != 0)
			{
				return delta;
			}
			if (m_MovementType == MovementType.Unrestricted)
			{
				return delta;
			}
			float num = ((global::UnityEngine.Bounds)m_ContentBounds).extents.y;
			float num2 = ((global::UnityEngine.Bounds)m_ContentBounds).extents.z;
			global::UnityEngine.Bounds contentBounds = m_ContentBounds;
			float num3 = ((global::UnityEngine.Bounds)m_ContentBounds).center.x;
			float num4 = ((global::UnityEngine.Bounds)m_ContentBounds).center.y;
			float num5 = ((global::UnityEngine.Bounds)m_ContentBounds).center.z;
			float num6 = ((global::UnityEngine.Bounds)m_ContentBounds).extents.x;
			if (m_Horizontal)
			{
				GetHorizonalOffsetAndSize(out var totalSize, out var offset);
				global::UnityEngine.Bounds bounds = new global::UnityEngine.Bounds
				{
					center = new global::UnityEngine.Vector3
					{
						x = global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(offset + totalSize) ^ ((global::System.BitConverter.SingleToInt32Bits(offset + totalSize) ^ global::System.BitConverter.SingleToInt32Bits(global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(offset) ^ ((global::System.BitConverter.SingleToInt32Bits(offset) ^ global::System.BitConverter.SingleToInt32Bits(num3 - num6)) & ((offset > num3 - num6) ? (-1) : 0))) + (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num3 + num6) ^ ((global::System.BitConverter.SingleToInt32Bits(num3 + num6) ^ global::System.BitConverter.SingleToInt32Bits(offset)) & ~((num3 + num6 > offset) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(offset) ^ ((global::System.BitConverter.SingleToInt32Bits(offset) ^ global::System.BitConverter.SingleToInt32Bits(num3 - num6)) & ((offset > num3 - num6) ? (-1) : 0)))) * 0.5f - (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num3 + num6) ^ ((global::System.BitConverter.SingleToInt32Bits(num3 + num6) ^ global::System.BitConverter.SingleToInt32Bits(offset)) & ~((num3 + num6 > offset) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(offset) ^ ((global::System.BitConverter.SingleToInt32Bits(offset) ^ global::System.BitConverter.SingleToInt32Bits(num3 - num6)) & ((offset > num3 - num6) ? (-1) : 0)))) * 0.5f)) & ((offset + totalSize > global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(offset) ^ ((global::System.BitConverter.SingleToInt32Bits(offset) ^ global::System.BitConverter.SingleToInt32Bits(num3 - num6)) & ((offset > num3 - num6) ? (-1) : 0))) + (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num3 + num6) ^ ((global::System.BitConverter.SingleToInt32Bits(num3 + num6) ^ global::System.BitConverter.SingleToInt32Bits(offset)) & ~((num3 + num6 > offset) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(offset) ^ ((global::System.BitConverter.SingleToInt32Bits(offset) ^ global::System.BitConverter.SingleToInt32Bits(num3 - num6)) & ((offset > num3 - num6) ? (-1) : 0)))) * 0.5f - (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num3 + num6) ^ ((global::System.BitConverter.SingleToInt32Bits(num3 + num6) ^ global::System.BitConverter.SingleToInt32Bits(offset)) & ~((num3 + num6 > offset) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(offset) ^ ((global::System.BitConverter.SingleToInt32Bits(offset) ^ global::System.BitConverter.SingleToInt32Bits(num3 - num6)) & ((offset > num3 - num6) ? (-1) : 0)))) * 0.5f) ? (-1) : 0))) + (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(offset + totalSize) ^ ((global::System.BitConverter.SingleToInt32Bits(offset + totalSize) ^ global::System.BitConverter.SingleToInt32Bits((global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num3 + num6) ^ ((global::System.BitConverter.SingleToInt32Bits(num3 + num6) ^ global::System.BitConverter.SingleToInt32Bits(offset)) & ~((num3 + num6 > offset) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(offset) ^ ((global::System.BitConverter.SingleToInt32Bits(offset) ^ global::System.BitConverter.SingleToInt32Bits(num3 - num6)) & ((offset > num3 - num6) ? (-1) : 0)))) * 0.5f + (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(offset) ^ ((global::System.BitConverter.SingleToInt32Bits(offset) ^ global::System.BitConverter.SingleToInt32Bits(num3 - num6)) & ((offset > num3 - num6) ? (-1) : 0))) + (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num3 + num6) ^ ((global::System.BitConverter.SingleToInt32Bits(num3 + num6) ^ global::System.BitConverter.SingleToInt32Bits(offset)) & ~((num3 + num6 > offset) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(offset) ^ ((global::System.BitConverter.SingleToInt32Bits(offset) ^ global::System.BitConverter.SingleToInt32Bits(num3 - num6)) & ((offset > num3 - num6) ? (-1) : 0)))) * 0.5f))) & (((global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num3 + num6) ^ ((global::System.BitConverter.SingleToInt32Bits(num3 + num6) ^ global::System.BitConverter.SingleToInt32Bits(offset)) & ~((num3 + num6 > offset) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(offset) ^ ((global::System.BitConverter.SingleToInt32Bits(offset) ^ global::System.BitConverter.SingleToInt32Bits(num3 - num6)) & ((offset > num3 - num6) ? (-1) : 0)))) * 0.5f + (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(offset) ^ ((global::System.BitConverter.SingleToInt32Bits(offset) ^ global::System.BitConverter.SingleToInt32Bits(num3 - num6)) & ((offset > num3 - num6) ? (-1) : 0))) + (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num3 + num6) ^ ((global::System.BitConverter.SingleToInt32Bits(num3 + num6) ^ global::System.BitConverter.SingleToInt32Bits(offset)) & ~((num3 + num6 > offset) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(offset) ^ ((global::System.BitConverter.SingleToInt32Bits(offset) ^ global::System.BitConverter.SingleToInt32Bits(num3 - num6)) & ((offset > num3 - num6) ? (-1) : 0)))) * 0.5f) > offset + totalSize) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(offset + totalSize) ^ ((global::System.BitConverter.SingleToInt32Bits(offset + totalSize) ^ global::System.BitConverter.SingleToInt32Bits(global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(offset) ^ ((global::System.BitConverter.SingleToInt32Bits(offset) ^ global::System.BitConverter.SingleToInt32Bits(num3 - num6)) & ((offset > num3 - num6) ? (-1) : 0))) + (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num3 + num6) ^ ((global::System.BitConverter.SingleToInt32Bits(num3 + num6) ^ global::System.BitConverter.SingleToInt32Bits(offset)) & ~((num3 + num6 > offset) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(offset) ^ ((global::System.BitConverter.SingleToInt32Bits(offset) ^ global::System.BitConverter.SingleToInt32Bits(num3 - num6)) & ((offset > num3 - num6) ? (-1) : 0)))) * 0.5f - (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num3 + num6) ^ ((global::System.BitConverter.SingleToInt32Bits(num3 + num6) ^ global::System.BitConverter.SingleToInt32Bits(offset)) & ~((num3 + num6 > offset) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(offset) ^ ((global::System.BitConverter.SingleToInt32Bits(offset) ^ global::System.BitConverter.SingleToInt32Bits(num3 - num6)) & ((offset > num3 - num6) ? (-1) : 0)))) * 0.5f)) & ((offset + totalSize > global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(offset) ^ ((global::System.BitConverter.SingleToInt32Bits(offset) ^ global::System.BitConverter.SingleToInt32Bits(num3 - num6)) & ((offset > num3 - num6) ? (-1) : 0))) + (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num3 + num6) ^ ((global::System.BitConverter.SingleToInt32Bits(num3 + num6) ^ global::System.BitConverter.SingleToInt32Bits(offset)) & ~((num3 + num6 > offset) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(offset) ^ ((global::System.BitConverter.SingleToInt32Bits(offset) ^ global::System.BitConverter.SingleToInt32Bits(num3 - num6)) & ((offset > num3 - num6) ? (-1) : 0)))) * 0.5f - (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num3 + num6) ^ ((global::System.BitConverter.SingleToInt32Bits(num3 + num6) ^ global::System.BitConverter.SingleToInt32Bits(offset)) & ~((num3 + num6 > offset) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(offset) ^ ((global::System.BitConverter.SingleToInt32Bits(offset) ^ global::System.BitConverter.SingleToInt32Bits(num3 - num6)) & ((offset > num3 - num6) ? (-1) : 0)))) * 0.5f) ? (-1) : 0)))) * 0.5f,
						y = global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num4) ^ ((global::System.BitConverter.SingleToInt32Bits(num4) ^ global::System.BitConverter.SingleToInt32Bits(global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num4) ^ ((global::System.BitConverter.SingleToInt32Bits(num4) ^ global::System.BitConverter.SingleToInt32Bits(num4 - num)) & ((num4 > num4 - num) ? (-1) : 0))) + (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num4 + num) ^ ((global::System.BitConverter.SingleToInt32Bits(num4 + num) ^ global::System.BitConverter.SingleToInt32Bits(num4)) & ~((num4 + num > num4) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num4) ^ ((global::System.BitConverter.SingleToInt32Bits(num4) ^ global::System.BitConverter.SingleToInt32Bits(num4 - num)) & ((num4 > num4 - num) ? (-1) : 0)))) * 0.5f - (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num4 + num) ^ ((global::System.BitConverter.SingleToInt32Bits(num4 + num) ^ global::System.BitConverter.SingleToInt32Bits(num4)) & ~((num4 + num > num4) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num4) ^ ((global::System.BitConverter.SingleToInt32Bits(num4) ^ global::System.BitConverter.SingleToInt32Bits(num4 - num)) & ((num4 > num4 - num) ? (-1) : 0)))) * 0.5f)) & ((num4 > global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num4) ^ ((global::System.BitConverter.SingleToInt32Bits(num4) ^ global::System.BitConverter.SingleToInt32Bits(num4 - num)) & ((num4 > num4 - num) ? (-1) : 0))) + (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num4 + num) ^ ((global::System.BitConverter.SingleToInt32Bits(num4 + num) ^ global::System.BitConverter.SingleToInt32Bits(num4)) & ~((num4 + num > num4) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num4) ^ ((global::System.BitConverter.SingleToInt32Bits(num4) ^ global::System.BitConverter.SingleToInt32Bits(num4 - num)) & ((num4 > num4 - num) ? (-1) : 0)))) * 0.5f - (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num4 + num) ^ ((global::System.BitConverter.SingleToInt32Bits(num4 + num) ^ global::System.BitConverter.SingleToInt32Bits(num4)) & ~((num4 + num > num4) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num4) ^ ((global::System.BitConverter.SingleToInt32Bits(num4) ^ global::System.BitConverter.SingleToInt32Bits(num4 - num)) & ((num4 > num4 - num) ? (-1) : 0)))) * 0.5f) ? (-1) : 0))) + (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num4) ^ ((global::System.BitConverter.SingleToInt32Bits(num4) ^ global::System.BitConverter.SingleToInt32Bits((global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num4 + num) ^ ((global::System.BitConverter.SingleToInt32Bits(num4 + num) ^ global::System.BitConverter.SingleToInt32Bits(num4)) & ~((num4 + num > num4) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num4) ^ ((global::System.BitConverter.SingleToInt32Bits(num4) ^ global::System.BitConverter.SingleToInt32Bits(num4 - num)) & ((num4 > num4 - num) ? (-1) : 0)))) * 0.5f + (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num4) ^ ((global::System.BitConverter.SingleToInt32Bits(num4) ^ global::System.BitConverter.SingleToInt32Bits(num4 - num)) & ((num4 > num4 - num) ? (-1) : 0))) + (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num4 + num) ^ ((global::System.BitConverter.SingleToInt32Bits(num4 + num) ^ global::System.BitConverter.SingleToInt32Bits(num4)) & ~((num4 + num > num4) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num4) ^ ((global::System.BitConverter.SingleToInt32Bits(num4) ^ global::System.BitConverter.SingleToInt32Bits(num4 - num)) & ((num4 > num4 - num) ? (-1) : 0)))) * 0.5f))) & (((global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num4 + num) ^ ((global::System.BitConverter.SingleToInt32Bits(num4 + num) ^ global::System.BitConverter.SingleToInt32Bits(num4)) & ~((num4 + num > num4) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num4) ^ ((global::System.BitConverter.SingleToInt32Bits(num4) ^ global::System.BitConverter.SingleToInt32Bits(num4 - num)) & ((num4 > num4 - num) ? (-1) : 0)))) * 0.5f + (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num4) ^ ((global::System.BitConverter.SingleToInt32Bits(num4) ^ global::System.BitConverter.SingleToInt32Bits(num4 - num)) & ((num4 > num4 - num) ? (-1) : 0))) + (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num4 + num) ^ ((global::System.BitConverter.SingleToInt32Bits(num4 + num) ^ global::System.BitConverter.SingleToInt32Bits(num4)) & ~((num4 + num > num4) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num4) ^ ((global::System.BitConverter.SingleToInt32Bits(num4) ^ global::System.BitConverter.SingleToInt32Bits(num4 - num)) & ((num4 > num4 - num) ? (-1) : 0)))) * 0.5f) > num4) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num4) ^ ((global::System.BitConverter.SingleToInt32Bits(num4) ^ global::System.BitConverter.SingleToInt32Bits(global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num4) ^ ((global::System.BitConverter.SingleToInt32Bits(num4) ^ global::System.BitConverter.SingleToInt32Bits(num4 - num)) & ((num4 > num4 - num) ? (-1) : 0))) + (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num4 + num) ^ ((global::System.BitConverter.SingleToInt32Bits(num4 + num) ^ global::System.BitConverter.SingleToInt32Bits(num4)) & ~((num4 + num > num4) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num4) ^ ((global::System.BitConverter.SingleToInt32Bits(num4) ^ global::System.BitConverter.SingleToInt32Bits(num4 - num)) & ((num4 > num4 - num) ? (-1) : 0)))) * 0.5f - (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num4 + num) ^ ((global::System.BitConverter.SingleToInt32Bits(num4 + num) ^ global::System.BitConverter.SingleToInt32Bits(num4)) & ~((num4 + num > num4) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num4) ^ ((global::System.BitConverter.SingleToInt32Bits(num4) ^ global::System.BitConverter.SingleToInt32Bits(num4 - num)) & ((num4 > num4 - num) ? (-1) : 0)))) * 0.5f)) & ((num4 > global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num4) ^ ((global::System.BitConverter.SingleToInt32Bits(num4) ^ global::System.BitConverter.SingleToInt32Bits(num4 - num)) & ((num4 > num4 - num) ? (-1) : 0))) + (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num4 + num) ^ ((global::System.BitConverter.SingleToInt32Bits(num4 + num) ^ global::System.BitConverter.SingleToInt32Bits(num4)) & ~((num4 + num > num4) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num4) ^ ((global::System.BitConverter.SingleToInt32Bits(num4) ^ global::System.BitConverter.SingleToInt32Bits(num4 - num)) & ((num4 > num4 - num) ? (-1) : 0)))) * 0.5f - (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num4 + num) ^ ((global::System.BitConverter.SingleToInt32Bits(num4 + num) ^ global::System.BitConverter.SingleToInt32Bits(num4)) & ~((num4 + num > num4) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num4) ^ ((global::System.BitConverter.SingleToInt32Bits(num4) ^ global::System.BitConverter.SingleToInt32Bits(num4 - num)) & ((num4 > num4 - num) ? (-1) : 0)))) * 0.5f) ? (-1) : 0)))) * 0.5f,
						z = ((!(((!(num5 - num2 < num5)) ? num5 : (num5 - num2)) + (((!(num5 + num2 > num5)) ? num5 : (num5 + num2)) - ((!(num5 - num2 < num5)) ? num5 : (num5 - num2))) * 0.5f - (((!(num5 + num2 > num5)) ? num5 : (num5 + num2)) - ((!(num5 - num2 < num5)) ? num5 : (num5 - num2))) * 0.5f < num5)) ? num5 : (((!(num5 - num2 < num5)) ? num5 : (num5 - num2)) + (((!(num5 + num2 > num5)) ? num5 : (num5 + num2)) - ((!(num5 - num2 < num5)) ? num5 : (num5 - num2))) * 0.5f - (((!(num5 + num2 > num5)) ? num5 : (num5 + num2)) - ((!(num5 - num2 < num5)) ? num5 : (num5 - num2))) * 0.5f)) + (((!((((!(num5 + num2 > num5)) ? num5 : (num5 + num2)) - ((!(num5 - num2 < num5)) ? num5 : (num5 - num2))) * 0.5f + (((!(num5 - num2 < num5)) ? num5 : (num5 - num2)) + (((!(num5 + num2 > num5)) ? num5 : (num5 + num2)) - ((!(num5 - num2 < num5)) ? num5 : (num5 - num2))) * 0.5f) > num5)) ? num5 : ((((!(num5 + num2 > num5)) ? num5 : (num5 + num2)) - ((!(num5 - num2 < num5)) ? num5 : (num5 - num2))) * 0.5f + (((!(num5 - num2 < num5)) ? num5 : (num5 - num2)) + (((!(num5 + num2 > num5)) ? num5 : (num5 + num2)) - ((!(num5 - num2 < num5)) ? num5 : (num5 - num2))) * 0.5f))) - ((!(((!(num5 - num2 < num5)) ? num5 : (num5 - num2)) + (((!(num5 + num2 > num5)) ? num5 : (num5 + num2)) - ((!(num5 - num2 < num5)) ? num5 : (num5 - num2))) * 0.5f - (((!(num5 + num2 > num5)) ? num5 : (num5 + num2)) - ((!(num5 - num2 < num5)) ? num5 : (num5 - num2))) * 0.5f < num5)) ? num5 : (((!(num5 - num2 < num5)) ? num5 : (num5 - num2)) + (((!(num5 + num2 > num5)) ? num5 : (num5 + num2)) - ((!(num5 - num2 < num5)) ? num5 : (num5 - num2))) * 0.5f - (((!(num5 + num2 > num5)) ? num5 : (num5 + num2)) - ((!(num5 - num2 < num5)) ? num5 : (num5 - num2))) * 0.5f))) * 0.5f
					},
					extents = new global::UnityEngine.Vector3
					{
						x = (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(offset + totalSize) ^ ((global::System.BitConverter.SingleToInt32Bits(offset + totalSize) ^ global::System.BitConverter.SingleToInt32Bits((global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num3 + num6) ^ ((global::System.BitConverter.SingleToInt32Bits(num3 + num6) ^ global::System.BitConverter.SingleToInt32Bits(offset)) & ~((num3 + num6 > offset) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(offset) ^ ((global::System.BitConverter.SingleToInt32Bits(offset) ^ global::System.BitConverter.SingleToInt32Bits(num3 - num6)) & ((offset > num3 - num6) ? (-1) : 0)))) * 0.5f + (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(offset) ^ ((global::System.BitConverter.SingleToInt32Bits(offset) ^ global::System.BitConverter.SingleToInt32Bits(num3 - num6)) & ((offset > num3 - num6) ? (-1) : 0))) + (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num3 + num6) ^ ((global::System.BitConverter.SingleToInt32Bits(num3 + num6) ^ global::System.BitConverter.SingleToInt32Bits(offset)) & ~((num3 + num6 > offset) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(offset) ^ ((global::System.BitConverter.SingleToInt32Bits(offset) ^ global::System.BitConverter.SingleToInt32Bits(num3 - num6)) & ((offset > num3 - num6) ? (-1) : 0)))) * 0.5f))) & (((global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num3 + num6) ^ ((global::System.BitConverter.SingleToInt32Bits(num3 + num6) ^ global::System.BitConverter.SingleToInt32Bits(offset)) & ~((num3 + num6 > offset) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(offset) ^ ((global::System.BitConverter.SingleToInt32Bits(offset) ^ global::System.BitConverter.SingleToInt32Bits(num3 - num6)) & ((offset > num3 - num6) ? (-1) : 0)))) * 0.5f + (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(offset) ^ ((global::System.BitConverter.SingleToInt32Bits(offset) ^ global::System.BitConverter.SingleToInt32Bits(num3 - num6)) & ((offset > num3 - num6) ? (-1) : 0))) + (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num3 + num6) ^ ((global::System.BitConverter.SingleToInt32Bits(num3 + num6) ^ global::System.BitConverter.SingleToInt32Bits(offset)) & ~((num3 + num6 > offset) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(offset) ^ ((global::System.BitConverter.SingleToInt32Bits(offset) ^ global::System.BitConverter.SingleToInt32Bits(num3 - num6)) & ((offset > num3 - num6) ? (-1) : 0)))) * 0.5f) > offset + totalSize) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(offset + totalSize) ^ ((global::System.BitConverter.SingleToInt32Bits(offset + totalSize) ^ global::System.BitConverter.SingleToInt32Bits(global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(offset) ^ ((global::System.BitConverter.SingleToInt32Bits(offset) ^ global::System.BitConverter.SingleToInt32Bits(num3 - num6)) & ((offset > num3 - num6) ? (-1) : 0))) + (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num3 + num6) ^ ((global::System.BitConverter.SingleToInt32Bits(num3 + num6) ^ global::System.BitConverter.SingleToInt32Bits(offset)) & ~((num3 + num6 > offset) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(offset) ^ ((global::System.BitConverter.SingleToInt32Bits(offset) ^ global::System.BitConverter.SingleToInt32Bits(num3 - num6)) & ((offset > num3 - num6) ? (-1) : 0)))) * 0.5f - (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num3 + num6) ^ ((global::System.BitConverter.SingleToInt32Bits(num3 + num6) ^ global::System.BitConverter.SingleToInt32Bits(offset)) & ~((num3 + num6 > offset) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(offset) ^ ((global::System.BitConverter.SingleToInt32Bits(offset) ^ global::System.BitConverter.SingleToInt32Bits(num3 - num6)) & ((offset > num3 - num6) ? (-1) : 0)))) * 0.5f)) & ((offset + totalSize > global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(offset) ^ ((global::System.BitConverter.SingleToInt32Bits(offset) ^ global::System.BitConverter.SingleToInt32Bits(num3 - num6)) & ((offset > num3 - num6) ? (-1) : 0))) + (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num3 + num6) ^ ((global::System.BitConverter.SingleToInt32Bits(num3 + num6) ^ global::System.BitConverter.SingleToInt32Bits(offset)) & ~((num3 + num6 > offset) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(offset) ^ ((global::System.BitConverter.SingleToInt32Bits(offset) ^ global::System.BitConverter.SingleToInt32Bits(num3 - num6)) & ((offset > num3 - num6) ? (-1) : 0)))) * 0.5f - (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num3 + num6) ^ ((global::System.BitConverter.SingleToInt32Bits(num3 + num6) ^ global::System.BitConverter.SingleToInt32Bits(offset)) & ~((num3 + num6 > offset) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(offset) ^ ((global::System.BitConverter.SingleToInt32Bits(offset) ^ global::System.BitConverter.SingleToInt32Bits(num3 - num6)) & ((offset > num3 - num6) ? (-1) : 0)))) * 0.5f) ? (-1) : 0)))) * 0.5f,
						y = (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num4) ^ ((global::System.BitConverter.SingleToInt32Bits(num4) ^ global::System.BitConverter.SingleToInt32Bits((global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num4 + num) ^ ((global::System.BitConverter.SingleToInt32Bits(num4 + num) ^ global::System.BitConverter.SingleToInt32Bits(num4)) & ~((num4 + num > num4) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num4) ^ ((global::System.BitConverter.SingleToInt32Bits(num4) ^ global::System.BitConverter.SingleToInt32Bits(num4 - num)) & ((num4 > num4 - num) ? (-1) : 0)))) * 0.5f + (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num4) ^ ((global::System.BitConverter.SingleToInt32Bits(num4) ^ global::System.BitConverter.SingleToInt32Bits(num4 - num)) & ((num4 > num4 - num) ? (-1) : 0))) + (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num4 + num) ^ ((global::System.BitConverter.SingleToInt32Bits(num4 + num) ^ global::System.BitConverter.SingleToInt32Bits(num4)) & ~((num4 + num > num4) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num4) ^ ((global::System.BitConverter.SingleToInt32Bits(num4) ^ global::System.BitConverter.SingleToInt32Bits(num4 - num)) & ((num4 > num4 - num) ? (-1) : 0)))) * 0.5f))) & (((global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num4 + num) ^ ((global::System.BitConverter.SingleToInt32Bits(num4 + num) ^ global::System.BitConverter.SingleToInt32Bits(num4)) & ~((num4 + num > num4) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num4) ^ ((global::System.BitConverter.SingleToInt32Bits(num4) ^ global::System.BitConverter.SingleToInt32Bits(num4 - num)) & ((num4 > num4 - num) ? (-1) : 0)))) * 0.5f + (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num4) ^ ((global::System.BitConverter.SingleToInt32Bits(num4) ^ global::System.BitConverter.SingleToInt32Bits(num4 - num)) & ((num4 > num4 - num) ? (-1) : 0))) + (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num4 + num) ^ ((global::System.BitConverter.SingleToInt32Bits(num4 + num) ^ global::System.BitConverter.SingleToInt32Bits(num4)) & ~((num4 + num > num4) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num4) ^ ((global::System.BitConverter.SingleToInt32Bits(num4) ^ global::System.BitConverter.SingleToInt32Bits(num4 - num)) & ((num4 > num4 - num) ? (-1) : 0)))) * 0.5f) > num4) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num4) ^ ((global::System.BitConverter.SingleToInt32Bits(num4) ^ global::System.BitConverter.SingleToInt32Bits(global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num4) ^ ((global::System.BitConverter.SingleToInt32Bits(num4) ^ global::System.BitConverter.SingleToInt32Bits(num4 - num)) & ((num4 > num4 - num) ? (-1) : 0))) + (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num4 + num) ^ ((global::System.BitConverter.SingleToInt32Bits(num4 + num) ^ global::System.BitConverter.SingleToInt32Bits(num4)) & ~((num4 + num > num4) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num4) ^ ((global::System.BitConverter.SingleToInt32Bits(num4) ^ global::System.BitConverter.SingleToInt32Bits(num4 - num)) & ((num4 > num4 - num) ? (-1) : 0)))) * 0.5f - (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num4 + num) ^ ((global::System.BitConverter.SingleToInt32Bits(num4 + num) ^ global::System.BitConverter.SingleToInt32Bits(num4)) & ~((num4 + num > num4) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num4) ^ ((global::System.BitConverter.SingleToInt32Bits(num4) ^ global::System.BitConverter.SingleToInt32Bits(num4 - num)) & ((num4 > num4 - num) ? (-1) : 0)))) * 0.5f)) & ((num4 > global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num4) ^ ((global::System.BitConverter.SingleToInt32Bits(num4) ^ global::System.BitConverter.SingleToInt32Bits(num4 - num)) & ((num4 > num4 - num) ? (-1) : 0))) + (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num4 + num) ^ ((global::System.BitConverter.SingleToInt32Bits(num4 + num) ^ global::System.BitConverter.SingleToInt32Bits(num4)) & ~((num4 + num > num4) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num4) ^ ((global::System.BitConverter.SingleToInt32Bits(num4) ^ global::System.BitConverter.SingleToInt32Bits(num4 - num)) & ((num4 > num4 - num) ? (-1) : 0)))) * 0.5f - (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num4 + num) ^ ((global::System.BitConverter.SingleToInt32Bits(num4 + num) ^ global::System.BitConverter.SingleToInt32Bits(num4)) & ~((num4 + num > num4) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num4) ^ ((global::System.BitConverter.SingleToInt32Bits(num4) ^ global::System.BitConverter.SingleToInt32Bits(num4 - num)) & ((num4 > num4 - num) ? (-1) : 0)))) * 0.5f) ? (-1) : 0)))) * 0.5f,
						z = (((!((((!(num5 + num2 > num5)) ? num5 : (num5 + num2)) - ((!(num5 - num2 < num5)) ? num5 : (num5 - num2))) * 0.5f + (((!(num5 - num2 < num5)) ? num5 : (num5 - num2)) + (((!(num5 + num2 > num5)) ? num5 : (num5 + num2)) - ((!(num5 - num2 < num5)) ? num5 : (num5 - num2))) * 0.5f) > num5)) ? num5 : ((((!(num5 + num2 > num5)) ? num5 : (num5 + num2)) - ((!(num5 - num2 < num5)) ? num5 : (num5 - num2))) * 0.5f + (((!(num5 - num2 < num5)) ? num5 : (num5 - num2)) + (((!(num5 + num2 > num5)) ? num5 : (num5 + num2)) - ((!(num5 - num2 < num5)) ? num5 : (num5 - num2))) * 0.5f))) - ((!(((!(num5 - num2 < num5)) ? num5 : (num5 - num2)) + (((!(num5 + num2 > num5)) ? num5 : (num5 + num2)) - ((!(num5 - num2 < num5)) ? num5 : (num5 - num2))) * 0.5f - (((!(num5 + num2 > num5)) ? num5 : (num5 + num2)) - ((!(num5 - num2 < num5)) ? num5 : (num5 - num2))) * 0.5f < num5)) ? num5 : (((!(num5 - num2 < num5)) ? num5 : (num5 - num2)) + (((!(num5 + num2 > num5)) ? num5 : (num5 + num2)) - ((!(num5 - num2 < num5)) ? num5 : (num5 - num2))) * 0.5f - (((!(num5 + num2 > num5)) ? num5 : (num5 + num2)) - ((!(num5 - num2 < num5)) ? num5 : (num5 - num2))) * 0.5f))) * 0.5f
					}
				};
				float num7 = global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(offset + totalSize) ^ ((global::System.BitConverter.SingleToInt32Bits(offset + totalSize) ^ global::System.BitConverter.SingleToInt32Bits(global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(offset) ^ ((global::System.BitConverter.SingleToInt32Bits(offset) ^ global::System.BitConverter.SingleToInt32Bits(num3 - num6)) & ((offset > num3 - num6) ? (-1) : 0))) + (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num3 + num6) ^ ((global::System.BitConverter.SingleToInt32Bits(num3 + num6) ^ global::System.BitConverter.SingleToInt32Bits(offset)) & ~((num3 + num6 > offset) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(offset) ^ ((global::System.BitConverter.SingleToInt32Bits(offset) ^ global::System.BitConverter.SingleToInt32Bits(num3 - num6)) & ((offset > num3 - num6) ? (-1) : 0)))) * 0.5f - (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num3 + num6) ^ ((global::System.BitConverter.SingleToInt32Bits(num3 + num6) ^ global::System.BitConverter.SingleToInt32Bits(offset)) & ~((num3 + num6 > offset) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(offset) ^ ((global::System.BitConverter.SingleToInt32Bits(offset) ^ global::System.BitConverter.SingleToInt32Bits(num3 - num6)) & ((offset > num3 - num6) ? (-1) : 0)))) * 0.5f)) & ((offset + totalSize > global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(offset) ^ ((global::System.BitConverter.SingleToInt32Bits(offset) ^ global::System.BitConverter.SingleToInt32Bits(num3 - num6)) & ((offset > num3 - num6) ? (-1) : 0))) + (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num3 + num6) ^ ((global::System.BitConverter.SingleToInt32Bits(num3 + num6) ^ global::System.BitConverter.SingleToInt32Bits(offset)) & ~((num3 + num6 > offset) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(offset) ^ ((global::System.BitConverter.SingleToInt32Bits(offset) ^ global::System.BitConverter.SingleToInt32Bits(num3 - num6)) & ((offset > num3 - num6) ? (-1) : 0)))) * 0.5f - (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num3 + num6) ^ ((global::System.BitConverter.SingleToInt32Bits(num3 + num6) ^ global::System.BitConverter.SingleToInt32Bits(offset)) & ~((num3 + num6 > offset) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(offset) ^ ((global::System.BitConverter.SingleToInt32Bits(offset) ^ global::System.BitConverter.SingleToInt32Bits(num3 - num6)) & ((offset > num3 - num6) ? (-1) : 0)))) * 0.5f) ? (-1) : 0))) + (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(offset + totalSize) ^ ((global::System.BitConverter.SingleToInt32Bits(offset + totalSize) ^ global::System.BitConverter.SingleToInt32Bits((global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num3 + num6) ^ ((global::System.BitConverter.SingleToInt32Bits(num3 + num6) ^ global::System.BitConverter.SingleToInt32Bits(offset)) & ~((num3 + num6 > offset) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(offset) ^ ((global::System.BitConverter.SingleToInt32Bits(offset) ^ global::System.BitConverter.SingleToInt32Bits(num3 - num6)) & ((offset > num3 - num6) ? (-1) : 0)))) * 0.5f + (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(offset) ^ ((global::System.BitConverter.SingleToInt32Bits(offset) ^ global::System.BitConverter.SingleToInt32Bits(num3 - num6)) & ((offset > num3 - num6) ? (-1) : 0))) + (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num3 + num6) ^ ((global::System.BitConverter.SingleToInt32Bits(num3 + num6) ^ global::System.BitConverter.SingleToInt32Bits(offset)) & ~((num3 + num6 > offset) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(offset) ^ ((global::System.BitConverter.SingleToInt32Bits(offset) ^ global::System.BitConverter.SingleToInt32Bits(num3 - num6)) & ((offset > num3 - num6) ? (-1) : 0)))) * 0.5f))) & (((global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num3 + num6) ^ ((global::System.BitConverter.SingleToInt32Bits(num3 + num6) ^ global::System.BitConverter.SingleToInt32Bits(offset)) & ~((num3 + num6 > offset) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(offset) ^ ((global::System.BitConverter.SingleToInt32Bits(offset) ^ global::System.BitConverter.SingleToInt32Bits(num3 - num6)) & ((offset > num3 - num6) ? (-1) : 0)))) * 0.5f + (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(offset) ^ ((global::System.BitConverter.SingleToInt32Bits(offset) ^ global::System.BitConverter.SingleToInt32Bits(num3 - num6)) & ((offset > num3 - num6) ? (-1) : 0))) + (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num3 + num6) ^ ((global::System.BitConverter.SingleToInt32Bits(num3 + num6) ^ global::System.BitConverter.SingleToInt32Bits(offset)) & ~((num3 + num6 > offset) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(offset) ^ ((global::System.BitConverter.SingleToInt32Bits(offset) ^ global::System.BitConverter.SingleToInt32Bits(num3 - num6)) & ((offset > num3 - num6) ? (-1) : 0)))) * 0.5f) > offset + totalSize) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(offset + totalSize) ^ ((global::System.BitConverter.SingleToInt32Bits(offset + totalSize) ^ global::System.BitConverter.SingleToInt32Bits(global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(offset) ^ ((global::System.BitConverter.SingleToInt32Bits(offset) ^ global::System.BitConverter.SingleToInt32Bits(num3 - num6)) & ((offset > num3 - num6) ? (-1) : 0))) + (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num3 + num6) ^ ((global::System.BitConverter.SingleToInt32Bits(num3 + num6) ^ global::System.BitConverter.SingleToInt32Bits(offset)) & ~((num3 + num6 > offset) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(offset) ^ ((global::System.BitConverter.SingleToInt32Bits(offset) ^ global::System.BitConverter.SingleToInt32Bits(num3 - num6)) & ((offset > num3 - num6) ? (-1) : 0)))) * 0.5f - (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num3 + num6) ^ ((global::System.BitConverter.SingleToInt32Bits(num3 + num6) ^ global::System.BitConverter.SingleToInt32Bits(offset)) & ~((num3 + num6 > offset) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(offset) ^ ((global::System.BitConverter.SingleToInt32Bits(offset) ^ global::System.BitConverter.SingleToInt32Bits(num3 - num6)) & ((offset > num3 - num6) ? (-1) : 0)))) * 0.5f)) & ((offset + totalSize > global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(offset) ^ ((global::System.BitConverter.SingleToInt32Bits(offset) ^ global::System.BitConverter.SingleToInt32Bits(num3 - num6)) & ((offset > num3 - num6) ? (-1) : 0))) + (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num3 + num6) ^ ((global::System.BitConverter.SingleToInt32Bits(num3 + num6) ^ global::System.BitConverter.SingleToInt32Bits(offset)) & ~((num3 + num6 > offset) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(offset) ^ ((global::System.BitConverter.SingleToInt32Bits(offset) ^ global::System.BitConverter.SingleToInt32Bits(num3 - num6)) & ((offset > num3 - num6) ? (-1) : 0)))) * 0.5f - (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num3 + num6) ^ ((global::System.BitConverter.SingleToInt32Bits(num3 + num6) ^ global::System.BitConverter.SingleToInt32Bits(offset)) & ~((num3 + num6 > offset) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(offset) ^ ((global::System.BitConverter.SingleToInt32Bits(offset) ^ global::System.BitConverter.SingleToInt32Bits(num3 - num6)) & ((offset > num3 - num6) ? (-1) : 0)))) * 0.5f) ? (-1) : 0)))) * 0.5f;
				float num8 = (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(offset + totalSize) ^ ((global::System.BitConverter.SingleToInt32Bits(offset + totalSize) ^ global::System.BitConverter.SingleToInt32Bits((global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num3 + num6) ^ ((global::System.BitConverter.SingleToInt32Bits(num3 + num6) ^ global::System.BitConverter.SingleToInt32Bits(offset)) & ~((num3 + num6 > offset) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(offset) ^ ((global::System.BitConverter.SingleToInt32Bits(offset) ^ global::System.BitConverter.SingleToInt32Bits(num3 - num6)) & ((offset > num3 - num6) ? (-1) : 0)))) * 0.5f + (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(offset) ^ ((global::System.BitConverter.SingleToInt32Bits(offset) ^ global::System.BitConverter.SingleToInt32Bits(num3 - num6)) & ((offset > num3 - num6) ? (-1) : 0))) + (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num3 + num6) ^ ((global::System.BitConverter.SingleToInt32Bits(num3 + num6) ^ global::System.BitConverter.SingleToInt32Bits(offset)) & ~((num3 + num6 > offset) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(offset) ^ ((global::System.BitConverter.SingleToInt32Bits(offset) ^ global::System.BitConverter.SingleToInt32Bits(num3 - num6)) & ((offset > num3 - num6) ? (-1) : 0)))) * 0.5f))) & (((global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num3 + num6) ^ ((global::System.BitConverter.SingleToInt32Bits(num3 + num6) ^ global::System.BitConverter.SingleToInt32Bits(offset)) & ~((num3 + num6 > offset) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(offset) ^ ((global::System.BitConverter.SingleToInt32Bits(offset) ^ global::System.BitConverter.SingleToInt32Bits(num3 - num6)) & ((offset > num3 - num6) ? (-1) : 0)))) * 0.5f + (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(offset) ^ ((global::System.BitConverter.SingleToInt32Bits(offset) ^ global::System.BitConverter.SingleToInt32Bits(num3 - num6)) & ((offset > num3 - num6) ? (-1) : 0))) + (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num3 + num6) ^ ((global::System.BitConverter.SingleToInt32Bits(num3 + num6) ^ global::System.BitConverter.SingleToInt32Bits(offset)) & ~((num3 + num6 > offset) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(offset) ^ ((global::System.BitConverter.SingleToInt32Bits(offset) ^ global::System.BitConverter.SingleToInt32Bits(num3 - num6)) & ((offset > num3 - num6) ? (-1) : 0)))) * 0.5f) > offset + totalSize) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(offset + totalSize) ^ ((global::System.BitConverter.SingleToInt32Bits(offset + totalSize) ^ global::System.BitConverter.SingleToInt32Bits(global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(offset) ^ ((global::System.BitConverter.SingleToInt32Bits(offset) ^ global::System.BitConverter.SingleToInt32Bits(num3 - num6)) & ((offset > num3 - num6) ? (-1) : 0))) + (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num3 + num6) ^ ((global::System.BitConverter.SingleToInt32Bits(num3 + num6) ^ global::System.BitConverter.SingleToInt32Bits(offset)) & ~((num3 + num6 > offset) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(offset) ^ ((global::System.BitConverter.SingleToInt32Bits(offset) ^ global::System.BitConverter.SingleToInt32Bits(num3 - num6)) & ((offset > num3 - num6) ? (-1) : 0)))) * 0.5f - (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num3 + num6) ^ ((global::System.BitConverter.SingleToInt32Bits(num3 + num6) ^ global::System.BitConverter.SingleToInt32Bits(offset)) & ~((num3 + num6 > offset) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(offset) ^ ((global::System.BitConverter.SingleToInt32Bits(offset) ^ global::System.BitConverter.SingleToInt32Bits(num3 - num6)) & ((offset > num3 - num6) ? (-1) : 0)))) * 0.5f)) & ((offset + totalSize > global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(offset) ^ ((global::System.BitConverter.SingleToInt32Bits(offset) ^ global::System.BitConverter.SingleToInt32Bits(num3 - num6)) & ((offset > num3 - num6) ? (-1) : 0))) + (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num3 + num6) ^ ((global::System.BitConverter.SingleToInt32Bits(num3 + num6) ^ global::System.BitConverter.SingleToInt32Bits(offset)) & ~((num3 + num6 > offset) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(offset) ^ ((global::System.BitConverter.SingleToInt32Bits(offset) ^ global::System.BitConverter.SingleToInt32Bits(num3 - num6)) & ((offset > num3 - num6) ? (-1) : 0)))) * 0.5f - (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num3 + num6) ^ ((global::System.BitConverter.SingleToInt32Bits(num3 + num6) ^ global::System.BitConverter.SingleToInt32Bits(offset)) & ~((num3 + num6 > offset) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(offset) ^ ((global::System.BitConverter.SingleToInt32Bits(offset) ^ global::System.BitConverter.SingleToInt32Bits(num3 - num6)) & ((offset > num3 - num6) ? (-1) : 0)))) * 0.5f) ? (-1) : 0)))) * 0.5f;
				float num9 = global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num4) ^ ((global::System.BitConverter.SingleToInt32Bits(num4) ^ global::System.BitConverter.SingleToInt32Bits(global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num4) ^ ((global::System.BitConverter.SingleToInt32Bits(num4) ^ global::System.BitConverter.SingleToInt32Bits(num4 - num)) & ((num4 > num4 - num) ? (-1) : 0))) + (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num4 + num) ^ ((global::System.BitConverter.SingleToInt32Bits(num4 + num) ^ global::System.BitConverter.SingleToInt32Bits(num4)) & ~((num4 + num > num4) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num4) ^ ((global::System.BitConverter.SingleToInt32Bits(num4) ^ global::System.BitConverter.SingleToInt32Bits(num4 - num)) & ((num4 > num4 - num) ? (-1) : 0)))) * 0.5f - (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num4 + num) ^ ((global::System.BitConverter.SingleToInt32Bits(num4 + num) ^ global::System.BitConverter.SingleToInt32Bits(num4)) & ~((num4 + num > num4) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num4) ^ ((global::System.BitConverter.SingleToInt32Bits(num4) ^ global::System.BitConverter.SingleToInt32Bits(num4 - num)) & ((num4 > num4 - num) ? (-1) : 0)))) * 0.5f)) & ((num4 > global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num4) ^ ((global::System.BitConverter.SingleToInt32Bits(num4) ^ global::System.BitConverter.SingleToInt32Bits(num4 - num)) & ((num4 > num4 - num) ? (-1) : 0))) + (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num4 + num) ^ ((global::System.BitConverter.SingleToInt32Bits(num4 + num) ^ global::System.BitConverter.SingleToInt32Bits(num4)) & ~((num4 + num > num4) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num4) ^ ((global::System.BitConverter.SingleToInt32Bits(num4) ^ global::System.BitConverter.SingleToInt32Bits(num4 - num)) & ((num4 > num4 - num) ? (-1) : 0)))) * 0.5f - (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num4 + num) ^ ((global::System.BitConverter.SingleToInt32Bits(num4 + num) ^ global::System.BitConverter.SingleToInt32Bits(num4)) & ~((num4 + num > num4) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num4) ^ ((global::System.BitConverter.SingleToInt32Bits(num4) ^ global::System.BitConverter.SingleToInt32Bits(num4 - num)) & ((num4 > num4 - num) ? (-1) : 0)))) * 0.5f) ? (-1) : 0))) + (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num4) ^ ((global::System.BitConverter.SingleToInt32Bits(num4) ^ global::System.BitConverter.SingleToInt32Bits((global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num4 + num) ^ ((global::System.BitConverter.SingleToInt32Bits(num4 + num) ^ global::System.BitConverter.SingleToInt32Bits(num4)) & ~((num4 + num > num4) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num4) ^ ((global::System.BitConverter.SingleToInt32Bits(num4) ^ global::System.BitConverter.SingleToInt32Bits(num4 - num)) & ((num4 > num4 - num) ? (-1) : 0)))) * 0.5f + (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num4) ^ ((global::System.BitConverter.SingleToInt32Bits(num4) ^ global::System.BitConverter.SingleToInt32Bits(num4 - num)) & ((num4 > num4 - num) ? (-1) : 0))) + (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num4 + num) ^ ((global::System.BitConverter.SingleToInt32Bits(num4 + num) ^ global::System.BitConverter.SingleToInt32Bits(num4)) & ~((num4 + num > num4) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num4) ^ ((global::System.BitConverter.SingleToInt32Bits(num4) ^ global::System.BitConverter.SingleToInt32Bits(num4 - num)) & ((num4 > num4 - num) ? (-1) : 0)))) * 0.5f))) & (((global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num4 + num) ^ ((global::System.BitConverter.SingleToInt32Bits(num4 + num) ^ global::System.BitConverter.SingleToInt32Bits(num4)) & ~((num4 + num > num4) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num4) ^ ((global::System.BitConverter.SingleToInt32Bits(num4) ^ global::System.BitConverter.SingleToInt32Bits(num4 - num)) & ((num4 > num4 - num) ? (-1) : 0)))) * 0.5f + (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num4) ^ ((global::System.BitConverter.SingleToInt32Bits(num4) ^ global::System.BitConverter.SingleToInt32Bits(num4 - num)) & ((num4 > num4 - num) ? (-1) : 0))) + (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num4 + num) ^ ((global::System.BitConverter.SingleToInt32Bits(num4 + num) ^ global::System.BitConverter.SingleToInt32Bits(num4)) & ~((num4 + num > num4) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num4) ^ ((global::System.BitConverter.SingleToInt32Bits(num4) ^ global::System.BitConverter.SingleToInt32Bits(num4 - num)) & ((num4 > num4 - num) ? (-1) : 0)))) * 0.5f) > num4) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num4) ^ ((global::System.BitConverter.SingleToInt32Bits(num4) ^ global::System.BitConverter.SingleToInt32Bits(global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num4) ^ ((global::System.BitConverter.SingleToInt32Bits(num4) ^ global::System.BitConverter.SingleToInt32Bits(num4 - num)) & ((num4 > num4 - num) ? (-1) : 0))) + (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num4 + num) ^ ((global::System.BitConverter.SingleToInt32Bits(num4 + num) ^ global::System.BitConverter.SingleToInt32Bits(num4)) & ~((num4 + num > num4) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num4) ^ ((global::System.BitConverter.SingleToInt32Bits(num4) ^ global::System.BitConverter.SingleToInt32Bits(num4 - num)) & ((num4 > num4 - num) ? (-1) : 0)))) * 0.5f - (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num4 + num) ^ ((global::System.BitConverter.SingleToInt32Bits(num4 + num) ^ global::System.BitConverter.SingleToInt32Bits(num4)) & ~((num4 + num > num4) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num4) ^ ((global::System.BitConverter.SingleToInt32Bits(num4) ^ global::System.BitConverter.SingleToInt32Bits(num4 - num)) & ((num4 > num4 - num) ? (-1) : 0)))) * 0.5f)) & ((num4 > global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num4) ^ ((global::System.BitConverter.SingleToInt32Bits(num4) ^ global::System.BitConverter.SingleToInt32Bits(num4 - num)) & ((num4 > num4 - num) ? (-1) : 0))) + (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num4 + num) ^ ((global::System.BitConverter.SingleToInt32Bits(num4 + num) ^ global::System.BitConverter.SingleToInt32Bits(num4)) & ~((num4 + num > num4) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num4) ^ ((global::System.BitConverter.SingleToInt32Bits(num4) ^ global::System.BitConverter.SingleToInt32Bits(num4 - num)) & ((num4 > num4 - num) ? (-1) : 0)))) * 0.5f - (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num4 + num) ^ ((global::System.BitConverter.SingleToInt32Bits(num4 + num) ^ global::System.BitConverter.SingleToInt32Bits(num4)) & ~((num4 + num > num4) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num4) ^ ((global::System.BitConverter.SingleToInt32Bits(num4) ^ global::System.BitConverter.SingleToInt32Bits(num4 - num)) & ((num4 > num4 - num) ? (-1) : 0)))) * 0.5f) ? (-1) : 0)))) * 0.5f;
				float num10 = (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num4) ^ ((global::System.BitConverter.SingleToInt32Bits(num4) ^ global::System.BitConverter.SingleToInt32Bits((global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num4 + num) ^ ((global::System.BitConverter.SingleToInt32Bits(num4 + num) ^ global::System.BitConverter.SingleToInt32Bits(num4)) & ~((num4 + num > num4) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num4) ^ ((global::System.BitConverter.SingleToInt32Bits(num4) ^ global::System.BitConverter.SingleToInt32Bits(num4 - num)) & ((num4 > num4 - num) ? (-1) : 0)))) * 0.5f + (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num4) ^ ((global::System.BitConverter.SingleToInt32Bits(num4) ^ global::System.BitConverter.SingleToInt32Bits(num4 - num)) & ((num4 > num4 - num) ? (-1) : 0))) + (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num4 + num) ^ ((global::System.BitConverter.SingleToInt32Bits(num4 + num) ^ global::System.BitConverter.SingleToInt32Bits(num4)) & ~((num4 + num > num4) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num4) ^ ((global::System.BitConverter.SingleToInt32Bits(num4) ^ global::System.BitConverter.SingleToInt32Bits(num4 - num)) & ((num4 > num4 - num) ? (-1) : 0)))) * 0.5f))) & (((global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num4 + num) ^ ((global::System.BitConverter.SingleToInt32Bits(num4 + num) ^ global::System.BitConverter.SingleToInt32Bits(num4)) & ~((num4 + num > num4) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num4) ^ ((global::System.BitConverter.SingleToInt32Bits(num4) ^ global::System.BitConverter.SingleToInt32Bits(num4 - num)) & ((num4 > num4 - num) ? (-1) : 0)))) * 0.5f + (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num4) ^ ((global::System.BitConverter.SingleToInt32Bits(num4) ^ global::System.BitConverter.SingleToInt32Bits(num4 - num)) & ((num4 > num4 - num) ? (-1) : 0))) + (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num4 + num) ^ ((global::System.BitConverter.SingleToInt32Bits(num4 + num) ^ global::System.BitConverter.SingleToInt32Bits(num4)) & ~((num4 + num > num4) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num4) ^ ((global::System.BitConverter.SingleToInt32Bits(num4) ^ global::System.BitConverter.SingleToInt32Bits(num4 - num)) & ((num4 > num4 - num) ? (-1) : 0)))) * 0.5f) > num4) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num4) ^ ((global::System.BitConverter.SingleToInt32Bits(num4) ^ global::System.BitConverter.SingleToInt32Bits(global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num4) ^ ((global::System.BitConverter.SingleToInt32Bits(num4) ^ global::System.BitConverter.SingleToInt32Bits(num4 - num)) & ((num4 > num4 - num) ? (-1) : 0))) + (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num4 + num) ^ ((global::System.BitConverter.SingleToInt32Bits(num4 + num) ^ global::System.BitConverter.SingleToInt32Bits(num4)) & ~((num4 + num > num4) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num4) ^ ((global::System.BitConverter.SingleToInt32Bits(num4) ^ global::System.BitConverter.SingleToInt32Bits(num4 - num)) & ((num4 > num4 - num) ? (-1) : 0)))) * 0.5f - (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num4 + num) ^ ((global::System.BitConverter.SingleToInt32Bits(num4 + num) ^ global::System.BitConverter.SingleToInt32Bits(num4)) & ~((num4 + num > num4) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num4) ^ ((global::System.BitConverter.SingleToInt32Bits(num4) ^ global::System.BitConverter.SingleToInt32Bits(num4 - num)) & ((num4 > num4 - num) ? (-1) : 0)))) * 0.5f)) & ((num4 > global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num4) ^ ((global::System.BitConverter.SingleToInt32Bits(num4) ^ global::System.BitConverter.SingleToInt32Bits(num4 - num)) & ((num4 > num4 - num) ? (-1) : 0))) + (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num4 + num) ^ ((global::System.BitConverter.SingleToInt32Bits(num4 + num) ^ global::System.BitConverter.SingleToInt32Bits(num4)) & ~((num4 + num > num4) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num4) ^ ((global::System.BitConverter.SingleToInt32Bits(num4) ^ global::System.BitConverter.SingleToInt32Bits(num4 - num)) & ((num4 > num4 - num) ? (-1) : 0)))) * 0.5f - (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num4 + num) ^ ((global::System.BitConverter.SingleToInt32Bits(num4 + num) ^ global::System.BitConverter.SingleToInt32Bits(num4)) & ~((num4 + num > num4) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num4) ^ ((global::System.BitConverter.SingleToInt32Bits(num4) ^ global::System.BitConverter.SingleToInt32Bits(num4 - num)) & ((num4 > num4 - num) ? (-1) : 0)))) * 0.5f) ? (-1) : 0)))) * 0.5f;
				float num11 = ((!(((!(num5 - num2 < num5)) ? num5 : (num5 - num2)) + (((!(num5 + num2 > num5)) ? num5 : (num5 + num2)) - ((!(num5 - num2 < num5)) ? num5 : (num5 - num2))) * 0.5f - (((!(num5 + num2 > num5)) ? num5 : (num5 + num2)) - ((!(num5 - num2 < num5)) ? num5 : (num5 - num2))) * 0.5f < num5)) ? num5 : (((!(num5 - num2 < num5)) ? num5 : (num5 - num2)) + (((!(num5 + num2 > num5)) ? num5 : (num5 + num2)) - ((!(num5 - num2 < num5)) ? num5 : (num5 - num2))) * 0.5f - (((!(num5 + num2 > num5)) ? num5 : (num5 + num2)) - ((!(num5 - num2 < num5)) ? num5 : (num5 - num2))) * 0.5f)) + (((!((((!(num5 + num2 > num5)) ? num5 : (num5 + num2)) - ((!(num5 - num2 < num5)) ? num5 : (num5 - num2))) * 0.5f + (((!(num5 - num2 < num5)) ? num5 : (num5 - num2)) + (((!(num5 + num2 > num5)) ? num5 : (num5 + num2)) - ((!(num5 - num2 < num5)) ? num5 : (num5 - num2))) * 0.5f) > num5)) ? num5 : ((((!(num5 + num2 > num5)) ? num5 : (num5 + num2)) - ((!(num5 - num2 < num5)) ? num5 : (num5 - num2))) * 0.5f + (((!(num5 - num2 < num5)) ? num5 : (num5 - num2)) + (((!(num5 + num2 > num5)) ? num5 : (num5 + num2)) - ((!(num5 - num2 < num5)) ? num5 : (num5 - num2))) * 0.5f))) - ((!(((!(num5 - num2 < num5)) ? num5 : (num5 - num2)) + (((!(num5 + num2 > num5)) ? num5 : (num5 + num2)) - ((!(num5 - num2 < num5)) ? num5 : (num5 - num2))) * 0.5f - (((!(num5 + num2 > num5)) ? num5 : (num5 + num2)) - ((!(num5 - num2 < num5)) ? num5 : (num5 - num2))) * 0.5f < num5)) ? num5 : (((!(num5 - num2 < num5)) ? num5 : (num5 - num2)) + (((!(num5 + num2 > num5)) ? num5 : (num5 + num2)) - ((!(num5 - num2 < num5)) ? num5 : (num5 - num2))) * 0.5f - (((!(num5 + num2 > num5)) ? num5 : (num5 + num2)) - ((!(num5 - num2 < num5)) ? num5 : (num5 - num2))) * 0.5f))) * 0.5f;
				float num12 = (((!((((!(num5 + num2 > num5)) ? num5 : (num5 + num2)) - ((!(num5 - num2 < num5)) ? num5 : (num5 - num2))) * 0.5f + (((!(num5 - num2 < num5)) ? num5 : (num5 - num2)) + (((!(num5 + num2 > num5)) ? num5 : (num5 + num2)) - ((!(num5 - num2 < num5)) ? num5 : (num5 - num2))) * 0.5f) > num5)) ? num5 : ((((!(num5 + num2 > num5)) ? num5 : (num5 + num2)) - ((!(num5 - num2 < num5)) ? num5 : (num5 - num2))) * 0.5f + (((!(num5 - num2 < num5)) ? num5 : (num5 - num2)) + (((!(num5 + num2 > num5)) ? num5 : (num5 + num2)) - ((!(num5 - num2 < num5)) ? num5 : (num5 - num2))) * 0.5f))) - ((!(((!(num5 - num2 < num5)) ? num5 : (num5 - num2)) + (((!(num5 + num2 > num5)) ? num5 : (num5 + num2)) - ((!(num5 - num2 < num5)) ? num5 : (num5 - num2))) * 0.5f - (((!(num5 + num2 > num5)) ? num5 : (num5 + num2)) - ((!(num5 - num2 < num5)) ? num5 : (num5 - num2))) * 0.5f < num5)) ? num5 : (((!(num5 - num2 < num5)) ? num5 : (num5 - num2)) + (((!(num5 + num2 > num5)) ? num5 : (num5 + num2)) - ((!(num5 - num2 < num5)) ? num5 : (num5 - num2))) * 0.5f - (((!(num5 + num2 > num5)) ? num5 : (num5 + num2)) - ((!(num5 - num2 < num5)) ? num5 : (num5 - num2))) * 0.5f))) * 0.5f;
				contentBounds = bounds;
				num2 = num12;
				num5 = num11;
				num = num10;
				num4 = num9;
				num6 = num8;
				num3 = num7;
			}
			bool flag2;
			if (m_Vertical)
			{
				GetVerticalOffsetAndSize(out var totalSize2, out var offset2);
				bool flag = m_Vertical;
				global::UnityEngine.Bounds bounds2 = new global::UnityEngine.Bounds
				{
					center = new global::UnityEngine.Vector3
					{
						x = global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num3) ^ ((global::System.BitConverter.SingleToInt32Bits(num3) ^ global::System.BitConverter.SingleToInt32Bits(global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num3) ^ ((global::System.BitConverter.SingleToInt32Bits(num3) ^ global::System.BitConverter.SingleToInt32Bits(num3 - num6)) & ((num3 > num3 - num6) ? (-1) : 0))) + (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num3 + num6) ^ ((global::System.BitConverter.SingleToInt32Bits(num3 + num6) ^ global::System.BitConverter.SingleToInt32Bits(num3)) & ~((num3 + num6 > num3) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num3) ^ ((global::System.BitConverter.SingleToInt32Bits(num3) ^ global::System.BitConverter.SingleToInt32Bits(num3 - num6)) & ((num3 > num3 - num6) ? (-1) : 0)))) * 0.5f - (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num3 + num6) ^ ((global::System.BitConverter.SingleToInt32Bits(num3 + num6) ^ global::System.BitConverter.SingleToInt32Bits(num3)) & ~((num3 + num6 > num3) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num3) ^ ((global::System.BitConverter.SingleToInt32Bits(num3) ^ global::System.BitConverter.SingleToInt32Bits(num3 - num6)) & ((num3 > num3 - num6) ? (-1) : 0)))) * 0.5f)) & ((num3 > global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num3) ^ ((global::System.BitConverter.SingleToInt32Bits(num3) ^ global::System.BitConverter.SingleToInt32Bits(num3 - num6)) & ((num3 > num3 - num6) ? (-1) : 0))) + (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num3 + num6) ^ ((global::System.BitConverter.SingleToInt32Bits(num3 + num6) ^ global::System.BitConverter.SingleToInt32Bits(num3)) & ~((num3 + num6 > num3) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num3) ^ ((global::System.BitConverter.SingleToInt32Bits(num3) ^ global::System.BitConverter.SingleToInt32Bits(num3 - num6)) & ((num3 > num3 - num6) ? (-1) : 0)))) * 0.5f - (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num3 + num6) ^ ((global::System.BitConverter.SingleToInt32Bits(num3 + num6) ^ global::System.BitConverter.SingleToInt32Bits(num3)) & ~((num3 + num6 > num3) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num3) ^ ((global::System.BitConverter.SingleToInt32Bits(num3) ^ global::System.BitConverter.SingleToInt32Bits(num3 - num6)) & ((num3 > num3 - num6) ? (-1) : 0)))) * 0.5f) ? (-1) : 0))) + (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num3) ^ ((global::System.BitConverter.SingleToInt32Bits(num3) ^ global::System.BitConverter.SingleToInt32Bits((global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num3 + num6) ^ ((global::System.BitConverter.SingleToInt32Bits(num3 + num6) ^ global::System.BitConverter.SingleToInt32Bits(num3)) & ~((num3 + num6 > num3) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num3) ^ ((global::System.BitConverter.SingleToInt32Bits(num3) ^ global::System.BitConverter.SingleToInt32Bits(num3 - num6)) & ((num3 > num3 - num6) ? (-1) : 0)))) * 0.5f + (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num3) ^ ((global::System.BitConverter.SingleToInt32Bits(num3) ^ global::System.BitConverter.SingleToInt32Bits(num3 - num6)) & ((num3 > num3 - num6) ? (-1) : 0))) + (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num3 + num6) ^ ((global::System.BitConverter.SingleToInt32Bits(num3 + num6) ^ global::System.BitConverter.SingleToInt32Bits(num3)) & ~((num3 + num6 > num3) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num3) ^ ((global::System.BitConverter.SingleToInt32Bits(num3) ^ global::System.BitConverter.SingleToInt32Bits(num3 - num6)) & ((num3 > num3 - num6) ? (-1) : 0)))) * 0.5f))) & (((global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num3 + num6) ^ ((global::System.BitConverter.SingleToInt32Bits(num3 + num6) ^ global::System.BitConverter.SingleToInt32Bits(num3)) & ~((num3 + num6 > num3) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num3) ^ ((global::System.BitConverter.SingleToInt32Bits(num3) ^ global::System.BitConverter.SingleToInt32Bits(num3 - num6)) & ((num3 > num3 - num6) ? (-1) : 0)))) * 0.5f + (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num3) ^ ((global::System.BitConverter.SingleToInt32Bits(num3) ^ global::System.BitConverter.SingleToInt32Bits(num3 - num6)) & ((num3 > num3 - num6) ? (-1) : 0))) + (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num3 + num6) ^ ((global::System.BitConverter.SingleToInt32Bits(num3 + num6) ^ global::System.BitConverter.SingleToInt32Bits(num3)) & ~((num3 + num6 > num3) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num3) ^ ((global::System.BitConverter.SingleToInt32Bits(num3) ^ global::System.BitConverter.SingleToInt32Bits(num3 - num6)) & ((num3 > num3 - num6) ? (-1) : 0)))) * 0.5f) > num3) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num3) ^ ((global::System.BitConverter.SingleToInt32Bits(num3) ^ global::System.BitConverter.SingleToInt32Bits(global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num3) ^ ((global::System.BitConverter.SingleToInt32Bits(num3) ^ global::System.BitConverter.SingleToInt32Bits(num3 - num6)) & ((num3 > num3 - num6) ? (-1) : 0))) + (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num3 + num6) ^ ((global::System.BitConverter.SingleToInt32Bits(num3 + num6) ^ global::System.BitConverter.SingleToInt32Bits(num3)) & ~((num3 + num6 > num3) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num3) ^ ((global::System.BitConverter.SingleToInt32Bits(num3) ^ global::System.BitConverter.SingleToInt32Bits(num3 - num6)) & ((num3 > num3 - num6) ? (-1) : 0)))) * 0.5f - (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num3 + num6) ^ ((global::System.BitConverter.SingleToInt32Bits(num3 + num6) ^ global::System.BitConverter.SingleToInt32Bits(num3)) & ~((num3 + num6 > num3) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num3) ^ ((global::System.BitConverter.SingleToInt32Bits(num3) ^ global::System.BitConverter.SingleToInt32Bits(num3 - num6)) & ((num3 > num3 - num6) ? (-1) : 0)))) * 0.5f)) & ((num3 > global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num3) ^ ((global::System.BitConverter.SingleToInt32Bits(num3) ^ global::System.BitConverter.SingleToInt32Bits(num3 - num6)) & ((num3 > num3 - num6) ? (-1) : 0))) + (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num3 + num6) ^ ((global::System.BitConverter.SingleToInt32Bits(num3 + num6) ^ global::System.BitConverter.SingleToInt32Bits(num3)) & ~((num3 + num6 > num3) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num3) ^ ((global::System.BitConverter.SingleToInt32Bits(num3) ^ global::System.BitConverter.SingleToInt32Bits(num3 - num6)) & ((num3 > num3 - num6) ? (-1) : 0)))) * 0.5f - (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num3 + num6) ^ ((global::System.BitConverter.SingleToInt32Bits(num3 + num6) ^ global::System.BitConverter.SingleToInt32Bits(num3)) & ~((num3 + num6 > num3) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num3) ^ ((global::System.BitConverter.SingleToInt32Bits(num3) ^ global::System.BitConverter.SingleToInt32Bits(num3 - num6)) & ((num3 > num3 - num6) ? (-1) : 0)))) * 0.5f) ? (-1) : 0)))) * 0.5f,
						y = global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(offset2 - totalSize2) ^ ((global::System.BitConverter.SingleToInt32Bits(offset2 - totalSize2) ^ global::System.BitConverter.SingleToInt32Bits(global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(offset2) ^ ((global::System.BitConverter.SingleToInt32Bits(offset2) ^ global::System.BitConverter.SingleToInt32Bits(num4 - num)) & ((offset2 > num4 - num) ? (-1) : 0))) + (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num4 + num) ^ ((global::System.BitConverter.SingleToInt32Bits(num4 + num) ^ global::System.BitConverter.SingleToInt32Bits(offset2)) & ~((num4 + num > offset2) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(offset2) ^ ((global::System.BitConverter.SingleToInt32Bits(offset2) ^ global::System.BitConverter.SingleToInt32Bits(num4 - num)) & ((offset2 > num4 - num) ? (-1) : 0)))) * 0.5f - (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num4 + num) ^ ((global::System.BitConverter.SingleToInt32Bits(num4 + num) ^ global::System.BitConverter.SingleToInt32Bits(offset2)) & ~((num4 + num > offset2) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(offset2) ^ ((global::System.BitConverter.SingleToInt32Bits(offset2) ^ global::System.BitConverter.SingleToInt32Bits(num4 - num)) & ((offset2 > num4 - num) ? (-1) : 0)))) * 0.5f)) & ((offset2 - totalSize2 > global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(offset2) ^ ((global::System.BitConverter.SingleToInt32Bits(offset2) ^ global::System.BitConverter.SingleToInt32Bits(num4 - num)) & ((offset2 > num4 - num) ? (-1) : 0))) + (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num4 + num) ^ ((global::System.BitConverter.SingleToInt32Bits(num4 + num) ^ global::System.BitConverter.SingleToInt32Bits(offset2)) & ~((num4 + num > offset2) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(offset2) ^ ((global::System.BitConverter.SingleToInt32Bits(offset2) ^ global::System.BitConverter.SingleToInt32Bits(num4 - num)) & ((offset2 > num4 - num) ? (-1) : 0)))) * 0.5f - (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num4 + num) ^ ((global::System.BitConverter.SingleToInt32Bits(num4 + num) ^ global::System.BitConverter.SingleToInt32Bits(offset2)) & ~((num4 + num > offset2) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(offset2) ^ ((global::System.BitConverter.SingleToInt32Bits(offset2) ^ global::System.BitConverter.SingleToInt32Bits(num4 - num)) & ((offset2 > num4 - num) ? (-1) : 0)))) * 0.5f) ? (-1) : 0))) + (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(offset2 - totalSize2) ^ ((global::System.BitConverter.SingleToInt32Bits(offset2 - totalSize2) ^ global::System.BitConverter.SingleToInt32Bits((global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num4 + num) ^ ((global::System.BitConverter.SingleToInt32Bits(num4 + num) ^ global::System.BitConverter.SingleToInt32Bits(offset2)) & ~((num4 + num > offset2) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(offset2) ^ ((global::System.BitConverter.SingleToInt32Bits(offset2) ^ global::System.BitConverter.SingleToInt32Bits(num4 - num)) & ((offset2 > num4 - num) ? (-1) : 0)))) * 0.5f + (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(offset2) ^ ((global::System.BitConverter.SingleToInt32Bits(offset2) ^ global::System.BitConverter.SingleToInt32Bits(num4 - num)) & ((offset2 > num4 - num) ? (-1) : 0))) + (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num4 + num) ^ ((global::System.BitConverter.SingleToInt32Bits(num4 + num) ^ global::System.BitConverter.SingleToInt32Bits(offset2)) & ~((num4 + num > offset2) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(offset2) ^ ((global::System.BitConverter.SingleToInt32Bits(offset2) ^ global::System.BitConverter.SingleToInt32Bits(num4 - num)) & ((offset2 > num4 - num) ? (-1) : 0)))) * 0.5f))) & (((global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num4 + num) ^ ((global::System.BitConverter.SingleToInt32Bits(num4 + num) ^ global::System.BitConverter.SingleToInt32Bits(offset2)) & ~((num4 + num > offset2) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(offset2) ^ ((global::System.BitConverter.SingleToInt32Bits(offset2) ^ global::System.BitConverter.SingleToInt32Bits(num4 - num)) & ((offset2 > num4 - num) ? (-1) : 0)))) * 0.5f + (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(offset2) ^ ((global::System.BitConverter.SingleToInt32Bits(offset2) ^ global::System.BitConverter.SingleToInt32Bits(num4 - num)) & ((offset2 > num4 - num) ? (-1) : 0))) + (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num4 + num) ^ ((global::System.BitConverter.SingleToInt32Bits(num4 + num) ^ global::System.BitConverter.SingleToInt32Bits(offset2)) & ~((num4 + num > offset2) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(offset2) ^ ((global::System.BitConverter.SingleToInt32Bits(offset2) ^ global::System.BitConverter.SingleToInt32Bits(num4 - num)) & ((offset2 > num4 - num) ? (-1) : 0)))) * 0.5f) > offset2 - totalSize2) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(offset2 - totalSize2) ^ ((global::System.BitConverter.SingleToInt32Bits(offset2 - totalSize2) ^ global::System.BitConverter.SingleToInt32Bits(global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(offset2) ^ ((global::System.BitConverter.SingleToInt32Bits(offset2) ^ global::System.BitConverter.SingleToInt32Bits(num4 - num)) & ((offset2 > num4 - num) ? (-1) : 0))) + (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num4 + num) ^ ((global::System.BitConverter.SingleToInt32Bits(num4 + num) ^ global::System.BitConverter.SingleToInt32Bits(offset2)) & ~((num4 + num > offset2) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(offset2) ^ ((global::System.BitConverter.SingleToInt32Bits(offset2) ^ global::System.BitConverter.SingleToInt32Bits(num4 - num)) & ((offset2 > num4 - num) ? (-1) : 0)))) * 0.5f - (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num4 + num) ^ ((global::System.BitConverter.SingleToInt32Bits(num4 + num) ^ global::System.BitConverter.SingleToInt32Bits(offset2)) & ~((num4 + num > offset2) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(offset2) ^ ((global::System.BitConverter.SingleToInt32Bits(offset2) ^ global::System.BitConverter.SingleToInt32Bits(num4 - num)) & ((offset2 > num4 - num) ? (-1) : 0)))) * 0.5f)) & ((offset2 - totalSize2 > global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(offset2) ^ ((global::System.BitConverter.SingleToInt32Bits(offset2) ^ global::System.BitConverter.SingleToInt32Bits(num4 - num)) & ((offset2 > num4 - num) ? (-1) : 0))) + (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num4 + num) ^ ((global::System.BitConverter.SingleToInt32Bits(num4 + num) ^ global::System.BitConverter.SingleToInt32Bits(offset2)) & ~((num4 + num > offset2) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(offset2) ^ ((global::System.BitConverter.SingleToInt32Bits(offset2) ^ global::System.BitConverter.SingleToInt32Bits(num4 - num)) & ((offset2 > num4 - num) ? (-1) : 0)))) * 0.5f - (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num4 + num) ^ ((global::System.BitConverter.SingleToInt32Bits(num4 + num) ^ global::System.BitConverter.SingleToInt32Bits(offset2)) & ~((num4 + num > offset2) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(offset2) ^ ((global::System.BitConverter.SingleToInt32Bits(offset2) ^ global::System.BitConverter.SingleToInt32Bits(num4 - num)) & ((offset2 > num4 - num) ? (-1) : 0)))) * 0.5f) ? (-1) : 0)))) * 0.5f,
						z = ((!(((!(num5 - num2 < num5)) ? num5 : (num5 - num2)) + (((!(num5 + num2 > num5)) ? num5 : (num5 + num2)) - ((!(num5 - num2 < num5)) ? num5 : (num5 - num2))) * 0.5f - (((!(num5 + num2 > num5)) ? num5 : (num5 + num2)) - ((!(num5 - num2 < num5)) ? num5 : (num5 - num2))) * 0.5f < num5)) ? num5 : (((!(num5 - num2 < num5)) ? num5 : (num5 - num2)) + (((!(num5 + num2 > num5)) ? num5 : (num5 + num2)) - ((!(num5 - num2 < num5)) ? num5 : (num5 - num2))) * 0.5f - (((!(num5 + num2 > num5)) ? num5 : (num5 + num2)) - ((!(num5 - num2 < num5)) ? num5 : (num5 - num2))) * 0.5f)) + (((!((((!(num5 + num2 > num5)) ? num5 : (num5 + num2)) - ((!(num5 - num2 < num5)) ? num5 : (num5 - num2))) * 0.5f + (((!(num5 - num2 < num5)) ? num5 : (num5 - num2)) + (((!(num5 + num2 > num5)) ? num5 : (num5 + num2)) - ((!(num5 - num2 < num5)) ? num5 : (num5 - num2))) * 0.5f) > num5)) ? num5 : ((((!(num5 + num2 > num5)) ? num5 : (num5 + num2)) - ((!(num5 - num2 < num5)) ? num5 : (num5 - num2))) * 0.5f + (((!(num5 - num2 < num5)) ? num5 : (num5 - num2)) + (((!(num5 + num2 > num5)) ? num5 : (num5 + num2)) - ((!(num5 - num2 < num5)) ? num5 : (num5 - num2))) * 0.5f))) - ((!(((!(num5 - num2 < num5)) ? num5 : (num5 - num2)) + (((!(num5 + num2 > num5)) ? num5 : (num5 + num2)) - ((!(num5 - num2 < num5)) ? num5 : (num5 - num2))) * 0.5f - (((!(num5 + num2 > num5)) ? num5 : (num5 + num2)) - ((!(num5 - num2 < num5)) ? num5 : (num5 - num2))) * 0.5f < num5)) ? num5 : (((!(num5 - num2 < num5)) ? num5 : (num5 - num2)) + (((!(num5 + num2 > num5)) ? num5 : (num5 + num2)) - ((!(num5 - num2 < num5)) ? num5 : (num5 - num2))) * 0.5f - (((!(num5 + num2 > num5)) ? num5 : (num5 + num2)) - ((!(num5 - num2 < num5)) ? num5 : (num5 - num2))) * 0.5f))) * 0.5f
					},
					extents = new global::UnityEngine.Vector3
					{
						x = (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num3) ^ ((global::System.BitConverter.SingleToInt32Bits(num3) ^ global::System.BitConverter.SingleToInt32Bits((global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num3 + num6) ^ ((global::System.BitConverter.SingleToInt32Bits(num3 + num6) ^ global::System.BitConverter.SingleToInt32Bits(num3)) & ~((num3 + num6 > num3) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num3) ^ ((global::System.BitConverter.SingleToInt32Bits(num3) ^ global::System.BitConverter.SingleToInt32Bits(num3 - num6)) & ((num3 > num3 - num6) ? (-1) : 0)))) * 0.5f + (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num3) ^ ((global::System.BitConverter.SingleToInt32Bits(num3) ^ global::System.BitConverter.SingleToInt32Bits(num3 - num6)) & ((num3 > num3 - num6) ? (-1) : 0))) + (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num3 + num6) ^ ((global::System.BitConverter.SingleToInt32Bits(num3 + num6) ^ global::System.BitConverter.SingleToInt32Bits(num3)) & ~((num3 + num6 > num3) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num3) ^ ((global::System.BitConverter.SingleToInt32Bits(num3) ^ global::System.BitConverter.SingleToInt32Bits(num3 - num6)) & ((num3 > num3 - num6) ? (-1) : 0)))) * 0.5f))) & (((global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num3 + num6) ^ ((global::System.BitConverter.SingleToInt32Bits(num3 + num6) ^ global::System.BitConverter.SingleToInt32Bits(num3)) & ~((num3 + num6 > num3) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num3) ^ ((global::System.BitConverter.SingleToInt32Bits(num3) ^ global::System.BitConverter.SingleToInt32Bits(num3 - num6)) & ((num3 > num3 - num6) ? (-1) : 0)))) * 0.5f + (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num3) ^ ((global::System.BitConverter.SingleToInt32Bits(num3) ^ global::System.BitConverter.SingleToInt32Bits(num3 - num6)) & ((num3 > num3 - num6) ? (-1) : 0))) + (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num3 + num6) ^ ((global::System.BitConverter.SingleToInt32Bits(num3 + num6) ^ global::System.BitConverter.SingleToInt32Bits(num3)) & ~((num3 + num6 > num3) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num3) ^ ((global::System.BitConverter.SingleToInt32Bits(num3) ^ global::System.BitConverter.SingleToInt32Bits(num3 - num6)) & ((num3 > num3 - num6) ? (-1) : 0)))) * 0.5f) > num3) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num3) ^ ((global::System.BitConverter.SingleToInt32Bits(num3) ^ global::System.BitConverter.SingleToInt32Bits(global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num3) ^ ((global::System.BitConverter.SingleToInt32Bits(num3) ^ global::System.BitConverter.SingleToInt32Bits(num3 - num6)) & ((num3 > num3 - num6) ? (-1) : 0))) + (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num3 + num6) ^ ((global::System.BitConverter.SingleToInt32Bits(num3 + num6) ^ global::System.BitConverter.SingleToInt32Bits(num3)) & ~((num3 + num6 > num3) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num3) ^ ((global::System.BitConverter.SingleToInt32Bits(num3) ^ global::System.BitConverter.SingleToInt32Bits(num3 - num6)) & ((num3 > num3 - num6) ? (-1) : 0)))) * 0.5f - (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num3 + num6) ^ ((global::System.BitConverter.SingleToInt32Bits(num3 + num6) ^ global::System.BitConverter.SingleToInt32Bits(num3)) & ~((num3 + num6 > num3) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num3) ^ ((global::System.BitConverter.SingleToInt32Bits(num3) ^ global::System.BitConverter.SingleToInt32Bits(num3 - num6)) & ((num3 > num3 - num6) ? (-1) : 0)))) * 0.5f)) & ((num3 > global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num3) ^ ((global::System.BitConverter.SingleToInt32Bits(num3) ^ global::System.BitConverter.SingleToInt32Bits(num3 - num6)) & ((num3 > num3 - num6) ? (-1) : 0))) + (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num3 + num6) ^ ((global::System.BitConverter.SingleToInt32Bits(num3 + num6) ^ global::System.BitConverter.SingleToInt32Bits(num3)) & ~((num3 + num6 > num3) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num3) ^ ((global::System.BitConverter.SingleToInt32Bits(num3) ^ global::System.BitConverter.SingleToInt32Bits(num3 - num6)) & ((num3 > num3 - num6) ? (-1) : 0)))) * 0.5f - (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num3 + num6) ^ ((global::System.BitConverter.SingleToInt32Bits(num3 + num6) ^ global::System.BitConverter.SingleToInt32Bits(num3)) & ~((num3 + num6 > num3) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num3) ^ ((global::System.BitConverter.SingleToInt32Bits(num3) ^ global::System.BitConverter.SingleToInt32Bits(num3 - num6)) & ((num3 > num3 - num6) ? (-1) : 0)))) * 0.5f) ? (-1) : 0)))) * 0.5f,
						y = (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(offset2 - totalSize2) ^ ((global::System.BitConverter.SingleToInt32Bits(offset2 - totalSize2) ^ global::System.BitConverter.SingleToInt32Bits((global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num4 + num) ^ ((global::System.BitConverter.SingleToInt32Bits(num4 + num) ^ global::System.BitConverter.SingleToInt32Bits(offset2)) & ~((num4 + num > offset2) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(offset2) ^ ((global::System.BitConverter.SingleToInt32Bits(offset2) ^ global::System.BitConverter.SingleToInt32Bits(num4 - num)) & ((offset2 > num4 - num) ? (-1) : 0)))) * 0.5f + (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(offset2) ^ ((global::System.BitConverter.SingleToInt32Bits(offset2) ^ global::System.BitConverter.SingleToInt32Bits(num4 - num)) & ((offset2 > num4 - num) ? (-1) : 0))) + (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num4 + num) ^ ((global::System.BitConverter.SingleToInt32Bits(num4 + num) ^ global::System.BitConverter.SingleToInt32Bits(offset2)) & ~((num4 + num > offset2) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(offset2) ^ ((global::System.BitConverter.SingleToInt32Bits(offset2) ^ global::System.BitConverter.SingleToInt32Bits(num4 - num)) & ((offset2 > num4 - num) ? (-1) : 0)))) * 0.5f))) & (((global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num4 + num) ^ ((global::System.BitConverter.SingleToInt32Bits(num4 + num) ^ global::System.BitConverter.SingleToInt32Bits(offset2)) & ~((num4 + num > offset2) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(offset2) ^ ((global::System.BitConverter.SingleToInt32Bits(offset2) ^ global::System.BitConverter.SingleToInt32Bits(num4 - num)) & ((offset2 > num4 - num) ? (-1) : 0)))) * 0.5f + (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(offset2) ^ ((global::System.BitConverter.SingleToInt32Bits(offset2) ^ global::System.BitConverter.SingleToInt32Bits(num4 - num)) & ((offset2 > num4 - num) ? (-1) : 0))) + (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num4 + num) ^ ((global::System.BitConverter.SingleToInt32Bits(num4 + num) ^ global::System.BitConverter.SingleToInt32Bits(offset2)) & ~((num4 + num > offset2) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(offset2) ^ ((global::System.BitConverter.SingleToInt32Bits(offset2) ^ global::System.BitConverter.SingleToInt32Bits(num4 - num)) & ((offset2 > num4 - num) ? (-1) : 0)))) * 0.5f) > offset2 - totalSize2) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(offset2 - totalSize2) ^ ((global::System.BitConverter.SingleToInt32Bits(offset2 - totalSize2) ^ global::System.BitConverter.SingleToInt32Bits(global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(offset2) ^ ((global::System.BitConverter.SingleToInt32Bits(offset2) ^ global::System.BitConverter.SingleToInt32Bits(num4 - num)) & ((offset2 > num4 - num) ? (-1) : 0))) + (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num4 + num) ^ ((global::System.BitConverter.SingleToInt32Bits(num4 + num) ^ global::System.BitConverter.SingleToInt32Bits(offset2)) & ~((num4 + num > offset2) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(offset2) ^ ((global::System.BitConverter.SingleToInt32Bits(offset2) ^ global::System.BitConverter.SingleToInt32Bits(num4 - num)) & ((offset2 > num4 - num) ? (-1) : 0)))) * 0.5f - (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num4 + num) ^ ((global::System.BitConverter.SingleToInt32Bits(num4 + num) ^ global::System.BitConverter.SingleToInt32Bits(offset2)) & ~((num4 + num > offset2) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(offset2) ^ ((global::System.BitConverter.SingleToInt32Bits(offset2) ^ global::System.BitConverter.SingleToInt32Bits(num4 - num)) & ((offset2 > num4 - num) ? (-1) : 0)))) * 0.5f)) & ((offset2 - totalSize2 > global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(offset2) ^ ((global::System.BitConverter.SingleToInt32Bits(offset2) ^ global::System.BitConverter.SingleToInt32Bits(num4 - num)) & ((offset2 > num4 - num) ? (-1) : 0))) + (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num4 + num) ^ ((global::System.BitConverter.SingleToInt32Bits(num4 + num) ^ global::System.BitConverter.SingleToInt32Bits(offset2)) & ~((num4 + num > offset2) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(offset2) ^ ((global::System.BitConverter.SingleToInt32Bits(offset2) ^ global::System.BitConverter.SingleToInt32Bits(num4 - num)) & ((offset2 > num4 - num) ? (-1) : 0)))) * 0.5f - (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num4 + num) ^ ((global::System.BitConverter.SingleToInt32Bits(num4 + num) ^ global::System.BitConverter.SingleToInt32Bits(offset2)) & ~((num4 + num > offset2) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(offset2) ^ ((global::System.BitConverter.SingleToInt32Bits(offset2) ^ global::System.BitConverter.SingleToInt32Bits(num4 - num)) & ((offset2 > num4 - num) ? (-1) : 0)))) * 0.5f) ? (-1) : 0)))) * 0.5f,
						z = (((!((((!(num5 + num2 > num5)) ? num5 : (num5 + num2)) - ((!(num5 - num2 < num5)) ? num5 : (num5 - num2))) * 0.5f + (((!(num5 - num2 < num5)) ? num5 : (num5 - num2)) + (((!(num5 + num2 > num5)) ? num5 : (num5 + num2)) - ((!(num5 - num2 < num5)) ? num5 : (num5 - num2))) * 0.5f) > num5)) ? num5 : ((((!(num5 + num2 > num5)) ? num5 : (num5 + num2)) - ((!(num5 - num2 < num5)) ? num5 : (num5 - num2))) * 0.5f + (((!(num5 - num2 < num5)) ? num5 : (num5 - num2)) + (((!(num5 + num2 > num5)) ? num5 : (num5 + num2)) - ((!(num5 - num2 < num5)) ? num5 : (num5 - num2))) * 0.5f))) - ((!(((!(num5 - num2 < num5)) ? num5 : (num5 - num2)) + (((!(num5 + num2 > num5)) ? num5 : (num5 + num2)) - ((!(num5 - num2 < num5)) ? num5 : (num5 - num2))) * 0.5f - (((!(num5 + num2 > num5)) ? num5 : (num5 + num2)) - ((!(num5 - num2 < num5)) ? num5 : (num5 - num2))) * 0.5f < num5)) ? num5 : (((!(num5 - num2 < num5)) ? num5 : (num5 - num2)) + (((!(num5 + num2 > num5)) ? num5 : (num5 + num2)) - ((!(num5 - num2 < num5)) ? num5 : (num5 - num2))) * 0.5f - (((!(num5 + num2 > num5)) ? num5 : (num5 + num2)) - ((!(num5 - num2 < num5)) ? num5 : (num5 - num2))) * 0.5f))) * 0.5f
					}
				};
				flag2 = flag;
				contentBounds = bounds2;
			}
			else
			{
				flag2 = false;
			}
			bool flag3 = m_Horizontal;
			MovementType movementType = m_MovementType;
			global::UnityEngine.Vector2 delta2 = delta;
			return InternalCalculateOffset(ref m_ViewBounds, ref contentBounds, flag3, flag2, movementType, ref delta2);
		}

		internal static global::UnityEngine.Vector2 InternalCalculateOffset(ref global::UnityEngine.Bounds viewBounds, ref global::UnityEngine.Bounds contentBounds, bool horizontal, bool vertical, MovementType movementType, ref global::UnityEngine.Vector2 delta)
		{
			float x = global::UnityEngine.Vector2.zero.x;
			float num = global::UnityEngine.Vector2.zero.y;
			if (movementType != MovementType.Unrestricted)
			{
				if (horizontal)
				{
					float x2 = contentBounds.center.x;
					float x3 = contentBounds.extents.x;
					float x4 = delta.x;
					float x5 = viewBounds.center.x;
					float x6 = viewBounds.extents.x;
					if (x5 - x6 - (x2 - x3 + x4) < -0.001f)
					{
						x = x5 - x6 - (x2 - x3 + x4);
					}
					else if (x5 + x6 - (x2 + x3 + x4) > 0.001f)
					{
						x = x5 + x6 - (x2 + x3 + x4);
					}
				}
				if (vertical)
				{
					float y = contentBounds.center.y;
					float y2 = contentBounds.extents.y;
					float y3 = delta.y;
					float y4 = viewBounds.center.y;
					float y5 = viewBounds.extents.y;
					num = ((y4 + y5 - (y + y2 + y3) > 0.001f) ? (y4 + y5 - (y + y2 + y3)) : ((!(y4 - y5 - (y - y2 + y3) < -0.001f)) ? num : (y4 - y5 - (y - y2 + y3))));
				}
			}
			return new global::UnityEngine.Vector2
			{
				x = x,
				y = num
			};
		}

		protected void SetDirty()
		{
			if (IsActive())
			{
				LayoutRebuilder.MarkLayoutForRebuild(rectTransform);
			}
		}

		protected void SetDirtyCaching()
		{
			if (IsActive())
			{
				CanvasUpdateRegistry.RegisterCanvasElementForLayoutRebuild(this);
				LayoutRebuilder.MarkLayoutForRebuild(rectTransform);
			}
		}

		global::UnityEngine.Transform ICanvasElement.transform
		{
			get
			{
				return transform;
			}
		}
	}
}
