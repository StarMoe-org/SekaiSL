using System;
using Sekai.ApiData;

namespace Sekai.Api
{
	public sealed class PostUserMysekaiGateReserveApi : global::Sekai.APICaller<global::Sekai.EmptyRequest, global::Sekai.ApiData.UserMysekaiGateCharacterVisitResponse>
	{
		private readonly long userId;

		private readonly int reserveMysekaiGameCharacterUnitId;

		public PostUserMysekaiGateReserveApi(long userId, int reserveMysekaiGameCharacterUnitId)
		{
			this.userId = userId;
			this.reserveMysekaiGameCharacterUnitId = reserveMysekaiGameCharacterUnitId;
		}

		public override string Execute(global::Sekai.APICore<global::Sekai.EmptyRequest, global::Sekai.ApiData.UserMysekaiGateCharacterVisitResponse>.OnAPIEventHandler onCallBackResponse)
		{
			if (onCallBackResponse != null)
			{
				global::System.Delegate obj = global::System.Delegate.Combine(onFinishAPI, onCallBackResponse);
				if (obj is not null)
				{
					if (!(obj is global::Sekai.APICore<global::Sekai.EmptyRequest, global::Sekai.ApiData.UserMysekaiGateCharacterVisitResponse>.OnAPIEventHandler onAPIEventHandler))
					{
						throw new global::System.InvalidCastException();
					}
					onFinishAPI = onAPIEventHandler;
					if (!(obj is global::Sekai.APICore<global::Sekai.EmptyRequest, global::Sekai.ApiData.UserMysekaiGateCharacterVisitResponse>.OnAPIEventHandler))
					{
						throw new global::System.InvalidCastException();
					}
				}
				else
				{
					onFinishAPI = null;
				}
			}
			return Call($"user/{userId}/mysekai/gate/reserve/{reserveMysekaiGameCharacterUnitId}", global::Sekai.APICoreParam.Method.POST, null, OnCallBack);
		}

		private void OnCallBack(global::Sekai.APICore<global::Sekai.EmptyRequest, global::Sekai.ApiData.UserMysekaiGateCharacterVisitResponse> apiCore)
		{
			onFinishAPI?.Invoke(apiCore);
		}
	}
}
