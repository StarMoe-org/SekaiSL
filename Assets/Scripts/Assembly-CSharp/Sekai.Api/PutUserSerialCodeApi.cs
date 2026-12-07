using System;
using Sekai.ApiData;

namespace Sekai.Api
{
	public sealed class PutUserSerialCodeApi : global::Sekai.APICaller<global::Sekai.ApiData.UserSerialCodeProcessRequest, global::Sekai.ApiData.UserSerialCodeProcessResponse>
	{
		private readonly long userId;

		private readonly global::Sekai.ApiData.UserSerialCodeProcessRequest userSerialCodeProcessRequest;

		public PutUserSerialCodeApi(long userId, global::Sekai.ApiData.UserSerialCodeProcessRequest userSerialCodeProcessRequest)
		{
			this.userSerialCodeProcessRequest = userSerialCodeProcessRequest;
			this.userId = userId;
		}

		public override string Execute(global::Sekai.APICore<global::Sekai.ApiData.UserSerialCodeProcessRequest, global::Sekai.ApiData.UserSerialCodeProcessResponse>.OnAPIEventHandler onCallBackResponse)
		{
			if (onCallBackResponse != null)
			{
				global::System.Delegate obj = global::System.Delegate.Combine(onFinishAPI, onCallBackResponse);
				if (obj is not null)
				{
					if (!(obj is global::Sekai.APICore<global::Sekai.ApiData.UserSerialCodeProcessRequest, global::Sekai.ApiData.UserSerialCodeProcessResponse>.OnAPIEventHandler onAPIEventHandler))
					{
						throw new global::System.InvalidCastException();
					}
					onFinishAPI = onAPIEventHandler;
					if (!(obj is global::Sekai.APICore<global::Sekai.ApiData.UserSerialCodeProcessRequest, global::Sekai.ApiData.UserSerialCodeProcessResponse>.OnAPIEventHandler))
					{
						throw new global::System.InvalidCastException();
					}
				}
				else
				{
					onFinishAPI = null;
				}
			}
			return Call($"user/{userId}/serial-code", global::Sekai.APICoreParam.Method.PUT, userSerialCodeProcessRequest, OnCallBack);
		}

		private void OnCallBack(global::Sekai.APICore<global::Sekai.ApiData.UserSerialCodeProcessRequest, global::Sekai.ApiData.UserSerialCodeProcessResponse> apiCore)
		{
			onFinishAPI?.Invoke(apiCore);
		}
	}
}
