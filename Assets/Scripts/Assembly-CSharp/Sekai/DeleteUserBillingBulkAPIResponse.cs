using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class DeleteUserBillingBulkAPIResponse
	{
		[global::MessagePack.KeyAttribute("productIds")]
		public string[] productIds;
	}
}
