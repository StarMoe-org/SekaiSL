using MessagePack;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserSerialCodeItem
	{
		[global::MessagePack.KeyAttribute("serialCodeItemId")]
		public int serialCodeItemId;
	}
}
