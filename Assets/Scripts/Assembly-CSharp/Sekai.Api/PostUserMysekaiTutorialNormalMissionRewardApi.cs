using System;
using Sekai.ApiData;

namespace Sekai.Api
{
	public sealed class PostUserMysekaiTutorialNormalMissionRewardApi : global::Sekai.APICaller<global::Sekai.ApiData.UserMysekaiNormalMissionRewardRequest, global::Sekai.ApiData.UserMysekaiNormalMissionRewardResponse>
	{
		private readonly long userId;

		private readonly global::Sekai.ApiData.UserMysekaiNormalMissionRewardRequest userMysekaiNormalMissionRewardRequest;

		public PostUserMysekaiTutorialNormalMissionRewardApi(long userId, global::Sekai.ApiData.UserMysekaiNormalMissionRewardRequest userMysekaiNormalMissionRewardRequest)
		{
			this.userMysekaiNormalMissionRewardRequest = userMysekaiNormalMissionRewardRequest;
			this.userId = userId;
		}

		public override string Execute(global::Sekai.APICore<global::Sekai.ApiData.UserMysekaiNormalMissionRewardRequest, global::Sekai.ApiData.UserMysekaiNormalMissionRewardResponse>.OnAPIEventHandler onCallBackResponse)
		{
			if (onCallBackResponse != null)
			{
				global::System.Delegate obj = global::System.Delegate.Combine(onFinishAPI, onCallBackResponse);
				if (obj is not null)
				{
					if (!(obj is global::Sekai.APICore<global::Sekai.ApiData.UserMysekaiNormalMissionRewardRequest, global::Sekai.ApiData.UserMysekaiNormalMissionRewardResponse>.OnAPIEventHandler onAPIEventHandler))
					{
						throw new global::System.InvalidCastException();
					}
					onFinishAPI = onAPIEventHandler;
					if (!(obj is global::Sekai.APICore<global::Sekai.ApiData.UserMysekaiNormalMissionRewardRequest, global::Sekai.ApiData.UserMysekaiNormalMissionRewardResponse>.OnAPIEventHandler))
					{
						throw new global::System.InvalidCastException();
					}
				}
				else
				{
					onFinishAPI = null;
				}
			}
			return Call($"user/{userId}/mysekai/tutorial/normal-mission/reward", global::Sekai.APICoreParam.Method.POST, userMysekaiNormalMissionRewardRequest, OnCallBack);
		}

		private void OnCallBack(global::Sekai.APICore<global::Sekai.ApiData.UserMysekaiNormalMissionRewardRequest, global::Sekai.ApiData.UserMysekaiNormalMissionRewardResponse> apiCore)
		{
			onFinishAPI?.Invoke(apiCore);
		}
	}
}
