using System;
using System.Runtime.CompilerServices;
using System.Threading;

namespace UnityEngine.Timeline
{
	[global::UnityEngine.AssetFileNameExtensionAttribute("signal", new string[] { })]
	public class SignalAsset : global::UnityEngine.ScriptableObject
	{
		internal static event global::System.Action<global::UnityEngine.Timeline.SignalAsset> OnEnableCallback;

		private void OnEnable()
		{
			SignalAsset.OnEnableCallback?.Invoke(this);
		}
	}
}
