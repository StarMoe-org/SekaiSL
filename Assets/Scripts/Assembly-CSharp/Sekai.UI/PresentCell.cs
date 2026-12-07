using System;
using System.Collections.Generic;
using CP;
using Sekai.Extensions;
using UnityEngine;

namespace Sekai.UI
{
	public class PresentCell : ListViewItem
	{
		[global::UnityEngine.SerializeField]
		private PresentCellView view;

		[global::UnityEngine.SerializeField]
		private CustomButton receiveButton;

		private string presentId;

		private int index;

		private global::System.Action<string, int> onClickReceiveAction;

		private global::System.Action onClickAdRewardRecieveAction;

		public virtual void Initialize()
		{
		}

		public void Setup(global::Sekai.UserPresentData userPresent, int indexNumber, global::System.Action<string, int> onClickReceive)
		{
			view.SetThumbnail(userPresent.UserResource);
			index = indexNumber;
			presentId = userPresent.presentId;
			onClickReceiveAction = onClickReceive;
			global::Sekai.UserResource userResource = userPresent.UserResource;
			string number = ((userResource.quantity <= 1) ? "" : ("x " + userResource.quantity));
			view.SetName(userPresent.UserResource, number);
			PresentCellView presentCellView = view;
			string reason = userPresent.reason;
			presentCellView.SetExplanation((reason != null) ? reason : "");
			global::System.TimeSpan limit = userPresent.Limit;
			string receiveDate = string.Empty;
			if (limit != global::System.TimeSpan.MinValue)
			{
				string text = userPresent.Limit.ToDisplayString();
				receiveDate = ((text != null) ? text : "");
			}
			
			view.SetReceiveDate(receiveDate);
			
			receiveButton.onClick.RemoveAllListeners();
			receiveButton.onClick.AddListener(OnClickReceiveButton);
			view.SetEnableAdIcon(enabled: false);
			view.SetEnableCount(enabled: false);
		}

		public void SetupAdReward(int indexNumber, global::System.Action onClickAdRewardRecieve, global::Sekai.MasterAdReward masterDataReward, int adRewardDailyCount)
		{
			onClickReceiveAction = null;
			index = indexNumber;
			view.SetExplanation("explanation");
			view.SetReceiveDate(string.Empty);
			onClickAdRewardRecieveAction = onClickAdRewardRecieve;
			receiveButton.enabled = true;
			receiveButton.onClick.RemoveAllListeners();
			receiveButton.onClick.AddListener(OnClickAdRewardRecieveButton);
			view.SetEnableAdIcon(enabled: true);
			string fileName = string.Format("ad_reward_{0}", masterDataReward.resourceBoxId.ToString("D4"));
			view.SetThumbnail(null, fileName);
			global::UnityEngine.GameObject countRoot = view.countRoot;
			if (adRewardDailyCount >= 1)
			{
				countRoot.SetActive(value: true);
				string format = global::Sekai.WordingManager.Get("MSG_AD_REWARD_DAILY_COUNT");
				view.SetCountText(string.Format(format, adRewardDailyCount));
			}
			else
			{
				countRoot.SetActive(value: false);
			}
			view.SetName(global::Sekai.WordingManager.Get("WORD_AD_REWARD_LIST_PRESENT"));
			view.SetExplanation(global::Sekai.WordingManager.Get("MSG_AD_REWARD_PRESENT_BOX"));
			global::System.DateTime currentTime = global::Sekai.TimeUtility.GetCurrentTime();
			int masterConfigToInt = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterConfigToInt("date_change_hour");
			int hour = currentTime.Hour;
			global::System.DateTime dateTime = currentTime.Date;
			if (hour >= masterConfigToInt)
			{
				dateTime = dateTime.AddDays(1.0);
			}
			global::System.TimeSpan time = dateTime.AddHours(masterConfigToInt) - currentTime;
			view.SetReceiveDate(time.ToDisplayString());
		}

		private void OnClickReceiveButton()
		{
			global::System.Action<string, int> action = onClickReceiveAction;
			if (action != null)
			{
				action(arg1: presentId, arg2: index);
			}
		}

		private void OnClickAdRewardRecieveButton()
		{
			
		}

		

		private void OnFinishedCompletedReward()
		{
			onClickAdRewardRecieveAction?.Invoke();
		}
	}
}
