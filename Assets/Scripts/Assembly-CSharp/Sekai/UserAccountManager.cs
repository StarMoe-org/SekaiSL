using System;
using CP;
using CP.API;
using Cysharp.Threading.Tasks;
using Sekai.Service;
using UnityEngine;

namespace Sekai
{
	public class UserAccountManager : global::CP.SingletonMonoBehaviour<global::Sekai.UserAccountManager>
	{
		private const string KEYCHAIN_SERVICE_NAME = "sekai";

		private const string KEYCHAIN_GUDID_KEY = "gudid";

		private const string KEY_INSTALL_ID = "SEKAI_ACCOUNT_INSTALL_ID";

		private const string KEY_USER_ID = "SEKAI_ACCOUNT_USER_ID";

		private const string KEY_MAC_ADDR = "SEKAI_MAC_ADDR";

		private const string KEY_CREDENTIAL = "SEKAI_CREDENTIAL";

		private const string KEY_SIGNED_COOKIE_CACHE = "SEKAI_SIGNED_COOKIE_CACHE";

		private const string KEY_SIGNED_COOKIE_CACHE_EXPIRE = "SEKAI_SIGNED_COOKIE_CACHE_EXPIRE";

		public const string RESPONSE_HEADER_COOKIE = "Set-Cookie";

		public const string SIGNED_COOKIE_HEADER_PARAM = "Cookie";

		private UserAccountData data;

		private string installId;

		private string idfa = string.Empty;

		private string keychainUdid = string.Empty;

		private string macAddr = string.Empty;

		private string signedCookieSignature = string.Empty;

		private global::System.Action<bool> onFinishedRegisterUser;

		private global::System.Action<bool, bool, string, global::Sekai.UserBanInfo, string[]> onFinishedAuthUser;

		private bool loginCompleted;

		private bool paramCompleted;

		private AccountDeviceIdData deviceIdData;

		public UserAccountData Data => data;

		public string InstallId => installId;

		public string DeviceId => deviceIdData?.DeviceId;

		public string Idfa => idfa;

		public string KeychainUdid => keychainUdid;

		public string MacAddr => macAddr;

		public string SignedCookieSignature
		{
			get => signedCookieSignature;
			set => signedCookieSignature = value ?? string.Empty;
		}

		public bool Exists
		{
			get
			{
				UserAccountData userAccountData = data;
				if (userAccountData != null)
				{
					return userAccountData.UserId != 0L;
				}
				return false;
			}
		}

		public bool IsLogin
		{
			get
			{
				UserAccountData userAccountData = data;
				if (userAccountData != null)
				{
					if (userAccountData.UserId == 0L)
					{
						return false;
					}
					return loginCompleted;
				}
				return false;
			}
		}

		public bool IsStreamingLiveForceEnter { get; private set; }

		public override void OnInitialize()
		{
			paramCompleted = false;
			LoadOrCreateInstallId();
			Load();
			loginCompleted = false;
		}

		public void Load()
		{
			loginCompleted = false;
			try
			{
				data = new UserAccountData();
				data.UserId = GetStringToLong("SEKAI_ACCOUNT_USER_ID");
				data.Credential = GetString("SEKAI_CREDENTIAL");
				deviceIdData = AccountDeviceIdData.LoadFromStorage();
			}
			catch (global::System.Exception exception)
			{
				global::CP.LogUtility.LogException(exception);
			}
		}

		public void LoadOrCreateInstallId()
		{
			try
			{
				installId = GetString("SEKAI_ACCOUNT_INSTALL_ID");
				if (string.IsNullOrEmpty(installId))
				{
					installId = global::System.Guid.NewGuid().ToString();
					global::UnityEngine.PlayerPrefs.SetString("SEKAI_ACCOUNT_INSTALL_ID", installId);
				}
			}
			catch (global::System.Exception exception)
			{
				global::CP.LogUtility.LogException(exception);
			}
		}

		public void LoadOrCreateGudids()
		{
			try
			{
				macAddr = GetString("SEKAI_MAC_ADDR");
				if (string.IsNullOrEmpty(macAddr))
				{
					
					if (!string.IsNullOrEmpty(macAddr))
					{
						global::UnityEngine.PlayerPrefs.SetString("SEKAI_MAC_ADDR", macAddr);
					}
				}
			}
			catch (global::System.Exception exception)
			{
				global::CP.LogUtility.LogException(exception);
			}
			if (keychainUdid == null)
			{
				keychainUdid = string.Empty;
			}
			if (idfa == null)
			{
				idfa = string.Empty;
			}
			if (macAddr == null)
			{
				macAddr = string.Empty;
			}
		}

		public void LoginCompleted()
		{
			loginCompleted = true;
		}

		public void Logout()
		{
			loginCompleted = false;
		}

		public void RegisterUser(global::System.Action<bool> onFinished)
		{
			onFinishedRegisterUser = onFinished;
			
			
		}

		private void OnFinishedPostUserAPI(APICore<UserAPIRequest, UserAPIResponse> apiCore)
		{
			try
			{
				if (apiCore.CurrentState != APIState.SuccessComplete)
				{
					return;
				}
				UserAPIResponse response = apiCore.Response;
				if (Create(response.userRegistration, response.credential))
				{
					onFinishedRegisterUser(obj: true);
					return;
				}
				Common1ButtonDialog common1ButtonDialog = ScreenManager.Instance.Show1ButtonDialog<Common1ButtonDialog>(DialogType.Common1ButtonDialog, "WORD_ERROR", "MSG_CREATE_ACCOUNT_ERROR", "WORD_OK", () =>
				{
					onFinishedRegisterUser(obj: false);
				});
			}
			catch (global::System.Exception exception)
			{
				global::CP.LogUtility.LogException(exception);
				onFinishedRegisterUser(obj: false);
			}
		}

		public void GetSignedCookieSigunature(global::System.Action<bool> onFinished, bool showErrorDialog = true)
		{
			string signedCookieCache = GetSignedCookieCache();
			if (string.IsNullOrEmpty(signedCookieCache))
			{
				
				
			}
			else
			{
				signedCookieSignature = signedCookieCache;
				onFinished?.Invoke(obj: true);
			}
		}

		private void SetSignedCookieCache(string cookie)
		{
			try
			{
				long num = TimeUtility.DateTimeToTimestamp(global::System.DateTime.Now.AddHours(3.0));
				global::UnityEngine.PlayerPrefs.SetString("SEKAI_SIGNED_COOKIE_CACHE", cookie);
				global::UnityEngine.PlayerPrefs.SetString("SEKAI_SIGNED_COOKIE_CACHE_EXPIRE", num.ToString());
				global::UnityEngine.PlayerPrefs.Save();
			}
			catch (global::System.Exception exception)
			{
				global::CP.LogUtility.LogException(exception);
			}
		}

		public void ClearSignedCookieCache()
		{
			global::UnityEngine.PlayerPrefs.DeleteKey("SEKAI_SIGNED_COOKIE_CACHE");
			global::UnityEngine.PlayerPrefs.DeleteKey("SEKAI_SIGNED_COOKIE_CACHE_EXPIRE");
			global::UnityEngine.PlayerPrefs.Save();
		}

		public string GetSignedCookieCache()
		{
			string result;
			if (global::UnityEngine.PlayerPrefs.HasKey("SEKAI_SIGNED_COOKIE_CACHE"))
			{
				result = global::UnityEngine.PlayerPrefs.GetString("SEKAI_SIGNED_COOKIE_CACHE");
				if (long.TryParse(global::UnityEngine.PlayerPrefs.GetString("SEKAI_SIGNED_COOKIE_CACHE_EXPIRE"), out var result2))
				{
					if (TimeUtility.DateTimeToTimestamp(global::System.DateTime.Now) > result2)
					{
						ClearSignedCookieCache();
						result = string.Empty;
					}
				}
				else
				{
					ClearSignedCookieCache();
					result = string.Empty;
				}
			}
			else
			{
				result = string.Empty;
			}
			return result;
		}

		public void Authentication(global::System.Action<bool, bool, string, global::Sekai.UserBanInfo, string[]> onFinished, bool receiveUserData, AuthTriggerType authTriggerType, bool firstExecute = false)
		{
			onFinishedAuthUser = onFinished;
			UserAccountData userAccountData = data;
			
			APIExecutor aPIExecutor = APIExecutor.Instance;
			APICore<UserAuthRequest, UserAuthResponse>.OnAPIEventHandler onCallBackResponse = OnFinishedPutUserAuthAPI;
			global::System.Action onInterruption = OnFailedAuthAPI;
			if (firstExecute)
			{
				
			}
			else
			{
				
			}
		}

		public void AuthenticationIgnoreRuleAgreement(global::System.Action<bool, bool, string, global::Sekai.UserBanInfo, string[]> onFinished, bool receiveUserData)
		{
			onFinishedAuthUser = onFinished;
			UserAccountData userAccountData = data;
			
			
		}

		public void UpdateDeviceId(string newDeviceId)
		{
			try
			{
				if (!string.IsNullOrEmpty(newDeviceId) && deviceIdData.DeviceId != newDeviceId)
				{
					deviceIdData.DeviceId = newDeviceId;
					AccountDeviceIdData.SaveToStorage(deviceIdData);
				}
			}
			catch (global::System.Exception exception)
			{
				global::CP.LogUtility.LogException(exception);
			}
		}

		public global::Cysharp.Threading.Tasks.UniTask<global::Sekai.APICore<global::Sekai.RuleAgreementRequest, global::Sekai.SuiteUserCommonResponse>> UserRuleAgreementAsync(AgreementRuleType[] ruleTypes)
		{
			return new global::Sekai.Service.RuleAgreementService().PutUserRuleAgreementsAsync(ruleTypes, OnFailedAuthAPI);
		}

		private APIErrorHandleActionAssign ErrorHandledAuthentication(global::CP.UnityWebRequestClient httpInfo, ClientErrorInfomation clientErrorInfo)
		{
			switch (httpInfo.ResultInfo.StatusCode)
			{
			case 404:
			{
				Common1ButtonDialog common1ButtonDialog = ScreenManager.Instance.Show1ButtonDialog<Common1ButtonDialog>(DialogType.Common1ButtonDialog, "WORD_CONFIRM", "MSG_NONE_USER", "WORD_CLOSE", () =>
				{
					global::CP.SingletonMonoBehaviour<global::Sekai.SceneManager>.Instance.RequestScene(SceneManager.Scene.Title);
				}, DisplayLayerType.Layer_Overlay);
				return new APIErrorHandleActionAssign("200 ok", APICoreParam.AfterErrorDetectionType.Through, APICoreParam.AfterInterruptionType.Restart);
			}
			case 403:
			{
				SubWindowDialog subWindowDialog = ScreenManager.Instance.ShowSubWindowDialog<SubWindowDialog>(WordingManager.Get("MSG_CREDENTIAL_ERROR"), () =>
				{
					global::CP.SingletonMonoBehaviour<global::Sekai.SceneManager>.Instance.RequestScene(SceneManager.Scene.Title);
				}, allowCloseExternal: true, DialogType.SubWindowDialog, DisplayLayerType.Layer_Overlay);
				return new APIErrorHandleActionAssign("200 ok", APICoreParam.AfterErrorDetectionType.Through, APICoreParam.AfterInterruptionType.Stay);
			}
			case 426:
			{
				Common1ButtonDialog common1ButtonDialog2 = ScreenManager.Instance.Show1ButtonDialog<Common1ButtonDialog>(DialogType.Common1ButtonDialog, "WORD_UPDATE", "MSG_API_UPDATE_APPLICATION", "WORD_UPDATE", () =>
				{
					OpenStore();
					global::CP.SingletonMonoBehaviour<global::Sekai.SceneManager>.Instance.RequestScene(SceneManager.Scene.Title);
				}, DisplayLayerType.Layer_Overlay);
				return new APIErrorHandleActionAssign("200 ok", APICoreParam.AfterErrorDetectionType.Through, APICoreParam.AfterInterruptionType.Stay);
			}
			default:
				return null;
			case 405:
			{
				
				
				return new APIErrorHandleActionAssign("200 ok", APICoreParam.AfterErrorDetectionType.Through, APICoreParam.AfterInterruptionType.Stay);
			}
			}
		}

		private void OpenStore()
		{
			global::UnityEngine.Application.OpenURL("https://play.google.com/store/apps/details?id=com.sega.pjsekai");
		}

		private void OnFinishedPutUserAuthAPI(APICore<UserAuthRequest, UserAuthResponse> apiCore)
		{
			try
			{
				if (apiCore.CurrentState == APIState.SuccessComplete)
				{
					UserAuthResponse response = apiCore.Response;
					bool isStreamingVirtualLiveForceOpenUser = response.isStreamingVirtualLiveForceOpenUser;
					global::System.Action<bool, bool, string, global::Sekai.UserBanInfo, string[]> action = onFinishedAuthUser;
					IsStreamingLiveForceEnter = isStreamingVirtualLiveForceOpenUser;
					action(arg1: true, arg2: false, response.removeAssetVersion, response.userBanInfo, response.suiteMasterSplitPath);
				}
				else if (apiCore.Result.State == APIState.UpdateRuleAgreementRequired)
				{
					onFinishedAuthUser(arg1: true, arg2: true, null, null, null);
				}
			}
			catch (global::System.Exception exception)
			{
				global::CP.LogUtility.LogException(exception);
				onFinishedAuthUser(arg1: false, arg2: false, null, null, null);
			}
		}

		private void OnFailedAuthAPI()
		{
			Common1ButtonDialog common1ButtonDialog = ScreenManager.Instance.Show1ButtonDialog<Common1ButtonDialog>(DialogType.Common1ButtonDialog, "WORD_ERROR", "MSG_AUTH_ACCOUNT_ERROR", "WORD_OK", () =>
			{
				onFinishedAuthUser(arg1: false, arg2: false, null, null, null);
			});
		}

		public void ExecuteGetUserGameData(global::System.Action<bool> onFinished)
		{
			
			
		}

		public bool Create(UserRegistration apiResponse, string credential)
		{
			try
			{
				data = new UserAccountData();
				UserAccountData userAccountData = data;
				long userId = apiResponse.userId;
				userAccountData.Credential = credential;
				userAccountData.UserId = userId;
				Save();
			}
			catch (global::System.Exception exception)
			{
				global::CP.LogUtility.LogException(exception);
				return false;
			}
			return true;
		}

		public bool Create(long userId, string credential)
		{
			try
			{
				data = new UserAccountData();
				UserAccountData userAccountData = data;
				userAccountData.Credential = credential;
				userAccountData.UserId = userId;
				Save();
			}
			catch (global::System.Exception exception)
			{
				global::CP.LogUtility.LogException(exception);
				return false;
			}
			return true;
		}

		public void Save()
		{
			UserAccountData userAccountData = data;
			if (userAccountData == null)
			{
				return;
			}
			try
			{
				long userId = userAccountData.UserId;
				if (userId != 0L)
				{
					global::UnityEngine.PlayerPrefs.SetString("SEKAI_ACCOUNT_USER_ID", userId.ToString());
					userAccountData = data;
				}
				if (!string.IsNullOrEmpty(userAccountData.Credential))
				{
					global::UnityEngine.PlayerPrefs.SetString("SEKAI_CREDENTIAL", data.Credential);
				}
				global::UnityEngine.PlayerPrefs.Save();
			}
			catch (global::System.Exception exception)
			{
				global::CP.LogUtility.LogException(exception);
				throw;
			}
		}

		public void Delete()
		{
			try
			{
				global::UnityEngine.PlayerPrefs.DeleteKey("SEKAI_ACCOUNT_USER_ID");
				global::UnityEngine.PlayerPrefs.DeleteKey("SEKAI_CREDENTIAL");
				global::UnityEngine.PlayerPrefs.Save();
				AccountDeviceIdData.Delete();
				UserMvDeckData.Delete();
				StampViewLocalSetting.Delete();
				Load();
			}
			catch (global::System.Exception exception)
			{
				global::CP.LogUtility.LogException(exception);
				return;
			}
			loginCompleted = false;
		}

		private string GetString(string key)
		{
			if (global::UnityEngine.PlayerPrefs.HasKey(key))
			{
				return global::UnityEngine.PlayerPrefs.GetString(key);
			}
			return string.Empty;
		}

		private int GetInt(string key)
		{
			if (global::UnityEngine.PlayerPrefs.HasKey(key))
			{
				return global::UnityEngine.PlayerPrefs.GetInt(key);
			}
			return 0;
		}

		private long GetStringToLong(string key)
		{
			string text = GetString(key);
			if (string.IsNullOrEmpty(text))
			{
				return 0L;
			}
			bool flag = long.TryParse(text, out var result);
			return result;
		}

		private ulong GetStringToULong(string key)
		{
			string text = GetString(key);
			if (string.IsNullOrEmpty(text))
			{
				return 0uL;
			}
			bool flag = ulong.TryParse(text, out var result);
			return result;
		}

		private float GetFloat(string key)
		{
			if (global::UnityEngine.PlayerPrefs.HasKey(key))
			{
				return global::UnityEngine.PlayerPrefs.GetFloat(key);
			}
			return 0f;
		}

		public void SendParam()
		{
			if (!paramCompleted)
			{
				ACUtility.SendStatus();
				paramCompleted = true;
			}
			ExecuteIntegrityAPI().Forget();
		}

		public void DumpDeviceInfo()
		{
			string text = string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Empty + $"deviceName:{(global::UnityEngine.SystemInfo.deviceName)}\n", $"deviceModel:{(global::UnityEngine.SystemInfo.deviceModel)}\n"), $"operatingSystem:{(global::UnityEngine.SystemInfo.operatingSystem)}\n"), $"deviceType:{(global::UnityEngine.SystemInfo.deviceType)}\n"), $"graphicsDeviceName:{(global::UnityEngine.SystemInfo.graphicsDeviceName)}\n"), $"CPU:{(global::UnityEngine.SystemInfo.processorType)}\n"), $"Core:{(global::UnityEngine.SystemInfo.processorCount)}\n"), $"Frequeny:{(global::UnityEngine.SystemInfo.processorFrequency)}MHz\n"), $"RAM:{(global::UnityEngine.SystemInfo.systemMemorySize)}MB\n");
			global::UnityEngine.Resolution currentResolution = global::UnityEngine.Screen.currentResolution;
			string text2 = string.Concat(string.Concat(string.Concat(text + $"Resolution:{currentResolution.width}x{currentResolution.height}\n", $"RefreshRate:{currentResolution.refreshRate}Hz\n"), $"batteryLevel:{(global::UnityEngine.SystemInfo.batteryLevel * 100f):##.#}%\n"), $"batteryStatus:{(global::UnityEngine.SystemInfo.batteryStatus)}\n");
		}

		private async global::Cysharp.Threading.Tasks.UniTask ExecuteIntegrityAPI()
		{
			long nowTime = TimeUtility.GetCurrentTimestamp();
			ACLocalCacheData cacheData = ACLocalCacheData.LoadFromStorage();
			ulong registeredAt = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.Information.userRegistration.registeredAt;
			long num = nowTime;
			if (num >= (long)(registeredAt + 86400000L) && num >= cacheData.LastSNCAt + 86400000L)
			{
				
				
				ACLocalCacheData aCLocalCacheData = cacheData;
				aCLocalCacheData.LastSNCAt = nowTime;
				ACLocalCacheData.SaveToStorage(aCLocalCacheData);
			}
		}
	}
}
