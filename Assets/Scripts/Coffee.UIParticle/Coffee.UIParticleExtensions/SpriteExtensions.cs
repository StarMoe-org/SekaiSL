using UnityEngine;

namespace Coffee.UIParticleExtensions
{
	internal static class SpriteExtensions
	{
		internal static global::UnityEngine.Texture2D GetActualTexture(this global::UnityEngine.Sprite self)
		{
			if ((bool)self)
			{
				return self.texture;
			}
			return null;
		}
	}
}
