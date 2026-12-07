using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserHonorRequest
	{
		[global::MessagePack.KeyAttribute("userId")]
		public long userId;

		[global::MessagePack.KeyAttribute("honorId1")]
		public int? honorId1;

		[global::MessagePack.KeyAttribute("honorId2")]
		public int? honorId2;

		[global::MessagePack.KeyAttribute("honorId3")]
		public int? honorId3;
	}
}
