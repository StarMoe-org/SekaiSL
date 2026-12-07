using MessagePack;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MasterMysekaiCharacterTalkSoloAction
	{
		[global::MessagePack.KeyAttribute("id")]
		public int id;

		[global::MessagePack.KeyAttribute("gameCharacterUnitId")]
		public int gameCharacterUnitId;

		[global::MessagePack.KeyAttribute("lua")]
		public string lua;
	}
}
