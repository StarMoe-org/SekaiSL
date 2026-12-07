using System;
using Sekai.ApiData;

namespace Sekai.Api
{
	public sealed class PostUserMysekaiHarvestApi : global::Sekai.APICaller<global::Sekai.ApiData.UserMysekaiHarvestRequest, global::Sekai.ApiData.UserMysekaiHarvestHarvestResponse>
	{
		private readonly long userId;

		private readonly global::Sekai.ApiData.UserMysekaiHarvestRequest userMysekaiHarvestRequest;

		public PostUserMysekaiHarvestApi(long userId, global::Sekai.ApiData.UserMysekaiHarvestRequest userMysekaiHarvestRequest)
		{
			this.userMysekaiHarvestRequest = userMysekaiHarvestRequest;
			this.userId = userId;
		}

		public override string Execute(global::Sekai.APICore<global::Sekai.ApiData.UserMysekaiHarvestRequest, global::Sekai.ApiData.UserMysekaiHarvestHarvestResponse>.OnAPIEventHandler onCallBackResponse)
		{
			if (onCallBackResponse != null)
			{
				global::System.Delegate obj = global::System.Delegate.Combine(onFinishAPI, onCallBackResponse);
				if (obj is not null)
				{
					if (!(obj is global::Sekai.APICore<global::Sekai.ApiData.UserMysekaiHarvestRequest, global::Sekai.ApiData.UserMysekaiHarvestHarvestResponse>.OnAPIEventHandler onAPIEventHandler))
					{
						throw new global::System.InvalidCastException();
					}
					onFinishAPI = onAPIEventHandler;
					if (!(obj is global::Sekai.APICore<global::Sekai.ApiData.UserMysekaiHarvestRequest, global::Sekai.ApiData.UserMysekaiHarvestHarvestResponse>.OnAPIEventHandler))
					{
						throw new global::System.InvalidCastException();
					}
				}
				else
				{
					onFinishAPI = null;
				}
			}
			return Call($"user/{userId}/mysekai/harvest", global::Sekai.APICoreParam.Method.POST, userMysekaiHarvestRequest, OnCallBack);
		}

		private void OnCallBack(global::Sekai.APICore<global::Sekai.ApiData.UserMysekaiHarvestRequest, global::Sekai.ApiData.UserMysekaiHarvestHarvestResponse> apiCore)
		{
			onFinishAPI?.Invoke(apiCore);
		}
	}
}
