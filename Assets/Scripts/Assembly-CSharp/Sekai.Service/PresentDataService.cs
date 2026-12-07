using System.Collections.Generic;
using CP;
using Cysharp.Threading.Tasks;

namespace Sekai.Service
{
	public class PresentDataService : ServiceBase
	{
		private global::Sekai.UserPresentReceiveResponse userPresentReceiveResponse;

		private global::Sekai.UserPresentHistoriesResponse _userPresentHistoriesResponse;

		public async global::Cysharp.Threading.Tasks.UniTask<global::Sekai.UserPresentHistoriesResponse> Load()
		{
			status = Status.None;
			
			
			await global::Cysharp.Threading.Tasks.UniTask.WaitUntil(() => (uint)status >> 1 << 1 == 2);
			Check();
			return _userPresentHistoriesResponse;
		}

		public async global::Cysharp.Threading.Tasks.UniTask<global::Sekai.UserPresentReceiveResponse> Receive(global::System.Collections.Generic.List<string> presentIds)
		{
			status = Status.None;
			
			
			await global::Cysharp.Threading.Tasks.UniTask.WaitUntil(() => (uint)status >> 1 << 1 == 2);
			Check();
			return userPresentReceiveResponse;
		}

		private void OnFinishPresentHistoriesAPI(global::Sekai.APICore<global::Sekai.EmptyRequest, global::Sekai.UserPresentHistoriesResponse> apiCore)
		{
			if (apiCore.CurrentState == global::Sekai.APIState.SuccessComplete)
			{
				status = Status.Success;
				_userPresentHistoriesResponse = apiCore.Response;
			}
			else
			{
				httpStatusCode = apiCore.HttpInfo.ResultInfo.StatusCode;
				status = Status.Error;
			}
		}

		private void OnFinishPresentReceiveAPI(global::Sekai.APICore<global::Sekai.UserPresentAPIRequest, global::Sekai.UserPresentReceiveResponse> apiCore)
		{
			if (apiCore.CurrentState == global::Sekai.APIState.SuccessComplete)
			{
				status = Status.Success;
				userPresentReceiveResponse = apiCore.Response;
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
