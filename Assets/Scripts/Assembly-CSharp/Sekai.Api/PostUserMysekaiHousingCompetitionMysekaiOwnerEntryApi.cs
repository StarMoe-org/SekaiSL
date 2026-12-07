using System;
using Sekai.ApiData;

namespace Sekai.Api
{
	public sealed class PostUserMysekaiHousingCompetitionMysekaiOwnerEntryApi : global::Sekai.APICaller<global::Sekai.ApiData.UserMysekaiHousingCompetitionEntryRequest, global::Sekai.ApiData.UserMysekaiHousingCompetitionEntryResponse>
	{
		private readonly long userId;

		private readonly int mysekaiHousingCompetitionId;

		private readonly long mysekaiOwnerUserId;

		private readonly global::Sekai.ApiData.UserMysekaiHousingCompetitionEntryRequest userMysekaiHousingCompetitionEntryRequest;

		public PostUserMysekaiHousingCompetitionMysekaiOwnerEntryApi(long userId, int mysekaiHousingCompetitionId, long mysekaiOwnerUserId, global::Sekai.ApiData.UserMysekaiHousingCompetitionEntryRequest userMysekaiHousingCompetitionEntryRequest)
		{
			this.userMysekaiHousingCompetitionEntryRequest = userMysekaiHousingCompetitionEntryRequest;
			this.userId = userId;
			this.mysekaiHousingCompetitionId = mysekaiHousingCompetitionId;
			this.mysekaiOwnerUserId = mysekaiOwnerUserId;
		}

		public override string Execute(global::Sekai.APICore<global::Sekai.ApiData.UserMysekaiHousingCompetitionEntryRequest, global::Sekai.ApiData.UserMysekaiHousingCompetitionEntryResponse>.OnAPIEventHandler onCallBackResponse)
		{
			if (onCallBackResponse != null)
			{
				global::System.Delegate obj = global::System.Delegate.Combine(onFinishAPI, onCallBackResponse);
				if (obj is not null)
				{
					if (!(obj is global::Sekai.APICore<global::Sekai.ApiData.UserMysekaiHousingCompetitionEntryRequest, global::Sekai.ApiData.UserMysekaiHousingCompetitionEntryResponse>.OnAPIEventHandler onAPIEventHandler))
					{
						throw new global::System.InvalidCastException();
					}
					onFinishAPI = onAPIEventHandler;
					if (!(obj is global::Sekai.APICore<global::Sekai.ApiData.UserMysekaiHousingCompetitionEntryRequest, global::Sekai.ApiData.UserMysekaiHousingCompetitionEntryResponse>.OnAPIEventHandler))
					{
						throw new global::System.InvalidCastException();
					}
				}
				else
				{
					onFinishAPI = null;
				}
			}
			return Call($"user/{userId}/mysekai/housing-competition/{mysekaiHousingCompetitionId}/mysekai-owner/{mysekaiOwnerUserId}/entry", global::Sekai.APICoreParam.Method.POST, userMysekaiHousingCompetitionEntryRequest, OnCallBack);
		}

		private void OnCallBack(global::Sekai.APICore<global::Sekai.ApiData.UserMysekaiHousingCompetitionEntryRequest, global::Sekai.ApiData.UserMysekaiHousingCompetitionEntryResponse> apiCore)
		{
			onFinishAPI?.Invoke(apiCore);
		}
	}
}
