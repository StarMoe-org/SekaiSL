using System;
using Sekai.ApiData;

namespace Sekai.Api
{
	public sealed class PostUserMysekaiTutorialHarvestApi : global::Sekai.APICaller<global::Sekai.ApiData.UserMysekaiHarvestRequest, global::Sekai.ApiData.UserMysekaiTutorialHarvestResponse>
	{
		private readonly long userId;

		private readonly global::Sekai.ApiData.UserMysekaiHarvestRequest userMysekaiHarvestRequest;

		public PostUserMysekaiTutorialHarvestApi(long userId, global::Sekai.ApiData.UserMysekaiHarvestRequest userMysekaiHarvestRequest)
		{
			this.userMysekaiHarvestRequest = userMysekaiHarvestRequest;
			this.userId = userId;
		}

		public override string Execute(global::Sekai.APICore<global::Sekai.ApiData.UserMysekaiHarvestRequest, global::Sekai.ApiData.UserMysekaiTutorialHarvestResponse>.OnAPIEventHandler onCallBackResponse)
		{
			if (onCallBackResponse != null)
			{
				global::System.Delegate obj = global::System.Delegate.Combine(onFinishAPI, onCallBackResponse);
				if (obj is not null)
				{
					if (!(obj is global::Sekai.APICore<global::Sekai.ApiData.UserMysekaiHarvestRequest, global::Sekai.ApiData.UserMysekaiTutorialHarvestResponse>.OnAPIEventHandler onAPIEventHandler))
					{
						throw new global::System.InvalidCastException();
					}
					onFinishAPI = onAPIEventHandler;
					if (!(obj is global::Sekai.APICore<global::Sekai.ApiData.UserMysekaiHarvestRequest, global::Sekai.ApiData.UserMysekaiTutorialHarvestResponse>.OnAPIEventHandler))
					{
						throw new global::System.InvalidCastException();
					}
				}
				else
				{
					onFinishAPI = null;
				}
			}
			return Call($"user/{userId}/mysekai/tutorial/harvest", global::Sekai.APICoreParam.Method.POST, userMysekaiHarvestRequest, OnCallBack);
		}

		private void OnCallBack(global::Sekai.APICore<global::Sekai.ApiData.UserMysekaiHarvestRequest, global::Sekai.ApiData.UserMysekaiTutorialHarvestResponse> apiCore)
		{
			onFinishAPI?.Invoke(apiCore);
		}
	}
}
