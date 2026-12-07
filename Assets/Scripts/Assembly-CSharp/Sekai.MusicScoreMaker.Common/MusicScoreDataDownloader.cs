using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using CP;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using JetBrains.Annotations;
using Sekai.MusicScoreMaker.Ingame.Models;
using Sekai.MusicScoreMaker.Ingame.Utilities;
using UnityEngine;
using UnityEngine.Networking;

namespace Sekai.MusicScoreMaker.Common
{
	public sealed class MusicScoreDataDownloader
	{
		public enum DownloadType
		{
			Default,
			Preview
		}

		[StructLayout((LayoutKind)3)]
		[global::System.Runtime.CompilerServices.CompilerGeneratedAttribute]
		private struct _003CDownloadGZipCompressedBase64Async_003Ed__6 : global::System.Runtime.CompilerServices.IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public global::Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskMethodBuilder<string> _003C_003Et__builder;

			public MusicScoreDataDownloader _003C_003E4__this;

			public global::System.Threading.CancellationToken token;

			internal global::CP.UnityWebRequestClient _003Cclient_003E5__2;

			internal global::Cysharp.Threading.Tasks.UniTask<global::Sekai.AssetManager.BundleElement>.Awaiter _003C_003Eu__1;

			internal global::Cysharp.Threading.Tasks.UniTask.Awaiter _003C_003Eu__2;

			public void MoveNext()
			{
				global::Sekai.AssetBundleLoader assetBundleLoader = default;
				global::System.Collections.Generic.Dictionary<string, string> headers = default;
				string text = default;
				global::CP.UnityWebRequestClient unityWebRequestClient = default;
				global::Cysharp.Threading.Tasks.UniTask.Awaiter awaiter5 = default;
				bool flag4 = default;
				bool flag2 = default;
				bool flag3;
				string result;
				global::System.Exception exception;
				try
				{
					int num = _003C_003E1__state;
					MusicScoreDataDownloader musicScoreDataDownloader = _003C_003E4__this;
					global::Cysharp.Threading.Tasks.UniTask<global::Sekai.AssetManager.BundleElement>.Awaiter awaiter;
					bool flag;
					if (num == 0)
					{
						awaiter = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						_003C_003E1__state = -1;
						flag = true;
						goto IL_0939;
					}
					if (num == 1)
					{
						goto IL_07c7;
					}
					if (musicScoreDataDownloader._isOfficial)
					{
						global::Cysharp.Threading.Tasks.UniTask<global::Sekai.AssetManager.BundleElement> task = global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.DownloadAssetBundleAsync(global::Sekai.AssetBundleNames.GetOfficialMusicScoreAssetBundleName(musicScoreDataDownloader._path), showDLIndicator: true, token);
						if (task.Status != global::Cysharp.Threading.Tasks.UniTaskStatus.Pending)
						{
							global::Cysharp.Threading.Tasks.UniTask<global::Sekai.AssetManager.BundleElement>.Awaiter awaiter2 = new global::Cysharp.Threading.Tasks.UniTask<global::Sekai.AssetManager.BundleElement>.Awaiter(in task);
							flag = (uint)num >> 31 != 0;
							awaiter = awaiter2;
							goto IL_0939;
						}
						_003C_003E1__state = 0;
						_003C_003Eu__1 = new global::Cysharp.Threading.Tasks.UniTask<global::Sekai.AssetManager.BundleElement>.Awaiter(in task);
						global::Cysharp.Threading.Tasks.UniTask<global::Sekai.AssetManager.BundleElement>.Awaiter awaiter3 = new global::Cysharp.Threading.Tasks.UniTask<global::Sekai.AssetManager.BundleElement>.Awaiter(in task);
						_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter3, ref this);
						return;
					}
					text = musicScoreDataDownloader.BuildAccessUrl();
					headers = default;
					unityWebRequestClient = default;
					int num2;
					if (!string.IsNullOrEmpty(text))
					{
						headers = new global::System.Collections.Generic.Dictionary<string, string> { 
						{
							"Cookie",
							global::CP.SingletonMonoBehaviour<global::Sekai.UserAccountManager>.Instance.SignedCookieSignature
						} };
						_003Cclient_003E5__2 = new global::CP.UnityWebRequestClient();
						if (num == 1)
						{
							goto IL_07c7;
						}
						unityWebRequestClient = _003Cclient_003E5__2;
						num2 = 0;
						goto IL_02d6;
					}
					goto end_IL_0006;
					IL_0808:
					global::System.Exception ex;
					if (!flag2)
					{
						ex = null;
						flag3 = false;
						goto IL_08e8;
					}
					ex = null;
					flag3 = false;
					goto IL_08ab;
					IL_02d6:
					try
					{
						switch (num2)
						{
						default:
						{
							flag4 = (uint)num >> 31 != 0;
							flag4 = (uint)num >> 31 != 0;
							global::UnityEngine.Networking.DownloadHandlerBuffer downloadHandler = new global::UnityEngine.Networking.DownloadHandlerBuffer();
							flag4 = (uint)num >> 31 != 0;
							flag4 = (uint)num >> 31 != 0;
							unityWebRequestClient.SetUpRequest(text, "GET", null, downloadHandler, headers);
							global::CP.UnityWebRequestClient unityWebRequestClient2 = _003Cclient_003E5__2;
							flag4 = (uint)num >> 31 != 0;
							flag4 = (uint)num >> 31 != 0;
							unityWebRequestClient2.SendRequest();
							global::CP.UnityWebRequestClient unityWebRequestClient3 = _003Cclient_003E5__2;
							flag4 = (uint)num >> 31 != 0;
							flag4 = (uint)num >> 31 != 0;
							global::System.Collections.IEnumerator enumerator = unityWebRequestClient3.WaitForResponse();
							global::System.Threading.CancellationToken cancellationToken = token;
							flag4 = (uint)num >> 31 != 0;
							global::Cysharp.Threading.Tasks.UniTask task2 = enumerator.ToUniTask(global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, cancellationToken);
							flag4 = (uint)num >> 31 != 0;
							if (task2.Status != global::Cysharp.Threading.Tasks.UniTaskStatus.Pending)
							{
								global::Cysharp.Threading.Tasks.UniTask.Awaiter awaiter4 = new global::Cysharp.Threading.Tasks.UniTask.Awaiter(in task2);
								flag2 = (uint)num >> 31 != 0;
								awaiter5 = awaiter4;
								break;
							}
							_003C_003E1__state = 1;
							_003C_003Eu__2 = new global::Cysharp.Threading.Tasks.UniTask.Awaiter(in task2);
							flag4 = false;
							global::Cysharp.Threading.Tasks.UniTask.Awaiter awaiter6 = new global::Cysharp.Threading.Tasks.UniTask.Awaiter(in task2);
							flag4 = false;
							_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter6, ref this);
							return;
						}
						case 1:
							break;
						}
						flag4 = flag2;
						awaiter5.GetResult();
						global::CP.UnityWebRequestClient unityWebRequestClient4 = _003Cclient_003E5__2;
						flag4 = flag2;
						global::CP.HttpResult resultInfo = unityWebRequestClient4.ResultInfo;
						flag4 = flag2;
						if (resultInfo.HttpStatus == global::CP.HttpResult.Status.Success)
						{
							flag4 = flag2;
							result = unityWebRequestClient4.ResponseText;
							goto IL_0808;
						}
						int statusCode = resultInfo.StatusCode;
						flag4 = flag2;
						object arg = statusCode;
						global::CP.UnityWebRequestClient unityWebRequestClient5 = _003Cclient_003E5__2;
						flag4 = flag2;
						global::CP.HttpResult resultInfo2 = unityWebRequestClient5.ResultInfo;
						flag4 = flag2;
						string errorMessage = resultInfo2.ErrorMessage;
						flag4 = flag2;
						string formatMessage = $"Download string failed because of [{arg}]: {errorMessage}";
						object[] args = global::System.Array.Empty<object>();
						flag4 = flag2;
						global::CP.LogUtility.LogError(formatMessage, args);
					}
					catch (global::System.Exception ex2)
					{
						ex = ex2;
						if (!flag4)
						{
							flag3 = true;
							result = null;
							goto IL_08e8;
						}
						flag3 = true;
						result = null;
						goto IL_08ab;
					}
					result = string.Empty;
					if (flag2)
					{
						ex = null;
						flag3 = false;
						goto IL_08ab;
					}
					ex = null;
					flag3 = false;
					goto IL_08e8;
					IL_0c09:
					global::System.Exception ex3;
					if (flag)
					{
						ex3 = null;
						goto IL_0c47;
					}
					ex3 = null;
					IL_0c81:
					if (ex3 == null)
					{
						goto IL_0d53;
					}
					throw ex3;
					IL_07c7:
					global::Cysharp.Threading.Tasks.UniTask.Awaiter awaiter7 = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					_003C_003E1__state = -1;
					awaiter5 = awaiter7;
					flag2 = true;
					num2 = 1;
					goto IL_02d6;
					IL_0c47:
					global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.DisposeImmediate(assetBundleLoader.BundleName);
					goto IL_0c81;
					IL_08e8:
					if (ex == null)
					{
						goto IL_0ce8;
					}
					throw ex;
					IL_08ab:
					((global::System.IDisposable)_003Cclient_003E5__2)?.Dispose();
					goto IL_08e8;
					IL_0939:
					if (awaiter.GetResult() != null)
					{
						assetBundleLoader = global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.LoadAssetBundle(global::Sekai.AssetBundleNames.GetOfficialMusicScoreAssetBundleName(musicScoreDataDownloader._path));
						if (assetBundleLoader != null)
						{
							try
							{
								DownloadType downloadType = musicScoreDataDownloader._downloadType;
								global::UnityEngine.TextAsset textAsset = assetBundleLoader.LoadResource<global::UnityEngine.TextAsset>(downloadType switch
								{
									DownloadType.Preview => "preview", 
									DownloadType.Default => "full", 
									_ => throw new global::System.ArgumentOutOfRangeException("_downloadType", downloadType, $"Unsupported DownloadType: {musicScoreDataDownloader._downloadType}"), 
								});
								if (!(textAsset == null))
								{
									result = textAsset.text;
									goto IL_0c09;
								}
							}
							catch (global::System.Exception ex4)
							{
								ex3 = ex4;
								if (!flag)
								{
									result = null;
									goto IL_0c81;
								}
								result = null;
								goto IL_0c47;
							}
							result = string.Empty;
							if (!flag)
							{
								ex3 = null;
								goto IL_0c81;
							}
							ex3 = null;
							goto IL_0c47;
						}
					}
					end_IL_0006:;
				}
				catch (global::System.Exception ex5)
				{
					exception = ex5;
					goto IL_0d11;
				}
				result = string.Empty;
				goto IL_0d53;
				IL_0d11:
				_003C_003E1__state = -2;
				_003Cclient_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
				IL_0ce8:
				if (flag3)
				{
					exception = null;
					goto IL_0d11;
				}
				IL_0d53:
				_003C_003E1__state = -2;
				_003Cclient_003E5__2 = null;
				_003C_003Et__builder.SetResult(result);
			}

			[global::System.Diagnostics.DebuggerHiddenAttribute]
			public void SetStateMachine(global::System.Runtime.CompilerServices.IAsyncStateMachine stateMachine)
			{
				_003C_003Et__builder.SetStateMachine(stateMachine);
			}
		}

		private readonly DownloadType _downloadType;

		private readonly string _path;

		private readonly bool _isOfficial;

		public MusicScoreDataDownloader(DownloadType downloadType, bool isOfficial, string path)
		{
			if (!string.IsNullOrEmpty(path))
			{
				_path = path;
				_downloadType = downloadType;
				_isOfficial = isOfficial;
				return;
			}
			throw new global::System.ArgumentException("path is null or empty");
		}

		[global::JetBrains.Annotations.ItemCanBeNullAttribute]
		public async global::Cysharp.Threading.Tasks.UniTask<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerData> ExecuteAsync(global::System.Threading.CancellationToken token)
		{
			global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerData musicScoreMakerData;
			try
			{
				musicScoreMakerData = global::Sekai.MusicScoreMaker.Ingame.Utilities.DeepCopyHelper.FromJson<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerData>(GZipJsonHelper.DecompressStringToJson(await DownloadGZipCompressedBase64Async(token)));
				if (musicScoreMakerData == null)
				{
					musicScoreMakerData = null;
				}
				else
				{
					musicScoreMakerData.MigrateToCurrentVersion();
					musicScoreMakerData.InitializeIdCount();
				}
			}
			catch (global::System.Exception ex)
			{
				if (((!(ex is global::System.OperationCanceledException)) ? 8 : 7) != 8)
				{
					throw;
				}
				global::CP.LogUtility.LogException(ex);
				musicScoreMakerData = null;
			}
			return musicScoreMakerData;
		}

		[global::System.Runtime.CompilerServices.AsyncStateMachineAttribute(typeof(_003CDownloadGZipCompressedBase64Async_003Ed__6))]
		private global::Cysharp.Threading.Tasks.UniTask<string> DownloadGZipCompressedBase64Async(global::System.Threading.CancellationToken token)
		{
			_003CDownloadGZipCompressedBase64Async_003Ed__6 obj = new _003CDownloadGZipCompressedBase64Async_003Ed__6
			{
				_003C_003E1__state = -1,
				_003C_003E4__this = this,
				token = token
			};
			obj.MoveNext();
			return ((global::Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskMethodBuilder<string>)obj._003C_003Et__builder).Task;
		}

		private string BuildAccessUrl()
		{
			DownloadType downloadType = _downloadType;
			global::Sekai.MasterDataManager instance;
			string key;
			switch (downloadType)
			{
			case DownloadType.Default:
				instance = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance;
				key = "custom_music_score_s3_path_prefix";
				break;
			default:
				throw new global::System.ArgumentOutOfRangeException("_downloadType", downloadType, null);
			case DownloadType.Preview:
				instance = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance;
				key = "custom_music_score_preview_s3_path_prefix";
				break;
			}
			return global::System.IO.Path.Combine(path2: instance.GetMasterConfigToString(key), path1: global::Sekai.EnvironmentConfig.SekaiGameAPIDomain, path3: _path);
		}
	}
}
