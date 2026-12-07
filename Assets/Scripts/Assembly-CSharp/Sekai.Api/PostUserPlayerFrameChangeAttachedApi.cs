using System;
using Sekai.ApiData;

namespace Sekai.Api
{
	public sealed class PostUserPlayerFrameChangeAttachedApi : global::Sekai.APICaller<global::Sekai.ApiData.UserPlayerFrameChangeAttachedRequest, global::Sekai.ApiData.UserPlayerFrameChangeAttachedResponse>
	{
		private readonly long userId;

		private readonly global::Sekai.ApiData.UserPlayerFrameChangeAttachedRequest userPlayerFrameChangeAttachedRequest;

		public PostUserPlayerFrameChangeAttachedApi(long userId, global::Sekai.ApiData.UserPlayerFrameChangeAttachedRequest userPlayerFrameChangeAttachedRequest)
		{
			this.userPlayerFrameChangeAttachedRequest = userPlayerFrameChangeAttachedRequest;
			this.userId = userId;
		}

		public override string Execute(global::Sekai.APICore<global::Sekai.ApiData.UserPlayerFrameChangeAttachedRequest, global::Sekai.ApiData.UserPlayerFrameChangeAttachedResponse>.OnAPIEventHandler onCallBackResponse)
		{
			if (onCallBackResponse != null)
			{
				global::System.Delegate obj = global::System.Delegate.Combine(onFinishAPI, onCallBackResponse);
				if (obj is not null)
				{
					if (!(obj is global::Sekai.APICore<global::Sekai.ApiData.UserPlayerFrameChangeAttachedRequest, global::Sekai.ApiData.UserPlayerFrameChangeAttachedResponse>.OnAPIEventHandler onAPIEventHandler))
					{
						throw new global::System.InvalidCastException();
					}
					onFinishAPI = onAPIEventHandler;
					if (!(obj is global::Sekai.APICore<global::Sekai.ApiData.UserPlayerFrameChangeAttachedRequest, global::Sekai.ApiData.UserPlayerFrameChangeAttachedResponse>.OnAPIEventHandler))
					{
						throw new global::System.InvalidCastException();
					}
				}
				else
				{
					onFinishAPI = null;
				}
			}
			return Call($"user/{userId}/player-frame/change-attached", global::Sekai.APICoreParam.Method.POST, userPlayerFrameChangeAttachedRequest, OnCallBack);
		}

		private void OnCallBack(global::Sekai.APICore<global::Sekai.ApiData.UserPlayerFrameChangeAttachedRequest, global::Sekai.ApiData.UserPlayerFrameChangeAttachedResponse> apiCore)
		{
			onFinishAPI?.Invoke(apiCore);
		}
	}
}
