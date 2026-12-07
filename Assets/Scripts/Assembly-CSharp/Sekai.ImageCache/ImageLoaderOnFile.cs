using UnityEngine;

namespace Sekai.ImageCache
{
	public class ImageLoaderOnFile : BaseImageLoader, IImageDownloadHandler
	{
		private readonly string fileName;

		private readonly IRegisterHandler registerHandler;

		public global::UnityEngine.Texture2D ResultTex2D => CachedTexture2D;

		public ImageLoaderOnFile(string assetName, IRegisterHandler register)
		{
			fileName = assetName;
			registerHandler = register;
		}

		public void DownloadImageAsTexture2D(ImageDownloadRequestParameter request)
		{
			if (OnMemory)
			{
				ImageDownloadResult obj = new ImageDownloadResult(CachedTexture2D, request, ImageDownloadResult.ResultStatus.Success);
				request.OnDidLoad(obj);
				return;
			}
			CachedTexture2D = global::Sekai.PersistentDataUtility.LoadSpecifiedFile<ImageCache>("ImageCache", fileName)?.ConvertToTex2D();
			if (CachedTexture2D == null)
			{
				OnError(request);
			}
			else
			{
				OnSuccess(request);
			}
		}

		private void OnSuccess(ImageDownloadRequestParameter request)
		{
			registerHandler.RegisterHandler(fileName, this);
			ImageDownloadResult obj = new ImageDownloadResult(CachedTexture2D, request, ImageDownloadResult.ResultStatus.Success);
			request.OnDidLoad(obj);
		}

		private void OnError(ImageDownloadRequestParameter request)
		{
			ImageDownloadResult obj = new ImageDownloadResult(null, request, ImageDownloadResult.ResultStatus.CacheNotExist);
			request.OnDidLoad(obj);
		}

		public void UnloadAsset()
		{
			CachedTexture2D = null;
		}
	}
}
