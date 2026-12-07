using System;
using CP;
using Cysharp.Threading.Tasks;
using Sekai.Extensions;
using Sekai.UI;
using Sekai.Utility;
using UnityEngine;

namespace Sekai
{
	public class PlayDayRewardPanelCell : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.UIPartsGetStamp stamp;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh dayText;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage dayBgImage;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Transform thumbnailRoot;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject newObject;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject treasureChest;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton _rewardInfoButton;

		private UIPartsThumbnail _thumbnail;

		public void Setup(MasterChallengeLivePlayDayReward[] rewards)
		{
			_rewardInfoButton.SetActive(isActive: false);
			if (!rewards.IsNullOrEmpty())
			{
				stamp.gameObject.SetActive(value: false);
				global::UnityEngine.GameObject gameObject = newObject;
				MasterChallengeLivePlayDayReward masterChallengeLivePlayDayReward = rewards[0];
				gameObject.SetActive(value: false);
				dayText.text = masterChallengeLivePlayDayReward.playDays.ToString();
				MasterResourceBox masterResourceBox = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterResourceBox("challenge_live_play_day_reward", masterChallengeLivePlayDayReward.resourceBoxId);
				if (masterResourceBox.IsExistDetails() && masterResourceBox.resourceBoxType == "expand" && rewards.Length <= 1)
				{
					_thumbnail = global::Sekai.Utility.ResourceBoxUtility.CreateThumbnail(masterResourceBox.details[0], thumbnailRoot, UIPartsThumbnail.Size.Manual);
				}
				global::Sekai.UI.CustomButton rewardInfoButton = _rewardInfoButton;
				int num = rewards.Length;
				rewardInfoButton.SetActive(num > 1);
				treasureChest.SetActive(num > 1);
				dayBgImage.color = ColorUtility.Create((rewards.Length <= 1) ? "#22ccbb" : "#ff77aa");
			}
		}

		public void HideRewardInfoButton()
		{
			_rewardInfoButton.SetActive(isActive: false);
		}

		public void SetReceive()
		{
			stamp.gameObject.SetActive(value: true);
			if (!global::CP.GameObjectUtility.IsNull(_thumbnail))
			{
				_thumbnail.Enabled = false;
			}
		}

		public void SetNext(bool flag)
		{
			newObject.SetActive(flag);
		}

		public async global::Cysharp.Threading.Tasks.UniTask Play()
		{
			stamp.gameObject.SetActive(value: true);
			await stamp.Play();
		}

		public void SkipAnimation()
		{
			stamp.Skip();
		}

		public void SetOnClickRewardInfoButton(global::System.Action onClick)
		{
			_rewardInfoButton.RemoveAllAndAddListener(onClick);
		}
	}
}
