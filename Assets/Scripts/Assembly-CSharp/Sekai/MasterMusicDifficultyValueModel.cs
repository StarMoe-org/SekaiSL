using System;

namespace Sekai
{
	public struct MasterMusicDifficultyValueModel
	{
		public int Id;

		public MusicDifficulty MusicDifficulty;

		public bool IsAppend;

		public int MusicId;

		public int PlayLevel;

		public MasterMusicDifficultyValueModel(MasterMusicDifficulty musicDifficulty)
		{
			this = default;
			Id = musicDifficulty.id;
			MusicId = musicDifficulty.musicId;
			PlayLevel = musicDifficulty.playLevel;
			bool isAppend;
			if (global::System.Enum.TryParse<MusicDifficulty>(musicDifficulty.musicDifficulty, out MusicDifficulty))
			{
				isAppend = MusicDifficulty == MusicDifficulty.append;
			}
			else
			{
				MusicDifficulty = MusicDifficulty.none;
				isAppend = false;
			}
			IsAppend = isAppend;
		}

		public override int GetHashCode()
		{
			return Id;
		}

		public override bool Equals(object obj)
		{
			if (obj != null && obj is MasterMusicDifficultyValueModel)
			{
				int id = ((MasterMusicDifficultyValueModel)obj).Id;
				return Id == id;
			}
			return false;
		}
	}
}
