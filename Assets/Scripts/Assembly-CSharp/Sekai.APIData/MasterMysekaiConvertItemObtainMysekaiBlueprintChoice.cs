using MessagePack;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MasterMysekaiConvertItemObtainMysekaiBlueprintChoice
	{
		[global::MessagePack.KeyAttribute("id")]
		public int id;

		[global::MessagePack.KeyAttribute("name")]
		public string name;

		[global::MessagePack.KeyAttribute("mysekaiFixtureMainGenreGroupId")]
		public int mysekaiFixtureMainGenreGroupId;
	}
}
