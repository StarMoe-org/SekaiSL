using Beebyte.Obfuscator;
using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	[global::Beebyte.Obfuscator.SkipAttribute]
	public class PrivateRoomNumberPatchRequest
	{
		[global::MessagePack.KeyAttribute("multiLiveLobbyId")]
		public int? multiLiveLobbyId;

		[global::MessagePack.KeyAttribute("parameter")]
		public string parameter;

		[global::MessagePack.KeyAttribute("liveRuleType")]
		public string liveRuleType;
	}
}
