using MessagePack;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MasterPlayerFramePart
	{
		[global::MessagePack.KeyAttribute("id")]
		public int id;

		[global::MessagePack.KeyAttribute("seq")]
		public int seq;

		[global::MessagePack.KeyAttribute("playerFrameGroupId")]
		public int playerFrameGroupId;

		[global::MessagePack.KeyAttribute("gameCharacterId")]
		public int gameCharacterId;
	}
}
