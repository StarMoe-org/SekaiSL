using System;
using MessagePack.Internal;

namespace MessagePack.Formatters
{
	public sealed class GuidFormatter : IMessagePackFormatter<global::System.Guid>, IMessagePackFormatter
	{
		public static readonly IMessagePackFormatter<global::System.Guid> Instance = new GuidFormatter();

		private GuidFormatter()
		{
		}

		public int Serialize(ref byte[] bytes, int offset, global::System.Guid value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			global::MessagePack.MessagePackBinary.EnsureCapacity(ref bytes, offset, 38);
			bytes[offset] = 217;
			bytes[offset + 1] = 36;
			global::MessagePack.Internal.GuidBits guidBits = default;
			global::System.Guid value2 = value;
			new global::MessagePack.Internal.GuidBits(ref value2).Write(bytes, offset + 2);
			return 38;
		}

		public global::System.Guid Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::System.ArraySegment<byte> utf8string = global::MessagePack.MessagePackBinary.ReadStringSegment(bytes, offset, out readSize);
			global::MessagePack.Internal.GuidBits guidBits = default;
			return new global::MessagePack.Internal.GuidBits(utf8string).Value;
		}
	}
}
