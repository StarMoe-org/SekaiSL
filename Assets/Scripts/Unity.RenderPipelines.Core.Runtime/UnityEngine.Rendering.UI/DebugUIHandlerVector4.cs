using UnityEngine.UI;

namespace UnityEngine.Rendering.UI
{
	public class DebugUIHandlerVector4 : DebugUIHandlerWidget
	{
		public global::UnityEngine.UI.Text nameLabel;

		public UIFoldout valueToggle;

		public DebugUIHandlerIndirectFloatField fieldX;

		public DebugUIHandlerIndirectFloatField fieldY;

		public DebugUIHandlerIndirectFloatField fieldZ;

		public DebugUIHandlerIndirectFloatField fieldW;

		private global::UnityEngine.Rendering.DebugUI.Vector4Field m_Field;

		private DebugUIHandlerContainer m_Container;

		internal override void SetWidget(global::UnityEngine.Rendering.DebugUI.Widget widget)
		{
			m_Widget = widget;
			m_Field = CastWidget<global::UnityEngine.Rendering.DebugUI.Vector4Field>();
			m_Container = GetComponent<DebugUIHandlerContainer>();
			global::UnityEngine.Rendering.DebugUI.Vector4Field field = m_Field;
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
			fieldY.nextUIHandler = fieldZ;
			SetupSettings(fieldY);
			fieldZ.getter = () => m_Field.GetValue().z;
			fieldZ.setter = (float x) =>
			{
				SetValue(x, x: false, y: false, z: true);
			};
			fieldZ.previousUIHandler = fieldY;
			fieldZ.nextUIHandler = fieldW;
			SetupSettings(fieldZ);
			fieldW.getter = () => m_Field.GetValue().w;
			fieldW.setter = (float x) =>
			{
				SetValue(x, x: false, y: false, z: false, w: true);
			};
			fieldW.previousUIHandler = fieldZ;
			SetupSettings(fieldW);
		}

		private void SetValue(float v, bool x = false, bool y = false, bool z = false, bool w = false)
		{
			global::UnityEngine.Vector4 value = m_Field.GetValue();
			m_Field.SetValue(new global::UnityEngine.Vector4
			{
				x = ((!x) ? value.x : v),
				y = ((!y) ? value.y : v),
				z = ((!z) ? value.z : v),
				w = ((!w) ? value.w : v)
			});
		}

		private void SetupSettings(DebugUIHandlerIndirectFloatField field)
		{
			field.parentUIHandler = this;
			field.incStepGetter = () => m_Field.incStep;
			field.incStepMultGetter = () => m_Field.incStepMult;
			field.decimalsGetter = () => m_Field.decimals;
			field.Init();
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
