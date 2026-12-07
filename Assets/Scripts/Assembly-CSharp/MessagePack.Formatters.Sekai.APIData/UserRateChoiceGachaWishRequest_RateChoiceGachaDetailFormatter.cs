using System;
using System.Runtime.CompilerServices;
using MessagePack.Internal;
using Sekai.ApiData;

namespace MessagePack.Formatters.Sekai.ApiData
{
	public sealed class UserRateChoiceGachaWishRequest_RateChoiceGachaDetailFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.ApiData.UserRateChoiceGachaWishRequest.RateChoiceGachaDetail>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public UserRateChoiceGachaWishRequest_RateChoiceGachaDetailFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "rateChoiceGachaWishId", 0 },
				{ "gachaDetailId", 1 }
			};
			____stringByteKeys = new byte[2][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("rateChoiceGachaWishId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("gachaDetailId")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.ApiData.UserRateChoiceGachaWishRequest.RateChoiceGachaDetail value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::MessagePack.MessagePackBinary).TypeHandle);
			if (value == null)
			{
				return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
			}
			int num = global::MessagePack.MessagePackBinary.WriteFixedMapHeaderUnsafe(ref bytes, offset, 2) + offset;
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.rateChoiceGachaWishId);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
			return num - offset + global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.gachaDetailId);
		}

		public global::Sekai.ApiData.UserRateChoiceGachaWishRequest.RateChoiceGachaDetail Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.ApiData.UserRateChoiceGachaWishRequest.RateChoiceGachaDetail rateChoiceGachaDetail;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				rateChoiceGachaDetail = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				int rateChoiceGachaWishId;
				int gachaDetailId;
				int num6;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					rateChoiceGachaWishId = 0;
					gachaDetailId = 0;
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
									goto IL_01be;
								}
								gachaDetailId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num4 + num3, out readSize);
							}
							else
							{
								rateChoiceGachaWishId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num4 + num3, out readSize);
							}
						}
						IL_01be:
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
					rateChoiceGachaWishId = 0;
					gachaDetailId = 0;
				}
				readSize = num6 - offset;
				rateChoiceGachaDetail = new global::Sekai.ApiData.UserRateChoiceGachaWishRequest.RateChoiceGachaDetail();
				rateChoiceGachaDetail.rateChoiceGachaWishId = rateChoiceGachaWishId;
				rateChoiceGachaDetail.gachaDetailId = gachaDetailId;
			}
			return rateChoiceGachaDetail;
		}
	}
}
