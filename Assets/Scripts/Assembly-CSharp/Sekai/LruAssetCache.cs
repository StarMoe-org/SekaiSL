using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using CP;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnityEngine;

namespace Sekai
{
	public static class LruAssetCache
	{
		public static LruAssetCacheGeneral<UnityEngine.Object> MusicJacket { get; private set; }

		static LruAssetCache()
		{
			InitializeAll();
		}

		public static void InitializeAll()
		{
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(LruAssetCache).TypeHandle);
			MusicJacket?.Dispose();
			LruAssetCacheDownload<UnityEngine.Object> lruAssetCacheDownload = new LruAssetCacheDownload<UnityEngine.Object>(50, "MusicJacket");
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(LruAssetCache).TypeHandle);
			MusicJacket = lruAssetCacheDownload;
		}
	}
	public abstract class LruAssetCache<TKey, TAsset> : global::System.IDisposable
	{
		private class Element : ILruAssetCacheElement<TAsset>
		{
			[StructLayout((LayoutKind)3)]
			[global::System.Runtime.CompilerServices.CompilerGeneratedAttribute]
			private struct _003CUpdateLoad_003Ed__35 : global::System.Runtime.CompilerServices.IAsyncStateMachine
			{
				public int _003C_003E1__state;

				public global::Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskVoidMethodBuilder _003C_003Et__builder;

				public Element _003C_003E4__this;

				internal global::Cysharp.Threading.Tasks.UniTask<TAsset>.Awaiter _003C_003Eu__1;

				internal global::Cysharp.Threading.Tasks.UniTask.Awaiter _003C_003Eu__2;

				public void MoveNext()
				{
					bool flag3 = default;
					bool flag4 = default;
					TAsset val = default;
					global::Cysharp.Threading.Tasks.UniTask<TAsset>.Awaiter awaiter = default;
					global::Cysharp.Threading.Tasks.UniTask<TAsset> uniTask = default;
					val = default;
					int num = _003C_003E1__state;
					ref Element reference = ref _003C_003E4__this;
					try
					{
						Element element = reference;
						int num2;
						bool flag2 = default;
						int num3 = default;
						if ((uint)num < 2u)
						{
							num2 = ((num != 0) ? 1 : 2);
						}
						else
						{
							if (!element.isLoadUpdating)
							{
								element.isLoadUpdating = true;
								bool flag = (uint)num >> 31 != 0;
								num2 = 0;
								flag2 = flag;
								num3 = num;
								goto IL_01d2;
							}
							goto end_IL_00c3;
						}
						IL_01d2:
						global::System.Exception ex2;
						try
						{
							int num4;
							int num7;
							int num6;
							int num8;
							switch (num2)
							{
							case 1:
								num4 = 0;
								goto IL_020e;
							default:
							{
								flag4 = flag2;
								LruAssetCache<TKey, TAsset> cache2 = element.Cache;
								flag4 = flag2;
								flag4 = flag2;
								if (cache2.IsDisposed)
								{
									flag3 = flag2;
									break;
								}
								ref bool toBeLoaded = ref element.toBeLoaded;
								flag4 = flag2;
								if (toBeLoaded)
								{
									flag4 = flag2;
									if (element.LoadingState == LruAssetCacheLoadingState.Loading)
									{
										flag3 = flag2;
										break;
									}
									flag4 = flag2;
									if (element.LoadingState == LruAssetCacheLoadingState.Loaded)
									{
										flag3 = flag2;
										break;
									}
									flag4 = flag2;
									element.LoadingState = LruAssetCacheLoadingState.Loading;
									if (num3 == 0)
									{
										goto case 2;
									}
									num7 = 0;
									goto IL_076f;
								}
								flag4 = flag2;
								if (element.LoadingState == LruAssetCacheLoadingState.Unloading)
								{
									flag3 = flag2;
									break;
								}
								flag4 = flag2;
								if (element.LoadingState == LruAssetCacheLoadingState.Unloaded)
								{
									flag3 = flag2;
									break;
								}
								val = default;
								flag4 = flag2;
								element.LoadedAsset = val;
								flag4 = flag2;
								element.LoadingState = LruAssetCacheLoadingState.Unloading;
								if (num3 == 1)
								{
									goto case 1;
								}
								num4 = 1;
								goto IL_020e;
							}
							case 2:
								{
									num7 = 1;
									goto IL_076f;
								}
								IL_020e:
								try
								{
									global::Cysharp.Threading.Tasks.UniTask.Awaiter awaiter3;
									switch (num4)
									{
									default:
									{
										ref global::Cysharp.Threading.Tasks.UniTask.Awaiter reference4 = ref _003C_003Eu__2;
										flag3 = false;
										awaiter3 = reference4;
										ref global::Cysharp.Threading.Tasks.UniTask.Awaiter reference5 = ref _003C_003Eu__2;
										flag3 = false;
										reference5 = default;
										_003C_003E1__state = -1;
										flag3 = true;
										num6 = -1;
										flag3 = true;
										goto IL_02c5;
									}
									case 1:
										{
											flag3 = flag2;
											LruAssetCache<TKey, TAsset> cache = element.Cache;
											flag3 = flag2;
											TKey key = element.Key;
											flag3 = flag2;
											flag3 = flag2;
											global::Cysharp.Threading.Tasks.UniTask task = cache.UnloadAsync(key);
											flag3 = flag2;
											flag3 = flag2;
											if (task.Status != global::Cysharp.Threading.Tasks.UniTaskStatus.Pending)
											{
												global::Cysharp.Threading.Tasks.UniTask.Awaiter awaiter2 = new global::Cysharp.Threading.Tasks.UniTask.Awaiter(in task);
												int num5 = num3;
												flag3 = flag2;
												num6 = num5;
												awaiter3 = awaiter2;
												goto IL_02c5;
											}
											_003C_003E1__state = 1;
											flag3 = false;
											ref global::Cysharp.Threading.Tasks.UniTask.Awaiter reference2 = ref _003C_003Eu__2;
											reference2 = new global::Cysharp.Threading.Tasks.UniTask.Awaiter(in task);
											flag3 = false;
											ref global::Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskVoidMethodBuilder reference3 = ref _003C_003Et__builder;
											flag3 = false;
											global::Cysharp.Threading.Tasks.UniTask.Awaiter awaiter4 = new global::Cysharp.Threading.Tasks.UniTask.Awaiter(in task);
											flag3 = false;
											reference3.AwaitUnsafeOnCompleted(ref awaiter4, ref this);
											return;
										}
										IL_02c5:
										awaiter3.GetResult();
										break;
									}
								}
								catch (global::System.Exception exception)
								{
									flag4 = flag3;
									flag4 = flag3;
									flag4 = flag3;
									flag4 = flag3;
									element.LoadingState = LruAssetCacheLoadingState.Error;
									flag4 = flag3;
									flag4 = flag3;
									global::CP.LogUtility.LogException(exception);
									break;
								}
								flag4 = flag3;
								flag4 = flag3;
								element.LoadingState = LruAssetCacheLoadingState.Unloaded;
								num3 = num6;
								flag2 = flag3;
								goto default;
								IL_076f:
								try
								{
									switch (num7)
									{
									default:
									{
										flag3 = flag2;
										LruAssetCache<TKey, TAsset> cache3 = element.Cache;
										flag3 = flag2;
										TKey key = element.Key;
										flag3 = flag2;
										flag3 = flag2;
										uniTask = cache3.LoadAsync(key);
										flag3 = flag2;
										awaiter = uniTask.GetAwaiter();
										flag3 = flag2;
										if (awaiter.IsCompleted)
										{
											num8 = num3;
											flag3 = flag2;
											break;
										}
										_003C_003E1__state = 0;
										flag3 = false;
										_003C_003Eu__1 = awaiter;
										flag3 = false;
										ref global::Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskVoidMethodBuilder reference8 = ref _003C_003Et__builder;
										flag3 = false;
										flag3 = false;
										reference8.AwaitUnsafeOnCompleted(ref awaiter, ref this);
										return;
									}
									case 1:
									{
										ref global::Cysharp.Threading.Tasks.UniTask<TAsset>.Awaiter reference6 = ref _003C_003Eu__1;
										flag3 = false;
										awaiter = reference6;
										ref global::Cysharp.Threading.Tasks.UniTask<TAsset>.Awaiter reference7 = ref _003C_003Eu__1;
										flag3 = false;
										reference7 = default;
										_003C_003E1__state = -1;
										flag3 = true;
										num8 = -1;
										flag3 = true;
										break;
									}
									}
									val = awaiter.GetResult();
								}
								catch (global::System.Exception exception2)
								{
									flag4 = flag3;
									flag4 = flag3;
									flag4 = flag3;
									flag4 = flag3;
									element.LoadingState = LruAssetCacheLoadingState.Error;
									flag4 = flag3;
									flag4 = flag3;
									global::CP.LogUtility.LogException(exception2);
									break;
								}
								flag4 = flag3;
								flag4 = flag3;
								element.LoadedAsset = val;
								flag4 = flag3;
								element.LoadingState = LruAssetCacheLoadingState.Loaded;
								num3 = num8;
								flag2 = flag3;
								goto default;
							}
						}
						catch (global::System.Exception ex)
						{
							ex2 = ex;
							flag3 = flag4;
							goto IL_0cea;
						}
						ex2 = null;
						IL_0cea:
						if (flag3)
						{
							element.isLoadUpdating = false;
						}
						if (ex2 != null)
						{
							throw ex2;
						}
						end_IL_00c3:;
					}
					catch (global::System.Exception exception3)
					{
						_003C_003E1__state = -2;
						_003C_003Et__builder.SetException(exception3);
						return;
					}
					_003C_003E1__state = -2;
					_003C_003Et__builder.SetResult();
				}

				[global::System.Diagnostics.DebuggerHiddenAttribute]
				public void SetStateMachine(global::System.Runtime.CompilerServices.IAsyncStateMachine stateMachine)
				{
					_003C_003Et__builder.SetStateMachine(stateMachine);
				}
			}

			private bool isLoadUpdating;

			private LruAssetCacheLoadingState loadingState;

			private int referenceCount;

			private bool toBeLoaded;

			private LruAssetCache<TKey, TAsset> _Cache;

			private TKey _Key;

			private Element _NewerPendingUnload;

			private Element _OlderPendingUnload;

			private TAsset _LoadedAsset;

			private LruAssetCache<TKey, TAsset> Cache => _Cache;

			private TKey Key => _Key;

			public Element NewerPendingUnload
			{
				get
				{
					return _NewerPendingUnload;
				}
				private set
				{
					_NewerPendingUnload = value;
				}
			}

			public Element OlderPendingUnload
			{
				get
				{
					return _OlderPendingUnload;
				}
				private set
				{
					_OlderPendingUnload = value;
				}
			}

			public TAsset LoadedAsset
			{
				get
				{
					return _LoadedAsset;
				}
				private set
				{
					_LoadedAsset = value;
				}
			}

			public LruAssetCacheLoadingState LoadingState
			{
				get
				{
					return loadingState;
				}
				private set
				{
					if (loadingState != value)
					{
						loadingState = value;
						this.LoadingStateChanged?.Invoke(loadingState, LoadedAsset);
					}
				}
			}

			public event global::System.Action<global::Sekai.LruAssetCacheLoadingState, TAsset> LoadingStateChanged;

			public Element(LruAssetCache<TKey, TAsset> cache, TKey key)
			{
				_Cache = cache;
				_Key = key;
			}

			public void DecrementReference()
			{
				if (referenceCount > 0)
				{
					int num = referenceCount;
					referenceCount = num + -1;
					if (referenceCount == 0)
					{
						LruAssetCache<TKey, TAsset> cache = Cache;
						cache.usedElementCount += -1;
						SetAsNewestPendingUnload();
						Cache.UnloadExceededCache();
					}
					return;
				}
				throw new global::System.InvalidOperationException();
			}

			private void RemoveFromPendingUnloadList()
			{
				Element newestPendingUnload = Cache.NewestPendingUnload;
				Element oldestPendingUnload = Cache.OldestPendingUnload;
				Element newerPendingUnload = NewerPendingUnload;
				Element olderPendingUnload = OlderPendingUnload;
				if ((newestPendingUnload != this || oldestPendingUnload != this) && newerPendingUnload == null && olderPendingUnload == null)
				{
					if (newestPendingUnload != this && oldestPendingUnload != this)
					{
						return;
					}
					throw new global::System.InvalidOperationException();
				}
				if (newestPendingUnload == this)
				{
					Cache.NewestPendingUnload = OlderPendingUnload;
				}
				if (oldestPendingUnload != this)
				{
					if (newerPendingUnload != null)
					{
						goto IL_01e6;
					}
				}
				else
				{
					Cache.OldestPendingUnload = NewerPendingUnload;
					if (newerPendingUnload != null)
					{
						goto IL_01e6;
					}
				}
				if (olderPendingUnload != null)
				{
					OlderPendingUnload.NewerPendingUnload = NewerPendingUnload;
				}
				IL_028d:
				NewerPendingUnload = null;
				OlderPendingUnload = null;
				LruAssetCache<TKey, TAsset> cache = Cache;
				cache.unusedLoadedElementCount += -1;
				return;
				IL_01e6:
				NewerPendingUnload.OlderPendingUnload = OlderPendingUnload;
				if (olderPendingUnload != null)
				{
					OlderPendingUnload.NewerPendingUnload = NewerPendingUnload;
					goto IL_028d;
				}
				goto IL_028d;
			}

			private void SetAsNewestPendingUnload()
			{
				RemoveFromPendingUnloadList();
				Element newestPendingUnload = Cache.NewestPendingUnload;
				LruAssetCache<TKey, TAsset> cache = Cache;
				if (cache == null)
				{
					throw new global::System.NullReferenceException();
				}
				Element olderPendingUnload;
				if (newestPendingUnload != null)
				{
					cache.NewestPendingUnload.NewerPendingUnload = this;
					olderPendingUnload = Cache.NewestPendingUnload;
				}
				else
				{
					cache.OldestPendingUnload = this;
					olderPendingUnload = null;
				}
				OlderPendingUnload = olderPendingUnload;
				Cache.NewestPendingUnload = this;
				NewerPendingUnload = null;
				LruAssetCache<TKey, TAsset> cache2 = Cache;
				cache2.unusedLoadedElementCount++;
			}

			public void IncrementReference()
			{
				if (referenceCount == 0)
				{
					RemoveFromPendingUnloadList();
					LruAssetCache<TKey, TAsset> cache = Cache;
					cache.usedElementCount++;
					Load();
				}
				int num = referenceCount;
				referenceCount = num + 1;
			}

			private void Load()
			{
				toBeLoaded = true;
				UpdateLoad().Forget();
			}

			public void Unload()
			{
				RemoveFromPendingUnloadList();
				toBeLoaded = false;
				UpdateLoad().Forget();
			}

			[global::System.Runtime.CompilerServices.AsyncStateMachineAttribute(typeof(LruAssetCache<, >.Element._003CUpdateLoad_003Ed__35))]
			private global::Cysharp.Threading.Tasks.UniTaskVoid UpdateLoad()
			{
				_003CUpdateLoad_003Ed__35 stateMachine = default;
				ref global::Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskVoidMethodBuilder reference = ref stateMachine._003C_003Et__builder;
				stateMachine._003C_003E4__this = this;
				stateMachine._003C_003E1__state = -1;
				stateMachine._003C_003Et__builder.Start(ref stateMachine);
				ref global::Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskVoidMethodBuilder reference2 = ref stateMachine._003C_003Et__builder;
				return default;
			}
		}

		private readonly global::System.Collections.Generic.Dictionary<TKey, global::Sekai.LruAssetCache<TKey, TAsset>.Element> elements;

		private int maxCachedAssetCount;

		private int unusedLoadedElementCount;

		private int usedElementCount;

		public string LogName { get; }

		protected bool IsDisposed { get; private set; }

		private Element NewestPendingUnload { get; set; }

		private Element OldestPendingUnload { get; set; }

		public int MaxCachedAssetCount
		{
			get
			{
				return maxCachedAssetCount;
			}
			set
			{
				if (maxCachedAssetCount != value)
				{
					maxCachedAssetCount = value;
					UnloadExceededCache();
				}
			}
		}

		protected LruAssetCache(int maxCachedAssetCount, string logName)
		{
			LogName = logName;
			this.maxCachedAssetCount = maxCachedAssetCount;
			elements = new global::System.Collections.Generic.Dictionary<TKey, global::Sekai.LruAssetCache<TKey, TAsset>.Element>(maxCachedAssetCount);
		}

		public void Dispose()
		{
			IsDisposed = true;
		}

		public void Clear()
		{
			global::System.Collections.Generic.Dictionary<TKey, global::Sekai.LruAssetCache<TKey, TAsset>.Element>.ValueCollection.Enumerator enumerator = default;
			global::System.Collections.Generic.Dictionary<TKey, global::Sekai.LruAssetCache<TKey, TAsset>.Element> dictionary = elements;
			unusedLoadedElementCount = 0;
			usedElementCount = 0;
			foreach (Element value in dictionary.Values)
			{
				value.Unload();
			}
			elements.Clear();
		}

		private void UnloadExceededCache()
		{
			int num = unusedLoadedElementCount;
			int num2 = usedElementCount;
			int num3 = maxCachedAssetCount;
			Element oldestPendingUnload = OldestPendingUnload;
			if (((num + num2 - num3 >= 0) ? ((num + num2 - num3 <= num) ? (num + num2 - num3) : num) : 0) < 1 || oldestPendingUnload == null)
			{
				return;
			}
			int num4 = 1;
			while (true)
			{
				oldestPendingUnload.Unload();
				oldestPendingUnload = OldestPendingUnload;
				if (num4 >= ((num + num2 - num3 >= 0) ? ((num + num2 - num3 <= num) ? (num + num2 - num3) : num) : 0) || oldestPendingUnload == null)
				{
					break;
				}
				num4++;
			}
		}

		public LruAssetCacheHandle<TAsset> GetHandle(TKey key)
		{
			Element element;
			if (!elements.TryGetValue(key, out var value))
			{
				element = new Element(this, key);
				elements[key] = element;
			}
			else
			{
				object obj = value.LoadedAsset;
				if (!(((obj != null) ? (obj as global::UnityEngine.Texture2D) : null) == null))
				{
					element = value;
				}
				else
				{
					if (value.LoadingState == LruAssetCacheLoadingState.Loaded)
					{
						element = new Element(this, key);
						elements[key] = element;
						goto IL_0198;
					}
					element = value;
				}
			}
			IL_0198:
			element.IncrementReference();
			LruAssetCacheHandle<TAsset> lruAssetCacheHandle = default;
			return new LruAssetCacheHandle<TAsset>(element);
		}

		protected abstract global::Cysharp.Threading.Tasks.UniTask<TAsset> LoadAsync(TKey key);

		protected abstract global::Cysharp.Threading.Tasks.UniTask UnloadAsync(TKey key);
	}
}
