using UnityEngine;

namespace Sekai
{
	public class ExpCounter : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private UIPartsGaugeExp expGauge;

		public int LvNow { get; set; }

		public int LvMax { get; set; }

		public int ExpNeedNowLv { get; set; }

		public int ExpNeedNextLv { get; set; }

		public virtual void UpdateExp(int exp)
		{
			expGauge.Setup(expNeedNowLv: ExpNeedNowLv, expNeedNextLv: ExpNeedNextLv, lvNow: LvNow, lvMax: LvMax, afterTotalExp: exp);
		}
	}
}
