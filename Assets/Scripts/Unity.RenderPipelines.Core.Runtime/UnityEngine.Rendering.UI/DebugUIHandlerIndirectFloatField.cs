using System;
using UnityEngine.UI;

namespace UnityEngine.Rendering.UI
{
	public class DebugUIHandlerIndirectFloatField : DebugUIHandlerWidget
	{
		public global::UnityEngine.UI.Text nameLabel;

		public global::UnityEngine.UI.Text valueLabel;

		public global::System.Func<float> getter;

		public global::System.Action<float> setter;

		public global::System.Func<float> incStepGetter;

		public global::System.Func<float> incStepMultGetter;

		public global::System.Func<float> decimalsGetter;

		public void Init()
		{
			UpdateValueLabel();
		}

		public override bool OnSelection(bool fromNext, DebugUIHandlerWidget previous)
		{
			nameLabel.color = colorSelected;
			valueLabel.color = colorSelected;
			return true;
		}

		public override void OnDeselection()
		{
			nameLabel.color = colorDefault;
			valueLabel.color = colorDefault;
		}

		public override void OnIncrement(bool fast)
		{
			ChangeValue(fast, 1f);
		}

		public override void OnDecrement(bool fast)
		{
			ChangeValue(fast, -1f);
		}

		private void ChangeValue(bool fast, float multiplier)
		{
			float num = getter();
			float num2 = incStepGetter();
			float num3 = (fast ? incStepMultGetter() : 1f);
			setter(num + num2 * num3 * multiplier);
			UpdateValueLabel();
		}

		internal void UpdateValueLabel()
		{
			if (valueLabel != null)
			{
				global::System.Func<float> func = getter;
				valueLabel.text = func().ToString("N" + decimalsGetter());
			}
		}
	}
}
