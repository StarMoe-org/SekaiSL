using System;
using CP;
using Sekai.ApiData;

namespace Sekai.Api
{
	public sealed class PostUserMysekaiPhotoApi : global::Sekai.APICaller<global::Sekai.ApiData.UserMysekaiPhotoSaveRequest, global::Sekai.SuiteUser>
	{
		private readonly long userId;

		private readonly int seq;

		private readonly global::Sekai.ApiData.UserMysekaiPhotoSaveRequest userMysekaiPhotoSaveRequest;

		public PostUserMysekaiPhotoApi(long userId, int seq, global::Sekai.ApiData.UserMysekaiPhotoSaveRequest userMysekaiPhotoSaveRequest)
		{
			this.userMysekaiPhotoSaveRequest = userMysekaiPhotoSaveRequest;
			this.userId = userId;
			this.seq = seq;
		}

		public override string Execute(global::Sekai.APICore<global::Sekai.ApiData.UserMysekaiPhotoSaveRequest, global::Sekai.SuiteUser>.OnAPIEventHandler onCallBackResponse)
		{
			if (onCallBackResponse != null)
			{
				global::System.Delegate obj = global::System.Delegate.Combine(onFinishAPI, onCallBackResponse);
				if (obj is not null)
				{
					if (!(obj is global::Sekai.APICore<global::Sekai.ApiData.UserMysekaiPhotoSaveRequest, global::Sekai.SuiteUser>.OnAPIEventHandler onAPIEventHandler))
					{
						throw new global::System.InvalidCastException();
					}
					onFinishAPI = onAPIEventHandler;
					if (!(obj is global::Sekai.APICore<global::Sekai.ApiData.UserMysekaiPhotoSaveRequest, global::Sekai.SuiteUser>.OnAPIEventHandler))
					{
						throw new global::System.InvalidCastException();
					}
				}
				else
				{
					onFinishAPI = null;
				}
			}
			return Call($"user/{userId}/mysekai/photo/{seq}", global::Sekai.APICoreParam.Method.POST, userMysekaiPhotoSaveRequest, OnCallBack);
		}

		private void OnCallBack(global::Sekai.APICore<global::Sekai.ApiData.UserMysekaiPhotoSaveRequest, global::Sekai.SuiteUser> apiCore)
		{
			if (apiCore.Result.State == global::Sekai.APIState.SuccessComplete)
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.UpdateAll(apiCore.Response);
			}
			onFinishAPI?.Invoke(apiCore);
		}
	}
}
