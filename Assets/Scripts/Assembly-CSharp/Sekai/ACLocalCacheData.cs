using Beebyte.Obfuscator;
using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	[global::Beebyte.Obfuscator.SkipAttribute]
	public class ACLocalCacheData
	{
		private static ACLocalCacheData cache;

		[global::MessagePack.KeyAttribute("LastSNCAt")]
		public long LastSNCAt { get; set; }

		public ACLocalCacheData()
		{
			LastSNCAt = 0L;
		}

		public static ACLocalCacheData LoadFromStorage()
		{
			ACLocalCacheData aCLocalCacheData = cache;
			if (aCLocalCacheData == null)
			{
				ACLocalCacheData aCLocalCacheData2 = PersistentDataUtility.Load<ACLocalCacheData>();
				if (aCLocalCacheData2 == null)
				{
					aCLocalCacheData2 = new ACLocalCacheData();
				}
				cache = aCLocalCacheData2;
				aCLocalCacheData = cache;
			}
			return aCLocalCacheData;
		}

		public static void DeleteCache()
		{
			cache = null;
		}

		[global::Beebyte.Obfuscator.SkipAttribute]
		public static void SaveToStorage(ACLocalCacheData data)
		{
			bool flag = PersistentDataUtility.Save(data);
			cache = null;
		}
	}
}
