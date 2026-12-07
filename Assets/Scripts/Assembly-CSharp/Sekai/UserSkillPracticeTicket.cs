using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserSkillPracticeTicket
	{
		[global::MessagePack.KeyAttribute("userId")]
		public long userId;

		[global::MessagePack.KeyAttribute("skillPracticeTicketId")]
		public int skillPracticeTicketId;

		[global::MessagePack.KeyAttribute("quantity")]
		public int quantity;
	}
}
