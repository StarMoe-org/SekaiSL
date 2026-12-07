using System;
using Sekai.ApiData;

namespace Sekai.Api
{
	public sealed class GetUserMysekaiRoomApi : global::Sekai.APICaller<global::Sekai.ApiData.UserMysekaiRoomRequest, global::Sekai.ApiData.UserMysekaiRoomResponse>
	{
		private readonly long userId;

		private readonly long mysekaiOwnerUserId;

		private readonly global::Sekai.ApiData.UserMysekaiRoomRequest userMysekaiRoomRequest;

		public GetUserMysekaiRoomApi(long userId, long mysekaiOwnerUserId, global::Sekai.ApiData.UserMysekaiRoomRequest userMysekaiRoomRequest)
		{
			this.userMysekaiRoomRequest = userMysekaiRoomRequest;
			this.userId = userId;
			this.mysekaiOwnerUserId = mysekaiOwnerUserId;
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
			return Call($"user/{userId}/mysekai/{mysekaiOwnerUserId}/room", global::Sekai.APICoreParam.Method.POST, userMysekaiRoomRequest, OnCallBack);
		}

		private void OnCallBack(global::Sekai.APICore<global::Sekai.ApiData.UserMysekaiRoomRequest, global::Sekai.ApiData.UserMysekaiRoomResponse> apiCore)
		{
			onFinishAPI?.Invoke(apiCore);
		}
	}
}
