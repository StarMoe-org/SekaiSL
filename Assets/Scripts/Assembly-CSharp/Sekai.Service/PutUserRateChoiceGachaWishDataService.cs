using System.Threading;
using CP;
using Cysharp.Threading.Tasks;
using Sekai.Api;
using Sekai.ApiData;

namespace Sekai.Service
{
	public sealed class PutUserRateChoiceGachaWishDataService : ServiceBase
	{
		public bool IsSuccess => status == Status.Success;

		public global::Sekai.ApiData.UserRateChoiceGachaWishResponse Response { get; private set; }

		public async global::Cysharp.Threading.Tasks.UniTask ExecuteAsync(global::Sekai.ApiData.UserRateChoiceGachaWishRequest request, global::System.Threading.CancellationToken ct = default(global::System.Threading.CancellationToken))
		{
			Response = null;
			status = Status.None;
			global::Sekai.Api.PutUserRateChoiceGachaWishApi caller = new global::Sekai.Api.PutUserRateChoiceGachaWishApi(global::CP.SingletonMonoBehaviour<global::Sekai.UserAccountManager>.Instance.Data.UserId, request);
			global::Sekai.APIExecutor.Instance.Execute(caller, OnFinishAPI, null, global::Sekai.APICoreParam.AfterErrorDetectionType.RetryCancel, global::Sekai.APICoreParam.AfterInterruptionType.Stay);
			await global::Cysharp.Threading.Tasks.UniTask.WaitUntil(() => (uint)status >> 1 << 1 == 2, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, ct);
			Check();
		}

		private void OnFinishAPI(global::Sekai.APICore<global::Sekai.ApiData.UserRateChoiceGachaWishRequest, global::Sekai.ApiData.UserRateChoiceGachaWishResponse> apiCore)
		{
			Response = apiCore.Response;
			if (apiCore.CurrentState == global::Sekai.APIState.SuccessComplete)
			{
				status = Status.Success;
				global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.UpdateAll(apiCore.Response.updatedResources);
			}
			else
			{
				httpStatusCode = apiCore.HttpInfo.ResultInfo.StatusCode;
				status = Status.Error;
			}
		}
	}
}
