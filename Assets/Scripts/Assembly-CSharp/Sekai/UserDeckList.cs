using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserDeckList
	{
		[global::MessagePack.KeyAttribute("userDecks")]
		public UserDeck[] userDecks;
	}
}
