using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using CP;
using Cysharp.Threading.Tasks;
using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.Networking;

namespace Sekai
{
	public sealed class ThumbnailTextureLoader
	{
		private readonly string _thumbnailPathPrefix;

		private readonly string _thumbnailPath;

		public ThumbnailTextureLoader(string thumbnailPathPrefix, string thumbnailPath)
		{
			string message;
			if (!string.IsNullOrEmpty(thumbnailPathPrefix))
			{
				if (!string.IsNullOrEmpty(thumbnailPath))
				{
					_thumbnailPathPrefix = thumbnailPathPrefix;
					_thumbnailPath = thumbnailPath;
					return;
				}
				message = "thumbnailPath is null or empty";
			}
			else
			{
				message = "thumbnailPathPrefix is null or empty";
			}
			throw new global::System.ArgumentException(message);
		}

		[global::JetBrains.Annotations.ItemCanBeNullAttribute]
		public async global::Cysharp.Threading.Tasks.UniTask<global::UnityEngine.Texture2D> ExecuteAsync(global::System.Threading.CancellationToken token = default(global::System.Threading.CancellationToken))
		{
			return await DownloadThumbnailTextureAsync(token);
		}

		[global::JetBrains.Annotations.ItemCanBeNullAttribute]
		private async global::Cysharp.Threading.Tasks.UniTask<global::UnityEngine.Texture2D> DownloadThumbnailTextureAsync(global::System.Threading.CancellationToken token)
		{
			string text = BuildThumbnailAccessUrl();
			global::UnityEngine.Texture2D result;
			if (!string.IsNullOrEmpty(text))
			{
				global::System.Collections.Generic.Dictionary<string, string> dictionary = new global::System.Collections.Generic.Dictionary<string, string>();
				dictionary.Add("Cookie", global::CP.SingletonMonoBehaviour<global::Sekai.UserAccountManager>.Instance.SignedCookieSignature);
				global::CP.UnityWebRequestClient client = new global::CP.UnityWebRequestClient();
				global::CP.UnityWebRequestClient unityWebRequestClient = client;
				try
				{
					unityWebRequestClient.SetUpRequest(text, "GET", null, new global::UnityEngine.Networking.DownloadHandlerTexture(), dictionary);
					client.SendRequest();
					await client.WaitForResponse().ToUniTask(global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, token);
					global::CP.UnityWebRequestClient unityWebRequestClient2 = client;
					global::CP.HttpResult resultInfo = unityWebRequestClient2.ResultInfo;
					if (resultInfo.HttpStatus == global::CP.HttpResult.Status.Success)
					{
						result = unityWebRequestClient2.ResponseTexture;
					}
					else
					{
						global::CP.LogUtility.LogError($"Download image failed because of [{resultInfo.StatusCode}]: {client.ResultInfo.ErrorMessage}");
						result = null;
					}
				}
				finally
				{
					((global::System.IDisposable)client)?.Dispose();
				}
			}
			else
			{
				result = null;
			}
			return result;
		}

		private string BuildThumbnailAccessUrl()
		{
			return global::System.IO.Path.Combine(EnvironmentConfig.SekaiGameAPIDomain, _thumbnailPathPrefix, _thumbnailPath);
		}
	}
}
