using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class ChallengeLiveDetail
	{
		[global::MessagePack.KeyAttribute("id")]
		public int id;

		[global::MessagePack.KeyAttribute("challengeLiveId")]
		public int challengeLiveId;

		[global::MessagePack.KeyAttribute("challengeLiveType")]
		public string challengeLiveType;
	}
}
