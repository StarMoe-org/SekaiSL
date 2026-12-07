using CP;
using UnityEngine;

namespace Sekai.UI
{
	public class BreakRecommendedLiveBoostRecoverConfirmDialog : global::Sekai.Common2ButtonDialog
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.UIPartsNumberChanger _liveBoostNumberChanger;

		public void Initialize(int recoverValue)
		{
			messageBodyTextMesh.SetText(global::Sekai.WordingManager.GetFormat("MSG_LIVE_BOOST_RECOVER_CONFIRM", recoverValue));
			_liveBoostNumberChanger.SetUp(global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.CurrentBoost, global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.CurrentBoost + recoverValue);
		}
	}
}
