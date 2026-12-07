using System;
using CP;
using Sekai.ApiData;

namespace Sekai.Api
{
	public sealed class GetUserCustomMusicScorePublishedSearchIdApi : global::Sekai.APICaller<global::Sekai.EmptyRequest, global::Sekai.ApiData.CustomMusicScorePublishedSearchResponse>
	{
		private readonly string _userCustomMusicScoreId;

		public GetUserCustomMusicScorePublishedSearchIdApi(string userCustomMusicScoreId)
		{
			_userCustomMusicScoreId = userCustomMusicScoreId;
		}

		public override string Execute(global::Sekai.APICore<global::Sekai.EmptyRequest, global::Sekai.ApiData.CustomMusicScorePublishedSearchResponse>.OnAPIEventHandler onCallBackResponse)
		{
			if (onCallBackResponse != null)
			{
				global::System.Delegate obj = global::System.Delegate.Combine(onFinishAPI, onCallBackResponse);
				if (obj is not null)
				{
					if (!(obj is global::Sekai.APICore<global::Sekai.EmptyRequest, global::Sekai.ApiData.CustomMusicScorePublishedSearchResponse>.OnAPIEventHandler onAPIEventHandler))
					{
						throw new global::System.InvalidCastException();
					}
					onFinishAPI = onAPIEventHandler;
					if (!(obj is global::Sekai.APICore<global::Sekai.EmptyRequest, global::Sekai.ApiData.CustomMusicScorePublishedSearchResponse>.OnAPIEventHandler))
					{
						throw new global::System.InvalidCastException();
					}
				}
				else
				{
					onFinishAPI = null;
				}
			}
			return Call($"user/{(global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.Information.UserId)}/custom-music-score/published/search/{_userCustomMusicScoreId}", global::Sekai.APICoreParam.Method.GET, null, OnCallBack);
		}

		private void OnCallBack(global::Sekai.APICore<global::Sekai.EmptyRequest, global::Sekai.ApiData.CustomMusicScorePublishedSearchResponse> apiCore)
		{
			onFinishAPI?.Invoke(apiCore);
		}
	}
}
