using System;
using Sekai.ApiData;

namespace Sekai.Api
{
	public sealed class PostUserMysekaiTutorialLayoutApi : global::Sekai.APICaller<global::Sekai.ApiData.UserMysekaiHousingEditLayoutRequest, global::Sekai.ApiData.UserMysekaiHousingEditLayoutResponse>
	{
		private readonly long userId;

		private readonly global::Sekai.ApiData.UserMysekaiHousingEditLayoutRequest userMysekaiHousingEditLayoutRequest;

		public PostUserMysekaiTutorialLayoutApi(long userId, global::Sekai.ApiData.UserMysekaiHousingEditLayoutRequest userMysekaiHousingEditLayoutRequest)
		{
			this.userMysekaiHousingEditLayoutRequest = userMysekaiHousingEditLayoutRequest;
			this.userId = userId;
		}

		public override string Execute(global::Sekai.APICore<global::Sekai.ApiData.UserMysekaiHousingEditLayoutRequest, global::Sekai.ApiData.UserMysekaiHousingEditLayoutResponse>.OnAPIEventHandler onCallBackResponse)
		{
			if (onCallBackResponse != null)
			{
				global::System.Delegate obj = global::System.Delegate.Combine(onFinishAPI, onCallBackResponse);
				if (obj is not null)
				{
					if (!(obj is global::Sekai.APICore<global::Sekai.ApiData.UserMysekaiHousingEditLayoutRequest, global::Sekai.ApiData.UserMysekaiHousingEditLayoutResponse>.OnAPIEventHandler onAPIEventHandler))
					{
						throw new global::System.InvalidCastException();
					}
					onFinishAPI = onAPIEventHandler;
					if (!(obj is global::Sekai.APICore<global::Sekai.ApiData.UserMysekaiHousingEditLayoutRequest, global::Sekai.ApiData.UserMysekaiHousingEditLayoutResponse>.OnAPIEventHandler))
					{
						throw new global::System.InvalidCastException();
					}
				}
				else
				{
					onFinishAPI = null;
				}
			}
			return Call($"user/{userId}/mysekai/tutorial/layout", global::Sekai.APICoreParam.Method.POST, userMysekaiHousingEditLayoutRequest, OnCallBack);
		}

		private void OnCallBack(global::Sekai.APICore<global::Sekai.ApiData.UserMysekaiHousingEditLayoutRequest, global::Sekai.ApiData.UserMysekaiHousingEditLayoutResponse> apiCore)
		{
			onFinishAPI?.Invoke(apiCore);
		}
	}
}
