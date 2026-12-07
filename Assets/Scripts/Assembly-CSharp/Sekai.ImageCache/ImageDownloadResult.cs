using UnityEngine;

namespace Sekai.ImageCache
{
	public class ImageDownloadResult
	{
		public enum ResultStatus
		{
			Success,
			CacheNotExist,
			ImageNotFound,
			ConnectionFailed,
			InvalidOperation
		}

		public global::UnityEngine.Texture2D DownloadedTex2D;

		public readonly ImageDownloadRequestParameter RequestParameter;

		public readonly ResultStatus Status;

		public ImageDownloadResult(global::UnityEngine.Texture2D tex2D, ImageDownloadRequestParameter request, ResultStatus status)
		{
			request.RemainRequestTimes += -1;
			DownloadedTex2D = tex2D;
			RequestParameter = request;
			Status = status;
		}
	}
}
