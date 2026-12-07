using System.Collections.Generic;
using CP;

namespace Sekai
{
	public sealed class ClientConfigMusicCacheNumModel
	{
		private const int ALL_MUSIC_CACHE_NUM = -1;

		public global::System.Collections.Generic.IReadOnlyDictionary<global::Sekai.MusicCacheNumType, int> MusicCacheNum { get; }

		public global::System.Collections.Generic.IReadOnlyDictionary<global::Sekai.MusicCacheNumType, string> MusicCacheNumTexts { get; }

		public ClientConfigMusicCacheNumModel()
		{
			MusicCacheNum = CreateMusicSaveNum();
			MusicCacheNumTexts = CreateMusicCacheNumTexts();
		}

		private global::System.Collections.Generic.IReadOnlyDictionary<global::Sekai.MusicCacheNumType, int> CreateMusicSaveNum()
		{
			global::System.Collections.Generic.Dictionary<global::Sekai.MusicCacheNumType, int> dictionary = new global::System.Collections.Generic.Dictionary<global::Sekai.MusicCacheNumType, int>();
			dictionary.Add(MusicCacheNumType.None, 0);
			dictionary.Add(MusicCacheNumType.CacheNum1, ClientConfig.MusicCacheNum.MusicCacheNum1);
			dictionary.Add(MusicCacheNumType.CacheNum2, ClientConfig.MusicCacheNum.MusicCacheNum2);
			dictionary.Add(MusicCacheNumType.CacheNum3, ClientConfig.MusicCacheNum.MusicCacheNum3);
			dictionary.Add(MusicCacheNumType.MusicsAll, -1);
			return dictionary;
		}

		private global::System.Collections.Generic.IReadOnlyDictionary<global::Sekai.MusicCacheNumType, string> CreateMusicCacheNumTexts()
		{
			global::System.Collections.Generic.Dictionary<global::Sekai.MusicCacheNumType, string> dictionary = new global::System.Collections.Generic.Dictionary<global::Sekai.MusicCacheNumType, string>();
			dictionary.Add(MusicCacheNumType.None, WordingManager.Get("WORD_MUSIC_SAVE_NONE"));
			dictionary.Add(MusicCacheNumType.CacheNum1, global::CP.TextUtility.FormatText(WordingManager.Get("WORD_MUSIC_SAVE_NUM_FORMAT"), MusicCacheNum[MusicCacheNumType.CacheNum1]));
			dictionary.Add(MusicCacheNumType.CacheNum2, global::CP.TextUtility.FormatText(WordingManager.Get("WORD_MUSIC_SAVE_NUM_FORMAT"), MusicCacheNum[MusicCacheNumType.CacheNum2]));
			dictionary.Add(MusicCacheNumType.CacheNum3, global::CP.TextUtility.FormatText(WordingManager.Get("WORD_MUSIC_SAVE_NUM_FORMAT"), MusicCacheNum[MusicCacheNumType.CacheNum3]));
			dictionary.Add(MusicCacheNumType.MusicsAll, WordingManager.Get("WORD_MUSIC_SAVE_ALL"));
			return dictionary;
		}
	}
}
