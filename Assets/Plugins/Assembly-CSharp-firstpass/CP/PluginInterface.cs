using AOT;

namespace CP
{
	public class PluginInterface
	{
		public delegate void GameCenterSignatureCallback(string publicKeyUrl, string signature, string salt, string timestamp, string playerId, string error);

		private static GameCenterSignatureCallback gamecenterSignatureCallback;

		private static void _GetGameCenterSignature(GameCenterSignatureCallback result)
		{
			result("publicKeyUrl", "signature", "salt", "timestamp", "playerId", "");
		}

		public static void GetGameCenterSignature(GameCenterSignatureCallback callback)
		{
			gamecenterSignatureCallback = callback;
			_GetGameCenterSignature(OnGenerateIdentityVerificationSignature);
		}

		[global::AOT.MonoPInvokeCallbackAttribute(typeof(GameCenterSignatureCallback))]
		private static void OnGenerateIdentityVerificationSignature(string publicKeyUrl, string signature, string salt, string timestamp, string playerId, string error)
		{
			gamecenterSignatureCallback?.Invoke(publicKeyUrl, signature, salt, timestamp, playerId, error);
			gamecenterSignatureCallback = null;
		}
	}
}
