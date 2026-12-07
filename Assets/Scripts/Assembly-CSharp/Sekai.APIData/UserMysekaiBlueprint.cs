using MessagePack;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserMysekaiBlueprint
	{
		[global::MessagePack.KeyAttribute("mysekaiBlueprintId")]
		public int mysekaiBlueprintId;

		[global::MessagePack.KeyAttribute("obtainedAt")]
		public long obtainedAt;
	}
}
