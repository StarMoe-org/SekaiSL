using System;
using Beebyte.Obfuscator;
using UnityEngine;

namespace Sekai
{
	public class AnimationClipSoundEvent : global::UnityEngine.MonoBehaviour
	{
		public global::System.Action<string> OnPlaySeAction { private get; set; }

		public global::System.Action OnStopSeAction { private get; set; }

		public global::System.Action<string> OnFadePlaySeAction { private get; set; }

		public global::System.Action<string> OnFadeSeVolumeAction { private get; set; }

		public global::System.Action<string> OnFadeStopSeAction { private get; set; }

		[global::Beebyte.Obfuscator.SkipAttribute]
		public void OnPlaySE(string input)
		{
			OnPlaySeAction?.Invoke(input);
		}

		[global::Beebyte.Obfuscator.SkipAttribute]
		public void OnStopSE()
		{
			OnStopSeAction?.Invoke();
		}

		[global::Beebyte.Obfuscator.SkipAttribute]
		public void OnFadePlaySE(string input)
		{
			OnFadePlaySeAction?.Invoke(input);
		}

		[global::Beebyte.Obfuscator.SkipAttribute]
		public void OnFadeSEVolume(string input)
		{
			OnFadeSeVolumeAction?.Invoke(input);
		}

		[global::Beebyte.Obfuscator.SkipAttribute]
		public void OnFadeStopSE(string input)
		{
			OnFadeStopSeAction?.Invoke(input);
		}
	}
}
