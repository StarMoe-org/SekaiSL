using MessagePack;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MasterMysekaiFixturePlant
	{
		[global::MessagePack.KeyAttribute("id")]
		public int id;

		[global::MessagePack.KeyAttribute("beforeMysekaiFixtureId")]
		public int beforeMysekaiFixtureId;

		[global::MessagePack.KeyAttribute("afterMysekaiFixtureId")]
		public int afterMysekaiFixtureId;

		[global::MessagePack.KeyAttribute("growthMin")]
		public int growthMin;
	}
}
