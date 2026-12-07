using System;
using System.Collections.Generic;
using CP;
using Sekai.MusicScoreMaker.Ingame.Models;

namespace Sekai.MusicScoreMaker.Ingame.Utilities
{
	public class ClipboardCacheManager
	{
		private global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.ClipboardCacheData> _caches = new global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.ClipboardCacheData>();

		private global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.ClipboardCacheData> _sortedCachesCache = new global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.ClipboardCacheData>();

		private static ClipboardCacheManager _instance;

		public static ClipboardCacheManager Instance
		{
			get
			{
				ClipboardCacheManager instance = _instance;
				if (instance == null)
				{
					_instance = new ClipboardCacheManager();
					_instance.Load();
					instance = _instance;
				}
				return instance;
			}
		}

		private ClipboardCacheManager()
		{
		}

		public void AddCache(global::Sekai.MusicScoreMaker.Ingame.Models.ClipboardCacheData cache)
		{
			if (cache == null)
			{
				return;
			}
			int maxClipboardCacheCount = MusicScoreMakerSettingsManager.MaxClipboardCacheCount;
			global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.ClipboardCacheData> caches = _caches;
			while (true)
			{
				int count = caches.Count;
				if (count < maxClipboardCacheCount)
				{
					break;
				}
				if (count < 1)
				{
					caches.Add(cache);
					Save();
					return;
				}
				bool flag = true;
				int num = 0;
				global::Sekai.MusicScoreMaker.Ingame.Models.ClipboardCacheData clipboardCacheData = null;
				while (true)
				{
					if (!flag)
					{
						if ((uint)string.Compare(caches[num].CreatedAt, clipboardCacheData.CreatedAt) >> 31 << 31 == 0)
						{
							goto IL_015b;
						}
						caches = _caches;
					}
					clipboardCacheData = caches[num];
					IL_015b:
					caches = _caches;
					if (num + 1 >= caches.Count)
					{
						break;
					}
					bool flag2 = clipboardCacheData == null;
					num++;
					flag = flag2;
				}
				if (clipboardCacheData != null)
				{
					bool flag3 = caches.Remove(clipboardCacheData);
					caches = _caches;
				}
			}
			caches.Add(cache);
			Save();
		}

		public void RemoveCache(string id)
		{
			global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.ClipboardCacheData> caches = _caches;
			int num = 0;
			while (true)
			{
				if (num >= caches.Count)
				{
					return;
				}
				if (caches[num].Id == id)
				{
					break;
				}
				caches = _caches;
				num++;
			}
			_caches.RemoveAt(num);
			Save();
		}

		public global::Sekai.MusicScoreMaker.Ingame.Models.ClipboardCacheData GetCache(string id)
		{
			global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.ClipboardCacheData> caches = _caches;
			int num = 0;
			while (num < caches.Count)
			{
				if (!(caches[num].Id == id))
				{
					caches = _caches;
					num++;
					continue;
				}
				return _caches[num];
			}
			return null;
		}

		public global::System.Collections.Generic.IReadOnlyList<global::Sekai.MusicScoreMaker.Ingame.Models.ClipboardCacheData> GetAllCaches()
		{
			global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.ClipboardCacheData> sortedCachesCache = _sortedCachesCache;
			int count = sortedCachesCache.Count;
			sortedCachesCache.Clear();
			if (count > 0)
			{
				sortedCachesCache = _sortedCachesCache;
			}
			sortedCachesCache.AddRange(_caches);
			_sortedCachesCache.Sort((global::Sekai.MusicScoreMaker.Ingame.Models.ClipboardCacheData a, global::Sekai.MusicScoreMaker.Ingame.Models.ClipboardCacheData b) => string.Compare(b.CreatedAt, a.CreatedAt));
			return _sortedCachesCache.AsReadOnly();
		}

		public void ClearAll()
		{
			global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.ClipboardCacheData> caches = _caches;
			int count = caches.Count;
			caches.Clear();
			Save();
		}

		private void Save()
		{
			try
			{
				global::Sekai.MusicScoreMaker.Ingame.Models.ClipboardCacheListData clipboardCacheListData = new global::Sekai.MusicScoreMaker.Ingame.Models.ClipboardCacheListData();
				clipboardCacheListData.Caches = _caches;
				bool flag = global::Sekai.PersistentDataUtility.Save(clipboardCacheListData);
			}
			catch (global::System.Exception arg)
			{
				global::CP.LogUtility.LogError($"クリップボードキャッシュの保存に失敗しました: {arg}");
			}
		}

		private void Load()
		{
			try
			{
				global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.ClipboardCacheData> list = global::Sekai.PersistentDataUtility.Load<global::Sekai.MusicScoreMaker.Ingame.Models.ClipboardCacheListData>()?.Caches;
				if (list == null)
				{
					list = new global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.ClipboardCacheData>();
				}
				_caches = list;
			}
			catch (global::System.Exception arg)
			{
				global::CP.LogUtility.LogError($"クリップボードキャッシュの読み込みに失敗しました: {arg}");
				_caches = new global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.ClipboardCacheData>();
			}
		}
	}
}
