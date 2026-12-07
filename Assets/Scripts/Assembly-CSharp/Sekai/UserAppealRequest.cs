using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserAppealRequest
	{
		[global::MessagePack.KeyAttribute("appealIds")]
		public int[] appealIds;
	}
}
