using System;

namespace MessagePack.Formatters
{
	public sealed class OldSpecStringFormatter : IMessagePackFormatter<string>, IMessagePackFormatter
	{
		public static readonly OldSpecStringFormatter Instance = new OldSpecStringFormatter();

		public int Serialize(ref byte[] bytes, int offset, string value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			if (value != null)
			{
				global::MessagePack.MessagePackBinary.EnsureCapacity(ref bytes, offset, global::MessagePack.StringEncoding.UTF8.GetMaxByteCount(value.Length) + 5);
				int length = value.Length;
				int num;
				bool flag;
				bool flag2;
				bool flag3;
				if (length >= 32)
				{
					if (length >= 65536)
					{
						num = 5;
						flag = true;
						flag2 = false;
						flag3 = false;
					}
					else
					{
						num = 3;
						flag = false;
						flag2 = true;
						flag3 = false;
					}
				}
				else
				{
					num = 1;
					flag = false;
					flag2 = false;
					flag3 = true;
				}
				int num2 = global::MessagePack.StringEncoding.UTF8.GetBytes(value, 0, value.Length, bytes, num + offset);
				if (num2 > 31)
				{
					if (num2 >= 65536)
					{
						if (!flag)
						{
							byte[] array = bytes;
							global::System.Buffer.BlockCopy(array, num + offset, array, offset + 5, num2);
						}
						bytes[offset] = 219;
						bytes[offset + 1] = (byte)((uint)num2 >> 24);
						bytes[offset + 2] = (byte)(((uint)num2 >> 16) & 0xFF);
						bytes[offset + 3] = (byte)(((uint)num2 >> 8) & 0xFF);
						bytes[offset + 4] = (byte)(num2 & 0xFF);
						return num2 + 5;
					}
					if (!flag2)
					{
						byte[] array2 = bytes;
						global::System.Buffer.BlockCopy(array2, num + offset, array2, offset + 3, num2);
					}
					bytes[offset] = 218;
					bytes[offset + 1] = (byte)(((uint)num2 >> 8) & 0xFF);
					bytes[offset + 2] = (byte)(num2 & 0xFF);
					return num2 + 3;
				}
				if (!flag3)
				{
					byte[] array3 = bytes;
					global::System.Buffer.BlockCopy(array3, num + offset, array3, offset + 1, num2);
				}
				bytes[offset] = (byte)((byte)(num2 & 0xFF) | (byte)0xA0);
				return num2 + 1;
			}
			return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
		}

		public string Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			return global::MessagePack.MessagePackBinary.ReadString(bytes, offset, out readSize);
		}
	}
}
