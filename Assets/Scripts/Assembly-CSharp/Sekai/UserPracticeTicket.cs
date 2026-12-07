using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserPracticeTicket
	{
		[global::MessagePack.KeyAttribute("userId")]
		public long userId;

		[global::MessagePack.KeyAttribute("practiceTicketId")]
		public int practiceTicketId;

		[global::MessagePack.KeyAttribute("quantity")]
		public int quantity;
	}
}
