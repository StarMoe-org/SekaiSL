using System;
using Sekai.ApiData;

namespace Sekai.Api
{
	public sealed class PostUserLiveCharacterArchiveVoiceLiveResultApi : global::Sekai.APICaller<global::Sekai.ApiData.UserLiveCharacterArchiveVoiceLiveResultRequest, global::Sekai.ApiData.UserLiveCharacterArchiveVoiceLiveResultResponse>
	{
		private readonly long userId;

		private readonly global::Sekai.ApiData.UserLiveCharacterArchiveVoiceLiveResultRequest userLiveCharacterArchiveVoiceLiveResultRequest;

		public PostUserLiveCharacterArchiveVoiceLiveResultApi(long userId, global::Sekai.ApiData.UserLiveCharacterArchiveVoiceLiveResultRequest userLiveCharacterArchiveVoiceLiveResultRequest)
		{
			this.userLiveCharacterArchiveVoiceLiveResultRequest = userLiveCharacterArchiveVoiceLiveResultRequest;
			this.userId = userId;
		}

		public override string Execute(global::Sekai.APICore<global::Sekai.ApiData.UserLiveCharacterArchiveVoiceLiveResultRequest, global::Sekai.ApiData.UserLiveCharacterArchiveVoiceLiveResultResponse>.OnAPIEventHandler onCallBackResponse)
		{
			if (onCallBackResponse != null)
			{
				global::System.Delegate obj = global::System.Delegate.Combine(onFinishAPI, onCallBackResponse);
				if (obj is not null)
				{
					if (!(obj is global::Sekai.APICore<global::Sekai.ApiData.UserLiveCharacterArchiveVoiceLiveResultRequest, global::Sekai.ApiData.UserLiveCharacterArchiveVoiceLiveResultResponse>.OnAPIEventHandler onAPIEventHandler))
					{
						throw new global::System.InvalidCastException();
					}
					onFinishAPI = onAPIEventHandler;
					if (!(obj is global::Sekai.APICore<global::Sekai.ApiData.UserLiveCharacterArchiveVoiceLiveResultRequest, global::Sekai.ApiData.UserLiveCharacterArchiveVoiceLiveResultResponse>.OnAPIEventHandler))
					{
						throw new global::System.InvalidCastException();
					}
				}
				else
				{
					onFinishAPI = null;
				}
			}
			return Call($"user/{userId}/live-character-archive-voice/live-result", global::Sekai.APICoreParam.Method.POST, userLiveCharacterArchiveVoiceLiveResultRequest, OnCallBack);
		}

		private void OnCallBack(global::Sekai.APICore<global::Sekai.ApiData.UserLiveCharacterArchiveVoiceLiveResultRequest, global::Sekai.ApiData.UserLiveCharacterArchiveVoiceLiveResultResponse> apiCore)
		{
			onFinishAPI?.Invoke(apiCore);
		}
	}
}
