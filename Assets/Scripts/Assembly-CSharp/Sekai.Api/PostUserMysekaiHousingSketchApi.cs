using System;
using CP;
using Sekai.ApiData;

namespace Sekai.Api
{
	public sealed class PostUserMysekaiHousingSketchApi : global::Sekai.APICaller<global::Sekai.ApiData.UserMysekaiHousingSketchRequest, global::Sekai.SuiteUser>
	{
		private readonly long userId;

		private readonly global::Sekai.ApiData.UserMysekaiHousingSketchRequest userMysekaiHousingSketchRequest;

		public PostUserMysekaiHousingSketchApi(long userId, global::Sekai.ApiData.UserMysekaiHousingSketchRequest userMysekaiHousingSketchRequest)
		{
			this.userMysekaiHousingSketchRequest = userMysekaiHousingSketchRequest;
			this.userId = userId;
		}

		public override string Execute(global::Sekai.APICore<global::Sekai.ApiData.UserMysekaiHousingSketchRequest, global::Sekai.SuiteUser>.OnAPIEventHandler onCallBackResponse)
		{
			if (onCallBackResponse != null)
			{
				global::System.Delegate obj = global::System.Delegate.Combine(onFinishAPI, onCallBackResponse);
				if (obj is not null)
				{
					if (!(obj is global::Sekai.APICore<global::Sekai.ApiData.UserMysekaiHousingSketchRequest, global::Sekai.SuiteUser>.OnAPIEventHandler onAPIEventHandler))
					{
						throw new global::System.InvalidCastException();
					}
					onFinishAPI = onAPIEventHandler;
					if (!(obj is global::Sekai.APICore<global::Sekai.ApiData.UserMysekaiHousingSketchRequest, global::Sekai.SuiteUser>.OnAPIEventHandler))
					{
						throw new global::System.InvalidCastException();
					}
				}
				else
				{
					onFinishAPI = null;
				}
			}
			return Call($"user/{userId}/mysekai/housing/sketch", global::Sekai.APICoreParam.Method.POST, userMysekaiHousingSketchRequest, OnCallBack);
		}

		private void OnCallBack(global::Sekai.APICore<global::Sekai.ApiData.UserMysekaiHousingSketchRequest, global::Sekai.SuiteUser> apiCore)
		{
			if (apiCore.Result.State == global::Sekai.APIState.SuccessComplete)
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.UpdateAll(apiCore.Response);
			}
			onFinishAPI?.Invoke(apiCore);
		}
	}
}
