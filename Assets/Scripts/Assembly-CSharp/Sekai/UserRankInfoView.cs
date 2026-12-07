using Beebyte.Obfuscator;
using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	public class UserRankInfoView : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Vector2 defaultRankInfoPos = global::UnityEngine.Vector2.zero;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Vector2 svlRankInfoPos = global::UnityEngine.Vector2.zero;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.RectTransform rankInfo;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomText rankText;

		[global::UnityEngine.SerializeField]
		private UIPartsGaugeExp rankExpGauge;

		[global::Beebyte.Obfuscator.SkipAttribute]
		public void Refresh(GetUserProfileResponse response, bool isSvl)
		{
			global::UnityEngine.RectTransform rectTransform = rankInfo;
			global::UnityEngine.Vector2 vector = svlRankInfoPos;
			global::UnityEngine.Vector2 vector2 = defaultRankInfoPos;
			rectTransform.anchoredPosition = ((!isSvl) ? vector2 : vector);
			UserGamedata userGamedata = response.user.userGamedata;
			int rank = userGamedata.rank;
			int totalExp = userGamedata.totalExp;
			rankText.text = rank.ToString();
			int lvMax = LevelUtility.GetLvMax("user");
			rankExpGauge.Setup(expNeedNowLv: LevelUtility.GetNeedsLvUpExp("user", rank), expNeedNextLv: LevelUtility.GetNeedsLvUpExp("user", (rank + 1 < 1) ? 1 : ((rank + 1 <= lvMax) ? (rank + 1) : lvMax)), lvNow: rank, lvMax: lvMax, afterTotalExp: totalExp);
		}

		[global::Beebyte.Obfuscator.SkipAttribute]
		public void Refresh(GetAnotherProfileResponse response, bool isSvl)
		{
			global::UnityEngine.RectTransform rectTransform = rankInfo;
			global::UnityEngine.Vector2 vector = svlRankInfoPos;
			global::UnityEngine.Vector2 vector2 = defaultRankInfoPos;
			rectTransform.anchoredPosition = ((!isSvl) ? vector2 : vector);
			int rank = response.user.rank;
			rankText.text = rank.ToString();
			int lvMax = LevelUtility.GetLvMax("user");
			rankExpGauge.Setup(expNeedNowLv: LevelUtility.GetNeedsLvUpExp("user", rank), expNeedNextLv: LevelUtility.GetNeedsLvUpExp("user", (rank + 1 < 1) ? 1 : ((rank + 1 <= lvMax) ? (rank + 1) : lvMax)), lvNow: rank, lvMax: lvMax, afterTotalExp: 0);
		}
	}
}
