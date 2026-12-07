using CP;
using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MasterGachaCharacterBonus
	{
		[global::MessagePack.KeyAttribute("id")]
		public int id;

		[global::MessagePack.KeyAttribute("groupId")]
		public int groupId;

		[global::MessagePack.KeyAttribute("gameCharacterId")]
		public int gameCharacterId;

		[global::MessagePack.KeyAttribute("rarity")]
		public int rarity;

		[global::MessagePack.KeyAttribute("emissionType")]
		public string emissionType;

		[global::MessagePack.KeyAttribute("resourceBoxId")]
		public int resourceBoxId;

		

		

		
	}
}
