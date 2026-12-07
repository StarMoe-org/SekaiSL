using MessagePack;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class DebugUserMysekaiObtainFixturesBulkRequest
	{
		[global::MessagePack.KeyAttribute("quantity")]
		public int quantity;

		[global::MessagePack.KeyAttribute("isContainAnotherColor")]
		public bool isContainAnotherColor;
	}
}
