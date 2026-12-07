using System.Collections.Generic;
using System.Threading;

namespace CP
{
	public class ExpandableCache<T> : ExpandableCacheBase where T : ICacheHolder, new()
	{
		private global::System.Collections.Generic.Queue<T> _availableCache = new global::System.Collections.Generic.Queue<T>();

		private int _expandSize = 5;

		private int _useCount;

		public override int Count
		{
			get
			{
				global::System.Collections.Generic.Queue<T> availableCache = _availableCache;
				int useCount = _useCount;
				return availableCache.Count + useCount;
			}
		}

		public override int UseCount => _useCount;

		public ExpandableCache(int capacity, int expandSize = -1)
		{
			_expandSize = ((expandSize != -1) ? expandSize : capacity);
			if (capacity < 1)
			{
				return;
			}
			int num = capacity;
			while (true)
			{
				Expand();
				if (num == 1)
				{
					break;
				}
				num += -1;
			}
		}

		public void Clear()
		{
			_availableCache.Clear();
		}

		public override void Cleanup()
		{
			global::System.Collections.Generic.Queue<T> availableCache = _availableCache;
			bool lockTaken = default;
			try
			{
				lockTaken = false;
				global::System.Threading.Monitor.Enter(availableCache, ref lockTaken);
				while (true)
				{
					global::System.Collections.Generic.Queue<T> availableCache2 = _availableCache;
					if (availableCache2.Count <= 0)
					{
						break;
					}
					availableCache2.Dequeue().RestoreCache();
				}
			}
			finally
			{
				if (lockTaken)
				{
					global::System.Threading.Monitor.Exit(availableCache);
				}
			}
		}

		public T GetCache()
		{
			global::System.Collections.Generic.Queue<T> availableCache = _availableCache;
			bool lockTaken = default;
			try
			{
				lockTaken = false;
				global::System.Threading.Monitor.Enter(availableCache, ref lockTaken);
				global::System.Collections.Generic.Queue<T> availableCache2 = _availableCache;
				if (availableCache2.Count == 0)
				{
					int num = _expandSize;
					if (num >= 1)
					{
						while (true)
						{
							Expand();
							if (num == 1)
							{
								break;
							}
							num += -1;
						}
						availableCache2 = _availableCache;
					}
				}
				T result = availableCache2.Dequeue();
				_useCount++;
				return result;
			}
			finally
			{
				if (lockTaken)
				{
					global::System.Threading.Monitor.Exit(availableCache);
				}
			}
		}

		public void RestoreCache(T cache)
		{
			global::System.Collections.Generic.Queue<T> availableCache = _availableCache;
			bool lockTaken = default;
			try
			{
				lockTaken = false;
				global::System.Threading.Monitor.Enter(availableCache, ref lockTaken);
				_availableCache.Enqueue(cache);
				_useCount += -1;
			}
			finally
			{
				if (lockTaken)
				{
					global::System.Threading.Monitor.Exit(availableCache);
				}
			}
		}

		private void Expand(int capacity)
		{
			if (capacity < 1)
			{
				return;
			}
			int num = capacity;
			while (true)
			{
				Expand();
				if (num == 1)
				{
					break;
				}
				num += -1;
			}
		}

		private void Expand()
		{
			T item = new T();
			_availableCache.Enqueue(item);
		}
	}
}
