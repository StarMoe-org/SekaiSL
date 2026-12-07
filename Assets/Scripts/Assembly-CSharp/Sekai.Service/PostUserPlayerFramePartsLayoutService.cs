using System.Threading;
using CP;
using Cysharp.Threading.Tasks;
using Sekai.Api;
using Sekai.ApiData;

namespace Sekai.Service
{
	public sealed class PostUserPlayerFramePartsLayoutService : ServiceBase
	{
		private global::Sekai.ApiData.UserPlayerFrameEditPartsLayoutResponse _response;

		public bool IsSuccess => status == Status.Success;

		public async global::Cysharp.Threading.Tasks.UniTask<global::Sekai.ApiData.UserPlayerFrameEditPartsLayoutResponse> ExecuteAsync(int playerFrameId, global::Sekai.ApiData.UserPlayerFrameEditPartsLayoutRequest request, global::System.Threading.CancellationToken ct = default(global::System.Threading.CancellationToken))
		{
			_response = null;
			status = Status.None;
			global::Sekai.Api.PostUserPlayerFramePartsLayoutApi caller = new global::Sekai.Api.PostUserPlayerFramePartsLayoutApi(global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.Information.UserId, playerFrameId, request);
			global::Sekai.APIExecutor.Instance.Execute(caller, OnFinishAPI, OnInterruption, global::Sekai.APICoreParam.AfterErrorDetectionType.RetryCancel, global::Sekai.APICoreParam.AfterInterruptionType.Restart);
			await global::Cysharp.Threading.Tasks.UniTask.WaitUntil(() => (uint)status >> 1 << 1 == 2, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, ct);
			Check();
			return _response;
		}

		private void OnInterruption()
		{
			status = Status.Error;
		}

		private void OnFinishAPI(global::Sekai.APICore<global::Sekai.ApiData.UserPlayerFrameEditPartsLayoutRequest, global::Sekai.ApiData.UserPlayerFrameEditPartsLayoutResponse> apiCore)
		{
			httpStatusCode = apiCore.HttpInfo.ResultInfo.StatusCode;
			if (apiCore.CurrentState == global::Sekai.APIState.SuccessComplete)
			{
				_response = apiCore.Response;
				status = Status.Success;
				global::Sekai.ApiData.UserPlayerFrameEditPartsLayoutResponse response = apiCore.Response;
				if (response != null && response.updatedResources != null)
				{
					global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.UpdateAll(apiCore.Response.updatedResources);
				}
			}
		}
	}
}
