using System;
using CP;

namespace Sekai
{
	public class PostProfileCommunityReport : APICaller<PostProfileCommunityReportRequest, EmptyResponse>
	{
		private string reportedUserId;

		private PostProfileCommunityReportRequest request;

		public PostProfileCommunityReport(PostProfileCommunityReportRequest request, string reportedUserId)
		{
			this.reportedUserId = reportedUserId;
			this.request = request;
		}

		public override string Execute(APICore<PostProfileCommunityReportRequest, EmptyResponse>.OnAPIEventHandler onCallBackResponse)
		{
			if (onCallBackResponse != null)
			{
				global::System.Delegate obj = global::System.Delegate.Combine(onFinishAPI, onCallBackResponse);
				if (obj is not null)
				{
					if (!(obj is APICore<PostProfileCommunityReportRequest, EmptyResponse>.OnAPIEventHandler onAPIEventHandler))
					{
						throw new global::System.InvalidCastException();
					}
					onFinishAPI = onAPIEventHandler;
					if (!(obj is APICore<PostProfileCommunityReportRequest, EmptyResponse>.OnAPIEventHandler))
					{
						throw new global::System.InvalidCastException();
					}
				}
				else
				{
					onFinishAPI = null;
				}
			}
			return Call($"user/{(global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.Information.userRegistration.userId)}/report/{reportedUserId}/profile", APICoreParam.Method.POST, request, OnCallBack);
		}

		private void OnCallBack(APICore<PostProfileCommunityReportRequest, EmptyResponse> apiCore)
		{
			onFinishAPI?.Invoke(apiCore);
		}
	}
}
