using System;
using Sekai.ApiData;

namespace Sekai.Api
{
	public sealed class PostUserReportMysekaiRoomChatApi : global::Sekai.APICaller<global::Sekai.ApiData.UserReportMysekaiChatRequest, global::Sekai.EmptyResponse>
	{
		private readonly long userId;

		private readonly long reportedUserId;

		private readonly long mysekaiOwnerUserId;

		private readonly global::Sekai.ApiData.UserReportMysekaiChatRequest userReportMysekaiChatRequest;

		public PostUserReportMysekaiRoomChatApi(long userId, long reportedUserId, long mysekaiOwnerUserId, global::Sekai.ApiData.UserReportMysekaiChatRequest userReportMysekaiChatRequest)
		{
			this.userReportMysekaiChatRequest = userReportMysekaiChatRequest;
			this.userId = userId;
			this.reportedUserId = reportedUserId;
			this.mysekaiOwnerUserId = mysekaiOwnerUserId;
		}

		public override string Execute(global::Sekai.APICore<global::Sekai.ApiData.UserReportMysekaiChatRequest, global::Sekai.EmptyResponse>.OnAPIEventHandler onCallBackResponse)
		{
			if (onCallBackResponse != null)
			{
				global::System.Delegate obj = global::System.Delegate.Combine(onFinishAPI, onCallBackResponse);
				if (obj is not null)
				{
					if (!(obj is global::Sekai.APICore<global::Sekai.ApiData.UserReportMysekaiChatRequest, global::Sekai.EmptyResponse>.OnAPIEventHandler onAPIEventHandler))
					{
						throw new global::System.InvalidCastException();
					}
					onFinishAPI = onAPIEventHandler;
					if (!(obj is global::Sekai.APICore<global::Sekai.ApiData.UserReportMysekaiChatRequest, global::Sekai.EmptyResponse>.OnAPIEventHandler))
					{
						throw new global::System.InvalidCastException();
					}
				}
				else
				{
					onFinishAPI = null;
				}
			}
			return Call($"user/{userId}/report/{reportedUserId}/mysekai-room-chat/{mysekaiOwnerUserId}", global::Sekai.APICoreParam.Method.POST, userReportMysekaiChatRequest, OnCallBack);
		}

		private void OnCallBack(global::Sekai.APICore<global::Sekai.ApiData.UserReportMysekaiChatRequest, global::Sekai.EmptyResponse> apiCore)
		{
			onFinishAPI?.Invoke(apiCore);
		}
	}
}
