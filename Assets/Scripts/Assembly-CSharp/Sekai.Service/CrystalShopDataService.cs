using System;
using Cysharp.Threading.Tasks;

namespace Sekai.Service
{
	public class CrystalShopDataService : ServiceBase
	{
		private global::Sekai.UserShopItemResponse userShopItemResponse;

		private global::System.Action<global::Sekai.APICore<global::Sekai.EmptyRequest, global::Sekai.UserShopItemResponse>> onFinish;

		public async global::Cysharp.Threading.Tasks.UniTask<global::Sekai.UserShopItemResponse> Load(global::System.Action<global::Sekai.APICore<global::Sekai.EmptyRequest, global::Sekai.UserShopItemResponse>> onFinish = null)
		{
			status = Status.None;
			this.onFinish = onFinish;
			
			
			await global::Cysharp.Threading.Tasks.UniTask.WaitUntil(() => (uint)status >> 1 << 1 == 2);
			
			{
				Check();
			}
			return userShopItemResponse;
		}

		private void OnFinishShopItemAPI(global::Sekai.APICore<global::Sekai.EmptyRequest, global::Sekai.UserShopItemResponse> apiCore)
		{
			onFinish?.Invoke(apiCore);
			if (apiCore.CurrentState == global::Sekai.APIState.SuccessComplete)
			{
				status = Status.Success;
				userShopItemResponse = apiCore.Response;
			}
			else
			{
				httpStatusCode = apiCore.HttpInfo.ResultInfo.StatusCode;
				status = Status.Error;
			}
		}
	}
}
