using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserCardSkillPracticeTicketRequest
	{
		[global::MessagePack.KeyAttribute("costs")]
		public UserResource[] costs;
	}
}
