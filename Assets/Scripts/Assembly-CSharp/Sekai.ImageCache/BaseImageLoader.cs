using UnityEngine;

namespace Sekai.ImageCache
{
	public abstract class BaseImageLoader
	{
		protected global::UnityEngine.Texture2D CachedTexture2D;

		protected bool OnMemory => CachedTexture2D != null;
	}
}
