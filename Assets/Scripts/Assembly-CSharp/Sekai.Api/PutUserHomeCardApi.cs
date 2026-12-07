using System;
using Sekai.ApiData;

namespace Sekai.Api
{
	public sealed class PutUserHomeCardApi : global::Sekai.APICaller<global::Sekai.ApiData.UserHomeCardRequest, global::Sekai.ApiData.UserHomeCardResponse>
	{
		private readonly long userId;

		private readonly global::Sekai.ApiData.UserHomeCardRequest userHomeCardRequest;

		public PutUserHomeCardApi(long userId, global::Sekai.ApiData.UserHomeCardRequest userHomeCardRequest)
		{
			this.userHomeCardRequest = userHomeCardRequest;
			this.userId = userId;
		}

		public override string Execute(global::Sekai.APICore<global::Sekai.ApiData.UserHomeCardRequest, global::Sekai.ApiData.UserHomeCardResponse>.OnAPIEventHandler onCallBackResponse)
		{
			if (onCallBackResponse != null)
			{
				global::System.Delegate obj = global::System.Delegate.Combine(onFinishAPI, onCallBackResponse);
				if (obj is not null)
				{
					if (!(obj is global::Sekai.APICore<global::Sekai.ApiData.UserHomeCardRequest, global::Sekai.ApiData.UserHomeCardResponse>.OnAPIEventHandler onAPIEventHandler))
					{
						throw new global::System.InvalidCastException();
					}
					onFinishAPI = onAPIEventHandler;
					if (!(obj is global::Sekai.APICore<global::Sekai.ApiData.UserHomeCardRequest, global::Sekai.ApiData.UserHomeCardResponse>.OnAPIEventHandler))
					{
						throw new global::System.InvalidCastException();
					}
				}
				else
				{
					onFinishAPI = null;
				}
			}
			return Call($"user/{userId}/home-card", global::Sekai.APICoreParam.Method.PUT, userHomeCardRequest, OnCallBack);
		}

		private void OnCallBack(global::Sekai.APICore<global::Sekai.ApiData.UserHomeCardRequest, global::Sekai.ApiData.UserHomeCardResponse> apiCore)
		{
			onFinishAPI?.Invoke(apiCore);
		}
	}
}
