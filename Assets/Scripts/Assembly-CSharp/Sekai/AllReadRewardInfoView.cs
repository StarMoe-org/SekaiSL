using System;
using CP;
using Sekai.Extensions;
using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	public class AllReadRewardInfoView : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh amountText;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton infoButton;

		public void Setup(bool showsAllReadRewardInfoView, global::System.Action onInfoButton)
		{
			int masterConfigToInt = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterConfigToInt("event_archive_complete_read_reward_jewel_quantity");
			amountText.SetWordingText(WordingManager.Get("WORD_MULTIPLY_FORMAT"), masterConfigToInt);
			gameObject.SetActive(showsAllReadRewardInfoView);
			infoButton.RemoveAllAndAddListener(() =>
			{
				onInfoButton?.Invoke();
			});
		}
	}
}
