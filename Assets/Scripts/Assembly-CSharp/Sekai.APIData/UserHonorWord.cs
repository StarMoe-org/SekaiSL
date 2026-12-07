using MessagePack;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserHonorWord
	{
		[global::MessagePack.KeyAttribute("honorWordId")]
		public int honorWordId;

		[global::MessagePack.KeyAttribute("obtainedAt")]
		public long obtainedAt;
	}
}
