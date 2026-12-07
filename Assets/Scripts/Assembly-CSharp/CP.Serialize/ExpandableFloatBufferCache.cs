namespace CP.Serialize
{
	public class ExpandableFloatBufferCache : global::CP.ICacheHolder
	{
		private static global::CP.ExpandableCache<global::CP.Serialize.ExpandableFloatBufferCache> _cache = new global::CP.ExpandableCache<global::CP.Serialize.ExpandableFloatBufferCache>(4);

		public global::CP.ExpandableFloatBuffer Data { get; private set; } = new global::CP.ExpandableFloatBuffer();

		public bool InUseCache { get; private set; }

		public static implicit operator global::CP.ExpandableFloatBuffer(ExpandableFloatBufferCache cache)
		{
			return cache.Data;
		}

		public static ExpandableFloatBufferCache GetCache()
		{
			ExpandableFloatBufferCache cache = _cache.GetCache();
			global::CP.ExpandableFloatBuffer expandableFloatBuffer = cache.Data;
			cache.InUseCache = true;
			global::CP.TExpandableBuffer<float> tExpandableBuffer = expandableFloatBuffer.Rewind();
			return cache;
		}

		public static global::CP.CacheHolder<global::CP.Serialize.ExpandableFloatBufferCache> GetCacheHolder()
		{
			ExpandableFloatBufferCache cache = GetCache();
			global::CP.CacheHolder<global::CP.Serialize.ExpandableFloatBufferCache> cacheHolder = default;
			return new global::CP.CacheHolder<global::CP.Serialize.ExpandableFloatBufferCache>(cache);
		}

		public void RestoreCache()
		{
			RestoreCache(this);
		}

		public static void RestoreCache(ExpandableFloatBufferCache cache)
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
