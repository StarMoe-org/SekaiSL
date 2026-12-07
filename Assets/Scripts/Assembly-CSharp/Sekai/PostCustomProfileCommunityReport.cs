using System;
using CP;

namespace Sekai
{
	public class PostCustomProfileCommunityReport : APICaller<PostCustomProfileCommunityReportRequest, EmptyResponse>
	{
		public int customProfileId;

		private string reportedUserId;

		private PostCustomProfileCommunityReportRequest request;

		public PostCustomProfileCommunityReport(PostCustomProfileCommunityReportRequest request, string reportedUserId, int customProfileId)
		{
			this.customProfileId = customProfileId;
			this.request = request;
			this.reportedUserId = reportedUserId;
		}

		public override string Execute(APICore<PostCustomProfileCommunityReportRequest, EmptyResponse>.OnAPIEventHandler onCallBackResponse)
		{
			if (onCallBackResponse != null)
			{
				global::System.Delegate obj = global::System.Delegate.Combine(onFinishAPI, onCallBackResponse);
				if (obj is not null)
				{
					if (!(obj is APICore<PostCustomProfileCommunityReportRequest, EmptyResponse>.OnAPIEventHandler onAPIEventHandler))
					{
						throw new global::System.InvalidCastException();
					}
					onFinishAPI = onAPIEventHandler;
					if (!(obj is APICore<PostCustomProfileCommunityReportRequest, EmptyResponse>.OnAPIEventHandler))
					{
						throw new global::System.InvalidCastException();
					}
				}
				else
				{
					onFinishAPI = null;
				}
			}
			return Call(string.Format("user/{0}/report/{1}/custom-profile/{2}", global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.Information.userRegistration.userId, reportedUserId, customProfileId), APICoreParam.Method.POST, request, OnCallBack);
		}

		private void OnCallBack(APICore<PostCustomProfileCommunityReportRequest, EmptyResponse> apiCore)
		{
			onFinishAPI?.Invoke(apiCore);
		}
	}
}
