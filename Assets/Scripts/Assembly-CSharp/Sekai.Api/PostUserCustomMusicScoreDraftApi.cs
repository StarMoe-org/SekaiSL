using System;
using Sekai.ApiData;

namespace Sekai.Api
{
	public sealed class PostUserCustomMusicScoreDraftApi : global::Sekai.APICaller<global::Sekai.ApiData.UserCustomMusicScoreDraftCreateRequest, global::Sekai.ApiData.UserCustomMusicScoreDraftListResponse>
	{
		private readonly long userId;

		private readonly int slotNo;

		private readonly global::Sekai.ApiData.UserCustomMusicScoreDraftCreateRequest userCustomMusicScoreDraftCreateRequest;

		public PostUserCustomMusicScoreDraftApi(long userId, int slotNo, global::Sekai.ApiData.UserCustomMusicScoreDraftCreateRequest userCustomMusicScoreDraftCreateRequest)
		{
			this.userCustomMusicScoreDraftCreateRequest = userCustomMusicScoreDraftCreateRequest;
			this.userId = userId;
			this.slotNo = slotNo;
		}

		public override string Execute(global::Sekai.APICore<global::Sekai.ApiData.UserCustomMusicScoreDraftCreateRequest, global::Sekai.ApiData.UserCustomMusicScoreDraftListResponse>.OnAPIEventHandler onCallBackResponse)
		{
			if (onCallBackResponse != null)
			{
				global::System.Delegate obj = global::System.Delegate.Combine(onFinishAPI, onCallBackResponse);
				if (obj is not null)
				{
					if (!(obj is global::Sekai.APICore<global::Sekai.ApiData.UserCustomMusicScoreDraftCreateRequest, global::Sekai.ApiData.UserCustomMusicScoreDraftListResponse>.OnAPIEventHandler onAPIEventHandler))
					{
						throw new global::System.InvalidCastException();
					}
					onFinishAPI = onAPIEventHandler;
					if (!(obj is global::Sekai.APICore<global::Sekai.ApiData.UserCustomMusicScoreDraftCreateRequest, global::Sekai.ApiData.UserCustomMusicScoreDraftListResponse>.OnAPIEventHandler))
					{
						throw new global::System.InvalidCastException();
					}
				}
				else
				{
					onFinishAPI = null;
				}
			}
			return Call($"user/{userId}/custom-music-score/draft/{slotNo}", global::Sekai.APICoreParam.Method.POST, userCustomMusicScoreDraftCreateRequest, OnCallBack);
		}

		private void OnCallBack(global::Sekai.APICore<global::Sekai.ApiData.UserCustomMusicScoreDraftCreateRequest, global::Sekai.ApiData.UserCustomMusicScoreDraftListResponse> apiCore)
		{
			onFinishAPI?.Invoke(apiCore);
		}
	}
}
