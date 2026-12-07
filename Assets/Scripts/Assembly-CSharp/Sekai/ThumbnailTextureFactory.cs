using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;
using CP;
using UnityEngine;
using UnityEngine.Networking;

namespace Sekai
{
	public class ThumbnailTextureFactory
	{
		public static global::System.Collections.IEnumerator GetCacheOrDownloadThumbnailTexture(string cacheDirectoryPath, string imagePath, string accessUrlPrefix, global::System.Action<global::UnityEngine.Texture2D> callback)
		{
			string filePath = cacheDirectoryPath + "/" + imagePath;
			string path = filePath;
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::System.IO.Path).TypeHandle);
			string directoryName = global::System.IO.Path.GetDirectoryName(path);
			if (!global::System.IO.Directory.Exists(directoryName))
			{
				global::System.IO.Directory.CreateDirectory(directoryName);
			}
			global::UnityEngine.Texture2D texture = null;
			if (global::System.IO.File.Exists(filePath))
			{
				byte[] data = global::System.IO.File.ReadAllBytes(filePath);
				texture = new global::UnityEngine.Texture2D(1, 1);
				texture.LoadImage(data);
				texture.Apply();
			}
			else
			{
				global::System.Collections.Generic.Dictionary<string, string> dictionary = new global::System.Collections.Generic.Dictionary<string, string>();
				dictionary.Add("Cookie", global::CP.SingletonMonoBehaviour<global::Sekai.UserAccountManager>.Instance.SignedCookieSignature);
				using global::CP.UnityWebRequestClient client = new global::CP.UnityWebRequestClient();
				string sekaiGameAPIDomain = EnvironmentConfig.SekaiGameAPIDomain;
				global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::System.IO.Path).TypeHandle);
				client.SetUpRequest(global::System.IO.Path.Combine(sekaiGameAPIDomain, accessUrlPrefix, imagePath), "GET", null, new global::UnityEngine.Networking.DownloadHandlerTexture(), dictionary);
				client.SendRequest();
				yield return client.WaitForResponse();
				global::CP.UnityWebRequestClient unityWebRequestClient = client;
				global::CP.HttpResult resultInfo = unityWebRequestClient.ResultInfo;
				if (resultInfo.HttpStatus == global::CP.HttpResult.Status.Success)
				{
					texture = unityWebRequestClient.ResponseTexture;
				}
				else
				{
					global::CP.LogUtility.LogError($"Download image failed because of [{resultInfo.StatusCode}]: {client.ResultInfo.ErrorMessage}");
				}
				if (texture == null)
				{
					global::CP.LogUtility.LogError("Download image failed because of texture is null.");
					yield break;
				}
				global::UnityEngine.WaitForEndOfFrame waitForEndOfFrame = new global::UnityEngine.WaitForEndOfFrame();
				global::UnityEngine.Texture2D saveBuffer = new global::UnityEngine.Texture2D(texture.width, texture.height);
				saveBuffer.SetPixels32(texture.GetPixels32());
				saveBuffer.Apply();
				yield return waitForEndOfFrame;
				global::System.IO.File.WriteAllBytes(filePath, saveBuffer.EncodeToPNG());
				yield return waitForEndOfFrame;
				UnityEngine.Object.DestroyImmediate(saveBuffer);
				yield return waitForEndOfFrame;
			}
			callback(texture);
		}
	}
}
