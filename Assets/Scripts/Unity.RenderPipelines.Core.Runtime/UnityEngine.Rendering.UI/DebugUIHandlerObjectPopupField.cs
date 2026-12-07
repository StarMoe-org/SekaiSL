using System;
using System.Collections.Generic;
using System.Linq;

namespace UnityEngine.Rendering.UI
{
	public class DebugUIHandlerObjectPopupField : DebugUIHandlerField<global::UnityEngine.Rendering.DebugUI.ObjectPopupField>
	{
		private int m_Index;

		internal override void SetWidget(global::UnityEngine.Rendering.DebugUI.Widget widget)
		{
			base.SetWidget(widget);
			m_Index = 0;
		}

		private void ChangeSelectedObject()
		{
			global::UnityEngine.Rendering.DebugUI.ObjectPopupField field = m_Field;
			if (field == null)
			{
				return;
			}
			global::System.Collections.Generic.IEnumerable<global::UnityEngine.Object> enumerable = field.getObjects();
			if (enumerable == null)
			{
				return;
			}
			global::UnityEngine.Object[] array = enumerable.ToArray();
			int num = array.Count();
			int num2 = m_Index;
			long num3;
			if (num2 < num)
			{
				if ((uint)num2 >> 31 << 31 == 0)
				{
					num3 = (uint)num2;
				}
				else
				{
					num2 = num + -1;
					num3 = (uint)(num + -1);
					m_Index = num2;
				}
			}
			else
			{
				num2 = 0;
				num3 = 0L;
				m_Index = num2;
			}
			if ((uint)num2 >= (uint)array.Length)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			m_Field.SetValue(array[(nint)num3]);
			UpdateValueLabel();
		}

		public override void OnIncrement(bool fast)
		{
			m_Index++;
			ChangeSelectedObject();
		}

		public override void OnDecrement(bool fast)
		{
			m_Index += -1;
			ChangeSelectedObject();
		}

		public override void UpdateValueLabel()
		{
			global::UnityEngine.Object value = m_Field.GetValue();
			SetLabelText((!(value != null)) ? "Empty" : value.name);
		}
	}
}
