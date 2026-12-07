namespace CP.Serialize
{
	public class ExpandableByteBufferCache : global::CP.ICacheHolder
	{
		private static global::CP.ExpandableCache<global::CP.Serialize.ExpandableByteBufferCache> _cache = new global::CP.ExpandableCache<global::CP.Serialize.ExpandableByteBufferCache>(4);

		public global::CP.ExpandableByteBuffer Data { get; private set; } = new global::CP.ExpandableByteBuffer();

		public bool InUseCache { get; private set; }

		public static implicit operator global::CP.ExpandableByteBuffer(ExpandableByteBufferCache cache)
		{
			return cache.Data;
		}

		public static ExpandableByteBufferCache GetCache()
		{
			ExpandableByteBufferCache cache = _cache.GetCache();
			global::CP.ExpandableByteBuffer expandableByteBuffer = cache.Data;
			cache.InUseCache = true;
			global::CP.TExpandableBuffer<byte> tExpandableBuffer = expandableByteBuffer.Rewind();
			return cache;
		}

		public static global::CP.CacheHolder<global::CP.Serialize.ExpandableByteBufferCache> GetCacheHolder()
		{
			ExpandableByteBufferCache cache = GetCache();
			global::CP.CacheHolder<global::CP.Serialize.ExpandableByteBufferCache> cacheHolder = default;
			return new global::CP.CacheHolder<global::CP.Serialize.ExpandableByteBufferCache>(cache);
		}

		public void RestoreCache()
		{
			RestoreCache(this);
		}

		public static void RestoreCache(ExpandableByteBufferCache cache)
		{
			if (cache.InUseCache)
			{
				cache.InUseCache = false;
				_cache.RestoreCache(cache);
			}
		}

		public static void ClearCache()
		{
			_cache.Clear();
		}
	}
}
