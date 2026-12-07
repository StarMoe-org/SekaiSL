using UnityEngine.UI;

namespace UnityEngine.Rendering.UI
{
	public class DebugUIHandlerGroup : DebugUIHandlerWidget
	{
		public global::UnityEngine.UI.Text nameLabel;

		public global::UnityEngine.Transform header;

		private global::UnityEngine.Rendering.DebugUI.Container m_Field;

		private DebugUIHandlerContainer m_Container;

		internal override void SetWidget(global::UnityEngine.Rendering.DebugUI.Widget widget)
		{
			m_Widget = widget;
			m_Field = CastWidget<global::UnityEngine.Rendering.DebugUI.Container>();
			m_Container = GetComponent<DebugUIHandlerContainer>();
			if (m_Field.hideDisplayName)
			{
				header.gameObject.SetActive(value: false);
				return;
			}
			global::UnityEngine.Rendering.DebugUI.Container field = m_Field;
			nameLabel.text = field.displayName;
		}

		public override bool OnSelection(bool fromNext, DebugUIHandlerWidget previous)
		{
			if (!fromNext)
			{
				if (m_Container.IsDirectChild(previous))
				{
					return false;
				}
				DebugUIHandlerWidget lastItem = m_Container.GetLastItem();
				global::UnityEngine.Rendering.DebugManager.instance.ChangeSelection(lastItem, fromNext: false);
				return true;
			}
			return false;
		}

		public override DebugUIHandlerWidget Next()
		{
			if (!(m_Container == null))
			{
				DebugUIHandlerWidget firstItem = m_Container.GetFirstItem();
				if (firstItem == null)
				{
					return base.Next();
				}
				return firstItem;
			}
			return base.Next();
		}
	}
}
