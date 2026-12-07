using System.Threading;
using CP;
using Cysharp.Threading.Tasks;
using Sekai.Api;
using Sekai.ApiData;

namespace Sekai.Service
{
	public sealed class PostUserGachaCharacterService : ServiceBase
	{
		public bool IsSuccess => status == Status.Success;

		public global::Sekai.ApiData.UserGachaSelectCharacterResponse Response { get; private set; }

		public async global::Cysharp.Threading.Tasks.UniTask ExecuteAsync(int gachaId, global::Sekai.ApiData.UserGachaSelectCharacterRequest request, global::System.Threading.CancellationToken ct = default(global::System.Threading.CancellationToken))
		{
			Response = null;
			status = Status.None;
			global::Sekai.Api.PostUserGachaCharacterApi caller = new global::Sekai.Api.PostUserGachaCharacterApi(global::CP.SingletonMonoBehaviour<global::Sekai.UserAccountManager>.Instance.Data.UserId, gachaId, request);
			global::Sekai.APIExecutor.Instance.Execute(caller, OnFinishAPI, null, global::Sekai.APICoreParam.AfterErrorDetectionType.Ok, global::Sekai.APICoreParam.AfterInterruptionType.Restart);
			await global::Cysharp.Threading.Tasks.UniTask.WaitUntil(() => (uint)status >> 1 << 1 == 2, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, ct);
			Check();
		}

		private void OnFinishAPI(global::Sekai.APICore<global::Sekai.ApiData.UserGachaSelectCharacterRequest, global::Sekai.ApiData.UserGachaSelectCharacterResponse> apiCore)
		{
			Response = apiCore.Response;
			if (apiCore.CurrentState == global::Sekai.APIState.SuccessComplete)
			{
				status = Status.Success;
				global::Sekai.ApiData.UserGachaSelectCharacterResponse response = apiCore.Response;
				if (response != null && response.updatedResources != null)
				{
					global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.UpdateAll(apiCore.Response.updatedResources);
				}
			}
			else
			{
				httpStatusCode = apiCore.HttpInfo.ResultInfo.StatusCode;
				status = Status.Error;
			}
		}
	}
}
