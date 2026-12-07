using System;
using CP;
using CP.API;
using Cysharp.Threading.Tasks;
using JetBrains.Annotations;
using Sekai.Api;
using Sekai.ApiData;


namespace Sekai.Service
{
	public sealed class GetMysekaiHousingCompetitionLotteryListService : ServiceBase
	{
		private const string ERROR_CODE_OUT_OF_TERM = "mysekai_housing_competition_out_of_review_term";

		private readonly int _mysekaiHousingCompetitionId;

		private readonly bool _isLottery;

		private global::Sekai.ApiData.UserMysekaiHousingCompetitionGetResponse _response;

		public GetMysekaiHousingCompetitionLotteryListService(int mysekaiHousingCompetitionId, bool isLottery)
		{
			_mysekaiHousingCompetitionId = mysekaiHousingCompetitionId;
			_isLottery = isLottery;
		}

		

		private void OnFinishAPI(global::Sekai.APICore<global::Sekai.EmptyRequest, global::Sekai.ApiData.UserMysekaiHousingCompetitionGetResponse> apiCore)
		{
			if (apiCore.CurrentState == global::Sekai.APIState.SuccessComplete)
			{
				status = Status.Success;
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
			if (clientErrorInfo.Response.ErrorCode == "mysekai_housing_competition_out_of_review_term")
			{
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
