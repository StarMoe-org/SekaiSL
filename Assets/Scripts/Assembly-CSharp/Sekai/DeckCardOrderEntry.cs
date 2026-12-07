using Beebyte.Obfuscator;
using MessagePack;

namespace Sekai
{
	[global::Beebyte.Obfuscator.SkipAttribute]
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public struct DeckCardOrderEntry
	{
		[global::MessagePack.KeyAttribute("CardId")]
		public int CardId { get; set; }

		[global::MessagePack.KeyAttribute("SetOrder")]
		public int SetOrder { get; set; }

		[global::MessagePack.KeyAttribute("DeckIndex")]
		public int DeckIndex { get; set; }
	}
}
