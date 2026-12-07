using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using CP;
using Cysharp.Threading.Tasks;
using Sekai.Api;
using Sekai.ApiData;

namespace Sekai.Service
{
	public class TargetOfflineEventService : ServiceBase
	{
		private global::Sekai.ApiData.UserOfflineEventResponse _apiResponse;

		public async global::Cysharp.Threading.Tasks.UniTask<global::Sekai.UserOfflineEvent[]> GetNeedDisplayOfflineEvents(int[] offlineEventIds, global::System.Threading.CancellationToken ct = default(global::System.Threading.CancellationToken))
		{
			global::Sekai.UserOfflineEvent[] result;
			if (offlineEventIds != null && offlineEventIds.Length != 0)
			{
				global::System.Collections.Generic.List<int> checkedOfflineEventList = global::Sekai.ApplicationLocalSettings.LoadFromStorage().HasCheckedCanEntryOfflineEventList;
				int[] array = offlineEventIds.Where((int x) => checkedOfflineEventList.All((int e) => x != e)).ToArray();
				if (array.Length != 0)
				{
					global::Sekai.ApiData.UserOfflineEventResponse userOfflineEventResponse = await ExecuteReceiveAPI(array, ct);
					if (userOfflineEventResponse != null)
					{
						result = userOfflineEventResponse.offlineEventInfo.Where((global::Sekai.UserOfflineEvent x) => x.OfflineEventEntryStatus == global::Sekai.OfflineEventEntryStatus.entry).ToArray();
						return result;
					}
				}
			}
			result = null;
			return result;
		}

		public async global::Cysharp.Threading.Tasks.UniTask<global::Sekai.ApiData.UserOfflineEventResponse> ExecuteReceiveAPI(int[] offlineEventIds, global::System.Threading.CancellationToken ct = default(global::System.Threading.CancellationToken))
		{
			global::Sekai.ApiData.UserOfflineEventResponse result;
			try
			{
				_apiResponse = null;
				status = Status.None;
				global::Sekai.APIExecutor.Instance.Execute(new global::Sekai.Api.GetUserTargetOfflineEventApi(global::CP.SingletonMonoBehaviour<global::Sekai.UserAccountManager>.Instance.Data.UserId, offlineEventIds), OnFinishAPI, null, global::Sekai.APICoreParam.AfterErrorDetectionType.RetryCancel, global::Sekai.APICoreParam.AfterInterruptionType.Stay);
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

		private void OnFinishAPI(global::Sekai.APICore<global::Sekai.EmptyRequest, global::Sekai.ApiData.UserOfflineEventResponse> apiCore)
		{
			_apiResponse = apiCore.Response;
			httpStatusCode = apiCore.HttpInfo.ResultInfo.StatusCode;
			status = ((apiCore.CurrentState != global::Sekai.APIState.SuccessComplete) ? Status.Error : Status.Success);
		}
	}
}
