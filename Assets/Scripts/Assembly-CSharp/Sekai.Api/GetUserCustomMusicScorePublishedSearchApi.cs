using System;
using System.Collections.Generic;
using CP;
using Sekai.ApiData;
using Sekai.Extensions;

namespace Sekai.Api
{
	public sealed class GetUserCustomMusicScorePublishedSearchApi : global::Sekai.APICaller<global::Sekai.EmptyRequest, global::Sekai.ApiData.CustomMusicScorePublishedSearchListResponse>
	{
		private readonly MusicScoreSearchConditionRequest _condition;

		public GetUserCustomMusicScorePublishedSearchApi(MusicScoreSearchConditionRequest condition)
		{
			_condition = condition;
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
			string text = $"user/{(global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.Information.UserId)}/custom-music-score/published/search";
			string text2 = BuildQueryString();
			if (!string.IsNullOrEmpty(text2))
			{
				text = text + "?" + text2;
			}
			return Call(text, global::Sekai.APICoreParam.Method.GET, null, OnCallBack);
		}

		private string BuildQueryString()
		{
			global::System.Collections.Generic.List<string> list = new global::System.Collections.Generic.List<string>();
			MusicScoreSearchConditionRequest condition = _condition;
			int musicId = condition.MusicId;
			if (musicId >= 1)
			{
				list.Add($"musicId={musicId}");
				condition = _condition;
			}
			int musicScoreTagId = condition.MusicScoreTagId;
			if (musicScoreTagId >= 1)
			{
				list.Add($"tagId={musicScoreTagId}");
				condition = _condition;
			}
			if (condition.Difficulty.IsValid())
			{
				list.Add("musicDifficultyType=" + _condition.Difficulty.ToDifficultyString(isUpper: false));
			}
			
			return string.Join("&", list);
		}

		private void OnCallBack(global::Sekai.APICore<global::Sekai.EmptyRequest, global::Sekai.ApiData.CustomMusicScorePublishedSearchListResponse> apiCore)
		{
			onFinishAPI?.Invoke(apiCore);
		}
	}
}
