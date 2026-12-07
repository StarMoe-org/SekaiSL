using CP;
using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserMusicResult
	{
		public const string MUSIC_PLAY_TYPE_SOLO = "solo";

		public const string MUSIC_PLAY_TYPE_MULTI = "multi";

		public const string MUSIC_PLAY_RESULT_FULL_PERFECT = "full_perfect";

		public const string MUSIC_PLAY_RESULT_FULL_COMBO = "full_combo";

		public const string MUSIC_PLAY_RESULT_CLEAR = "clear";

		public const string MUSIC_PLAY_RESULT_NOT_CLEAR = "not_clear";

		[global::MessagePack.KeyAttribute("musicId")]
		public int musicId;

		[global::MessagePack.KeyAttribute("musicDifficultyType")]
		public string musicDifficultyType;

		[global::MessagePack.KeyAttribute("playType")]
		public string playType;

		[global::MessagePack.KeyAttribute("playResult")]
		public string playResult;

		[global::MessagePack.KeyAttribute("highScore")]
		public int highScore;

		[global::MessagePack.KeyAttribute("fullComboFlg")]
		public bool fullComboFlg;

		[global::MessagePack.KeyAttribute("fullPerfectFlg")]
		public bool fullPerfectFlg;

		[global::MessagePack.KeyAttribute("mvpCount")]
		public int mvpCount;

		[global::MessagePack.KeyAttribute("superStarCount")]
		public int superStarCount;

		[global::MessagePack.IgnoreMemberAttribute]
		public MusicDifficulty MusicDifficulty => global::CP.TextUtility.StringToEnum(musicDifficultyType, MusicDifficulty.none);

		[global::MessagePack.IgnoreMemberAttribute]
		public int ClearStatus
		{
			get
			{
				if (fullPerfectFlg)
				{
					return 4;
				}
				return fullComboFlg ? 3 : 2;
			}
		}

		[global::MessagePack.IgnoreMemberAttribute]
		public MusicPlayType MusicPlayType => global::CP.TextUtility.StringToEnum(playType, MusicPlayType.solo);
	}
}
