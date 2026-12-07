using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserGachaTicket
	{
		[global::MessagePack.KeyAttribute("userId")]
		public long userId;

		[global::MessagePack.KeyAttribute("gachaTicketId")]
		public int gachaTicketId;

		[global::MessagePack.KeyAttribute("quantity")]
		public int quantity;
	}
}
