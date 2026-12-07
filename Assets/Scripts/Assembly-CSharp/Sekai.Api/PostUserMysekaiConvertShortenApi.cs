using System;
using CP;
using Sekai.ApiData;

namespace Sekai.Api
{
	public sealed class PostUserMysekaiConvertShortenApi : global::Sekai.APICaller<global::Sekai.ApiData.UserMysekaiConvertShortenRequest, global::Sekai.SuiteUser>
	{
		private readonly long userId;

		private readonly int slotId;

		private readonly global::Sekai.ApiData.UserMysekaiConvertShortenRequest userMysekaiConvertShortenRequest;

		public PostUserMysekaiConvertShortenApi(long userId, int slotId, global::Sekai.ApiData.UserMysekaiConvertShortenRequest userMysekaiConvertShortenRequest)
		{
			this.userMysekaiConvertShortenRequest = userMysekaiConvertShortenRequest;
			this.userId = userId;
			this.slotId = slotId;
		}

		public override string Execute(global::Sekai.APICore<global::Sekai.ApiData.UserMysekaiConvertShortenRequest, global::Sekai.SuiteUser>.OnAPIEventHandler onCallBackResponse)
		{
			if (onCallBackResponse != null)
			{
				global::System.Delegate obj = global::System.Delegate.Combine(onFinishAPI, onCallBackResponse);
				if (obj is not null)
				{
					if (!(obj is global::Sekai.APICore<global::Sekai.ApiData.UserMysekaiConvertShortenRequest, global::Sekai.SuiteUser>.OnAPIEventHandler onAPIEventHandler))
					{
						throw new global::System.InvalidCastException();
					}
					onFinishAPI = onAPIEventHandler;
					if (!(obj is global::Sekai.APICore<global::Sekai.ApiData.UserMysekaiConvertShortenRequest, global::Sekai.SuiteUser>.OnAPIEventHandler))
					{
						throw new global::System.InvalidCastException();
					}
				}
				else
				{
					onFinishAPI = null;
				}
			}
			return Call($"user/{userId}/mysekai/convert/{slotId}/shorten", global::Sekai.APICoreParam.Method.POST, userMysekaiConvertShortenRequest, OnCallBack);
		}

		private void OnCallBack(global::Sekai.APICore<global::Sekai.ApiData.UserMysekaiConvertShortenRequest, global::Sekai.SuiteUser> apiCore)
		{
			if (apiCore.Result.State == global::Sekai.APIState.SuccessComplete)
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.UpdateAll(apiCore.Response);
			}
			onFinishAPI?.Invoke(apiCore);
		}
	}
}
