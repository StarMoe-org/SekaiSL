using System.Collections.Generic;
using CP;
using Sekai.UI;
using Sekai.Utility;
using UnityEngine;

namespace Sekai
{
	public class MusicRewardDialog : Common1ButtonDialog
	{
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject[] rewardRoots;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject[] thumbnailRoots;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh[] rewardNameTexts;

		public void Setup(global::System.Collections.Generic.IReadOnlyList<global::Sekai.UserResource> userResources)
		{
			global::UnityEngine.GameObject[] array = rewardRoots;
			int num = 0;
			long num2 = 0L;
			int count;
			while (true)
			{
				int num3 = array.Length;
				count = userResources.Count;
				if (num >= num3)
				{
					break;
				}
				global::UnityEngine.GameObject gameObject = rewardRoots[(nint)num2];
				if (num < count)
				{
					gameObject.SetActive(value: true);
					UIPartsThumbnail uIPartsThumbnail = global::Sekai.Utility.ResourceBoxUtility.CreateThumbnail(userResources[num], thumbnailRoots[(nint)num2].transform, UIPartsThumbnail.Size.MM);
					global::Sekai.UI.CustomTextMesh customTextMesh = rewardNameTexts[(nint)num2];
					global::System.Collections.Generic.List<global::Sekai.UserResource> list = new global::System.Collections.Generic.List<global::Sekai.UserResource>();
					list.Add(userResources[num]);
					customTextMesh.SetText(RewardUtility.GetDialogRewardMessage(list, 0, 1));
				}
				else
				{
					gameObject.SetActive(value: false);
				}
				array = rewardRoots;
				num2 = (uint)(num + 1);
				num++;
			}
			if (count > rewardRoots.Length)
			{
				global::CP.LogUtility.LogError($"報酬Boxの報酬数が表示できる数を超えています > 報酬数 : {userResources.Count}, 表示可能数 : {rewardRoots.Length}");
			}
		}
	}
}
