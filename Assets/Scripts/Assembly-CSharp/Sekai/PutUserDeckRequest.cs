using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public sealed class PutUserDeckRequest
	{
		[global::MessagePack.KeyAttribute("userDeckUpdates")]
		public UserDeckUpdate[] userDeckUpdates;

		[global::MessagePack.KeyAttribute("userWorldBloomSupportDeckUpdates")]
		public UserWorldBloomSupportDeckUpdate[] userWorldBloomSupportDeckUpdates;

		[global::MessagePack.KeyAttribute("mainDeckId")]
		public int? mainDeckId;
	}
}
