using System;
using Cysharp.Threading.Tasks;

namespace Sekai.Service
{
	public class VirtualLiveLogDataService : ServiceBase
	{
		

		private void OnFinishSendLogAPI(global::Sekai.APICore<global::Sekai.UserVirtualLiveWaitingRoomLogRequest, global::Sekai.EmptyResponse> apiCore)
		{
			Status status;
			if (apiCore.CurrentState == global::Sekai.APIState.SuccessComplete)
			{
				status = Status.Success;
			}
			else
			{
				httpStatusCode = apiCore.HttpInfo.ResultInfo.StatusCode;
				status = Status.Error;
			}
			base.status = status;
		}
	}
}
