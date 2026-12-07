using System;
using CP;
using Sekai.APIData;

namespace Sekai.Scripts.API
{
	public class PostUserChallengeLiveRetryAPI : global::Sekai.APICaller<global::Sekai.APIData.UserRetrySoloLiveRequest, global::Sekai.EmptyResponse>
	{
		private string _liveId;

		private global::Sekai.APIData.UserRetrySoloLiveRequest _request;

		public PostUserChallengeLiveRetryAPI(string liveId, global::Sekai.APIData.UserRetrySoloLiveRequest request)
		{
			_liveId = liveId;
			_request = request;
		}

		public override string Execute(global::Sekai.APICore<global::Sekai.APIData.UserRetrySoloLiveRequest, global::Sekai.EmptyResponse>.OnAPIEventHandler onCallBackResponse)
		{
			if (onCallBackResponse != null)
			{
				global::System.Delegate obj = global::System.Delegate.Combine(onFinishAPI, onCallBackResponse);
				if (obj is not null)
				{
					if (!(obj is global::Sekai.APICore<global::Sekai.APIData.UserRetrySoloLiveRequest, global::Sekai.EmptyResponse>.OnAPIEventHandler onAPIEventHandler))
					{
						throw new global::System.InvalidCastException();
					}
					onFinishAPI = onAPIEventHandler;
					if (!(obj is global::Sekai.APICore<global::Sekai.APIData.UserRetrySoloLiveRequest, global::Sekai.EmptyResponse>.OnAPIEventHandler))
					{
						throw new global::System.InvalidCastException();
					}
				}
				else
				{
					onFinishAPI = null;
				}
			}
			return Call($"user/{(global::CP.SingletonMonoBehaviour<global::Sekai.UserAccountManager>.Instance.Data.UserId)}/challenge-live/solo/{_liveId}/retry", global::Sekai.APICoreParam.Method.POST, _request, OnCallBack);
		}

		private void OnCallBack(global::Sekai.APICore<global::Sekai.APIData.UserRetrySoloLiveRequest, global::Sekai.EmptyResponse> apiCore)
		{
			onFinishAPI?.Invoke(apiCore);
		}
	}
}
