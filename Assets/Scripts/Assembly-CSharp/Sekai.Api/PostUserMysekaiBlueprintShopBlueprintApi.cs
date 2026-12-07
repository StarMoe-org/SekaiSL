using System;
using Sekai.ApiData;

namespace Sekai.Api
{
	public sealed class PostUserMysekaiBlueprintShopBlueprintApi : global::Sekai.APICaller<global::Sekai.EmptyRequest, global::Sekai.ApiData.UserMysekaiBlueprintShopPurchaseResponse>
	{
		private readonly long userId;

		private readonly int mysekaiBlueprintId;

		public PostUserMysekaiBlueprintShopBlueprintApi(long userId, int mysekaiBlueprintId)
		{
			this.userId = userId;
			this.mysekaiBlueprintId = mysekaiBlueprintId;
		}

		public override string Execute(global::Sekai.APICore<global::Sekai.EmptyRequest, global::Sekai.ApiData.UserMysekaiBlueprintShopPurchaseResponse>.OnAPIEventHandler onCallBackResponse)
		{
			if (onCallBackResponse != null)
			{
				global::System.Delegate obj = global::System.Delegate.Combine(onFinishAPI, onCallBackResponse);
				if (obj is not null)
				{
					if (!(obj is global::Sekai.APICore<global::Sekai.EmptyRequest, global::Sekai.ApiData.UserMysekaiBlueprintShopPurchaseResponse>.OnAPIEventHandler onAPIEventHandler))
					{
						throw new global::System.InvalidCastException();
					}
					onFinishAPI = onAPIEventHandler;
					if (!(obj is global::Sekai.APICore<global::Sekai.EmptyRequest, global::Sekai.ApiData.UserMysekaiBlueprintShopPurchaseResponse>.OnAPIEventHandler))
					{
						throw new global::System.InvalidCastException();
					}
				}
				else
				{
					onFinishAPI = null;
				}
			}
			return Call($"user/{userId}/mysekai/blueprint-shop/blueprint/{mysekaiBlueprintId}", global::Sekai.APICoreParam.Method.POST, null, OnCallBack);
		}

		private void OnCallBack(global::Sekai.APICore<global::Sekai.EmptyRequest, global::Sekai.ApiData.UserMysekaiBlueprintShopPurchaseResponse> apiCore)
		{
			onFinishAPI?.Invoke(apiCore);
		}
	}
}
