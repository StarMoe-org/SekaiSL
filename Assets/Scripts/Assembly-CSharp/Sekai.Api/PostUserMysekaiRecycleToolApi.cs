using System;
using Sekai.ApiData;

namespace Sekai.Api
{
	public sealed class PostUserMysekaiRecycleToolApi : global::Sekai.APICaller<global::Sekai.ApiData.UserMysekaiRecycleToolRequest, global::Sekai.ApiData.UserMysekaiRecycleResponse>
	{
		private readonly long userId;

		private readonly global::Sekai.ApiData.UserMysekaiRecycleToolRequest userMysekaiRecycleToolRequest;

		public PostUserMysekaiRecycleToolApi(long userId, global::Sekai.ApiData.UserMysekaiRecycleToolRequest userMysekaiRecycleToolRequest)
		{
			this.userMysekaiRecycleToolRequest = userMysekaiRecycleToolRequest;
			this.userId = userId;
		}

		public override string Execute(global::Sekai.APICore<global::Sekai.ApiData.UserMysekaiRecycleToolRequest, global::Sekai.ApiData.UserMysekaiRecycleResponse>.OnAPIEventHandler onCallBackResponse)
		{
			if (onCallBackResponse != null)
			{
				global::System.Delegate obj = global::System.Delegate.Combine(onFinishAPI, onCallBackResponse);
				if (obj is not null)
				{
					if (!(obj is global::Sekai.APICore<global::Sekai.ApiData.UserMysekaiRecycleToolRequest, global::Sekai.ApiData.UserMysekaiRecycleResponse>.OnAPIEventHandler onAPIEventHandler))
					{
						throw new global::System.InvalidCastException();
					}
					onFinishAPI = onAPIEventHandler;
					if (!(obj is global::Sekai.APICore<global::Sekai.ApiData.UserMysekaiRecycleToolRequest, global::Sekai.ApiData.UserMysekaiRecycleResponse>.OnAPIEventHandler))
					{
						throw new global::System.InvalidCastException();
					}
				}
				else
				{
					onFinishAPI = null;
				}
			}
			return Call($"user/{userId}/mysekai/recycle/tool", global::Sekai.APICoreParam.Method.POST, userMysekaiRecycleToolRequest, OnCallBack);
		}

		private void OnCallBack(global::Sekai.APICore<global::Sekai.ApiData.UserMysekaiRecycleToolRequest, global::Sekai.ApiData.UserMysekaiRecycleResponse> apiCore)
		{
			onFinishAPI?.Invoke(apiCore);
		}
	}
}
