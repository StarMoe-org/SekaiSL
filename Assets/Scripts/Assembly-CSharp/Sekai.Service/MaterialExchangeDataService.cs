using System;
using CP;
using CP.API;
using Cysharp.Threading.Tasks;

namespace Sekai.Service
{
	public class MaterialExchangeDataService : ServiceBase
	{
		private global::System.Action _onFinish;

		public bool IsSuccess => status == Status.Success;

		public int[] ReleasedActionSetIds { get; private set; }

		public async global::Cysharp.Threading.Tasks.UniTask Exchange(int id, int costGroupId, int count = 1, global::System.Action onFinish = null)
		{
			_onFinish = onFinish;
			status = Status.None;
			
			
			await global::Cysharp.Threading.Tasks.UniTask.WaitUntil(() => (uint)status >> 1 << 1 == 2);
			Check();
		}

		private void OnFinishExchangeAPI(global::Sekai.APICore<global::Sekai.EmptyRequest, global::Sekai.UserExchangeResponse> apiCore)
		{
			if (apiCore.CurrentState == global::Sekai.APIState.SuccessComplete)
			{
				status = Status.Success;
				ReleasedActionSetIds = apiCore.Response.releasedActionSetIds;
			}
			else
			{
				httpStatusCode = apiCore.HttpInfo.ResultInfo.StatusCode;
				status = Status.Error;
			}
			_onFinish?.Invoke();
		}

		private global::Sekai.APIErrorHandleActionAssign ErrorHandledExchange(global::CP.UnityWebRequestClient httpInfo, global::Sekai.ClientErrorInfomation clientErrorInfo)
		{
			if (httpInfo.ResultInfo.StatusCode == 409)
			{
				return new global::Sekai.APIErrorHandleActionAssign(global::Sekai.WordingManager.Get("MSG_TICKET_EXCHANGE_EXPIRED"), global::Sekai.APICoreParam.AfterErrorDetectionType.SubWindow, global::Sekai.APICoreParam.AfterInterruptionType.Stay);
			}
			return null;
		}
	}
}
