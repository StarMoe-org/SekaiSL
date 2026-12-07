using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserMvDeck
	{
		[global::MessagePack.KeyAttribute("DeckId")]
		public int DeckId;

		[global::MessagePack.KeyAttribute("Member6")]
		public int Member6;

		public UserMvDeck(int deckId, int member6)
		{
			DeckId = deckId;
			Member6 = member6;
		}
	}
}
