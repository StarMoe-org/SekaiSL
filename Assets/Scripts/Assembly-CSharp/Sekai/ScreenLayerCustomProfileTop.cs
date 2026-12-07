using System.Runtime.CompilerServices;
using CP;
using Sekai.CustomProfile;
using Sekai.Extensions;
using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	public class ScreenLayerCustomProfileTop : ScreenLayer
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton basicProfileButton;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton customProfileButton;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton _gotoPlayerFrameSettingButton;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject _playerFrameSettingIcon;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject _playerFrameNotSettingIcon;

		protected override void OnBoot(BootArgBase bootArg)
		{
			ScreenBootDone();
			basicProfileButton.onClick.AddListener(OnClickBasicProfile);
			customProfileButton.onClick.AddListener(OnClickCustomProfile);
		}

		protected override void OnInitComponent()
		{
			foreach (global::UnityEngine.Transform item in customProfileButton.transform)
			{
				global::UnityEngine.GameObject gameObject = item.gameObject;
				
				
			}
			foreach (global::UnityEngine.Transform item2 in basicProfileButton.transform)
			{
				global::UnityEngine.GameObject gameObject2 = item2.gameObject;
				
				
			}
			SetGotoPlayerFrameSettingButton();
		}

		protected override void OnScreenStart()
		{
		}

		protected override void OnFinishStartAnimation()
		{
		}

		public override void OnWillExit()
		{
			customProfileButton.onClick.RemoveAllListeners();
			basicProfileButton.onClick.RemoveAllListeners();
			ScreenWillExitDone();
		}

		protected override void OnExitStart()
		{
		}

		protected override void OnExited()
		{
		}

		protected override void OnExitScene()
		{
		}

		private void OnClickBasicProfile()
		{
			
			ScreenManager.Instance.PushUIScreen(MenuScreenType.PlayerProfile);
		}

		private void OnClickCustomProfile()
		{
			ScreenManager.Instance.PushUIScreen(MenuScreenType.CustomProfileSelect);
		}

		private void SetGotoPlayerFrameSettingButton()
		{
			_gotoPlayerFrameSettingButton.RemoveAllAndAddListener(() =>
			{
				ScreenManager.Instance.PushUIScreen(MenuScreenType.PlayerFrameSetting);
			});
			PlayerFrameModel playerFrameModel = new PlayerFrameModel(global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.GetUserPlayerFrame(PlayerFrameAttachStatus.first));
			_playerFrameNotSettingIcon.SetActive(!playerFrameModel.ExistPlayerFrame);
			_playerFrameSettingIcon.SetActive(playerFrameModel.IsSetting);
		}
	}
}
