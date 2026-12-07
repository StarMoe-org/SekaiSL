using System;
using CP;
using Sekai.ApiData;

namespace Sekai.Api
{
	public sealed class PostUserMysekaiHousingPresetSlotRenameApi : global::Sekai.APICaller<global::Sekai.ApiData.UserMysekaiSiteHousingPresetSlotNameSaveRequest, global::Sekai.SuiteUser>
	{
		private readonly long userId;

		private readonly global::Sekai.ApiData.UserMysekaiSiteHousingPresetSlotNameSaveRequest userMysekaiSiteHousingPresetSlotNameSaveRequest;

		public PostUserMysekaiHousingPresetSlotRenameApi(long userId, global::Sekai.ApiData.UserMysekaiSiteHousingPresetSlotNameSaveRequest userMysekaiSiteHousingPresetSlotNameSaveRequest)
		{
			this.userMysekaiSiteHousingPresetSlotNameSaveRequest = userMysekaiSiteHousingPresetSlotNameSaveRequest;
			this.userId = userId;
		}

		public override string Execute(global::Sekai.APICore<global::Sekai.ApiData.UserMysekaiSiteHousingPresetSlotNameSaveRequest, global::Sekai.SuiteUser>.OnAPIEventHandler onCallBackResponse)
		{
			if (onCallBackResponse != null)
			{
				global::System.Delegate obj = global::System.Delegate.Combine(onFinishAPI, onCallBackResponse);
				if (obj is not null)
				{
					if (!(obj is global::Sekai.APICore<global::Sekai.ApiData.UserMysekaiSiteHousingPresetSlotNameSaveRequest, global::Sekai.SuiteUser>.OnAPIEventHandler onAPIEventHandler))
					{
						throw new global::System.InvalidCastException();
					}
					onFinishAPI = onAPIEventHandler;
					if (!(obj is global::Sekai.APICore<global::Sekai.ApiData.UserMysekaiSiteHousingPresetSlotNameSaveRequest, global::Sekai.SuiteUser>.OnAPIEventHandler))
					{
						throw new global::System.InvalidCastException();
					}
				}
				else
				{
					onFinishAPI = null;
				}
			}
			return Call($"user/{userId}/mysekai/housing/preset/slot/rename", global::Sekai.APICoreParam.Method.POST, userMysekaiSiteHousingPresetSlotNameSaveRequest, OnCallBack);
		}

		private void OnCallBack(global::Sekai.APICore<global::Sekai.ApiData.UserMysekaiSiteHousingPresetSlotNameSaveRequest, global::Sekai.SuiteUser> apiCore)
		{
			if (apiCore.Result.State == global::Sekai.APIState.SuccessComplete)
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.UpdateAll(apiCore.Response);
			}
			onFinishAPI?.Invoke(apiCore);
		}
	}
}
