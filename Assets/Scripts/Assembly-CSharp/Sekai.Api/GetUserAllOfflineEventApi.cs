using System;
using Sekai.ApiData;

namespace Sekai.Api
{
	public sealed class GetUserAllOfflineEventApi : global::Sekai.APICaller<global::Sekai.EmptyRequest, global::Sekai.ApiData.UserOfflineEventResponse>
	{
		private readonly long userId;

		public GetUserAllOfflineEventApi(long userId)
		{
			this.userId = userId;
		}

		public override string Execute(global::Sekai.APICore<global::Sekai.EmptyRequest, global::Sekai.ApiData.UserOfflineEventResponse>.OnAPIEventHandler onCallBackResponse)
		{
			if (onCallBackResponse != null)
			{
				global::System.Delegate obj = global::System.Delegate.Combine(onFinishAPI, onCallBackResponse);
				if (obj is not null)
				{
					if (!(obj is global::Sekai.APICore<global::Sekai.EmptyRequest, global::Sekai.ApiData.UserOfflineEventResponse>.OnAPIEventHandler onAPIEventHandler))
					{
						throw new global::System.InvalidCastException();
					}
					onFinishAPI = onAPIEventHandler;
					if (!(obj is global::Sekai.APICore<global::Sekai.EmptyRequest, global::Sekai.ApiData.UserOfflineEventResponse>.OnAPIEventHandler))
					{
						throw new global::System.InvalidCastException();
					}
				}
				else
				{
					onFinishAPI = null;
				}
			}
			return Call($"user/{userId}/all-offline-event", global::Sekai.APICoreParam.Method.GET, null, OnCallBack);
		}

		private void OnCallBack(global::Sekai.APICore<global::Sekai.EmptyRequest, global::Sekai.ApiData.UserOfflineEventResponse> apiCore)
		{
			onFinishAPI?.Invoke(apiCore);
		}
	}
}
