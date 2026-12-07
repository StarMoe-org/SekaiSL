using System;
using Sekai.ApiData;

namespace Sekai.Api
{
	public sealed class PostUserMysekaiRoomRandomVisitApi : global::Sekai.APICaller<global::Sekai.ApiData.UserMysekaiRoomRequest, global::Sekai.ApiData.UserMysekaiRoomResponse>
	{
		private readonly long userId;

		private readonly global::Sekai.ApiData.UserMysekaiRoomRequest userMysekaiRoomRequest;

		public PostUserMysekaiRoomRandomVisitApi(long userId, global::Sekai.ApiData.UserMysekaiRoomRequest userMysekaiRoomRequest)
		{
			this.userMysekaiRoomRequest = userMysekaiRoomRequest;
			this.userId = userId;
		}

		public override string Execute(global::Sekai.APICore<global::Sekai.ApiData.UserMysekaiRoomRequest, global::Sekai.ApiData.UserMysekaiRoomResponse>.OnAPIEventHandler onCallBackResponse)
		{
			if (onCallBackResponse != null)
			{
				global::System.Delegate obj = global::System.Delegate.Combine(onFinishAPI, onCallBackResponse);
				if (obj is not null)
				{
					if (!(obj is global::Sekai.APICore<global::Sekai.ApiData.UserMysekaiRoomRequest, global::Sekai.ApiData.UserMysekaiRoomResponse>.OnAPIEventHandler onAPIEventHandler))
					{
						throw new global::System.InvalidCastException();
					}
					onFinishAPI = onAPIEventHandler;
					if (!(obj is global::Sekai.APICore<global::Sekai.ApiData.UserMysekaiRoomRequest, global::Sekai.ApiData.UserMysekaiRoomResponse>.OnAPIEventHandler))
					{
						throw new global::System.InvalidCastException();
					}
				}
				else
				{
					onFinishAPI = null;
				}
			}
			return Call($"user/{userId}/mysekai/room/random-visit", global::Sekai.APICoreParam.Method.POST, userMysekaiRoomRequest, OnCallBack);
		}

		private void OnCallBack(global::Sekai.APICore<global::Sekai.ApiData.UserMysekaiRoomRequest, global::Sekai.ApiData.UserMysekaiRoomResponse> apiCore)
		{
			onFinishAPI?.Invoke(apiCore);
		}
	}
}
