using CP;
using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MasterMusicVideoCharacter
	{
		[global::MessagePack.KeyAttribute("id")]
		public int id;

		[global::MessagePack.KeyAttribute("musicId")]
		public int musicId;

		[global::MessagePack.KeyAttribute("defaultMusicType")]
		public string defaultMusicType = string.Empty;

		[global::MessagePack.KeyAttribute("gameCharacterUnitId")]
		public int gameCharacterUnitId;

		[global::MessagePack.KeyAttribute("dancePriority")]
		public int dancePriority;

		[global::MessagePack.KeyAttribute("seq")]
		public int seq;

		[global::MessagePack.IgnoreMemberAttribute]
		public DefaultMusicType DefaultMusicType => global::CP.TextUtility.StringToEnum(defaultMusicType, DefaultMusicType.sekai);
	}
}
