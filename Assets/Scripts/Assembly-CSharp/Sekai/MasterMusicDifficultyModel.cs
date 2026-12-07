using System;
using UnityEngine;

namespace Sekai
{
	public class MasterMusicDifficultyModel
	{
		internal readonly MasterMusicDifficulty _musicDifficulty;

		public int Id => _musicDifficulty.id;

		public int MusicId => _musicDifficulty.musicId;

		public int PlayLevel => _musicDifficulty.playLevel;

		public int TotalNoteCount => _musicDifficulty.totalNoteCount;

		public MusicDifficulty MusicDifficulty { get; }

		public bool IsAppend => MusicDifficulty == MusicDifficulty.append;

		public bool ExistsDifficulty
		{
			get
			{
				MasterMusicDifficulty musicDifficulty = _musicDifficulty;
				if (musicDifficulty != null)
				{
					return musicDifficulty.MusicDifficulty != MusicDifficulty.none;
				}
				return true;
			}
		}

		public MasterMusicDifficultyModel(MasterMusicDifficulty musicDifficulty)
		{
			if (musicDifficulty != null)
			{
				_musicDifficulty = musicDifficulty;
				MusicDifficulty musicDifficulty2;
				if (global::System.Enum.TryParse<MusicDifficulty>(_musicDifficulty.musicDifficulty, out var result))
				{
					musicDifficulty2 = result;
				}
				else
				{
					global::UnityEngine.Debug.LogError("invalid music difficulty: " + _musicDifficulty.musicDifficulty);
					musicDifficulty2 = MusicDifficulty.none;
				}
				MusicDifficulty = musicDifficulty2;
			}
			else
			{
				global::UnityEngine.Debug.LogError("musicDifficulty is null");
			}
		}
	}
}
