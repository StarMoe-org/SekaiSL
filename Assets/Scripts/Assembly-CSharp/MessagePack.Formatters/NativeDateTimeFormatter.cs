using System;

namespace MessagePack.Formatters
{
	public sealed class NativeDateTimeFormatter : IMessagePackFormatter<global::System.DateTime>, IMessagePackFormatter
	{
		public static readonly NativeDateTimeFormatter Instance = new NativeDateTimeFormatter();

		public int Serialize(ref byte[] bytes, int offset, global::System.DateTime value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			return global::MessagePack.MessagePackBinary.WriteInt64(ref bytes, offset, ((global::System.DateTime)value).ToBinary());
		}

		public global::System.DateTime Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			if (global::MessagePack.MessagePackBinary.GetMessagePackType(bytes, offset) == global::MessagePack.MessagePackType.Extension)
			{
				if (DateTimeFormatter.Instance == null)
				{
					throw new global::System.NullReferenceException();
				}
				return ((DateTimeFormatter)null).Deserialize(bytes, offset, formatterResolver, out readSize);
			}
			return global::System.DateTime.FromBinary(global::MessagePack.MessagePackBinary.ReadInt64(bytes, offset, out readSize));
		}
	}
}
