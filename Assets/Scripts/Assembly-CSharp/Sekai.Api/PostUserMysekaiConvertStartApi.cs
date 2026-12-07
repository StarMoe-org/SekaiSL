using System;
using CP;
using Sekai.ApiData;

namespace Sekai.Api
{
	public sealed class PostUserMysekaiConvertStartApi : global::Sekai.APICaller<global::Sekai.ApiData.UserMysekaiConvertStartRequest, global::Sekai.SuiteUser>
	{
		private readonly long userId;

		private readonly int slotId;

		private readonly global::Sekai.ApiData.UserMysekaiConvertStartRequest userMysekaiConvertStartRequest;

		public PostUserMysekaiConvertStartApi(long userId, int slotId, global::Sekai.ApiData.UserMysekaiConvertStartRequest userMysekaiConvertStartRequest)
		{
			this.userMysekaiConvertStartRequest = userMysekaiConvertStartRequest;
			this.userId = userId;
			this.slotId = slotId;
		}

		public override string Execute(global::Sekai.APICore<global::Sekai.ApiData.UserMysekaiConvertStartRequest, global::Sekai.SuiteUser>.OnAPIEventHandler onCallBackResponse)
		{
			if (onCallBackResponse != null)
			{
				global::System.Delegate obj = global::System.Delegate.Combine(onFinishAPI, onCallBackResponse);
				if (obj is not null)
				{
					if (!(obj is global::Sekai.APICore<global::Sekai.ApiData.UserMysekaiConvertStartRequest, global::Sekai.SuiteUser>.OnAPIEventHandler onAPIEventHandler))
					{
						throw new global::System.InvalidCastException();
					}
					onFinishAPI = onAPIEventHandler;
					if (!(obj is global::Sekai.APICore<global::Sekai.ApiData.UserMysekaiConvertStartRequest, global::Sekai.SuiteUser>.OnAPIEventHandler))
					{
						throw new global::System.InvalidCastException();
					}
				}
				else
				{
					onFinishAPI = null;
				}
			}
			return Call($"user/{userId}/mysekai/convert/{slotId}/start", global::Sekai.APICoreParam.Method.POST, userMysekaiConvertStartRequest, OnCallBack);
		}

		private void OnCallBack(global::Sekai.APICore<global::Sekai.ApiData.UserMysekaiConvertStartRequest, global::Sekai.SuiteUser> apiCore)
		{
			if (apiCore.Result.State == global::Sekai.APIState.SuccessComplete)
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.UpdateAll(apiCore.Response);
			}
			onFinishAPI?.Invoke(apiCore);
		}
	}
}
