using System;
using System.Runtime.CompilerServices;

namespace MessagePack.Formatters
{
	public sealed class OldSpecBinaryFormatter : IMessagePackFormatter<byte[]>, IMessagePackFormatter
	{
		public static readonly OldSpecBinaryFormatter Instance = new OldSpecBinaryFormatter();

		public int Serialize(ref byte[] bytes, int offset, byte[] value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			if (value != null)
			{
				int num = value.Length;
				byte[] dst;
				int dstOffset;
				uint result;
				if (num > 31)
				{
					global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::MessagePack.MessagePackBinary).TypeHandle);
					if (num >= 65536)
					{
						global::MessagePack.MessagePackBinary.EnsureCapacity(ref bytes, offset, num + 5);
						bytes[offset] = 219;
						bytes[offset + 1] = (byte)((uint)num >> 24);
						bytes[offset + 2] = (byte)(((uint)num >> 16) & 0xFF);
						bytes[offset + 3] = (byte)(((uint)num >> 8) & 0xFF);
						bytes[offset + 4] = (byte)(num & 0xFF);
						dst = bytes;
						dstOffset = offset + 5;
						result = (uint)(num + 5);
					}
					else
					{
						global::MessagePack.MessagePackBinary.EnsureCapacity(ref bytes, offset, num + 3);
						bytes[offset] = 218;
						bytes[offset + 1] = (byte)(((uint)num >> 8) & 0xFF);
						bytes[offset + 2] = (byte)(num & 0xFF);
						dst = bytes;
						dstOffset = offset + 3;
						result = (uint)(num + 3);
					}
				}
				else
				{
					global::MessagePack.MessagePackBinary.EnsureCapacity(ref bytes, offset, num + 1);
					bytes[offset] = (byte)((byte)(num & 0xFF) | (byte)0xA0);
					dst = bytes;
					dstOffset = offset + 1;
					result = (uint)(num + 1);
				}
				global::System.Buffer.BlockCopy(value, 0, dst, dstOffset, num);
				return (int)result;
			}
			return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
		}

		public byte[] Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::MessagePack.MessagePackType messagePackType = global::MessagePack.MessagePackBinary.GetMessagePackType(bytes, offset);
			if (messagePackType != global::MessagePack.MessagePackType.Binary)
			{
				byte[] array;
				if (messagePackType != global::MessagePack.MessagePackType.String)
				{
					if (messagePackType != global::MessagePack.MessagePackType.Nil)
					{
						goto IL_0202;
					}
					readSize = 1;
					array = null;
				}
				else
				{
					int num = bytes.Length;
					byte b = bytes[offset];
					int count;
					int srcOffset;
					if ((byte)((uint)b >> (5 & 7)) << 5 == 160)
					{
						readSize = (byte)(b & (byte)0x1F) + 1;
						array = new byte[(byte)(b & (byte)0x1F)];
						count = array.Length;
						srcOffset = offset + 1;
					}
					else if (b != 219)
					{
						if (b != 218)
						{
							if (b != 217)
							{
								goto IL_0202;
							}
							byte b2 = bytes[offset + 1];
							readSize = b2 + 2;
							array = new byte[b2];
							count = array.Length;
							srcOffset = offset + 2;
						}
						else
						{
							if ((uint)(offset + 1) >= (uint)num)
							{
								throw new global::System.IndexOutOfRangeException();
							}
							if ((uint)(offset + 2) >= (uint)num)
							{
								throw new global::System.IndexOutOfRangeException();
							}
							byte b3 = bytes[offset + 1];
							byte b4 = bytes[offset + 2];
							readSize = (b4 | (b3 << 8)) + 3;
							array = new byte[b4 | (b3 << 8)];
							count = array.Length;
							srcOffset = offset + 3;
						}
					}
					else
					{
						if ((uint)(offset + 1) >= (uint)num)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						if ((uint)(offset + 2) >= (uint)num)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						if ((uint)(offset + 3) >= (uint)num)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						if ((uint)(offset + 4) >= (uint)num)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						byte b5 = bytes[offset + 1];
						byte b6 = bytes[offset + 2];
						byte b7 = bytes[offset + 3];
						int num2 = bytes[offset + 4] | (b7 << 8) | (b6 << 16) | (b5 << 24);
						readSize = num2 + 5;
						array = new byte[num2];
						count = array.Length;
						srcOffset = offset + 5;
					}
					global::System.Buffer.BlockCopy(bytes, srcOffset, array, 0, count);
				}
				return array;
			}
			return global::MessagePack.MessagePackBinary.ReadBytes(bytes, offset, out readSize);
			IL_0202:
			throw new global::System.InvalidOperationException($"code is invalid. code:{bytes[offset]} format:{(global::MessagePack.MessagePackCode.ToFormatName(bytes[offset]))}");
		}
	}
}
