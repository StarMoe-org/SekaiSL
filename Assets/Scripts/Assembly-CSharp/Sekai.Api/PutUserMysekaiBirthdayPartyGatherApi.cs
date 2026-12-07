using System;
using Sekai.ApiData;

namespace Sekai.Api
{
	public sealed class PutUserMysekaiBirthdayPartyGatherApi : global::Sekai.APICaller<global::Sekai.ApiData.UserBirthdayPartyGatherRequest, global::Sekai.ApiData.UserBirthdayPartyGatherResponse>
	{
		private readonly long userId;

		private readonly global::Sekai.ApiData.UserBirthdayPartyGatherRequest userBirthdayPartyGatherRequest;

		public PutUserMysekaiBirthdayPartyGatherApi(long userId, global::Sekai.ApiData.UserBirthdayPartyGatherRequest userBirthdayPartyGatherRequest)
		{
			this.userBirthdayPartyGatherRequest = userBirthdayPartyGatherRequest;
			this.userId = userId;
		}

		public override string Execute(global::Sekai.APICore<global::Sekai.ApiData.UserBirthdayPartyGatherRequest, global::Sekai.ApiData.UserBirthdayPartyGatherResponse>.OnAPIEventHandler onCallBackResponse)
		{
			if (onCallBackResponse != null)
			{
				global::System.Delegate obj = global::System.Delegate.Combine(onFinishAPI, onCallBackResponse);
				if (obj is not null)
				{
					if (!(obj is global::Sekai.APICore<global::Sekai.ApiData.UserBirthdayPartyGatherRequest, global::Sekai.ApiData.UserBirthdayPartyGatherResponse>.OnAPIEventHandler onAPIEventHandler))
					{
						throw new global::System.InvalidCastException();
					}
					onFinishAPI = onAPIEventHandler;
					if (!(obj is global::Sekai.APICore<global::Sekai.ApiData.UserBirthdayPartyGatherRequest, global::Sekai.ApiData.UserBirthdayPartyGatherResponse>.OnAPIEventHandler))
					{
						throw new global::System.InvalidCastException();
					}
				}
				else
				{
					onFinishAPI = null;
				}
			}
			return Call($"user/{userId}/mysekai/birthday-party/gather", global::Sekai.APICoreParam.Method.PUT, userBirthdayPartyGatherRequest, OnCallBack);
		}

		private void OnCallBack(global::Sekai.APICore<global::Sekai.ApiData.UserBirthdayPartyGatherRequest, global::Sekai.ApiData.UserBirthdayPartyGatherResponse> apiCore)
		{
			onFinishAPI?.Invoke(apiCore);
		}
	}
}
