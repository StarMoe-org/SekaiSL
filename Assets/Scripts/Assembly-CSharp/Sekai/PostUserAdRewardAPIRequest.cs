using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class PostUserAdRewardAPIRequest
	{
		[global::MessagePack.KeyAttribute("gameCharacterId")]
		public int? gameCharacterId;
	}
}
