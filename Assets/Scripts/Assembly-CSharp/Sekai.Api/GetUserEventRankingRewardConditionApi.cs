using System;
using Sekai.ApiData;

namespace Sekai.Api
{
	public sealed class GetUserEventRankingRewardConditionApi : global::Sekai.APICaller<global::Sekai.EmptyRequest, global::Sekai.ApiData.UserEventRankingRewardConditionResponse>
	{
		private readonly long userId;

		private readonly int eventId;

		public GetUserEventRankingRewardConditionApi(long userId, int eventId)
		{
			this.userId = userId;
			this.eventId = eventId;
		}

		public override string Execute(global::Sekai.APICore<global::Sekai.EmptyRequest, global::Sekai.ApiData.UserEventRankingRewardConditionResponse>.OnAPIEventHandler onCallBackResponse)
		{
			if (onCallBackResponse != null)
			{
				global::System.Delegate obj = global::System.Delegate.Combine(onFinishAPI, onCallBackResponse);
				if (obj is not null)
				{
					if (!(obj is global::Sekai.APICore<global::Sekai.EmptyRequest, global::Sekai.ApiData.UserEventRankingRewardConditionResponse>.OnAPIEventHandler onAPIEventHandler))
					{
						throw new global::System.InvalidCastException();
					}
					onFinishAPI = onAPIEventHandler;
					if (!(obj is global::Sekai.APICore<global::Sekai.EmptyRequest, global::Sekai.ApiData.UserEventRankingRewardConditionResponse>.OnAPIEventHandler))
					{
						throw new global::System.InvalidCastException();
					}
				}
				else
				{
					onFinishAPI = null;
				}
			}
			return Call($"user/{userId}/event/{eventId}/ranking-reward-condition", global::Sekai.APICoreParam.Method.GET, null, OnCallBack);
		}

		private void OnCallBack(global::Sekai.APICore<global::Sekai.EmptyRequest, global::Sekai.ApiData.UserEventRankingRewardConditionResponse> apiCore)
		{
			onFinishAPI?.Invoke(apiCore);
		}
	}
}
