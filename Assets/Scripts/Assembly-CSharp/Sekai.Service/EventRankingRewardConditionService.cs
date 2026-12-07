using System;
using System.Threading;
using CP;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using Sekai.Api;
using Sekai.ApiData;

namespace Sekai.Service
{
	public class EventRankingRewardConditionService : ServiceBase
	{
		private global::Sekai.ApiData.UserEventRankingRewardConditionResponse _response;

		public async global::Cysharp.Threading.Tasks.UniTask<global::Sekai.ApiData.UserEventRankingRewardConditionResponse> Execute(int eventId, global::System.Threading.CancellationToken ct = default(global::System.Threading.CancellationToken))
		{
			status = Status.None;
			global::Sekai.Api.GetUserEventRankingRewardConditionApi caller = new global::Sekai.Api.GetUserEventRankingRewardConditionApi(global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.Information.UserId, eventId);
			global::Sekai.APIExecutor.Instance.Execute(caller, OnFinishedAPI, () =>
			{
				status = Status.Error;
			}, global::Sekai.APICoreParam.AfterErrorDetectionType.RetryCancel, global::Sekai.APICoreParam.AfterInterruptionType.Restart);
			await global::Cysharp.Threading.Tasks.UniTask.WaitUntil(() => (uint)status >> 1 << 1 == 2, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, ct);
			try
			{
				Check();
			}
			catch (global::System.Exception ex)
			{
				if (!(ex is ServiceException))
				{
					throw ex;
				}
				global::CP.LogUtility.LogException(ex);
				if (this == null)
				{
					throw new global::System.NullReferenceException();
				}
			}
			global::Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskMethodBuilder<global::Sekai.ApiData.UserEventRankingRewardConditionResponse> asyncUniTaskMethodBuilder = default;
			_ = asyncUniTaskMethodBuilder;
			return _response;
		}

		private void OnFinishedAPI(global::Sekai.APICore<global::Sekai.EmptyRequest, global::Sekai.ApiData.UserEventRankingRewardConditionResponse> apiCore)
		{
			httpStatusCode = apiCore.HttpInfo.ResultInfo.StatusCode;
			if (apiCore.CurrentState == global::Sekai.APIState.SuccessComplete)
			{
				status = Status.Success;
				_response = apiCore.Response;
			}
		}
	}
}
