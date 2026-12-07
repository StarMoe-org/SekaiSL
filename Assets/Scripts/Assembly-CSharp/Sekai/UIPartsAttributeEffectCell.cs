using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	public class UIPartsAttributeEffectCell : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private UIPartsAttributeIcon icon;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh effectText;

		public void Setup(CardAttributeType type, double effect)
		{
			icon.Setup(type);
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
