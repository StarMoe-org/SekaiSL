using System;
using Sekai.ApiData;

namespace Sekai.Api
{
	public sealed class PutUserMysekaiBirthdayPartyDeliveryApi : global::Sekai.APICaller<global::Sekai.ApiData.UserBirthdayPartyDeliveryRequest, global::Sekai.ApiData.UserBirthdayPartyDeliveryResponse>
	{
		private readonly long userId;

		private readonly int birthdayPartyId;

		private readonly global::Sekai.ApiData.UserBirthdayPartyDeliveryRequest userBirthdayPartyDeliveryRequest;

		public PutUserMysekaiBirthdayPartyDeliveryApi(long userId, int birthdayPartyId, global::Sekai.ApiData.UserBirthdayPartyDeliveryRequest userBirthdayPartyDeliveryRequest)
		{
			this.userBirthdayPartyDeliveryRequest = userBirthdayPartyDeliveryRequest;
			this.userId = userId;
			this.birthdayPartyId = birthdayPartyId;
		}

		public override string Execute(global::Sekai.APICore<global::Sekai.ApiData.UserBirthdayPartyDeliveryRequest, global::Sekai.ApiData.UserBirthdayPartyDeliveryResponse>.OnAPIEventHandler onCallBackResponse)
		{
			if (onCallBackResponse != null)
			{
				global::System.Delegate obj = global::System.Delegate.Combine(onFinishAPI, onCallBackResponse);
				if (obj is not null)
				{
					if (!(obj is global::Sekai.APICore<global::Sekai.ApiData.UserBirthdayPartyDeliveryRequest, global::Sekai.ApiData.UserBirthdayPartyDeliveryResponse>.OnAPIEventHandler onAPIEventHandler))
					{
						throw new global::System.InvalidCastException();
					}
					onFinishAPI = onAPIEventHandler;
					if (!(obj is global::Sekai.APICore<global::Sekai.ApiData.UserBirthdayPartyDeliveryRequest, global::Sekai.ApiData.UserBirthdayPartyDeliveryResponse>.OnAPIEventHandler))
					{
						throw new global::System.InvalidCastException();
					}
				}
				else
				{
					onFinishAPI = null;
				}
			}
			return Call($"user/{userId}/mysekai/birthday-party/{birthdayPartyId}/delivery", global::Sekai.APICoreParam.Method.PUT, userBirthdayPartyDeliveryRequest, OnCallBack);
		}

		private void OnCallBack(global::Sekai.APICore<global::Sekai.ApiData.UserBirthdayPartyDeliveryRequest, global::Sekai.ApiData.UserBirthdayPartyDeliveryResponse> apiCore)
		{
			onFinishAPI?.Invoke(apiCore);
		}
	}
}
