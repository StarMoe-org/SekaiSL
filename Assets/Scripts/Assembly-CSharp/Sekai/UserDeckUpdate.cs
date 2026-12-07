using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public sealed class UserDeckUpdate
	{
		[global::MessagePack.KeyAttribute("isDeleted")]
		public bool isDeleted;

		[global::MessagePack.KeyAttribute("userDeck")]
		public UserDeck userDeck;

		[global::MessagePack.SerializationConstructorAttribute]
		public UserDeckUpdate()
		{
		}

		public UserDeckUpdate(UserDeck userDeck, bool isDeleted = false)
		{
			this.userDeck = userDeck;
			this.isDeleted = isDeleted;
		}
	}
}
