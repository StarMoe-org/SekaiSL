using System;
using CP;
using Sekai.ApiData;

namespace Sekai.Api
{
	public sealed class PutUserMysekaiHousingCompetitionApi : global::Sekai.APICaller<global::Sekai.ApiData.UserMysekaiHousingCompetitionSubmitRequest, global::Sekai.SuiteUser>
	{
		private readonly long userId;

		private readonly int mysekaiHousingCompetitionId;

		private readonly global::Sekai.ApiData.UserMysekaiHousingCompetitionSubmitRequest userMysekaiHousingCompetitionSubmitRequest;

		public PutUserMysekaiHousingCompetitionApi(long userId, int mysekaiHousingCompetitionId, global::Sekai.ApiData.UserMysekaiHousingCompetitionSubmitRequest userMysekaiHousingCompetitionSubmitRequest)
		{
			this.userMysekaiHousingCompetitionSubmitRequest = userMysekaiHousingCompetitionSubmitRequest;
			this.userId = userId;
			this.mysekaiHousingCompetitionId = mysekaiHousingCompetitionId;
		}

		public override string Execute(global::Sekai.APICore<global::Sekai.ApiData.UserMysekaiHousingCompetitionSubmitRequest, global::Sekai.SuiteUser>.OnAPIEventHandler onCallBackResponse)
		{
			if (onCallBackResponse != null)
			{
				global::System.Delegate obj = global::System.Delegate.Combine(onFinishAPI, onCallBackResponse);
				if (obj is not null)
				{
					if (!(obj is global::Sekai.APICore<global::Sekai.ApiData.UserMysekaiHousingCompetitionSubmitRequest, global::Sekai.SuiteUser>.OnAPIEventHandler onAPIEventHandler))
					{
						throw new global::System.InvalidCastException();
					}
					onFinishAPI = onAPIEventHandler;
					if (!(obj is global::Sekai.APICore<global::Sekai.ApiData.UserMysekaiHousingCompetitionSubmitRequest, global::Sekai.SuiteUser>.OnAPIEventHandler))
					{
						throw new global::System.InvalidCastException();
					}
				}
				else
				{
					onFinishAPI = null;
				}
			}
			return Call($"user/{userId}/mysekai/housing-competition/{mysekaiHousingCompetitionId}", global::Sekai.APICoreParam.Method.PUT, userMysekaiHousingCompetitionSubmitRequest, OnCallBack);
		}

		private void OnCallBack(global::Sekai.APICore<global::Sekai.ApiData.UserMysekaiHousingCompetitionSubmitRequest, global::Sekai.SuiteUser> apiCore)
		{
			if (apiCore.Result.State == global::Sekai.APIState.SuccessComplete)
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.UpdateAll(apiCore.Response);
			}
			onFinishAPI?.Invoke(apiCore);
		}
	}
}
