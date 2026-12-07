using System;
using CP;
using Sekai.ApiData;

namespace Sekai.Api
{
	public sealed class PostUserMysekaiHousingPresetSlotApi : global::Sekai.APICaller<global::Sekai.ApiData.UserMysekaiSiteHousingPresetSaveRequest, global::Sekai.SuiteUser>
	{
		private readonly long userId;

		private readonly int mysekaiSiteHousingPresetGroupId;

		private readonly int slotNo;

		private readonly global::Sekai.ApiData.UserMysekaiSiteHousingPresetSaveRequest userMysekaiSiteHousingPresetSaveRequest;

		public PostUserMysekaiHousingPresetSlotApi(long userId, int mysekaiSiteHousingPresetGroupId, int slotNo, global::Sekai.ApiData.UserMysekaiSiteHousingPresetSaveRequest userMysekaiSiteHousingPresetSaveRequest)
		{
			this.userMysekaiSiteHousingPresetSaveRequest = userMysekaiSiteHousingPresetSaveRequest;
			this.userId = userId;
			this.mysekaiSiteHousingPresetGroupId = mysekaiSiteHousingPresetGroupId;
			this.slotNo = slotNo;
		}

		public override string Execute(global::Sekai.APICore<global::Sekai.ApiData.UserMysekaiSiteHousingPresetSaveRequest, global::Sekai.SuiteUser>.OnAPIEventHandler onCallBackResponse)
		{
			if (onCallBackResponse != null)
			{
				global::System.Delegate obj = global::System.Delegate.Combine(onFinishAPI, onCallBackResponse);
				if (obj is not null)
				{
					if (!(obj is global::Sekai.APICore<global::Sekai.ApiData.UserMysekaiSiteHousingPresetSaveRequest, global::Sekai.SuiteUser>.OnAPIEventHandler onAPIEventHandler))
					{
						throw new global::System.InvalidCastException();
					}
					onFinishAPI = onAPIEventHandler;
					if (!(obj is global::Sekai.APICore<global::Sekai.ApiData.UserMysekaiSiteHousingPresetSaveRequest, global::Sekai.SuiteUser>.OnAPIEventHandler))
					{
						throw new global::System.InvalidCastException();
					}
				}
				else
				{
					onFinishAPI = null;
				}
			}
			return Call($"user/{userId}/mysekai/housing/preset/{mysekaiSiteHousingPresetGroupId}/slot/{slotNo}", global::Sekai.APICoreParam.Method.POST, userMysekaiSiteHousingPresetSaveRequest, OnCallBack);
		}

		private void OnCallBack(global::Sekai.APICore<global::Sekai.ApiData.UserMysekaiSiteHousingPresetSaveRequest, global::Sekai.SuiteUser> apiCore)
		{
			if (apiCore.Result.State == global::Sekai.APIState.SuccessComplete)
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.UpdateAll(apiCore.Response);
			}
			onFinishAPI?.Invoke(apiCore);
		}
	}
}
