using System;
using CP;
using Sekai.ApiData;

namespace Sekai.Api
{
	public sealed class PutUserMysekaiMusicPlaySetApi : global::Sekai.APICaller<global::Sekai.ApiData.UserMysekaiMusicPlaySetRequest, global::Sekai.SuiteUser>
	{
		private readonly long userId;

		private readonly global::Sekai.ApiData.UserMysekaiMusicPlaySetRequest userMysekaiMusicPlaySetRequest;

		public PutUserMysekaiMusicPlaySetApi(long userId, global::Sekai.ApiData.UserMysekaiMusicPlaySetRequest userMysekaiMusicPlaySetRequest)
		{
			this.userMysekaiMusicPlaySetRequest = userMysekaiMusicPlaySetRequest;
			this.userId = userId;
		}

		public override string Execute(global::Sekai.APICore<global::Sekai.ApiData.UserMysekaiMusicPlaySetRequest, global::Sekai.SuiteUser>.OnAPIEventHandler onCallBackResponse)
		{
			if (onCallBackResponse != null)
			{
				global::System.Delegate obj = global::System.Delegate.Combine(onFinishAPI, onCallBackResponse);
				if (obj is not null)
				{
					if (!(obj is global::Sekai.APICore<global::Sekai.ApiData.UserMysekaiMusicPlaySetRequest, global::Sekai.SuiteUser>.OnAPIEventHandler onAPIEventHandler))
					{
						throw new global::System.InvalidCastException();
					}
					onFinishAPI = onAPIEventHandler;
					if (!(obj is global::Sekai.APICore<global::Sekai.ApiData.UserMysekaiMusicPlaySetRequest, global::Sekai.SuiteUser>.OnAPIEventHandler))
					{
						throw new global::System.InvalidCastException();
					}
				}
				else
				{
					onFinishAPI = null;
				}
			}
			return Call($"user/{userId}/mysekai/music-play/set", global::Sekai.APICoreParam.Method.PUT, userMysekaiMusicPlaySetRequest, OnCallBack);
		}

		private void OnCallBack(global::Sekai.APICore<global::Sekai.ApiData.UserMysekaiMusicPlaySetRequest, global::Sekai.SuiteUser> apiCore)
		{
			if (apiCore.Result.State == global::Sekai.APIState.SuccessComplete)
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.UpdateAll(apiCore.Response);
			}
			onFinishAPI?.Invoke(apiCore);
		}
	}
}
