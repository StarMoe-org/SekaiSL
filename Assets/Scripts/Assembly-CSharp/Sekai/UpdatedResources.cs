using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UpdatedResources
	{
		[global::MessagePack.KeyAttribute("userEventBreakTime")]
		public UserEventBreakTime userEventBreakTime;
	}
}
