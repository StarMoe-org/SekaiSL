using UnityEngine.UI;

namespace UnityEngine.Rendering.UI
{
	public class DebugUIHandlerRow : DebugUIHandlerFoldout
	{
		private float m_Timer;

		protected override void OnEnable()
		{
			m_Timer = 0f;
		}

		private global::UnityEngine.GameObject GetChild(int index)
		{
			if ((uint)index >> 31 << 31 == 0)
			{
				if (!(gameObject.transform != null))
				{
					return null;
				}
				global::UnityEngine.Transform child = gameObject.transform.GetChild(1);
				if (!(child != null))
				{
					return null;
				}
				if (child.childCount <= index)
				{
					return null;
				}
				return child.GetChild(index).gameObject;
			}
			return null;
		}

		private bool TryGetChild(int index, out global::UnityEngine.GameObject child)
		{
			child = GetChild(index);
			return child != null;
		}

		private bool IsActive(global::UnityEngine.Rendering.DebugUI.Table table, int index, global::UnityEngine.GameObject child)
		{
			if (table.GetColumnVisibility(index))
			{
				global::UnityEngine.Transform transform = child.transform.Find("Value");
				if (transform != null)
				{
					if (!transform.TryGetComponent<global::UnityEngine.UI.Text>(out var component))
					{
						return true;
					}
					return !string.IsNullOrEmpty(component.text);
				}
				return true;
			}
			return false;
		}

		protected void Update()
		{
			global::UnityEngine.Rendering.DebugUI.Table.Row row = CastWidget<global::UnityEngine.Rendering.DebugUI.Table.Row>();
			global::UnityEngine.Rendering.DebugUI.IContainer parent = row.parent;
			global::UnityEngine.Rendering.DebugUI.Table table = ((parent == null) ? null : (parent as global::UnityEngine.Rendering.DebugUI.Table));
			float timer = m_Timer;
			float num;
			if (!(timer >= 0.1f))
			{
				num = timer;
			}
			else
			{
				m_Timer = timer + -0.1f;
				num = timer + -0.1f;
			}
			m_Timer = num + global::UnityEngine.Time.deltaTime;
			global::UnityEngine.Rendering.ObservableList<global::UnityEngine.Rendering.DebugUI.Widget> children = row.children;
			for (int num2 = 0; num2 < children.Count; num2++)
			{
				if (TryGetChild(num2, out var child))
				{
					bool flag = IsActive(table, num2, child);
					if (child != null)
					{
						child.SetActive(flag);
					}
					if (timer >= 0.1f && flag)
					{
						if (child.TryGetComponent<DebugUIHandlerColor>(out var component))
						{
							component.UpdateColor();
						}
						if (child.TryGetComponent<DebugUIHandlerToggle>(out var component2))
						{
							component2.UpdateValueLabel();
						}
						if (child.TryGetComponent<DebugUIHandlerObjectList>(out var component3))
						{
							component3.UpdateValueLabel();
						}
					}
				}
				children = row.children;
			}
			DebugUIHandlerWidget debugUIHandlerWidget = GetChild(0).GetComponent<DebugUIHandlerWidget>();
			global::UnityEngine.Rendering.ObservableList<global::UnityEngine.Rendering.DebugUI.Widget> children2 = row.children;
			int num3 = 0;
			DebugUIHandlerWidget debugUIHandlerWidget2 = null;
			while (num3 < children2.Count)
			{
				debugUIHandlerWidget.previousUIHandler = debugUIHandlerWidget2;
				DebugUIHandlerWidget debugUIHandlerWidget3;
				if (TryGetChild(num3, out var child2))
				{
					bool flag2 = IsActive(table, num3, child2);
					global::UnityEngine.Rendering.ObservableList<global::UnityEngine.Rendering.DebugUI.Widget> children3 = row.children;
					num3++;
					while (true)
					{
						if (num3 < children3.Count)
						{
							if (TryGetChild(num3, out var child3) && IsActive(table, num3, child3))
							{
								break;
							}
							children3 = row.children;
							num3++;
							continue;
						}
						debugUIHandlerWidget.nextUIHandler = null;
						return;
					}
					debugUIHandlerWidget3 = (debugUIHandlerWidget.nextUIHandler = child2.GetComponent<DebugUIHandlerWidget>());
					debugUIHandlerWidget2 = ((!flag2) ? debugUIHandlerWidget2 : debugUIHandlerWidget);
				}
				else
				{
					num3++;
					debugUIHandlerWidget3 = debugUIHandlerWidget;
				}
				children2 = row.children;
				debugUIHandlerWidget = debugUIHandlerWidget3;
			}
		}
	}
}
