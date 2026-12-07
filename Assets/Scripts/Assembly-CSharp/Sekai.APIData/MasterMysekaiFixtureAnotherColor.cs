using MessagePack;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MasterMysekaiFixtureAnotherColor
	{
		[global::MessagePack.KeyAttribute("textureId")]
		public int textureId;

		[global::MessagePack.KeyAttribute("colorCode")]
		public string colorCode;
	}
}
