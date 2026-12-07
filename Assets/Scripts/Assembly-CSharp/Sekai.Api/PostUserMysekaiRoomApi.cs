using System;
using Sekai.ApiData;

namespace Sekai.Api
{
	public sealed class PostUserMysekaiRoomApi : global::Sekai.APICaller<global::Sekai.EmptyRequest, global::Sekai.ApiData.UserMysekaiRoomEntryResponse>
	{
		private readonly long userId;

		private readonly long mysekaiOwnerUserId;

		private readonly string mysekaiVisitType;

		public PostUserMysekaiRoomApi(long userId, long mysekaiOwnerUserId, string mysekaiVisitType)
		{
			this.mysekaiVisitType = mysekaiVisitType;
			this.userId = userId;
			this.mysekaiOwnerUserId = mysekaiOwnerUserId;
		}

		public override string Execute(global::Sekai.APICore<global::Sekai.EmptyRequest, global::Sekai.ApiData.UserMysekaiRoomEntryResponse>.OnAPIEventHandler onCallBackResponse)
		{
			if (onCallBackResponse != null)
			{
				global::System.Delegate obj = global::System.Delegate.Combine(onFinishAPI, onCallBackResponse);
				if (obj is not null)
				{
					if (!(obj is global::Sekai.APICore<global::Sekai.EmptyRequest, global::Sekai.ApiData.UserMysekaiRoomEntryResponse>.OnAPIEventHandler onAPIEventHandler))
					{
						throw new global::System.InvalidCastException();
					}
					onFinishAPI = onAPIEventHandler;
					if (!(obj is global::Sekai.APICore<global::Sekai.EmptyRequest, global::Sekai.ApiData.UserMysekaiRoomEntryResponse>.OnAPIEventHandler))
					{
						throw new global::System.InvalidCastException();
					}
				}
				else
				{
					onFinishAPI = null;
				}
			}
			return Call($"user/{userId}/mysekai/{mysekaiOwnerUserId}/room/entry?mysekaiVisitType={mysekaiVisitType}", global::Sekai.APICoreParam.Method.POST, null, OnCallBack);
		}

		private void OnCallBack(global::Sekai.APICore<global::Sekai.EmptyRequest, global::Sekai.ApiData.UserMysekaiRoomEntryResponse> apiCore)
		{
			onFinishAPI?.Invoke(apiCore);
		}
	}
}
