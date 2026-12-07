using System;
using CP;
using CP.API;
using Cysharp.Threading.Tasks;
using JetBrains.Annotations;
using Sekai.Api;
using Sekai.ApiData;
using Sekai.Mysekai;


namespace Sekai.Service
{
	public sealed class GetMysekaiHousingCompetitionSubmitService : ServiceBase
	{
		private const string ERROR_CODE_OUT_OF_TERM = "mysekai_housing_competition_out_of_review_term";

		private const string ERROR_CODE_INVALID_SEARCH_ID = "invalid_mysekai_housing_competition_search_id";

		private const string ERROR_CODE_INVALID_SEARCH_ID_FOR_BACK_NUMBER = "invalid_mysekai_housing_competition_search_id_for_back_number";

		private const string ERROR_CODE_INVALID_SEARCH_ID_FOR_COMPETITION = "invalid_mysekai_housing_competition_search_id_for_competition";

		private readonly string _submitId;

		private readonly bool _isBackNumber;

		private global::Sekai.ApiData.UserMysekaiHousingCompetitionIdSearchResponse _response;

		public GetMysekaiHousingCompetitionSubmitService(string submitId, bool isBackNumber)
		{
			_submitId = submitId;
			_isBackNumber = isBackNumber;
		}

		

		

		private void OnFinishAPI(global::Sekai.APICore<global::Sekai.EmptyRequest, global::Sekai.ApiData.UserMysekaiHousingCompetitionIdSearchResponse> apiCore)
		{
			if (apiCore.CurrentState == global::Sekai.APIState.SuccessComplete)
			{
				status = Status.Success;
				_response = apiCore.Response;
			}
			else
			{
				status = Status.Error;
			}
			httpStatusCode = apiCore.HttpInfo.ResultInfo.StatusCode;
		}

		private global::Sekai.APIErrorHandleActionAssign OverrideAPIErrorChangeHandler(global::CP.UnityWebRequestClient httpInfo, global::Sekai.ClientErrorInfomation clientErrorInfo)
		{
			string errorCode = clientErrorInfo.Response.ErrorCode;
			if (!(errorCode == "mysekai_housing_competition_out_of_review_term"))
			{
				if (errorCode == "invalid_mysekai_housing_competition_search_id")
				{
					status = Status.Error;
					return new global::Sekai.APIErrorHandleActionAssign(string.Empty, global::Sekai.APICoreParam.AfterErrorDetectionType.Through, global::Sekai.APICoreParam.AfterInterruptionType.Stay);
				}
				return null;
			}
			status = Status.Error;
			return new global::Sekai.APIErrorHandleActionAssign(string.Empty, global::Sekai.APICoreParam.AfterErrorDetectionType.Through, global::Sekai.APICoreParam.AfterInterruptionType.Stay);
		}

		private bool IsOutOfTerm(string errorCode)
		{
			return errorCode == "mysekai_housing_competition_out_of_review_term";
		}
	}
}
