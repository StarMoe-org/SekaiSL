using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Events;
using UnityEngine.UI;

namespace SRF.UI.Layout
{
	[global::UnityEngine.AddComponentMenu("SRF/UI/Layout/VerticalLayoutGroup (Virtualizing)")]
	public class VirtualVerticalLayoutGroup : global::UnityEngine.UI.LayoutGroup, global::UnityEngine.EventSystems.IPointerClickHandler, global::UnityEngine.EventSystems.IEventSystemHandler
	{
		[global::System.SerializableAttribute]
		public class SelectedItemChangedEvent : global::UnityEngine.Events.UnityEvent<object>
		{
		}

		[global::System.SerializableAttribute]
		private class Row
		{
			public object Data;

			public int Index;

			public global::UnityEngine.RectTransform Rect;

			public global::SRF.UI.StyleRoot Root;

			public IVirtualView View;
		}

		private readonly global::SRF.SRList<object> _itemList = new global::SRF.SRList<object>();

		private readonly global::SRF.SRList<int> _visibleItemList = new global::SRF.SRList<int>();

		private bool _isDirty;

		private global::SRF.SRList<global::SRF.UI.Layout.VirtualVerticalLayoutGroup.Row> _rowCache = new global::SRF.SRList<global::SRF.UI.Layout.VirtualVerticalLayoutGroup.Row>();

		private global::UnityEngine.UI.ScrollRect _scrollRect;

		private int _selectedIndex;

		private object _selectedItem;

		[global::UnityEngine.SerializeField]
		private SelectedItemChangedEvent _selectedItemChanged;

		private int _visibleItemCount;

		private global::SRF.SRList<global::SRF.UI.Layout.VirtualVerticalLayoutGroup.Row> _visibleRows = new global::SRF.SRList<global::SRF.UI.Layout.VirtualVerticalLayoutGroup.Row>();

		public global::SRF.UI.StyleSheet AltRowStyleSheet;

		public bool EnableSelection = true;

		public global::UnityEngine.RectTransform ItemPrefab;

		public int RowPadding = 2;

		public global::SRF.UI.StyleSheet RowStyleSheet;

		public global::SRF.UI.StyleSheet SelectedRowStyleSheet;

		public float Spacing;

		public bool StickToBottom = true;

		private float _itemHeight = -1f;

		public SelectedItemChangedEvent SelectedItemChanged
		{
			get
			{
				return _selectedItemChanged;
			}
			set
			{
				_selectedItemChanged = value;
			}
		}

		public object SelectedItem
		{
			get
			{
				return _selectedItem;
			}
			set
			{
				object selectedItem = _selectedItem;
				if (selectedItem == value || !EnableSelection)
				{
					return;
				}
				int num;
				if (value != null)
				{
					num = _itemList.IndexOf(value);
					if ((uint)num >> 31 << 31 != 0)
					{
						throw new global::System.InvalidOperationException("Cannot select item not present in layout");
					}
					if (_selectedItem != null)
					{
						InvalidateItem(_selectedIndex);
					}
				}
				else
				{
					if (selectedItem != null)
					{
						num = -1;
						InvalidateItem(_selectedIndex);
						goto IL_0144;
					}
					num = -1;
				}
				IL_0144:
				_selectedItem = value;
				object selectedItem2 = _selectedItem;
				_selectedIndex = num;
				if (selectedItem2 != null)
				{
					InvalidateItem(num);
				}
				base.SetDirty();
				if (IsActive())
				{
					_isDirty = true;
				}
				_selectedItemChanged?.Invoke(_selectedItem);
			}
		}

		public override float minHeight
		{
			get
			{
				int count = _itemList.Count;
				float itemHeight = ItemHeight;
				int top = m_Padding.top;
				int bottom = m_Padding.bottom;
				int count2 = _itemList.Count;
				return itemHeight * (float)count + (float)top + (float)bottom + Spacing * (float)count2;
			}
		}

		private global::UnityEngine.UI.ScrollRect ScrollRect
		{
			get
			{
				if (_scrollRect == null)
				{
					_scrollRect = GetComponentInParent<global::UnityEngine.UI.ScrollRect>();
				}
				return _scrollRect;
			}
		}

		private bool AlignBottom => (uint)(m_ChildAlignment + -6) < 3u;

		private bool AlignTop => (uint)m_ChildAlignment < 3u;

		private float ItemHeight
		{
			get
			{
				float num = _itemHeight;
				if (num <= 0f)
				{
					if ((_itemHeight = ((!(ItemPrefab.GetComponent(typeof(global::UnityEngine.UI.ILayoutElement)) is global::UnityEngine.UI.ILayoutElement layoutElement)) ? ItemPrefab.rect.height : layoutElement.preferredHeight)).ApproxZero())
					{
						global::UnityEngine.Debug.LogWarning("[VirtualVerticalLayoutGroup] ItemPrefab must have a preferred size greater than 0");
						_itemHeight = 10f;
						num = 10f;
					}
					else
					{
						num = _itemHeight;
					}
				}
				return num;
			}
		}

		public void OnPointerClick(global::UnityEngine.EventSystems.PointerEventData eventData)
		{
			if (!EnableSelection)
			{
				return;
			}
			global::UnityEngine.GameObject gameObject = eventData.pointerPressRaycast.gameObject;
			if (gameObject == null)
			{
				return;
			}
			global::UnityEngine.Vector3 position = gameObject.transform.position;
			global::UnityEngine.Vector3 vector = rectTransform.InverseTransformPoint(position);
			float itemHeight = ItemHeight;
			int num;
			if ((float)global::System.Math.Floor(global::System.Math.Abs(vector.y) / itemHeight) == float.PositiveInfinity)
			{
				num = 1;
			}
			else
			{
				float num2 = (float)global::System.Math.Floor(global::System.Math.Abs(vector.y) / itemHeight);
				num = (int)((uint)((num2 == num2) ? ((!(num2 < 2.1474836E+09f)) ? int.MaxValue : ((num2 > -2.1474836E+09f) ? ((int)num2) : int.MinValue)) : 0) >> 31);
			}
			object selectedItem;
			if (num << 31 == 0)
			{
				global::SRF.SRList<object> itemList = _itemList;
				int count = itemList.Count;
				int num3;
				if ((float)global::System.Math.Floor(global::System.Math.Abs(vector.y) / itemHeight) == float.PositiveInfinity)
				{
					num3 = int.MinValue;
				}
				else
				{
					float num4 = (float)global::System.Math.Floor(global::System.Math.Abs(vector.y) / itemHeight);
					num3 = ((num4 == num4) ? ((!(num4 < 2.1474836E+09f)) ? int.MaxValue : ((num4 > -2.1474836E+09f) ? ((int)num4) : int.MinValue)) : 0);
				}
				if (num3 >= count)
				{
					selectedItem = null;
				}
				else
				{
					int index;
					if ((float)global::System.Math.Floor(global::System.Math.Abs(vector.y) / itemHeight) == float.PositiveInfinity)
					{
						index = int.MinValue;
					}
					else
					{
						float num5 = (float)global::System.Math.Floor(global::System.Math.Abs(vector.y) / itemHeight);
						index = ((num5 == num5) ? ((!(num5 < 2.1474836E+09f)) ? int.MaxValue : ((num5 > -2.1474836E+09f) ? ((int)num5) : int.MinValue)) : 0);
					}
					selectedItem = itemList[index];
				}
			}
			else
			{
				selectedItem = null;
			}
			SelectedItem = selectedItem;
		}

		protected override void Awake()
		{
			base.Awake();
			ScrollRect.onValueChanged.AddListener(OnScrollRectValueChanged);
			if (ItemPrefab.GetComponent(typeof(IVirtualView)) == null)
			{
				global::UnityEngine.Debug.LogWarning("[VirtualVerticalLayoutGroup] ItemPrefab does not have a component inheriting from IVirtualView, so no data binding can occur");
			}
		}

		private void OnScrollRectValueChanged(global::UnityEngine.Vector2 d)
		{
			if (d.y < 0f || d.y > 1f)
			{
				global::UnityEngine.UI.ScrollRect scrollRect = _scrollRect;
				float verticalNormalizedPosition;
				if (!(d.y < 0f))
				{
					float y = d.y;
					float num = 1f;
					float num2 = y;
					uint num3 = (uint)global::System.BitConverter.SingleToInt32Bits(num2);
					uint num4 = (uint)global::System.BitConverter.SingleToInt32Bits(num);
					verticalNormalizedPosition = ((num2 == num) ? global::System.BitConverter.Int32BitsToSingle((int)(num3 | num4)) : (((num3 & 0x7FFFFFFF) > 2139095040 && (num3 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num3 | 0x400000)) : (((num4 & 0x7FFFFFFF) > 2139095040 && (num4 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | 0x400000)) : (((num3 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num3 | 0x400000)) : (((num4 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | 0x400000)) : ((!(num2 < num)) ? num : num2))))));
				}
				else
				{
					verticalNormalizedPosition = 0f;
				}
				scrollRect.verticalNormalizedPosition = verticalNormalizedPosition;
			}
			base.SetDirty();
			if (IsActive())
			{
				_isDirty = true;
			}
		}

		protected override void Start()
		{
			base.Start();
			ScrollUpdate();
		}

		protected override void OnEnable()
		{
			base.OnEnable();
			base.SetDirty();
			if (IsActive())
			{
				_isDirty = true;
			}
		}

		protected void Update()
		{
			global::UnityEngine.TextAnchor textAnchor = m_ChildAlignment;
			if ((uint)textAnchor > 8u || (((1 << (int)textAnchor) & 7) | (int)((((uint)(1 << (int)textAnchor) >> 6) & 7) << 6)) == 0)
			{
				global::UnityEngine.Debug.LogWarning("[VirtualVerticalLayoutGroup] Only Lower or Upper alignment is supported.", this);
				childAlignment = global::UnityEngine.TextAnchor.UpperLeft;
			}
			object selectedItem = _selectedItem;
			if (selectedItem != null && !_itemList.Contains(selectedItem))
			{
				SelectedItem = null;
			}
			if (_isDirty)
			{
				_isDirty = false;
				ScrollUpdate();
			}
		}

		protected void InvalidateItem(int itemIndex)
		{
			if (!_visibleItemList.Contains(itemIndex))
			{
				return;
			}
			bool flag = _visibleItemList.Remove(itemIndex);
			global::SRF.SRList<global::SRF.UI.Layout.VirtualVerticalLayoutGroup.Row> visibleRows = _visibleRows;
			int num = 0;
			while (true)
			{
				if (num >= visibleRows.Count)
				{
					return;
				}
				if (visibleRows[num].Index == itemIndex)
				{
					break;
				}
				visibleRows = _visibleRows;
				num++;
			}
			RecycleRow(_visibleRows[num]);
			_visibleRows.RemoveAt(num);
		}

		protected void RefreshIndexCache()
		{
			global::SRF.SRList<global::SRF.UI.Layout.VirtualVerticalLayoutGroup.Row> visibleRows = _visibleRows;
			for (int num = 0; num < visibleRows.Count; num++)
			{
				Row row = visibleRows[num];
				global::SRF.SRList<global::SRF.UI.Layout.VirtualVerticalLayoutGroup.Row> visibleRows2 = _visibleRows;
				row.Index = _itemList.IndexOf(visibleRows2[num].Data);
				visibleRows = _visibleRows;
			}
		}

		protected void ScrollUpdate()
		{
			if (!global::UnityEngine.Application.isPlaying)
			{
				return;
			}
			global::UnityEngine.Vector2 anchoredPosition = rectTransform.anchoredPosition;
			global::UnityEngine.Rect rect = ((global::UnityEngine.RectTransform)ScrollRect.transform).rect;
			float itemHeight = ItemHeight;
			float spacing = Spacing;
			float itemHeight2 = ItemHeight;
			float spacing2 = Spacing;
			global::SRF.SRList<object> itemList = _itemList;
			int rowPadding = RowPadding;
			int count = itemList.Count;
			global::SRF.SRList<global::SRF.UI.Layout.VirtualVerticalLayoutGroup.Row> visibleRows = _visibleRows;
			int num = 0;
			bool flag = false;
			for (; num < visibleRows.Count; visibleRows = _visibleRows, num++)
			{
				Row row = visibleRows[num];
				int index = row.Index;
				int num2;
				if ((float)global::System.Math.Floor(anchoredPosition.y / (itemHeight + spacing)) == float.PositiveInfinity)
				{
					num2 = int.MinValue;
				}
				else
				{
					float num3 = (float)global::System.Math.Floor(anchoredPosition.y / (itemHeight + spacing));
					num2 = ((num3 == num3) ? ((!(num3 < 2.1474836E+09f)) ? int.MaxValue : ((num3 > -2.1474836E+09f) ? ((int)num3) : int.MinValue)) : 0);
				}
				int num4 = num2 - rowPadding;
				int num5;
				if ((float)global::System.Math.Floor(anchoredPosition.y / (itemHeight + spacing)) == float.PositiveInfinity)
				{
					num5 = int.MinValue;
				}
				else
				{
					float num6 = (float)global::System.Math.Floor(anchoredPosition.y / (itemHeight + spacing));
					num5 = ((num6 == num6) ? ((!(num6 < 2.1474836E+09f)) ? int.MaxValue : ((num6 > -2.1474836E+09f) ? ((int)num6) : int.MinValue)) : 0);
				}
				if (index >= (num4 & ~((int)((uint)(num5 - rowPadding) >> 31 << 31) >> 31)))
				{
					int num7 = rowPadding;
					int num8;
					if ((float)global::System.Math.Ceiling((anchoredPosition.y + rect.height) / (itemHeight2 + spacing2)) == float.PositiveInfinity)
					{
						num8 = int.MinValue;
					}
					else
					{
						float num9 = (float)global::System.Math.Ceiling((anchoredPosition.y + rect.height) / (itemHeight2 + spacing2));
						num8 = ((num9 == num9) ? ((!(num9 < 2.1474836E+09f)) ? int.MaxValue : ((num9 > -2.1474836E+09f) ? ((int)num9) : int.MinValue)) : 0);
					}
					int num10;
					if (count < num7 + num8)
					{
						num10 = count;
					}
					else
					{
						int num11 = rowPadding;
						int num12;
						if ((float)global::System.Math.Ceiling((anchoredPosition.y + rect.height) / (itemHeight2 + spacing2)) == float.PositiveInfinity)
						{
							num12 = int.MinValue;
						}
						else
						{
							float num13 = (float)global::System.Math.Ceiling((anchoredPosition.y + rect.height) / (itemHeight2 + spacing2));
							num12 = ((num13 == num13) ? ((!(num13 < 2.1474836E+09f)) ? int.MaxValue : ((num13 > -2.1474836E+09f) ? ((int)num13) : int.MinValue)) : 0);
						}
						num10 = num11 + num12;
					}
					if (index <= num10)
					{
						continue;
					}
				}
				bool flag2 = _visibleItemList.Remove(index);
				bool flag3 = _visibleRows.Remove(row);
				RecycleRow(row);
				flag = true;
			}
			int num14;
			if ((float)global::System.Math.Floor(anchoredPosition.y / (itemHeight + spacing)) == float.PositiveInfinity)
			{
				num14 = int.MinValue;
			}
			else
			{
				float num15 = (float)global::System.Math.Floor(anchoredPosition.y / (itemHeight + spacing));
				num14 = ((num15 == num15) ? ((!(num15 < 2.1474836E+09f)) ? int.MaxValue : ((num15 > -2.1474836E+09f) ? ((int)num15) : int.MinValue)) : 0);
			}
			int num16 = num14 - rowPadding;
			int num17;
			if ((float)global::System.Math.Floor(anchoredPosition.y / (itemHeight + spacing)) == float.PositiveInfinity)
			{
				num17 = int.MinValue;
			}
			else
			{
				float num18 = (float)global::System.Math.Floor(anchoredPosition.y / (itemHeight + spacing));
				num17 = ((num18 == num18) ? ((!(num18 < 2.1474836E+09f)) ? int.MaxValue : ((num18 > -2.1474836E+09f) ? ((int)num18) : int.MinValue)) : 0);
			}
			int num19 = num16 & ~((int)((uint)(num17 - rowPadding) >> 31 << 31) >> 31);
			int num20 = rowPadding;
			int num21;
			if ((float)global::System.Math.Ceiling((anchoredPosition.y + rect.height) / (itemHeight2 + spacing2)) == float.PositiveInfinity)
			{
				num21 = int.MinValue;
			}
			else
			{
				float num22 = (float)global::System.Math.Ceiling((anchoredPosition.y + rect.height) / (itemHeight2 + spacing2));
				num21 = ((num22 == num22) ? ((!(num22 < 2.1474836E+09f)) ? int.MaxValue : ((num22 > -2.1474836E+09f) ? ((int)num22) : int.MinValue)) : 0);
			}
			int num23;
			if (count < num20 + num21)
			{
				num23 = count;
			}
			else
			{
				int num24 = rowPadding;
				int num25;
				if ((float)global::System.Math.Ceiling((anchoredPosition.y + rect.height) / (itemHeight2 + spacing2)) == float.PositiveInfinity)
				{
					num25 = int.MinValue;
				}
				else
				{
					float num26 = (float)global::System.Math.Ceiling((anchoredPosition.y + rect.height) / (itemHeight2 + spacing2));
					num25 = ((num26 == num26) ? ((!(num26 < 2.1474836E+09f)) ? int.MaxValue : ((num26 > -2.1474836E+09f) ? ((int)num26) : int.MinValue)) : 0);
				}
				num23 = num24 + num25;
			}
			if (num19 < num23)
			{
				int num27;
				if ((float)global::System.Math.Floor(anchoredPosition.y / (itemHeight + spacing)) == float.PositiveInfinity)
				{
					num27 = int.MinValue;
				}
				else
				{
					float num28 = (float)global::System.Math.Floor(anchoredPosition.y / (itemHeight + spacing));
					num27 = ((num28 == num28) ? ((!(num28 < 2.1474836E+09f)) ? int.MaxValue : ((num28 > -2.1474836E+09f) ? ((int)num28) : int.MinValue)) : 0);
				}
				int num29 = num27 - rowPadding;
				int num30;
				if ((float)global::System.Math.Floor(anchoredPosition.y / (itemHeight + spacing)) == float.PositiveInfinity)
				{
					num30 = int.MinValue;
				}
				else
				{
					float num31 = (float)global::System.Math.Floor(anchoredPosition.y / (itemHeight + spacing));
					num30 = ((num31 == num31) ? ((!(num31 < 2.1474836E+09f)) ? int.MaxValue : ((num31 > -2.1474836E+09f) ? ((int)num31) : int.MinValue)) : 0);
				}
				for (int num32 = num29 & ~((int)((uint)(num30 - rowPadding) >> 31 << 31) >> 31); num32 < _itemList.Count; num32++)
				{
					if (!_visibleItemList.Contains(num32))
					{
						Row row2 = GetRow(num32);
						_visibleRows.Add(row2);
						_visibleItemList.Add(num32);
						flag = true;
					}
					int num33 = rowPadding;
					int num34;
					if ((float)global::System.Math.Ceiling((anchoredPosition.y + rect.height) / (itemHeight2 + spacing2)) == float.PositiveInfinity)
					{
						num34 = int.MinValue;
					}
					else
					{
						float num35 = (float)global::System.Math.Ceiling((anchoredPosition.y + rect.height) / (itemHeight2 + spacing2));
						num34 = ((num35 == num35) ? ((!(num35 < 2.1474836E+09f)) ? int.MaxValue : ((num35 > -2.1474836E+09f) ? ((int)num35) : int.MinValue)) : 0);
					}
					int num36;
					if (count < num33 + num34)
					{
						num36 = count;
					}
					else
					{
						int num37 = rowPadding;
						int num38;
						if ((float)global::System.Math.Ceiling((anchoredPosition.y + rect.height) / (itemHeight2 + spacing2)) == float.PositiveInfinity)
						{
							num38 = int.MinValue;
						}
						else
						{
							float num39 = (float)global::System.Math.Ceiling((anchoredPosition.y + rect.height) / (itemHeight2 + spacing2));
							num38 = ((num39 == num39) ? ((!(num39 < 2.1474836E+09f)) ? int.MaxValue : ((num39 > -2.1474836E+09f) ? ((int)num39) : int.MinValue)) : 0);
						}
						num36 = num37 + num38;
					}
					if (num36 == num32 + 1)
					{
						break;
					}
				}
			}
			global::SRF.SRList<global::SRF.UI.Layout.VirtualVerticalLayoutGroup.Row> visibleRows2;
			if (!flag)
			{
				visibleRows2 = _visibleRows;
				if (_visibleItemCount != visibleRows2.Count)
				{
					global::UnityEngine.UI.LayoutRebuilder.MarkLayoutForRebuild(rectTransform);
					visibleRows2 = _visibleRows;
				}
			}
			else
			{
				global::UnityEngine.UI.LayoutRebuilder.MarkLayoutForRebuild(rectTransform);
				visibleRows2 = _visibleRows;
			}
			_visibleItemCount = visibleRows2.Count;
		}

		public override void CalculateLayoutInputVertical()
		{
			SetLayoutInputForAxis(minHeight, minHeight, -1f, 1);
		}

		public override void SetLayoutHorizontal()
		{
			global::UnityEngine.Rect rect = rectTransform.rect;
			int left = m_Padding.left;
			int right = m_Padding.right;
			global::SRF.SRList<global::SRF.UI.Layout.VirtualVerticalLayoutGroup.Row> visibleRows = _visibleRows;
			for (int num = 0; num < visibleRows.Count; num++)
			{
				Row row = visibleRows[num];
				SetChildAlongAxis(row.Rect, 0, m_Padding.left, rect.width - (float)left - (float)right);
				visibleRows = _visibleRows;
			}
			global::SRF.SRList<global::SRF.UI.Layout.VirtualVerticalLayoutGroup.Row> rowCache = _rowCache;
			for (int num2 = 0; num2 < rowCache.Count; num2++)
			{
				Row row2 = rowCache[num2];
				global::UnityEngine.RectOffset rectOffset = m_Padding;
				global::UnityEngine.RectTransform rect2 = row2.Rect;
				int left2 = rectOffset.left;
				SetChildAlongAxis(rect2, 0, -(rect.width - (float)left - (float)right) - (float)left2, rect.width - (float)left - (float)right);
				rowCache = _rowCache;
			}
		}

		public override void SetLayoutVertical()
		{
			if (global::UnityEngine.Application.isPlaying)
			{
				global::SRF.SRList<global::SRF.UI.Layout.VirtualVerticalLayoutGroup.Row> visibleRows = _visibleRows;
				for (int num = 0; num < visibleRows.Count; num++)
				{
					Row row = visibleRows[num];
					global::UnityEngine.RectTransform rect = row.Rect;
					int index = row.Index;
					SetChildAlongAxis(rect, 1, ItemHeight * (float)index + (float)m_Padding.top + Spacing * (float)row.Index, ItemHeight);
					visibleRows = _visibleRows;
				}
			}
		}

		private new void SetDirty()
		{
			base.SetDirty();
			if (IsActive())
			{
				_isDirty = true;
			}
		}

		public void AddItem(object item)
		{
			_itemList.Add(item);
			base.SetDirty();
			if (IsActive())
			{
				_isDirty = true;
			}
			if (StickToBottom)
			{
				float verticalNormalizedPosition = ScrollRect.verticalNormalizedPosition;
				float epsilon = global::UnityEngine.Mathf.Epsilon;
				float num = global::System.Math.Abs(0f - verticalNormalizedPosition);
				float num2 = global::System.Math.Abs(verticalNormalizedPosition);
				float num3 = 0f;
				float num4 = num2;
				uint num5 = (uint)global::System.BitConverter.SingleToInt32Bits(num4);
				uint num6 = (uint)global::System.BitConverter.SingleToInt32Bits(num3);
				float num12;
				if (((num4 == num3) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 & num6)) : (((num5 & 0x7FFFFFFF) > 2139095040 && (num5 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : (((num6 & 0x7FFFFFFF) > 2139095040 && (num6 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : (((num5 & 0x7FFFFFFF) > 2139095040) ? (((num6 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num6)) : (((num6 & 0x7FFFFFFF) > 2139095040) ? (((num5 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num5)) : ((!(num4 > num3)) ? num3 : num4)))))) * 1E-06f > epsilon * 8f)
				{
					float num7 = global::System.Math.Abs(verticalNormalizedPosition);
					float num8 = 0f;
					float num9 = num7;
					uint num10 = (uint)global::System.BitConverter.SingleToInt32Bits(num9);
					uint num11 = (uint)global::System.BitConverter.SingleToInt32Bits(num8);
					num12 = ((num9 == num8) ? global::System.BitConverter.Int32BitsToSingle((int)(num10 & num11)) : (((num10 & 0x7FFFFFFF) > 2139095040 && (num10 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num10 | 0x400000)) : (((num11 & 0x7FFFFFFF) > 2139095040 && (num11 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num11 | 0x400000)) : (((num10 & 0x7FFFFFFF) > 2139095040) ? (((num11 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num10 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num11)) : (((num11 & 0x7FFFFFFF) > 2139095040) ? (((num10 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num11 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num10)) : ((!(num9 > num8)) ? num8 : num9)))))) * 1E-06f;
				}
				else
				{
					num12 = epsilon * 8f;
				}
				if (num < num12)
				{
					ScrollRect.normalizedPosition = default;
				}
			}
		}

		public void RemoveItem(object item)
		{
			if (_selectedItem == item)
			{
				SelectedItem = null;
			}
			InvalidateItem(_itemList.IndexOf(item));
			bool flag = _itemList.Remove(item);
			RefreshIndexCache();
			base.SetDirty();
			if (IsActive())
			{
				_isDirty = true;
			}
		}

		public void ClearItems()
		{
			global::SRF.SRList<global::SRF.UI.Layout.VirtualVerticalLayoutGroup.Row> visibleRows = _visibleRows;
			int count = visibleRows.Count;
			if (count + -1 >= 0)
			{
				int num = count + -1;
				while (true)
				{
					InvalidateItem(visibleRows[num].Index);
					if (num + -1 < 0)
					{
						break;
					}
					visibleRows = _visibleRows;
					num += -1;
				}
			}
			_itemList.Clear();
			base.SetDirty();
			if (IsActive())
			{
				_isDirty = true;
			}
		}

		private Row GetRow(int forIndex)
		{
			Row row2;
			if (_rowCache.Count != 0)
			{
				object obj = _itemList[forIndex];
				global::SRF.SRList<global::SRF.UI.Layout.VirtualVerticalLayoutGroup.Row> rowCache = _rowCache;
				int num = 0;
				Row row = null;
				while (true)
				{
					if (num < rowCache.Count)
					{
						row2 = rowCache[num];
						if (row2.Data != obj)
						{
							int index = row2.Index;
							rowCache = _rowCache;
							if (rowCache == null)
							{
								throw new global::System.NullReferenceException();
							}
							int num2 = num + 1;
							row = ((index - (int)((uint)((index < 0) ? (index + 1) : index) >> 1 << 1) != forIndex - (int)((uint)((forIndex < 0) ? (forIndex + 1) : forIndex) >> 1 << 1)) ? row : row2);
							num = num2;
							continue;
						}
						_rowCache.RemoveAt(num);
						PopulateRow(forIndex, row2);
						break;
					}
					if (row != null)
					{
						bool flag = rowCache.Remove(row);
						PopulateRow(forIndex, row);
						row2 = row;
					}
					else
					{
						row = rowCache.PopLast();
						PopulateRow(forIndex, row);
						row2 = row;
					}
					break;
				}
			}
			else
			{
				Row row = CreateRow();
				PopulateRow(forIndex, row);
				row2 = row;
			}
			return row2;
		}

		private void RecycleRow(Row row)
		{
			_rowCache.Add(row);
		}

		private void PopulateRow(int index, Row row)
		{
			row.Index = index;
			row.Data = _itemList[index];
			global::SRF.SRList<object> itemList = _itemList;
			row.View.SetDataContext(itemList[index]);
			if (!(RowStyleSheet != null) && !(AltRowStyleSheet != null) && !(SelectedRowStyleSheet != null))
			{
				return;
			}
			if (SelectedRowStyleSheet != null)
			{
				if (_selectedItem != row.Data)
				{
					row.Root.StyleSheet = (((index & 1) != 0) ? AltRowStyleSheet : RowStyleSheet);
				}
				else
				{
					row.Root.StyleSheet = SelectedRowStyleSheet;
				}
			}
			else
			{
				row.Root.StyleSheet = (((index & 1) != 0) ? AltRowStyleSheet : RowStyleSheet);
			}
		}

		private Row CreateRow()
		{
			Row row = new Row();
			global::UnityEngine.RectTransform rectTransform = (row.Rect = SRInstantiate.Instantiate(ItemPrefab));
			global::UnityEngine.Component component = rectTransform.GetComponent(typeof(IVirtualView));
			row.View = component as IVirtualView;
			IVirtualView virtualView = component as IVirtualView;
			if (RowStyleSheet != null || AltRowStyleSheet != null || SelectedRowStyleSheet != null)
			{
				row.Root = rectTransform.gameObject.GetComponentOrAdd<global::SRF.UI.StyleRoot>();
				row.Root.StyleSheet = RowStyleSheet;
			}
			rectTransform.SetParent(base.rectTransform, worldPositionStays: false);
			return row;
		}
	}
}
