using System;
using CP;
using CP.API;
using Cysharp.Threading.Tasks;
using Sekai.Api;
using Sekai.ApiData;


namespace Sekai.Service
{
	public sealed class MysekaiHousingCompetitionEntryService : ServiceBase
	{
		private const string ERROR_CODE_OUT_OF_TERM = "mysekai_housing_competition_out_of_review_term";

		private const string ERROR_CODE_ENTRY_FAILED = "mysekai_housing_competition_entry_failed";

		private readonly int _mysekaiHousingCompetitionId;

		private readonly long _mysekaiOwnerUserId;

		private readonly long? _mysekaiOwnerUserSubmittedAt;

		private readonly bool _isBackNumber;

		private global::Sekai.ApiData.UserMysekaiHousingCompetitionEntryResponse _response;

		public MysekaiHousingCompetitionEntryService(int mysekaiHousingCompetitionId, long mysekaiOwnerUserId, long? mysekaiOwnerUserSubmittedAt, bool isBackNumber)
		{
			_mysekaiHousingCompetitionId = mysekaiHousingCompetitionId;
			_mysekaiOwnerUserId = mysekaiOwnerUserId;
			_mysekaiOwnerUserSubmittedAt = mysekaiOwnerUserSubmittedAt;
			_isBackNumber = isBackNumber;
		}

		

		private void OnFinishAPI(global::Sekai.APICore<global::Sekai.ApiData.UserMysekaiHousingCompetitionEntryRequest, global::Sekai.ApiData.UserMysekaiHousingCompetitionEntryResponse> apiCore)
		{
			if (apiCore.CurrentState == global::Sekai.APIState.SuccessComplete)
			{
				status = Status.Success;
				global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.UpdateAll(apiCore.Response.updatedResources);
				_response = apiCore.Response;
			}
			httpStatusCode = apiCore.HttpInfo.ResultInfo.StatusCode;
		}

		private void OnInterruption()
		{
			status = Status.Error;
		}

		private global::Sekai.APIErrorHandleActionAssign OverrideAPIErrorChangeHandler(global::CP.UnityWebRequestClient httpInfo, global::Sekai.ClientErrorInfomation clientErrorInfo)
		{
			if (clientErrorInfo != null)
			{
				global::Sekai.ClientErrorResponse response = clientErrorInfo.Response;
				if (response == null)
				{
					return null;
				}
				string errorCode = response.ErrorCode;
				if (!(errorCode == "mysekai_housing_competition_out_of_review_term"))
				{
					if (errorCode == "mysekai_housing_competition_entry_failed")
					{
						status = Status.Error;
						return new global::Sekai.APIErrorHandleActionAssign(string.Empty, global::Sekai.APICoreParam.AfterErrorDetectionType.Through, global::Sekai.APICoreParam.AfterInterruptionType.Stay);
					}
					return null;
				}
				status = Status.Error;
				return new global::Sekai.APIErrorHandleActionAssign(string.Empty, global::Sekai.APICoreParam.AfterErrorDetectionType.Through, global::Sekai.APICoreParam.AfterInterruptionType.Stay);
			}
			return null;
		}

		private bool IsOutOfTerm(string errorCode)
		{
			return errorCode == "mysekai_housing_competition_out_of_review_term";
		}
	}
}
