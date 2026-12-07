using System;
using Sekai.ApiData;

namespace Sekai.Api
{
	public sealed class PutUserMysekaiCharacterTalkReadApi : global::Sekai.APICaller<global::Sekai.EmptyRequest, global::Sekai.ApiData.UserMysekaiCharacterTalkReadResponse>
	{
		private readonly long userId;

		private readonly int mysekaiCharacterTalkId;

		public PutUserMysekaiCharacterTalkReadApi(long userId, int mysekaiCharacterTalkId)
		{
			this.userId = userId;
			this.mysekaiCharacterTalkId = mysekaiCharacterTalkId;
		}

		public override string Execute(global::Sekai.APICore<global::Sekai.EmptyRequest, global::Sekai.ApiData.UserMysekaiCharacterTalkReadResponse>.OnAPIEventHandler onCallBackResponse)
		{
			if (onCallBackResponse != null)
			{
				global::System.Delegate obj = global::System.Delegate.Combine(onFinishAPI, onCallBackResponse);
				if (obj is not null)
				{
					if (!(obj is global::Sekai.APICore<global::Sekai.EmptyRequest, global::Sekai.ApiData.UserMysekaiCharacterTalkReadResponse>.OnAPIEventHandler onAPIEventHandler))
					{
						throw new global::System.InvalidCastException();
					}
					onFinishAPI = onAPIEventHandler;
					if (!(obj is global::Sekai.APICore<global::Sekai.EmptyRequest, global::Sekai.ApiData.UserMysekaiCharacterTalkReadResponse>.OnAPIEventHandler))
					{
						throw new global::System.InvalidCastException();
					}
				}
				else
				{
					onFinishAPI = null;
				}
			}
			return Call($"user/{userId}/mysekai/character-talk/read/{mysekaiCharacterTalkId}", global::Sekai.APICoreParam.Method.PUT, null, OnCallBack);
		}

		private void OnCallBack(global::Sekai.APICore<global::Sekai.EmptyRequest, global::Sekai.ApiData.UserMysekaiCharacterTalkReadResponse> apiCore)
		{
			onFinishAPI?.Invoke(apiCore);
		}
	}
}
