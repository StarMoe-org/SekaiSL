using UnityEngine.UI;

namespace UnityEngine.Rendering.UI
{
	public class DebugUIHandlerUIntField : DebugUIHandlerWidget
	{
		public global::UnityEngine.UI.Text nameLabel;

		public global::UnityEngine.UI.Text valueLabel;

		private global::UnityEngine.Rendering.DebugUI.UIntField m_Field;

		internal override void SetWidget(global::UnityEngine.Rendering.DebugUI.Widget widget)
		{
			m_Widget = widget;
			m_Field = CastWidget<global::UnityEngine.Rendering.DebugUI.UIntField>();
			global::UnityEngine.Rendering.DebugUI.UIntField field = m_Field;
			nameLabel.text = field.displayName;
			UpdateValueLabel();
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

		public override void OnIncrement(bool fast)
		{
			ChangeValue(fast, 1);
		}

		public override void OnDecrement(bool fast)
		{
			ChangeValue(fast, -1);
		}

		private void ChangeValue(bool fast, int multiplier)
		{
			uint value = m_Field.GetValue();
			if ((uint)multiplier >> 31 << 31 == 0 || value != 0)
			{
				global::UnityEngine.Rendering.DebugUI.UIntField field = m_Field;
				field.SetValue(value + (uint)((int)field.incStep * multiplier * (int)((!fast) ? 1 : field.intStepMult)));
				UpdateValueLabel();
			}
		}

		private void UpdateValueLabel()
		{
			if (valueLabel != null)
			{
				global::UnityEngine.Rendering.DebugUI.UIntField field = m_Field;
				valueLabel.text = field.GetValue().ToString("N0");
			}
		}
	}
}
