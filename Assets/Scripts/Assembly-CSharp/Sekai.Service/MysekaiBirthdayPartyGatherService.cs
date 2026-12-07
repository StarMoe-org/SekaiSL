using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using CP;
using Cysharp.Threading.Tasks;
using Sekai.Api;
using Sekai.ApiData;
using Sekai.Mysekai;

namespace Sekai.Service
{
	public class MysekaiBirthdayPartyGatherService : ServiceBase
	{
		private const int RETRY_COUNT = 3;

		private global::Sekai.ApiData.UserBirthdayPartyGatherResponse _apiResponse;

		

		private async global::Cysharp.Threading.Tasks.UniTask<global::Sekai.ApiData.UserBirthdayPartyGatherResponse> ExecuteAPI(global::Sekai.ApiData.UserBirthdayPartyGatherRequest request, global::System.Threading.CancellationToken ct)
		{
			global::Sekai.ApiData.UserBirthdayPartyGatherResponse result;
			try
			{
				_apiResponse = null;
				status = Status.None;
				global::Sekai.APIExecutor.Instance.Execute(new global::Sekai.Api.PutUserMysekaiBirthdayPartyGatherApi(global::CP.SingletonMonoBehaviour<global::Sekai.UserAccountManager>.Instance.Data.UserId, request), OnFinishAPI, null, global::Sekai.APICoreParam.AfterErrorDetectionType.Through, global::Sekai.APICoreParam.AfterInterruptionType.Stay);
				await global::Cysharp.Threading.Tasks.UniTask.WaitUntil(() => (uint)status >> 1 << 1 == 2, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, ct);
			}
			catch (global::System.Exception ex)
			{
				if (ex is global::System.OperationCanceledException)
				{
					result = null;
					return result;
				}
				throw ex;
			}
			if (status != Status.Success)
			{
				result = null;
			}
			else
			{
				result = _apiResponse;
				return result;
			}
			return result;
		}

		private void OnFinishAPI(global::Sekai.APICore<global::Sekai.ApiData.UserBirthdayPartyGatherRequest, global::Sekai.ApiData.UserBirthdayPartyGatherResponse> apiCore)
		{
			_apiResponse = apiCore.Response;
			httpStatusCode = apiCore.HttpInfo.ResultInfo.StatusCode;
			Status status;
			if (apiCore.CurrentState == global::Sekai.APIState.SuccessComplete)
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.UpdateAll(apiCore.Response.updatedResources);
				status = Status.Success;
			}
			else
			{
				status = Status.Error;
			}
			base.status = status;
		}
	}
}
