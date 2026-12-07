using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	public class ReleaseConditionsDialog : Common1ButtonDialog
	{
		[global::UnityEngine.SerializeField]
		protected new global::Sekai.UI.CustomText name;

		[global::UnityEngine.SerializeField]
		protected global::Sekai.UI.CustomText conditions;

		public void Setup(string nameText, string conditionsText)
		{
			name.text = nameText;
			conditions.text = conditionsText;
		}
	}
}
