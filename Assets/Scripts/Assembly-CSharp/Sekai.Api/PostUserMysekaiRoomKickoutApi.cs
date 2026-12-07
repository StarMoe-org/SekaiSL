using System;
using CP;
using Sekai.ApiData;

namespace Sekai.Api
{
	public sealed class PostUserMysekaiRoomKickoutApi : global::Sekai.APICaller<global::Sekai.ApiData.UserMysekaiRoomKickoutRequest, global::Sekai.SuiteUser>
	{
		private readonly long userId;

		private readonly long mysekaiOwnerUserId;

		private readonly global::Sekai.ApiData.UserMysekaiRoomKickoutRequest userMysekaiRoomKickoutRequest;

		public PostUserMysekaiRoomKickoutApi(long userId, long mysekaiOwnerUserId, global::Sekai.ApiData.UserMysekaiRoomKickoutRequest userMysekaiRoomKickoutRequest)
		{
			this.userMysekaiRoomKickoutRequest = userMysekaiRoomKickoutRequest;
			this.userId = userId;
			this.mysekaiOwnerUserId = mysekaiOwnerUserId;
		}

		public override string Execute(global::Sekai.APICore<global::Sekai.ApiData.UserMysekaiRoomKickoutRequest, global::Sekai.SuiteUser>.OnAPIEventHandler onCallBackResponse)
		{
			if (onCallBackResponse != null)
			{
				global::System.Delegate obj = global::System.Delegate.Combine(onFinishAPI, onCallBackResponse);
				if (obj is not null)
				{
					if (!(obj is global::Sekai.APICore<global::Sekai.ApiData.UserMysekaiRoomKickoutRequest, global::Sekai.SuiteUser>.OnAPIEventHandler onAPIEventHandler))
					{
						throw new global::System.InvalidCastException();
					}
					onFinishAPI = onAPIEventHandler;
					if (!(obj is global::Sekai.APICore<global::Sekai.ApiData.UserMysekaiRoomKickoutRequest, global::Sekai.SuiteUser>.OnAPIEventHandler))
					{
						throw new global::System.InvalidCastException();
					}
				}
				else
				{
					onFinishAPI = null;
				}
			}
			return Call($"user/{userId}/mysekai/{mysekaiOwnerUserId}/room/kickout", global::Sekai.APICoreParam.Method.POST, userMysekaiRoomKickoutRequest, OnCallBack);
		}

		private void OnCallBack(global::Sekai.APICore<global::Sekai.ApiData.UserMysekaiRoomKickoutRequest, global::Sekai.SuiteUser> apiCore)
		{
			if (apiCore.Result.State == global::Sekai.APIState.SuccessComplete)
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.UpdateAll(apiCore.Response);
			}
			onFinishAPI?.Invoke(apiCore);
		}
	}
}
