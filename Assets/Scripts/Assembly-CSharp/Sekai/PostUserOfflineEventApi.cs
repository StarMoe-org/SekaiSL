using System;
using CP;

namespace Sekai
{
	public class PostUserOfflineEventApi : APICaller<EmptyRequest, PostUserOfflineEventApiResponse>
	{
		private readonly long userId;

		private readonly int offlineEventId;

		public PostUserOfflineEventApi(long userId, int offlineEventId)
		{
			this.userId = userId;
			this.offlineEventId = offlineEventId;
		}

		public override string Execute(APICore<EmptyRequest, PostUserOfflineEventApiResponse>.OnAPIEventHandler onCallBackResponse)
		{
			if (onCallBackResponse != null)
			{
				global::System.Delegate obj = global::System.Delegate.Combine(onFinishAPI, onCallBackResponse);
				if (obj is not null)
				{
					if (!(obj is APICore<EmptyRequest, PostUserOfflineEventApiResponse>.OnAPIEventHandler onAPIEventHandler))
					{
						throw new global::System.InvalidCastException();
					}
					onFinishAPI = onAPIEventHandler;
					if (!(obj is APICore<EmptyRequest, PostUserOfflineEventApiResponse>.OnAPIEventHandler))
					{
						throw new global::System.InvalidCastException();
					}
				}
				else
				{
					onFinishAPI = null;
				}
			}
			return Call($"user/{userId}/offline-event-entry/{offlineEventId}", APICoreParam.Method.POST, null, OnCallBack);
		}

		private void OnCallBack(APICore<EmptyRequest, PostUserOfflineEventApiResponse> apiCore)
		{
			if (apiCore.Result.State == APIState.SuccessComplete)
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.UpdateAll(apiCore.Response.updatedResources);
			}
			onFinishAPI?.Invoke(apiCore);
		}
	}
}
