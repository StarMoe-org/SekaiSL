using UnityEngine.UI;

namespace UnityEngine.Rendering.UI
{
	public class DebugUIHandlerVector2 : DebugUIHandlerWidget
	{
		public global::UnityEngine.UI.Text nameLabel;

		public UIFoldout valueToggle;

		public DebugUIHandlerIndirectFloatField fieldX;

		public DebugUIHandlerIndirectFloatField fieldY;

		private global::UnityEngine.Rendering.DebugUI.Vector2Field m_Field;

		private DebugUIHandlerContainer m_Container;

		internal override void SetWidget(global::UnityEngine.Rendering.DebugUI.Widget widget)
		{
			m_Widget = widget;
			m_Field = CastWidget<global::UnityEngine.Rendering.DebugUI.Vector2Field>();
			m_Container = GetComponent<DebugUIHandlerContainer>();
			global::UnityEngine.Rendering.DebugUI.Vector2Field field = m_Field;
			nameLabel.text = field.displayName;
			fieldX.getter = () => m_Field.GetValue().x;
			fieldX.setter = (float x) =>
			{
				SetValue(x, x: true);
			};
			fieldX.nextUIHandler = fieldY;
			SetupSettings(fieldX);
			fieldY.getter = () => m_Field.GetValue().y;
			fieldY.setter = (float x) =>
			{
				SetValue(x, x: false, y: true);
			};
			fieldY.previousUIHandler = fieldX;
			SetupSettings(fieldY);
		}

		private void SetValue(float v, bool x = false, bool y = false)
		{
			global::UnityEngine.Vector2 value = m_Field.GetValue();
			m_Field.SetValue(new global::UnityEngine.Vector2
			{
				x = ((!x) ? value.x : v),
				y = ((!y) ? value.y : v)
			});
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
