using MessagePack;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MasterPlayerFrame
	{
		[global::MessagePack.KeyAttribute("id")]
		public int id;

		[global::MessagePack.KeyAttribute("seq")]
		public int seq;

		[global::MessagePack.KeyAttribute("playerFrameGroupId")]
		public int playerFrameGroupId;

		[global::MessagePack.KeyAttribute("description")]
		public string description;

		[global::MessagePack.KeyAttribute("gameCharacterId")]
		public int gameCharacterId;

		[global::MessagePack.KeyAttribute("partsCount")]
		public int partsCount;
	}
}
