using System.Collections.Generic;
using MessagePack;

namespace Sekai.ImageCache
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class ImageCacheMetaInfos
	{
		[global::MessagePack.KeyAttribute("Metas")]
		public global::System.Collections.Generic.Dictionary<string, global::Sekai.ImageCache.ImageCacheMeta> Metas { get; set; }

		private void Initialize()
		{
			if (Metas == null)
			{
				Metas = new global::System.Collections.Generic.Dictionary<string, global::Sekai.ImageCache.ImageCacheMeta>();
			}
		}

		public bool HasCached(string assetName)
		{
			return Metas.ContainsKey(assetName);
		}

		public void Save()
		{
			global::Sekai.PersistentDataUtility.Save(this);
		}

		public void Load()
		{
			ImageCacheMetaInfos imageCacheMetaInfos = global::Sekai.PersistentDataUtility.Load<ImageCacheMetaInfos>();
			if (imageCacheMetaInfos == null)
			{
				imageCacheMetaInfos = new ImageCacheMetaInfos();
				imageCacheMetaInfos.Initialize();
			}
			Metas = imageCacheMetaInfos.Metas;
		}

		public bool AddCacheMeta(ImageCacheMeta meta)
		{
			bool flag = HasCached(meta.AssetName);
			global::System.Collections.Generic.Dictionary<string, global::Sekai.ImageCache.ImageCacheMeta> dictionary = Metas;
			string assetName = meta.AssetName;
			if (flag)
			{
				dictionary[assetName].ExpiredDate = meta.ExpiredDate;
			}
			else
			{
				dictionary[assetName] = meta;
			}
			return flag;
		}
	}
}
