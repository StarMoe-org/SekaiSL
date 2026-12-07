using MessagePack;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MasterMysekaiRecycleResource
	{
		[global::MessagePack.KeyAttribute("id")]
		public int id;

		[global::MessagePack.KeyAttribute("resourceType")]
		public string resourceType;

		[global::MessagePack.KeyAttribute("resourceId")]
		public int resourceId;

		[global::MessagePack.KeyAttribute("resourceBoxId")]
		public int resourceBoxId;
	}
}
