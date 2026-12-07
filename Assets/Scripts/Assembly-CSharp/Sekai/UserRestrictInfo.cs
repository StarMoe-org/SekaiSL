using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserRestrictInfo
	{
		[global::MessagePack.KeyAttribute("isRestrictDeviceTransfer")]
		public bool isRestrictDeviceTransfer;

		[global::MessagePack.KeyAttribute("restrictEndAt")]
		public long restrictEndAt;

		[global::MessagePack.KeyAttribute("restTransferCount")]
		public int restTransferCount;

		[global::MessagePack.KeyAttribute("isWorldBloomChapter")]
		public bool isWorldBloomChapter;

		[global::MessagePack.KeyAttribute("restrictRank")]
		public long? restrictRank;

		[global::MessagePack.KeyAttribute("gameCharacterId")]
		public int? gameCharacterId;
	}
}
