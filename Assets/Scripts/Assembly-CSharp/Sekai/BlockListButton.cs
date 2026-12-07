using System;
using Sekai.UI;
using Sekai.Utility;
using UnityEngine;

namespace Sekai
{
	public class BlockListButton : global::UnityEngine.MonoBehaviour
	{
		public enum BlockStatus
		{
			block,
			none
		}

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton button;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage addListImage;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage blockImage;

		private BlockStatus status = BlockStatus.none;

		public global::System.Action<global::Sekai.BlockListButton.BlockStatus> OnClickEvent;

		public void Start()
		{
			button.onClick.RemoveAllListeners();
			button.onClick.AddListener(OnClickButon);
		}

		public void UpdateStatus(long userId)
		{
			bool flag = global::Sekai.Utility.UserDataUtility.IsOwnBlockedUser(userId);
			global::Sekai.UI.CustomImage customImage = blockImage;
			status = (BlockStatus)(((!flag) ? 1 : 0) & 1);
			customImage.gameObject.SetActive(flag);
			addListImage.gameObject.SetActive(!flag);
		}

		public void OnClickButon()
		{
			OnClickEvent?.Invoke(status);
		}
	}
}
