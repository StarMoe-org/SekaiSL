using Sekai;

namespace MessagePack.Formatters.Sekai
{
	public sealed class FilterEpisodeFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.CardList.FilterEpisode>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		public int Serialize(ref byte[] bytes, int offset, global::Sekai.CardList.FilterEpisode value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			return global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, offset, (int)value);
		}

		public global::Sekai.CardList.FilterEpisode Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			return (global::Sekai.CardList.FilterEpisode)global::MessagePack.MessagePackBinary.ReadInt32(bytes, offset, out readSize);
		}
	}
}
