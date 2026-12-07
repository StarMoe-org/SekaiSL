using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	public class BondsExpGauge : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private UIPartsGaugeExp progressGauge;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh numberText;

		public void Setup(int rank, int exp)
		{
			int needsLvUpExp = LevelUtility.GetNeedsLvUpExp("bonds", rank);
			int needsLvUpExp2 = LevelUtility.GetNeedsLvUpExp("bonds", rank + 1);
			MasterLevel bondsRankMax = BondsUtility.GetBondsRankMax();
			global::Sekai.UI.CustomTextMesh customTextMesh = numberText;
			int lvNow = rank;
			customTextMesh.SetText(lvNow.ToString());
			progressGauge.Setup(lvNow, bondsRankMax.level, needsLvUpExp + exp, needsLvUpExp, needsLvUpExp2, "MSG_REST_VALUE");
		}
	}
}
