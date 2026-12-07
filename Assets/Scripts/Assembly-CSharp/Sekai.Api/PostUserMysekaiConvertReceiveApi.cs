using System;
using Sekai.ApiData;

namespace Sekai.Api
{
	public sealed class PostUserMysekaiConvertReceiveApi : global::Sekai.APICaller<global::Sekai.ApiData.UserMysekaiConvertReceiveRequest, global::Sekai.ApiData.UserMysekaiConvertReceiveResponse>
	{
		private readonly long userId;

		private readonly int slotId;

		private readonly global::Sekai.ApiData.UserMysekaiConvertReceiveRequest userMysekaiConvertReceiveRequest;

		public PostUserMysekaiConvertReceiveApi(long userId, int slotId, global::Sekai.ApiData.UserMysekaiConvertReceiveRequest userMysekaiConvertReceiveRequest)
		{
			this.userMysekaiConvertReceiveRequest = userMysekaiConvertReceiveRequest;
			this.userId = userId;
			this.slotId = slotId;
		}

		public override string Execute(global::Sekai.APICore<global::Sekai.ApiData.UserMysekaiConvertReceiveRequest, global::Sekai.ApiData.UserMysekaiConvertReceiveResponse>.OnAPIEventHandler onCallBackResponse)
		{
			if (onCallBackResponse != null)
			{
				global::System.Delegate obj = global::System.Delegate.Combine(onFinishAPI, onCallBackResponse);
				if (obj is not null)
				{
					if (!(obj is global::Sekai.APICore<global::Sekai.ApiData.UserMysekaiConvertReceiveRequest, global::Sekai.ApiData.UserMysekaiConvertReceiveResponse>.OnAPIEventHandler onAPIEventHandler))
					{
						throw new global::System.InvalidCastException();
					}
					onFinishAPI = onAPIEventHandler;
					if (!(obj is global::Sekai.APICore<global::Sekai.ApiData.UserMysekaiConvertReceiveRequest, global::Sekai.ApiData.UserMysekaiConvertReceiveResponse>.OnAPIEventHandler))
					{
						throw new global::System.InvalidCastException();
					}
				}
				else
				{
					onFinishAPI = null;
				}
			}
			return Call($"user/{userId}/mysekai/convert/{slotId}/receive", global::Sekai.APICoreParam.Method.POST, userMysekaiConvertReceiveRequest, OnCallBack);
		}

		private void OnCallBack(global::Sekai.APICore<global::Sekai.ApiData.UserMysekaiConvertReceiveRequest, global::Sekai.ApiData.UserMysekaiConvertReceiveResponse> apiCore)
		{
			onFinishAPI?.Invoke(apiCore);
		}
	}
}
