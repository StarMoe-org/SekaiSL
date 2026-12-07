using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserPracticeTicketList
	{
		[global::MessagePack.KeyAttribute("userPracticeTickets")]
		public UserPracticeTicket[] userPracticeTickets;
	}
}
