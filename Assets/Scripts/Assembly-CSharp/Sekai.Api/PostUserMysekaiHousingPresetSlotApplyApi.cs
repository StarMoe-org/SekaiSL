using System;
using Sekai.ApiData;

namespace Sekai.Api
{
	public sealed class PostUserMysekaiHousingPresetSlotApplyApi : global::Sekai.APICaller<global::Sekai.ApiData.UserMysekaiSiteHousingPresetSlotApplyRequest, global::Sekai.ApiData.UserMysekaiHousingEditLayoutResponse>
	{
		private readonly long userId;

		private readonly int mysekaiSiteHousingPresetGroupId;

		private readonly int slotNo;

		private readonly global::Sekai.ApiData.UserMysekaiSiteHousingPresetSlotApplyRequest userMysekaiSiteHousingPresetSlotApplyRequest;

		public PostUserMysekaiHousingPresetSlotApplyApi(long userId, int mysekaiSiteHousingPresetGroupId, int slotNo, global::Sekai.ApiData.UserMysekaiSiteHousingPresetSlotApplyRequest userMysekaiSiteHousingPresetSlotApplyRequest)
		{
			this.userMysekaiSiteHousingPresetSlotApplyRequest = userMysekaiSiteHousingPresetSlotApplyRequest;
			this.userId = userId;
			this.mysekaiSiteHousingPresetGroupId = mysekaiSiteHousingPresetGroupId;
			this.slotNo = slotNo;
		}

		public override string Execute(global::Sekai.APICore<global::Sekai.ApiData.UserMysekaiSiteHousingPresetSlotApplyRequest, global::Sekai.ApiData.UserMysekaiHousingEditLayoutResponse>.OnAPIEventHandler onCallBackResponse)
		{
			if (onCallBackResponse != null)
			{
				global::System.Delegate obj = global::System.Delegate.Combine(onFinishAPI, onCallBackResponse);
				if (obj is not null)
				{
					if (!(obj is global::Sekai.APICore<global::Sekai.ApiData.UserMysekaiSiteHousingPresetSlotApplyRequest, global::Sekai.ApiData.UserMysekaiHousingEditLayoutResponse>.OnAPIEventHandler onAPIEventHandler))
					{
						throw new global::System.InvalidCastException();
					}
					onFinishAPI = onAPIEventHandler;
					if (!(obj is global::Sekai.APICore<global::Sekai.ApiData.UserMysekaiSiteHousingPresetSlotApplyRequest, global::Sekai.ApiData.UserMysekaiHousingEditLayoutResponse>.OnAPIEventHandler))
					{
						throw new global::System.InvalidCastException();
					}
				}
				else
				{
					onFinishAPI = null;
				}
			}
			return Call($"user/{userId}/mysekai/housing/preset/{mysekaiSiteHousingPresetGroupId}/slot/{slotNo}/apply", global::Sekai.APICoreParam.Method.POST, userMysekaiSiteHousingPresetSlotApplyRequest, OnCallBack);
		}

		private void OnCallBack(global::Sekai.APICore<global::Sekai.ApiData.UserMysekaiSiteHousingPresetSlotApplyRequest, global::Sekai.ApiData.UserMysekaiHousingEditLayoutResponse> apiCore)
		{
			onFinishAPI?.Invoke(apiCore);
		}
	}
}
