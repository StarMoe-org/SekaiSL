using System;
using System.Runtime.CompilerServices;
using MessagePack.Internal;
using Sekai;

namespace MessagePack.Formatters.Sekai
{
	public sealed class UserCategorizedGachaWishRequestFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.UserCategorizedGachaWishRequest>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public UserCategorizedGachaWishRequestFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "gachaId", 0 },
				{ "gachaDetailFixedIds", 1 },
				{ "gachaDetailLimitedIds", 2 },
				{ "gachaDetailNormalIds", 3 }
			};
			____stringByteKeys = new byte[4][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("gachaId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("gachaDetailFixedIds"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("gachaDetailLimitedIds"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("gachaDetailNormalIds")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.UserCategorizedGachaWishRequest value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::MessagePack.MessagePackBinary).TypeHandle);
			if (value == null)
			{
				return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
			}
			int num = global::MessagePack.MessagePackBinary.WriteFixedMapHeaderUnsafe(ref bytes, offset, 4) + offset;
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.gachaId);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
			num += formatterResolver.GetFormatterWithVerify<int[]>().Serialize(ref bytes, num, value.gachaDetailFixedIds, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[2]);
			num += formatterResolver.GetFormatterWithVerify<int[]>().Serialize(ref bytes, num, value.gachaDetailLimitedIds, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[3]);
			return num - offset + formatterResolver.GetFormatterWithVerify<int[]>().Serialize(ref bytes, num, value.gachaDetailNormalIds, formatterResolver);
		}

		public global::Sekai.UserCategorizedGachaWishRequest Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.UserCategorizedGachaWishRequest userCategorizedGachaWishRequest;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				userCategorizedGachaWishRequest = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				int gachaId;
				int[] gachaDetailFixedIds;
				int[] gachaDetailLimitedIds;
				int[] gachaDetailNormalIds;
				int num7;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					int num4 = 0;
					gachaId = 0;
					gachaDetailFixedIds = null;
					gachaDetailLimitedIds = null;
					gachaDetailNormalIds = null;
					int num5;
					int num6;
					while (true)
					{
						global::System.ArraySegment<byte> key = global::MessagePack.MessagePackBinary.ReadStringSegment(bytes, num3, out readSize);
						global::MessagePack.Internal.AutomataDictionary ___keyMapping = ____keyMapping;
						num5 = readSize;
						if (___keyMapping.TryGetValueSafe(key, out var value) && (uint)value <= 3u)
						{
							switch (value)
							{
							case 3:
								gachaDetailNormalIds = formatterResolver.GetFormatterWithVerify<int[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 2:
								gachaDetailLimitedIds = formatterResolver.GetFormatterWithVerify<int[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 1:
								gachaDetailFixedIds = formatterResolver.GetFormatterWithVerify<int[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							default:
								gachaId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							}
						}
						else
						{
							readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
						}
						num6 = readSize;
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
					gachaId = 0;
					gachaDetailFixedIds = null;
					gachaDetailLimitedIds = null;
					gachaDetailNormalIds = null;
				}
				readSize = num7 - offset;
				userCategorizedGachaWishRequest = new global::Sekai.UserCategorizedGachaWishRequest();
				userCategorizedGachaWishRequest.gachaId = gachaId;
				userCategorizedGachaWishRequest.gachaDetailFixedIds = gachaDetailFixedIds;
				userCategorizedGachaWishRequest.gachaDetailLimitedIds = gachaDetailLimitedIds;
				userCategorizedGachaWishRequest.gachaDetailNormalIds = gachaDetailNormalIds;
			}
			return userCategorizedGachaWishRequest;
		}
	}
}
