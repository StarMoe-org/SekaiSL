using System;
using CP;
using Sekai.ApiData;
using Sekai.Extensions;

namespace Sekai.Api
{
	public sealed class GetUserCustomMusicScorePublishedRankingDailyApi : global::Sekai.APICaller<global::Sekai.EmptyRequest, global::Sekai.ApiData.CustomMusicScorePublishedSearchListResponse>
	{
		private readonly global::Sekai.MusicDifficulty _difficulty;

		public GetUserCustomMusicScorePublishedRankingDailyApi(global::Sekai.MusicDifficulty difficulty)
		{
			_difficulty = difficulty;
		}

		public override string Execute(global::Sekai.APICore<global::Sekai.EmptyRequest, global::Sekai.ApiData.CustomMusicScorePublishedSearchListResponse>.OnAPIEventHandler onCallBackResponse)
		{
			if (onCallBackResponse != null)
			{
				global::System.Delegate obj = global::System.Delegate.Combine(onFinishAPI, onCallBackResponse);
				if (obj is not null)
				{
					if (!(obj is global::Sekai.APICore<global::Sekai.EmptyRequest, global::Sekai.ApiData.CustomMusicScorePublishedSearchListResponse>.OnAPIEventHandler onAPIEventHandler))
					{
						throw new global::System.InvalidCastException();
					}
					onFinishAPI = onAPIEventHandler;
					if (!(obj is global::Sekai.APICore<global::Sekai.EmptyRequest, global::Sekai.ApiData.CustomMusicScorePublishedSearchListResponse>.OnAPIEventHandler))
					{
						throw new global::System.InvalidCastException();
					}
				}
				else
				{
					onFinishAPI = null;
				}
			}
			string text = $"user/{(global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.Information.UserId)}/custom-music-score/published/tab/ranking/review-count-daily";
			if (_difficulty.IsValid())
			{
				text = text + "?musicDifficultyType=" + _difficulty.ToDifficultyString(isUpper: false);
			}
			return Call(text, global::Sekai.APICoreParam.Method.GET, null, OnCallBack);
		}

		private void OnCallBack(global::Sekai.APICore<global::Sekai.EmptyRequest, global::Sekai.ApiData.CustomMusicScorePublishedSearchListResponse> apiCore)
		{
			onFinishAPI?.Invoke(apiCore);
		}
	}
}
