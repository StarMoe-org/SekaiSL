using MessagePack;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserHonorBackground
	{
		[global::MessagePack.KeyAttribute("honorBackgroundId")]
		public int honorBackgroundId;

		[global::MessagePack.KeyAttribute("obtainedAt")]
		public long obtainedAt;
	}
}
