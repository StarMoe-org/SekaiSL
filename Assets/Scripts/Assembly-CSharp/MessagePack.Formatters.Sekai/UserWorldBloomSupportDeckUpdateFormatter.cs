using System;
using System.Runtime.CompilerServices;
using MessagePack.Internal;
using Sekai;
using Sekai.ApiData;

namespace MessagePack.Formatters.Sekai
{
	public sealed class UserWorldBloomSupportDeckUpdateFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.UserWorldBloomSupportDeckUpdate>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public UserWorldBloomSupportDeckUpdateFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "isDeleted", 0 },
				{ "userWorldBloomSupportDeck", 1 }
			};
			____stringByteKeys = new byte[2][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("isDeleted"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userWorldBloomSupportDeck")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.UserWorldBloomSupportDeckUpdate value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::MessagePack.MessagePackBinary).TypeHandle);
			if (value == null)
			{
				return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
			}
			int num = global::MessagePack.MessagePackBinary.WriteFixedMapHeaderUnsafe(ref bytes, offset, 2) + offset;
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
			num += global::MessagePack.MessagePackBinary.WriteBoolean(ref bytes, num, value.isDeleted);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
			return num - offset + formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.UserWorldBloomSupportDeck>().Serialize(ref bytes, num, value.userWorldBloomSupportDeck, formatterResolver);
		}

		public global::Sekai.UserWorldBloomSupportDeckUpdate Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.UserWorldBloomSupportDeckUpdate userWorldBloomSupportDeckUpdate;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				userWorldBloomSupportDeckUpdate = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				bool isDeleted;
				global::Sekai.ApiData.UserWorldBloomSupportDeck userWorldBloomSupportDeck;
				int num7;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					int num4 = 0;
					isDeleted = false;
					userWorldBloomSupportDeck = null;
					int num5;
					int num6;
					while (true)
					{
						global::System.ArraySegment<byte> key = global::MessagePack.MessagePackBinary.ReadStringSegment(bytes, num3, out readSize);
						global::MessagePack.Internal.AutomataDictionary ___keyMapping = ____keyMapping;
						num5 = readSize;
						if (!___keyMapping.TryGetValueSafe(key, out var value))
						{
							readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
						}
						else
						{
							if (value != 1)
							{
								if (value != 0)
								{
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									goto IL_01c8;
								}
								isDeleted = global::MessagePack.MessagePackBinary.ReadBoolean(bytes, num5 + num3, out readSize);
							}
							else
							{
								userWorldBloomSupportDeck = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.UserWorldBloomSupportDeck>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
							}
						}
						IL_01c8:
						num6 = readSize;
						if (num4 + 1 == num)
						{
							break;
						}
						num3 = num6 + (num5 + num3);
						num4++;
						continue;
					}
					num7 = num6 + (num5 + num3);
				}
				else
				{
					num7 = num2 + offset;
					isDeleted = false;
					userWorldBloomSupportDeck = null;
				}
				readSize = num7 - offset;
				userWorldBloomSupportDeckUpdate = new global::Sekai.UserWorldBloomSupportDeckUpdate();
				userWorldBloomSupportDeckUpdate.isDeleted = isDeleted;
				userWorldBloomSupportDeckUpdate.userWorldBloomSupportDeck = userWorldBloomSupportDeck;
			}
			return userWorldBloomSupportDeckUpdate;
		}
	}
}
