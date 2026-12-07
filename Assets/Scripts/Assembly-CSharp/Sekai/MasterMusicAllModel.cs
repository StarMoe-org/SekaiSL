using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using CP;
using CP.Extensions;
using JetBrains.Annotations;
using Sekai.ApiData;
using Sekai.Extensions;
using UnityEngine;

namespace Sekai
{
	public class MasterMusicAllModel
	{
		private MasterMusicModel _masterMusic;

		private global::System.Collections.Generic.IReadOnlyList<global::Sekai.MasterMusicDifficultyModel> _musicDifficulties;

		private global::System.Collections.Generic.IReadOnlyList<global::Sekai.MasterMusicVocalModel> _musicVocals;

		private global::System.Collections.Generic.IReadOnlyList<global::Sekai.MasterMusicVideoCharacterModel> _musicVideoCharacters;

		public int Id => MasterMusicAll?.id ?? 0;

		public MasterMusicModel Music
		{
			get
			{
				MasterMusicModel masterMusicModel = _masterMusic;
				if (masterMusicModel == null)
				{
					masterMusicModel = (_masterMusic = new MasterMusicModel(MasterMusicAll.music));
				}
				return masterMusicModel;
			}
		}

		public global::System.Collections.Generic.IReadOnlyList<global::Sekai.MasterMusicDifficultyModel> MusicDifficulties
		{
			get
			{
				global::System.Collections.Generic.IReadOnlyList<global::Sekai.MasterMusicDifficultyModel> readOnlyList = _musicDifficulties;
				if (readOnlyList == null)
				{
					readOnlyList = (_musicDifficulties = MasterMusicAll.musicDifficulties.Select((MasterMusicDifficulty musicDifficulty) => new MasterMusicDifficultyModel(musicDifficulty)).ToList());
				}
				return readOnlyList;
			}
		}

		public int MusicDifficultyCount => MusicDifficulties.Count;

		public global::System.Collections.Generic.IReadOnlyList<global::Sekai.MasterMusicVocalModel> MusicVocals
		{
			get
			{
				global::System.Collections.Generic.IReadOnlyList<global::Sekai.MasterMusicVocalModel> readOnlyList = _musicVocals;
				if (readOnlyList == null)
				{
					readOnlyList = (_musicVocals = MasterMusicAll.musicVocals.Select((MasterMusicVocal musicVocals) => new MasterMusicVocalModel(musicVocals)).ToList());
				}
				return readOnlyList;
			}
		}

		public bool ExistsMultipleMusicVocals => MusicVocals.Count > 1;

		public MasterMusicAchievement[] MusicAchievements => MasterMusicAll.musicAchievements;

		public global::System.Collections.Generic.IReadOnlyList<global::Sekai.MasterMusicVideoCharacterModel> MusicVideoCharacters
		{
			get
			{
				global::System.Collections.Generic.IReadOnlyList<global::Sekai.MasterMusicVideoCharacterModel> readOnlyList = _musicVideoCharacters;
				if (readOnlyList == null)
				{
					readOnlyList = (_musicVideoCharacters = MasterMusicAll.musicVideoCharacters.Select((MasterMusicVideoCharacter musicVideoCharacter) => new MasterMusicVideoCharacterModel(musicVideoCharacter)).ToList());
				}
				return readOnlyList;
			}
		}

		public MasterMusicAll MasterMusicAll { get; }

		private MasterMusicArtist MusicArtist => MasterMusicAll.musicArtist;

		public string ArtistName
		{
			get
			{
				string text = MasterMusicAll.musicArtist?.name;
				if (text == null)
				{
					text = string.Empty;
				}
				return text;
			}
		}

		public float FillerSec => Music?.MasterMusic.fillerSec ?? 0f;

		public bool IsLimitedTimeMusic => MasterMusicAll.isLimitedTimeMusic;

		public MasterCollaborationModeModel CollaborationMode { get; }

		public bool ExistsCollaborationMode => CollaborationMode != null;

		public bool IsForVirtualSinger => MusicVocals?.All((MasterMusicVocalModel x) =>
		{
			MusicVocalType musicVocalType = x.MusicVocalType;
			return musicVocalType != MusicVocalType.sekai && musicVocalType != MusicVocalType.instrumental;
		}) ?? false;

		public bool ExistsAppend => ExistDifficulty(MusicDifficulty.append);

		public MasterMusicAllModel(MasterMusicAll masterMusicAll)
		{
			if (masterMusicAll != null)
			{
				MasterMusicAll = masterMusicAll;
				CollaborationMode = GetMasterCollaborationModeModel();
			}
			else
			{
				global::UnityEngine.Debug.LogError("master music all is null");
			}
		}

		public MusicDifficulty GetDefaultDifficulty()
		{
			return MusicDifficulties.OrderByDescending((MasterMusicDifficultyModel x) => x._musicDifficulty.id).FirstOrDefault()?.MusicDifficulty ?? MusicDifficulty.none;
		}

		public bool ExistDifficulty(MusicDifficulty difficulty)
		{
			return MusicDifficulties.Any((MasterMusicDifficultyModel i) => i.MusicDifficulty == difficulty);
		}

		public MasterMusicDifficultyModel GetMasterMusicDifficulty(MusicDifficulty difficulty)
		{
			return MusicDifficulties.FirstOrDefault((MasterMusicDifficultyModel x) => x.MusicDifficulty == difficulty);
		}

		public int GetPlayLevelByDifficulty(MusicDifficulty difficulty)
		{
			return MusicDifficulties.FirstOrDefault((MasterMusicDifficultyModel x) => x.MusicDifficulty == difficulty)?._musicDifficulty.playLevel ?? 0;
		}

		public MasterMusicVocalModel GetMusicVocalModel(int vocalId)
		{
			return MusicVocals.FirstOrDefault((MasterMusicVocalModel data) => data.MasterMusicVocal.id == vocalId);
		}

		public bool ContainsWord(string word)
		{
			if (string.IsNullOrEmpty(word))
			{
				return false;
			}
			if (!Music.MasterMusic.title.RemoveSpace().ContainsOptions(word, global::System.Globalization.CompareOptions.IgnoreCase | global::System.Globalization.CompareOptions.IgnoreKanaType | global::System.Globalization.CompareOptions.IgnoreWidth))
			{
				if (Music.MasterMusic.pronunciation.RemoveSpace().ContainsOptions(word, global::System.Globalization.CompareOptions.IgnoreCase | global::System.Globalization.CompareOptions.IgnoreKanaType | global::System.Globalization.CompareOptions.IgnoreWidth))
				{
					return true;
				}
				MasterMusicArtist musicArtist = MasterMusicAll.musicArtist;
				if (musicArtist != null && musicArtist.ContainsWord(word, global::System.Globalization.CompareOptions.IgnoreCase | global::System.Globalization.CompareOptions.IgnoreKanaType | global::System.Globalization.CompareOptions.IgnoreWidth))
				{
					return true;
				}
				if (Music.MasterMusic.lyricist.RemoveSpace().ContainsOptions(word, global::System.Globalization.CompareOptions.IgnoreCase | global::System.Globalization.CompareOptions.IgnoreKanaType | global::System.Globalization.CompareOptions.IgnoreWidth))
				{
					return true;
				}
				if (Music.MasterMusic.composer.RemoveSpace().ContainsOptions(word, global::System.Globalization.CompareOptions.IgnoreCase | global::System.Globalization.CompareOptions.IgnoreKanaType | global::System.Globalization.CompareOptions.IgnoreWidth))
				{
					return true;
				}
				return Music.MasterMusic.arranger.RemoveSpace().ContainsOptions(word, global::System.Globalization.CompareOptions.IgnoreCase | global::System.Globalization.CompareOptions.IgnoreKanaType | global::System.Globalization.CompareOptions.IgnoreWidth);
			}
			return true;
		}

		[global::JetBrains.Annotations.CanBeNullAttribute]
		private MasterCollaborationModeModel GetMasterCollaborationModeModel()
		{
			if (MasterMusicAll.isLimitedTimeMusic)
			{
				global::Sekai.ApiData.MasterLimitedTimeMusic masterLimitedTimeMusic = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterLimitedTimeMusic(MasterMusicAll.music.id);
				if (masterLimitedTimeMusic == null)
				{
					return null;
				}
				if (masterLimitedTimeMusic.collaborationModeId < 1)
				{
					return null;
				}
				global::Sekai.ApiData.MasterCollaborationMode masterCollaborationMode = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterCollaborationMode(masterLimitedTimeMusic.collaborationModeId);
				if (masterCollaborationMode == null)
				{
					return null;
				}
				return new MasterCollaborationModeModel(masterCollaborationMode);
			}
			return null;
		}
	}
}
