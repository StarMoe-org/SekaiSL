using System;
using UnityEngine.UI;

namespace UnityEngine.Rendering.UI
{
	public class DebugUIHandlerProgressBar : DebugUIHandlerWidget
	{
		public global::UnityEngine.UI.Text nameLabel;

		public global::UnityEngine.UI.Text valueLabel;

		public global::UnityEngine.RectTransform progressBarRect;

		private global::UnityEngine.Rendering.DebugUI.ProgressBarValue m_Value;

		private float m_Timer;

		protected override void OnEnable()
		{
			m_Timer = 0f;
		}

		internal override void SetWidget(global::UnityEngine.Rendering.DebugUI.Widget widget)
		{
			m_Widget = widget;
			m_Value = CastWidget<global::UnityEngine.Rendering.DebugUI.ProgressBarValue>();
			global::UnityEngine.Rendering.DebugUI.ProgressBarValue value = m_Value;
			nameLabel.text = value.displayName;
			UpdateValue();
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

		private void Update()
		{
			global::UnityEngine.Rendering.DebugUI.ProgressBarValue value = m_Value;
			float num = m_Timer;
			if (num >= value.refreshRate)
			{
				UpdateValue();
				global::UnityEngine.Rendering.DebugUI.ProgressBarValue value2 = m_Value;
				float timer = m_Timer;
				float refreshRate = value2.refreshRate;
				m_Timer = timer - refreshRate;
				num = timer - refreshRate;
			}
			m_Timer = num + global::UnityEngine.Time.deltaTime;
		}

		private void UpdateValue()
		{
			object value = m_Value.GetValue();
			if (value == null)
			{
				throw new global::System.NullReferenceException();
			}
			float num = (float)value;
			valueLabel.text = m_Value.FormatString(num);
			global::UnityEngine.Vector3 localScale = progressBarRect.localScale;
			progressBarRect.localScale = new global::UnityEngine.Vector3
			{
				x = num,
				y = localScale.y,
				z = localScale.z
			};
		}
	}
}
