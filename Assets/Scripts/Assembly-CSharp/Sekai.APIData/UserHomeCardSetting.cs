using MessagePack;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserHomeCardSetting
	{
		[global::MessagePack.KeyAttribute("isDefaultDisplay")]
		public bool isDefaultDisplay;
	}
}
