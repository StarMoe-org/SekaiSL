using System;
using CP;

namespace Sekai
{
	public class PostStoryFavoriteCommunityReport : APICaller<PostStoryFavoriteCommunityReportRequest, EmptyResponse>
	{
		private readonly string reportedUserId;

		private readonly string storyType;

		private readonly int storyId;

		private readonly PostStoryFavoriteCommunityReportRequest request;

		public PostStoryFavoriteCommunityReport(PostStoryFavoriteCommunityReportRequest request, string reportedUserId, string storyType, int storyId)
		{
			this.reportedUserId = reportedUserId;
			this.storyType = storyType;
			this.request = request;
			this.storyId = storyId;
		}

		public override string Execute(APICore<PostStoryFavoriteCommunityReportRequest, EmptyResponse>.OnAPIEventHandler onCallBackResponse)
		{
			if (onCallBackResponse != null)
			{
				global::System.Delegate obj = global::System.Delegate.Combine(onFinishAPI, onCallBackResponse);
				if (obj is not null)
				{
					if (!(obj is APICore<PostStoryFavoriteCommunityReportRequest, EmptyResponse>.OnAPIEventHandler onAPIEventHandler))
					{
						throw new global::System.InvalidCastException();
					}
					onFinishAPI = onAPIEventHandler;
					if (!(obj is APICore<PostStoryFavoriteCommunityReportRequest, EmptyResponse>.OnAPIEventHandler))
					{
						throw new global::System.InvalidCastException();
					}
				}
				else
				{
					onFinishAPI = null;
				}
			}
			long userId = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.Information.userRegistration.userId;
			return Call(string.Format($"user/{userId}/report/{reportedUserId}/story-favorite/{storyType}/{storyId}"), APICoreParam.Method.POST, request, OnCallBack);
		}

		private void OnCallBack(APICore<PostStoryFavoriteCommunityReportRequest, EmptyResponse> apiCore)
		{
			onFinishAPI?.Invoke(apiCore);
		}
	}
}
