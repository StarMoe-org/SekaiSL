using CP;
using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserCharacterMissionV2Status
	{
		[global::MessagePack.KeyAttribute("userId")]
		public long userId;

		[global::MessagePack.KeyAttribute("missionId")]
		public int missionId;

		[global::MessagePack.KeyAttribute("parameterGroupId")]
		public int parameterGroupId;

		[global::MessagePack.KeyAttribute("seq")]
		public int seq;

		[global::MessagePack.KeyAttribute("characterId")]
		public int characterId;

		[global::MessagePack.KeyAttribute("missionStatus")]
		public string missionStatus;

		
	}
}
