using MessagePack;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserMysekaiFixture
	{
		[global::MessagePack.KeyAttribute("mysekaiFixtureId")]
		public int mysekaiFixtureId;

		[global::MessagePack.KeyAttribute("textureId")]
		public int textureId;

		[global::MessagePack.KeyAttribute("quantity")]
		public int quantity;

		[global::MessagePack.KeyAttribute("lastObtainedAt")]
		public long lastObtainedAt;
	}
}
