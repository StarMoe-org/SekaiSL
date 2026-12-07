using System;
using Sekai.ApiData;

namespace Sekai.Api
{
	public sealed class GetUserCustomMusicScoreDraftApi : global::Sekai.APICaller<global::Sekai.EmptyRequest, global::Sekai.ApiData.UserCustomMusicScoreDraftListResponse>
	{
		private readonly long userId;

		public GetUserCustomMusicScoreDraftApi(long userId)
		{
			this.userId = userId;
		}

		public override string Execute(global::Sekai.APICore<global::Sekai.EmptyRequest, global::Sekai.ApiData.UserCustomMusicScoreDraftListResponse>.OnAPIEventHandler onCallBackResponse)
		{
			if (onCallBackResponse != null)
			{
				global::System.Delegate obj = global::System.Delegate.Combine(onFinishAPI, onCallBackResponse);
				if (obj is not null)
				{
					if (!(obj is global::Sekai.APICore<global::Sekai.EmptyRequest, global::Sekai.ApiData.UserCustomMusicScoreDraftListResponse>.OnAPIEventHandler onAPIEventHandler))
					{
						throw new global::System.InvalidCastException();
					}
					onFinishAPI = onAPIEventHandler;
					if (!(obj is global::Sekai.APICore<global::Sekai.EmptyRequest, global::Sekai.ApiData.UserCustomMusicScoreDraftListResponse>.OnAPIEventHandler))
					{
						throw new global::System.InvalidCastException();
					}
				}
				else
				{
					onFinishAPI = null;
				}
			}
			return Call($"user/{userId}/custom-music-score/draft", global::Sekai.APICoreParam.Method.GET, null, OnCallBack);
		}

		private void OnCallBack(global::Sekai.APICore<global::Sekai.EmptyRequest, global::Sekai.ApiData.UserCustomMusicScoreDraftListResponse> apiCore)
		{
			onFinishAPI?.Invoke(apiCore);
		}
	}
}
