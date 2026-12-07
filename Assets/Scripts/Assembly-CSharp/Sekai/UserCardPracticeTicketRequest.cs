using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserCardPracticeTicketRequest
	{
		[global::MessagePack.KeyAttribute("costs")]
		public UserResource[] costs;
	}
}
