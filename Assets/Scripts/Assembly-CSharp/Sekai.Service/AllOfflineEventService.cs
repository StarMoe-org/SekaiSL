using System;
using System.Collections.Generic;
using System.Threading;
using CP;
using Cysharp.Threading.Tasks;
using Sekai.Api;
using Sekai.ApiData;

namespace Sekai.Service
{
	public class AllOfflineEventService : ServiceBase
	{
		private global::Sekai.ApiData.UserOfflineEventResponse _apiResponse;

		public async global::Cysharp.Threading.Tasks.UniTask<global::System.Collections.Generic.IReadOnlyList<global::Sekai.UserOfflineEvent>> ExecuteReceiveAPI(global::System.Threading.CancellationToken ct = default(global::System.Threading.CancellationToken))
		{
			global::System.Collections.Generic.List<global::Sekai.UserOfflineEvent> result;
			try
			{
				_apiResponse = null;
				status = Status.None;
				global::Sekai.APIExecutor.Instance.Execute(new global::Sekai.Api.GetUserAllOfflineEventApi(global::CP.SingletonMonoBehaviour<global::Sekai.UserAccountManager>.Instance.Data.UserId), OnFinishAPI, OnInterruptionAPI, global::Sekai.APICoreParam.AfterErrorDetectionType.RetryCancel, global::Sekai.APICoreParam.AfterInterruptionType.Stay);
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
			if (status == Status.Success)
			{
				global::Sekai.ApiData.UserOfflineEventResponse apiResponse = _apiResponse;
				if (apiResponse != null)
				{
					result = apiResponse.offlineEventInfo;
					return result;
				}
			}
			result = null;
			return result;
		}

		private void OnFinishAPI(global::Sekai.APICore<global::Sekai.EmptyRequest, global::Sekai.ApiData.UserOfflineEventResponse> apiCore)
		{
			_apiResponse = apiCore.Response;
			httpStatusCode = apiCore.HttpInfo.ResultInfo.StatusCode;
			if (apiCore.CurrentState == global::Sekai.APIState.SuccessComplete)
			{
				status = Status.Success;
			}
		}

		private void OnInterruptionAPI()
		{
			status = Status.Error;
		}
	}
}
