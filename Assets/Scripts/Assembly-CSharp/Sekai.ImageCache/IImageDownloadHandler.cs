using UnityEngine;

namespace Sekai.ImageCache
{
	public interface IImageDownloadHandler
	{
		global::UnityEngine.Texture2D ResultTex2D { get; }

		void DownloadImageAsTexture2D(ImageDownloadRequestParameter request);

		void UnloadAsset();
	}
}
