using System;
using System.Collections.Generic;
using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MVCacheSettingData
	{
		[global::MessagePack.KeyAttribute("MVCacheSettingToggleIndexBy3D")]
		public int MVCacheSettingToggleIndexBy3D { get; set; }

		[global::MessagePack.KeyAttribute("MVCacheSettingToggleIndexBy2D")]
		public int MVCacheSettingToggleIndexBy2D { get; set; }

		[global::MessagePack.KeyAttribute("MVCacheSettingToggleIndexByOriginal")]
		public int MVCacheSettingToggleIndexByOriginal { get; set; }

		[global::MessagePack.KeyAttribute("Cache3DMVIds")]
		public global::System.Collections.Generic.List<int> Cache3DMVIds { get; set; }

		[global::MessagePack.KeyAttribute("Cache2DMVIds")]
		public global::System.Collections.Generic.List<int> Cache2DMVIds { get; set; }

		[global::MessagePack.KeyAttribute("Cache2DMVEntries")]
		public global::System.Collections.Generic.List<global::Sekai.MVCacheEntry> Cache2DMVEntries { get; set; }

		[global::MessagePack.KeyAttribute("CacheOriginalMVIds")]
		public global::System.Collections.Generic.List<int> CacheOriginalMVIds { get; set; }

		public void AddCache3DMVId(int id)
		{
			if (!Cache3DMVIds.Contains(id))
			{
				Cache3DMVIds.Add(id);
			}
		}

		public void AddCacheOriginalMVId(int id)
		{
			if (!CacheOriginalMVIds.Contains(id))
			{
				CacheOriginalMVIds.Add(id);
			}
		}

		public global::System.Collections.Generic.List<global::Sekai.MVCacheEntry> GetOrCreateCache2DMVEntries()
		{
			global::System.Collections.Generic.List<global::Sekai.MVCacheEntry> list = Cache2DMVEntries;
			if (list == null)
			{
				list = (Cache2DMVEntries = new global::System.Collections.Generic.List<global::Sekai.MVCacheEntry>());
			}
			return list;
		}

		public void AddCache2DMVEntry(int musicId, int variantId)
		{
			int musicId2 = musicId;
			int variantId2 = variantId;
			if (variantId == 0)
			{
				global::System.Collections.Generic.List<int> list = Cache2DMVIds;
				if (list != null)
				{
					bool flag = list.Remove(musicId);
				}
			}
			global::System.Collections.Generic.List<global::Sekai.MVCacheEntry> orCreateCache2DMVEntries = GetOrCreateCache2DMVEntries();
			if (!orCreateCache2DMVEntries.Exists((MVCacheEntry entry) => entry.MusicId == musicId2 && entry.VariantId == variantId2))
			{
				MVCacheEntry mVCacheEntry = new MVCacheEntry();
				mVCacheEntry.MusicId = musicId2;
				mVCacheEntry.VariantId = variantId2;
				orCreateCache2DMVEntries.Add(mVCacheEntry);
			}
		}

		public void SetCache2DMVEntries(global::System.Collections.Generic.List<global::Sekai.MVCacheEntry> entries)
		{
			Cache2DMVEntries = ((entries != null) ? entries : new global::System.Collections.Generic.List<global::Sekai.MVCacheEntry>());
		}

		public void SetCacheMVIds(MusicCategory category, global::System.Collections.Generic.List<int> ids)
		{
			switch (category)
			{
			case MusicCategory.mv:
				Cache3DMVIds = ids;
				break;
			case MusicCategory.mv_2d:
				Cache2DMVIds = ids;
				break;
			case MusicCategory.original:
				CacheOriginalMVIds = ids;
				break;
			}
		}

		public global::System.Collections.Generic.List<int> GetCacheMVIdsByCategory(MusicCategory category)
		{
			return category switch
			{
				MusicCategory.mv => Cache3DMVIds, 
				MusicCategory.mv_2d => Cache2DMVIds, 
				MusicCategory.original => CacheOriginalMVIds, 
				_ => throw new global::System.ArgumentOutOfRangeException($"unknown category : {category}"), 
			};
		}

		public int GetMVCacheSettingToggleIndexByCategory(MusicCategory category)
		{
			return category switch
			{
				MusicCategory.mv => MVCacheSettingToggleIndexBy3D, 
				MusicCategory.mv_2d => MVCacheSettingToggleIndexBy2D, 
				MusicCategory.original => MVCacheSettingToggleIndexByOriginal, 
				_ => throw new global::System.ArgumentOutOfRangeException($"unknown category : {category}"), 
			};
		}
	}
}
