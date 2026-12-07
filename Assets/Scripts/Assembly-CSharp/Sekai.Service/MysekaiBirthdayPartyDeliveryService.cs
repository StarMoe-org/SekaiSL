using System;
using System.Threading;
using CP;
using Cysharp.Threading.Tasks;
using Sekai.Api;
using Sekai.ApiData;

namespace Sekai.Service
{
	public class MysekaiBirthdayPartyDeliveryService : ServiceBase
	{
		private global::Sekai.ApiData.UserBirthdayPartyDeliveryResponse _apiResponse;

		public async global::Cysharp.Threading.Tasks.UniTask<global::Sekai.ApiData.UserBirthdayPartyDeliveryResponse> ExecuteAPI(int birthdayPartyId, int consumedCostCount, global::System.Threading.CancellationToken ct = default(global::System.Threading.CancellationToken))
		{
			global::Sekai.ApiData.UserBirthdayPartyDeliveryResponse result;
			try
			{
				_apiResponse = null;
				status = Status.None;
				global::Sekai.ApiData.UserBirthdayPartyDeliveryRequest userBirthdayPartyDeliveryRequest = new global::Sekai.ApiData.UserBirthdayPartyDeliveryRequest();
				userBirthdayPartyDeliveryRequest.consumedDeliveryMaterialCount = consumedCostCount;
				global::Sekai.APIExecutor.Instance.Execute(new global::Sekai.Api.PutUserMysekaiBirthdayPartyDeliveryApi(global::CP.SingletonMonoBehaviour<global::Sekai.UserAccountManager>.Instance.Data.UserId, birthdayPartyId, userBirthdayPartyDeliveryRequest), OnFinishAPI, OnInterruptionAPI, global::Sekai.APICoreParam.AfterErrorDetectionType.RetryCancel, global::Sekai.APICoreParam.AfterInterruptionType.Stay);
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

		private void OnFinishAPI(global::Sekai.APICore<global::Sekai.ApiData.UserBirthdayPartyDeliveryRequest, global::Sekai.ApiData.UserBirthdayPartyDeliveryResponse> apiCore)
		{
			_apiResponse = apiCore.Response;
			httpStatusCode = apiCore.HttpInfo.ResultInfo.StatusCode;
			if (apiCore.CurrentState == global::Sekai.APIState.SuccessComplete)
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.UpdateAll(apiCore.Response.updatedResources);
				status = Status.Success;
			}
		}

		private void OnInterruptionAPI()
		{
			status = Status.Error;
		}
	}
}
