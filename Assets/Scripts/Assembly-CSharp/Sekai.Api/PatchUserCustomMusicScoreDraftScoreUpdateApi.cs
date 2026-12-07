using System;
using Sekai.ApiData;

namespace Sekai.Api
{
	public sealed class PatchUserCustomMusicScoreDraftScoreUpdateApi : global::Sekai.APICaller<global::Sekai.ApiData.UserCustomMusicScoreDraftUpdateRequest, global::Sekai.ApiData.UserCustomMusicScoreDraftListResponse>
	{
		private readonly long userId;

		private readonly int slotNo;

		private readonly global::Sekai.ApiData.UserCustomMusicScoreDraftUpdateRequest userCustomMusicScoreDraftUpdateRequest;

		public PatchUserCustomMusicScoreDraftScoreUpdateApi(long userId, int slotNo, global::Sekai.ApiData.UserCustomMusicScoreDraftUpdateRequest userCustomMusicScoreDraftUpdateRequest)
		{
			this.userCustomMusicScoreDraftUpdateRequest = userCustomMusicScoreDraftUpdateRequest;
			this.userId = userId;
			this.slotNo = slotNo;
		}

		public override string Execute(global::Sekai.APICore<global::Sekai.ApiData.UserCustomMusicScoreDraftUpdateRequest, global::Sekai.ApiData.UserCustomMusicScoreDraftListResponse>.OnAPIEventHandler onCallBackResponse)
		{
			if (onCallBackResponse != null)
			{
				global::System.Delegate obj = global::System.Delegate.Combine(onFinishAPI, onCallBackResponse);
				if (obj is not null)
				{
					if (!(obj is global::Sekai.APICore<global::Sekai.ApiData.UserCustomMusicScoreDraftUpdateRequest, global::Sekai.ApiData.UserCustomMusicScoreDraftListResponse>.OnAPIEventHandler onAPIEventHandler))
					{
						throw new global::System.InvalidCastException();
					}
					onFinishAPI = onAPIEventHandler;
					if (!(obj is global::Sekai.APICore<global::Sekai.ApiData.UserCustomMusicScoreDraftUpdateRequest, global::Sekai.ApiData.UserCustomMusicScoreDraftListResponse>.OnAPIEventHandler))
					{
						throw new global::System.InvalidCastException();
					}
				}
				else
				{
					onFinishAPI = null;
				}
			}
			return Call($"user/{userId}/custom-music-score/draft/{slotNo}/score/update", global::Sekai.APICoreParam.Method.PATCH, userCustomMusicScoreDraftUpdateRequest, OnCallBack);
		}

		private void OnCallBack(global::Sekai.APICore<global::Sekai.ApiData.UserCustomMusicScoreDraftUpdateRequest, global::Sekai.ApiData.UserCustomMusicScoreDraftListResponse> apiCore)
		{
			onFinishAPI?.Invoke(apiCore);
		}
	}
}
