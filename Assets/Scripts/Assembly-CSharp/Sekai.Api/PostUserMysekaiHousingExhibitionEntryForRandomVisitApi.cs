using System;
using Sekai.ApiData;

namespace Sekai.Api
{
	public sealed class PostUserMysekaiHousingExhibitionEntryForRandomVisitApi : global::Sekai.APICaller<global::Sekai.EmptyRequest, global::Sekai.ApiData.UserMysekaiHousingExhibitionEntryResponse>
	{
		private readonly long userId;

		public PostUserMysekaiHousingExhibitionEntryForRandomVisitApi(long userId)
		{
			this.userId = userId;
		}

		public override string Execute(global::Sekai.APICore<global::Sekai.EmptyRequest, global::Sekai.ApiData.UserMysekaiHousingExhibitionEntryResponse>.OnAPIEventHandler onCallBackResponse)
		{
			if (onCallBackResponse != null)
			{
				global::System.Delegate obj = global::System.Delegate.Combine(onFinishAPI, onCallBackResponse);
				if (obj is not null)
				{
					if (!(obj is global::Sekai.APICore<global::Sekai.EmptyRequest, global::Sekai.ApiData.UserMysekaiHousingExhibitionEntryResponse>.OnAPIEventHandler onAPIEventHandler))
					{
						throw new global::System.InvalidCastException();
					}
					onFinishAPI = onAPIEventHandler;
					if (!(obj is global::Sekai.APICore<global::Sekai.EmptyRequest, global::Sekai.ApiData.UserMysekaiHousingExhibitionEntryResponse>.OnAPIEventHandler))
					{
						throw new global::System.InvalidCastException();
					}
				}
				else
				{
					onFinishAPI = null;
				}
			}
			return Call($"user/{userId}/mysekai/housing-exhibition/entry-for-random-visit", global::Sekai.APICoreParam.Method.POST, null, OnCallBack);
		}

		private void OnCallBack(global::Sekai.APICore<global::Sekai.EmptyRequest, global::Sekai.ApiData.UserMysekaiHousingExhibitionEntryResponse> apiCore)
		{
			onFinishAPI?.Invoke(apiCore);
		}
	}
}
