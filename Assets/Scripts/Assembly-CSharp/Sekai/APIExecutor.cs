using System.Runtime.CompilerServices;
using System;
using CP;

using UnityEngine;

namespace Sekai
{
	public class APIExecutor : global::UnityEngine.MonoBehaviour
	{
		private static APIExecutor instance;

		public static APIExecutor Instance
		{
			get
			{
				if (instance == null)
				{
					instance = global::UnityEngine.GameObject.Find("CanvasRoot").GetComponent<APIExecutor>();
				}
				return instance;
			}
		}

		public void SetupInstance(APIExecutor apiexec)
		{
			instance = apiexec;
		}

		public APICoreParam Execute<A, B>(IAPICaller<A, B> caller, APICore<A, B>.OnAPIEventHandler onCallBackResponse, global::System.Action onInterruption, APICoreParam.AfterErrorDetectionType errorDialogType, APICoreParam.AfterInterruptionType afterInterruptionType, bool showLoadingIndicator = true, bool enableExecutingTap = false, global::System.Action onRetry = null)
		{
			if (showLoadingIndicator && ScreenManager.ExistsInstance)
			{
				ScreenLayerNetworkIndicator screenLayerNetworkIndicator = ScreenManager.Instance.ShowNetworkIndicatorScreen(this);
			}
			ExecutingTapEnable(enableExecutingTap);
			if (global::CP.SingletonMonoBehaviour<global::Sekai.UserAccountManager>.Instance.IsLogin && string.IsNullOrEmpty(global::CP.SingletonMonoBehaviour<global::Sekai.APIManager>.Instance.SessionToken))
			{
				Recertification();
			}
			caller.ClearCallBack();
			caller.AddExecuteBehaviour(new APIExecuteBehaviourParam
			{
				OnInterruption = onInterruption,
				ShowIndicator = showLoadingIndicator,
				AfterErrorDetaction = errorDialogType,
				AfterInterruption = afterInterruptionType,
				OnRetry = onRetry
			});
			caller.AddCallback(OnApiFinished);
			string apiId = caller.Execute(onCallBackResponse);
			APICoreParam aPICoreParam = global::CP.SingletonMonoBehaviour<global::Sekai.APIManager>.Instance.GetExecutingAPI(apiId);
			if (aPICoreParam == null)
			{
				aPICoreParam = new APICoreParam();
			}
			return aPICoreParam;
		}

		private void Recertification()
		{
			
			
			
			
			
			
		}

		public APICoreParam ExecuteFirst<A, B>(IAPICaller<A, B> caller, APICore<A, B>.OnAPIEventHandler onCallBackResponse, global::System.Action onInterruption, APICoreParam.AfterErrorDetectionType errorDialogType, APICoreParam.AfterInterruptionType afterInterruptionType, bool showLoadingIndicator = true, bool enableExecutingTap = false)
		{
			if (showLoadingIndicator && ScreenManager.ExistsInstance)
			{
				ScreenLayerNetworkIndicator screenLayerNetworkIndicator = ScreenManager.Instance.ShowNetworkIndicatorScreen(this);
			}
			ExecutingTapEnable(enableExecutingTap);
			caller.ClearCallBack();
			caller.AddExecuteBehaviour(new APIExecuteBehaviourParam
			{
				OnInterruption = onInterruption,
				ShowIndicator = showLoadingIndicator,
				AfterErrorDetaction = errorDialogType,
				AfterInterruption = afterInterruptionType
			});
			caller.AddCallback(OnApiFinished);
			string apiId = caller.ExecuteFirst(onCallBackResponse);
			APICoreParam aPICoreParam = global::CP.SingletonMonoBehaviour<global::Sekai.APIManager>.Instance.GetExecutingAPI(apiId);
			if (aPICoreParam == null)
			{
				aPICoreParam = new APICoreParam();
			}
			return aPICoreParam;
		}

		public void ExecutingTapEnable(bool isEnable)
		{
			if (ScreenManager.ExistsInstance)
			{
				ScreenManager screenManager = ScreenManager.Instance;
				APIManager commandObject = global::CP.SingletonMonoBehaviour<global::Sekai.APIManager>.Instance;
				if (isEnable)
				{
					screenManager.EnableTapScreen(commandObject);
				}
				else
				{
					screenManager.DisableTapScreen(commandObject);
				}
			}
		}

		private void OnApiFinished<A, B>(APICore<A, B> apiCore)
		{
			_003C_003Ec__DisplayClass8_0<A, B> obj = new _003C_003Ec__DisplayClass8_0<A, B>();
			obj.apiCore = apiCore;
			obj._003C_003E4__this = this;
			try
			{
				if (obj.apiCore.ExecuteBehaviourParam.ShowIndicator && ScreenManager.ExistsInstance)
				{
					ScreenManager.Instance.ReleaseNetworkIndicatorScreen(this);
				}
				ExecutingTapEnable(isEnable: true);
				if (obj.apiCore.CurrentState == APIState.SuccessComplete)
				{
					return;
				}
				_003C_003Ec__DisplayClass8_1<A, B> obj2 = new _003C_003Ec__DisplayClass8_1<A, B>();
				obj2.CS_0024_003C_003E8__locals1 = obj;
				APICore<A, B> aPICore = obj2.CS_0024_003C_003E8__locals1.apiCore;
				APICoreParam.AfterErrorDetectionType afterErrorDetectionType = aPICore.ExecuteBehaviourParam.AfterErrorDetaction;
				APICoreParam.AfterInterruptionType afterInterruption = aPICore.ExecuteBehaviourParam.AfterInterruption;
				string text = string.Empty;
				obj2.interruptionType = afterInterruption;
				APIState state = aPICore.Result.State;
				if (state > APIState.Timeout)
				{
					if (state > APIState.HttpServerError)
					{
						if ((uint)(state + -12) >= 2u)
						{
							if (state != APIState.NotReachable)
							{
								text += WordingManager.Get("MSG_API_CLIENT_ERROR");
								goto IL_0376;
							}
							text += WordingManager.Get("MSG_API_NOTREACHABLE_ERROR");
						}
					}
					else if (state != APIState.HttpClientError)
					{
						if (state != APIState.HttpServerError)
						{
							text += WordingManager.Get("MSG_API_CLIENT_ERROR");
							goto IL_0376;
						}
						text += WordingManager.Get("MSG_API_SERVER_ERROR");
					}
					else
					{
						text += WordingManager.Get("MSG_API_CLIENT_ERROR");
					}
				}
				else if (state != APIState.ConnectionFailed)
				{
					if (state != APIState.Timeout)
					{
						text += WordingManager.Get("MSG_API_CLIENT_ERROR");
						goto IL_0376;
					}
					text += WordingManager.Get("MSG_API_TIMEOUT_ERROR");
				}
				else
				{
					text += WordingManager.Get("MSG_API_CONNECT_ERROR");
				}
				IL_0376:
				if (obj2.CS_0024_003C_003E8__locals1.apiCore.ErrorHandlingMessageChange != null)
				{
					APICoreParam.ApiErrorHandlingMessageChangeHandler errorHandlingMessageChange = obj2.CS_0024_003C_003E8__locals1.apiCore.ErrorHandlingMessageChange;
					APICore<A, B> aPICore2 = obj2.CS_0024_003C_003E8__locals1.apiCore;
					APIErrorHandleActionAssign aPIErrorHandleActionAssign = errorHandlingMessageChange(aPICore2.HttpInfo, aPICore2.Result.ClientErrorInfo);
					if (aPIErrorHandleActionAssign != null)
					{
						if (!string.IsNullOrEmpty(aPIErrorHandleActionAssign.Message))
						{
							text = aPIErrorHandleActionAssign.Message;
						}
						afterErrorDetectionType = aPIErrorHandleActionAssign.ErrorDetectionType;
						obj2.interruptionType = aPIErrorHandleActionAssign.InterruptionType;
					}
				}
				if (afterErrorDetectionType == APICoreParam.AfterErrorDetectionType.Through)
				{
					return;
				}
				_003C_003Ec__DisplayClass8_0<A, B> obj3 = obj2.CS_0024_003C_003E8__locals1;
				APICore<A, B> aPICore3 = obj3.apiCore;
				APIState state2 = aPICore3.Result.State;
				if ((uint)(state2 + -12) <= 18u)
				{
					switch (state2 + -12)
					{
					case APIState.SuccessComplete:
					{
						
						return;
					}
					case APIState.FailedComplete:
						if (!aPICore3.ApiID.Contains("isForceAllReload=false&name=user_billing_shop") && global::CP.SingletonMonoBehaviour<global::Sekai.SceneManager>.Instance.CurrentScene != SceneManager.Scene.Title)
						{
							
							ScreenManager screenManager4 = ScreenManager.Instance;
							Common1ButtonDialog common1ButtonDialog3 = screenManager4.Show1ButtonDialog<Common1ButtonDialog>(DialogType.Common1ButtonDialog, "WORD_UPDATE", "MSG_API_UPDATE_RULE_AGREEMENT_VERSION", "WORD_OK", _003C_003Ec__8<A, B>._003C_003E9._003COnApiFinished_003Eb__8_2, DisplayLayerType.Layer_Overlay);
						}
						return;
					case APIState.Complete:
					{
						Common1ButtonDialog common1ButtonDialog4 = ScreenManager.Instance.Show1ButtonDialog<Common1ButtonDialog>(DialogType.Common1ButtonDialog, "WORD_NEWS", "MSG_APRIL_FOOL_2022_VOCAL_OUT_OF_PERIOD", "WORD_OK", obj2.CS_0024_003C_003E8__locals1._003COnApiFinished_003Eb__10, DisplayLayerType.Layer_Overlay);
						return;
					}
					case APIState.UnknownFailed:
					{
						ScreenManager screenManager9 = ScreenManager.Instance;
						Common1ButtonDialog common1ButtonDialog8 = screenManager9.Show1ButtonDialog<Common1ButtonDialog>(DialogType.Common1ButtonDialog, "WORD_ERROR", "MSG_API_SESSION_ERROR", "WORD_OK", _003C_003Ec__8<A, B>._003C_003E9._003COnApiFinished_003Eb__8_3, DisplayLayerType.Layer_Overlay);
						return;
					}
					case APIState.ServerMaintenance:
					{
						ScreenManager screenManager11 = ScreenManager.Instance;
						Common1ButtonDialog common1ButtonDialog10 = screenManager11.Show1ButtonDialog<Common1ButtonDialog>(DialogType.Common1ButtonDialog, "WORD_ERROR", "WORD_ERROR", "WORD_OK", _003C_003Ec__8<A, B>._003C_003E9._003COnApiFinished_003Eb__8_8, DisplayLayerType.Layer_Overlay);
						return;
					}
					case APIState.HttpServerError:
					{
						ScreenManager screenManager3 = ScreenManager.Instance;
						Common1ButtonDialog common1ButtonDialog2 = screenManager3.Show1ButtonDialog<Common1ButtonDialog>(DialogType.Common1ButtonDialog, "MSG_LOGIN_BAN", "WORD_OK", _003C_003Ec__8<A, B>._003C_003E9._003COnApiFinished_003Eb__8_7, DisplayLayerType.Layer_Overlay, DialogSize.Manual, allowCloseExternal: false);
						return;
					}
					case APIState.HttpClientError:
					{
						ScreenManager screenManager10 = ScreenManager.Instance;
						Common1ButtonDialog common1ButtonDialog9 = screenManager10.Show1ButtonDialog<Common1ButtonDialog>(DialogType.Common1ButtonDialog, "MSG_CS_BAN", "WORD_OK", _003C_003Ec__8<A, B>._003C_003E9._003COnApiFinished_003Eb__8_6, DisplayLayerType.Layer_Overlay, DialogSize.Manual, allowCloseExternal: false);
						return;
					}
					case APIState.ReceiveFailed:
					{
						ScreenManager screenManager8 = ScreenManager.Instance;
						Common1ButtonDialog common1ButtonDialog7 = screenManager8.Show1ButtonDialog<Common1ButtonDialog>(DialogType.Common1ButtonDialog, "WORD_ERROR", "WORD_ERROR", "WORD_OK", _003C_003Ec__8<A, B>._003C_003E9._003COnApiFinished_003Eb__8_9, DisplayLayerType.Layer_Overlay);
						return;
					}
					case APIState.Reveived:
					{
						ScreenManager screenManager6 = ScreenManager.Instance;
						Common1ButtonDialog common1ButtonDialog6 = screenManager6.Show1ButtonDialog<Common1ButtonDialog>(DialogType.Common1ButtonDialog, "WORD_UPDATE", "MSG_API_UPDATE_DATA_VERSION", "WORD_OK", _003C_003Ec__8<A, B>._003C_003E9._003COnApiFinished_003Eb__8_1, DisplayLayerType.Layer_Overlay);
						return;
					}
					case APIState.Interrupted:
					{
						ScreenManager screenManager5 = ScreenManager.Instance;
						Common1ButtonDialog common1ButtonDialog5 = screenManager5.Show1ButtonDialog<Common1ButtonDialog>(DialogType.Common1ButtonMediumDialog, "WORD_UPDATE", "MSG_API_UPDATE_APPLICATION", "WORD_UPDATE", _003C_003Ec__8<A, B>._003C_003E9._003COnApiFinished_003Eb__8_0, DisplayLayerType.Layer_Overlay);
						return;
					}
					case APIState.ConnectionFailed:
					{
						ClientErrorResponse convertedErrorResponse = aPICore3.ConvertedErrorResponse;
						string text2;
						_003C_003Ec__DisplayClass8_0<A, B> obj4;
						if (convertedErrorResponse != null)
						{
							if (string.IsNullOrEmpty(convertedErrorResponse.ErrorMessage))
							{
								text2 = WordingManager.Get("MSG_MODULE_MAINTENANCE");
								obj4 = obj2.CS_0024_003C_003E8__locals1;
							}
							else
							{
								obj4 = obj2.CS_0024_003C_003E8__locals1;
								text2 = obj4.apiCore.ConvertedErrorResponse.ErrorMessage;
							}
						}
						else
						{
							text2 = WordingManager.Get("MSG_MODULE_MAINTENANCE");
							obj4 = obj2.CS_0024_003C_003E8__locals1;
						}
						switch (obj4.apiCore.ExecuteBehaviourParam.ModuleMaintenanceType)
						{
						case APICoreParam.AfterModuleMaintenanceType.SubWindow:
						{
							SubWindowDialog subWindowDialog2 = ScreenManager.Instance.ShowSubWindowDialog<SubWindowDialog>(text2, obj2.CS_0024_003C_003E8__locals1._003COnApiFinished_003Eb__13, allowCloseExternal: true, DialogType.SubWindowDialog, DisplayLayerType.Layer_Overlay);
							break;
						}
						case APICoreParam.AfterModuleMaintenanceType.Normal:
						{
							ScreenManager screenManager7 = ScreenManager.Instance;
							string empty = string.Empty;
							screenManager7.Show1ButtonDialog<Common1ButtonDialog>(DialogType.Common1ButtonDialog, "WORD_MODULE_MAINTENANCE", empty, "WORD_OK", _003C_003Ec__8<A, B>._003C_003E9._003COnApiFinished_003Eb__8_12, DisplayLayerType.Layer_Overlay).SetMessageBodyText(text2);
							break;
						}
						}
						return;
					}
					default:
						if (global::CP.SingletonMonoBehaviour<global::Sekai.SceneManager>.Instance.CurrentScene != SceneManager.Scene.Title)
						{
							ScreenManager screenManager = ScreenManager.Instance;
							Common1ButtonDialog common1ButtonDialog = screenManager.Show1ButtonDialog<Common1ButtonDialog>(DialogType.Common1ButtonDialog, "WORD_MAINTENANCE", "MSG_SERVER_MAINTENANCE", "WORD_OK", _003C_003Ec__8<A, B>._003C_003E9._003COnApiFinished_003Eb__8_5, DisplayLayerType.Layer_Overlay);
						}
						else
						{
							ScreenManager screenManager2 = ScreenManager.Instance;
							
						}
						return;
					case APIState.Sent:
					case APIState.SentFailed:
					case APIState.Timeout:
					case APIState.WaitResponse:
					case APIState.Interrupting:
					case APIState.ModuleMaintenance:
					case APIState.ResponseDeserializeFailed:
						break;
					}
				}
				switch (afterErrorDetectionType)
				{
				case APICoreParam.AfterErrorDetectionType.Ok:
					DialogUtility.ShowApiError1ButtonDialog("", "WORD_OK", obj2._003COnApiFinished_003Eb__14).SetMessageBodyText(text);
					break;
				case APICoreParam.AfterErrorDetectionType.RetryCancel:
					DialogUtility.ShowApiError2ButtonDialog("", "WORD_RETRY", obj3._003COnApiFinished_003Eb__15, obj2._003COnApiFinished_003Eb__16).SetMessageBodyText(text);
					break;
				case APICoreParam.AfterErrorDetectionType.SubWindow:
				{
					SubWindowDialog subWindowDialog3 = ScreenManager.Instance.ShowSubWindowDialog<SubWindowDialog>(text, obj2._003COnApiFinished_003Eb__11);
					break;
				}
				}
			}
			catch (global::System.Exception exception)
			{
				global::CP.LogUtility.LogException(exception);
			}
		}

		private void CallRetry<A, B>(APICore<A, B> apiCore)
		{
			if (apiCore.ErrorCause == APIState.InvalidToken)
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.UserAccountManager>.Instance.Authentication((bool isSuccess, bool needRuleAccept, string _, UserBanInfo __, string[] ___) =>
				{
					OnFinishRetryAuthentication(apiCore, isSuccess);
				}, receiveUserData: true, AuthTriggerType.connection_error, firstExecute: true);
			}
			else
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.APIManager>.Instance.CallRetry(apiCore);
			}
		}

		private void OnFinishRetryAuthentication<A, B>(APICore<A, B> apiCore, bool isSuccess)
		{
			if (isSuccess)
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.APIManager>.Instance.CallRetry(apiCore);
			}
			else
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.SceneManager>.Instance.RequestScene(SceneManager.Scene.Title);
			}
		}

		private void ErrorToTitle()
		{
			DialogUtility.ShowApiError1ButtonDialog("MSG_TO_TITLE", "WORD_OK", () =>
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.SceneManager>.Instance.RequestScene(SceneManager.Scene.Title);
			});
		}

		private void OpenStoreURL()
		{
			global::UnityEngine.Application.OpenURL("https://www.google.co.jp/");
		}

		[global::System.Runtime.CompilerServices.CompilerGeneratedAttribute]
		private sealed class _003C_003Ec__DisplayClass8_0<A, B>
		{
			public APICore<A, B> apiCore;

			public APIExecutor _003C_003E4__this;

			internal void _003COnApiFinished_003Eb__13()
			{
				apiCore.ExecuteBehaviourParam.OnInterruption?.Invoke();
			}

			internal void _003COnApiFinished_003Eb__10()
			{
				if (global::CP.SingletonMonoBehaviour<global::Sekai.SceneManager>.Instance.CurrentScene == SceneManager.Scene.OutGame)
				{
					if (ScreenManager.Instance.GetCurrentUIScreenType() != MenuScreenType.Home)
					{
						ScreenManager.Instance.ChangeUIScreen(MenuScreenType.Home);
					}
					apiCore.ExecuteBehaviourParam.OnInterruption?.Invoke();
				}
				else
				{
					OutGameController.BootData.BootScreenType = MenuScreenType.Home;
					global::CP.SingletonMonoBehaviour<global::Sekai.SceneManager>.Instance.RequestScene(SceneManager.Scene.OutGame);
				}
			}

			internal void _003COnApiFinished_003Eb__15()
			{
				APICore<A, B> aPICore = apiCore;
				if (aPICore.ExecuteBehaviourParam.ShowIndicator)
				{
					ScreenLayerNetworkIndicator screenLayerNetworkIndicator = ScreenManager.Instance.ShowNetworkIndicatorScreen(_003C_003E4__this);
					aPICore = apiCore;
				}
				aPICore.ExecuteBehaviourParam.OnRetry?.Invoke();
				_003C_003E4__this.ExecutingTapEnable(isEnable: false);
				_003C_003E4__this.CallRetry(apiCore);
			}
		}

		[global::System.Runtime.CompilerServices.CompilerGeneratedAttribute]
		private sealed class _003C_003Ec__DisplayClass8_1<A, B>
		{
			public APICoreParam.AfterInterruptionType interruptionType;

			public _003C_003Ec__DisplayClass8_0<A, B> CS_0024_003C_003E8__locals1;

			internal void _003COnApiFinished_003Eb__14()
			{
				CS_0024_003C_003E8__locals1.apiCore.ExecuteBehaviourParam.OnInterruption?.Invoke();
				if (interruptionType == APICoreParam.AfterInterruptionType.Restart)
				{
					CS_0024_003C_003E8__locals1._003C_003E4__this.ErrorToTitle();
				}
			}

			internal void _003COnApiFinished_003Eb__16()
			{
				CS_0024_003C_003E8__locals1.apiCore.ExecuteBehaviourParam.OnInterruption?.Invoke();
				if (interruptionType == APICoreParam.AfterInterruptionType.Restart)
				{
					CS_0024_003C_003E8__locals1._003C_003E4__this.ErrorToTitle();
				}
			}

			internal void _003COnApiFinished_003Eb__11()
			{
				CS_0024_003C_003E8__locals1.apiCore.ExecuteBehaviourParam.OnInterruption?.Invoke();
				if (interruptionType == APICoreParam.AfterInterruptionType.Restart)
				{
					CS_0024_003C_003E8__locals1._003C_003E4__this.ErrorToTitle();
				}
			}
		}

		[global::System.SerializableAttribute]
		[global::System.Runtime.CompilerServices.CompilerGeneratedAttribute]
		private sealed class _003C_003Ec__8<A, B>
		{
			public static readonly _003C_003Ec__8<A, B> _003C_003E9 = new _003C_003Ec__8<A, B>();

			public static global::System.Action _003C_003E9__8_0;

			public static global::System.Action _003C_003E9__8_1;

			public static global::System.Action _003C_003E9__8_2;

			public static global::System.Action _003C_003E9__8_3;

			public static global::System.Action _003C_003E9__8_4;

			public static global::System.Action _003C_003E9__8_5;

			public static global::System.Action _003C_003E9__8_12;

			public static global::System.Action _003C_003E9__8_6;

			public static global::System.Action _003C_003E9__8_7;

			public static global::System.Action _003C_003E9__8_8;

			public static global::System.Action _003C_003E9__8_9;

			internal void _003COnApiFinished_003Eb__8_0()
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.SceneManager>.Instance.RequestScene(SceneManager.Scene.Title);
			}

			internal void _003COnApiFinished_003Eb__8_1()
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.SceneManager>.Instance.RequestScene(SceneManager.Scene.Title);
			}

			internal void _003COnApiFinished_003Eb__8_2()
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.SceneManager>.Instance.RequestScene(SceneManager.Scene.Title);
			}

			internal void _003COnApiFinished_003Eb__8_3()
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.UserAccountManager>.Instance.ClearSignedCookieCache();
				global::CP.SingletonMonoBehaviour<global::Sekai.SceneManager>.Instance.RequestScene(SceneManager.Scene.Title);
			}

			internal void _003COnApiFinished_003Eb__8_4()
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.SceneManager>.Instance.RequestScene(SceneManager.Scene.Title);
			}

			internal void _003COnApiFinished_003Eb__8_5()
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.SceneManager>.Instance.RequestScene(SceneManager.Scene.Title);
			}

			internal void _003COnApiFinished_003Eb__8_12()
			{
				OutGameController.BootData.BootScreenType = MenuScreenType.Home;
				global::CP.SingletonMonoBehaviour<global::Sekai.SceneManager>.Instance.RequestScene(SceneManager.Scene.OutGame);
			}

			internal void _003COnApiFinished_003Eb__8_6()
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.SceneManager>.Instance.RequestScene(SceneManager.Scene.Title);
			}

			internal void _003COnApiFinished_003Eb__8_7()
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.SceneManager>.Instance.RequestScene(SceneManager.Scene.Title);
			}

			internal void _003COnApiFinished_003Eb__8_8()
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.SceneManager>.Instance.RequestScene(SceneManager.Scene.Title);
			}

			internal void _003COnApiFinished_003Eb__8_9()
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.SceneManager>.Instance.RequestScene(SceneManager.Scene.Title);
			}
		}

		[global::System.SerializableAttribute]
		[global::System.Runtime.CompilerServices.CompilerGeneratedAttribute]
		private sealed class _003C_003Ec
		{
			public static readonly _003C_003Ec _003C_003E9 = new _003C_003Ec();
		}
	}
}
