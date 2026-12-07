using System;
using Sekai.ApiData;

namespace Sekai.Api
{
	public sealed class PostUserAdRewardApi : global::Sekai.APICaller<global::Sekai.ApiData.UserAdRewardPostRequest, global::Sekai.UserAdReward>
	{
		private readonly long userId;

		private readonly int id;

		private readonly global::Sekai.ApiData.UserAdRewardPostRequest userAdRewardPostRequest;

		public PostUserAdRewardApi(long userId, int id, global::Sekai.ApiData.UserAdRewardPostRequest userAdRewardPostRequest)
		{
			this.userAdRewardPostRequest = userAdRewardPostRequest;
			this.userId = userId;
			this.id = id;
		}

		public override string Execute(global::Sekai.APICore<global::Sekai.ApiData.UserAdRewardPostRequest, global::Sekai.UserAdReward>.OnAPIEventHandler onCallBackResponse)
		{
			if (onCallBackResponse != null)
			{
				global::System.Delegate obj = global::System.Delegate.Combine(onFinishAPI, onCallBackResponse);
				if (obj is not null)
				{
					if (!(obj is global::Sekai.APICore<global::Sekai.ApiData.UserAdRewardPostRequest, global::Sekai.UserAdReward>.OnAPIEventHandler onAPIEventHandler))
					{
						throw new global::System.InvalidCastException();
					}
					onFinishAPI = onAPIEventHandler;
					if (!(obj is global::Sekai.APICore<global::Sekai.ApiData.UserAdRewardPostRequest, global::Sekai.UserAdReward>.OnAPIEventHandler))
					{
						throw new global::System.InvalidCastException();
					}
				}
				else
				{
					onFinishAPI = null;
				}
			}
			return Call($"user/{userId}/ad-reward/{id}", global::Sekai.APICoreParam.Method.POST, userAdRewardPostRequest, OnCallBack);
		}

		private void OnCallBack(global::Sekai.APICore<global::Sekai.ApiData.UserAdRewardPostRequest, global::Sekai.UserAdReward> apiCore)
		{
			onFinishAPI?.Invoke(apiCore);
		}
	}
}
