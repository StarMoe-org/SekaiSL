using System;
using UnityEngine.UI;

namespace UnityEngine.Rendering.UI
{
	public class DebugUIHandlerIndirectToggle : DebugUIHandlerWidget
	{
		public global::UnityEngine.UI.Text nameLabel;

		public global::UnityEngine.UI.Toggle valueToggle;

		public global::UnityEngine.UI.Image checkmarkImage;

		public global::System.Func<int, bool> getter;

		public global::System.Action<int, bool> setter;

		internal int index;

		public void Init()
		{
			UpdateValueLabel();
			valueToggle.onValueChanged.AddListener(OnToggleValueChanged);
		}

		private void OnToggleValueChanged(bool value)
		{
			setter(index, value);
		}

		public override bool OnSelection(bool fromNext, DebugUIHandlerWidget previous)
		{
			nameLabel.color = colorSelected;
			checkmarkImage.color = colorSelected;
			return true;
		}

		public override void OnDeselection()
		{
			nameLabel.color = colorDefault;
			checkmarkImage.color = colorDefault;
		}

		public override void OnAction()
		{
			bool flag = getter(index);
			setter(index, !flag);
			UpdateValueLabel();
		}

		internal void UpdateValueLabel()
		{
			if (valueToggle != null)
			{
				global::System.Func<int, bool> func = getter;
				int arg = index;
				valueToggle.isOn = func(arg);
			}
		}
	}
}
