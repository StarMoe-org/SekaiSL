using System;
using System.Collections.Generic;
using System.Linq;
using CP;
using CP.API;
using CP.Extensions;


using UnityEngine;

namespace Sekai.UI
{
	public class BoostRecoveryDialog : global::Sekai.Common2ButtonDialog
	{
		private enum liveBoostConsumptionOrRecoverTabType
		{
			Consumption,
			Recover
		}

		private enum recoverContentSelectTabType
		{
			Item,
			Crystal
		}

		[global::UnityEngine.SerializeField]
		private CustomIndexToggleGroup _liveBoostConsumptionOrRecoverTabGroup;

		[global::UnityEngine.SerializeField]
		private UIPartsTabGroup _recoverContentSelectTabGroup;

		

		

		

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject _boostRecoveryContentParentObject;

		[global::UnityEngine.SerializeField]
		private CustomButton _adRewardButton;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UIPartsBalloon _adRewardBalloon;

		private int _recoveredBoost;

		private int _maxBoost;

		public static void OpenBoostRecoveryDialog()
		{
			global::Sekai.ScreenManager.Instance.Show2ButtonDialog<BoostRecoveryDialog>(global::Sekai.DialogType.BoostRecoveryDialog, null, null).Setup();
		}

		public static void CancelBoostRecoveryDialog()
		{
			BoostRecoveryDialog activeDialog = global::Sekai.ScreenManager.Instance.GetActiveDialog<BoostRecoveryDialog>();
			if (!(activeDialog == null))
			{
				activeDialog.OnClickCancel();
			}
		}

		public void Setup()
		{
			_maxBoost = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterConfigToInt("boost_max_count");
			SetUpBoostRecoveryContents();
			
			_liveBoostConsumptionOrRecoverTabGroup.OnSelectedIndexChanged = OnLiveBoostUseOrRecoverTabChangeTab;
			_recoverContentSelectTabGroup.OnSelectCell = OnLiveBoostUseContentTabChangeTab;
			global::System.Delegate obj = global::System.Delegate.Combine(onClickOK, new global::System.Action(OnClickOk));
			if (obj is not null)
			{
				if (!(obj is global::System.Action))
				{
					throw new global::System.InvalidCastException();
				}
				onClickOK = obj as global::System.Action;
				if (!(obj is global::System.Action))
				{
					throw new global::System.InvalidCastException();
				}
			}
			else
			{
				onClickOK = null;
			}
			_recoverContentSelectTabGroup.Setup(0);
			OnLiveBoostUseContentTabChangeTab(0);
			global::Sekai.ApplicationLocalSettings applicationLocalSettings = global::Sekai.ApplicationLocalSettings.LoadFromStorage();
			_liveBoostConsumptionOrRecoverTabGroup.SelectedIndex = applicationLocalSettings.LastSelectedLiveBoostDialogTabIndex;
			_adRewardButton.onClick.AddListener(OnClickAdReward);
			if (applicationLocalSettings.LastSelectedLiveBoostDialogTabIndex != 0)
			{
				AdRewardButtonSetup();
			}
			else
			{
				_adRewardButton.gameObject.SetActive(value: false);
			}
		}

		public override void Close()
		{
			global::Sekai.ApplicationLocalSettings applicationLocalSettings = global::Sekai.ApplicationLocalSettings.LoadFromStorage();
			applicationLocalSettings.LastSelectedLiveBoostDialogTabIndex = _liveBoostConsumptionOrRecoverTabGroup.SelectedIndex;
			global::Sekai.ApplicationLocalSettings.SaveToStorage(applicationLocalSettings);
			base.Close();
		}

		private void OnLiveBoostUseOrRecoverTabChangeTab(int tabIndex)
		{
			positiveButton.enabled = tabIndex == 0;
			
			_boostRecoveryContentParentObject.SetActive(tabIndex != 0);
			if (tabIndex == 0 && _adRewardButton.gameObject.activeSelf)
			{
				_adRewardButton.gameObject.SetActive(value: false);
			}
			else { }
		}

		private void OnLiveBoostUseContentTabChangeTab(int tabIndex)
		{
			SetEnabledPositiveButton((recoverContentSelectTabType)tabIndex);
			switch (tabIndex)
			{
			case 0:
				
				
				AdRewardButtonSetup();
				break;
			default:
				throw new global::System.ArgumentOutOfRangeException($"known recoverContentSelectTabType {tabIndex}");
			case 1:
				
				
				_adRewardButton.gameObject.SetActive(value: false);
				break;
			}
		}

		private void SetEnabledPositiveButton(recoverContentSelectTabType tabType)
		{
			CustomButton customButton;
			bool flag;
			switch (tabType)
			{
			case recoverContentSelectTabType.Item:
			{
				
				customButton = positiveButton;
				
				break;
			}
			default:
				throw new global::System.ArgumentOutOfRangeException($"known recoverContentSelectTabType {tabType}");
			case recoverContentSelectTabType.Crystal:
			{
				
				customButton = positiveButton;
				
				break;
			}
			}
			
		}

		private void SetUpBoostRecoveryContents()
		{
			global::Sekai.MasterJewelBehavior masterJewelBehavior = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterJewelBehavior("boost_recovery");
			
			
			
			
			{
				
			}
			
			
			{
				
			}
		}

		private void SetUpLiveBoostConsumptionNumberSettingContent()
		{
			
		}

		private void OnClickOk()
		{
			CustomIndexToggleGroup liveBoostConsumptionOrRecoverTabGroup = _liveBoostConsumptionOrRecoverTabGroup;
			_recoveredBoost = 0;
			global::Sekai.ScreenManager instance;
			global::System.Action action;
			global::System.Action action2;
			if (liveBoostConsumptionOrRecoverTabGroup.SelectedIndex != 0)
			{
				int currentSelectedIndex = _recoverContentSelectTabGroup.CurrentSelectedIndex;
				global::Sekai.ScreenManager instance2;
				global::System.Action action3;
				global::System.Action action4;
				if (currentSelectedIndex != 1)
				{
					if (currentSelectedIndex != 0)
					{
						return;
					}
					
					int recoveredBoost;
					{
						
						
					}
					
					_recoveredBoost = global::System.Math.Min(_maxBoost - global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.CurrentBoost, _recoveredBoost);
					if (global::Sekai.EventBreakTimeUtility.IsSetEventBreakTimeMaster() && global::Sekai.EventBreakTimeUtility.IsEventBreakPointOverMaxValueWithTimeDecrease())
					{
						instance = global::Sekai.ScreenManager.Instance;
						action = OnClickItemRecoverOK;
						action2 = OpenBoostRecoveryDialog;
						goto IL_0335;
					}
					instance2 = global::Sekai.ScreenManager.Instance;
					action3 = OnClickItemRecoverOK;
					action4 = OpenBoostRecoveryDialog;
				}
				else
				{
					
					
					if (global::Sekai.EventBreakTimeUtility.IsSetEventBreakTimeMaster() && global::Sekai.EventBreakTimeUtility.IsEventBreakPointOverMaxValueWithTimeDecrease())
					{
						instance = global::Sekai.ScreenManager.Instance;
						action = OnClickJewelRecoverOK;
						action2 = OpenBoostRecoveryDialog;
						goto IL_0335;
					}
					instance2 = global::Sekai.ScreenManager.Instance;
					action3 = OnClickJewelRecoverOK;
					action4 = OpenBoostRecoveryDialog;
				}
				
			}
			else
			{
				
			}
			return;
			IL_0335:
			instance.Show2ButtonDialog<BreakRecommendedLiveBoostRecoverConfirmDialog>(global::Sekai.DialogType.BreakRecommendedLiveBoostRecoverConfirmDialog, action, action2).Initialize(_recoveredBoost);
		}

		private void OnClickItemRecoverOK()
		{
			
			
			global::System.Collections.Generic.List<global::Sekai.UserBoostItemRequest.Cost> list = new global::System.Collections.Generic.List<global::Sekai.UserBoostItemRequest.Cost>();
			
			global::Sekai.UserBoostItemRequest userBoostItemRequest = new global::Sekai.UserBoostItemRequest();
			userBoostItemRequest.costs = list.ToArray();
			
			
		}

		private void OnExecutedBoostItemAPICallBackResponse(global::Sekai.APICore<global::Sekai.UserBoostItemRequest, global::Sekai.SuiteUserCommonResponse> param)
		{
			if (param.Result.State == global::Sekai.APIState.SuccessComplete)
			{
				global::Sekai.ScreenManager.Instance.GetLayerComponent<global::Sekai.ScreenLayerHeader>(global::Sekai.MenuScreenType.Header).UpdateLiveBoost();
				OnCompleteRecoverBoost();
			}
		}

		private void OnClickJewelRecoverOK()
		{
			
			
		}

		private async void OnExecutedJewelBehaviorAPICallBackResponce(global::Sekai.APICore<global::Sekai.EmptyRequest, global::Sekai.SuiteUserCommonResponse> param)
		{
			global::Sekai.APIResult result = param.Result;
			if (result.State == global::Sekai.APIState.SuccessComplete)
			{
				BoostRecoveryDialog boostRecoveryDialog = this;
				global::Sekai.ScreenManager.Instance.GetLayerComponent<global::Sekai.ScreenLayerHeader>(global::Sekai.MenuScreenType.Header).UpdateLiveBoost();
				boostRecoveryDialog.OnCompleteRecoverBoost();
				return;
			}
			global::Sekai.ClientErrorInfomation clientErrorInfo = result.ClientErrorInfo;
			string text;
			if (clientErrorInfo != null)
			{
				global::Sekai.ClientErrorResponse response = clientErrorInfo.Response;
				if (response != null)
				{
					text = response.ErrorCode;
					if (text != null)
					{
						goto IL_012d;
					}
				}
			}
			text = string.Empty;
			IL_012d:
			if (text.TryGetEnum(global::Sekai.RefundType.undefined) == global::Sekai.RefundType.exist_before_billing_refund)
			{
				
			}
		}

		private void OnCompleteRecoverBoost()
		{
			string messageBody = string.Format(global::Sekai.WordingManager.Get("MSG_BOOST_RECOVER_COMPLETE"), _recoveredBoost);
			global::Sekai.SubWindowDialog subWindowDialog = global::Sekai.ScreenManager.Instance.ShowSubWindowDialog<global::Sekai.SubWindowDialog>(messageBody, null, allowCloseExternal: false);
			global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.PlaySEOneShot("SE_UI_RECOVERY");
		}

		private void AdRewardButtonSetup()
		{
			
			CustomButton adRewardButton2;
			bool flag2;
			
			_adRewardButton.gameObject.SetActive(value: false);
			return;
			IL_0316:
			adRewardButton2 = _adRewardButton;
			flag2 = false;
			goto IL_0367;
			IL_037a:
			_adRewardButton.gameObject.SetActive(value: true);
			return;
			IL_0367:
			adRewardButton2.enabled = flag2;
			goto IL_037a;
		}

		private void OnClickAdReward()
		{
			global::Sekai.MasterAdReward masterAdReward = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterAdReward("boost");
			if (masterAdReward != null)
			{
				int liveBonusCount = masterAdReward.liveBonusCount;
				int maxBoost = _maxBoost;
				_recoveredBoost = liveBonusCount;
				int currentBoost = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.CurrentBoost;
				if (maxBoost < _recoveredBoost + currentBoost)
				{
					global::Sekai.ScreenManager.Instance.Show2ButtonDialog<global::Sekai.Common2ButtonDialog>(global::Sekai.DialogType.Common2ButtonDialog, DisplayAd, OpenBoostRecoveryDialog).SetWordingText("MSG_AD_REWARD_LIVE_BOOST_RECOVER_ANOUNCE");
				}
				else
				{
					DisplayAd();
				}
				Close();
			}
			else
			{
				
			}
		}

		private void DisplayAd()
		{
			
		}
	}
}
