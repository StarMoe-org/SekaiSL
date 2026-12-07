using UnityEngine.UI;

namespace UnityEngine.Rendering.UI
{
	public class DebugUIHandlerFloatField : DebugUIHandlerWidget
	{
		public global::UnityEngine.UI.Text nameLabel;

		public global::UnityEngine.UI.Text valueLabel;

		private global::UnityEngine.Rendering.DebugUI.FloatField m_Field;

		internal override void SetWidget(global::UnityEngine.Rendering.DebugUI.Widget widget)
		{
			m_Widget = widget;
			m_Field = CastWidget<global::UnityEngine.Rendering.DebugUI.FloatField>();
			global::UnityEngine.Rendering.DebugUI.FloatField field = m_Field;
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
			ChangeValue(fast, 1f);
		}

		public override void OnDecrement(bool fast)
		{
			ChangeValue(fast, -1f);
		}

		private void ChangeValue(bool fast, float multiplier)
		{
			float value = m_Field.GetValue();
			global::UnityEngine.Rendering.DebugUI.FloatField field = m_Field;
			field.SetValue(value + field.incStep * (fast ? field.incStepMult : 1f) * multiplier);
			UpdateValueLabel();
		}

		private void UpdateValueLabel()
		{
			global::UnityEngine.Rendering.DebugUI.FloatField field = m_Field;
			valueLabel.text = field.GetValue().ToString("N" + m_Field.decimals);
		}
	}
}
