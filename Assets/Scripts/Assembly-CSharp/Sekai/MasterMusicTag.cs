using CP;
using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MasterMusicTag : global::MessagePack.IMessagePackSerializationCallbackReceiver
	{
		[global::MessagePack.KeyAttribute("musicId")]
		public int musicId;

		[global::MessagePack.KeyAttribute("musicTag")]
		public string musicTag;

		[global::MessagePack.KeyAttribute("seq")]
		public int seq;

		[global::MessagePack.IgnoreMemberAttribute]
		public MusicTag MusicTag { get; private set; }

		public void OnBeforeSerialize()
		{
		}

		public void OnAfterDeserialize()
		{
			MusicTag = global::CP.TextUtility.StringToEnum(musicTag, MusicTag.all);
		}
	}
}
