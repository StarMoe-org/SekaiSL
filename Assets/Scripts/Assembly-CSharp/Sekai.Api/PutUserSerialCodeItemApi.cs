using System;
using Sekai.ApiData;

namespace Sekai.Api
{
	public sealed class PutUserSerialCodeItemApi : global::Sekai.APICaller<global::Sekai.ApiData.UserSerialCodeItemProcessRequest, global::Sekai.ApiData.UserSerialCodeItemProcessResponse>
	{
		private readonly long userId;

		private readonly global::Sekai.ApiData.UserSerialCodeItemProcessRequest userSerialCodeItemProcessRequest;

		public PutUserSerialCodeItemApi(long userId, global::Sekai.ApiData.UserSerialCodeItemProcessRequest userSerialCodeItemProcessRequest)
		{
			this.userSerialCodeItemProcessRequest = userSerialCodeItemProcessRequest;
			this.userId = userId;
		}

		public override string Execute(global::Sekai.APICore<global::Sekai.ApiData.UserSerialCodeItemProcessRequest, global::Sekai.ApiData.UserSerialCodeItemProcessResponse>.OnAPIEventHandler onCallBackResponse)
		{
			if (onCallBackResponse != null)
			{
				global::System.Delegate obj = global::System.Delegate.Combine(onFinishAPI, onCallBackResponse);
				if (obj is not null)
				{
					if (!(obj is global::Sekai.APICore<global::Sekai.ApiData.UserSerialCodeItemProcessRequest, global::Sekai.ApiData.UserSerialCodeItemProcessResponse>.OnAPIEventHandler onAPIEventHandler))
					{
						throw new global::System.InvalidCastException();
					}
					onFinishAPI = onAPIEventHandler;
					if (!(obj is global::Sekai.APICore<global::Sekai.ApiData.UserSerialCodeItemProcessRequest, global::Sekai.ApiData.UserSerialCodeItemProcessResponse>.OnAPIEventHandler))
					{
						throw new global::System.InvalidCastException();
					}
				}
				else
				{
					onFinishAPI = null;
				}
			}
			return Call($"user/{userId}/serial-code/item", global::Sekai.APICoreParam.Method.PUT, userSerialCodeItemProcessRequest, OnCallBack);
		}

		private void OnCallBack(global::Sekai.APICore<global::Sekai.ApiData.UserSerialCodeItemProcessRequest, global::Sekai.ApiData.UserSerialCodeItemProcessResponse> apiCore)
		{
			onFinishAPI?.Invoke(apiCore);
		}
	}
}
