using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	public class CharacterProfileUnitBaseView : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage _unitBaseImage;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _unitText;

		public void Setup(MasterGameCharacter gameCharacter)
		{
			global::UnityEngine.Color unitColor = UnitUtility.GetUnitColor(gameCharacter.UnitType);
			_unitBaseImage.color = unitColor;
			string unitNameForProfile = UnitUtility.GetUnitNameForProfile(gameCharacter.UnitType);
			_unitText.SetText(unitNameForProfile);
			UnitType unitType = gameCharacter.UnitType;
			global::Sekai.UI.CustomTextMesh unitText = _unitText;
			global::UnityEngine.Color fONT_COLOR_DGR_ALPHA_ = ColorUtility.FONT_COLOR_DGR_ALPHA_50;
			global::UnityEngine.Color fONT_COLOR_WHITE_ALPHA_ = ColorUtility.FONT_COLOR_WHITE_ALPHA_30;
			unitText.color = ((unitType != UnitType.piapro) ? fONT_COLOR_WHITE_ALPHA_ : fONT_COLOR_DGR_ALPHA_);
		}
	}
}
