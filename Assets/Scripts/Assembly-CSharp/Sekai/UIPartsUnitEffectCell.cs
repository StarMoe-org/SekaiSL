using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	public class UIPartsUnitEffectCell : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private UIPartsLogoThumbnail logo;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh effectText;

		public void Setup(UnitType type, double effect)
		{
			logo.Setup(type, LogoThumbnailSize.SmailOutline);
			SetEffectText(effect);
		}

		public void Setup(double effect)
		{
			SetEffectText(effect);
		}

		private void SetEffectText(double effect)
		{
			global::Sekai.UI.CustomTextMesh customTextMesh = effectText;
			object[] array = new object[1];
			object obj = effect;
			if (obj != null)
			{
				array[0] = obj;
				customTextMesh.SetWordingText((!(effect > 0.0)) ? "WORD_PERCENT_VALUE" : "FORMAT_ADD_PARAM", array);
			}
			else
			{
				array[0] = obj;
				customTextMesh.SetWordingText((!(effect > 0.0)) ? "WORD_PERCENT_VALUE" : "FORMAT_ADD_PARAM", array);
			}
		}
	}
}
