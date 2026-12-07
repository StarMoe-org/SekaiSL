using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserGachaFreebie
	{
		[global::MessagePack.KeyAttribute("rarity")]
		public int rarity;

		[global::MessagePack.KeyAttribute("obtainedResources")]
		public UserResource[] obtainedResources;
	}
}
