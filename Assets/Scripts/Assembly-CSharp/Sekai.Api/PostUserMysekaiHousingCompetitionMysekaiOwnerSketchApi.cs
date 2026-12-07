using System;
using CP;
using Sekai.ApiData;

namespace Sekai.Api
{
	public sealed class PostUserMysekaiHousingCompetitionMysekaiOwnerSketchApi : global::Sekai.APICaller<global::Sekai.ApiData.UserMysekaiHousingCompetitionSketchRequest, global::Sekai.SuiteUser>
	{
		private readonly long userId;

		private readonly int mysekaiHousingCompetitionId;

		private readonly long mysekaiOwnerUserId;

		private readonly global::Sekai.ApiData.UserMysekaiHousingCompetitionSketchRequest userMysekaiHousingCompetitionSketchRequest;

		public PostUserMysekaiHousingCompetitionMysekaiOwnerSketchApi(long userId, int mysekaiHousingCompetitionId, long mysekaiOwnerUserId, global::Sekai.ApiData.UserMysekaiHousingCompetitionSketchRequest userMysekaiHousingCompetitionSketchRequest)
		{
			this.userMysekaiHousingCompetitionSketchRequest = userMysekaiHousingCompetitionSketchRequest;
			this.userId = userId;
			this.mysekaiHousingCompetitionId = mysekaiHousingCompetitionId;
			this.mysekaiOwnerUserId = mysekaiOwnerUserId;
		}

		public override string Execute(global::Sekai.APICore<global::Sekai.ApiData.UserMysekaiHousingCompetitionSketchRequest, global::Sekai.SuiteUser>.OnAPIEventHandler onCallBackResponse)
		{
			if (onCallBackResponse != null)
			{
				global::System.Delegate obj = global::System.Delegate.Combine(onFinishAPI, onCallBackResponse);
				if (obj is not null)
				{
					if (!(obj is global::Sekai.APICore<global::Sekai.ApiData.UserMysekaiHousingCompetitionSketchRequest, global::Sekai.SuiteUser>.OnAPIEventHandler onAPIEventHandler))
					{
						throw new global::System.InvalidCastException();
					}
					onFinishAPI = onAPIEventHandler;
					if (!(obj is global::Sekai.APICore<global::Sekai.ApiData.UserMysekaiHousingCompetitionSketchRequest, global::Sekai.SuiteUser>.OnAPIEventHandler))
					{
						throw new global::System.InvalidCastException();
					}
				}
				else
				{
					onFinishAPI = null;
				}
			}
			return Call($"user/{userId}/mysekai/housing-competition/{mysekaiHousingCompetitionId}/mysekai-owner/{mysekaiOwnerUserId}/sketch", global::Sekai.APICoreParam.Method.POST, userMysekaiHousingCompetitionSketchRequest, OnCallBack);
		}

		private void OnCallBack(global::Sekai.APICore<global::Sekai.ApiData.UserMysekaiHousingCompetitionSketchRequest, global::Sekai.SuiteUser> apiCore)
		{
			if (apiCore.Result.State == global::Sekai.APIState.SuccessComplete)
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.UpdateAll(apiCore.Response);
			}
			onFinishAPI?.Invoke(apiCore);
		}
	}
}
