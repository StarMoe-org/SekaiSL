using MessagePack;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserMysekaiBlueprintShopPurchaseResponse
	{
		[global::MessagePack.KeyAttribute("obtainResource")]
		public global::Sekai.UserResource obtainResource;

		[global::MessagePack.KeyAttribute("updatedResources")]
		public global::Sekai.SuiteUser updatedResources;
	}
}
