using CP;
using UnityEngine;

namespace Sekai.Extensions
{
	public static class Texture2DExtensions
	{
		public static global::UnityEngine.Texture2D CreateDeepCopy(this global::UnityEngine.Texture2D source)
		{
			global::UnityEngine.RenderTexture temporary = global::UnityEngine.RenderTexture.GetTemporary(source.width, source.height, 0, global::UnityEngine.RenderTextureFormat.ARGB32);
			global::UnityEngine.Graphics.Blit(source, temporary);
			global::UnityEngine.RenderTexture active = global::UnityEngine.RenderTexture.active;
			global::UnityEngine.RenderTexture.active = temporary;
			global::UnityEngine.Texture2D texture2D = new global::UnityEngine.Texture2D(source.width, source.height, source.format, source.mipmapCount > 1);
			texture2D.ReadPixels(new global::UnityEngine.Rect(0f, 0f, temporary.width, temporary.height), 0, 0);
			texture2D.Apply();
			global::UnityEngine.RenderTexture.active = active;
			global::UnityEngine.RenderTexture.ReleaseTemporary(temporary);
			return texture2D;
		}

		public static string EncodeToBase64(this global::UnityEngine.Texture2D source)
		{
			return global::CP.Base64Utility.Encode(source.EncodeToJPG());
		}
	}
}
