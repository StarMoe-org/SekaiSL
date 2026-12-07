using UnityEngine.UI;

namespace UnityEngine.Rendering.UI
{
	public class DebugUIHandlerButton : DebugUIHandlerWidget
	{
		public global::UnityEngine.UI.Text nameLabel;

		private global::UnityEngine.Rendering.DebugUI.Button m_Field;

		internal override void SetWidget(global::UnityEngine.Rendering.DebugUI.Widget widget)
		{
			m_Widget = widget;
			m_Field = CastWidget<global::UnityEngine.Rendering.DebugUI.Button>();
			global::UnityEngine.Rendering.DebugUI.Button field = m_Field;
			nameLabel.text = field.displayName;
		}

		public override bool OnSelection(bool fromNext, DebugUIHandlerWidget previous)
		{
			nameLabel.color = colorSelected;
			return true;
		}

		public override void OnDeselection()
		{
			nameLabel.color = colorDefault;
		}

		public override void OnAction()
		{
			m_Field.action?.Invoke();
		}
	}
}
