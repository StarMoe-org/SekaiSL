using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	public class ProgressReleaseConditionsDialog : SubWindowDialog
	{
		[global::UnityEngine.SerializeField]
		protected global::Sekai.UI.CustomTextMesh conditionsText;

		[global::UnityEngine.SerializeField]
		protected global::Sekai.UI.CustomTextMesh progressText;

		[global::UnityEngine.SerializeField]
		protected UIPartsGauge progressBar;

		public void Setup(string conditions, int progressNow, int progressMax)
		{
			conditionsText.text = conditions;
			progressText.text = $"{progressNow}/{progressMax}";
			progressBar.Setup(progressNow, progressMax);
		}
	}
}
