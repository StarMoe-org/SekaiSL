using CP;
using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MasterMusicDifficulty : global::MessagePack.IMessagePackSerializationCallbackReceiver
	{
		[global::MessagePack.IgnoreMemberAttribute]
		public const int INVALID_ID = -1;

		[global::MessagePack.KeyAttribute("id")]
		public int id;

		[global::MessagePack.KeyAttribute("musicId")]
		public int musicId;

		[global::MessagePack.KeyAttribute("musicDifficulty")]
		public string musicDifficulty;

		[global::MessagePack.KeyAttribute("playLevel")]
		public int playLevel;

		[global::MessagePack.KeyAttribute("totalNoteCount")]
		public int totalNoteCount;

		[global::MessagePack.IgnoreMemberAttribute]
		public MusicDifficulty MusicDifficulty => global::CP.TextUtility.StringToEnum(musicDifficulty, MusicDifficulty.none);

		public void OnBeforeSerialize()
		{
		}

		public void OnAfterDeserialize()
		{
			string text = musicDifficulty;
			musicDifficulty = ((text == null) ? null : string.Intern(text));
		}
	}
}
