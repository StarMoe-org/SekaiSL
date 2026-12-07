using MessagePack;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserPlayerFrameAttach
	{
		[global::MessagePack.KeyAttribute("playerFrameId")]
		public int playerFrameId;

		[global::MessagePack.KeyAttribute("attachStatus")]
		public string attachStatus;
	}
}
