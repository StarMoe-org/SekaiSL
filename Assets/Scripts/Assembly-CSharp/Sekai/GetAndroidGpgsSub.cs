using System;

namespace Sekai
{
	public class GetAndroidGpgsSub : APICaller<EmptyRequest, GetAndroidGpgsSubResponse>
	{
		private readonly string _authCode;

		public GetAndroidGpgsSub(string authCode)
		{
			_authCode = authCode;
		}

		public override string Execute(APICore<EmptyRequest, GetAndroidGpgsSubResponse>.OnAPIEventHandler onCallBackResponse)
		{
			if (onCallBackResponse != null)
			{
				global::System.Delegate obj = global::System.Delegate.Combine(onFinishAPI, onCallBackResponse);
				if (obj is not null)
				{
					if (!(obj is APICore<EmptyRequest, GetAndroidGpgsSubResponse>.OnAPIEventHandler onAPIEventHandler))
					{
						throw new global::System.InvalidCastException();
					}
					onFinishAPI = onAPIEventHandler;
					if (!(obj is APICore<EmptyRequest, GetAndroidGpgsSubResponse>.OnAPIEventHandler))
					{
						throw new global::System.InvalidCastException();
					}
				}
				else
				{
					onFinishAPI = null;
				}
			}
			return Call("platform-android?authCode=" + _authCode, APICoreParam.Method.GET, null, OnCallBack);
		}

		private void OnCallBack(APICore<EmptyRequest, GetAndroidGpgsSubResponse> apiCore)
		{
			onFinishAPI?.Invoke(apiCore);
		}
	}
}
