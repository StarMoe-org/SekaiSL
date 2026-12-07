using System;
using CP;
using CP.API;
using Cysharp.Threading.Tasks;
using Sekai.Api;
using Sekai.ApiData;
using Sekai.Extensions;
using Sekai.Mysekai;


namespace Sekai.Service
{
	public sealed class MysekaiHousingCompetitionSubmitService : ServiceBase
	{
		private const string ERROR_CODE_OUT_OF_TERM = "mysekai_housing_competition_out_of_submit_term";

		private const string ERROR_CODE_UPDATED = "user_mysekai_housing_competition_updated";

		

		

		

		private void OnFinishAPI(global::Sekai.APICore<global::Sekai.ApiData.UserMysekaiHousingCompetitionSubmitRequest, global::Sekai.SuiteUser> apiCore)
		{
			if (apiCore.CurrentState == global::Sekai.APIState.SuccessComplete)
			{
				status = Status.Success;
				global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.UpdateAll(apiCore.Response);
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
				if (!(errorCode == "mysekai_housing_competition_out_of_submit_term"))
				{
					if (errorCode == "user_mysekai_housing_competition_updated")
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
