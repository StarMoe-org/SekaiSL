using MessagePack;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserMysekaiConvertReceiveRequest
	{
		[global::MessagePack.KeyAttribute("receiveConvertCount")]
		public int receiveConvertCount;
	}
}
