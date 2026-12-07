using System;
using Sekai.ApiData;

namespace Sekai.Api
{
	public sealed class PostUserMysekaiGateChangeApi : global::Sekai.APICaller<global::Sekai.ApiData.UserMysekaiGateChangeGateRequest, global::Sekai.ApiData.UserMysekaiGateCharacterVisitResponse>
	{
		private readonly long userId;

		private readonly global::Sekai.ApiData.UserMysekaiGateChangeGateRequest userMysekaiGateChangeGateRequest;

		public PostUserMysekaiGateChangeApi(long userId, global::Sekai.ApiData.UserMysekaiGateChangeGateRequest userMysekaiGateChangeGateRequest)
		{
			this.userMysekaiGateChangeGateRequest = userMysekaiGateChangeGateRequest;
			this.userId = userId;
		}

		public override string Execute(global::Sekai.APICore<global::Sekai.ApiData.UserMysekaiGateChangeGateRequest, global::Sekai.ApiData.UserMysekaiGateCharacterVisitResponse>.OnAPIEventHandler onCallBackResponse)
		{
			if (onCallBackResponse != null)
			{
				global::System.Delegate obj = global::System.Delegate.Combine(onFinishAPI, onCallBackResponse);
				if (obj is not null)
				{
					if (!(obj is global::Sekai.APICore<global::Sekai.ApiData.UserMysekaiGateChangeGateRequest, global::Sekai.ApiData.UserMysekaiGateCharacterVisitResponse>.OnAPIEventHandler onAPIEventHandler))
					{
						throw new global::System.InvalidCastException();
					}
					onFinishAPI = onAPIEventHandler;
					if (!(obj is global::Sekai.APICore<global::Sekai.ApiData.UserMysekaiGateChangeGateRequest, global::Sekai.ApiData.UserMysekaiGateCharacterVisitResponse>.OnAPIEventHandler))
					{
						throw new global::System.InvalidCastException();
					}
				}
				else
				{
					onFinishAPI = null;
				}
			}
			return Call($"user/{userId}/mysekai/gate/change", global::Sekai.APICoreParam.Method.POST, userMysekaiGateChangeGateRequest, OnCallBack);
		}

		private void OnCallBack(global::Sekai.APICore<global::Sekai.ApiData.UserMysekaiGateChangeGateRequest, global::Sekai.ApiData.UserMysekaiGateCharacterVisitResponse> apiCore)
		{
			onFinishAPI?.Invoke(apiCore);
		}
	}
}
