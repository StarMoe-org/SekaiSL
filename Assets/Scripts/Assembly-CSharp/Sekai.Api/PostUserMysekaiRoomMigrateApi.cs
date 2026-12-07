using System;
using Sekai.ApiData;

namespace Sekai.Api
{
	public sealed class PostUserMysekaiRoomMigrateApi : global::Sekai.APICaller<global::Sekai.ApiData.UserMysekaiRoomMigrateRequest, global::Sekai.ApiData.UserMysekaiRoomMigrateResponse>
	{
		private readonly long userId;

		private readonly long mysekaiOwnerUserId;

		private readonly global::Sekai.ApiData.UserMysekaiRoomMigrateRequest userMysekaiRoomMigrateRequest;

		public PostUserMysekaiRoomMigrateApi(long userId, long mysekaiOwnerUserId, global::Sekai.ApiData.UserMysekaiRoomMigrateRequest userMysekaiRoomMigrateRequest)
		{
			this.userMysekaiRoomMigrateRequest = userMysekaiRoomMigrateRequest;
			this.userId = userId;
			this.mysekaiOwnerUserId = mysekaiOwnerUserId;
		}

		public override string Execute(global::Sekai.APICore<global::Sekai.ApiData.UserMysekaiRoomMigrateRequest, global::Sekai.ApiData.UserMysekaiRoomMigrateResponse>.OnAPIEventHandler onCallBackResponse)
		{
			if (onCallBackResponse != null)
			{
				global::System.Delegate obj = global::System.Delegate.Combine(onFinishAPI, onCallBackResponse);
				if (obj is not null)
				{
					if (!(obj is global::Sekai.APICore<global::Sekai.ApiData.UserMysekaiRoomMigrateRequest, global::Sekai.ApiData.UserMysekaiRoomMigrateResponse>.OnAPIEventHandler onAPIEventHandler))
					{
						throw new global::System.InvalidCastException();
					}
					onFinishAPI = onAPIEventHandler;
					if (!(obj is global::Sekai.APICore<global::Sekai.ApiData.UserMysekaiRoomMigrateRequest, global::Sekai.ApiData.UserMysekaiRoomMigrateResponse>.OnAPIEventHandler))
					{
						throw new global::System.InvalidCastException();
					}
				}
				else
				{
					onFinishAPI = null;
				}
			}
			return Call($"user/{userId}/mysekai/{mysekaiOwnerUserId}/room/migrate", global::Sekai.APICoreParam.Method.POST, userMysekaiRoomMigrateRequest, OnCallBack);
		}

		private void OnCallBack(global::Sekai.APICore<global::Sekai.ApiData.UserMysekaiRoomMigrateRequest, global::Sekai.ApiData.UserMysekaiRoomMigrateResponse> apiCore)
		{
			onFinishAPI?.Invoke(apiCore);
		}
	}
}
