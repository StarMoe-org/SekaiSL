using System.Collections.Generic;
using Beebyte.Obfuscator;
using MessagePack;

namespace Sekai
{
	[global::Beebyte.Obfuscator.SkipAttribute]
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MusicSettingDataList
	{
		private static MusicSettingDataList cache;

		[global::MessagePack.KeyAttribute("MusicSettings")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.MusicSettingData> MusicSettings { get; set; }

		public static MusicSettingDataList LoadFromStorage()
		{
			MusicSettingDataList musicSettingDataList = cache;
			if (musicSettingDataList == null)
			{
				MusicSettingDataList musicSettingDataList2 = PersistentDataUtility.Load<MusicSettingDataList>();
				if (musicSettingDataList2 == null)
				{
					musicSettingDataList2 = new MusicSettingDataList();
					musicSettingDataList2.MusicSettings = new global::System.Collections.Generic.Dictionary<int, global::Sekai.MusicSettingData>();
				}
				cache = musicSettingDataList2;
				musicSettingDataList = cache;
			}
			return musicSettingDataList;
		}

		public static void DeleteCache()
		{
			cache = null;
		}

		[global::Beebyte.Obfuscator.SkipAttribute]
		public static void SaveToStorage(MusicSettingDataList data)
		{
			bool flag = PersistentDataUtility.Save(data);
			cache = null;
		}

		public MusicSettingData GetOrCreateSettingData(int musicId)
		{
			if (!MusicSettings.ContainsKey(musicId))
			{
				MusicSettingData musicSettingData = new MusicSettingData();
				musicSettingData.Init();
				MusicSettings.Add(musicId, musicSettingData);
			}
			return MusicSettings[musicId];
		}
	}
}
