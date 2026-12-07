using UnityEngine.UI;

namespace UnityEngine.Rendering.UI
{
	public class DebugUIHandlerObject : DebugUIHandlerWidget
	{
		public global::UnityEngine.UI.Text nameLabel;

		public global::UnityEngine.UI.Text valueLabel;

		internal override void SetWidget(global::UnityEngine.Rendering.DebugUI.Widget widget)
		{
			m_Widget = widget;
			global::UnityEngine.Rendering.DebugUI.ObjectField objectField = CastWidget<global::UnityEngine.Rendering.DebugUI.ObjectField>();
			nameLabel.text = objectField.displayName;
			valueLabel.text = objectField.GetValue().name;
		}

		public override bool OnSelection(bool fromNext, DebugUIHandlerWidget previous)
		{
			nameLabel.color = colorSelected;
			valueLabel.color = colorSelected;
			return true;
		}

		public override void OnDeselection()
		{
			nameLabel.color = colorDefault;
			valueLabel.color = colorDefault;
		}
	}
}
