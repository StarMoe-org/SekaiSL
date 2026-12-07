using MessagePack;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserGachaSelectCharacterRequest
	{
		[global::MessagePack.KeyAttribute("gameCharacterId")]
		public int gameCharacterId;
	}
}
