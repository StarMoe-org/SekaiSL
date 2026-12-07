using System;
using System.Collections.Generic;
using Sekai.ApiData;

namespace Sekai.Api
{
	public sealed class GetMultiLiveCustomMusicScoreApi : global::Sekai.APICaller<global::Sekai.EmptyRequest, global::Sekai.ApiData.UserMultiLivePlayableCustomMusicScoreListResponse>
	{
		private int _musicId;

		private global::System.Collections.Generic.List<string> _playerIds;

		public GetMultiLiveCustomMusicScoreApi(int musicId, global::System.Collections.Generic.List<string> playerIds)
		{
			_playerIds = playerIds;
			_musicId = musicId;
		}

		public override string Execute(global::Sekai.APICore<global::Sekai.EmptyRequest, global::Sekai.ApiData.UserMultiLivePlayableCustomMusicScoreListResponse>.OnAPIEventHandler onCallBackResponse)
		{
			if (onCallBackResponse != null)
			{
				global::System.Delegate obj = global::System.Delegate.Combine(onFinishAPI, onCallBackResponse);
				if (obj is not null)
				{
					if (!(obj is global::Sekai.APICore<global::Sekai.EmptyRequest, global::Sekai.ApiData.UserMultiLivePlayableCustomMusicScoreListResponse>.OnAPIEventHandler onAPIEventHandler))
					{
						throw new global::System.InvalidCastException();
					}
					onFinishAPI = onAPIEventHandler;
					if (!(obj is global::Sekai.APICore<global::Sekai.EmptyRequest, global::Sekai.ApiData.UserMultiLivePlayableCustomMusicScoreListResponse>.OnAPIEventHandler))
					{
						throw new global::System.InvalidCastException();
					}
				}
				else
				{
					onFinishAPI = null;
				}
			}
			global::System.Collections.Generic.List<string> list = new global::System.Collections.Generic.List<string>();
			list.Add($"musicId={_musicId}");
			list.Add("userIds=" + string.Join(",", _playerIds));
			return Call((list.Count >= 1) ? ("multi-live/custom-music-score" + "?" + string.Join("&", list)) : "multi-live/custom-music-score", global::Sekai.APICoreParam.Method.GET, null, OnCallBack);
		}

		private void OnCallBack(global::Sekai.APICore<global::Sekai.EmptyRequest, global::Sekai.ApiData.UserMultiLivePlayableCustomMusicScoreListResponse> apiCore)
		{
			onFinishAPI?.Invoke(apiCore);
		}
	}
}
