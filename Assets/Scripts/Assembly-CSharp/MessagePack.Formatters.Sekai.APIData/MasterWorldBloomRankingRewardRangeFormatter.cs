using System;
using System.Runtime.CompilerServices;
using MessagePack.Internal;
using Sekai.ApiData;

namespace MessagePack.Formatters.Sekai.ApiData
{
	public sealed class MasterWorldBloomRankingRewardRangeFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.ApiData.MasterWorldBloomRankingRewardRange>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public MasterWorldBloomRankingRewardRangeFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "id", 0 },
				{ "eventId", 1 },
				{ "gameCharacterId", 2 },
				{ "fromRank", 3 },
				{ "toRank", 4 },
				{ "resourceBoxId", 5 }
			};
			____stringByteKeys = new byte[6][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("id"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("eventId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("gameCharacterId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("fromRank"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("toRank"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("resourceBoxId")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.ApiData.MasterWorldBloomRankingRewardRange value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::MessagePack.MessagePackBinary).TypeHandle);
			if (value == null)
			{
				return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
			}
			int num = global::MessagePack.MessagePackBinary.WriteFixedMapHeaderUnsafe(ref bytes, offset, 6) + offset;
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.id);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.eventId);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[2]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.gameCharacterId);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[3]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.fromRank);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[4]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.toRank);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[5]);
			return num - offset + global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.resourceBoxId);
		}

		public global::Sekai.ApiData.MasterWorldBloomRankingRewardRange Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.ApiData.MasterWorldBloomRankingRewardRange masterWorldBloomRankingRewardRange;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				masterWorldBloomRankingRewardRange = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				int id;
				int eventId;
				int gameCharacterId;
				int fromRank;
				int toRank;
				int resourceBoxId;
				int num6;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					id = 0;
					eventId = 0;
					gameCharacterId = 0;
					fromRank = 0;
					toRank = 0;
					resourceBoxId = 0;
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
								resourceBoxId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num4 + num3, out readSize);
								break;
							case 4:
								toRank = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num4 + num3, out readSize);
								break;
							case 3:
								fromRank = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num4 + num3, out readSize);
								break;
							case 2:
								gameCharacterId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num4 + num3, out readSize);
								break;
							case 1:
								eventId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num4 + num3, out readSize);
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
					eventId = 0;
					gameCharacterId = 0;
					fromRank = 0;
					toRank = 0;
					resourceBoxId = 0;
				}
				readSize = num6 - offset;
				masterWorldBloomRankingRewardRange = new global::Sekai.ApiData.MasterWorldBloomRankingRewardRange();
				masterWorldBloomRankingRewardRange.id = id;
				masterWorldBloomRankingRewardRange.eventId = eventId;
				masterWorldBloomRankingRewardRange.gameCharacterId = gameCharacterId;
				masterWorldBloomRankingRewardRange.fromRank = fromRank;
				masterWorldBloomRankingRewardRange.toRank = toRank;
				masterWorldBloomRankingRewardRange.resourceBoxId = resourceBoxId;
			}
			return masterWorldBloomRankingRewardRange;
		}
	}
}
