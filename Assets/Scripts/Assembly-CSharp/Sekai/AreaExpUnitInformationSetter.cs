using System.Linq;
using CP;

namespace Sekai
{
	public class AreaExpUnitInformationSetter : UnitInformationSetter
	{
		public override void SetupCurrentStatus(UnitType unitType, UnitLogoLoader.Size logoSize = UnitLogoLoader.Size.S)
		{
			logoLoader.Load(unitType);
			if (unitType == UnitType.none)
			{
				return;
			}
			UserUnit unit = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.GetUnit(unitType.ToString());
			if (unit != null)
			{
				if (rankGauge != null)
				{
					int lvMax = LevelUtility.GetLvMax("unit");
					int rank = unit.rank;
					UIPartsGaugeExp uIPartsGaugeExp = rankGauge;
					int totalExp = unit.totalExp;
					int needsLvUpExp = LevelUtility.GetNeedsLvUpExp("unit", rank);
					int rank2 = unit.rank;
					uIPartsGaugeExp.Setup(rank, lvMax, totalExp, needsLvUpExp, LevelUtility.GetNeedsLvUpExp("unit", (rank2 + 1 < 1) ? 1 : ((rank2 + 1 <= lvMax) ? (rank2 + 1) : lvMax)));
				}
				if (rankText != null)
				{
					int fontSize = rankText.fontSize;
					rankText.text = string.Format("{0}{1}", WordingManager.Get("WORD_RANK"), unit.rank);
				}
			}
		}

		public void SetupStatus(UnitType unitType, int rank, int totalExp)
		{
			logoLoader.Load(unitType);
			if (unitType == UnitType.none || global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.GetUnit(unitType.ToString()) == null)
			{
				return;
			}
			if (rankGauge != null)
			{
				int lvMax = LevelUtility.GetLvMax("unit");
				rankGauge.Setup(rank, lvMax, totalExp, LevelUtility.GetNeedsLvUpExp("unit", rank), LevelUtility.GetNeedsLvUpExp("unit", (rank + 1 < 1) ? 1 : ((rank + 1 <= lvMax) ? (rank + 1) : lvMax)));
			}
			if (rankText != null)
			{
				int num = (from x in global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterLevel("unit")
					select x.level).FirstOrDefault();
				int fontSize = rankText.fontSize;
				rankText.text = string.Format("{0}<size=32>{1}</size>/{2}", WordingManager.Get("WORD_RANK"), rank, num);
			}
		}
	}
}
