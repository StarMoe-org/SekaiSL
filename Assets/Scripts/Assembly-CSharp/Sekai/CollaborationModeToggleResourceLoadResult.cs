using UnityEngine;

namespace Sekai
{
	public sealed class CollaborationModeToggleResourceLoadResult
	{
		public bool IsSucceeded { get; }

		public global::UnityEngine.Texture TextureBackground { get; private set; }

		public global::UnityEngine.Texture TextureOn { get; private set; }

		public global::UnityEngine.Texture TextureOff { get; private set; }

		public static CollaborationModeToggleResourceLoadResult CreateFailedResult()
		{
			return new CollaborationModeToggleResourceLoadResult(isSucceeded: false, null, null, null);
		}

		public CollaborationModeToggleResourceLoadResult(bool isSucceeded, global::UnityEngine.Texture textureBackground, global::UnityEngine.Texture textureOn, global::UnityEngine.Texture textureOff)
		{
			IsSucceeded = isSucceeded;
			TextureBackground = textureBackground;
			TextureOn = textureOn;
			TextureOff = textureOff;
		}

		public void Clear()
		{
			TextureBackground = null;
			TextureOn = null;
			TextureOff = null;
		}
	}
}
