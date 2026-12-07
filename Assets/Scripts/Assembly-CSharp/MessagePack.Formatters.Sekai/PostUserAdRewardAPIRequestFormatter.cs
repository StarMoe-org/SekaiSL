using System;
using System.Runtime.CompilerServices;
using MessagePack.Internal;
using Sekai;

namespace MessagePack.Formatters.Sekai
{
	public sealed class PostUserAdRewardAPIRequestFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.PostUserAdRewardAPIRequest>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public PostUserAdRewardAPIRequestFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary { { "gameCharacterId", 0 } };
			____stringByteKeys = new byte[1][] { global::MessagePack.MessagePackBinary.GetEncodedStringBytes("gameCharacterId") };
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.PostUserAdRewardAPIRequest value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::MessagePack.MessagePackBinary).TypeHandle);
			if (value == null)
			{
				return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
			}
			int num = global::MessagePack.MessagePackBinary.WriteFixedMapHeaderUnsafe(ref bytes, offset, 1);
			int num2 = global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num + offset, ____stringByteKeys[0]);
			return num2 + num + formatterResolver.GetFormatterWithVerify<int?>().Serialize(ref bytes, num2 + (num + offset), value.gameCharacterId, formatterResolver);
		}

		public global::Sekai.PostUserAdRewardAPIRequest Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.PostUserAdRewardAPIRequest postUserAdRewardAPIRequest;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				postUserAdRewardAPIRequest = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				int? gameCharacterId;
				int num8;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					gameCharacterId = null;
					int num4 = 0;
					int num5 = num3;
					int num6;
					int num7;
					while (true)
					{
						global::System.ArraySegment<byte> key = global::MessagePack.MessagePackBinary.ReadStringSegment(bytes, num5, out readSize);
						global::MessagePack.Internal.AutomataDictionary ___keyMapping = ____keyMapping;
						num6 = readSize;
						if (!___keyMapping.TryGetValueSafe(key, out var value) || value != 0)
						{
							num7 = (readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num6 + num5));
						}
						else
						{
							gameCharacterId = formatterResolver.GetFormatterWithVerify<int?>().Deserialize(bytes, num6 + num5, formatterResolver, out readSize);
							num7 = readSize;
						}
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
					gameCharacterId = null;
					num8 = num9;
				}
				readSize = num8 - offset;
				postUserAdRewardAPIRequest = new global::Sekai.PostUserAdRewardAPIRequest();
				postUserAdRewardAPIRequest.gameCharacterId = gameCharacterId;
			}
			return postUserAdRewardAPIRequest;
		}
	}
}
