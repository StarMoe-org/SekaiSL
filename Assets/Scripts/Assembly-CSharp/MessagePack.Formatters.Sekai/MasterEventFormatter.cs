using System;
using MessagePack.Internal;
using Sekai;

namespace MessagePack.Formatters.Sekai
{
	public sealed class MasterEventFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.MasterEvent>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public MasterEventFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "id", 0 },
				{ "eventType", 1 },
				{ "name", 2 },
				{ "assetbundleName", 3 },
				{ "bgmAssetbundleName", 4 },
				{ "eventOnlyComponentDisplayStartAt", 5 },
				{ "eventOnlyComponentDisplayEndAt", 6 },
				{ "eventPointAssetbundleName", 7 },
				{ "startAt", 8 },
				{ "aggregateAt", 9 },
				{ "rankingAnnounceAt", 10 },
				{ "distributionStartAt", 11 },
				{ "closedAt", 12 },
				{ "distributionEndAt", 13 },
				{ "standbyScreenDisplayStartAt", 14 },
				{ "eventRankingRewardRanges", 15 },
				{ "virtualLiveId", 16 },
				{ "unit", 17 },
				{ "eventBreakTimeId", 18 },
				{ "isCountLeaderCharacterPlay", 19 }
			};
			____stringByteKeys = new byte[20][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("id"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("eventType"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("name"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("assetbundleName"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("bgmAssetbundleName"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("eventOnlyComponentDisplayStartAt"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("eventOnlyComponentDisplayEndAt"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("eventPointAssetbundleName"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("startAt"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("aggregateAt"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("rankingAnnounceAt"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("distributionStartAt"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("closedAt"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("distributionEndAt"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("standbyScreenDisplayStartAt"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("eventRankingRewardRanges"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("virtualLiveId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("unit"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("eventBreakTimeId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("isCountLeaderCharacterPlay")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.MasterEvent value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			if (value != null)
			{
				((global::MessagePack.IMessagePackSerializationCallbackReceiver)value).OnBeforeSerialize();
				int num = global::MessagePack.MessagePackBinary.WriteMapHeader(ref bytes, offset, 20) + offset;
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
				num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.id);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
				num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.eventType, formatterResolver);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[2]);
				num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.name, formatterResolver);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[3]);
				num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.assetbundleName, formatterResolver);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[4]);
				num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.bgmAssetbundleName, formatterResolver);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[5]);
				num += global::MessagePack.MessagePackBinary.WriteInt64(ref bytes, num, value.eventOnlyComponentDisplayStartAt);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[6]);
				num += global::MessagePack.MessagePackBinary.WriteInt64(ref bytes, num, value.eventOnlyComponentDisplayEndAt);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[7]);
				num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.eventPointAssetbundleName, formatterResolver);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[8]);
				num += global::MessagePack.MessagePackBinary.WriteInt64(ref bytes, num, value.startAt);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[9]);
				num += global::MessagePack.MessagePackBinary.WriteInt64(ref bytes, num, value.aggregateAt);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[10]);
				num += global::MessagePack.MessagePackBinary.WriteInt64(ref bytes, num, value.rankingAnnounceAt);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[11]);
				num += global::MessagePack.MessagePackBinary.WriteInt64(ref bytes, num, value.distributionStartAt);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[12]);
				num += global::MessagePack.MessagePackBinary.WriteInt64(ref bytes, num, value.closedAt);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[13]);
				num += global::MessagePack.MessagePackBinary.WriteInt64(ref bytes, num, value.distributionEndAt);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[14]);
				num += global::MessagePack.MessagePackBinary.WriteInt64(ref bytes, num, value.standbyScreenDisplayStartAt);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[15]);
				num += formatterResolver.GetFormatterWithVerify<global::Sekai.EventRankingRewardRange[]>().Serialize(ref bytes, num, value.eventRankingRewardRanges, formatterResolver);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[16]);
				num += formatterResolver.GetFormatterWithVerify<int?>().Serialize(ref bytes, num, value.virtualLiveId, formatterResolver);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[17]);
				num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.unit, formatterResolver);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[18]);
				num += formatterResolver.GetFormatterWithVerify<int?>().Serialize(ref bytes, num, value.eventBreakTimeId, formatterResolver);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[19]);
				return num - offset + global::MessagePack.MessagePackBinary.WriteBoolean(ref bytes, num, value.isCountLeaderCharacterPlay);
			}
			return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
		}

		public global::Sekai.MasterEvent Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.MasterEvent masterEvent;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				masterEvent = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				bool isCountLeaderCharacterPlay;
				int? eventBreakTimeId;
				string unit;
				int? virtualLiveId;
				global::Sekai.EventRankingRewardRange[] eventRankingRewardRanges;
				long standbyScreenDisplayStartAt;
				long distributionEndAt;
				long closedAt;
				long distributionStartAt;
				long rankingAnnounceAt;
				long aggregateAt;
				long startAt;
				string eventPointAssetbundleName;
				long eventOnlyComponentDisplayEndAt;
				long eventOnlyComponentDisplayStartAt;
				string bgmAssetbundleName;
				string assetbundleName;
				string name;
				string eventType;
				int id;
				int num8;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					isCountLeaderCharacterPlay = false;
					eventBreakTimeId = null;
					unit = null;
					virtualLiveId = null;
					eventRankingRewardRanges = null;
					standbyScreenDisplayStartAt = 0L;
					distributionEndAt = 0L;
					closedAt = 0L;
					distributionStartAt = 0L;
					rankingAnnounceAt = 0L;
					aggregateAt = 0L;
					startAt = 0L;
					eventPointAssetbundleName = null;
					eventOnlyComponentDisplayEndAt = 0L;
					eventOnlyComponentDisplayStartAt = 0L;
					bgmAssetbundleName = null;
					assetbundleName = null;
					name = null;
					eventType = null;
					id = 0;
					int num4 = 0;
					int num5 = num3;
					int num6;
					int num7;
					while (true)
					{
						global::System.ArraySegment<byte> key = global::MessagePack.MessagePackBinary.ReadStringSegment(bytes, num5, out readSize);
						global::MessagePack.Internal.AutomataDictionary ___keyMapping = ____keyMapping;
						num6 = readSize;
						if (___keyMapping.TryGetValueSafe(key, out var value) && (uint)value <= 19u)
						{
							switch (value)
							{
							case 19:
								isCountLeaderCharacterPlay = global::MessagePack.MessagePackBinary.ReadBoolean(bytes, num6 + num5, out readSize);
								break;
							case 18:
								eventBreakTimeId = formatterResolver.GetFormatterWithVerify<int?>().Deserialize(bytes, num6 + num5, formatterResolver, out readSize);
								break;
							case 17:
								unit = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num6 + num5, formatterResolver, out readSize);
								break;
							case 16:
								virtualLiveId = formatterResolver.GetFormatterWithVerify<int?>().Deserialize(bytes, num6 + num5, formatterResolver, out readSize);
								break;
							case 15:
								eventRankingRewardRanges = formatterResolver.GetFormatterWithVerify<global::Sekai.EventRankingRewardRange[]>().Deserialize(bytes, num6 + num5, formatterResolver, out readSize);
								break;
							case 14:
								standbyScreenDisplayStartAt = global::MessagePack.MessagePackBinary.ReadInt64(bytes, num6 + num5, out readSize);
								break;
							case 13:
								distributionEndAt = global::MessagePack.MessagePackBinary.ReadInt64(bytes, num6 + num5, out readSize);
								break;
							case 12:
								closedAt = global::MessagePack.MessagePackBinary.ReadInt64(bytes, num6 + num5, out readSize);
								break;
							case 11:
								distributionStartAt = global::MessagePack.MessagePackBinary.ReadInt64(bytes, num6 + num5, out readSize);
								break;
							case 10:
								rankingAnnounceAt = global::MessagePack.MessagePackBinary.ReadInt64(bytes, num6 + num5, out readSize);
								break;
							case 9:
								aggregateAt = global::MessagePack.MessagePackBinary.ReadInt64(bytes, num6 + num5, out readSize);
								break;
							case 8:
								startAt = global::MessagePack.MessagePackBinary.ReadInt64(bytes, num6 + num5, out readSize);
								break;
							case 7:
								eventPointAssetbundleName = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num6 + num5, formatterResolver, out readSize);
								break;
							case 6:
								eventOnlyComponentDisplayEndAt = global::MessagePack.MessagePackBinary.ReadInt64(bytes, num6 + num5, out readSize);
								break;
							case 5:
								eventOnlyComponentDisplayStartAt = global::MessagePack.MessagePackBinary.ReadInt64(bytes, num6 + num5, out readSize);
								break;
							case 4:
								bgmAssetbundleName = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num6 + num5, formatterResolver, out readSize);
								break;
							case 3:
								assetbundleName = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num6 + num5, formatterResolver, out readSize);
								break;
							case 2:
								name = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num6 + num5, formatterResolver, out readSize);
								break;
							case 1:
								eventType = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num6 + num5, formatterResolver, out readSize);
								break;
							default:
								id = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num6 + num5, out readSize);
								break;
							}
						}
						else
						{
							readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num6 + num5);
						}
						num7 = readSize;
						if (num4 + 1 == num)
						{
							break;
						}
						num5 = num7 + (num6 + num5);
						num4++;
					}
					num8 = num7 + (num6 + num5);
				}
				else
				{
					int num9 = num2 + offset;
					isCountLeaderCharacterPlay = false;
					eventBreakTimeId = null;
					unit = null;
					virtualLiveId = null;
					eventRankingRewardRanges = null;
					standbyScreenDisplayStartAt = 0L;
					distributionEndAt = 0L;
					closedAt = 0L;
					distributionStartAt = 0L;
					rankingAnnounceAt = 0L;
					aggregateAt = 0L;
					startAt = 0L;
					eventPointAssetbundleName = null;
					eventOnlyComponentDisplayEndAt = 0L;
					eventOnlyComponentDisplayStartAt = 0L;
					bgmAssetbundleName = null;
					assetbundleName = null;
					name = null;
					eventType = null;
					id = 0;
					num8 = num9;
				}
				readSize = num8 - offset;
				masterEvent = new global::Sekai.MasterEvent();
				masterEvent.id = id;
				masterEvent.eventType = eventType;
				masterEvent.name = name;
				masterEvent.assetbundleName = assetbundleName;
				masterEvent.bgmAssetbundleName = bgmAssetbundleName;
				masterEvent.eventOnlyComponentDisplayStartAt = eventOnlyComponentDisplayStartAt;
				masterEvent.eventOnlyComponentDisplayEndAt = eventOnlyComponentDisplayEndAt;
				masterEvent.eventPointAssetbundleName = eventPointAssetbundleName;
				masterEvent.startAt = startAt;
				masterEvent.aggregateAt = aggregateAt;
				masterEvent.rankingAnnounceAt = rankingAnnounceAt;
				masterEvent.distributionStartAt = distributionStartAt;
				masterEvent.closedAt = closedAt;
				masterEvent.distributionEndAt = distributionEndAt;
				masterEvent.standbyScreenDisplayStartAt = standbyScreenDisplayStartAt;
				masterEvent.eventRankingRewardRanges = eventRankingRewardRanges;
				masterEvent.virtualLiveId = virtualLiveId;
				masterEvent.unit = unit;
				masterEvent.eventBreakTimeId = eventBreakTimeId;
				masterEvent.isCountLeaderCharacterPlay = isCountLeaderCharacterPlay;
				((global::MessagePack.IMessagePackSerializationCallbackReceiver)masterEvent).OnAfterDeserialize();
			}
			return masterEvent;
		}
	}
}
