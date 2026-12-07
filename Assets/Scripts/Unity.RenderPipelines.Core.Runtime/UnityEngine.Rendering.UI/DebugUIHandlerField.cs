using UnityEngine.UI;

namespace UnityEngine.Rendering.UI
{
	public abstract class DebugUIHandlerField<T> : DebugUIHandlerWidget where T : global::UnityEngine.Rendering.DebugUI.Widget
	{
		public global::UnityEngine.UI.Text nextButtonText;

		public global::UnityEngine.UI.Text previousButtonText;

		public global::UnityEngine.UI.Text nameLabel;

		public global::UnityEngine.UI.Text valueLabel;

		protected internal T m_Field;

		internal override void SetWidget(global::UnityEngine.Rendering.DebugUI.Widget widget)
		{
			m_Widget = widget;
			m_Field = CastWidget<T>();
			T field = m_Field;
			nameLabel.text = field.displayName;
			UpdateValueLabel();
		}

		public override bool OnSelection(bool fromNext, DebugUIHandlerWidget previous)
		{
			if (nextButtonText != null)
			{
				nextButtonText.color = colorSelected;
			}
			if (previousButtonText != null)
			{
				previousButtonText.color = colorSelected;
			}
			nameLabel.color = colorSelected;
			valueLabel.color = colorSelected;
			return true;
		}

		public override void OnDeselection()
		{
			if (nextButtonText != null)
			{
				nextButtonText.color = colorDefault;
			}
			if (previousButtonText != null)
			{
				previousButtonText.color = colorDefault;
			}
			nameLabel.color = colorDefault;
			valueLabel.color = colorDefault;
		}

		public override void OnAction()
		{
			OnIncrement(fast: false);
		}

		public abstract void UpdateValueLabel();

		protected void SetLabelText(string text)
		{
			string text2 = ((text.Length >= 27) ? (text.Substring(0, 23) + "...") : text);
			valueLabel.text = text2;
		}
	}
}
