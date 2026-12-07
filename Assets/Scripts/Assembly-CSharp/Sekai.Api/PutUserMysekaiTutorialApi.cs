using System;
using Sekai.ApiData;

namespace Sekai.Api
{
	public sealed class PutUserMysekaiTutorialApi : global::Sekai.APICaller<global::Sekai.EmptyRequest, global::Sekai.ApiData.UserMysekaiTutorialResponse>
	{
		private readonly long userId;

		private readonly int mysekaiTutorialSectionId;

		public PutUserMysekaiTutorialApi(long userId, int mysekaiTutorialSectionId)
		{
			this.userId = userId;
			this.mysekaiTutorialSectionId = mysekaiTutorialSectionId;
		}

		public override string Execute(global::Sekai.APICore<global::Sekai.EmptyRequest, global::Sekai.ApiData.UserMysekaiTutorialResponse>.OnAPIEventHandler onCallBackResponse)
		{
			if (onCallBackResponse != null)
			{
				global::System.Delegate obj = global::System.Delegate.Combine(onFinishAPI, onCallBackResponse);
				if (obj is not null)
				{
					if (!(obj is global::Sekai.APICore<global::Sekai.EmptyRequest, global::Sekai.ApiData.UserMysekaiTutorialResponse>.OnAPIEventHandler onAPIEventHandler))
					{
						throw new global::System.InvalidCastException();
					}
					onFinishAPI = onAPIEventHandler;
					if (!(obj is global::Sekai.APICore<global::Sekai.EmptyRequest, global::Sekai.ApiData.UserMysekaiTutorialResponse>.OnAPIEventHandler))
					{
						throw new global::System.InvalidCastException();
					}
				}
				else
				{
					onFinishAPI = null;
				}
			}
			return Call($"user/{userId}/mysekai/tutorial/{mysekaiTutorialSectionId}", global::Sekai.APICoreParam.Method.PUT, null, OnCallBack);
		}

		private void OnCallBack(global::Sekai.APICore<global::Sekai.EmptyRequest, global::Sekai.ApiData.UserMysekaiTutorialResponse> apiCore)
		{
			onFinishAPI?.Invoke(apiCore);
		}
	}
}
