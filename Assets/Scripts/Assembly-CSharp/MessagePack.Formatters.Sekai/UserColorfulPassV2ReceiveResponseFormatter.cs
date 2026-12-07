using System;
using System.Runtime.CompilerServices;
using MessagePack.Internal;
using Sekai;

namespace MessagePack.Formatters.Sekai
{
	public sealed class UserColorfulPassV2ReceiveResponseFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.UserColorfulPassV2ReceiveResponse>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public UserColorfulPassV2ReceiveResponseFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary { { "userColorfulPassV2", 0 } };
			____stringByteKeys = new byte[1][] { global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userColorfulPassV2") };
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.UserColorfulPassV2ReceiveResponse value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::MessagePack.MessagePackBinary).TypeHandle);
			if (value == null)
			{
				return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
			}
			int num = global::MessagePack.MessagePackBinary.WriteFixedMapHeaderUnsafe(ref bytes, offset, 1);
			int num2 = global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num + offset, ____stringByteKeys[0]);
			return num2 + num + formatterResolver.GetFormatterWithVerify<global::Sekai.UserColorfulPassV2>().Serialize(ref bytes, num2 + (num + offset), value.userColorfulPassV2, formatterResolver);
		}

		public global::Sekai.UserColorfulPassV2ReceiveResponse Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.UserColorfulPassV2ReceiveResponse userColorfulPassV2ReceiveResponse;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				userColorfulPassV2ReceiveResponse = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				global::Sekai.UserColorfulPassV2 userColorfulPassV;
				int num7;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					int num4 = 0;
					userColorfulPassV = null;
					int num5;
					int num6;
					while (true)
					{
						global::System.ArraySegment<byte> key = global::MessagePack.MessagePackBinary.ReadStringSegment(bytes, num3, out readSize);
						global::MessagePack.Internal.AutomataDictionary ___keyMapping = ____keyMapping;
						num5 = readSize;
						if (!___keyMapping.TryGetValueSafe(key, out var value) || value != 0)
						{
							num6 = (readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3));
						}
						else
						{
							userColorfulPassV = formatterResolver.GetFormatterWithVerify<global::Sekai.UserColorfulPassV2>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
							num6 = readSize;
						}
						if (num4 + 1 == num)
						{
							break;
						}
						num3 = num6 + (num5 + num3);
						num4++;
					}
					num7 = num6 + (num5 + num3);
				}
				else
				{
					num7 = num2 + offset;
					userColorfulPassV = null;
				}
				readSize = num7 - offset;
				userColorfulPassV2ReceiveResponse = new global::Sekai.UserColorfulPassV2ReceiveResponse();
				userColorfulPassV2ReceiveResponse.userColorfulPassV2 = userColorfulPassV;
			}
			return userColorfulPassV2ReceiveResponse;
		}
	}
}
