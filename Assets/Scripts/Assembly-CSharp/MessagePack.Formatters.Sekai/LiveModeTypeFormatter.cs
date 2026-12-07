using Sekai;

namespace MessagePack.Formatters.Sekai
{
	public sealed class LiveModeTypeFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.LiveSettingData.LiveModeType>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		public int Serialize(ref byte[] bytes, int offset, global::Sekai.LiveSettingData.LiveModeType value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			return global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, offset, (int)value);
		}

		public global::Sekai.LiveSettingData.LiveModeType Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			return (global::Sekai.LiveSettingData.LiveModeType)global::MessagePack.MessagePackBinary.ReadInt32(bytes, offset, out readSize);
		}
	}
}
