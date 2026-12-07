using System;
using System.Collections.Generic;
using CP;
using CP.API;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;

namespace Sekai.Service
{
	public class BillingDataService : ServiceBase
	{
		private global::Sekai.UserInfoBillingReceiveResponse userInfoBillingReceiveResponse;

		private global::Sekai.UserBeforeBillingReceiveResponse userBeforeBillingReceiveResponse;

		private global::Sekai.UserDeferredBillingAPIResponse userDeferredBillingAPIResponse;

		private global::Sekai.UserBillingReceiveResponse userBillingReceiveResponse;

		private global::Sekai.UserAfterBillingReceiveResponse userAfterBillingReceiveResponse;

		private global::Sekai.UserBillingRefundReceiveResponse userBillingRefundReceiveResponse;

		private global::Sekai.UserDeferredSyncAPIResponse userDeferredSyncAPIResponse;

		public async global::Cysharp.Threading.Tasks.UniTask<global::Sekai.UserInfoBillingReceiveResponse> InfoBilling(string receipt)
		{
			status = Status.None;
			
			
			await global::Cysharp.Threading.Tasks.UniTask.WaitUntil(() => (uint)status >> 1 << 1 == 2);
			Check();
			return userInfoBillingReceiveResponse;
		}

		private void OnFinishInfoBillingAPI(global::Sekai.APICore<global::Sekai.UserInfoBillingAPIRequest, global::Sekai.UserInfoBillingReceiveResponse> apiCore)
		{
			if (apiCore.CurrentState == global::Sekai.APIState.SuccessComplete)
			{
				status = Status.Success;
				userInfoBillingReceiveResponse = apiCore.Response;
			}
			else
			{
				int num = (httpStatusCode = apiCore.HttpInfo.ResultInfo.StatusCode);
				status = Status.Error;
				global::CP.LogUtility.LogError("HttpStatusCode : " + num + " Message: PutInfoBillingAPI Error");
			}
		}

		public async global::Cysharp.Threading.Tasks.UniTask<global::Sekai.UserBeforeBillingReceiveResponse> BeforeBilling(int itemId)
		{
			status = Status.None;
			
			
			await global::Cysharp.Threading.Tasks.UniTask.WaitUntil(() => (uint)status >> 1 << 1 == 2);
			Check();
			return userBeforeBillingReceiveResponse;
		}

		private void OnFinishBeforeBillingAPI(global::Sekai.APICore<global::Sekai.UserBeforeBillingAPIRequest, global::Sekai.UserBeforeBillingReceiveResponse> apiCore)
		{
			if (apiCore.CurrentState == global::Sekai.APIState.SuccessComplete)
			{
				status = Status.Success;
				userBeforeBillingReceiveResponse = apiCore.Response;
			}
			else
			{
				int num = (httpStatusCode = apiCore.HttpInfo.ResultInfo.StatusCode);
				status = Status.Error;
				global::CP.LogUtility.LogError("HttpStatusCode : " + num + " Message: PostUserBeforeBillingAPI Error");
			}
		}

		public async global::Cysharp.Threading.Tasks.UniTask<global::Sekai.UserDeferredBillingAPIResponse> DeferredBilling(string receipt, string signature)
		{
			status = Status.None;
			
			
			await global::Cysharp.Threading.Tasks.UniTask.WaitUntil(() => (uint)status >> 1 << 1 == 2);
			Check();
			return userDeferredBillingAPIResponse;
		}

		private void OnFinishDeferredBillingAPI(global::Sekai.APICore<global::Sekai.UserDeferredBillingAPIRequest, global::Sekai.UserDeferredBillingAPIResponse> apiCore)
		{
			if (apiCore.CurrentState == global::Sekai.APIState.SuccessComplete)
			{
				status = Status.Success;
				userDeferredBillingAPIResponse = apiCore.Response;
			}
			else
			{
				int num = (httpStatusCode = apiCore.HttpInfo.ResultInfo.StatusCode);
				status = Status.Error;
				global::CP.LogUtility.LogError("HttpStatusCode : " + num + " Message: PostUserDeferredBillingAPI Error");
			}
		}

		public async global::Cysharp.Threading.Tasks.UniTask<global::Sekai.UserBillingReceiveResponse> Billing(string receipt, string signature)
		{
			httpStatusCode = 200;
			status = Status.None;
			
			
			await global::Cysharp.Threading.Tasks.UniTask.WaitUntil(() => (uint)status >> 1 << 1 == 2);
			try
			{
				Check();
			}
			catch (global::System.Exception ex)
			{
				if (!(ex is ServiceException))
				{
					throw ex;
				}
				if (((ServiceException)ex).HttpStatusCode != 409)
				{
					throw;
				}
				if (this == null)
				{
					throw new global::System.NullReferenceException();
				}
			}
			global::Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskMethodBuilder<global::Sekai.UserBillingReceiveResponse> asyncUniTaskMethodBuilder = default;
			_ = asyncUniTaskMethodBuilder;
			return userBillingReceiveResponse;
		}

		private global::Sekai.APIErrorHandleActionAssign ErrorHandledBilling(global::CP.UnityWebRequestClient httpInfo, global::Sekai.ClientErrorInfomation clientErrorInfo)
		{
			if (httpInfo.ResultInfo.StatusCode == 409)
			{
				return new global::Sekai.APIErrorHandleActionAssign(global::Sekai.WordingManager.Get("MSG_SHOP_REFLECT_ERROR"), global::Sekai.APICoreParam.AfterErrorDetectionType.Through, global::Sekai.APICoreParam.AfterInterruptionType.Stay);
			}
			return null;
		}

		private void OnFinishBillingAPI(global::Sekai.APICore<global::Sekai.UserBillingAPIRequest, global::Sekai.UserBillingReceiveResponse> apiCore)
		{
			if (apiCore.CurrentState == global::Sekai.APIState.SuccessComplete)
			{
				this.userBillingReceiveResponse = apiCore.Response;
				global::CP.HttpResult resultInfo = apiCore.HttpInfo.ResultInfo;
				this.userBillingReceiveResponse.HttpStatusCode = resultInfo.StatusCode;
				status = Status.Success;
				return;
			}
			global::Sekai.UserBillingReceiveResponse userBillingReceiveResponse = new global::Sekai.UserBillingReceiveResponse();
			userBillingReceiveResponse.HttpStatusCode = apiCore.HttpInfo.ResultInfo.StatusCode;
			this.userBillingReceiveResponse = userBillingReceiveResponse;
			global::Sekai.ClientErrorInfomation clientErrorInfo = apiCore.Result.ClientErrorInfo;
			global::Sekai.UserBillingReceiveResponse userBillingReceiveResponse2 = this.userBillingReceiveResponse;
			string text;
			if (clientErrorInfo != null)
			{
				global::Sekai.ClientErrorResponse response = clientErrorInfo.Response;
				if (response == null)
				{
					text = string.Empty;
				}
				else
				{
					text = response.ErrorCode;
					if (text == null)
					{
						userBillingReceiveResponse2 = ((clientErrorInfo != null) ? userBillingReceiveResponse2 : null);
						text = string.Empty;
					}
					else
					{
						userBillingReceiveResponse2 = ((clientErrorInfo != null) ? userBillingReceiveResponse2 : null);
					}
				}
			}
			else
			{
				text = string.Empty;
			}
			userBillingReceiveResponse2.SetErrorCode(text);
			int num = (httpStatusCode = apiCore.HttpInfo.ResultInfo.StatusCode);
			status = Status.Error;
			global::CP.LogUtility.LogError("HttpStatusCode : " + num + " Message: PutUserBillingAPI Error");
		}

		public async global::Cysharp.Threading.Tasks.UniTask<global::Sekai.UserAfterBillingReceiveResponse> AfterBilling(string receipt)
		{
			status = Status.None;
			
			
			await global::Cysharp.Threading.Tasks.UniTask.WaitUntil(() => (uint)status >> 1 << 1 == 2);
			Check();
			return userAfterBillingReceiveResponse;
		}

		private void OnFinishAfterBillingAPI(global::Sekai.APICore<global::Sekai.UserAfterBillingAPIRequest, global::Sekai.UserAfterBillingReceiveResponse> apiCore)
		{
			if (apiCore.CurrentState == global::Sekai.APIState.SuccessComplete)
			{
				status = Status.Success;
				userAfterBillingReceiveResponse = apiCore.Response;
				return;
			}
			status = Status.Error;
			int statusCode = apiCore.HttpInfo.ResultInfo.StatusCode;
			userAfterBillingReceiveResponse = null;
			httpStatusCode = statusCode;
			global::CP.LogUtility.LogError("HttpStatusCode : " + httpStatusCode + " Message: PutAfterBillingAPI Error");
		}

		public async global::Cysharp.Threading.Tasks.UniTask<global::Sekai.UserBillingRefundReceiveResponse> Refund()
		{
			status = Status.None;
			
			
			await global::Cysharp.Threading.Tasks.UniTask.WaitUntil(() => (uint)status >> 1 << 1 == 2);
			Check();
			return userBillingRefundReceiveResponse;
		}

		private void OnFinishBillingRefundAPI(global::Sekai.APICore<global::Sekai.EmptyRequest, global::Sekai.UserBillingRefundReceiveResponse> apiCore)
		{
			if (apiCore.CurrentState == global::Sekai.APIState.SuccessComplete)
			{
				status = Status.Success;
				userBillingRefundReceiveResponse = apiCore.Response;
			}
			else
			{
				int num = (httpStatusCode = apiCore.HttpInfo.ResultInfo.StatusCode);
				status = Status.Error;
				global::CP.LogUtility.LogError("HttpStatusCode : " + num + " Message: PatchUserBillingRefundAPI Error");
			}
		}

		public async global::Cysharp.Threading.Tasks.UniTask<global::Sekai.UserDeferredSyncAPIResponse> SyncNotReflectedReceipt(global::Sekai.UserDeferredSyncAPIRequest request)
		{
			status = Status.None;
			
			
			await global::Cysharp.Threading.Tasks.UniTask.WaitUntil(() => (uint)status >> 1 << 1 == 2);
			Check();
			return userDeferredSyncAPIResponse;
		}

		private void OnFinishNotReflectedReceiptAPI(global::Sekai.APICore<global::Sekai.UserDeferredSyncAPIRequest, global::Sekai.UserDeferredSyncAPIResponse> apiCore)
		{
			if (apiCore.CurrentState == global::Sekai.APIState.SuccessComplete)
			{
				status = Status.Success;
				userDeferredSyncAPIResponse = apiCore.Response;
			}
			else
			{
				int num = (httpStatusCode = apiCore.HttpInfo.ResultInfo.StatusCode);
				status = Status.Error;
				global::CP.LogUtility.LogError("HttpStatusCode : " + num + " Message: SyncNotReflectedReceipt Error");
			}
		}

		public async global::Cysharp.Threading.Tasks.UniTask<bool> CancelBilling(int billingShopItemId)
		{
			status = Status.None;
			
			
			await global::Cysharp.Threading.Tasks.UniTask.WaitUntil(() => (uint)status >> 1 << 1 == 2);
			global::Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskMethodBuilder<bool> asyncUniTaskMethodBuilder = default;
			_ = asyncUniTaskMethodBuilder;
			return status == Status.Success;
		}

		private void OnFinishCancelBillingAPI(global::Sekai.APICore<global::Sekai.EmptyRequest, global::Sekai.EmptyResponse> aPICore)
		{
			if (aPICore.Result.State == global::Sekai.APIState.SuccessComplete)
			{
				status = Status.Success;
			}
		}

		public async global::Cysharp.Threading.Tasks.UniTask<global::System.Collections.Generic.IReadOnlyList<string>> CancelBillingBulk(string[] billingProductIds)
		{
			status = Status.None;
			global::System.Collections.Generic.IReadOnlyList<string> canceledBillingProductIds = null;
			
			
			await global::Cysharp.Threading.Tasks.UniTask.WaitUntil(() => (uint)status >> 1 << 1 == 2);
			global::System.Collections.Generic.IReadOnlyList<string> readOnlyList = canceledBillingProductIds;
			if (readOnlyList == null)
			{
				readOnlyList = new global::System.Collections.Generic.List<string>();
			}
			return readOnlyList;
		}
	}
}
