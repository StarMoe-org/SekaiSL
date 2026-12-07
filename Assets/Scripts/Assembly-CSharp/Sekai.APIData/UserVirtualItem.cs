using MessagePack;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserVirtualItem
	{
		[global::MessagePack.KeyAttribute("virtualItemId")]
		public int virtualItemId;

		[global::MessagePack.KeyAttribute("obtainedAt")]
		public long obtainedAt;
	}
}
