using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;

namespace Sekai
{
	public readonly struct LruAssetCacheHandle<TAsset> : global::System.IDisposable
	{
		private class InternalHandle : global::Cysharp.Threading.Tasks.IUniTaskSource<global::Sekai.LruAssetCacheHandle<TAsset>.Result>, global::Cysharp.Threading.Tasks.IUniTaskSource
		{
			private static readonly global::System.Collections.Generic.Stack<global::Sekai.LruAssetCacheHandle<TAsset>.InternalHandle> internalHandlePool = new global::System.Collections.Generic.Stack<global::Sekai.LruAssetCacheHandle<TAsset>.InternalHandle>();

			private readonly global::System.Collections.Generic.List<(global::System.Action<object> continuation, object state)> continuations = new global::System.Collections.Generic.List<(global::System.Action<object>, object)>();

			private global::System.Action<global::Sekai.LruAssetCacheLoadingState, TAsset> cachedUniTaskSubscriptionDelegate;

			private Result? currentResult;

			private bool isInContinuationInvocation;

			private bool releaseAfterContinuationInvocationPromised;

			private bool uniTaskSubscribedForCurrentElement;

			private bool continuationInvoked;

			private bool isCanceled;

			public short Version { get; private set; } = 1;

			public ILruAssetCacheElement<TAsset> Element { get; set; }

			public LruAssetCacheLoadingState State => Element?.LoadingState ?? LruAssetCacheLoadingState.Unloaded;

			public static InternalHandle GetNewInternalHandle(ILruAssetCacheElement<TAsset> element)
			{
				InternalHandle internalHandle = ((internalHandlePool.Count == 0) ? new InternalHandle() : internalHandlePool.Pop());
				internalHandle.Element = element;
				return internalHandle;
			}

			public global::Cysharp.Threading.Tasks.UniTask<global::Sekai.LruAssetCacheHandle<TAsset>.Result> GetResultAsync()
			{
				LruAssetCacheLoadingState loadingState = Element.LoadingState;
				ILruAssetCacheElement<TAsset> lruAssetCacheElement = Element;
				if (loadingState == LruAssetCacheLoadingState.Loaded)
				{
					TAsset loadedAsset = lruAssetCacheElement.LoadedAsset;
					bool isError = false;
					Result result = default;
					return new global::Cysharp.Threading.Tasks.UniTask<global::Sekai.LruAssetCacheHandle<TAsset>.Result>(new Result(loadedAsset, isError));
				}
				if (lruAssetCacheElement.LoadingState == LruAssetCacheLoadingState.Error)
				{
					TAsset loadedAsset = default;
					bool isError = true;
					Result result = default;
					return new global::Cysharp.Threading.Tasks.UniTask<global::Sekai.LruAssetCacheHandle<TAsset>.Result>(new Result(loadedAsset, isError));
				}
				if (cachedUniTaskSubscriptionDelegate == null)
				{
					cachedUniTaskSubscriptionDelegate = OnStateChangedForUniTask;
				}
				if (!uniTaskSubscribedForCurrentElement)
				{
					Element.LoadingStateChanged += cachedUniTaskSubscriptionDelegate;
					uniTaskSubscribedForCurrentElement = true;
				}
				return new global::Cysharp.Threading.Tasks.UniTask<global::Sekai.LruAssetCacheHandle<TAsset>.Result>(this, Version);
			}

			private void OnStateChangedForUniTask(LruAssetCacheLoadingState state, TAsset loadedObject)
			{
				TAsset loadedObjectWhenSucceeded;
				bool isError;
				switch (state)
				{
				default:
					return;
				case LruAssetCacheLoadingState.Loaded:
					loadedObjectWhenSucceeded = loadedObject;
					isError = false;
					break;
				case LruAssetCacheLoadingState.Error:
					loadedObjectWhenSucceeded = default;
					isError = true;
					break;
				}
				Result result = default;
				result = new Result(loadedObjectWhenSucceeded, isError);
				Result? result2 = null;
				currentResult = result;
				InvokeContinuation();
			}

			private void InvokeContinuation()
			{
				if (continuationInvoked)
				{
					return;
				}
				try
				{
					global::System.Collections.Generic.List<(global::System.Action<object>, object)> list = continuations;
					continuationInvoked = true;
					isInContinuationInvocation = true;
					foreach (var item in list)
					{
						if (item.Item1 != null)
						{
							item.Item1(item.Item2);
						}
					}
				}
				finally
				{
					isInContinuationInvocation = false;
				}
				global::System.Collections.Generic.List<(global::System.Action<object>, object)> list2 = continuations;
				if (list2 != null)
				{
					int count = list2.Count;
					list2.Clear();
				}
				if (releaseAfterContinuationInvocationPromised)
				{
					Dispose();
				}
			}

			public void Dispose()
			{
				if (isInContinuationInvocation)
				{
					releaseAfterContinuationInvocationPromised = true;
					return;
				}
				if (!continuationInvoked)
				{
					isCanceled = true;
					InvokeContinuation();
				}
				Element?.DecrementReference();
				if (uniTaskSubscribedForCurrentElement)
				{
					Element.LoadingStateChanged -= cachedUniTaskSubscriptionDelegate;
					uniTaskSubscribedForCurrentElement = false;
				}
				Element = null;
				global::System.Collections.Generic.List<(global::System.Action<object>, object)> list = continuations;
				currentResult = null;
				releaseAfterContinuationInvocationPromised = false;
				continuationInvoked = false;
				isCanceled = false;
				int count = list.Count;
				list.Clear();
				short num = Version;
				Version = (short)((ushort)num + (ushort)1);
				if (32767 != (ushort)(short)((ushort)num + (ushort)1))
				{
					internalHandlePool.Push(this);
				}
			}

			private void AssertUniTaskToken(short token)
			{
				if ((ushort)Version == (ushort)token)
				{
					return;
				}
				throw new global::System.InvalidOperationException("このLruAssetCacheHandleは既にDisposeされています");
			}

			public global::Cysharp.Threading.Tasks.UniTaskStatus GetStatus(short token)
			{
				AssertUniTaskToken(token);
				if (((Result?)currentResult).HasValue)
				{
					return global::Cysharp.Threading.Tasks.UniTaskStatus.Succeeded;
				}
				return isCanceled ? global::Cysharp.Threading.Tasks.UniTaskStatus.Succeeded : global::Cysharp.Threading.Tasks.UniTaskStatus.Pending;
			}

			public void OnCompleted(global::System.Action<object> continuation, object state, short token)
			{
				AssertUniTaskToken(token);
				global::System.Collections.Generic.List<(global::System.Action<object>, object)> list = continuations;
				(global::System.Action<object>, object) tuple = default;
				list.Add((continuation, state));
			}

			Result global::Cysharp.Threading.Tasks.IUniTaskSource<global::Sekai.LruAssetCacheHandle<TAsset>.Result>.GetResult(short token)
			{
				AssertUniTaskToken(token);
				Result result;
				if (isCanceled)
				{
					result = default;
					result = new Result(default, isError: true);
				}
				else
				{
					result = currentResult.Value;
				}
				return result;
			}

			void global::Cysharp.Threading.Tasks.IUniTaskSource.GetResult(short token)
			{
				AssertUniTaskToken(token);
				((global::Cysharp.Threading.Tasks.IUniTaskSource<global::Sekai.LruAssetCacheHandle<TAsset>.Result>)this).GetResult(token);
			}

			public global::Cysharp.Threading.Tasks.UniTaskStatus UnsafeGetStatus()
			{
				return ((Result?)currentResult).HasValue ? global::Cysharp.Threading.Tasks.UniTaskStatus.Succeeded : global::Cysharp.Threading.Tasks.UniTaskStatus.Pending;
			}
		}

		public struct Result : global::System.IEquatable<global::Sekai.LruAssetCacheHandle<TAsset>.Result>
		{
			public TAsset loadedObjectWhenSucceeded;

			public bool isError;

			public Result(TAsset loadedObjectWhenSucceeded, bool isError)
			{
				this.loadedObjectWhenSucceeded = loadedObjectWhenSucceeded;
				this.isError = isError;
			}

			public bool Equals(Result other)
			{
				if (global::System.Collections.Generic.EqualityComparer<TAsset>.Default.Equals(loadedObjectWhenSucceeded, other.loadedObjectWhenSucceeded))
				{
					bool flag = isError;
					return other.isError == flag;
				}
				return false;
			}

			public override bool Equals(object obj)
			{
				if (obj != null && obj is Result)
				{
					return Equals((Result)obj);
				}
				return false;
			}

			public override int GetHashCode()
			{
				int hashCode = global::System.Collections.Generic.EqualityComparer<TAsset>.Default.GetHashCode(loadedObjectWhenSucceeded);
				return isError.GetHashCode() ^ (hashCode * 397);
			}
		}

		private readonly short version;

		private readonly InternalHandle internalHandle;

		public LruAssetCacheLoadingState State => internalHandle?.State ?? LruAssetCacheLoadingState.Unloaded;

		public LruAssetCacheHandle(ILruAssetCacheElement<TAsset> element)
		{
			internalHandle = InternalHandle.GetNewInternalHandle(element);
			version = internalHandle.Version;
		}

		public bool IsValid()
		{
			InternalHandle internalHandle = this.internalHandle;
			short num = version;
			bool flag;
			int num3;
			if (internalHandle != null)
			{
				short value = internalHandle.Version;
				short? num2 = null;
				num2 = value;
				if (!num2.HasValue)
				{
					flag = false;
					num3 = 0;
				}
				else
				{
					int? num4 = null;
					num4 = num2.GetValueOrDefault();
					bool hasValue = num4.HasValue;
					num3 = num4.GetValueOrDefault();
					flag = hasValue;
				}
			}
			else
			{
				flag = false;
				num3 = 0;
			}
			return flag && num3 == num;
		}

		private void AssertValid()
		{
			if (IsValid())
			{
				return;
			}
			throw new global::System.ObjectDisposedException("LruAssetCacheHandleは既にDisposeされています");
		}

		public void Dispose()
		{
			if (IsValid())
			{
				internalHandle.Dispose();
			}
		}

		public global::Cysharp.Threading.Tasks.UniTask<global::Sekai.LruAssetCacheHandle<TAsset>.Result> GetResultAsync()
		{
			AssertValid();
			return internalHandle.GetResultAsync();
		}
	}
}
