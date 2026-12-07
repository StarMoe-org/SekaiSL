using CP;
using CP.API;
using Cysharp.Threading.Tasks;

namespace Sekai.Service
{
	public class GachaItemExchangeDataService : ServiceBase
	{
		public global::Sekai.APICore<global::Sekai.UserGachaCeilExchangeRequest, global::Sekai.UserGachaCeilExchangeResponse> Param { get; private set; }

		public async global::Cysharp.Threading.Tasks.UniTask Exchange(global::Sekai.UserGachaCeilExchangeRequest request)
		{
			status = Status.None;
			
			
			await global::Cysharp.Threading.Tasks.UniTask.WaitUntil(() => (uint)status >> 1 << 1 == 2);
			Check();
		}

		private void OnFinishExchangeAPI(global::Sekai.APICore<global::Sekai.UserGachaCeilExchangeRequest, global::Sekai.UserGachaCeilExchangeResponse> param)
		{
			Param = param;
			Status status;
			if (param.CurrentState == global::Sekai.APIState.SuccessComplete)
			{
				status = Status.Success;
			}
			else
			{
				httpStatusCode = param.HttpInfo.ResultInfo.StatusCode;
				status = Status.Error;
			}
			base.status = status;
		}

		private global::Sekai.APIErrorHandleActionAssign ErrorHandledExchange(global::CP.UnityWebRequestClient httpInfo, global::Sekai.ClientErrorInfomation clientErrorInfo)
		{
			if (httpInfo.ResultInfo.StatusCode == 409)
			{
				return new global::Sekai.APIErrorHandleActionAssign(global::Sekai.WordingManager.Get("MSG_GACHA_ITEM_EXCHANGE_EXPIRED"), global::Sekai.APICoreParam.AfterErrorDetectionType.SubWindow, global::Sekai.APICoreParam.AfterInterruptionType.Stay);
			}
			return null;
		}
	}
}
