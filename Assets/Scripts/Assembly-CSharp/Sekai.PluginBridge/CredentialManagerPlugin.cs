using System;
using CP;
using Cysharp.Threading.Tasks;

using UnityEngine;

namespace Sekai.PluginBridge
{
	public class CredentialManagerPlugin
	{
		private enum SignInState
		{
			None,
			Execution,
			Succeeded,
			Failed
		}

		private SignInState _state;

		private string _token;

		private CredentialManagerCallbackHandler _callbackHandler;

		public CredentialManagerPlugin()
		{
			_state = SignInState.None;
		}

		

		public void OnSignInSuccess(string token)
		{
			global::CP.LogUtility.WriteLog((global::CP.LogFilterType)0, "CredentialManagerへのサインイン成功 > " + token);
			_token = token;
			_state = SignInState.Succeeded;
		}

		public void OnSignInFailed(string error)
		{
			global::CP.LogUtility.LogError((global::CP.LogFilterType)0, "CredentialManagerへのサインイン失敗 > " + error);
			_state = SignInState.Failed;
		}

		

		private void CleanupCallbackHandler()
		{
			if (_callbackHandler != null && _callbackHandler.gameObject != null)
			{
				global::CP.GameObjectUtility.Destroy(_callbackHandler.gameObject);
				_callbackHandler = null;
			}
		}

		public void Dispose()
		{
			CleanupCallbackHandler();
		}
	}
}
