using System;
using System.Collections.Generic;
using System.Threading;
using CP;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace Sekai.ImageCache
{
	public class ImageDownloaderManager : global::CP.SingletonMonoBehaviour<global::Sekai.ImageCache.ImageDownloaderManager>, IRegisterHandler
	{
		private readonly global::System.Collections.Generic.Dictionary<string, global::Sekai.ImageCache.IImageDownloadHandler> downloadHandlers = new global::System.Collections.Generic.Dictionary<string, global::Sekai.ImageCache.IImageDownloadHandler>();

		private ImageCacheMetaInfos imageCacheMetaInfos = new ImageCacheMetaInfos();

		public override void OnInitialize()
		{
			imageCacheMetaInfos.Load();
			DeleteExpiredCache();
			InitializeConfig();
		}

		public void RequestDownload(ImageDownloadRequestParameter request)
		{
			if (TryGetDownloadHandler(request, out var handler))
			{
				handler.DownloadImageAsTexture2D(request);
			}
			else
			{
				CreateDownloadHandler(request).DownloadImageAsTexture2D(request);
			}
		}

		private IImageDownloadHandler CreateDownloadHandler(ImageDownloadRequestParameter request)
		{
			switch (request.HandlerMode)
			{
			case ImageDownloadRequestParameter.HandlerCreateMode.File:
				return new ImageLoaderOnFile(request.AssetName, this);
			default:
			{
				bool flag = imageCacheMetaInfos.HasCached(request.AssetName);
				string assetName = request.AssetName;
				if (flag)
				{
					return new ImageLoaderOnFile(assetName, this);
				}
				return new ImageLoaderOnServer(assetName, this);
			}
			case ImageDownloadRequestParameter.HandlerCreateMode.Server:
				return new ImageLoaderOnServer(request.AssetName, this);
			}
		}

		private bool TryGetDownloadHandler(ImageDownloadRequestParameter request, out IImageDownloadHandler handler)
		{
			return downloadHandlers.TryGetValue(request.AssetName, out handler);
		}

		public void SaveCache()
		{
			foreach (global::System.Collections.Generic.KeyValuePair<string, global::Sekai.ImageCache.IImageDownloadHandler> downloadHandler in downloadHandlers)
			{
				ImageCacheMeta imageCacheMeta = new ImageCacheMeta();
				imageCacheMeta.AssetName = downloadHandler.Key;
				imageCacheMeta.ExpiredDate = global::System.DateTime.Today.AddDays(30.0);
				bool flag = imageCacheMetaInfos.AddCacheMeta(imageCacheMeta);
				ImageCache imageCache = new ImageCache();
				imageCache.FileName = downloadHandler.Key;
				imageCache.ImageData = downloadHandler.Value.ResultTex2D.EncodeToPNG();
				imageCache.Save();
			}
			imageCacheMetaInfos.Save();
		}

		public async global::Cysharp.Threading.Tasks.UniTask SaveCacheAsync(global::System.Threading.CancellationToken token)
		{
			global::System.Collections.Generic.Dictionary<string, global::Sekai.ImageCache.IImageDownloadHandler>.Enumerator enumerator = downloadHandlers.GetEnumerator();
			try
			{
				while (enumerator.MoveNext())
				{
					string key = ((global::System.Collections.Generic.Dictionary<string, global::Sekai.ImageCache.IImageDownloadHandler>.Enumerator)enumerator).Current.Key;
					IImageDownloadHandler value = ((global::System.Collections.Generic.Dictionary<string, global::Sekai.ImageCache.IImageDownloadHandler>.Enumerator)enumerator).Current.Value;
					ImageCacheMeta imageCacheMeta = new ImageCacheMeta();
					imageCacheMeta.AssetName = key;
					imageCacheMeta.ExpiredDate = global::System.DateTime.Today.AddDays(30.0);
					imageCacheMetaInfos.AddCacheMeta(imageCacheMeta);
					ImageCache imageCache = new ImageCache();
					imageCache.FileName = key;
					imageCache.ImageData = value.ResultTex2D.EncodeToPNG();
					ImageCache imageCache2 = imageCache;
					await global::Cysharp.Threading.Tasks.UniTask.Yield();
					token.ThrowIfCancellationRequested();
					imageCache2.Save();
					await global::Cysharp.Threading.Tasks.UniTask.Yield();
					token.ThrowIfCancellationRequested();
				}
			}
			finally
			{
				enumerator.Dispose();
			}
			imageCacheMetaInfos.Save();
		}

		private void LoadCacheMeta()
		{
			imageCacheMetaInfos.Load();
		}

		private void InitializeConfig()
		{
			ImageLoaderOnServer.UrlAppendPath = null;
		}

		public void DeleteExpiredCache(global::System.Func<global::Sekai.ImageCache.ImageCacheMeta, bool> predict = null)
		{
			ImageCacheMetaInfos imageCacheMetaInfos = new ImageCacheMetaInfos();
			imageCacheMetaInfos.Metas = new global::System.Collections.Generic.Dictionary<string, global::Sekai.ImageCache.ImageCacheMeta>();
			foreach (global::System.Collections.Generic.KeyValuePair<string, global::Sekai.ImageCache.ImageCacheMeta> meta in this.imageCacheMetaInfos.Metas)
			{
				if (predict != null)
				{
					if (predict(meta.Value))
					{
						ImageCache imageCache = new ImageCache();
						imageCache.FileName = meta.Value.AssetName;
						imageCache.ImageData = null;
						imageCache.Delete();
					}
					else
					{
						imageCacheMetaInfos.Metas[meta.Key] = meta.Value;
					}
				}
				else if (meta.Value.HasExpired())
				{
					ImageCache imageCache2 = new ImageCache();
					imageCache2.FileName = meta.Value.AssetName;
					imageCache2.ImageData = null;
					imageCache2.Delete();
				}
				else
				{
					imageCacheMetaInfos.Metas[meta.Key] = meta.Value;
				}
			}
			this.imageCacheMetaInfos = imageCacheMetaInfos;
			this.imageCacheMetaInfos.Save();
		}

		public void RegisterHandler(string assetName, IImageDownloadHandler handler)
		{
			downloadHandlers[assetName] = handler;
		}
	}
}
