using System;
using Cysharp.Threading.Tasks;

namespace Sekai.Service
{
	public class VirtualLiveFinishAPIService : ServiceBase
	{
		private global::Sekai.UserVirtualLiveUpdateResponse virtualLiveUpdateResponse;

		public async global::Cysharp.Threading.Tasks.UniTask<global::Sekai.UserVirtualLiveUpdateResponse> ExecuteFinishAPI(int virtualLiveId, int virtualLiveScheduleId)
		{
			status = Status.None;
			global::Sekai.UserVirtualLiveUpdateRequest userVirtualLiveUpdateRequest = new global::Sekai.UserVirtualLiveUpdateRequest();
			userVirtualLiveUpdateRequest.requestId = $"{(global::System.Guid.NewGuid())}";
			
			
			
			await global::Cysharp.Threading.Tasks.UniTask.WaitUntil(() => (uint)status >> 1 << 1 == 2);
			Check();
			return virtualLiveUpdateResponse;
		}

		private void OnFinishedAPI(global::Sekai.APICore<global::Sekai.UserVirtualLiveUpdateRequest, global::Sekai.UserVirtualLiveUpdateResponse> apiCore)
		{
			if (apiCore.CurrentState == global::Sekai.APIState.SuccessComplete)
			{
				status = Status.Success;
				virtualLiveUpdateResponse = apiCore.Response;
			}
			else
			{
				httpStatusCode = apiCore.HttpInfo.ResultInfo.StatusCode;
				status = Status.Error;
			}
		}
	}
}
