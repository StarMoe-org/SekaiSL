using System;
using Sekai.ApiData;

namespace Sekai.Api
{
	public sealed class GetUserCustomMusicScorePublishedSearchAuthorApi : global::Sekai.APICaller<global::Sekai.EmptyRequest, global::Sekai.ApiData.UserCustomMusicScorePublishedListAuthorResponse>
	{
		private readonly long userId;

		private readonly long authorId;

		public GetUserCustomMusicScorePublishedSearchAuthorApi(long userId, long authorId)
		{
			this.userId = userId;
			this.authorId = authorId;
		}

		public override string Execute(global::Sekai.APICore<global::Sekai.EmptyRequest, global::Sekai.ApiData.UserCustomMusicScorePublishedListAuthorResponse>.OnAPIEventHandler onCallBackResponse)
		{
			if (onCallBackResponse != null)
			{
				global::System.Delegate obj = global::System.Delegate.Combine(onFinishAPI, onCallBackResponse);
				if (obj is not null)
				{
					if (!(obj is global::Sekai.APICore<global::Sekai.EmptyRequest, global::Sekai.ApiData.UserCustomMusicScorePublishedListAuthorResponse>.OnAPIEventHandler onAPIEventHandler))
					{
						throw new global::System.InvalidCastException();
					}
					onFinishAPI = onAPIEventHandler;
					if (!(obj is global::Sekai.APICore<global::Sekai.EmptyRequest, global::Sekai.ApiData.UserCustomMusicScorePublishedListAuthorResponse>.OnAPIEventHandler))
					{
						throw new global::System.InvalidCastException();
					}
				}
				else
				{
					onFinishAPI = null;
				}
			}
			return Call($"user/{userId}/custom-music-score/published/search/author/{authorId}", global::Sekai.APICoreParam.Method.GET, null, OnCallBack);
		}

		private void OnCallBack(global::Sekai.APICore<global::Sekai.EmptyRequest, global::Sekai.ApiData.UserCustomMusicScorePublishedListAuthorResponse> apiCore)
		{
			onFinishAPI?.Invoke(apiCore);
		}
	}
}
