using System;
using Sekai.ApiData;

namespace Sekai.Api
{
	public sealed class PostUserMysekaiRoomChatApi : global::Sekai.APICaller<global::Sekai.ApiData.UserMysekaiChatLogRequest, global::Sekai.EmptyResponse>
	{
		private readonly long userId;

		private readonly long mysekaiOwnerUserId;

		private readonly global::Sekai.ApiData.UserMysekaiChatLogRequest userMysekaiChatLogRequest;

		public PostUserMysekaiRoomChatApi(long userId, long mysekaiOwnerUserId, global::Sekai.ApiData.UserMysekaiChatLogRequest userMysekaiChatLogRequest)
		{
			this.userMysekaiChatLogRequest = userMysekaiChatLogRequest;
			this.userId = userId;
			this.mysekaiOwnerUserId = mysekaiOwnerUserId;
		}

		public override string Execute(global::Sekai.APICore<global::Sekai.ApiData.UserMysekaiChatLogRequest, global::Sekai.EmptyResponse>.OnAPIEventHandler onCallBackResponse)
		{
			if (onCallBackResponse != null)
			{
				global::System.Delegate obj = global::System.Delegate.Combine(onFinishAPI, onCallBackResponse);
				if (obj is not null)
				{
					if (!(obj is global::Sekai.APICore<global::Sekai.ApiData.UserMysekaiChatLogRequest, global::Sekai.EmptyResponse>.OnAPIEventHandler onAPIEventHandler))
					{
						throw new global::System.InvalidCastException();
					}
					onFinishAPI = onAPIEventHandler;
					if (!(obj is global::Sekai.APICore<global::Sekai.ApiData.UserMysekaiChatLogRequest, global::Sekai.EmptyResponse>.OnAPIEventHandler))
					{
						throw new global::System.InvalidCastException();
					}
				}
				else
				{
					onFinishAPI = null;
				}
			}
			return Call($"user/{userId}/mysekai/{mysekaiOwnerUserId}/room/chat", global::Sekai.APICoreParam.Method.POST, userMysekaiChatLogRequest, OnCallBack);
		}

		private void OnCallBack(global::Sekai.APICore<global::Sekai.ApiData.UserMysekaiChatLogRequest, global::Sekai.EmptyResponse> apiCore)
		{
			onFinishAPI?.Invoke(apiCore);
		}
	}
}
