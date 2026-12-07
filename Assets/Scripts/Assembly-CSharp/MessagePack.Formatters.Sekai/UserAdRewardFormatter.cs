using System;
using MessagePack.Internal;
using Sekai;

namespace MessagePack.Formatters.Sekai
{
	public sealed class UserAdRewardFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.UserAdReward>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public UserAdRewardFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "id", 0 },
				{ "lastPlayStartAt", 1 },
				{ "lastRewardedAt", 2 },
				{ "dailyCount", 3 }
			};
			____stringByteKeys = new byte[4][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("id"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("lastPlayStartAt"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("lastRewardedAt"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("dailyCount")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.UserAdReward value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			if (value != null)
			{
				((global::MessagePack.IMessagePackSerializationCallbackReceiver)value).OnBeforeSerialize();
				int num = global::MessagePack.MessagePackBinary.WriteFixedMapHeaderUnsafe(ref bytes, offset, 4) + offset;
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
				num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.id);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
				num += global::MessagePack.MessagePackBinary.WriteUInt64(ref bytes, num, value.lastPlayStartAt);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[2]);
				num += global::MessagePack.MessagePackBinary.WriteUInt64(ref bytes, num, value.lastRewardedAt);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[3]);
				return num - offset + global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.dailyCount);
			}
			return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
		}

		public global::Sekai.UserAdReward Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.UserAdReward userAdReward;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				userAdReward = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				int id;
				ulong lastPlayStartAt;
				ulong lastRewardedAt;
				int dailyCount;
				int num6;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					id = 0;
					lastPlayStartAt = 0uL;
					lastRewardedAt = 0uL;
					dailyCount = 0;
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
								dailyCount = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num4 + num3, out readSize);
								break;
							case 2:
								lastRewardedAt = global::MessagePack.MessagePackBinary.ReadUInt64(bytes, num4 + num3, out readSize);
								break;
							case 1:
								lastPlayStartAt = global::MessagePack.MessagePackBinary.ReadUInt64(bytes, num4 + num3, out readSize);
								break;
							default:
								id = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num4 + num3, out readSize);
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
					id = 0;
					lastPlayStartAt = 0uL;
					lastRewardedAt = 0uL;
					dailyCount = 0;
				}
				readSize = num6 - offset;
				userAdReward = new global::Sekai.UserAdReward();
				userAdReward.id = id;
				userAdReward.lastPlayStartAt = lastPlayStartAt;
				userAdReward.lastRewardedAt = lastRewardedAt;
				userAdReward.dailyCount = dailyCount;
				((global::MessagePack.IMessagePackSerializationCallbackReceiver)userAdReward).OnAfterDeserialize();
			}
			return userAdReward;
		}
	}
}
