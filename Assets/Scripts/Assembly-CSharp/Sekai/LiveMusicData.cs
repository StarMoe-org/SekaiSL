using System;
using System.Linq;
using System.Runtime.CompilerServices;
using CP;
using JetBrains.Annotations;
using Sekai.ApiData;
using Sekai.Live;

namespace Sekai
{
	public class LiveMusicData
	{
		public enum CollaborationModeState
		{
			Off,
			On
		}

		private global::Sekai.Live.MusicScore musicScore;

		private int cachedCustomTotalNoteCount;

		public MasterMusic Music { get; set; }

		public bool IsCollaboration => Collaboration != null;

		public MasterMusicCollaboration Collaboration { get; set; }

		public MasterMusicDifficulty Difficulty { get; }

		public MusicDifficulty DifficultyEnum { get; }

		public string DifficultyString { get; }

		public MasterMusicVocal Vocal { get; set; }

		public MasterPlayLevelScore Score { get; set; }

		public bool IsTestPlay { get; set; }

		public global::Sekai.Live.MusicScore MusicScore
		{
			get
			{
				return musicScore;
			}
			set
			{
				this.musicScore = value;
				global::Sekai.Live.MusicScore musicScore = this.musicScore;
				LiveMusicData liveMusicData;
				int num;
				if (musicScore == null)
				{
					liveMusicData = this;
					num = 0;
				}
				else
				{
					global::Sekai.Live.NoteBase[] noteArray = musicScore.NoteArray;
					if (noteArray != null)
					{
						int value2 = noteArray.SelectMany((global::Sekai.Live.NoteBase x) => x.NoteList.Where((global::Sekai.Live.NoteBase y) => y.HasJudgment)).Count();
						int? num2 = null;
						num2 = value2;
						LiveMusicData obj = ((musicScore != null) ? this : null);
						num = num2.GetValueOrDefault();
						liveMusicData = obj;
					}
					else
					{
						liveMusicData = this;
						num = 0;
					}
				}
				liveMusicData.cachedCustomTotalNoteCount = num;
			}
		}

		public long StartMusicTimeMs { get; set; }

		public bool PlayStartEffectEnabled { get; set; } = true;

		public MasterCollaborationModeModel CollaborationMode { get; private set; }

		public CollaborationModeState CollaboModeState { get; private set; }

		public bool IsUseCustomScore { get; set; }

		public int CustomPlayLevel { get; set; }

		public int PlayLevel
		{
			get
			{
				if (IsUseCustomScore)
				{
					return CustomPlayLevel;
				}
				return Difficulty?.playLevel ?? 0;
			}
		}

		public int TotalNoteCount
		{
			get
			{
				if (IsUseCustomScore)
				{
					return cachedCustomTotalNoteCount;
				}
				return Difficulty?.totalNoteCount ?? 0;
			}
		}

		public LiveMusicData(int musicId, string difficulty, int vocalId, string liveType, CollaborationModeState collaboModeState)
		{
			try
			{
				MasterMusicAll masterMusicAll = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMusicAll(musicId);
				Music = masterMusicAll.music;
				Collaboration = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMusicCollaboration(Music.musicCollaborationId);
				Difficulty = masterMusicAll.musicDifficulties.FirstOrDefault((MasterMusicDifficulty x) => x.musicDifficulty == difficulty);
				DifficultyString = difficulty;
				DifficultyEnum = global::CP.TextUtility.StringToEnum(DifficultyString, MusicDifficulty.none);
				Vocal = masterMusicAll.musicVocals.FirstOrDefault((MasterMusicVocal x) => x.id == vocalId);
				MasterMusicAllModel musicAllModel = new MasterMusicAllModel(masterMusicAll);
				global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(MusicUtility).TypeHandle);
				Score = MusicUtility.GetPlayLevelScore(musicAllModel, liveType);
				CollaborationMode = GetMasterCollaborationMode(masterMusicAll);
			}
			catch (global::System.Exception exception)
			{
				global::CP.LogUtility.LogException(exception);
				return;
			}
			CollaboModeState = collaboModeState;
		}

		[global::JetBrains.Annotations.CanBeNullAttribute]
		private MasterCollaborationModeModel GetMasterCollaborationMode(MasterMusicAll musicAll)
		{
			if (musicAll.isLimitedTimeMusic)
			{
				global::Sekai.ApiData.MasterLimitedTimeMusic masterLimitedTimeMusic = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterLimitedTimeMusic(musicAll.music.id);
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
