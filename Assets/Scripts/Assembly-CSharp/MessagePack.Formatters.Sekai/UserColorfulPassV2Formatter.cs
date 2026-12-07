using System;
using MessagePack.Internal;
using Sekai;

namespace MessagePack.Formatters.Sekai
{
	public sealed class UserColorfulPassV2Formatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.UserColorfulPassV2>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public UserColorfulPassV2Formatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "colorfulPassId", 0 },
				{ "continuousBuyHighTierCount", 1 },
				{ "expiredAt", 2 },
				{ "continuousBuyHighTierExpiredAt", 3 }
			};
			____stringByteKeys = new byte[4][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("colorfulPassId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("continuousBuyHighTierCount"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("expiredAt"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("continuousBuyHighTierExpiredAt")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.UserColorfulPassV2 value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			if (value != null)
			{
				((global::MessagePack.IMessagePackSerializationCallbackReceiver)value).OnBeforeSerialize();
				int num = global::MessagePack.MessagePackBinary.WriteFixedMapHeaderUnsafe(ref bytes, offset, 4) + offset;
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
				num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.colorfulPassId);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
				num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.continuousBuyHighTierCount);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[2]);
				num += global::MessagePack.MessagePackBinary.WriteUInt64(ref bytes, num, value.expiredAt);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[3]);
				return num - offset + global::MessagePack.MessagePackBinary.WriteUInt64(ref bytes, num, value.continuousBuyHighTierExpiredAt);
			}
			return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
		}

		public global::Sekai.UserColorfulPassV2 Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.UserColorfulPassV2 userColorfulPassV;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				userColorfulPassV = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				int colorfulPassId;
				int continuousBuyHighTierCount;
				ulong expiredAt;
				ulong continuousBuyHighTierExpiredAt;
				int num6;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					colorfulPassId = 0;
					continuousBuyHighTierCount = 0;
					expiredAt = 0uL;
					continuousBuyHighTierExpiredAt = 0uL;
					int num4;
					int num5;
					while (true)
					{
						global::System.ArraySegment<byte> key = global::MessagePack.MessagePackBinary.ReadStringSegment(bytes, num3, out readSize);
						global::MessagePack.Internal.AutomataDictionary ___keyMapping = ____keyMapping;
						num4 = readSize;
						if (___keyMapping.TryGetValueSafe(key, out var value) && (uint)value <= 3u)
						{
							switch (value)
							{
							case 3:
								continuousBuyHighTierExpiredAt = global::MessagePack.MessagePackBinary.ReadUInt64(bytes, num4 + num3, out readSize);
								break;
							case 2:
								expiredAt = global::MessagePack.MessagePackBinary.ReadUInt64(bytes, num4 + num3, out readSize);
								break;
							case 1:
								continuousBuyHighTierCount = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num4 + num3, out readSize);
								break;
							default:
								colorfulPassId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num4 + num3, out readSize);
								break;
							}
						}
						else
						{
							readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num4 + num3);
						}
						num5 = readSize;
						if (num == 1)
						{
							break;
						}
						num3 = num5 + (num4 + num3);
						num += -1;
					}
					num6 = num5 + (num4 + num3);
				}
				else
				{
					num6 = num2 + offset;
					colorfulPassId = 0;
					continuousBuyHighTierCount = 0;
					expiredAt = 0uL;
					continuousBuyHighTierExpiredAt = 0uL;
				}
				readSize = num6 - offset;
				userColorfulPassV = new global::Sekai.UserColorfulPassV2();
				userColorfulPassV.colorfulPassId = colorfulPassId;
				userColorfulPassV.continuousBuyHighTierCount = continuousBuyHighTierCount;
				userColorfulPassV.expiredAt = expiredAt;
				userColorfulPassV.continuousBuyHighTierExpiredAt = continuousBuyHighTierExpiredAt;
				((global::MessagePack.IMessagePackSerializationCallbackReceiver)userColorfulPassV).OnAfterDeserialize();
			}
			return userColorfulPassV;
		}
	}
}
