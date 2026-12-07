using System;
using Sekai.ApiData;

namespace Sekai.Api
{
	public sealed class PostUserMysekaiBulkHarvestApi : global::Sekai.APICaller<global::Sekai.ApiData.UserMysekaiSiteBulkHarvestRequest, global::Sekai.ApiData.UserMysekaiSiteBulkHarvestResponse>
	{
		private readonly long userId;

		private readonly global::Sekai.ApiData.UserMysekaiSiteBulkHarvestRequest userMysekaiSiteBulkHarvestRequest;

		public PostUserMysekaiBulkHarvestApi(long userId, global::Sekai.ApiData.UserMysekaiSiteBulkHarvestRequest userMysekaiSiteBulkHarvestRequest)
		{
			this.userMysekaiSiteBulkHarvestRequest = userMysekaiSiteBulkHarvestRequest;
			this.userId = userId;
		}

		public override string Execute(global::Sekai.APICore<global::Sekai.ApiData.UserMysekaiSiteBulkHarvestRequest, global::Sekai.ApiData.UserMysekaiSiteBulkHarvestResponse>.OnAPIEventHandler onCallBackResponse)
		{
			if (onCallBackResponse != null)
			{
				global::System.Delegate obj = global::System.Delegate.Combine(onFinishAPI, onCallBackResponse);
				if (obj is not null)
				{
					if (!(obj is global::Sekai.APICore<global::Sekai.ApiData.UserMysekaiSiteBulkHarvestRequest, global::Sekai.ApiData.UserMysekaiSiteBulkHarvestResponse>.OnAPIEventHandler onAPIEventHandler))
					{
						throw new global::System.InvalidCastException();
					}
					onFinishAPI = onAPIEventHandler;
					if (!(obj is global::Sekai.APICore<global::Sekai.ApiData.UserMysekaiSiteBulkHarvestRequest, global::Sekai.ApiData.UserMysekaiSiteBulkHarvestResponse>.OnAPIEventHandler))
					{
						throw new global::System.InvalidCastException();
					}
				}
				else
				{
					onFinishAPI = null;
				}
			}
			return Call($"user/{userId}/mysekai/bulk-harvest", global::Sekai.APICoreParam.Method.POST, userMysekaiSiteBulkHarvestRequest, OnCallBack);
		}

		private void OnCallBack(global::Sekai.APICore<global::Sekai.ApiData.UserMysekaiSiteBulkHarvestRequest, global::Sekai.ApiData.UserMysekaiSiteBulkHarvestResponse> apiCore)
		{
			onFinishAPI?.Invoke(apiCore);
		}
	}
}
