using System;
using Sekai.ApiData;

namespace Sekai.Api
{
	public sealed class PostUserMysekaiShopExchangeApi : global::Sekai.APICaller<global::Sekai.ApiData.UserMysekaiShopExchangeRequest, global::Sekai.ApiData.UserMysekaiShopExchangeResponse>
	{
		private readonly long userId;

		private readonly global::Sekai.ApiData.UserMysekaiShopExchangeRequest userMysekaiShopExchangeRequest;

		public PostUserMysekaiShopExchangeApi(long userId, global::Sekai.ApiData.UserMysekaiShopExchangeRequest userMysekaiShopExchangeRequest)
		{
			this.userMysekaiShopExchangeRequest = userMysekaiShopExchangeRequest;
			this.userId = userId;
		}

		public override string Execute(global::Sekai.APICore<global::Sekai.ApiData.UserMysekaiShopExchangeRequest, global::Sekai.ApiData.UserMysekaiShopExchangeResponse>.OnAPIEventHandler onCallBackResponse)
		{
			if (onCallBackResponse != null)
			{
				global::System.Delegate obj = global::System.Delegate.Combine(onFinishAPI, onCallBackResponse);
				if (obj is not null)
				{
					if (!(obj is global::Sekai.APICore<global::Sekai.ApiData.UserMysekaiShopExchangeRequest, global::Sekai.ApiData.UserMysekaiShopExchangeResponse>.OnAPIEventHandler onAPIEventHandler))
					{
						throw new global::System.InvalidCastException();
					}
					onFinishAPI = onAPIEventHandler;
					if (!(obj is global::Sekai.APICore<global::Sekai.ApiData.UserMysekaiShopExchangeRequest, global::Sekai.ApiData.UserMysekaiShopExchangeResponse>.OnAPIEventHandler))
					{
						throw new global::System.InvalidCastException();
					}
				}
				else
				{
					onFinishAPI = null;
				}
			}
			return Call($"user/{userId}/mysekai/shop/exchange", global::Sekai.APICoreParam.Method.POST, userMysekaiShopExchangeRequest, OnCallBack);
		}

		private void OnCallBack(global::Sekai.APICore<global::Sekai.ApiData.UserMysekaiShopExchangeRequest, global::Sekai.ApiData.UserMysekaiShopExchangeResponse> apiCore)
		{
			onFinishAPI?.Invoke(apiCore);
		}
	}
}
