using System;
using MessagePack.Internal;
using Sekai;

namespace MessagePack.Formatters.Sekai
{
	public sealed class MasterUnitStoryEpisodeFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.MasterUnitStoryEpisode>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public MasterUnitStoryEpisodeFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "id", 0 },
				{ "unitStoryEpisodeGroupId", 1 },
				{ "unitEpisodeCategory", 2 },
				{ "chapterNo", 3 },
				{ "episodeNo", 4 },
				{ "episodeNoLabel", 5 },
				{ "title", 6 },
				{ "assetbundleName", 7 },
				{ "scenarioId", 8 },
				{ "releaseConditionId", 9 },
				{ "andReleaseConditionId", 10 },
				{ "rewardResourceBoxIds", 11 },
				{ "limitedReleaseStartAt", 12 },
				{ "limitedReleaseEndAt", 13 }
			};
			____stringByteKeys = new byte[14][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("id"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("unitStoryEpisodeGroupId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("unitEpisodeCategory"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("chapterNo"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("episodeNo"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("episodeNoLabel"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("title"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("assetbundleName"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("scenarioId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("releaseConditionId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("andReleaseConditionId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("rewardResourceBoxIds"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("limitedReleaseStartAt"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("limitedReleaseEndAt")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.MasterUnitStoryEpisode value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			if (value != null)
			{
				((global::MessagePack.IMessagePackSerializationCallbackReceiver)value).OnBeforeSerialize();
				int num = global::MessagePack.MessagePackBinary.WriteFixedMapHeaderUnsafe(ref bytes, offset, 14) + offset;
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
				num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.id);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
				num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.unitStoryEpisodeGroupId);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[2]);
				num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.unitEpisodeCategory, formatterResolver);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[3]);
				num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.chapterNo);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[4]);
				num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.episodeNo);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[5]);
				num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.episodeNoLabel, formatterResolver);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[6]);
				num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.title, formatterResolver);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[7]);
				num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.assetbundleName, formatterResolver);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[8]);
				num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.scenarioId, formatterResolver);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[9]);
				num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.releaseConditionId);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[10]);
				num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.andReleaseConditionId);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[11]);
				num += formatterResolver.GetFormatterWithVerify<int[]>().Serialize(ref bytes, num, value.rewardResourceBoxIds, formatterResolver);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[12]);
				num += global::MessagePack.MessagePackBinary.WriteInt64(ref bytes, num, value.limitedReleaseStartAt);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[13]);
				return num - offset + global::MessagePack.MessagePackBinary.WriteInt64(ref bytes, num, value.limitedReleaseEndAt);
			}
			return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
		}

		public global::Sekai.MasterUnitStoryEpisode Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.MasterUnitStoryEpisode masterUnitStoryEpisode;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				masterUnitStoryEpisode = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				int id;
				int unitStoryEpisodeGroupId;
				string unitEpisodeCategory;
				int chapterNo;
				int episodeNo;
				string episodeNoLabel;
				string title;
				string assetbundleName;
				string scenarioId;
				int releaseConditionId;
				int andReleaseConditionId;
				int[] rewardResourceBoxIds;
				long limitedReleaseStartAt;
				long limitedReleaseEndAt;
				int num7;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					int num4 = 0;
					id = 0;
					unitStoryEpisodeGroupId = 0;
					unitEpisodeCategory = null;
					chapterNo = 0;
					episodeNo = 0;
					episodeNoLabel = null;
					title = null;
					assetbundleName = null;
					scenarioId = null;
					releaseConditionId = 0;
					andReleaseConditionId = 0;
					rewardResourceBoxIds = null;
					limitedReleaseStartAt = 0L;
					limitedReleaseEndAt = 0L;
					int num5;
					int num6;
					while (true)
					{
						global::System.ArraySegment<byte> key = global::MessagePack.MessagePackBinary.ReadStringSegment(bytes, num3, out readSize);
						global::MessagePack.Internal.AutomataDictionary ___keyMapping = ____keyMapping;
						num5 = readSize;
						if (___keyMapping.TryGetValueSafe(key, out var value) && (uint)value <= 13u)
						{
							switch (value)
							{
							case 13:
								limitedReleaseEndAt = global::MessagePack.MessagePackBinary.ReadInt64(bytes, num5 + num3, out readSize);
								break;
							case 12:
								limitedReleaseStartAt = global::MessagePack.MessagePackBinary.ReadInt64(bytes, num5 + num3, out readSize);
								break;
							case 11:
								rewardResourceBoxIds = formatterResolver.GetFormatterWithVerify<int[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 10:
								andReleaseConditionId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 9:
								releaseConditionId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 8:
								scenarioId = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 7:
								assetbundleName = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 6:
								title = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 5:
								episodeNoLabel = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 4:
								episodeNo = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 3:
								chapterNo = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 2:
								unitEpisodeCategory = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 1:
								unitStoryEpisodeGroupId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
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
					unitStoryEpisodeGroupId = 0;
					unitEpisodeCategory = null;
					chapterNo = 0;
					episodeNo = 0;
					episodeNoLabel = null;
					title = null;
					assetbundleName = null;
					scenarioId = null;
					releaseConditionId = 0;
					andReleaseConditionId = 0;
					rewardResourceBoxIds = null;
					limitedReleaseStartAt = 0L;
					limitedReleaseEndAt = 0L;
				}
				readSize = num7 - offset;
				masterUnitStoryEpisode = new global::Sekai.MasterUnitStoryEpisode();
				masterUnitStoryEpisode.id = id;
				masterUnitStoryEpisode.unitStoryEpisodeGroupId = unitStoryEpisodeGroupId;
				masterUnitStoryEpisode.unitEpisodeCategory = unitEpisodeCategory;
				masterUnitStoryEpisode.chapterNo = chapterNo;
				masterUnitStoryEpisode.episodeNo = episodeNo;
				masterUnitStoryEpisode.episodeNoLabel = episodeNoLabel;
				masterUnitStoryEpisode.title = title;
				masterUnitStoryEpisode.assetbundleName = assetbundleName;
				masterUnitStoryEpisode.scenarioId = scenarioId;
				masterUnitStoryEpisode.releaseConditionId = releaseConditionId;
				masterUnitStoryEpisode.andReleaseConditionId = andReleaseConditionId;
				masterUnitStoryEpisode.rewardResourceBoxIds = rewardResourceBoxIds;
				masterUnitStoryEpisode.limitedReleaseStartAt = limitedReleaseStartAt;
				masterUnitStoryEpisode.limitedReleaseEndAt = limitedReleaseEndAt;
				((global::MessagePack.IMessagePackSerializationCallbackReceiver)masterUnitStoryEpisode).OnAfterDeserialize();
			}
			return masterUnitStoryEpisode;
		}
	}
}
