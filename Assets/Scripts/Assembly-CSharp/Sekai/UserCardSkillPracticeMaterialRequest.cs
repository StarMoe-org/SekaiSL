using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserCardSkillPracticeMaterialRequest
	{
		[global::MessagePack.KeyAttribute("costs")]
		public UserResource[] costs;
	}
}
