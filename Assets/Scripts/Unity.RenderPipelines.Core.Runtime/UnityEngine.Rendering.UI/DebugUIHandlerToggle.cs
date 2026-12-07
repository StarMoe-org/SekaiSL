using UnityEngine.UI;

namespace UnityEngine.Rendering.UI
{
	public class DebugUIHandlerToggle : DebugUIHandlerWidget
	{
		public global::UnityEngine.UI.Text nameLabel;

		public global::UnityEngine.UI.Toggle valueToggle;

		public global::UnityEngine.UI.Image checkmarkImage;

		protected internal global::UnityEngine.Rendering.DebugUI.BoolField m_Field;

		internal override void SetWidget(global::UnityEngine.Rendering.DebugUI.Widget widget)
		{
			m_Widget = widget;
			m_Field = CastWidget<global::UnityEngine.Rendering.DebugUI.BoolField>();
			global::UnityEngine.Rendering.DebugUI.BoolField field = m_Field;
			nameLabel.text = field.displayName;
			UpdateValueLabel();
			valueToggle.onValueChanged.AddListener(OnToggleValueChanged);
		}

		private void OnToggleValueChanged(bool value)
		{
			m_Field.SetValue(value);
		}

		public override bool OnSelection(bool fromNext, DebugUIHandlerWidget previous)
		{
			nameLabel.color = colorSelected;
			checkmarkImage.color = colorSelected;
			return true;
		}

		public override void OnDeselection()
		{
			nameLabel.color = colorDefault;
			checkmarkImage.color = colorDefault;
		}

		public override void OnAction()
		{
			bool value = m_Field.GetValue();
			m_Field.SetValue(!value);
			UpdateValueLabel();
		}

		protected internal virtual void UpdateValueLabel()
		{
			if (valueToggle != null)
			{
				global::UnityEngine.Rendering.DebugUI.BoolField field = m_Field;
				valueToggle.isOn = field.GetValue();
			}
		}
	}
}
