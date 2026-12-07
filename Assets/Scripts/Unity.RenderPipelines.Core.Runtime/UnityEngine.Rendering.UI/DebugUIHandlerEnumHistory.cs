using System;
using System.Collections;
using UnityEngine.UI;

namespace UnityEngine.Rendering.UI
{
	public class DebugUIHandlerEnumHistory : DebugUIHandlerEnumField
	{
		private global::UnityEngine.UI.Text[] historyValues;

		private const float k_XOffset = 230f;

		internal override void SetWidget(global::UnityEngine.Rendering.DebugUI.Widget widget)
		{
			int num = ((widget != null) ? ((widget is global::UnityEngine.Rendering.DebugUI.HistoryEnumField) ? (widget as global::UnityEngine.Rendering.DebugUI.HistoryEnumField).historyDepth : 0) : 0);
			historyValues = new global::UnityEngine.UI.Text[num];
			if (num >= 1)
			{
				int num2 = 0;
				long num3 = 0L;
				while (true)
				{
					global::UnityEngine.UI.Text text = global::UnityEngine.Object.Instantiate(valueLabel, transform);
					global::UnityEngine.Vector3 position = text.transform.position;
					text.transform.position = new global::UnityEngine.Vector3
					{
						x = 230f / (float)num * (float)(num2 + 1) + position.x,
						y = position.y,
						z = position.z
					};
					global::UnityEngine.UI.Text component = text.GetComponent<global::UnityEngine.UI.Text>();
					component.color = new global::UnityEngine.Color
					{
						r = 110f / 255f,
						g = 110f / 255f,
						b = 110f / 255f,
						a = 1f
					};
					global::UnityEngine.UI.Text[] array = historyValues;
					object obj = component;
					if (((!array.GetType().GetElementType().IsInstanceOfType(obj)) ? null : obj) == null)
					{
						break;
					}
					array[(nint)num3] = component;
					if ((uint)num != num3 + 1L)
					{
						num2++;
						num3++;
						continue;
					}
					base.SetWidget(widget);
					return;
				}
				throw new global::System.ArrayTypeMismatchException();
			}
			base.SetWidget(widget);
		}

		public override void UpdateValueLabel()
		{
			int currentIndex = m_Field.currentIndex;
			global::UnityEngine.GUIContent gUIContent = m_Field.enumNames[currentIndex & ~((int)((uint)currentIndex >> 31 << 31) >> 31)];
			valueLabel.text = gUIContent.text;
			global::UnityEngine.Rendering.DebugUI.EnumField field = m_Field;
			if (field != null && field is global::UnityEngine.Rendering.DebugUI.HistoryEnumField)
			{
				global::UnityEngine.Rendering.DebugUI.HistoryEnumField historyEnumField = field as global::UnityEngine.Rendering.DebugUI.HistoryEnumField;
				int historyDepth = historyEnumField.historyDepth;
				if (historyDepth >= 1)
				{
					long num = 0L;
					int num2 = 0;
					while (true)
					{
						global::UnityEngine.UI.Text[] array = historyValues;
						if (num < array.Length && array[(nint)num] != null)
						{
							historyValues[(nint)num].text = historyEnumField.enumNames[historyEnumField.GetHistoryValue(num2)].text;
						}
						if ((uint)historyDepth == num + 1L)
						{
							break;
						}
						num++;
						num2++;
					}
				}
			}
			if (isActiveAndEnabled)
			{
				StartCoroutine(RefreshAfterSanitization());
			}
		}

		private global::System.Collections.IEnumerator RefreshAfterSanitization()
		{
			yield return null;
			global::UnityEngine.Rendering.DebugUI.EnumField field = m_Field;
			field.currentIndex = field.getIndex();
			global::UnityEngine.Rendering.DebugUI.EnumField field2 = m_Field;
			valueLabel.text = field2.enumNames[field2.currentIndex].text;
		}
	}
}
