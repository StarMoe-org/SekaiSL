using System;
using CP;
using Sekai.ApiData;

namespace Sekai.Api
{
	public sealed class PostUserMysekaiHousingExhibitionSketchApi : global::Sekai.APICaller<global::Sekai.ApiData.UserMysekaiHousingExhibitionSketchRequest, global::Sekai.SuiteUser>
	{
		private readonly long userId;

		private readonly int mysekaiHousingExhibitionId;

		private readonly global::Sekai.ApiData.UserMysekaiHousingExhibitionSketchRequest userMysekaiHousingExhibitionSketchRequest;

		public PostUserMysekaiHousingExhibitionSketchApi(long userId, int mysekaiHousingExhibitionId, global::Sekai.ApiData.UserMysekaiHousingExhibitionSketchRequest userMysekaiHousingExhibitionSketchRequest)
		{
			this.userMysekaiHousingExhibitionSketchRequest = userMysekaiHousingExhibitionSketchRequest;
			this.userId = userId;
			this.mysekaiHousingExhibitionId = mysekaiHousingExhibitionId;
		}

		public override string Execute(global::Sekai.APICore<global::Sekai.ApiData.UserMysekaiHousingExhibitionSketchRequest, global::Sekai.SuiteUser>.OnAPIEventHandler onCallBackResponse)
		{
			if (onCallBackResponse != null)
			{
				global::System.Delegate obj = global::System.Delegate.Combine(onFinishAPI, onCallBackResponse);
				if (obj is not null)
				{
					if (!(obj is global::Sekai.APICore<global::Sekai.ApiData.UserMysekaiHousingExhibitionSketchRequest, global::Sekai.SuiteUser>.OnAPIEventHandler onAPIEventHandler))
					{
						throw new global::System.InvalidCastException();
					}
					onFinishAPI = onAPIEventHandler;
					if (!(obj is global::Sekai.APICore<global::Sekai.ApiData.UserMysekaiHousingExhibitionSketchRequest, global::Sekai.SuiteUser>.OnAPIEventHandler))
					{
						throw new global::System.InvalidCastException();
					}
				}
				else
				{
					onFinishAPI = null;
				}
			}
			return Call($"user/{userId}/mysekai/housing-exhibition/{mysekaiHousingExhibitionId}/sketch", global::Sekai.APICoreParam.Method.POST, userMysekaiHousingExhibitionSketchRequest, OnCallBack);
		}

		private void OnCallBack(global::Sekai.APICore<global::Sekai.ApiData.UserMysekaiHousingExhibitionSketchRequest, global::Sekai.SuiteUser> apiCore)
		{
			if (apiCore.Result.State == global::Sekai.APIState.SuccessComplete)
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.UpdateAll(apiCore.Response);
			}
			onFinishAPI?.Invoke(apiCore);
		}
	}
}
