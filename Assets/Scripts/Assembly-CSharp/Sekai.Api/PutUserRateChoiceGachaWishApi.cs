using System;
using Sekai.ApiData;

namespace Sekai.Api
{
	public sealed class PutUserRateChoiceGachaWishApi : global::Sekai.APICaller<global::Sekai.ApiData.UserRateChoiceGachaWishRequest, global::Sekai.ApiData.UserRateChoiceGachaWishResponse>
	{
		private readonly long userId;

		private readonly global::Sekai.ApiData.UserRateChoiceGachaWishRequest userRateChoiceGachaWishRequest;

		public PutUserRateChoiceGachaWishApi(long userId, global::Sekai.ApiData.UserRateChoiceGachaWishRequest userRateChoiceGachaWishRequest)
		{
			this.userRateChoiceGachaWishRequest = userRateChoiceGachaWishRequest;
			this.userId = userId;
		}

		public override string Execute(global::Sekai.APICore<global::Sekai.ApiData.UserRateChoiceGachaWishRequest, global::Sekai.ApiData.UserRateChoiceGachaWishResponse>.OnAPIEventHandler onCallBackResponse)
		{
			if (onCallBackResponse != null)
			{
				global::System.Delegate obj = global::System.Delegate.Combine(onFinishAPI, onCallBackResponse);
				if (obj is not null)
				{
					if (!(obj is global::Sekai.APICore<global::Sekai.ApiData.UserRateChoiceGachaWishRequest, global::Sekai.ApiData.UserRateChoiceGachaWishResponse>.OnAPIEventHandler onAPIEventHandler))
					{
						throw new global::System.InvalidCastException();
					}
					onFinishAPI = onAPIEventHandler;
					if (!(obj is global::Sekai.APICore<global::Sekai.ApiData.UserRateChoiceGachaWishRequest, global::Sekai.ApiData.UserRateChoiceGachaWishResponse>.OnAPIEventHandler))
					{
						throw new global::System.InvalidCastException();
					}
				}
				else
				{
					onFinishAPI = null;
				}
			}
			return Call($"user/{userId}/rate-choice-gacha-wish", global::Sekai.APICoreParam.Method.PUT, userRateChoiceGachaWishRequest, OnCallBack);
		}

		private void OnCallBack(global::Sekai.APICore<global::Sekai.ApiData.UserRateChoiceGachaWishRequest, global::Sekai.ApiData.UserRateChoiceGachaWishResponse> apiCore)
		{
			onFinishAPI?.Invoke(apiCore);
		}
	}
}
