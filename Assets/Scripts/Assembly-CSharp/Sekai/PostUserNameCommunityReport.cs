using System;
using CP;

namespace Sekai
{
	public class PostUserNameCommunityReport : APICaller<PostUserNameCommunityReportRequest, EmptyResponse>
	{
		private string reportedUserId;

		private PostUserNameCommunityReportRequest request;

		public PostUserNameCommunityReport(PostUserNameCommunityReportRequest request, string reportedUserId)
		{
			this.reportedUserId = reportedUserId;
			this.request = request;
		}

		public override string Execute(APICore<PostUserNameCommunityReportRequest, EmptyResponse>.OnAPIEventHandler onCallBackResponse)
		{
			if (onCallBackResponse != null)
			{
				global::System.Delegate obj = global::System.Delegate.Combine(onFinishAPI, onCallBackResponse);
				if (obj is not null)
				{
					if (!(obj is APICore<PostUserNameCommunityReportRequest, EmptyResponse>.OnAPIEventHandler onAPIEventHandler))
					{
						throw new global::System.InvalidCastException();
					}
					onFinishAPI = onAPIEventHandler;
					if (!(obj is APICore<PostUserNameCommunityReportRequest, EmptyResponse>.OnAPIEventHandler))
					{
						throw new global::System.InvalidCastException();
					}
				}
				else
				{
					onFinishAPI = null;
				}
			}
			return Call($"user/{(global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.Information.userRegistration.userId)}/report/{reportedUserId}/user-name", APICoreParam.Method.POST, request, OnCallBack);
		}

		private void OnCallBack(APICore<PostUserNameCommunityReportRequest, EmptyResponse> apiCore)
		{
			onFinishAPI?.Invoke(apiCore);
		}
	}
}
