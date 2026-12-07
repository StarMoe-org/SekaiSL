using System;
using Sekai.ApiData;

namespace Sekai.Api
{
	public sealed class PostUserCustomMusicScorePublishedApi : global::Sekai.APICaller<global::Sekai.ApiData.UserCustomMusicScorePublishRequest, global::Sekai.ApiData.UserCustomMusicScorePublishedResponse>
	{
		private readonly long userId;

		private readonly global::Sekai.ApiData.UserCustomMusicScorePublishRequest userCustomMusicScorePublishRequest;

		public PostUserCustomMusicScorePublishedApi(long userId, global::Sekai.ApiData.UserCustomMusicScorePublishRequest userCustomMusicScorePublishRequest)
		{
			this.userCustomMusicScorePublishRequest = userCustomMusicScorePublishRequest;
			this.userId = userId;
		}

		public override string Execute(global::Sekai.APICore<global::Sekai.ApiData.UserCustomMusicScorePublishRequest, global::Sekai.ApiData.UserCustomMusicScorePublishedResponse>.OnAPIEventHandler onCallBackResponse)
		{
			if (onCallBackResponse != null)
			{
				global::System.Delegate obj = global::System.Delegate.Combine(onFinishAPI, onCallBackResponse);
				if (obj is not null)
				{
					if (!(obj is global::Sekai.APICore<global::Sekai.ApiData.UserCustomMusicScorePublishRequest, global::Sekai.ApiData.UserCustomMusicScorePublishedResponse>.OnAPIEventHandler onAPIEventHandler))
					{
						throw new global::System.InvalidCastException();
					}
					onFinishAPI = onAPIEventHandler;
					if (!(obj is global::Sekai.APICore<global::Sekai.ApiData.UserCustomMusicScorePublishRequest, global::Sekai.ApiData.UserCustomMusicScorePublishedResponse>.OnAPIEventHandler))
					{
						throw new global::System.InvalidCastException();
					}
				}
				else
				{
					onFinishAPI = null;
				}
			}
			return Call($"user/{userId}/custom-music-score/published", global::Sekai.APICoreParam.Method.POST, userCustomMusicScorePublishRequest, OnCallBack);
		}

		private void OnCallBack(global::Sekai.APICore<global::Sekai.ApiData.UserCustomMusicScorePublishRequest, global::Sekai.ApiData.UserCustomMusicScorePublishedResponse> apiCore)
		{
			onFinishAPI?.Invoke(apiCore);
		}
	}
}
