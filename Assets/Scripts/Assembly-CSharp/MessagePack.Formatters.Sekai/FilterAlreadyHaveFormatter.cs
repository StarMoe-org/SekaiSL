using Sekai;

namespace MessagePack.Formatters.Sekai
{
	public sealed class FilterAlreadyHaveFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.CharaTicketItemFilterDialog.FilterAlreadyHave>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		public int Serialize(ref byte[] bytes, int offset, global::Sekai.CharaTicketItemFilterDialog.FilterAlreadyHave value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			return global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, offset, (int)value);
		}

		public global::Sekai.CharaTicketItemFilterDialog.FilterAlreadyHave Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			return (global::Sekai.CharaTicketItemFilterDialog.FilterAlreadyHave)global::MessagePack.MessagePackBinary.ReadInt32(bytes, offset, out readSize);
		}
	}
}
