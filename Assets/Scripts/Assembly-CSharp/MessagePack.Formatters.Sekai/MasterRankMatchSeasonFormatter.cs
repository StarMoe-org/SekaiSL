using System;
using MessagePack.Internal;
using Sekai;

namespace MessagePack.Formatters.Sekai
{
	public sealed class MasterRankMatchSeasonFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.MasterRankMatchSeason>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public MasterRankMatchSeasonFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "id", 0 },
				{ "name", 1 },
				{ "startAt", 2 },
				{ "aggregatedAt", 3 },
				{ "rankingPublishedAt", 4 },
				{ "batchExecutionAt", 5 },
				{ "distributionStartAt", 6 },
				{ "distributionEndAt", 7 },
				{ "closedAt", 8 },
				{ "assetbundleName", 9 },
				{ "releaseConditionId", 10 },
				{ "isDisplayResult", 11 },
				{ "rankMatchSeasonPlayableTimes", 12 },
				{ "rankMatchSeasonTierMusics", 13 },
				{ "rankMatchSeasonTierRewards", 14 },
				{ "rankMatchSeasonTierMusicPlayLevels", 15 }
			};
			____stringByteKeys = new byte[16][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("id"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("name"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("startAt"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("aggregatedAt"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("rankingPublishedAt"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("batchExecutionAt"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("distributionStartAt"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("distributionEndAt"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("closedAt"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("assetbundleName"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("releaseConditionId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("isDisplayResult"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("rankMatchSeasonPlayableTimes"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("rankMatchSeasonTierMusics"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("rankMatchSeasonTierRewards"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("rankMatchSeasonTierMusicPlayLevels")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.MasterRankMatchSeason value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			if (value != null)
			{
				((global::MessagePack.IMessagePackSerializationCallbackReceiver)value).OnBeforeSerialize();
				int num = global::MessagePack.MessagePackBinary.WriteMapHeader(ref bytes, offset, 16) + offset;
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
				num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.id);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
				num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.name, formatterResolver);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[2]);
				num += global::MessagePack.MessagePackBinary.WriteInt64(ref bytes, num, value.startAt);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[3]);
				num += global::MessagePack.MessagePackBinary.WriteInt64(ref bytes, num, value.aggregatedAt);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[4]);
				num += global::MessagePack.MessagePackBinary.WriteInt64(ref bytes, num, value.rankingPublishedAt);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[5]);
				num += global::MessagePack.MessagePackBinary.WriteInt64(ref bytes, num, value.batchExecutionAt);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[6]);
				num += global::MessagePack.MessagePackBinary.WriteInt64(ref bytes, num, value.distributionStartAt);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[7]);
				num += global::MessagePack.MessagePackBinary.WriteInt64(ref bytes, num, value.distributionEndAt);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[8]);
				num += global::MessagePack.MessagePackBinary.WriteInt64(ref bytes, num, value.closedAt);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[9]);
				num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.assetbundleName, formatterResolver);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[10]);
				num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.releaseConditionId);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[11]);
				num += global::MessagePack.MessagePackBinary.WriteBoolean(ref bytes, num, value.isDisplayResult);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[12]);
				num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterRankMatchSeasonPlayableTime[]>().Serialize(ref bytes, num, value.rankMatchSeasonPlayableTime, formatterResolver);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[13]);
				num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterRankMatchSeasonTierMusic[]>().Serialize(ref bytes, num, value.rankMatchSeasonTierMusic, formatterResolver);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[14]);
				num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterRankMatchSeasonTierReward[]>().Serialize(ref bytes, num, value.rankMatchSeasonTierReward, formatterResolver);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[15]);
				return num - offset + formatterResolver.GetFormatterWithVerify<global::Sekai.MasterRankMatchSeasonTierMusicPlayLevels[]>().Serialize(ref bytes, num, value.rankMatchSeasonTierMusicPlayLevels, formatterResolver);
			}
			return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
		}

		public global::Sekai.MasterRankMatchSeason Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.MasterRankMatchSeason masterRankMatchSeason;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				masterRankMatchSeason = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				int id;
				string name;
				long startAt;
				long aggregatedAt;
				long rankingPublishedAt;
				long batchExecutionAt;
				long distributionStartAt;
				long distributionEndAt;
				long closedAt;
				string assetbundleName;
				int releaseConditionId;
				bool isDisplayResult;
				global::Sekai.MasterRankMatchSeasonPlayableTime[] rankMatchSeasonPlayableTime;
				global::Sekai.MasterRankMatchSeasonTierMusic[] rankMatchSeasonTierMusic;
				global::Sekai.MasterRankMatchSeasonTierReward[] rankMatchSeasonTierReward;
				global::Sekai.MasterRankMatchSeasonTierMusicPlayLevels[] rankMatchSeasonTierMusicPlayLevels;
				int num7;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					int num4 = 0;
					id = 0;
					name = null;
					startAt = 0L;
					aggregatedAt = 0L;
					rankingPublishedAt = 0L;
					batchExecutionAt = 0L;
					distributionStartAt = 0L;
					distributionEndAt = 0L;
					closedAt = 0L;
					assetbundleName = null;
					releaseConditionId = 0;
					isDisplayResult = false;
					rankMatchSeasonPlayableTime = null;
					rankMatchSeasonTierMusic = null;
					rankMatchSeasonTierReward = null;
					rankMatchSeasonTierMusicPlayLevels = null;
					int num5;
					int num6;
					while (true)
					{
						global::System.ArraySegment<byte> key = global::MessagePack.MessagePackBinary.ReadStringSegment(bytes, num3, out readSize);
						global::MessagePack.Internal.AutomataDictionary ___keyMapping = ____keyMapping;
						num5 = readSize;
						if (___keyMapping.TryGetValueSafe(key, out var value) && (uint)value <= 15u)
						{
							switch (value)
							{
							case 15:
								rankMatchSeasonTierMusicPlayLevels = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterRankMatchSeasonTierMusicPlayLevels[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 14:
								rankMatchSeasonTierReward = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterRankMatchSeasonTierReward[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 13:
								rankMatchSeasonTierMusic = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterRankMatchSeasonTierMusic[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 12:
								rankMatchSeasonPlayableTime = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterRankMatchSeasonPlayableTime[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 11:
								isDisplayResult = global::MessagePack.MessagePackBinary.ReadBoolean(bytes, num5 + num3, out readSize);
								break;
							case 10:
								releaseConditionId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 9:
								assetbundleName = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 8:
								closedAt = global::MessagePack.MessagePackBinary.ReadInt64(bytes, num5 + num3, out readSize);
								break;
							case 7:
								distributionEndAt = global::MessagePack.MessagePackBinary.ReadInt64(bytes, num5 + num3, out readSize);
								break;
							case 6:
								distributionStartAt = global::MessagePack.MessagePackBinary.ReadInt64(bytes, num5 + num3, out readSize);
								break;
							case 5:
								batchExecutionAt = global::MessagePack.MessagePackBinary.ReadInt64(bytes, num5 + num3, out readSize);
								break;
							case 4:
								rankingPublishedAt = global::MessagePack.MessagePackBinary.ReadInt64(bytes, num5 + num3, out readSize);
								break;
							case 3:
								aggregatedAt = global::MessagePack.MessagePackBinary.ReadInt64(bytes, num5 + num3, out readSize);
								break;
							case 2:
								startAt = global::MessagePack.MessagePackBinary.ReadInt64(bytes, num5 + num3, out readSize);
								break;
							case 1:
								name = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							default:
								id = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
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
					id = 0;
					name = null;
					startAt = 0L;
					aggregatedAt = 0L;
					rankingPublishedAt = 0L;
					batchExecutionAt = 0L;
					distributionStartAt = 0L;
					distributionEndAt = 0L;
					closedAt = 0L;
					assetbundleName = null;
					releaseConditionId = 0;
					isDisplayResult = false;
					rankMatchSeasonPlayableTime = null;
					rankMatchSeasonTierMusic = null;
					rankMatchSeasonTierReward = null;
					rankMatchSeasonTierMusicPlayLevels = null;
				}
				readSize = num7 - offset;
				masterRankMatchSeason = new global::Sekai.MasterRankMatchSeason();
				masterRankMatchSeason.id = id;
				masterRankMatchSeason.name = name;
				masterRankMatchSeason.startAt = startAt;
				masterRankMatchSeason.aggregatedAt = aggregatedAt;
				masterRankMatchSeason.rankingPublishedAt = rankingPublishedAt;
				masterRankMatchSeason.batchExecutionAt = batchExecutionAt;
				masterRankMatchSeason.distributionStartAt = distributionStartAt;
				masterRankMatchSeason.distributionEndAt = distributionEndAt;
				masterRankMatchSeason.closedAt = closedAt;
				masterRankMatchSeason.assetbundleName = assetbundleName;
				masterRankMatchSeason.releaseConditionId = releaseConditionId;
				masterRankMatchSeason.isDisplayResult = isDisplayResult;
				masterRankMatchSeason.rankMatchSeasonPlayableTime = rankMatchSeasonPlayableTime;
				masterRankMatchSeason.rankMatchSeasonTierMusic = rankMatchSeasonTierMusic;
				masterRankMatchSeason.rankMatchSeasonTierReward = rankMatchSeasonTierReward;
				masterRankMatchSeason.rankMatchSeasonTierMusicPlayLevels = rankMatchSeasonTierMusicPlayLevels;
				((global::MessagePack.IMessagePackSerializationCallbackReceiver)masterRankMatchSeason).OnAfterDeserialize();
			}
			return masterRankMatchSeason;
		}
	}
}
