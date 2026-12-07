using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserBoostReceivables
	{
		[global::MessagePack.KeyAttribute("boostReceivableId")]
		public string boostReceivableId;
	}
}
