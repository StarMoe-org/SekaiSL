using System;

namespace Sekai.Extensions
{
	public static class MusicDifficultyExtensions
	{
		public static bool IsAppend(this global::Sekai.MusicDifficulty self)
		{
			return self == global::Sekai.MusicDifficulty.append;
		}

		public static bool IsValid(this global::Sekai.MusicDifficulty self)
		{
			return self != global::Sekai.MusicDifficulty.none;
		}

		public static string ToDifficultyString(this global::Sekai.MusicDifficulty self, bool isUpper = true)
		{
			if ((uint)(self + -1) < 6u)
			{
				if (isUpper)
				{
					return (self switch
					{
						global::Sekai.MusicDifficulty.easy => "EASY", 
						global::Sekai.MusicDifficulty.normal => "NORMAL", 
						global::Sekai.MusicDifficulty.hard => "HARD", 
						global::Sekai.MusicDifficulty.expert => "EXPERT", 
						global::Sekai.MusicDifficulty.master => "MASTER", 
						_ => "APPEND", 
					}).ToUpperInvariant();
				}
				return (self switch
				{
					global::Sekai.MusicDifficulty.easy => "EASY", 
					global::Sekai.MusicDifficulty.normal => "NORMAL", 
					global::Sekai.MusicDifficulty.hard => "HARD", 
					global::Sekai.MusicDifficulty.expert => "EXPERT", 
					global::Sekai.MusicDifficulty.master => "MASTER", 
					_ => "APPEND", 
				}).ToLowerInvariant();
			}
			throw new global::System.ArgumentOutOfRangeException("self", self, null);
		}
	}
}
