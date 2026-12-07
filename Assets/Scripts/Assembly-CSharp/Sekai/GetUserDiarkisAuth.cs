using System;
using CP;

namespace Sekai
{
	public class GetUserDiarkisAuth : APICaller<EmptyRequest, UserDiarkisAuthResponse>
	{
		private string serverType = string.Empty;

		public long UserId { get; private set; }

		public GetUserDiarkisAuth(string serverType)
			: this(global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.Information.userRegistration.userId)
		{
			this.serverType = serverType;
		}

		public GetUserDiarkisAuth(long userId)
		{
			UserId = userId;
		}

		public override string Execute(APICore<EmptyRequest, UserDiarkisAuthResponse>.OnAPIEventHandler onCallBackResponse)
		{
			if (onCallBackResponse != null)
			{
				global::System.Delegate obj = global::System.Delegate.Combine(onFinishAPI, onCallBackResponse);
				if (obj is not null)
				{
					if (!(obj is APICore<EmptyRequest, UserDiarkisAuthResponse>.OnAPIEventHandler onAPIEventHandler))
					{
						throw new global::System.InvalidCastException();
					}
					onFinishAPI = onAPIEventHandler;
					if (!(obj is APICore<EmptyRequest, UserDiarkisAuthResponse>.OnAPIEventHandler))
					{
						throw new global::System.InvalidCastException();
					}
				}
				else
				{
					onFinishAPI = null;
				}
			}
			return Call($"user/{UserId}/diarkis-auth?diarkisServerType={serverType}", APICoreParam.Method.GET, null, OnCallBack);
		}

		private void OnCallBack(APICore<EmptyRequest, UserDiarkisAuthResponse> apiCore)
		{
			onFinishAPI?.Invoke(apiCore);
		}
	}
}
