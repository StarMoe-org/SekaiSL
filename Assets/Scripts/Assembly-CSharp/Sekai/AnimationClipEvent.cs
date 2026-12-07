using System;
using Beebyte.Obfuscator;
using UnityEngine;

namespace Sekai
{
	public class AnimationClipEvent : global::UnityEngine.MonoBehaviour
	{
		public global::System.Action<string> Callback { get; set; }

		[global::Beebyte.Obfuscator.SkipAttribute]
		public void OnAction(string str)
		{
			Callback?.Invoke(str);
		}
	}
}
