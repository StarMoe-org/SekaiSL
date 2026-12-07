using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserVirtualLivePamphlet
	{
		[global::MessagePack.KeyAttribute("virtualLivePamphletId")]
		public int virtualLivePamphletId;

		[global::MessagePack.KeyAttribute("quantity")]
		public int quantity;

		public UserResource CreateUserResourceFromThis()
		{
			int resourceId = virtualLivePamphletId;
			int num = quantity;
			UserResource userResource = new UserResource();
			userResource.resourceId = resourceId;
			userResource.resourceType = "virtual_live_pamphlet";
			userResource.resourceLevel = 1;
			userResource.quantity = num;
			return userResource;
		}
	}
}
