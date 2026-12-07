using MessagePack;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MasterCustomProfileGachaShopGameCharacter
	{
		[global::MessagePack.KeyAttribute("id")]
		public int id;

		[global::MessagePack.KeyAttribute("customProfileGachaShopId")]
		public int customProfileGachaShopId;

		[global::MessagePack.KeyAttribute("gameCharacterId")]
		public int gameCharacterId;
	}
}
