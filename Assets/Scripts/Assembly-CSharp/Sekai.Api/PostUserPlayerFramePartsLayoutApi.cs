using System;
using Sekai.ApiData;

namespace Sekai.Api
{
	public sealed class PostUserPlayerFramePartsLayoutApi : global::Sekai.APICaller<global::Sekai.ApiData.UserPlayerFrameEditPartsLayoutRequest, global::Sekai.ApiData.UserPlayerFrameEditPartsLayoutResponse>
	{
		private readonly long userId;

		private readonly int playerFrameId;

		private readonly global::Sekai.ApiData.UserPlayerFrameEditPartsLayoutRequest userPlayerFrameEditPartsLayoutRequest;

		public PostUserPlayerFramePartsLayoutApi(long userId, int playerFrameId, global::Sekai.ApiData.UserPlayerFrameEditPartsLayoutRequest userPlayerFrameEditPartsLayoutRequest)
		{
			this.userPlayerFrameEditPartsLayoutRequest = userPlayerFrameEditPartsLayoutRequest;
			this.userId = userId;
			this.playerFrameId = playerFrameId;
		}

		public override string Execute(global::Sekai.APICore<global::Sekai.ApiData.UserPlayerFrameEditPartsLayoutRequest, global::Sekai.ApiData.UserPlayerFrameEditPartsLayoutResponse>.OnAPIEventHandler onCallBackResponse)
		{
			if (onCallBackResponse != null)
			{
				global::System.Delegate obj = global::System.Delegate.Combine(onFinishAPI, onCallBackResponse);
				if (obj is not null)
				{
					if (!(obj is global::Sekai.APICore<global::Sekai.ApiData.UserPlayerFrameEditPartsLayoutRequest, global::Sekai.ApiData.UserPlayerFrameEditPartsLayoutResponse>.OnAPIEventHandler onAPIEventHandler))
					{
						throw new global::System.InvalidCastException();
					}
					onFinishAPI = onAPIEventHandler;
					if (!(obj is global::Sekai.APICore<global::Sekai.ApiData.UserPlayerFrameEditPartsLayoutRequest, global::Sekai.ApiData.UserPlayerFrameEditPartsLayoutResponse>.OnAPIEventHandler))
					{
						throw new global::System.InvalidCastException();
					}
				}
				else
				{
					onFinishAPI = null;
				}
			}
			return Call($"user/{userId}/player-frame/{playerFrameId}/parts-layout", global::Sekai.APICoreParam.Method.POST, userPlayerFrameEditPartsLayoutRequest, OnCallBack);
		}

		private void OnCallBack(global::Sekai.APICore<global::Sekai.ApiData.UserPlayerFrameEditPartsLayoutRequest, global::Sekai.ApiData.UserPlayerFrameEditPartsLayoutResponse> apiCore)
		{
			onFinishAPI?.Invoke(apiCore);
		}
	}
}
