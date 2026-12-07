using System.Collections;
using System.Collections.Generic;
using CP;
using UnityEngine;
using UnityEngine.Networking;

namespace Sekai.ImageCache
{
	public class ImageLoaderOnServer : BaseImageLoader, IImageDownloadHandler
	{
		private readonly string fileName;

		private readonly IRegisterHandler registerHandler;

		public static string UrlAppendPath = string.Empty;

		public global::UnityEngine.Texture2D ResultTex2D => CachedTexture2D;

		public ImageLoaderOnServer(string assetName, IRegisterHandler register)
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
			}
			else
			{
				global::Sekai.ScreenManager.Instance.StartCoroutineInExternal(DownloadCoroutine(request));
			}
		}

		private global::System.Collections.IEnumerator DownloadCoroutine(ImageDownloadRequestParameter request)
		{
			if (global::UnityEngine.Application.internetReachability != global::UnityEngine.NetworkReachability.NotReachable)
			{
				global::System.Collections.Generic.Dictionary<string, string> dictionary = new global::System.Collections.Generic.Dictionary<string, string>();
				dictionary.Add("Cookie", global::CP.SingletonMonoBehaviour<global::Sekai.UserAccountManager>.Instance.SignedCookieSignature);
				global::CP.UnityWebRequestClient client = new global::CP.UnityWebRequestClient();
				client.SetUpRequest(BuildAccessUrl(), "GET", null, new global::UnityEngine.Networking.DownloadHandlerTexture(), dictionary);
				client.SendRequest();
				yield return client.WaitForResponse();
				global::CP.UnityWebRequestClient unityWebRequestClient = client;
				global::CP.HttpResult resultInfo = unityWebRequestClient.ResultInfo;
				if (resultInfo.HttpStatus == global::CP.HttpResult.Status.Success)
				{
					OnSuccess(request, unityWebRequestClient);
					yield return null;
				}
				else
				{
					global::CP.LogUtility.LogError($"Download image failed because of [{resultInfo.StatusCode}]: {client.ResultInfo.ErrorMessage}");
					OnError(request, client);
					yield return null;
				}
			}
			else
			{
				ImageDownloadResult obj = new ImageDownloadResult(null, request, ImageDownloadResult.ResultStatus.ConnectionFailed);
				request.OnDidLoad(obj);
			}
		}

		private void OnSuccess(ImageDownloadRequestParameter request, global::CP.UnityWebRequestClient client)
		{
			registerHandler.RegisterHandler(fileName, this);
			CachedTexture2D = client.ResponseTexture;
			ImageDownloadResult obj = new ImageDownloadResult(CachedTexture2D, request, ImageDownloadResult.ResultStatus.Success);
			request.OnDidLoad(obj);
		}

		private void OnError(ImageDownloadRequestParameter request, global::CP.UnityWebRequestClient client)
		{
			global::CP.HttpResult.Status httpStatus = client.ResultInfo.HttpStatus;
			ImageDownloadResult obj = new ImageDownloadResult(null, request, ((uint)httpStatus > 10u) ? ImageDownloadResult.ResultStatus.InvalidOperation : (((((((uint)(1 << (int)httpStatus) >> 4) & 1) << 4) | ((((uint)(1 << (int)httpStatus) >> 6) & 7) << 6)) == 0) ? ImageDownloadResult.ResultStatus.InvalidOperation : ImageDownloadResult.ResultStatus.ConnectionFailed));
			global::CP.LogUtility.LogError("Download image failed. Destination url is " + BuildAccessUrl());
			request.OnDidLoad(obj);
		}

		public void UnloadAsset()
		{
			CachedTexture2D = null;
		}

		private string BuildAccessUrl()
		{
			if (string.IsNullOrEmpty(UrlAppendPath))
			{
				UrlAppendPath = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterConfigToString("information_image_path");
			}
			string[] array = new string[5]
			{
				global::Sekai.EnvironmentConfig.SekaiWebDomain,
				UrlAppendPath,
				"/",
				null,
				null
			};
			int num = array.Length;
			array[3] = fileName;
			array[4] = ".png";
			return string.Concat(array);
		}
	}
}
