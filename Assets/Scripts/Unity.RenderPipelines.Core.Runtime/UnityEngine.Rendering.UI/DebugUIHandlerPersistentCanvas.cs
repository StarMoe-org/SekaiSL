using System.Collections.Generic;

namespace UnityEngine.Rendering.UI
{
	internal class DebugUIHandlerPersistentCanvas : global::UnityEngine.MonoBehaviour
	{
		public global::UnityEngine.RectTransform panel;

		public global::UnityEngine.RectTransform valuePrefab;

		private global::System.Collections.Generic.List<global::UnityEngine.Rendering.UI.DebugUIHandlerValue> m_Items = new global::System.Collections.Generic.List<global::UnityEngine.Rendering.UI.DebugUIHandlerValue>();

		private global::System.Collections.Generic.List<global::UnityEngine.Rendering.DebugUI.ValueTuple> m_ValueTupleWidgets = new global::System.Collections.Generic.List<global::UnityEngine.Rendering.DebugUI.ValueTuple>();

		internal void Toggle(global::UnityEngine.Rendering.DebugUI.Value widget, string displayName = null)
		{
			int num = m_Items.FindIndex((DebugUIHandlerValue x) => x.GetWidget() == widget);
			if ((uint)num >> 31 << 31 == 0)
			{
				global::UnityEngine.Rendering.CoreUtils.Destroy(m_Items[num].gameObject);
				m_Items.RemoveAt(num);
				return;
			}
			DebugUIHandlerValue component = global::UnityEngine.Object.Instantiate(original: valuePrefab, parent: panel, worldPositionStays: false).gameObject.GetComponent<DebugUIHandlerValue>();
			component.SetWidget(widget);
			component.nameLabel.text = (string.IsNullOrEmpty(displayName) ? widget.displayName : displayName);
			m_Items.Add(component);
		}

		internal void Toggle(global::UnityEngine.Rendering.DebugUI.ValueTuple widget, int? forceTupleIndex = null)
		{
			global::UnityEngine.Rendering.DebugUI.ValueTuple valueTuple = m_ValueTupleWidgets.Find((global::UnityEngine.Rendering.DebugUI.ValueTuple x) => x == widget);
			int num;
			if (valueTuple != null)
			{
				global::System.Collections.Generic.List<global::UnityEngine.Rendering.DebugUI.ValueTuple> valueTupleWidgets = m_ValueTupleWidgets;
				num = valueTuple.pinnedElementIndex;
				bool flag = valueTupleWidgets.Remove(valueTuple);
				Toggle(widget.values[num]);
			}
			else
			{
				num = -1;
			}
			if (forceTupleIndex.HasValue)
			{
				num = ((int?)forceTupleIndex).Value;
			}
			int numElements = widget.numElements;
			global::UnityEngine.Rendering.DebugUI.ValueTuple valueTuple2 = widget;
			if (num + 1 < numElements)
			{
				valueTuple2.pinnedElementIndex = num + 1;
				string text = valueTuple2.displayName;
				global::UnityEngine.Rendering.DebugUI.IContainer parent = valueTuple2.parent;
				if (parent != null && parent is global::UnityEngine.Rendering.DebugUI.Foldout)
				{
					global::UnityEngine.Rendering.DebugUI.Foldout foldout = parent as global::UnityEngine.Rendering.DebugUI.Foldout;
					string[] columnLabels = (widget.parent as global::UnityEngine.Rendering.DebugUI.Foldout).columnLabels;
					if (columnLabels != null)
					{
						int pinnedElementIndex = widget.pinnedElementIndex;
						if (pinnedElementIndex < columnLabels.Length)
						{
							text = text + " (" + columnLabels[pinnedElementIndex] + ")";
						}
					}
				}
				global::UnityEngine.Rendering.DebugUI.ValueTuple valueTuple3 = widget;
				Toggle(valueTuple3.values[valueTuple3.pinnedElementIndex], text);
				m_ValueTupleWidgets.Add(widget);
			}
			else
			{
				valueTuple2.pinnedElementIndex = -1;
			}
		}

		internal bool IsEmpty()
		{
			return m_Items.Count == 0;
		}

		internal void Clear()
		{
			foreach (DebugUIHandlerValue item in m_Items)
			{
				global::UnityEngine.Rendering.CoreUtils.Destroy(item.gameObject);
			}
			global::System.Collections.Generic.List<global::UnityEngine.Rendering.UI.DebugUIHandlerValue> items = m_Items;
			int count = items.Count;
			items.Clear();
		}
	}
}
