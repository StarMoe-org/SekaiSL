namespace Sekai
{
	public class UserShopRequest
	{
		public int shopId;

		public int shopItemId;

		public UserShopRequest(int shopId, int shopItemId)
		{
			this.shopId = shopId;
			this.shopItemId = shopItemId;
		}
	}
}
