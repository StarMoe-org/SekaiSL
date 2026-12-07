using MessagePack;
using Sekai.ApiData;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public sealed class UserWorldBloomSupportDeckUpdate
	{
		[global::MessagePack.KeyAttribute("isDeleted")]
		public bool isDeleted;

		[global::MessagePack.KeyAttribute("userWorldBloomSupportDeck")]
		public global::Sekai.ApiData.UserWorldBloomSupportDeck userWorldBloomSupportDeck;

		[global::MessagePack.SerializationConstructorAttribute]
		public UserWorldBloomSupportDeckUpdate()
		{
		}

		public UserWorldBloomSupportDeckUpdate(global::Sekai.ApiData.UserWorldBloomSupportDeck userWorldBloomSupportDeck, bool isDeleted = false)
		{
			this.userWorldBloomSupportDeck = userWorldBloomSupportDeck;
			this.isDeleted = isDeleted;
		}
	}
}
