using System;
using System.Collections.Generic;
using System.Linq;
using CP;
using JetBrains.Annotations;
using Sekai.ApiData;
using Sekai.Extensions;

namespace Sekai.Api
{
	public sealed class GetUserCustomMusicScorePublishedRecommendApi : global::Sekai.APICaller<global::Sekai.EmptyRequest, global::Sekai.ApiData.CustomMusicScorePublishedSearchListResponse>
	{
		[global::JetBrains.Annotations.NotNullAttribute]
		private readonly global::System.Collections.Generic.IEnumerable<int> _recentPlayedMusicIds;

		[global::JetBrains.Annotations.NotNullAttribute]
		private readonly global::System.Collections.Generic.IEnumerable<int> _totalPlayedMusicIds;

		[global::JetBrains.Annotations.NotNullAttribute]
		private readonly global::System.Collections.Generic.IEnumerable<int> _randomMusicIdsExcludingPlayHistory;

		private readonly global::Sekai.MusicDifficulty _musicDifficulty;

		public GetUserCustomMusicScorePublishedRecommendApi([global::JetBrains.Annotations.NotNullAttribute] global::System.Collections.Generic.IEnumerable<int> recentPlayedMusicIds, [global::JetBrains.Annotations.NotNullAttribute] global::System.Collections.Generic.IEnumerable<int> totalPlayedMusicIds, [global::JetBrains.Annotations.NotNullAttribute] global::System.Collections.Generic.IEnumerable<int> randomMusicIdsExcludingPlayHistory, global::Sekai.MusicDifficulty musicDifficulty)
		{
			_recentPlayedMusicIds = recentPlayedMusicIds;
			_totalPlayedMusicIds = totalPlayedMusicIds;
			_randomMusicIdsExcludingPlayHistory = randomMusicIdsExcludingPlayHistory;
			_musicDifficulty = musicDifficulty;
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
			string text = $"user/{(global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.Information.UserId)}/custom-music-score/published/tab/recommend";
			global::System.Collections.Generic.List<string> list = new global::System.Collections.Generic.List<string>();
			if (_recentPlayedMusicIds.Any())
			{
				list.Add("recentPlayedMusicIds=" + string.Join(",", _recentPlayedMusicIds));
			}
			if (_totalPlayedMusicIds.Any())
			{
				list.Add("totalPlayedMusicIds=" + string.Join(",", _totalPlayedMusicIds));
			}
			if (_randomMusicIdsExcludingPlayHistory.Any())
			{
				list.Add("randomMusicIds=" + string.Join(",", _randomMusicIdsExcludingPlayHistory));
			}
			if (_musicDifficulty.IsValid())
			{
				list.Add("musicDifficultyType=" + _musicDifficulty.ToDifficultyString(isUpper: false));
			}
			if (list.Count >= 1)
			{
				text = text + "?" + string.Join("&", list);
			}
			return Call(text, global::Sekai.APICoreParam.Method.GET, null, OnCallBack);
		}

		private void OnCallBack(global::Sekai.APICore<global::Sekai.EmptyRequest, global::Sekai.ApiData.CustomMusicScorePublishedSearchListResponse> apiCore)
		{
			onFinishAPI?.Invoke(apiCore);
		}
	}
}
