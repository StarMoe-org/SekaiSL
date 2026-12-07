using System;
using CP;
using Sekai.ApiData;

namespace Sekai.Api
{
	public sealed class PostUserMysekaiGateLevelUpApi : global::Sekai.APICaller<global::Sekai.ApiData.UserMysekaiGateLevelUpRequest, global::Sekai.SuiteUser>
	{
		private readonly long userId;

		private readonly int mysekaiGateId;

		private readonly global::Sekai.ApiData.UserMysekaiGateLevelUpRequest userMysekaiGateLevelUpRequest;

		public PostUserMysekaiGateLevelUpApi(long userId, int mysekaiGateId, global::Sekai.ApiData.UserMysekaiGateLevelUpRequest userMysekaiGateLevelUpRequest)
		{
			this.userMysekaiGateLevelUpRequest = userMysekaiGateLevelUpRequest;
			this.userId = userId;
			this.mysekaiGateId = mysekaiGateId;
		}

		public override string Execute(global::Sekai.APICore<global::Sekai.ApiData.UserMysekaiGateLevelUpRequest, global::Sekai.SuiteUser>.OnAPIEventHandler onCallBackResponse)
		{
			if (onCallBackResponse != null)
			{
				global::System.Delegate obj = global::System.Delegate.Combine(onFinishAPI, onCallBackResponse);
				if (obj is not null)
				{
					if (!(obj is global::Sekai.APICore<global::Sekai.ApiData.UserMysekaiGateLevelUpRequest, global::Sekai.SuiteUser>.OnAPIEventHandler onAPIEventHandler))
					{
						throw new global::System.InvalidCastException();
					}
					onFinishAPI = onAPIEventHandler;
					if (!(obj is global::Sekai.APICore<global::Sekai.ApiData.UserMysekaiGateLevelUpRequest, global::Sekai.SuiteUser>.OnAPIEventHandler))
					{
						throw new global::System.InvalidCastException();
					}
				}
				else
				{
					onFinishAPI = null;
				}
			}
			return Call($"user/{userId}/mysekai/gate/level-up/{mysekaiGateId}", global::Sekai.APICoreParam.Method.POST, userMysekaiGateLevelUpRequest, OnCallBack);
		}

		private void OnCallBack(global::Sekai.APICore<global::Sekai.ApiData.UserMysekaiGateLevelUpRequest, global::Sekai.SuiteUser> apiCore)
		{
			if (apiCore.Result.State == global::Sekai.APIState.SuccessComplete)
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.UpdateAll(apiCore.Response);
			}
			onFinishAPI?.Invoke(apiCore);
		}
	}
}
