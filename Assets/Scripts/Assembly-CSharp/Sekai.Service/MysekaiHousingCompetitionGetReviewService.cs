using System;
using CP;
using CP.API;
using Cysharp.Threading.Tasks;
using Sekai.Api;
using Sekai.ApiData;


namespace Sekai.Service
{
	public sealed class MysekaiHousingCompetitionGetReviewService : ServiceBase
	{
		private const string ERROR_CODE_OUT_OF_TERM = "mysekai_housing_competition_out_of_review_term";

		private const string ERROR_CODE_NOT_FOUND = "user_mysekai_housing_competition_not_found";

		private readonly int _mysekaiHousingCompetitionId;

		private int _reviewCount;

		public MysekaiHousingCompetitionGetReviewService(int mysekaiHousingCompetitionId)
		{
			_mysekaiHousingCompetitionId = mysekaiHousingCompetitionId;
		}

		

		private void OnFinishAPI(global::Sekai.APICore<global::Sekai.EmptyRequest, global::Sekai.ApiData.MysekaiHousingCompetitionReviewCountResponse> apiCore)
		{
			if (apiCore.CurrentState == global::Sekai.APIState.SuccessComplete)
			{
				status = Status.Success;
				_reviewCount = apiCore.Response.reviewCount;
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
					if (errorCode == "user_mysekai_housing_competition_not_found")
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
	}
}
