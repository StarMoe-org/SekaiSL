using System;

namespace Sekai.Api
{
	public sealed class PatchUserCustomMusicScorePublishedBanMessageApi : global::Sekai.APICaller<global::Sekai.EmptyRequest, global::Sekai.EmptyResponse>
	{
		private readonly long userId;

		private readonly string userCustomMusicScoreId;

		public PatchUserCustomMusicScorePublishedBanMessageApi(long userId, string userCustomMusicScoreId)
		{
			this.userCustomMusicScoreId = userCustomMusicScoreId;
			this.userId = userId;
		}

		public override string Execute(global::Sekai.APICore<global::Sekai.EmptyRequest, global::Sekai.EmptyResponse>.OnAPIEventHandler onCallBackResponse)
		{
			if (onCallBackResponse != null)
			{
				global::System.Delegate obj = global::System.Delegate.Combine(onFinishAPI, onCallBackResponse);
				if (obj is not null)
				{
					if (!(obj is global::Sekai.APICore<global::Sekai.EmptyRequest, global::Sekai.EmptyResponse>.OnAPIEventHandler onAPIEventHandler))
					{
						throw new global::System.InvalidCastException();
					}
					onFinishAPI = onAPIEventHandler;
					if (!(obj is global::Sekai.APICore<global::Sekai.EmptyRequest, global::Sekai.EmptyResponse>.OnAPIEventHandler))
					{
						throw new global::System.InvalidCastException();
					}
				}
				else
				{
					onFinishAPI = null;
				}
			}
			return Call($"user/{userId}/custom-music-score/published/{userCustomMusicScoreId}/ban-message", global::Sekai.APICoreParam.Method.PATCH, null, OnCallBack);
		}

		private void OnCallBack(global::Sekai.APICore<global::Sekai.EmptyRequest, global::Sekai.EmptyResponse> apiCore)
		{
			onFinishAPI?.Invoke(apiCore);
		}
	}
}
