using Beebyte.Obfuscator;
using Sekai;
using UnityEngine;

namespace CP
{
	public class AnimationSEPlayer : global::UnityEngine.MonoBehaviour
	{
		private int SE_PRIORITY = -1;

		[global::Beebyte.Obfuscator.SkipAttribute]
		public void PLaySE(string soundName)
		{
			SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.PlaySEOneShot(soundName, SE_PRIORITY);
		}
	}
}
