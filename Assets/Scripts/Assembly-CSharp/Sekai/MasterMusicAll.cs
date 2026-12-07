using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using MessagePack;
using Sekai.Extensions;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MasterMusicAll
	{
		[global::MessagePack.KeyAttribute("id")]
		public int id;

		[global::MessagePack.KeyAttribute("music")]
		public MasterMusic music;

		[global::MessagePack.KeyAttribute("musicArtist")]
		public MasterMusicArtist musicArtist;

		[global::MessagePack.KeyAttribute("musicDifficulties")]
		public MasterMusicDifficulty[] musicDifficulties;

		[global::MessagePack.KeyAttribute("musicVocals")]
		public MasterMusicVocal[] musicVocals;

		[global::MessagePack.KeyAttribute("musicAchievements")]
		public MasterMusicAchievement[] musicAchievements;

		[global::MessagePack.KeyAttribute("musicVideoCharacters")]
		public global::System.Collections.Generic.List<global::Sekai.MasterMusicVideoCharacter> musicVideoCharacters;

		[global::MessagePack.KeyAttribute("isLimitedTimeMusic")]
		public bool isLimitedTimeMusic;

		[global::MessagePack.IgnoreMemberAttribute]
		public string ArtistName
		{
			get
			{
				string text = musicArtist?.name;
				if (text == null)
				{
					text = string.Empty;
				}
				return text;
			}
		}

		public bool ExistDifficulty(MusicDifficulty difficulty)
		{
			return musicDifficulties.Any((MasterMusicDifficulty i) => i.MusicDifficulty == difficulty);
		}

		public MasterMusicDifficulty GetMasterMusicDifficulty(MusicDifficulty difficulty)
		{
			return musicDifficulties.FirstOrDefault((MasterMusicDifficulty x) => x.MusicDifficulty == difficulty);
		}

		public int GetPlayLevelByDifficulty(MusicDifficulty difficulty)
		{
			return musicDifficulties.FirstOrDefault((MasterMusicDifficulty x) => x.MusicDifficulty == difficulty)?.playLevel ?? 0;
		}

		public bool ContainsWord(string word)
		{
			if (string.IsNullOrEmpty(word))
			{
				return false;
			}
			if (!music.title.ContainsOptions(word, global::System.Globalization.CompareOptions.IgnoreCase | global::System.Globalization.CompareOptions.IgnoreKanaType | global::System.Globalization.CompareOptions.IgnoreWidth))
			{
				if (music.pronunciation.ContainsOptions(word, global::System.Globalization.CompareOptions.IgnoreCase | global::System.Globalization.CompareOptions.IgnoreKanaType | global::System.Globalization.CompareOptions.IgnoreWidth))
				{
					return true;
				}
				MasterMusicArtist masterMusicArtist = musicArtist;
				if (masterMusicArtist != null && masterMusicArtist.ContainsWord(word, global::System.Globalization.CompareOptions.IgnoreCase | global::System.Globalization.CompareOptions.IgnoreKanaType | global::System.Globalization.CompareOptions.IgnoreWidth))
				{
					return true;
				}
				if (music.lyricist.ContainsOptions(word, global::System.Globalization.CompareOptions.IgnoreCase | global::System.Globalization.CompareOptions.IgnoreKanaType | global::System.Globalization.CompareOptions.IgnoreWidth))
				{
					return true;
				}
				if (music.composer.ContainsOptions(word, global::System.Globalization.CompareOptions.IgnoreCase | global::System.Globalization.CompareOptions.IgnoreKanaType | global::System.Globalization.CompareOptions.IgnoreWidth))
				{
					return true;
				}
				return music.arranger.ContainsOptions(word, global::System.Globalization.CompareOptions.IgnoreCase | global::System.Globalization.CompareOptions.IgnoreKanaType | global::System.Globalization.CompareOptions.IgnoreWidth);
			}
			return true;
		}

		public global::System.Collections.Generic.IEnumerable<string> GetFilteredElementsByWord(string word)
		{
			global::System.Collections.Generic.List<string> list = new global::System.Collections.Generic.List<string>();
			if (!word.IsNullOrEmpty())
			{
				if (music.title.ContainsOptions(word, global::System.Globalization.CompareOptions.IgnoreCase | global::System.Globalization.CompareOptions.IgnoreKanaType | global::System.Globalization.CompareOptions.IgnoreWidth))
				{
					list.Add(music.title);
				}
				if (music.pronunciation.ContainsOptions(word, global::System.Globalization.CompareOptions.IgnoreCase | global::System.Globalization.CompareOptions.IgnoreKanaType | global::System.Globalization.CompareOptions.IgnoreWidth))
				{
					list.Add(music.pronunciation);
				}
				global::System.Collections.Generic.IEnumerable<string> enumerable = musicArtist?.GetFilteredElementsByWord(word, global::System.Globalization.CompareOptions.IgnoreCase | global::System.Globalization.CompareOptions.IgnoreKanaType | global::System.Globalization.CompareOptions.IgnoreWidth);
				if (enumerable == null)
				{
					enumerable = (string[])global::System.Linq.Enumerable.Empty<string>();
				}
				list.AddRange(enumerable);
				if (music.lyricist.ContainsOptions(word, global::System.Globalization.CompareOptions.IgnoreCase | global::System.Globalization.CompareOptions.IgnoreKanaType | global::System.Globalization.CompareOptions.IgnoreWidth))
				{
					list.Add(music.lyricist);
				}
				if (music.composer.ContainsOptions(word, global::System.Globalization.CompareOptions.IgnoreCase | global::System.Globalization.CompareOptions.IgnoreKanaType | global::System.Globalization.CompareOptions.IgnoreWidth))
				{
					list.Add(music.composer);
				}
				if (!music.arranger.ContainsOptions(word, global::System.Globalization.CompareOptions.IgnoreCase | global::System.Globalization.CompareOptions.IgnoreKanaType | global::System.Globalization.CompareOptions.IgnoreWidth))
				{
					return list;
				}
				list.Add(music.arranger);
			}
			return list;
		}
	}
}
