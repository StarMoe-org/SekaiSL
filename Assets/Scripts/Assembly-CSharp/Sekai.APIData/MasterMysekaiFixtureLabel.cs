using MessagePack;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MasterMysekaiFixtureLabel
	{
		[global::MessagePack.KeyAttribute("id")]
		public int id;

		[global::MessagePack.KeyAttribute("mysekaiFixtureLabelType")]
		public string mysekaiFixtureLabelType;

		[global::MessagePack.KeyAttribute("name")]
		public string name;
	}
}
