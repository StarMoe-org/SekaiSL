using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserSkillPracticeTicketList
	{
		[global::MessagePack.KeyAttribute("userSkillPracticeTickets")]
		public UserSkillPracticeTicket[] userSkillPracticeTickets;
	}
}
