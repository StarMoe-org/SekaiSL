using UnityEngine;
using UnityEngine.U2D;

namespace Sekai
{
	public static class SpriteAtlasUtility
	{
		public static global::UnityEngine.Sprite GetSprite(global::UnityEngine.U2D.SpriteAtlas atlas, string name)
		{
			return atlas.GetSprite(name);
		}
	}
}
