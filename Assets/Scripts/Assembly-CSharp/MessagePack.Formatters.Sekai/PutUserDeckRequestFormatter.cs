using System;
using System.Runtime.CompilerServices;
using MessagePack.Internal;
using Sekai;

namespace MessagePack.Formatters.Sekai
{
	public sealed class PutUserDeckRequestFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.PutUserDeckRequest>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public PutUserDeckRequestFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "userDeckUpdates", 0 },
				{ "userWorldBloomSupportDeckUpdates", 1 },
				{ "mainDeckId", 2 }
			};
			____stringByteKeys = new byte[3][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userDeckUpdates"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userWorldBloomSupportDeckUpdates"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mainDeckId")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.PutUserDeckRequest value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::MessagePack.MessagePackBinary).TypeHandle);
			if (value == null)
			{
				return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
			}
			int num = global::MessagePack.MessagePackBinary.WriteFixedMapHeaderUnsafe(ref bytes, offset, 3) + offset;
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.UserDeckUpdate[]>().Serialize(ref bytes, num, value.userDeckUpdates, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.UserWorldBloomSupportDeckUpdate[]>().Serialize(ref bytes, num, value.userWorldBloomSupportDeckUpdates, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[2]);
			return num - offset + formatterResolver.GetFormatterWithVerify<int?>().Serialize(ref bytes, num, value.mainDeckId, formatterResolver);
		}

		public global::Sekai.PutUserDeckRequest Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.PutUserDeckRequest putUserDeckRequest;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				putUserDeckRequest = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				int? mainDeckId;
				global::Sekai.UserWorldBloomSupportDeckUpdate[] userWorldBloomSupportDeckUpdates;
				global::Sekai.UserDeckUpdate[] userDeckUpdates;
				int num8;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					mainDeckId = null;
					userWorldBloomSupportDeckUpdates = null;
					userDeckUpdates = null;
					int num4 = 0;
					int num5 = num3;
					int num6;
					int num7;
					while (true)
					{
						global::System.ArraySegment<byte> key = global::MessagePack.MessagePackBinary.ReadStringSegment(bytes, num5, out readSize);
						global::MessagePack.Internal.AutomataDictionary ___keyMapping = ____keyMapping;
						num6 = readSize;
						if (!___keyMapping.TryGetValueSafe(key, out var value))
						{
							readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num6 + num5);
						}
						else
						{
							if (value != 2)
							{
								if (value != 1)
								{
									if (value != 0)
									{
										readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num6 + num5);
										goto IL_023f;
									}
									userDeckUpdates = formatterResolver.GetFormatterWithVerify<global::Sekai.UserDeckUpdate[]>().Deserialize(bytes, num6 + num5, formatterResolver, out readSize);
								}
								else
								{
									userWorldBloomSupportDeckUpdates = formatterResolver.GetFormatterWithVerify<global::Sekai.UserWorldBloomSupportDeckUpdate[]>().Deserialize(bytes, num6 + num5, formatterResolver, out readSize);
								}
							}
							else
							{
								mainDeckId = formatterResolver.GetFormatterWithVerify<int?>().Deserialize(bytes, num6 + num5, formatterResolver, out readSize);
							}
						}
						IL_023f:
						num7 = readSize;
						if (num4 + 1 == num)
						{
							break;
						}
						num5 = num7 + (num6 + num5);
						num4++;
					}
					num8 = num7 + (num6 + num5);
				}
				else
				{
					int num9 = num2 + offset;
					mainDeckId = null;
					userWorldBloomSupportDeckUpdates = null;
					userDeckUpdates = null;
					num8 = num9;
				}
				readSize = num8 - offset;
				putUserDeckRequest = new global::Sekai.PutUserDeckRequest();
				putUserDeckRequest.userDeckUpdates = userDeckUpdates;
				putUserDeckRequest.userWorldBloomSupportDeckUpdates = userWorldBloomSupportDeckUpdates;
				putUserDeckRequest.mainDeckId = mainDeckId;
			}
			return putUserDeckRequest;
		}
	}
}
