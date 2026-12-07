using System;
using CP;
using Sekai.ImageCache;
using UnityEngine;

namespace Sekai.UI
{
	public class UIRawImageDownloader : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private CustomRawImage targetRawImage;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject loadingObject;

		private global::Sekai.ImageCache.ImageDownloadRequestParameter request;

		private global::System.Action<global::Sekai.ImageCache.ImageDownloadResult, global::Sekai.ImageCache.ImageDownloadRequestParameter> customOnDidLoadAction;

		public void Load(string fileName, int tryCount = 2, global::System.Action<global::Sekai.ImageCache.ImageDownloadResult, global::Sekai.ImageCache.ImageDownloadRequestParameter> callback = null)
		{
			global::Sekai.ImageCache.ImageDownloadRequestParameter imageDownloadRequestParameter = request;
			if (imageDownloadRequestParameter == null || !imageDownloadRequestParameter.AssetName.Equals(fileName))
			{
				customOnDidLoadAction = callback;
				request = new global::Sekai.ImageCache.ImageDownloadRequestParameter(fileName, tryCount, OnDidLoad);
			}
			if (loadingObject != null)
			{
				loadingObject.SetActive(value: true);
			}
			global::CP.SingletonMonoBehaviour<global::Sekai.ImageCache.ImageDownloaderManager>.Instance.RequestDownload(request);
		}

		private void OnDidLoad(global::Sekai.ImageCache.ImageDownloadResult result)
		{
			if (result.Status == global::Sekai.ImageCache.ImageDownloadResult.ResultStatus.Success)
			{
				OnSuccess(result);
			}
			request = result.RequestParameter;
			global::System.Action<global::Sekai.ImageCache.ImageDownloadResult, global::Sekai.ImageCache.ImageDownloadRequestParameter> action = customOnDidLoadAction;
			if (action != null)
			{
				action(result, request);
			}
			else
			{
				DefaultErrorHandling(result);
			}
		}

		private void DefaultErrorHandling(global::Sekai.ImageCache.ImageDownloadResult result)
		{
			if (result.Status != global::Sekai.ImageCache.ImageDownloadResult.ResultStatus.Success)
			{
				global::Sekai.ImageCache.ImageDownloadRequestParameter requestParameter = result.RequestParameter;
				if ((uint)requestParameter.RemainRequestTimes >> 31 << 31 == 0)
				{
					requestParameter.HandlerMode = global::Sekai.ImageCache.ImageDownloadRequestParameter.HandlerCreateMode.Server;
					global::Sekai.ImageCache.ImageDownloadRequestParameter imageDownloadRequestParameter = request;
					Load(imageDownloadRequestParameter.AssetName, imageDownloadRequestParameter.RemainRequestTimes);
				}
			}
		}

		public void SetTargetGraphicEnable(bool enable)
		{
			targetRawImage.gameObject.SetActive(enable);
		}

		private void OnSuccess(global::Sekai.ImageCache.ImageDownloadResult result)
		{
			if (targetRawImage != null)
			{
				targetRawImage.texture = result.DownloadedTex2D;
			}
			if (loadingObject != null)
			{
				loadingObject.SetActive(value: false);
			}
		}
	}
}
