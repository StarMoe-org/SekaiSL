using Sekai;

namespace MessagePack.Formatters.Sekai
{
	public sealed class StampViewPageFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.StampUtility.StampViewPage>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		public int Serialize(ref byte[] bytes, int offset, global::Sekai.StampUtility.StampViewPage value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			return global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, offset, (int)value);
		}

		public global::Sekai.StampUtility.StampViewPage Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			return (global::Sekai.StampUtility.StampViewPage)global::MessagePack.MessagePackBinary.ReadInt32(bytes, offset, out readSize);
		}
	}
}
