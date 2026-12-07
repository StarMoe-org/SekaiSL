using Sekai.UI;
using UnityEngine;
using uPalette.Generated;

namespace Sekai
{
	public class AppendDifficultySelectButton : DifficultySelectButtonBase
	{
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject _coverObj;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _appendTitleText;

		protected override void OnSetupView(bool isEnabledSelectedDisplay)
		{
			_appendTitleText.color = PaletteUtility.GetColor(global::uPalette.Generated.ColorEntry.text_dbl);
			_coverObj.SetActive(!isEnabledSelectedDisplay);
		}

		public override void Disable()
		{
			base.Disable();
			_appendTitleText.color = ColorUtility.FONT_COLOR_DISABLE;
			_coverObj.SetActive(value: true);
		}
	}
}
