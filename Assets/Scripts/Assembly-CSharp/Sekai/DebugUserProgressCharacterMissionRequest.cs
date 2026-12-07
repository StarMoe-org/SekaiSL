using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class DebugUserProgressCharacterMissionRequest
	{
		[global::MessagePack.KeyAttribute("userCharacterMissionV2Json")]
		public UserCharacterMissionV2 UserCharacterMissionV2;

		[global::MessagePack.KeyAttribute("seq")]
		public int seq;
	}
}
