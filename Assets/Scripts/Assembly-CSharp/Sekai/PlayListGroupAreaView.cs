using System;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace Sekai
{
	public class PlayListGroupAreaView : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private GroupAreaButton leftButton;

		[global::UnityEngine.SerializeField]
		private GroupAreaButton rightButton;

		public bool isShow;

		public GroupAreaButton LeftButton => leftButton;

		public GroupAreaButton RightButton => rightButton;

		public bool IsPlayingReleaseAnimation
		{
			get
			{
				if (leftButton.IsPlayingAnimation)
				{
					return true;
				}
				return rightButton.IsPlayingAnimation;
			}
		}

		public void Setup(int leftAreaId, int rightAreaId, AreaTimeType areaTimeType, int currentAreaId, global::System.Action<int> onClickGroupArea)
		{
			leftButton.Setup(leftAreaId, currentAreaId, areaTimeType, onClickGroupArea);
			rightButton.Setup(rightAreaId, currentAreaId, areaTimeType, onClickGroupArea);
		}

		public async global::Cysharp.Threading.Tasks.UniTask PlayReleaseAnimationIfNeeded()
		{
			await leftButton.PlayReleaseAnimationIfNeeded();
			await rightButton.PlayReleaseAnimationIfNeeded();
		}

		public void SetActiveAreaGroup(bool isActive)
		{
			gameObject.SetActive(isActive);
			isShow = isActive;
		}
	}
}
