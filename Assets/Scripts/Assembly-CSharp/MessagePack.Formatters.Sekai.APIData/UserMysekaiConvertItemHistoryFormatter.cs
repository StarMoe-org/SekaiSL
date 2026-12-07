using System;
using System.Runtime.CompilerServices;
using MessagePack.Internal;
using Sekai.ApiData;

namespace MessagePack.Formatters.Sekai.ApiData
{
	public sealed class UserMysekaiConvertItemHistoryFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.ApiData.UserMysekaiConvertItemHistory>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public UserMysekaiConvertItemHistoryFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "mysekaiConvertItemId", 0 },
				{ "convertCount", 1 },
				{ "totalConvertCount", 2 },
				{ "lastConvertStartAt", 3 }
			};
			____stringByteKeys = new byte[4][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiConvertItemId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("convertCount"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("totalConvertCount"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("lastConvertStartAt")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.ApiData.UserMysekaiConvertItemHistory value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::MessagePack.MessagePackBinary).TypeHandle);
			if (value == null)
			{
				return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
			}
			int num = global::MessagePack.MessagePackBinary.WriteFixedMapHeaderUnsafe(ref bytes, offset, 4) + offset;
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.mysekaiConvertItemId);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.convertCount);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[2]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.totalConvertCount);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[3]);
			return num - offset + global::MessagePack.MessagePackBinary.WriteInt64(ref bytes, num, value.lastConvertStartAt);
		}

		public global::Sekai.ApiData.UserMysekaiConvertItemHistory Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.ApiData.UserMysekaiConvertItemHistory userMysekaiConvertItemHistory;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				userMysekaiConvertItemHistory = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				int mysekaiConvertItemId;
				int convertCount;
				int totalConvertCount;
				long lastConvertStartAt;
				int num6;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					mysekaiConvertItemId = 0;
					convertCount = 0;
					totalConvertCount = 0;
					lastConvertStartAt = 0L;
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
								lastConvertStartAt = global::MessagePack.MessagePackBinary.ReadInt64(bytes, num4 + num3, out readSize);
								break;
							case 2:
								totalConvertCount = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num4 + num3, out readSize);
								break;
							case 1:
								convertCount = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num4 + num3, out readSize);
								break;
							default:
								mysekaiConvertItemId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num4 + num3, out readSize);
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
					mysekaiConvertItemId = 0;
					convertCount = 0;
					totalConvertCount = 0;
					lastConvertStartAt = 0L;
				}
				readSize = num6 - offset;
				userMysekaiConvertItemHistory = new global::Sekai.ApiData.UserMysekaiConvertItemHistory();
				userMysekaiConvertItemHistory.mysekaiConvertItemId = mysekaiConvertItemId;
				userMysekaiConvertItemHistory.convertCount = convertCount;
				userMysekaiConvertItemHistory.totalConvertCount = totalConvertCount;
				userMysekaiConvertItemHistory.lastConvertStartAt = lastConvertStartAt;
			}
			return userMysekaiConvertItemHistory;
		}
	}
}
