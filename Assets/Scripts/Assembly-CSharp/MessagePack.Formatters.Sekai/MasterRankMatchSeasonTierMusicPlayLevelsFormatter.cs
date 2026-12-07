using System;
using System.Runtime.CompilerServices;
using MessagePack.Internal;
using Sekai;

namespace MessagePack.Formatters.Sekai
{
	public sealed class MasterRankMatchSeasonTierMusicPlayLevelsFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.MasterRankMatchSeasonTierMusicPlayLevels>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public MasterRankMatchSeasonTierMusicPlayLevelsFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "id", 0 },
				{ "rankMatchSeasonId", 1 },
				{ "rankMatchTierId", 2 },
				{ "fromPlayLevel", 3 },
				{ "toPlayLevel", 4 },
				{ "fromPlayLevelForAppend", 5 },
				{ "toPlayLevelForAppend", 6 }
			};
			____stringByteKeys = new byte[7][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("id"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("rankMatchSeasonId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("rankMatchTierId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("fromPlayLevel"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("toPlayLevel"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("fromPlayLevelForAppend"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("toPlayLevelForAppend")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.MasterRankMatchSeasonTierMusicPlayLevels value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::MessagePack.MessagePackBinary).TypeHandle);
			if (value == null)
			{
				return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
			}
			int num = global::MessagePack.MessagePackBinary.WriteFixedMapHeaderUnsafe(ref bytes, offset, 7) + offset;
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.id);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.rankMatchSeasonId);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[2]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.rankMatchTierId);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[3]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.fromPlayLevel);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[4]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.toPlayLevel);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[5]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.fromPlayLevelForAppend);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[6]);
			return num - offset + global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.toPlayLevelForAppend);
		}

		public global::Sekai.MasterRankMatchSeasonTierMusicPlayLevels Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.MasterRankMatchSeasonTierMusicPlayLevels masterRankMatchSeasonTierMusicPlayLevels;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				masterRankMatchSeasonTierMusicPlayLevels = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				int id;
				int rankMatchSeasonId;
				int rankMatchTierId;
				int fromPlayLevel;
				int toPlayLevel;
				int fromPlayLevelForAppend;
				int toPlayLevelForAppend;
				int num6;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					id = 0;
					rankMatchSeasonId = 0;
					rankMatchTierId = 0;
					fromPlayLevel = 0;
					toPlayLevel = 0;
					fromPlayLevelForAppend = 0;
					toPlayLevelForAppend = 0;
					int num4;
					int num5;
					while (true)
					{
						global::System.ArraySegment<byte> key = global::MessagePack.MessagePackBinary.ReadStringSegment(bytes, num3, out readSize);
						global::MessagePack.Internal.AutomataDictionary ___keyMapping = ____keyMapping;
						num4 = readSize;
						if (___keyMapping.TryGetValueSafe(key, out var value) && (uint)value <= 6u)
						{
							switch (value)
							{
							case 6:
								toPlayLevelForAppend = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num4 + num3, out readSize);
								break;
							case 5:
								fromPlayLevelForAppend = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num4 + num3, out readSize);
								break;
							case 4:
								toPlayLevel = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num4 + num3, out readSize);
								break;
							case 3:
								fromPlayLevel = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num4 + num3, out readSize);
								break;
							case 2:
								rankMatchTierId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num4 + num3, out readSize);
								break;
							case 1:
								rankMatchSeasonId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num4 + num3, out readSize);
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
					rankMatchSeasonId = 0;
					rankMatchTierId = 0;
					fromPlayLevel = 0;
					toPlayLevel = 0;
					fromPlayLevelForAppend = 0;
					toPlayLevelForAppend = 0;
				}
				readSize = num6 - offset;
				masterRankMatchSeasonTierMusicPlayLevels = new global::Sekai.MasterRankMatchSeasonTierMusicPlayLevels();
				masterRankMatchSeasonTierMusicPlayLevels.id = id;
				masterRankMatchSeasonTierMusicPlayLevels.rankMatchSeasonId = rankMatchSeasonId;
				masterRankMatchSeasonTierMusicPlayLevels.rankMatchTierId = rankMatchTierId;
				masterRankMatchSeasonTierMusicPlayLevels.fromPlayLevel = fromPlayLevel;
				masterRankMatchSeasonTierMusicPlayLevels.toPlayLevel = toPlayLevel;
				masterRankMatchSeasonTierMusicPlayLevels.fromPlayLevelForAppend = fromPlayLevelForAppend;
				masterRankMatchSeasonTierMusicPlayLevels.toPlayLevelForAppend = toPlayLevelForAppend;
			}
			return masterRankMatchSeasonTierMusicPlayLevels;
		}
	}
}
