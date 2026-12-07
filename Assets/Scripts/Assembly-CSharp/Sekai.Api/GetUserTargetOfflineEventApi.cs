using System;
using Sekai.ApiData;

namespace Sekai.Api
{
	public sealed class GetUserTargetOfflineEventApi : global::Sekai.APICaller<global::Sekai.EmptyRequest, global::Sekai.ApiData.UserOfflineEventResponse>
	{
		private readonly long _userId;

		private readonly int[] _offlineEventIds;

		public GetUserTargetOfflineEventApi(long userId, params int[] offlineEventIds)
		{
			_offlineEventIds = offlineEventIds;
			_userId = userId;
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
			return Call(string.Format("user/{0}/target-offline-event?offlineEventIds={1}", _userId, string.Join(",", _offlineEventIds)), global::Sekai.APICoreParam.Method.GET, null, OnCallBack);
		}

		private void OnCallBack(global::Sekai.APICore<global::Sekai.EmptyRequest, global::Sekai.ApiData.UserOfflineEventResponse> apiCore)
		{
			onFinishAPI?.Invoke(apiCore);
		}
	}
}
