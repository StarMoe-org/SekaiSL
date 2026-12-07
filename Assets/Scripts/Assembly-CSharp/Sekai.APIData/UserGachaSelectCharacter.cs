using MessagePack;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserGachaSelectCharacter
	{
		[global::MessagePack.KeyAttribute("gachaId")]
		public int gachaId;

		[global::MessagePack.KeyAttribute("gameCharacterId")]
		public int gameCharacterId;
	}
}
