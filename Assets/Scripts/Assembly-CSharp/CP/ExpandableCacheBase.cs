using System;
using System.Collections.Generic;
using System.Threading;

namespace CP
{
	public abstract class ExpandableCacheBase
	{
		private static global::System.Collections.Generic.Dictionary<int, global::CP.ExpandableCacheBase> _caches = new global::System.Collections.Generic.Dictionary<int, global::CP.ExpandableCacheBase>();

		private int _key;

		public abstract int Count { get; }

		public abstract int UseCount { get; }

		public ExpandableCacheBase()
		{
			global::System.Collections.Generic.Dictionary<int, global::CP.ExpandableCacheBase> caches = _caches;
			bool lockTaken = default;
			try
			{
				lockTaken = false;
				global::System.Threading.Monitor.Enter(caches, ref lockTaken);
				_key = GetHashCode();
				_caches.Add(_key, this);
			}
			finally
			{
				if (lockTaken)
				{
					global::System.Threading.Monitor.Exit(caches);
				}
			}
		}

		~ExpandableCacheBase()
		{
			global::System.Collections.Generic.Dictionary<int, global::CP.ExpandableCacheBase> caches = _caches;
			bool lockTaken = default;
			global::System.Exception ex2;
			try
			{
				lockTaken = false;
				global::System.Threading.Monitor.Enter(caches, ref lockTaken);
				if (_caches.ContainsKey(_key))
				{
					bool flag = _caches.Remove(_key);
				}
			}
			catch (global::System.Exception ex)
			{
				ex2 = ex;
				goto IL_00a0;
			}
			ex2 = null;
			IL_00a0:
			try
			{
				if (lockTaken)
				{
					global::System.Threading.Monitor.Exit(caches);
				}
				if (ex2 == null)
				{
					return;
				}
				throw ex2;
			}
			finally
			{
			}
		}

		public abstract void Cleanup();

		public static void CleanupAll()
		{
			global::System.Collections.Generic.Dictionary<int, global::CP.ExpandableCacheBase> caches = _caches;
			bool lockTaken = default;
			try
			{
				lockTaken = false;
				global::System.Threading.Monitor.Enter(caches, ref lockTaken);
				foreach (global::System.Collections.Generic.KeyValuePair<int, global::CP.ExpandableCacheBase> cache in _caches)
				{
					cache.Value.Cleanup();
				}
			}
			finally
			{
				if (lockTaken)
				{
					global::System.Threading.Monitor.Exit(caches);
				}
			}
		}
	}
}
