using System;
using System.Collections.Generic;
using UnityEngine.UI;

namespace UnityEngine.Rendering.UI
{
	public class DebugUIHandlerBitField : DebugUIHandlerWidget
	{
		public global::UnityEngine.UI.Text nameLabel;

		public UIFoldout valueToggle;

		public global::System.Collections.Generic.List<global::UnityEngine.Rendering.UI.DebugUIHandlerIndirectToggle> toggles;

		private global::UnityEngine.Rendering.DebugUI.BitField m_Field;

		private DebugUIHandlerContainer m_Container;

		internal override void SetWidget(global::UnityEngine.Rendering.DebugUI.Widget widget)
		{
			m_Widget = widget;
			m_Field = CastWidget<global::UnityEngine.Rendering.DebugUI.BitField>();
			m_Container = GetComponent<DebugUIHandlerContainer>();
			global::UnityEngine.Rendering.DebugUI.BitField field = m_Field;
			nameLabel.text = field.displayName;
			global::UnityEngine.GUIContent[] enumNames = m_Field.enumNames;
			int num = enumNames.Length;
			int num2;
			global::System.Collections.Generic.List<global::UnityEngine.Rendering.UI.DebugUIHandlerIndirectToggle> list;
			if (num < 1)
			{
				num2 = 0;
				list = toggles;
			}
			else
			{
				long num3 = 0L;
				uint num4 = (uint)num;
				num2 = 0;
				while (true)
				{
					if ((uint)num3 >= num4)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					global::System.Collections.Generic.List<global::UnityEngine.Rendering.UI.DebugUIHandlerIndirectToggle> list2 = toggles;
					if (num2 < list2.Count)
					{
						global::UnityEngine.GUIContent gUIContent = enumNames[(nint)num3];
						DebugUIHandlerIndirectToggle debugUIHandlerIndirectToggle = list2[num2];
						debugUIHandlerIndirectToggle.getter = GetValue;
						debugUIHandlerIndirectToggle.setter = SetValue;
						debugUIHandlerIndirectToggle.nextUIHandler = ((num2 >= m_Field.enumNames.Length + -1) ? null : toggles[num2 + 1]);
						debugUIHandlerIndirectToggle.previousUIHandler = ((num2 < 1) ? null : toggles[num2 + -1]);
						debugUIHandlerIndirectToggle.parentUIHandler = this;
						debugUIHandlerIndirectToggle.index = num2;
						debugUIHandlerIndirectToggle.nameLabel.text = gUIContent.text;
						debugUIHandlerIndirectToggle.Init();
						num2++;
					}
					int num5 = enumNames.Length;
					if (num3 + 1L >= num5)
					{
						break;
					}
					num3++;
					num4 = (uint)num5;
				}
				list = toggles;
			}
			while (num2 < list.Count)
			{
				global::UnityEngine.Rendering.CoreUtils.Destroy(list[num2].gameObject);
				toggles[num2] = null;
				list = toggles;
				num2++;
			}
		}

		private bool GetValue(int index)
		{
			if (index != 0)
			{
				return (((uint)global::System.Convert.ToInt32(m_Field.GetValue()) >> index + 31) & 1) != 0;
			}
			return false;
		}

		private void SetValue(int index, bool value)
		{
			if (index == 0)
			{
				global::UnityEngine.Rendering.DebugUI.BitField field = m_Field;
				field.SetValue(global::System.Enum.ToObject(field.enumType, 0));
				{
					foreach (DebugUIHandlerIndirectToggle toggle in toggles)
					{
						if (toggle is not null && toggle.getter != null)
						{
							toggle.UpdateValueLabel();
						}
					}
					return;
				}
			}
			int num = global::System.Convert.ToInt32(m_Field.GetValue());
			global::UnityEngine.Rendering.DebugUI.BitField field2 = m_Field;
			int num2 = field2.enumValues[index];
			field2.SetValue(global::System.Enum.ToObject(field2.enumType, (!value) ? (num & ~num2) : (num2 | num)));
		}

		public override bool OnSelection(bool fromNext, DebugUIHandlerWidget previous)
		{
			if (!fromNext)
			{
				if (!valueToggle.isOn)
				{
					nameLabel.color = colorSelected;
				}
				else if (m_Container.IsDirectChild(previous))
				{
					nameLabel.color = colorSelected;
				}
				else
				{
					DebugUIHandlerWidget lastItem = m_Container.GetLastItem();
					global::UnityEngine.Rendering.DebugManager.instance.ChangeSelection(lastItem, fromNext: false);
				}
			}
			else
			{
				nameLabel.color = colorSelected;
			}
			return true;
		}

		public override void OnDeselection()
		{
			nameLabel.color = colorDefault;
		}

		public override void OnIncrement(bool fast)
		{
			valueToggle.isOn = true;
		}

		public override void OnDecrement(bool fast)
		{
			valueToggle.isOn = false;
		}

		public override void OnAction()
		{
			UIFoldout uIFoldout = valueToggle;
			uIFoldout.isOn = !uIFoldout.isOn;
		}

		public override DebugUIHandlerWidget Next()
		{
			if (valueToggle.isOn)
			{
				if (m_Container == null)
				{
					return base.Next();
				}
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
