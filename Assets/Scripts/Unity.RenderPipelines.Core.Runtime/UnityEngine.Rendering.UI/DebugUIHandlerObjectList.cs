using System;

namespace UnityEngine.Rendering.UI
{
	public class DebugUIHandlerObjectList : DebugUIHandlerField<global::UnityEngine.Rendering.DebugUI.ObjectListField>
	{
		private int m_Index;

		internal override void SetWidget(global::UnityEngine.Rendering.DebugUI.Widget widget)
		{
			base.SetWidget(widget);
			m_Index = 0;
		}

		public override void OnIncrement(bool fast)
		{
			m_Index++;
			UpdateValueLabel();
		}

		public override void OnDecrement(bool fast)
		{
			m_Index += -1;
			UpdateValueLabel();
		}

		public override void UpdateValueLabel()
		{
			global::UnityEngine.Object[] value = m_Field.GetValue();
			string labelText;
			if (value == null)
			{
				labelText = "Empty";
			}
			else
			{
				int index = m_Index;
				int num = value.Length;
				if ((uint)(num + -1) >> 31 << 31 != 0)
				{
					throw new global::System.ArgumentException();
					return;
				}
				m_Index = ((index >= 0) ? ((index <= num + -1) ? index : (num + -1)) : 0);
				labelText = value[(index >= 0) ? ((index <= num + -1) ? index : (num + -1)) : 0].name;
			}
			SetLabelText(labelText);
		}
	}
}
