using System;
using System.Runtime.CompilerServices;
using MessagePack.Internal;
using Sekai.ApiData;

namespace MessagePack.Formatters.Sekai.ApiData
{
	public sealed class UserMysekaiGateFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.ApiData.UserMysekaiGate>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public UserMysekaiGateFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "mysekaiGateId", 0 },
				{ "mysekaiGateSkinId", 1 },
				{ "mysekaiGateLevel", 2 },
				{ "visitCount", 3 },
				{ "lastRefreshedAt", 4 },
				{ "isSettingAtHomeSite", 5 }
			};
			____stringByteKeys = new byte[6][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiGateId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiGateSkinId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiGateLevel"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("visitCount"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("lastRefreshedAt"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("isSettingAtHomeSite")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.ApiData.UserMysekaiGate value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::MessagePack.MessagePackBinary).TypeHandle);
			if (value == null)
			{
				return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
			}
			int num = global::MessagePack.MessagePackBinary.WriteFixedMapHeaderUnsafe(ref bytes, offset, 6) + offset;
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.mysekaiGateId);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.mysekaiGateSkinId);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[2]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.mysekaiGateLevel);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[3]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.visitCount);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[4]);
			num += global::MessagePack.MessagePackBinary.WriteInt64(ref bytes, num, value.lastRefreshedAt);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[5]);
			return num - offset + global::MessagePack.MessagePackBinary.WriteBoolean(ref bytes, num, value.isSettingAtHomeSite);
		}

		public global::Sekai.ApiData.UserMysekaiGate Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.ApiData.UserMysekaiGate userMysekaiGate;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				userMysekaiGate = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				int mysekaiGateId;
				int mysekaiGateSkinId;
				int mysekaiGateLevel;
				int visitCount;
				long lastRefreshedAt;
				bool isSettingAtHomeSite;
				int num6;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					mysekaiGateId = 0;
					mysekaiGateSkinId = 0;
					mysekaiGateLevel = 0;
					visitCount = 0;
					lastRefreshedAt = 0L;
					isSettingAtHomeSite = false;
					int num4;
					int num5;
					while (true)
					{
						global::System.ArraySegment<byte> key = global::MessagePack.MessagePackBinary.ReadStringSegment(bytes, num3, out readSize);
						global::MessagePack.Internal.AutomataDictionary ___keyMapping = ____keyMapping;
						num4 = readSize;
						if (___keyMapping.TryGetValueSafe(key, out var value) && (uint)value <= 5u)
						{
							switch (value)
							{
							case 5:
								isSettingAtHomeSite = global::MessagePack.MessagePackBinary.ReadBoolean(bytes, num4 + num3, out readSize);
								break;
							case 4:
								lastRefreshedAt = global::MessagePack.MessagePackBinary.ReadInt64(bytes, num4 + num3, out readSize);
								break;
							case 3:
								visitCount = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num4 + num3, out readSize);
								break;
							case 2:
								mysekaiGateLevel = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num4 + num3, out readSize);
								break;
							case 1:
								mysekaiGateSkinId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num4 + num3, out readSize);
								break;
							default:
								mysekaiGateId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num4 + num3, out readSize);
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
					mysekaiGateId = 0;
					mysekaiGateSkinId = 0;
					mysekaiGateLevel = 0;
					visitCount = 0;
					lastRefreshedAt = 0L;
					isSettingAtHomeSite = false;
				}
				readSize = num6 - offset;
				userMysekaiGate = new global::Sekai.ApiData.UserMysekaiGate();
				userMysekaiGate.mysekaiGateId = mysekaiGateId;
				userMysekaiGate.mysekaiGateSkinId = mysekaiGateSkinId;
				userMysekaiGate.mysekaiGateLevel = mysekaiGateLevel;
				userMysekaiGate.visitCount = visitCount;
				userMysekaiGate.lastRefreshedAt = lastRefreshedAt;
				userMysekaiGate.isSettingAtHomeSite = isSettingAtHomeSite;
			}
			return userMysekaiGate;
		}
	}
}
