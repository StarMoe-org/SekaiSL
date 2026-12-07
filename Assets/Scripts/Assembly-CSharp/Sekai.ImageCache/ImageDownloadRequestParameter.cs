using System;

namespace Sekai.ImageCache
{
	public class ImageDownloadRequestParameter
	{
		public enum HandlerCreateMode
		{
			Automatic,
			File,
			Server
		}

		public readonly string AssetName;

		public global::System.Action<global::Sekai.ImageCache.ImageDownloadResult> OnDidLoad;

		public HandlerCreateMode HandlerMode;

		public int RemainRequestTimes;

		public ImageDownloadRequestParameter(string assetName, int remainRequestTimes, global::System.Action<global::Sekai.ImageCache.ImageDownloadResult> onDidLoad, HandlerCreateMode handlerMode = HandlerCreateMode.Automatic)
		{
			AssetName = assetName;
			OnDidLoad = onDidLoad;
			RemainRequestTimes = remainRequestTimes;
			HandlerMode = handlerMode;
		}
	}
}
