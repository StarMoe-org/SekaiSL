using System;
using System.Runtime.CompilerServices;
using MessagePack.Internal;
using Sekai;

namespace MessagePack.Formatters.Sekai
{
	public sealed class UserAppealFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.UserAppeal>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public UserAppealFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "appealId", 0 },
				{ "lastReadAt", 1 }
			};
			____stringByteKeys = new byte[2][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("appealId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("lastReadAt")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.UserAppeal value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::MessagePack.MessagePackBinary).TypeHandle);
			if (value == null)
			{
				return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
			}
			int num = global::MessagePack.MessagePackBinary.WriteFixedMapHeaderUnsafe(ref bytes, offset, 2) + offset;
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.appealId);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
			return num - offset + global::MessagePack.MessagePackBinary.WriteUInt64(ref bytes, num, value.lastReadAt);
		}

		public global::Sekai.UserAppeal Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.UserAppeal userAppeal;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				userAppeal = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				int appealId;
				ulong lastReadAt;
				int num6;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					appealId = 0;
					lastReadAt = 0uL;
					int num4;
					int num5;
					while (true)
					{
						global::System.ArraySegment<byte> key = global::MessagePack.MessagePackBinary.ReadStringSegment(bytes, num3, out readSize);
						global::MessagePack.Internal.AutomataDictionary ___keyMapping = ____keyMapping;
						num4 = readSize;
						if (!___keyMapping.TryGetValueSafe(key, out var value))
						{
							readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num4 + num3);
						}
						else
						{
							if (value != 0)
							{
								global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::MessagePack.MessagePackBinary).TypeHandle);
								if (value != 1)
								{
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num4 + num3);
									goto IL_01c2;
								}
								lastReadAt = global::MessagePack.MessagePackBinary.ReadUInt64(bytes, num4 + num3, out readSize);
							}
							else
							{
								appealId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num4 + num3, out readSize);
							}
						}
						IL_01c2:
						num5 = readSize;
						if (num == 1)
						{
							break;
						}
						num3 = num5 + (num4 + num3);
						num += -1;
						continue;
					}
					num6 = num5 + (num4 + num3);
				}
				else
				{
					num6 = num2 + offset;
					appealId = 0;
					lastReadAt = 0uL;
				}
				readSize = num6 - offset;
				userAppeal = new global::Sekai.UserAppeal();
				userAppeal.appealId = appealId;
				userAppeal.lastReadAt = lastReadAt;
			}
			return userAppeal;
		}
	}
}
