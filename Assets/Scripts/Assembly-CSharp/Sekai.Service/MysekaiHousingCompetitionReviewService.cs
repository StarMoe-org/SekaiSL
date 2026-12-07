using System;
using System.Threading;
using CP;
using CP.API;
using Cysharp.Threading.Tasks;
using Sekai.Api;
using Sekai.ApiData;


namespace Sekai.Service
{
	public class MysekaiHousingCompetitionReviewService : ServiceBase
	{
		private const string ERROR_CODE_OUT_OF_TERM = "mysekai_housing_competition_out_of_review_term";

		private const string ERROR_CODE_REVIEW_FAILED = "mysekai_housing_competition_review_failed";

		private readonly global::Sekai.ApiData.UserMysekaiHousingCompetitionReviewRequest _request;

		

		private readonly global::System.Action _onFinish;

		

		

		private void OnFinishAPI(global::Sekai.APICore<global::Sekai.ApiData.UserMysekaiHousingCompetitionReviewRequest, global::Sekai.EmptyResponse> apiCore)
		{
			if (apiCore.CurrentState == global::Sekai.APIState.SuccessComplete)
			{
				global::System.Action onFinish = _onFinish;
				status = Status.Success;
				onFinish?.Invoke();
			}
			httpStatusCode = apiCore.HttpInfo.ResultInfo.StatusCode;
		}

		private void OnInterruption()
		{
			status = Status.Error;
		}

		private global::Sekai.APIErrorHandleActionAssign OverrideAPIErrorChangeHandler(global::CP.UnityWebRequestClient httpInfo, global::Sekai.ClientErrorInfomation clientErrorInfo)
		{
			string errorCode = clientErrorInfo.Response.ErrorCode;
			if (!(errorCode == "mysekai_housing_competition_out_of_review_term"))
			{
				if (errorCode == "mysekai_housing_competition_review_failed")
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
