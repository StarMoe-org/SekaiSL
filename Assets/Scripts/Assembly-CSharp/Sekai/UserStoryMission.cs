using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserStoryMission
	{
		[global::MessagePack.KeyAttribute("progress")]
		public int progress;
	}
}
