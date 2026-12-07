using System.Collections.Generic;
using System.Linq;

namespace UnityEngine.Rendering.UI
{
	public class DebugUIHandlerContainer : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		public global::UnityEngine.RectTransform contentHolder;

		internal DebugUIHandlerWidget GetFirstItem()
		{
			if (contentHolder.childCount != 0)
			{
				global::System.Collections.Generic.List<global::UnityEngine.Rendering.UI.DebugUIHandlerWidget> activeChildren = GetActiveChildren();
				if (activeChildren.Count == 0)
				{
					return null;
				}
				return activeChildren[0];
			}
			return null;
		}

		internal DebugUIHandlerWidget GetLastItem()
		{
			if (contentHolder.childCount != 0)
			{
				global::System.Collections.Generic.List<global::UnityEngine.Rendering.UI.DebugUIHandlerWidget> activeChildren = GetActiveChildren();
				int count = activeChildren.Count;
				if (count == 0)
				{
					return null;
				}
				return activeChildren[count + -1];
			}
			return null;
		}

		internal bool IsDirectChild(DebugUIHandlerWidget widget)
		{
			int childCount = contentHolder.childCount;
			if (childCount == 0)
			{
				return (byte)(childCount & 0xFF) != 0;
			}
			return GetActiveChildren().Count((DebugUIHandlerWidget x) => x == widget) > 0;
		}

		private global::System.Collections.Generic.List<global::UnityEngine.Rendering.UI.DebugUIHandlerWidget> GetActiveChildren()
		{
			global::System.Collections.Generic.List<global::UnityEngine.Rendering.UI.DebugUIHandlerWidget> list = new global::System.Collections.Generic.List<global::UnityEngine.Rendering.UI.DebugUIHandlerWidget>();
			foreach (global::UnityEngine.Transform item in contentHolder)
			{
				if (item.gameObject.activeInHierarchy)
				{
					DebugUIHandlerWidget component = item.GetComponent<DebugUIHandlerWidget>();
					if (component != null)
					{
						list.Add(component);
					}
				}
			}
			return list;
		}
	}
}
