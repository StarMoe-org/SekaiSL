using Beebyte.Obfuscator;
using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	[global::Beebyte.Obfuscator.SkipAttribute]
	public class MusicCacheSettingData
	{
		[global::MessagePack.KeyAttribute("CacheNumType")]
		public MusicCacheNumType CacheNumType { get; set; }

		[global::MessagePack.KeyAttribute("CachedMusicIds")]
		public int[] CachedMusicIds { get; set; }

		public static MusicCacheSettingData LoadFromStorage()
		{
			return PersistentDataUtility.Load<MusicCacheSettingData>();
		}

		public static void SaveToStorage(MusicCacheNumType cacheNumType, int[] cachedMusicIds)
		{
			MusicCacheSettingData musicCacheSettingData = new MusicCacheSettingData();
			musicCacheSettingData.CachedMusicIds = cachedMusicIds;
			musicCacheSettingData.CacheNumType = cacheNumType;
			PersistentDataUtility.Save(musicCacheSettingData);
		}

		public static void Delete()
		{
			PersistentDataUtility.Delete<MusicCacheSettingData>();
		}
	}
}
