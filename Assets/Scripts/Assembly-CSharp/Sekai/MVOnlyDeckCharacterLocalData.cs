using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MVOnlyDeckCharacterLocalData
	{
		[global::MessagePack.KeyAttribute("memberIndex")]
		public int memberIndex;

		[global::MessagePack.KeyAttribute("characterId")]
		public int characterId;

		[global::MessagePack.KeyAttribute("cardId")]
		public int cardId;

		[global::MessagePack.KeyAttribute("unit")]
		public string unit;

		public MVOnlyDeckCharacterLocalData()
		{
		}

		public MVOnlyDeckCharacterLocalData(int memberIndex)
		{
			this.memberIndex = memberIndex;
		}
	}
}
