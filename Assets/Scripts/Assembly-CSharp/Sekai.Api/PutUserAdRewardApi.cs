using System;
using Sekai.ApiData;

namespace Sekai.Api
{
	public sealed class PutUserAdRewardApi : global::Sekai.APICaller<global::Sekai.ApiData.UserAdRewardPutRequest, global::Sekai.ApiData.UserAdRewardPutResponse>
	{
		private readonly long userId;

		private readonly int id;

		private readonly global::Sekai.ApiData.UserAdRewardPutRequest userAdRewardPutRequest;

		public PutUserAdRewardApi(long userId, int id, global::Sekai.ApiData.UserAdRewardPutRequest userAdRewardPutRequest)
		{
			this.userAdRewardPutRequest = userAdRewardPutRequest;
			this.userId = userId;
			this.id = id;
		}

		public override string Execute(global::Sekai.APICore<global::Sekai.ApiData.UserAdRewardPutRequest, global::Sekai.ApiData.UserAdRewardPutResponse>.OnAPIEventHandler onCallBackResponse)
		{
			if (onCallBackResponse != null)
			{
				global::System.Delegate obj = global::System.Delegate.Combine(onFinishAPI, onCallBackResponse);
				if (obj is not null)
				{
					if (!(obj is global::Sekai.APICore<global::Sekai.ApiData.UserAdRewardPutRequest, global::Sekai.ApiData.UserAdRewardPutResponse>.OnAPIEventHandler onAPIEventHandler))
					{
						throw new global::System.InvalidCastException();
					}
					onFinishAPI = onAPIEventHandler;
					if (!(obj is global::Sekai.APICore<global::Sekai.ApiData.UserAdRewardPutRequest, global::Sekai.ApiData.UserAdRewardPutResponse>.OnAPIEventHandler))
					{
						throw new global::System.InvalidCastException();
					}
				}
				else
				{
					onFinishAPI = null;
				}
			}
			return Call($"user/{userId}/ad-reward/{id}", global::Sekai.APICoreParam.Method.PUT, userAdRewardPutRequest, OnCallBack);
		}

		private void OnCallBack(global::Sekai.APICore<global::Sekai.ApiData.UserAdRewardPutRequest, global::Sekai.ApiData.UserAdRewardPutResponse> apiCore)
		{
			onFinishAPI?.Invoke(apiCore);
		}
	}
}
