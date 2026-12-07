using CP;
using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	public class UnitInformationSetter : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		protected UnitLogoLoader logoLoader;

		[global::UnityEngine.SerializeField]
		protected UIPartsGaugeExp rankGauge;

		[global::UnityEngine.SerializeField]
		protected global::Sekai.UI.CustomText rankText;

		protected float fontScale = 1.40625f;

		public virtual void SetupCurrentStatus(UnitType unitType, UnitLogoLoader.Size size = UnitLogoLoader.Size.S)
		{
			UnitLogoLoader unitLogoLoader = logoLoader;
			unitLogoLoader.UnitType = unitType;
			unitLogoLoader.LogoSize = size;
			unitLogoLoader.LogoShape = UnitLogoLoader.Shape.Outline;
			unitLogoLoader.LoadForRuntime();
			if (unitType != UnitType.none)
			{
				UserUnit unit = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.GetUnit(unitType.ToString());
				if (unit != null)
				{
					SetupRankGauge(unit);
					SetupRankText(unit);
				}
			}
		}

		private void SetupRankGauge(UserUnit userUnit)
		{
			if (!(rankGauge == null))
			{
				int lvMax = LevelUtility.GetLvMax("unit");
				int rank = userUnit.rank;
				UIPartsGaugeExp uIPartsGaugeExp = rankGauge;
				int totalExp = userUnit.totalExp;
				int needsLvUpExp = LevelUtility.GetNeedsLvUpExp("unit", rank);
				int rank2 = userUnit.rank;
				uIPartsGaugeExp.Setup(rank, lvMax, totalExp, needsLvUpExp, LevelUtility.GetNeedsLvUpExp("unit", (rank2 + 1 < 1) ? 1 : ((rank2 + 1 <= lvMax) ? (rank2 + 1) : lvMax)));
			}
		}

		private void SetupRankText(UserUnit userUnit)
		{
			if (!(rankText == null))
			{
				int fontSize = rankText.fontSize;
				float num = fontScale;
				global::Sekai.UI.CustomText customText = rankText;
				int num2;
				if (num * (float)fontSize == float.PositiveInfinity)
				{
					num2 = int.MinValue;
				}
				else
				{
					float num3 = num * (float)fontSize;
					num2 = ((num3 == num3) ? ((!(num3 < 2.1474836E+09f)) ? int.MaxValue : ((num3 > -2.1474836E+09f) ? ((int)num3) : int.MinValue)) : 0);
				}
				customText.text = $"<size={num2}>{userUnit.rank}</size>/{20}";
			}
		}
	}
}
