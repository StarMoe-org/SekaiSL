using System;
using System.Collections;
using UnityEngine.UI;

namespace UnityEngine.Rendering.UI
{
	public class DebugUIHandlerToggleHistory : DebugUIHandlerToggle
	{
		private global::UnityEngine.UI.Toggle[] historyToggles;

		private const float k_XOffset = 230f;

		internal override void SetWidget(global::UnityEngine.Rendering.DebugUI.Widget widget)
		{
			int num = ((widget != null) ? ((widget is global::UnityEngine.Rendering.DebugUI.HistoryBoolField) ? (widget as global::UnityEngine.Rendering.DebugUI.HistoryBoolField).historyDepth : 0) : 0);
			historyToggles = new global::UnityEngine.UI.Toggle[num];
			if (num >= 1)
			{
				int num2 = 0;
				long num3 = 0L;
				while (true)
				{
					global::UnityEngine.UI.Toggle toggle = global::UnityEngine.Object.Instantiate(valueToggle, transform);
					global::UnityEngine.Vector3 position = toggle.transform.position;
					toggle.transform.position = new global::UnityEngine.Vector3
					{
						x = 230f / (float)num * (float)(num2 + 1) + position.x,
						y = position.y,
						z = position.z
					};
					global::UnityEngine.UI.Image component = toggle.transform.GetChild(0).GetComponent<global::UnityEngine.UI.Image>();
					component.sprite = global::UnityEngine.Sprite.Create(global::UnityEngine.Texture2D.whiteTexture, pivot: global::UnityEngine.Vector2.zero, rect: new global::UnityEngine.Rect(-1f, -1f, 2f, 2f));
					component.color = new global::UnityEngine.Color
					{
						r = 50f / 255f,
						g = 50f / 255f,
						b = 50f / 255f,
						a = 120f / 255f
					};
					component.transform.GetChild(0).GetComponent<global::UnityEngine.UI.Image>().color = new global::UnityEngine.Color
					{
						r = 110f / 255f,
						g = 110f / 255f,
						b = 110f / 255f,
						a = 1f
					};
					global::UnityEngine.UI.Toggle[] array = historyToggles;
					global::UnityEngine.UI.Toggle component2 = toggle.GetComponent<global::UnityEngine.UI.Toggle>();
					if (array == null)
					{
						throw new global::System.NullReferenceException();
					}
					if (component2 is not null)
					{
						object obj = component2;
						if (((!array.GetType().GetElementType().IsInstanceOfType(obj)) ? null : obj) == null)
						{
							throw new global::System.ArrayTypeMismatchException();
						}
					}
					array[(nint)num3] = component2;
					if ((uint)num == num3 + 1L)
					{
						break;
					}
					num2++;
					num3++;
				}
				base.SetWidget(widget);
			}
			else
			{
				base.SetWidget(widget);
			}
		}

		protected internal override void UpdateValueLabel()
		{
			base.UpdateValueLabel();
			global::UnityEngine.Rendering.DebugUI.BoolField field = m_Field;
			if (field != null && field is global::UnityEngine.Rendering.DebugUI.HistoryBoolField)
			{
				global::UnityEngine.Rendering.DebugUI.HistoryBoolField historyBoolField = field as global::UnityEngine.Rendering.DebugUI.HistoryBoolField;
				int historyDepth = historyBoolField.historyDepth;
				if (historyDepth >= 1)
				{
					long num = 0L;
					int num2 = 0;
					while (true)
					{
						global::UnityEngine.UI.Toggle[] array = historyToggles;
						if (num < array.Length && array[(nint)num] != null)
						{
							historyToggles[(nint)num].isOn = historyBoolField.GetHistoryValue(num2);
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
			global::System.Func<bool> getter = m_Field.getter;
			valueToggle.isOn = getter();
		}
	}
}
