using System;

namespace MessagePack.Formatters
{
	public sealed class NativeDateTimeArrayFormatter : IMessagePackFormatter<global::System.DateTime[]>, IMessagePackFormatter
	{
		public static readonly NativeDateTimeArrayFormatter Instance = new NativeDateTimeArrayFormatter();

		public int Serialize(ref byte[] bytes, int offset, global::System.DateTime[] value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			if (value != null)
			{
				int num = global::MessagePack.MessagePackBinary.WriteArrayHeader(ref bytes, offset, value.Length);
				if (value.Length >= 1)
				{
					long num2 = 0L;
					int num3 = num + offset;
					int num4;
					while (true)
					{
						if ((uint)num2 >= (uint)value.Length)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						num4 = global::MessagePack.MessagePackBinary.WriteInt64(ref bytes, num3, value[(nint)num2].ToBinary());
						if (num2 + 1L >= value.Length)
						{
							break;
						}
						num2++;
						num3 = num4 + num3;
					}
					return num4 + num3 - offset;
				}
				return num + offset - offset;
			}
			return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
		}

		public global::System.DateTime[] Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			int num;
			global::System.DateTime[] array;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				num = 1;
				array = null;
			}
			else
			{
				int num2 = global::MessagePack.MessagePackBinary.ReadArrayHeader(bytes, offset, out readSize);
				int num3 = readSize;
				array = new global::System.DateTime[num2];
				if (array.Length >= 1)
				{
					int num4 = num3 + offset;
					long num5 = 0L;
					int num7;
					while (true)
					{
						global::System.DateTime dateTime = global::System.DateTime.FromBinary(global::MessagePack.MessagePackBinary.ReadInt64(bytes, num4, out readSize));
						int num6 = array.Length;
						array[(nint)num5] = dateTime;
						num7 = readSize;
						if (num5 + 1L >= num6)
						{
							break;
						}
						num4 = num7 + num4;
						num5++;
					}
					num = num7 + num4 - offset;
				}
				else
				{
					num = num3 + offset - offset;
				}
			}
			readSize = num;
			return array;
		}
	}
}
