using System;
using UnityEngine.UI;

namespace UnityEngine.Rendering.UI
{
	public class DebugUIHandlerValueTuple : DebugUIHandlerWidget
	{
		public global::UnityEngine.UI.Text nameLabel;

		public global::UnityEngine.UI.Text valueLabel;

		protected internal global::UnityEngine.Rendering.DebugUI.ValueTuple m_Field;

		protected internal global::UnityEngine.UI.Text[] valueElements;

		private const float k_XOffset = 230f;

		private float m_Timer;

		private static readonly global::UnityEngine.Color k_ZeroColor = new global::UnityEngine.Color
		{
			r = 0.5f,
			g = 0.5f,
			b = 0.5f,
			a = 1f
		};

		protected override void OnEnable()
		{
			m_Timer = 0f;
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

		internal override void SetWidget(global::UnityEngine.Rendering.DebugUI.Widget widget)
		{
			m_Widget = widget;
			m_Field = CastWidget<global::UnityEngine.Rendering.DebugUI.ValueTuple>();
			global::UnityEngine.Rendering.DebugUI.ValueTuple field = m_Field;
			nameLabel.text = field.displayName;
			int numElements = m_Field.numElements;
			valueElements = new global::UnityEngine.UI.Text[numElements];
			global::UnityEngine.UI.Text[] array = valueElements;
			if (array == null)
			{
				throw new global::System.NullReferenceException();
			}
			global::UnityEngine.UI.Text text = valueLabel;
			if (text is not null)
			{
				object obj = text;
				if (((!array.GetType().GetElementType().IsInstanceOfType(obj)) ? null : obj) == null)
				{
					throw new global::System.ArrayTypeMismatchException();
				}
			}
			array[0] = text;
			if (numElements < 2)
			{
				return;
			}
			int num = 0;
			long num2 = 0L;
			while (true)
			{
				global::UnityEngine.GameObject gameObject = global::UnityEngine.Object.Instantiate(valueLabel.gameObject, base.transform);
				gameObject.AddComponent<global::UnityEngine.UI.LayoutElement>().ignoreLayout = true;
				global::UnityEngine.Transform transform = gameObject.transform;
				global::UnityEngine.Transform transform2 = nameLabel.transform;
				global::UnityEngine.RectTransform rectTransform;
				if (transform2 is not null)
				{
					rectTransform = transform2 as global::UnityEngine.RectTransform;
					if (transform is null)
					{
						throw new global::System.NullReferenceException();
					}
				}
				else
				{
					if (transform is null)
					{
						throw new global::System.NullReferenceException();
					}
					rectTransform = null;
				}
				(transform as global::UnityEngine.RectTransform).anchorMin = new global::UnityEngine.Vector2
				{
					y = 1f
				};
				((global::UnityEngine.RectTransform)transform).anchorMax = new global::UnityEngine.Vector2
				{
					y = 1f
				};
				((global::UnityEngine.RectTransform)transform).sizeDelta = new global::UnityEngine.Vector2
				{
					x = 100f,
					y = 26f
				};
				global::UnityEngine.Vector2 anchoredPosition = rectTransform.anchoredPosition;
				((global::UnityEngine.RectTransform)transform).anchoredPosition = new global::UnityEngine.Vector2
				{
					x = 230f / (float)numElements * (float)(num + 2) + 200f + anchoredPosition.x,
					y = anchoredPosition.y
				};
				((global::UnityEngine.RectTransform)transform).pivot = new global::UnityEngine.Vector2
				{
					y = 1f
				};
				global::UnityEngine.UI.Text[] array2 = valueElements;
				global::UnityEngine.UI.Text component = gameObject.GetComponent<global::UnityEngine.UI.Text>();
				if (array2 == null)
				{
					throw new global::System.NullReferenceException();
				}
				if (component is not null)
				{
					object obj2 = component;
					if (((!array2.GetType().GetElementType().IsInstanceOfType(obj2)) ? null : obj2) == null)
					{
						throw new global::System.ArrayTypeMismatchException();
					}
				}
				array2[(nint)(num2 + 1L)] = component;
				if ((uint)numElements + -1L == num2 + 1L)
				{
					break;
				}
				num++;
				num2++;
			}
		}

		internal virtual void UpdateValueLabels()
		{
			global::UnityEngine.Rendering.DebugUI.ValueTuple field = m_Field;
			long num = 4L;
			while (true)
			{
				if (num + -4L >= field.numElements)
				{
					return;
				}
				global::UnityEngine.UI.Text[] array = valueElements;
				if (num + -4L < array.Length && array[(nint)(num + -4L)] != null)
				{
					object value = m_Field.values[(nint)(num + -4L)].GetValue();
					global::UnityEngine.UI.Text[] array2 = valueElements;
					if ((uint)(num + -4L) >= (uint)array2.Length)
					{
						break;
					}
					global::UnityEngine.Rendering.DebugUI.Value value2 = m_Field.values[(nint)(num + -4L)];
					array2[(nint)(num + -4L)].text = value2.FormatString(value);
					if (value != null && value is float)
					{
						global::UnityEngine.UI.Text text = valueElements[(nint)(num + -4L)];
						if ((float)value == 0f)
						{
							text.color = k_ZeroColor;
						}
						else
						{
							text.color = colorDefault;
						}
					}
				}
				field = m_Field;
				num++;
			}
			throw new global::System.IndexOutOfRangeException();
		}

		private void Update()
		{
			global::UnityEngine.Rendering.DebugUI.ValueTuple field = m_Field;
			if (field != null)
			{
				if (!(m_Timer >= field.refreshRate))
				{
					m_Timer += global::UnityEngine.Time.deltaTime;
					return;
				}
				UpdateValueLabels();
				global::UnityEngine.Rendering.DebugUI.ValueTuple field2 = m_Field;
				m_Timer -= field2.refreshRate;
			}
			m_Timer += global::UnityEngine.Time.deltaTime;
		}
	}
}
