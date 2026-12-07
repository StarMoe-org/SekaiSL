using MessagePack;
using Sekai.Constants;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserStreamingLiveTicket
	{
		[global::MessagePack.KeyAttribute("virtualLiveTicketId")]
		public int streamingLiveTicketeId;

		[global::MessagePack.KeyAttribute("quantity")]
		public int quantity;

		[global::MessagePack.KeyAttribute("totalQuantity")]
		public int totalQuantity;

		public UserResource CreateUserResourceFromThis()
		{
			return new UserResource(streamingLiveTicketeId, global::Sekai.Constants.ResourceType.virtual_live_ticket, 1, quantity);
		}
	}
}
