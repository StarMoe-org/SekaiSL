using System;
using CP;

namespace Sekai.Api
{
	public sealed class PostUserMysekaiReleaseApi : global::Sekai.APICaller<global::Sekai.EmptyRequest, global::Sekai.SuiteUser>
	{
		private readonly long userId;

		private readonly int mysekaiSiteId;

		public PostUserMysekaiReleaseApi(long userId, int mysekaiSiteId)
		{
			this.userId = userId;
			this.mysekaiSiteId = mysekaiSiteId;
		}

		public override string Execute(global::Sekai.APICore<global::Sekai.EmptyRequest, global::Sekai.SuiteUser>.OnAPIEventHandler onCallBackResponse)
		{
			if (onCallBackResponse != null)
			{
				global::System.Delegate obj = global::System.Delegate.Combine(onFinishAPI, onCallBackResponse);
				if (obj is not null)
				{
					if (!(obj is global::Sekai.APICore<global::Sekai.EmptyRequest, global::Sekai.SuiteUser>.OnAPIEventHandler onAPIEventHandler))
					{
						throw new global::System.InvalidCastException();
					}
					onFinishAPI = onAPIEventHandler;
					if (!(obj is global::Sekai.APICore<global::Sekai.EmptyRequest, global::Sekai.SuiteUser>.OnAPIEventHandler))
					{
						throw new global::System.InvalidCastException();
					}
				}
				else
				{
					onFinishAPI = null;
				}
			}
			return Call($"user/{userId}/mysekai/{mysekaiSiteId}/release", global::Sekai.APICoreParam.Method.POST, null, OnCallBack);
		}

		private void OnCallBack(global::Sekai.APICore<global::Sekai.EmptyRequest, global::Sekai.SuiteUser> apiCore)
		{
			if (apiCore.Result.State == global::Sekai.APIState.SuccessComplete)
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.UpdateAll(apiCore.Response);
			}
			onFinishAPI?.Invoke(apiCore);
		}
	}
}
