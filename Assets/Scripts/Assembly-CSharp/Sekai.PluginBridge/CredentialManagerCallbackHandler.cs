using CP;
using UnityEngine;

namespace Sekai.PluginBridge
{
	public class CredentialManagerCallbackHandler : global::UnityEngine.MonoBehaviour
	{
		private CredentialManagerPlugin _plugin;

		public void SetPlugin(CredentialManagerPlugin plugin)
		{
			_plugin = plugin;
		}

		public void OnSignInSuccess(string token)
		{
			global::CP.LogUtility.WriteLog((global::CP.LogFilterType)0, "CredentialManagerCallbackHandler: サインイン成功 > " + token);
			CredentialManagerPlugin plugin = _plugin;
			if (plugin != null)
			{
				plugin.OnSignInSuccess(token);
			}
			else
			{
				global::CP.LogUtility.LogError((global::CP.LogFilterType)0, "CredentialManagerPluginが設定されていません");
			}
		}

		public void OnSignInFailed(string error)
		{
			global::CP.LogUtility.LogError((global::CP.LogFilterType)0, "CredentialManagerCallbackHandler: サインイン失敗 > " + error);
			CredentialManagerPlugin plugin = _plugin;
			if (plugin != null)
			{
				plugin.OnSignInFailed(error);
			}
			else
			{
				global::CP.LogUtility.LogError((global::CP.LogFilterType)0, "CredentialManagerPluginが設定されていません");
			}
		}
	}
}
