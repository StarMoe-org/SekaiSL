using UnityEngine;

namespace Pass.PostProcessV2
{
	public sealed class TextureResources
	{
		public readonly global::UnityEngine.Texture2D smaaAreaTex;

		public readonly global::UnityEngine.Texture2D smaaSearchTex;

		public TextureResources()
		{
			smaaAreaTex = global::UnityEngine.Resources.Load<global::UnityEngine.Texture2D>("Textures/SMAA/AreaTex");
			smaaSearchTex = global::UnityEngine.Resources.Load<global::UnityEngine.Texture2D>("Textures/SMAA/SearchTex");
		}

		internal void Cleanup()
		{
			global::UnityEngine.Resources.UnloadAsset(smaaAreaTex);
			global::UnityEngine.Resources.UnloadAsset(smaaSearchTex);
		}
	}
}
