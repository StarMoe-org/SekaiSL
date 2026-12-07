using MessagePack;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserMysekaiConvertItemHistory
	{
		[global::MessagePack.KeyAttribute("mysekaiConvertItemId")]
		public int mysekaiConvertItemId;

		[global::MessagePack.KeyAttribute("convertCount")]
		public int convertCount;

		[global::MessagePack.KeyAttribute("totalConvertCount")]
		public int totalConvertCount;

		[global::MessagePack.KeyAttribute("lastConvertStartAt")]
		public long lastConvertStartAt;
	}
}
