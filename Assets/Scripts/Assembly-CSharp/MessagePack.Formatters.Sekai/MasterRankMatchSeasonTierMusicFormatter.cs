using System;
using System.Runtime.CompilerServices;
using MessagePack.Internal;
using Sekai;

namespace MessagePack.Formatters.Sekai
{
	public sealed class MasterRankMatchSeasonTierMusicFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.MasterRankMatchSeasonTierMusic>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public MasterRankMatchSeasonTierMusicFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "id", 0 },
				{ "rankMatchSeasonId", 1 },
				{ "rankMatchTierId", 2 },
				{ "musicDifficultyId", 3 },
				{ "startAt", 4 },
				{ "endAt", 5 }
			};
			____stringByteKeys = new byte[6][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("id"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("rankMatchSeasonId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("rankMatchTierId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("musicDifficultyId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("startAt"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("endAt")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.MasterRankMatchSeasonTierMusic value, global::MessagePack.IFormatterResolver formatterResolver)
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
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.rankMatchSeasonId);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[2]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.rankMatchTierId);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[3]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.musicDifficultyId);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[4]);
			num += global::MessagePack.MessagePackBinary.WriteInt64(ref bytes, num, value.startAt);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[5]);
			return num - offset + global::MessagePack.MessagePackBinary.WriteInt64(ref bytes, num, value.endAt);
		}

		public global::Sekai.MasterRankMatchSeasonTierMusic Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.MasterRankMatchSeasonTierMusic masterRankMatchSeasonTierMusic;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				masterRankMatchSeasonTierMusic = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				int id;
				int rankMatchSeasonId;
				int rankMatchTierId;
				int musicDifficultyId;
				long startAt;
				long endAt;
				int num6;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					id = 0;
					rankMatchSeasonId = 0;
					rankMatchTierId = 0;
					musicDifficultyId = 0;
					startAt = 0L;
					endAt = 0L;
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
								endAt = global::MessagePack.MessagePackBinary.ReadInt64(bytes, num4 + num3, out readSize);
								break;
							case 4:
								startAt = global::MessagePack.MessagePackBinary.ReadInt64(bytes, num4 + num3, out readSize);
								break;
							case 3:
								musicDifficultyId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num4 + num3, out readSize);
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
					musicDifficultyId = 0;
					startAt = 0L;
					endAt = 0L;
				}
				readSize = num6 - offset;
				masterRankMatchSeasonTierMusic = new global::Sekai.MasterRankMatchSeasonTierMusic();
				masterRankMatchSeasonTierMusic.id = id;
				masterRankMatchSeasonTierMusic.rankMatchSeasonId = rankMatchSeasonId;
				masterRankMatchSeasonTierMusic.rankMatchTierId = rankMatchTierId;
				masterRankMatchSeasonTierMusic.musicDifficultyId = musicDifficultyId;
				masterRankMatchSeasonTierMusic.startAt = startAt;
				masterRankMatchSeasonTierMusic.endAt = endAt;
			}
			return masterRankMatchSeasonTierMusic;
		}
	}
}
