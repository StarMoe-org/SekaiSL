using System;
using Sekai.ApiData;

namespace Sekai.Api
{
	public sealed class PostUserGachaCharacterApi : global::Sekai.APICaller<global::Sekai.ApiData.UserGachaSelectCharacterRequest, global::Sekai.ApiData.UserGachaSelectCharacterResponse>
	{
		private readonly long userId;

		private readonly int gachaId;

		private readonly global::Sekai.ApiData.UserGachaSelectCharacterRequest userGachaSelectCharacterRequest;

		public PostUserGachaCharacterApi(long userId, int gachaId, global::Sekai.ApiData.UserGachaSelectCharacterRequest userGachaSelectCharacterRequest)
		{
			this.userGachaSelectCharacterRequest = userGachaSelectCharacterRequest;
			this.userId = userId;
			this.gachaId = gachaId;
		}

		public override string Execute(global::Sekai.APICore<global::Sekai.ApiData.UserGachaSelectCharacterRequest, global::Sekai.ApiData.UserGachaSelectCharacterResponse>.OnAPIEventHandler onCallBackResponse)
		{
			if (onCallBackResponse != null)
			{
				global::System.Delegate obj = global::System.Delegate.Combine(onFinishAPI, onCallBackResponse);
				if (obj is not null)
				{
					if (!(obj is global::Sekai.APICore<global::Sekai.ApiData.UserGachaSelectCharacterRequest, global::Sekai.ApiData.UserGachaSelectCharacterResponse>.OnAPIEventHandler onAPIEventHandler))
					{
						throw new global::System.InvalidCastException();
					}
					onFinishAPI = onAPIEventHandler;
					if (!(obj is global::Sekai.APICore<global::Sekai.ApiData.UserGachaSelectCharacterRequest, global::Sekai.ApiData.UserGachaSelectCharacterResponse>.OnAPIEventHandler))
					{
						throw new global::System.InvalidCastException();
					}
				}
				else
				{
					onFinishAPI = null;
				}
			}
			return Call($"user/{userId}/gacha/{gachaId}/character", global::Sekai.APICoreParam.Method.POST, userGachaSelectCharacterRequest, OnCallBack);
		}

		private void OnCallBack(global::Sekai.APICore<global::Sekai.ApiData.UserGachaSelectCharacterRequest, global::Sekai.ApiData.UserGachaSelectCharacterResponse> apiCore)
		{
			onFinishAPI?.Invoke(apiCore);
		}
	}
}
