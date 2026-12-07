using System;
using Sekai.ApiData;

namespace Sekai.Api
{
	public sealed class PostUserMysekaiDisassembleFixtureApi : global::Sekai.APICaller<global::Sekai.ApiData.UserMysekaiFixtureDisassembleRequest, global::Sekai.ApiData.UserMysekaiFixtureDisassembleResponse>
	{
		private readonly long userId;

		private readonly global::Sekai.ApiData.UserMysekaiFixtureDisassembleRequest userMysekaiFixtureDisassembleRequest;

		public PostUserMysekaiDisassembleFixtureApi(long userId, global::Sekai.ApiData.UserMysekaiFixtureDisassembleRequest userMysekaiFixtureDisassembleRequest)
		{
			this.userMysekaiFixtureDisassembleRequest = userMysekaiFixtureDisassembleRequest;
			this.userId = userId;
		}

		public override string Execute(global::Sekai.APICore<global::Sekai.ApiData.UserMysekaiFixtureDisassembleRequest, global::Sekai.ApiData.UserMysekaiFixtureDisassembleResponse>.OnAPIEventHandler onCallBackResponse)
		{
			if (onCallBackResponse != null)
			{
				global::System.Delegate obj = global::System.Delegate.Combine(onFinishAPI, onCallBackResponse);
				if (obj is not null)
				{
					if (!(obj is global::Sekai.APICore<global::Sekai.ApiData.UserMysekaiFixtureDisassembleRequest, global::Sekai.ApiData.UserMysekaiFixtureDisassembleResponse>.OnAPIEventHandler onAPIEventHandler))
					{
						throw new global::System.InvalidCastException();
					}
					onFinishAPI = onAPIEventHandler;
					if (!(obj is global::Sekai.APICore<global::Sekai.ApiData.UserMysekaiFixtureDisassembleRequest, global::Sekai.ApiData.UserMysekaiFixtureDisassembleResponse>.OnAPIEventHandler))
					{
						throw new global::System.InvalidCastException();
					}
				}
				else
				{
					onFinishAPI = null;
				}
			}
			return Call($"user/{userId}/mysekai/disassemble/fixture", global::Sekai.APICoreParam.Method.POST, userMysekaiFixtureDisassembleRequest, OnCallBack);
		}

		private void OnCallBack(global::Sekai.APICore<global::Sekai.ApiData.UserMysekaiFixtureDisassembleRequest, global::Sekai.ApiData.UserMysekaiFixtureDisassembleResponse> apiCore)
		{
			onFinishAPI?.Invoke(apiCore);
		}
	}
}
