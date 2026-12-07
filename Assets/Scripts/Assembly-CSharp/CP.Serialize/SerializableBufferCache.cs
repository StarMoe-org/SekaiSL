namespace CP.Serialize
{
	public class SerializableBufferCache : global::CP.ICacheHolder
	{
		private static global::CP.ExpandableCache<global::CP.Serialize.SerializableBufferCache> _cache = new global::CP.ExpandableCache<global::CP.Serialize.SerializableBufferCache>(4);

		public SerializableBuffer Data { get; private set; } = new SerializableBuffer();

		public bool InUseCache { get; private set; }

		public static implicit operator SerializableBuffer(SerializableBufferCache cache)
		{
			return cache.Data;
		}

		public static SerializableBufferCache GetCache()
		{
			SerializableBufferCache cache = _cache.GetCache();
			SerializableBuffer serializableBuffer = cache.Data;
			cache.InUseCache = true;
			SerializableBuffer serializableBuffer2 = serializableBuffer.Rewind();
			return cache;
		}

		public static global::CP.CacheHolder<global::CP.Serialize.SerializableBufferCache> GetCacheHolder()
		{
			SerializableBufferCache cache = GetCache();
			global::CP.CacheHolder<global::CP.Serialize.SerializableBufferCache> cacheHolder = default;
			return new global::CP.CacheHolder<global::CP.Serialize.SerializableBufferCache>(cache);
		}

		public void RestoreCache()
		{
			RestoreCache(this);
		}

		public static void RestoreCache(SerializableBufferCache cache)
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
