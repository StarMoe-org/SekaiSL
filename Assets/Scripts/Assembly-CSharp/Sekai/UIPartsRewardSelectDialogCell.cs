using System;
using CP;
using Sekai.Constants;
using Sekai.Extensions;
using Sekai.UI;
using Sekai.Utility;
using UnityEngine;

namespace Sekai
{
	public class UIPartsRewardSelectDialogCell : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton _button;

		[global::UnityEngine.SerializeField]
		protected global::UnityEngine.Transform _thumbnailRoot;

		[global::UnityEngine.SerializeField]
		protected global::Sekai.UI.CustomImage _buttonBG;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage _doubleImage;

		private global::System.Action _onClickEvent;

		public void Setup(MasterResourceBox box, global::System.Action onClick, bool isSelectMode, bool isDouble = false)
		{
			_onClickEvent = onClick;
			if (box.IsExistDetails() && !(box.resourceBoxType != "expand"))
			{
				UIPartsThumbnail uIPartsThumbnail = global::Sekai.Utility.ResourceBoxUtility.CreateThumbnail(box.details[0], _thumbnailRoot);
				SetupButton(isSelectMode);
				SetActiveDouble(isDouble && box.details[0].ResourceType == global::Sekai.Constants.ResourceType.live_point);
			}
			else
			{
				global::CP.LogUtility.LogError($"無効なデータ > ID:{box.id}, タイプ：{box.resourceBoxType}");
			}
		}

		public void Setup(ResourceBoxDetail detail, global::System.Action onClick, bool isSelectMode, bool isDouble = false)
		{
			_onClickEvent = onClick;
			UserResource userResource = new UserResource(detail);
			UIPartsThumbnail uIPartsThumbnail = global::Sekai.Utility.ResourceBoxUtility.CreateThumbnail(userResource, _thumbnailRoot.transform);
			SetupButton(isSelectMode);
			SetActiveDouble(isDouble && userResource.ResourceType == global::Sekai.Constants.ResourceType.live_point);
		}

		private void SetupButton(bool isActiveBg)
		{
			_button.RemoveAllAndAddListener(OnClickItem);
			_buttonBG.color = ((!isActiveBg) ? default(global::UnityEngine.Color) : new global::UnityEngine.Color
			{
				r = 1f,
				g = 1f,
				b = 1f,
				a = 1f
			});
			_buttonBG.enabled = isActiveBg;
		}

		private void SetActiveDouble(bool isDouble)
		{
			_doubleImage.gameObject.SetActive(isDouble);
		}

		private void OnClickItem()
		{
			_onClickEvent?.Invoke();
		}
	}
}
