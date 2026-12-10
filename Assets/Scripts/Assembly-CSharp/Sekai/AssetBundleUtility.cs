using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using CP;
using Coffee.UIExtensions;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using JetBrains.Annotations;
using Sekai.Mysekai;
using UnityEngine;
using UnityEngine.UI;

namespace Sekai
{
	public static class AssetBundleUtility
	{
		[global::System.Runtime.CompilerServices.CompilerGeneratedAttribute]
		internal sealed class _003C_003Ec__DisplayClass14_0<T> where T : UnityEngine.Object
		{
			public string bundleName;

			public AssetManager.BundleElementLoadStatus dlStatus;

			public bool isFinished;

			public global::System.Threading.CancellationToken ct;

			internal bool _003CLoadOrDownloadAsset_Old_003Eb__0()
			{
				return !bandleNameList.Contains(bundleName);
			}

			internal void _003CLoadOrDownloadAsset_Old_003Eb__1(AssetManager.BundleElement bundleElement)
			{
				dlStatus = bundleElement.LoadStatus;
				isFinished = true;
				if (ct.IsCancellationRequested)
				{
					RemoveDownloadBundleName(bundleName);
				}
			}

			internal bool _003CLoadOrDownloadAsset_Old_003Eb__2()
			{
				return isFinished;
			}
		}

		[global::System.Runtime.CompilerServices.CompilerGeneratedAttribute]
		internal sealed class _003C_003Ec__DisplayClass19_0
		{
			public string bundleName;

			public AssetManager.BundleElementLoadStatus dlStatus;

			public bool isFinished;

			public global::System.Threading.CancellationToken cancellationToken;

			internal bool _003CLoadOrDownload_Old_003Eb__0()
			{
				return !bandleNameList.Contains(bundleName);
			}

			internal void _003CLoadOrDownload_Old_003Eb__1(AssetManager.BundleElement bundleElement)
			{
				dlStatus = bundleElement.LoadStatus;
				isFinished = true;
				if (cancellationToken.IsCancellationRequested)
				{
					RemoveDownloadBundleName(bundleName);
				}
			}

			internal bool _003CLoadOrDownload_Old_003Eb__2()
			{
				return isFinished;
			}
		}

		[StructLayout((LayoutKind)3)]
		[global::System.Runtime.CompilerServices.CompilerGeneratedAttribute]
		private struct _003CLoadOrDownloadAsset_Old_003Ed__14<T> : global::System.Runtime.CompilerServices.IAsyncStateMachine where T : UnityEngine.Object
		{
			public int _003C_003E1__state;

			public global::Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskMethodBuilder<T> _003C_003Et__builder;

			public string bundleName;

			public global::System.Threading.CancellationToken ct;

			internal _003C_003Ec__DisplayClass14_0<T> _003C_003E8__1;

			public string resourceName;

			public bool disposeAssetBundle;

			internal global::Cysharp.Threading.Tasks.UniTask.Awaiter _003C_003Eu__1;

			public void MoveNext()
			{
				int num7 = default;
				int num6 = default;
				int num8 = default;
				global::Cysharp.Threading.Tasks.UniTask.Awaiter awaiter9 = default;
				global::Cysharp.Threading.Tasks.UniTask.Awaiter awaiter5 = default;
				_003C_003Ec__DisplayClass14_0<T> obj5 = default;
				T result;
				try
				{
					int num = _003C_003E1__state;
					int num2 = default;
					_003C_003Ec__DisplayClass14_0<T> obj3 = default;
					int num3;
					global::Cysharp.Threading.Tasks.UniTask.Awaiter awaiter2 = default;
					int num4 = default;
					if (num != 0)
					{
						if (num == 1)
						{
							goto IL_03cf;
						}
						if (num == 2)
						{
							goto IL_08d4;
						}
						_003C_003E8__1 = new _003C_003Ec__DisplayClass14_0<T>();
						_003C_003E8__1.bundleName = bundleName;
						_003C_003E8__1.ct = ct;
						_003C_003Ec__DisplayClass14_0<T> obj = _003C_003E8__1;
						obj.isFinished = false;
						obj.dlStatus = AssetManager.BundleElementLoadStatus.Ready;
						_003C_003Ec__DisplayClass14_0<T> obj2 = _003C_003E8__1;
						if (!bandleNameList.Contains(obj2.bundleName))
						{
							AddDownloadBundleName(_003C_003E8__1.bundleName);
							num2 = num;
							goto IL_0601;
						}
						obj3 = _003C_003E8__1;
						num3 = 0;
					}
					else
					{
						global::Cysharp.Threading.Tasks.UniTask.Awaiter awaiter = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						_003C_003E1__state = -1;
						awaiter2 = awaiter;
						num4 = -1;
						num3 = 1;
					}
					try
					{
						switch (num3)
						{
						default:
						{
							global::Cysharp.Threading.Tasks.UniTask task = global::Cysharp.Threading.Tasks.UniTask.WaitUntil(obj3._003CLoadOrDownloadAsset_Old_003Eb__0, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, _003C_003E8__1.ct);
							if (task.Status != global::Cysharp.Threading.Tasks.UniTaskStatus.Pending)
							{
								global::Cysharp.Threading.Tasks.UniTask.Awaiter awaiter3 = new global::Cysharp.Threading.Tasks.UniTask.Awaiter(in task);
								num4 = num;
								awaiter2 = awaiter3;
								break;
							}
							_003C_003E1__state = 0;
							_003C_003Eu__1 = new global::Cysharp.Threading.Tasks.UniTask.Awaiter(in task);
							global::Cysharp.Threading.Tasks.UniTask.Awaiter awaiter4 = new global::Cysharp.Threading.Tasks.UniTask.Awaiter(in task);
							_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter4, ref this);
							return;
						}
						case 1:
							break;
						}
						awaiter2.GetResult();
					}
					catch (global::System.Exception ex)
					{
						if (ex is global::System.OperationCanceledException)
						{
							throw new global::System.OperationCanceledException();
						}
						throw ex;
					}
					AddDownloadBundleName(_003C_003E8__1.bundleName);
					_003C_003Ec__DisplayClass14_0<T> obj4 = _003C_003E8__1;
					obj4.isFinished = true;
					obj4.dlStatus = AssetManager.BundleElementLoadStatus.Success;
					int num5 = num4;
					goto IL_08b5;
					IL_0925:
					try
					{
						switch (num6)
						{
						case 1:
						{
							global::Cysharp.Threading.Tasks.UniTask task2 = global::Cysharp.Threading.Tasks.UniTask.WaitUntil(obj5._003CLoadOrDownloadAsset_Old_003Eb__2, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, _003C_003E8__1.ct);
							if (task2.Status != global::Cysharp.Threading.Tasks.UniTaskStatus.Pending)
							{
								awaiter5 = new global::Cysharp.Threading.Tasks.UniTask.Awaiter(in task2);
								break;
							}
							_003C_003E1__state = 2;
							_003C_003Eu__1 = new global::Cysharp.Threading.Tasks.UniTask.Awaiter(in task2);
							global::Cysharp.Threading.Tasks.UniTask.Awaiter awaiter6 = new global::Cysharp.Threading.Tasks.UniTask.Awaiter(in task2);
							_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter6, ref this);
							return;
						}
						}
						awaiter5.GetResult();
					}
					catch (global::System.Exception ex2)
					{
						if (ex2 is global::System.OperationCanceledException)
						{
							RemoveDownloadBundleName(_003C_003E8__1.bundleName);
							throw new global::System.OperationCanceledException();
						}
						throw ex2;
					}
					RemoveDownloadBundleName(_003C_003E8__1.bundleName);
					if (_003C_003E8__1.dlStatus != AssetManager.BundleElementLoadStatus.Error)
					{
						AssetBundleLoader assetBundleLoader = global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.LoadAssetBundle(_003C_003E8__1.bundleName);
						if (assetBundleLoader.ResourceLoadState == AssetLoader.LoadState.Error)
						{
							global::CP.LogUtility.LogError("Assetのロードに失敗しました bundleName:" + _003C_003E8__1.bundleName + " resourceName:" + resourceName);
							result = null;
							goto IL_0df3;
						}
						result = assetBundleLoader.LoadResource<T>(resourceName);
						if (disposeAssetBundle)
						{
							global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.DisposeImmediate(_003C_003E8__1.bundleName);
						}
						goto IL_0df3;
					}
					goto end_IL_0006;
					IL_08d4:
					global::Cysharp.Threading.Tasks.UniTask.Awaiter awaiter7 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					_003C_003E1__state = -1;
					awaiter5 = awaiter7;
					num6 = 0;
					goto IL_0925;
					IL_08b5:
					if (num5 == 2)
					{
						goto IL_08d4;
					}
					obj5 = _003C_003E8__1;
					num6 = 1;
					goto IL_0925;
					IL_0410:
					try
					{
						switch (num7)
						{
						default:
							awaiter9.GetResult();
							num2 = num8;
							break;
						case 1:
						{
							global::Cysharp.Threading.Tasks.UniTask task3 = global::Cysharp.Threading.Tasks.UniTask.Yield(_003C_003E8__1.ct);
							if (task3.Status != global::Cysharp.Threading.Tasks.UniTaskStatus.Pending)
							{
								global::Cysharp.Threading.Tasks.UniTask.Awaiter awaiter8 = new global::Cysharp.Threading.Tasks.UniTask.Awaiter(in task3);
								num8 = num2;
								awaiter9 = awaiter8;
								goto default;
							}
							_003C_003E1__state = 1;
							_003C_003Eu__1 = new global::Cysharp.Threading.Tasks.UniTask.Awaiter(in task3);
							global::Cysharp.Threading.Tasks.UniTask.Awaiter awaiter10 = new global::Cysharp.Threading.Tasks.UniTask.Awaiter(in task3);
							_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter10, ref this);
							return;
						}
						}
					}
					catch (global::System.Exception ex3)
					{
						if (ex3 is global::System.OperationCanceledException)
						{
							RemoveDownloadBundleName(_003C_003E8__1.bundleName);
							throw new global::System.OperationCanceledException();
						}
						throw ex3;
					}
					goto IL_0601;
					IL_03cf:
					global::Cysharp.Threading.Tasks.UniTask.Awaiter awaiter11 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					_003C_003E1__state = -1;
					awaiter9 = awaiter11;
					num8 = -1;
					num7 = 0;
					goto IL_0410;
					IL_0601:
					if (bandleNameList.Count > 7)
					{
						if (num2 == 1)
						{
							goto IL_03cf;
						}
						num7 = 1;
						goto IL_0410;
					}
					if (global::CP.SingletonMonoBehaviour<global::Sekai.AssetBundleManager>.Instance.CheckNeedsDownload(_003C_003E8__1.bundleName))
					{
						AssetManager instance = global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance;
						_003C_003Ec__DisplayClass14_0<T> CS_0024_003C_003E8__locals5 = _003C_003E8__1;
						instance.DownloadAssetBundle(CS_0024_003C_003E8__locals5.bundleName, showDLIndicator: false, (AssetManager.BundleElement bundleElement) =>
						{
							CS_0024_003C_003E8__locals5.dlStatus = bundleElement.LoadStatus;
							CS_0024_003C_003E8__locals5.isFinished = true;
							if (CS_0024_003C_003E8__locals5.ct.IsCancellationRequested)
							{
								RemoveDownloadBundleName(CS_0024_003C_003E8__locals5.bundleName);
							}
						});
						num5 = num2;
					}
					else
					{
						_003C_003Ec__DisplayClass14_0<T> obj6 = _003C_003E8__1;
						obj6.dlStatus = AssetManager.BundleElementLoadStatus.Success;
						obj6.isFinished = true;
						if (!obj6.ct.IsCancellationRequested)
						{
							num5 = num2;
						}
						else
						{
							RemoveDownloadBundleName(_003C_003E8__1.bundleName);
							num5 = num2;
						}
					}
					goto IL_08b5;
					end_IL_0006:;
				}
				catch (global::System.Exception exception)
				{
					_003C_003E1__state = -2;
					_003C_003E8__1 = null;
					_003C_003Et__builder.SetException(exception);
					return;
				}
				result = null;
				IL_0df3:
				_003C_003E1__state = -2;
				_003C_003E8__1 = null;
				_003C_003Et__builder.SetResult(result);
			}

			[global::System.Diagnostics.DebuggerHiddenAttribute]
			public void SetStateMachine(global::System.Runtime.CompilerServices.IAsyncStateMachine stateMachine)
			{
				_003C_003Et__builder.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		[global::System.Runtime.CompilerServices.CompilerGeneratedAttribute]
		private struct _003CLoadOrDownload_Old_003Ed__19 : global::System.Runtime.CompilerServices.IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public global::Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskMethodBuilder<global::Sekai.AssetBundleLoader> _003C_003Et__builder;

			public string bundleName;

			public global::System.Threading.CancellationToken cancellationToken;

			internal _003C_003Ec__DisplayClass19_0 _003C_003E8__1;

			internal global::Cysharp.Threading.Tasks.UniTask.Awaiter _003C_003Eu__1;

			public void MoveNext()
			{
				int num7 = default;
				int num6 = default;
				int num8 = default;
				global::Cysharp.Threading.Tasks.UniTask.Awaiter awaiter9 = default;
				global::Cysharp.Threading.Tasks.UniTask.Awaiter awaiter5 = default;
				_003C_003Ec__DisplayClass19_0 obj5 = default;
				AssetBundleLoader assetBundleLoader;
				try
				{
					int num = _003C_003E1__state;
					int num2 = default;
					_003C_003Ec__DisplayClass19_0 obj3 = default;
					int num3;
					global::Cysharp.Threading.Tasks.UniTask.Awaiter awaiter2 = default;
					int num4 = default;
					if (num != 0)
					{
						if (num == 1)
						{
							goto IL_03c3;
						}
						if (num == 2)
						{
							goto IL_08c8;
						}
						_003C_003E8__1 = new _003C_003Ec__DisplayClass19_0();
						_003C_003E8__1.bundleName = bundleName;
						_003C_003E8__1.cancellationToken = cancellationToken;
						_003C_003Ec__DisplayClass19_0 obj = _003C_003E8__1;
						obj.isFinished = false;
						obj.dlStatus = AssetManager.BundleElementLoadStatus.Ready;
						_003C_003Ec__DisplayClass19_0 obj2 = _003C_003E8__1;
						if (!bandleNameList.Contains(obj2.bundleName))
						{
							AddDownloadBundleName(_003C_003E8__1.bundleName);
							num2 = num;
							goto IL_05fb;
						}
						obj3 = _003C_003E8__1;
						num3 = 0;
					}
					else
					{
						global::Cysharp.Threading.Tasks.UniTask.Awaiter awaiter = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						_003C_003E1__state = -1;
						awaiter2 = awaiter;
						num4 = -1;
						num3 = 1;
					}
					try
					{
						switch (num3)
						{
						default:
						{
							global::Cysharp.Threading.Tasks.UniTask task = global::Cysharp.Threading.Tasks.UniTask.WaitUntil(obj3._003CLoadOrDownload_Old_003Eb__0, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, _003C_003E8__1.cancellationToken);
							if (task.Status != global::Cysharp.Threading.Tasks.UniTaskStatus.Pending)
							{
								global::Cysharp.Threading.Tasks.UniTask.Awaiter awaiter3 = new global::Cysharp.Threading.Tasks.UniTask.Awaiter(in task);
								num4 = num;
								awaiter2 = awaiter3;
								break;
							}
							_003C_003E1__state = 0;
							_003C_003Eu__1 = new global::Cysharp.Threading.Tasks.UniTask.Awaiter(in task);
							global::Cysharp.Threading.Tasks.UniTask.Awaiter awaiter4 = new global::Cysharp.Threading.Tasks.UniTask.Awaiter(in task);
							_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter4, ref this);
							return;
						}
						case 1:
							break;
						}
						awaiter2.GetResult();
					}
					catch (global::System.Exception ex)
					{
						if (ex is global::System.OperationCanceledException)
						{
							throw new global::System.OperationCanceledException();
						}
						throw ex;
					}
					AddDownloadBundleName(_003C_003E8__1.bundleName);
					_003C_003Ec__DisplayClass19_0 obj4 = _003C_003E8__1;
					obj4.isFinished = true;
					obj4.dlStatus = AssetManager.BundleElementLoadStatus.Success;
					int num5 = num4;
					goto IL_08a9;
					IL_0919:
					try
					{
						switch (num6)
						{
						case 1:
						{
							global::Cysharp.Threading.Tasks.UniTask task2 = global::Cysharp.Threading.Tasks.UniTask.WaitUntil(obj5._003CLoadOrDownload_Old_003Eb__2, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, _003C_003E8__1.cancellationToken);
							if (task2.Status != global::Cysharp.Threading.Tasks.UniTaskStatus.Pending)
							{
								awaiter5 = new global::Cysharp.Threading.Tasks.UniTask.Awaiter(in task2);
								break;
							}
							_003C_003E1__state = 2;
							_003C_003Eu__1 = new global::Cysharp.Threading.Tasks.UniTask.Awaiter(in task2);
							global::Cysharp.Threading.Tasks.UniTask.Awaiter awaiter6 = new global::Cysharp.Threading.Tasks.UniTask.Awaiter(in task2);
							_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter6, ref this);
							return;
						}
						}
						awaiter5.GetResult();
					}
					catch (global::System.Exception ex2)
					{
						if (ex2 is global::System.OperationCanceledException)
						{
							RemoveDownloadBundleName(_003C_003E8__1.bundleName);
							throw new global::System.OperationCanceledException();
						}
						throw ex2;
					}
					RemoveDownloadBundleName(_003C_003E8__1.bundleName);
					if (_003C_003E8__1.dlStatus != AssetManager.BundleElementLoadStatus.Error)
					{
						assetBundleLoader = global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.LoadAssetBundle(_003C_003E8__1.bundleName);
						if (assetBundleLoader.ResourceLoadState != AssetLoader.LoadState.Error)
						{
							goto IL_0d29;
						}
						global::CP.LogUtility.LogError("Assetのロードに失敗しました bundleName:" + _003C_003E8__1.bundleName);
						assetBundleLoader = null;
						goto IL_0d29;
					}
					goto end_IL_0006;
					IL_08c8:
					global::Cysharp.Threading.Tasks.UniTask.Awaiter awaiter7 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					_003C_003E1__state = -1;
					awaiter5 = awaiter7;
					num6 = 0;
					goto IL_0919;
					IL_08a9:
					if (num5 == 2)
					{
						goto IL_08c8;
					}
					obj5 = _003C_003E8__1;
					num6 = 1;
					goto IL_0919;
					IL_0404:
					try
					{
						switch (num7)
						{
						default:
							awaiter9.GetResult();
							num2 = num8;
							break;
						case 1:
						{
							global::Cysharp.Threading.Tasks.UniTask task3 = global::Cysharp.Threading.Tasks.UniTask.Yield(_003C_003E8__1.cancellationToken);
							if (task3.Status != global::Cysharp.Threading.Tasks.UniTaskStatus.Pending)
							{
								global::Cysharp.Threading.Tasks.UniTask.Awaiter awaiter8 = new global::Cysharp.Threading.Tasks.UniTask.Awaiter(in task3);
								num8 = num2;
								awaiter9 = awaiter8;
								goto default;
							}
							_003C_003E1__state = 1;
							_003C_003Eu__1 = new global::Cysharp.Threading.Tasks.UniTask.Awaiter(in task3);
							global::Cysharp.Threading.Tasks.UniTask.Awaiter awaiter10 = new global::Cysharp.Threading.Tasks.UniTask.Awaiter(in task3);
							_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter10, ref this);
							return;
						}
						}
					}
					catch (global::System.Exception ex3)
					{
						if (ex3 is global::System.OperationCanceledException)
						{
							RemoveDownloadBundleName(_003C_003E8__1.bundleName);
							throw new global::System.OperationCanceledException();
						}
						throw ex3;
					}
					goto IL_05fb;
					IL_03c3:
					global::Cysharp.Threading.Tasks.UniTask.Awaiter awaiter11 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					_003C_003E1__state = -1;
					awaiter9 = awaiter11;
					num8 = -1;
					num7 = 0;
					goto IL_0404;
					IL_05fb:
					if (bandleNameList.Count > 7)
					{
						if (num2 == 1)
						{
							goto IL_03c3;
						}
						num7 = 1;
						goto IL_0404;
					}
					if (global::CP.SingletonMonoBehaviour<global::Sekai.AssetBundleManager>.Instance.CheckNeedsDownload(_003C_003E8__1.bundleName))
					{
						AssetManager instance = global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance;
						_003C_003Ec__DisplayClass19_0 CS_0024_003C_003E8__locals5 = _003C_003E8__1;
						instance.DownloadAssetBundle(CS_0024_003C_003E8__locals5.bundleName, showDLIndicator: false, (AssetManager.BundleElement bundleElement) =>
						{
							CS_0024_003C_003E8__locals5.dlStatus = bundleElement.LoadStatus;
							CS_0024_003C_003E8__locals5.isFinished = true;
							if (CS_0024_003C_003E8__locals5.cancellationToken.IsCancellationRequested)
							{
								RemoveDownloadBundleName(CS_0024_003C_003E8__locals5.bundleName);
							}
						});
						num5 = num2;
					}
					else
					{
						_003C_003Ec__DisplayClass19_0 obj6 = _003C_003E8__1;
						obj6.isFinished = true;
						obj6.dlStatus = AssetManager.BundleElementLoadStatus.Success;
						if (!obj6.cancellationToken.IsCancellationRequested)
						{
							num5 = num2;
						}
						else
						{
							RemoveDownloadBundleName(_003C_003E8__1.bundleName);
							num5 = num2;
						}
					}
					goto IL_08a9;
					end_IL_0006:;
				}
				catch (global::System.Exception exception)
				{
					_003C_003E1__state = -2;
					_003C_003E8__1 = null;
					_003C_003Et__builder.SetException(exception);
					return;
				}
				assetBundleLoader = null;
				IL_0d29:
				_003C_003E1__state = -2;
				_003C_003E8__1 = null;
				_003C_003Et__builder.SetResult(assetBundleLoader);
			}

			[global::System.Diagnostics.DebuggerHiddenAttribute]
			public void SetStateMachine(global::System.Runtime.CompilerServices.IAsyncStateMachine stateMachine)
			{
				_003C_003Et__builder.SetStateMachine(stateMachine);
			}
		}

		private const int parallelDownloadCount = 8;

		private static readonly global::System.Threading.SemaphoreSlim LoadSemaphore = new global::System.Threading.SemaphoreSlim(8);

		private static global::System.Collections.Generic.HashSet<string> bandleNameList = new global::System.Collections.Generic.HashSet<string>();

		

		public static global::UnityEngine.GameObject LoadGameObject(string bundleName, string resourceName, bool disposeAssetBundle = false)
		{
			global::UnityEngine.GameObject result = global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.LoadAssetBundle(bundleName).LoadResource<global::UnityEngine.GameObject>(resourceName);
			if (disposeAssetBundle)
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.ForceDispose(bundleName);
			}
			return result;
		}

		public static global::UnityEngine.GameObject LoadGameObject(string bundleName, string targetResourceName, string defaultResourceName, bool disposeAssetBundle = false)
		{
			AssetBundleLoader assetBundleLoader = global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.LoadAssetBundle(bundleName);
			global::UnityEngine.GameObject result = assetBundleLoader.LoadResource<global::UnityEngine.GameObject>((!assetBundleLoader.ExistsAsset(targetResourceName)) ? defaultResourceName : targetResourceName);
			if (disposeAssetBundle)
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.ForceDispose(bundleName);
			}
			return result;
		}

		[global::System.Diagnostics.ConditionalAttribute("UNITY_EDITOR")]
		public static void EditorOverrideShader(global::UnityEngine.GameObject obj)
		{
			
			if (!(obj != null))
			{
				return;
			}
			global::UnityEngine.Renderer[] componentsInChildren = obj.GetComponentsInChildren<global::UnityEngine.Renderer>(includeInactive: true);
			if (componentsInChildren.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				global::UnityEngine.Material[] sharedMaterials = componentsInChildren[(nint)num].sharedMaterials;
				if (sharedMaterials.Length >= 1)
				{
					long num3 = 0L;
					while (true)
					{
						bool flag = sharedMaterials[(nint)num3] != null;
						if (num3 + 1L >= sharedMaterials.Length)
						{
							break;
						}
						num3++;
					}
				}
				componentsInChildren[(nint)num].sharedMaterials = sharedMaterials;
				if (num2 + 1 >= componentsInChildren.Length)
				{
					break;
				}
				num = (uint)(num2 + 1);
				num2++;
			}
		}

		[global::System.Diagnostics.ConditionalAttribute("UNITY_EDITOR")]
		public static void EditorOverrideShader(global::UnityEngine.Material material)
		{
			int renderQueue = material.renderQueue;
			material.shader = global::UnityEngine.Shader.Find(material.shader.name);
			material.renderQueue = renderQueue;
		}

		[global::System.Diagnostics.ConditionalAttribute("UNITY_EDITOR")]
		public static void EditorOverrideShaderUI(global::UnityEngine.GameObject obj)
		{
			if (!(obj != null))
			{
				return;
			}
			global::UnityEngine.UI.Graphic[] componentsInChildren = obj.GetComponentsInChildren<global::UnityEngine.UI.Graphic>(includeInactive: true);
			if (componentsInChildren.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				if (componentsInChildren[(nint)num].material != null)
				{
					global::UnityEngine.Material material = componentsInChildren[(nint)num].material;
				}
				if (num2 + 1 >= componentsInChildren.Length)
				{
					break;
				}
				num = (uint)(num2 + 1);
				num2++;
			}
		}

		[global::System.Diagnostics.ConditionalAttribute("UNITY_EDITOR")]
		public static void EditorOverrideShader(global::Coffee.UIExtensions.UIParticle uiParticle)
		{
			foreach (global::UnityEngine.Material item in uiParticle.particles.Select((global::UnityEngine.ParticleSystem x) => x.GetComponent<global::UnityEngine.ParticleSystemRenderer>()).SelectMany((global::UnityEngine.ParticleSystemRenderer x) => x.materials))
			{
			}
		}

		[global::System.Diagnostics.ConditionalAttribute("UNITY_EDITOR")]
		public static void EditorOverrideUIParticleShader(global::UnityEngine.GameObject target)
		{
			if (!(target == null) && target.GetComponentsInChildren<global::Coffee.UIExtensions.UIParticle>(includeInactive: true) == null)
			{
				throw new global::System.NullReferenceException();
			}
		}

		[global::JetBrains.Annotations.ItemCanBeNullAttribute]
		public static async global::Cysharp.Threading.Tasks.UniTask<global::UnityEngine.GameObject> LoadOrDownloadGameObjectAsync(string bundleName, string assetName, bool disposeAssetBundle = false, global::System.Threading.CancellationToken ct = default(global::System.Threading.CancellationToken))
		{
			global::UnityEngine.GameObject result;
			try
			{
				result = await LoadOrDownloadAssetAsync<global::UnityEngine.GameObject>(bundleName, assetName, disposeAssetBundle, ct);
			}
			catch (global::System.Exception exception)
			{
				global::CP.LogUtility.LogException(exception);
				result = null;
			}
			return result;
		}

		[global::System.ObsoleteAttribute("Use LoadOrDownloadGameObjectAsync instead.")]
		public static async global::Cysharp.Threading.Tasks.UniTask<global::UnityEngine.GameObject> LoadOrDownloadGameObject_Old(string bundleName, string resourceName, bool disposeAssetBundle = false)
		{
			return await LoadOrDownloadAsset_Old<global::UnityEngine.GameObject>(bundleName, resourceName, disposeAssetBundle);
		}

		[global::JetBrains.Annotations.ItemCanBeNullAttribute]
		public static async global::Cysharp.Threading.Tasks.UniTask<T> LoadOrDownloadAssetAsync<T>(string bundleName, string assetName, bool disposeAssetBundle = false, global::System.Threading.CancellationToken ct = default(global::System.Threading.CancellationToken)) where T : UnityEngine.Object
		{
			T result;
			if (global::Sekai.SLPlayer.SLSongs.TryAsset(bundleName, assetName, out result))
			{
				return result; // SekaiSL: an own song's jacket
			}
			try
			{
				AssetBundleLoader assetBundleLoader = await LoadOrDownloadAsync(bundleName, ct);
				result = assetBundleLoader.LoadResource<T>(assetName);
				if (disposeAssetBundle)
				{
					global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.DisposeImmediate(assetBundleLoader.BundleName);
				}
			}
			catch (global::System.Exception exception)
			{
				global::CP.LogUtility.LogException(exception);
				result = null;
			}
			return result;
		}

		[global::System.Runtime.CompilerServices.AsyncStateMachineAttribute(typeof(_003CLoadOrDownloadAsset_Old_003Ed__14<>))]
		[global::System.ObsoleteAttribute("Use LoadOrDownloadAssetAsync instead.")]
		public static global::Cysharp.Threading.Tasks.UniTask<T> LoadOrDownloadAsset_Old<T>(string bundleName, string resourceName, bool disposeAssetBundle = false, global::System.Threading.CancellationToken ct = default(global::System.Threading.CancellationToken)) where T : UnityEngine.Object
		{
			_003CLoadOrDownloadAsset_Old_003Ed__14<T> obj = new _003CLoadOrDownloadAsset_Old_003Ed__14<T>
			{
				_003C_003E1__state = -1,
				bundleName = bundleName,
				ct = ct,
				resourceName = resourceName,
				disposeAssetBundle = disposeAssetBundle
			};
			obj.MoveNext();
			return ((global::Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskMethodBuilder<T>)obj._003C_003Et__builder).Task;
		}

		[global::JetBrains.Annotations.ItemCanBeNullAttribute]
		public static async global::Cysharp.Threading.Tasks.UniTask<global::Sekai.AssetBundleLoader> LoadOrDownloadAsync(string bundleName, global::System.Threading.CancellationToken cancellationToken = default(global::System.Threading.CancellationToken))
		{
			AssetBundleLoader result;
			try
			{
				await LoadSemaphore.WaitAsync(cancellationToken);
				await DownloadAssetBundleAsync(bundleName, cancellationToken);
				result = LoadAssetBundle(bundleName);
			}
			catch (global::System.Exception ex)
			{
				bool flag = ex is global::System.OperationCanceledException;
				if (!flag)
				{
				}
				if (!flag)
				{
					global::CP.LogUtility.LogException(ex);
				}
				result = null;
			}
			finally
			{
				LoadSemaphore.Release();
			}
			return result;
		}

		private static async global::Cysharp.Threading.Tasks.UniTask DownloadAssetBundleAsync(string bundleName, global::System.Threading.CancellationToken cancellationToken)
		{
			if (bandleNameList.Contains(bundleName))
			{
				await WaitForDownloadCompletionAsync(bundleName, cancellationToken);
			}
			if (!global::CP.SingletonMonoBehaviour<global::Sekai.AssetBundleManager>.Instance.CheckNeedsDownload(bundleName))
			{
				return;
			}
			try
			{
				AddDownloadBundleName(bundleName);
				bool isFinished = false;
				AssetManager.BundleElementLoadStatus dlStatus = AssetManager.BundleElementLoadStatus.Ready;
				global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.DownloadAssetBundle(bundleName, showDLIndicator: false, (AssetManager.BundleElement bundleElement) =>
				{
					AssetManager.BundleElementLoadStatus loadStatus = bundleElement.LoadStatus;
					isFinished = true;
					dlStatus = loadStatus;
				});
				while (!isFinished)
				{
					await global::Cysharp.Threading.Tasks.UniTask.Yield(cancellationToken);
				}
				if (dlStatus != AssetManager.BundleElementLoadStatus.Error)
				{
					return;
				}
				throw new global::System.Exception("Error to download bundle");
			}
			catch (global::System.Exception ex)
			{
				bool flag = ex is global::System.OperationCanceledException;
				if (flag)
				{
				}
				if (flag)
				{
					global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.AbortDownload(bundleName);
					throw new global::System.OperationCanceledException("Canceled to download bundle: " + bundleName);
				}
				throw new global::System.Exception("Failed to download bundle: " + bundleName + ex.Message);
			}
			finally
			{
				RemoveDownloadBundleName(bundleName);
			}
		}

		private static async global::Cysharp.Threading.Tasks.UniTask WaitForDownloadCompletionAsync(string bundleName, global::System.Threading.CancellationToken cancellationToken)
		{
			try
			{
				await global::Cysharp.Threading.Tasks.UniTask.WaitUntil(() => !bandleNameList.Contains(bundleName), global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, cancellationToken);
			}
			catch (global::System.Exception ex)
			{
				if (((!(ex is global::System.OperationCanceledException)) ? 8 : 7) != 7)
				{
					throw new global::System.Exception("Failed to wait for download completion: " + bundleName + ex.Message);
				}
				throw new global::System.OperationCanceledException("Canceled to wait for download completion: " + bundleName);
			}
		}

		[return: global::System.Diagnostics.CodeAnalysis.MaybeNullAttribute]
		private static AssetBundleLoader LoadAssetBundle(string bundleName)
		{
			AssetBundleLoader assetBundleLoader;
			try
			{
				assetBundleLoader = global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.LoadAssetBundle(bundleName);
				if (assetBundleLoader.ResourceLoadState == AssetLoader.LoadState.Error)
				{
					throw new global::System.Exception("Failed to load bundle: " + bundleName);
				}
			}
			catch (global::System.Exception exception)
			{
				global::CP.LogUtility.LogException(exception);
				assetBundleLoader = null;
			}
			return assetBundleLoader;
		}

		[global::System.ObsoleteAttribute("Use LoadOrDownloadAsync instead.")]
		[global::System.Runtime.CompilerServices.AsyncStateMachineAttribute(typeof(_003CLoadOrDownload_Old_003Ed__19))]
		public static global::Cysharp.Threading.Tasks.UniTask<global::Sekai.AssetBundleLoader> LoadOrDownload_Old(string bundleName, global::System.Threading.CancellationToken cancellationToken = default(global::System.Threading.CancellationToken))
		{
			_003CLoadOrDownload_Old_003Ed__19 obj = new _003CLoadOrDownload_Old_003Ed__19
			{
				_003C_003E1__state = -1,
				bundleName = bundleName,
				cancellationToken = cancellationToken
			};
			obj.MoveNext();
			return ((global::Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskMethodBuilder<global::Sekai.AssetBundleLoader>)obj._003C_003Et__builder).Task;
		}

		private static void AddDownloadBundleName(string bundleName)
		{
			bandleNameList.Add(bundleName);
		}

		private static void RemoveDownloadBundleName(string bundleName)
		{
			if (bandleNameList.Contains(bundleName))
			{
				bandleNameList.Remove(bundleName);
			}
		}

		public static T LoadAsset<T>(string bundleName, string resourceName, bool disposeAssetBundle = false) where T : UnityEngine.Object
		{
			if (global::Sekai.SLPlayer.SLSongs.TryAsset(bundleName, resourceName, out T own))
			{
				return own; // SekaiSL: an own song's jacket
			}
			T result = global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.LoadAssetBundle(bundleName).LoadResource<T>(resourceName);
			if (disposeAssetBundle)
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.DisposeImmediate(bundleName);
			}
			return result;
		}

		public static void UnloadAssetBundle(string bundleName)
		{
			global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.Dispose(bundleName);
		}

		public static global::UnityEngine.Sprite LoadMultipleSprite(string bundleName, string resourceName, string spriteName, bool disposeAssetBundle = false)
		{
			global::UnityEngine.Sprite result = global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.LoadAssetBundle(bundleName).LoadResourceMultipleSprite(resourceName, spriteName);
			if (disposeAssetBundle)
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.DisposeImmediate(bundleName);
			}
			return result;
		}

		public static T[] LoadAssets<T>(string bundleName, bool disposeAssetBundle = false) where T : UnityEngine.Object
		{
			T[] result = global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.LoadAssetBundle(bundleName).LoadResources<T>();
			if (disposeAssetBundle)
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.DisposeImmediate(bundleName);
			}
			return result;
		}

		public static T[] LoadAsset<T>(string bundleName, string[] resourceNames) where T : UnityEngine.Object
		{
			AssetBundleLoader assetBundleLoader = global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.LoadAssetBundle(bundleName);
			T[] array = new T[resourceNames.Length];
			int num = resourceNames.Length;
			if (num >= 1)
			{
				long num2 = 0L;
				uint num3 = (uint)num;
				while (true)
				{
					if ((uint)num2 >= num3)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					array[(nint)num2] = assetBundleLoader.LoadResource<T>(resourceNames[(nint)num2]);
					int num4 = resourceNames.Length;
					if (num2 + 1L >= num4)
					{
						break;
					}
					num2++;
					num3 = (uint)num4;
				}
				return array;
			}
			return array;
		}

		public static void DownLoadAssetBundle(global::System.Collections.Generic.List<string> bundleNameList, global::System.Action callback)
		{
			if (global::CP.SingletonMonoBehaviour<global::Sekai.AssetBundleManager>.Instance.InitBundleListDownloadInfo(bundleNameList) >= 1)
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.AssetBundleManager>.Instance.StartBundleListDownload(bundleNameList, OnDownloadProgress, (AssetBundleManager.DownloadInfo x) =>
				{
					global::CP.SystemUtility.SafeCallback(callback);
				}, OnDownloadError);
			}
			else
			{
				global::CP.SystemUtility.SafeCallback(callback);
			}
		}

		private static void OnDownloadProgress(AssetBundleManager.DownloadInfo info)
		{
			global::UnityEngine.Debug.Log(info.AllProgress);
		}

		private static void OnDownloadError(AssetBundleManager.DownloadInfo info)
		{
			global::UnityEngine.Debug.Log("OnDownloadError");
		}
	}
}
