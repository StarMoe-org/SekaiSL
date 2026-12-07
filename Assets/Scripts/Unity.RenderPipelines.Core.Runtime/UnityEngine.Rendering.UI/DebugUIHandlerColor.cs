using UnityEngine.UI;

namespace UnityEngine.Rendering.UI
{
	public class DebugUIHandlerColor : DebugUIHandlerWidget
	{
		public global::UnityEngine.UI.Text nameLabel;

		public UIFoldout valueToggle;

		public global::UnityEngine.UI.Image colorImage;

		public DebugUIHandlerIndirectFloatField fieldR;

		public DebugUIHandlerIndirectFloatField fieldG;

		public DebugUIHandlerIndirectFloatField fieldB;

		public DebugUIHandlerIndirectFloatField fieldA;

		private global::UnityEngine.Rendering.DebugUI.ColorField m_Field;

		private DebugUIHandlerContainer m_Container;

		internal override void SetWidget(global::UnityEngine.Rendering.DebugUI.Widget widget)
		{
			m_Widget = widget;
			m_Field = CastWidget<global::UnityEngine.Rendering.DebugUI.ColorField>();
			m_Container = GetComponent<DebugUIHandlerContainer>();
			global::UnityEngine.Rendering.DebugUI.ColorField field = m_Field;
			nameLabel.text = field.displayName;
			fieldR.getter = () => m_Field.GetValue().r;
			fieldR.setter = (float x) =>
			{
				SetValue(x, r: true);
			};
			fieldR.nextUIHandler = fieldG;
			SetupSettings(fieldR);
			fieldG.getter = () => m_Field.GetValue().g;
			fieldG.setter = (float x) =>
			{
				SetValue(x, r: false, g: true);
			};
			fieldG.previousUIHandler = fieldR;
			fieldG.nextUIHandler = fieldB;
			SetupSettings(fieldG);
			fieldB.getter = () => m_Field.GetValue().b;
			fieldB.setter = (float x) =>
			{
				SetValue(x, r: false, g: false, b: true);
			};
			fieldB.previousUIHandler = fieldG;
			bool showAlpha = m_Field.showAlpha;
			fieldB.nextUIHandler = ((!showAlpha) ? null : fieldA);
			SetupSettings(fieldB);
			fieldA.gameObject.SetActive(m_Field.showAlpha);
			fieldA.getter = () => m_Field.GetValue().a;
			fieldA.setter = (float x) =>
			{
				SetValue(x, r: false, g: false, b: false, a: true);
			};
			fieldA.previousUIHandler = fieldB;
			SetupSettings(fieldA);
			UpdateColor();
		}

		private void SetValue(float x, bool r = false, bool g = false, bool b = false, bool a = false)
		{
			global::UnityEngine.Color value = m_Field.GetValue();
			m_Field.SetValue(new global::UnityEngine.Color
			{
				r = ((!r) ? value.r : x),
				g = ((!g) ? value.g : x),
				b = ((!b) ? value.b : x),
				a = ((!a) ? value.a : x)
			});
			UpdateColor();
		}

		private void SetupSettings(DebugUIHandlerIndirectFloatField field)
		{
			field.parentUIHandler = this;
			field.incStepGetter = () => m_Field.incStep;
			field.incStepMultGetter = () => m_Field.incStepMult;
			field.decimalsGetter = () => m_Field.decimals;
			field.UpdateValueLabel();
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

		internal void UpdateColor()
		{
			if (colorImage != null)
			{
				global::UnityEngine.Rendering.DebugUI.ColorField field = m_Field;
				colorImage.color = field.GetValue();
			}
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
