using MessagePack;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserMysekaiConvertStartRequest
	{
		[global::MessagePack.KeyAttribute("mysekaiConvertItemId")]
		public int mysekaiConvertItemId;

		[global::MessagePack.KeyAttribute("convertCount")]
		public int convertCount;

		[global::MessagePack.KeyAttribute("choiceId")]
		public int choiceId;
	}
}
