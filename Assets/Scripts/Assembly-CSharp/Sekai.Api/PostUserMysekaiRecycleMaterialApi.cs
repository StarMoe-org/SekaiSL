using System;
using Sekai.ApiData;

namespace Sekai.Api
{
	public sealed class PostUserMysekaiRecycleMaterialApi : global::Sekai.APICaller<global::Sekai.ApiData.UserMysekaiRecycleMaterialRequest, global::Sekai.ApiData.UserMysekaiRecycleResponse>
	{
		private readonly long userId;

		private readonly global::Sekai.ApiData.UserMysekaiRecycleMaterialRequest userMysekaiRecycleMaterialRequest;

		public PostUserMysekaiRecycleMaterialApi(long userId, global::Sekai.ApiData.UserMysekaiRecycleMaterialRequest userMysekaiRecycleMaterialRequest)
		{
			this.userMysekaiRecycleMaterialRequest = userMysekaiRecycleMaterialRequest;
			this.userId = userId;
		}

		public override string Execute(global::Sekai.APICore<global::Sekai.ApiData.UserMysekaiRecycleMaterialRequest, global::Sekai.ApiData.UserMysekaiRecycleResponse>.OnAPIEventHandler onCallBackResponse)
		{
			if (onCallBackResponse != null)
			{
				global::System.Delegate obj = global::System.Delegate.Combine(onFinishAPI, onCallBackResponse);
				if (obj is not null)
				{
					if (!(obj is global::Sekai.APICore<global::Sekai.ApiData.UserMysekaiRecycleMaterialRequest, global::Sekai.ApiData.UserMysekaiRecycleResponse>.OnAPIEventHandler onAPIEventHandler))
					{
						throw new global::System.InvalidCastException();
					}
					onFinishAPI = onAPIEventHandler;
					if (!(obj is global::Sekai.APICore<global::Sekai.ApiData.UserMysekaiRecycleMaterialRequest, global::Sekai.ApiData.UserMysekaiRecycleResponse>.OnAPIEventHandler))
					{
						throw new global::System.InvalidCastException();
					}
				}
				else
				{
					onFinishAPI = null;
				}
			}
			return Call($"user/{userId}/mysekai/recycle/material", global::Sekai.APICoreParam.Method.POST, userMysekaiRecycleMaterialRequest, OnCallBack);
		}

		private void OnCallBack(global::Sekai.APICore<global::Sekai.ApiData.UserMysekaiRecycleMaterialRequest, global::Sekai.ApiData.UserMysekaiRecycleResponse> apiCore)
		{
			onFinishAPI?.Invoke(apiCore);
		}
	}
}
