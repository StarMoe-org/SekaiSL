using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class ExampleResponse
	{
		[global::MessagePack.KeyAttribute("id")]
		public uint Id { get; set; }

		[global::MessagePack.KeyAttribute("seq")]
		public uint Seq { get; set; }

		[global::MessagePack.KeyAttribute("text")]
		public string Text { get; set; }

		[global::MessagePack.KeyAttribute("date")]
		public ulong Date { get; set; }
	}
}
