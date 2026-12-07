using MessagePack;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserSerialCodeItemProcessRequest
	{
		[global::MessagePack.KeyAttribute("serialCodeItemId")]
		public int serialCodeItemId;
	}
}
